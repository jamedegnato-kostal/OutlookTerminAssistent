using System.Diagnostics;
using System.Media;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;
using OutlookTerminAssistent.Interop;
using OutlookTerminAssistent.Models;
using OutlookTerminAssistent.Services;

namespace OutlookTerminAssistent;

public partial class MainWindow : Window
{
    private static readonly TimeSpan ReminderLeadTime = TimeSpan.FromSeconds(60);
    private static readonly TimeSpan CalendarPollInterval = TimeSpan.FromSeconds(15);
    private static readonly TimeSpan AlarmRepeatInterval = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan FocusRetryInterval = TimeSpan.FromSeconds(2);

    private readonly OutlookCalendarService _calendar = new();
    private readonly MultiMonitorOverlayService _overlays = new();
    private readonly DispatcherTimer _timer;
    private readonly HashSet<string> _dismissedMeetingIds = new(StringComparer.OrdinalIgnoreCase);

    private Meeting? _currentMeeting;
    private DateTime _reminderAt;
    private DateTime _nextCalendarPoll = DateTime.MinValue;
    private DateTime _nextAlarmAt;
    private DateTime _nextFocusAttemptAt;
    private bool _alarmActive;
    private IntPtr _windowHandle;
    private HwndSource? _source;
    private bool _hotKeyRegistered;

    public MainWindow()
    {
        InitializeComponent();
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += Timer_Tick;
        SourceInitialized += MainWindow_SourceInitialized;
        Loaded += MainWindow_Loaded;
        Closing += MainWindow_Closing;
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        _timer.Start();
        PollCalendar();
    }

    private void MainWindow_SourceInitialized(object? sender, EventArgs e)
    {
        _windowHandle = new WindowInteropHelper(this).Handle;
        _source = HwndSource.FromHwnd(_windowHandle);
        _source?.AddHook(WindowMessageHook);

        _hotKeyRegistered = NativeMethods.RegisterHotKey(
            _windowHandle,
            NativeMethods.EmergencyHotKeyId,
            NativeMethods.ModControl | NativeMethods.ModShift | NativeMethods.ModNoRepeat,
            NativeMethods.VkF12);

        FooterStatusText.Text = _hotKeyRegistered
            ? "Notausstieg: Strg + Shift + F12"
            : "Notfall-Tastenkombination konnte nicht registriert werden.";
    }

    private IntPtr WindowMessageHook(
        IntPtr hwnd,
        int message,
        IntPtr wParam,
        IntPtr lParam,
        ref bool handled)
    {
        if (message == NativeMethods.WmHotKey &&
            wParam.ToInt32() == NativeMethods.EmergencyHotKeyId)
        {
            EmergencyExit();
            handled = true;
        }

        return IntPtr.Zero;
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        var now = DateTime.Now;

        if (_alarmActive && _currentMeeting is not null)
        {
            _overlays.UpdateCountdown(now);

            if (now >= _nextAlarmAt)
            {
                SystemSounds.Exclamation.Play();
                _nextAlarmAt = now.Add(AlarmRepeatInterval);
            }

            if (now >= _nextFocusAttemptAt)
            {
                _overlays.RequestForegroundAll();
                _nextFocusAttemptAt = now.Add(FocusRetryInterval);
            }

            CountdownText.Text = FormatCountdown(_currentMeeting.StartTime - now);
            return;
        }

        if (now >= _nextCalendarPoll)
        {
            PollCalendar();
        }

        if (_currentMeeting is not null && now >= _reminderAt)
        {
            StartAlarm(_currentMeeting);
        }

        UpdateDashboard(now);
    }

    private void PollCalendar()
    {
        _nextCalendarPoll = DateTime.Now.Add(CalendarPollInterval);

        try
        {
            var now = DateTime.Now;
            var upcoming = _calendar.GetUpcomingMeetings(now, TimeSpan.FromHours(24));

            var nextCandidate = upcoming.FirstOrDefault(meeting =>
                !_dismissedMeetingIds.Contains(meeting.EntryId));

            if (_currentMeeting is not null)
            {
                // Match by Outlook master EntryID so a moved appointment can be refreshed.
                // For recurring series, choose the occurrence closest to the previously tracked start.
                var updated = upcoming
                    .Where(meeting => string.Equals(
                        meeting.OutlookItemId,
                        _currentMeeting.OutlookItemId,
                        StringComparison.OrdinalIgnoreCase))
                    .OrderBy(meeting => Math.Abs((meeting.StartTime - _currentMeeting.StartTime).Ticks))
                    .FirstOrDefault();

                if (updated is not null)
                {
                    var selected = nextCandidate is not null &&
                                   nextCandidate.EntryId != updated.EntryId &&
                                   nextCandidate.StartTime < updated.StartTime
                        ? nextCandidate
                        : updated;

                    if (selected.EntryId != _currentMeeting.EntryId ||
                        selected.StartTime != _currentMeeting.StartTime)
                    {
                        _reminderAt = selected.StartTime - ReminderLeadTime;
                    }

                    _currentMeeting = selected;
                    UpdateDashboard(now);
                    return;
                }

                if (_currentMeeting.EndTime > now && !_dismissedMeetingIds.Contains(_currentMeeting.EntryId))
                {
                    // Keep the current item briefly if Outlook omits it during synchronization.
                    UpdateDashboard(now);
                    return;
                }

                _currentMeeting = null;
            }

            _currentMeeting = nextCandidate;

            if (_currentMeeting is not null)
            {
                _reminderAt = _currentMeeting.StartTime - ReminderLeadTime;
            }

            OutlookStatusText.Text = "Verbunden mit dem Kalender des klassischen Outlook.";
            UpdateDashboard(now);
        }
        catch (InvalidOperationException ex)
        {
            OutlookStatusText.Text = "Outlook nicht verfügbar";
            NextMeetingText.Text = "Bitte klassisches Outlook öffnen";
            MeetingDetailsText.Text = ex.Message;
            CountdownText.Text = "Warte auf Kalenderverbindung …";
            FooterStatusText.Text = "Kalender konnte nicht gelesen werden.";
        }
        catch (Exception ex)
        {
            OutlookStatusText.Text = "Kalenderfehler";
            MeetingDetailsText.Text = ex.Message;
            FooterStatusText.Text = "Bitte Outlook prüfen und erneut aktualisieren.";
        }
    }

    private void StartAlarm(Meeting meeting)
    {
        _alarmActive = true;
        _nextAlarmAt = DateTime.MinValue;
        _nextFocusAttemptAt = DateTime.MinValue;

        _overlays.Show(
            meeting,
            JoinMeeting,
            () => Snooze(TimeSpan.FromSeconds(20)),
            () => Snooze(TimeSpan.FromMinutes(1)),
            DismissMeeting,
            EmergencyExit);

        FooterStatusText.Text = $"Alarm aktiv auf {Math.Max(1, System.Windows.Forms.Screen.AllScreens.Length)} Monitor(en).";
        UpdateDashboard(DateTime.Now);
    }

    private void Snooze(TimeSpan delay)
    {
        if (_currentMeeting is null)
        {
            return;
        }

        _alarmActive = false;
        _reminderAt = DateTime.Now.Add(delay);
        _overlays.CloseAll();
        _nextCalendarPoll = DateTime.Now.AddSeconds(5);
        FooterStatusText.Text = $"Erinnerung um {delay.TotalSeconds:0} Sekunden verschoben.";
        UpdateDashboard(DateTime.Now);
    }

    private void DismissMeeting()
    {
        if (_currentMeeting is not null)
        {
            _dismissedMeetingIds.Add(_currentMeeting.EntryId);
        }

        _alarmActive = false;
        _overlays.CloseAll();
        _currentMeeting = null;
        _nextCalendarPoll = DateTime.MinValue;
        FooterStatusText.Text = "Termin-Erinnerung bestätigt.";
        PollCalendar();
    }

    private void EmergencyExit()
    {
        if (_currentMeeting is not null)
        {
            _dismissedMeetingIds.Add(_currentMeeting.EntryId);
        }

        _alarmActive = false;
        _overlays.CloseAll();
        _currentMeeting = null;
        _nextCalendarPoll = DateTime.MinValue;
        FooterStatusText.Text = "Notausstieg verwendet – der aktuelle Alarm wurde beendet.";
        PollCalendar();
    }

    private void JoinMeeting()
    {
        if (_currentMeeting?.JoinUrl is not { Length: > 0 } joinUrl)
        {
            FooterStatusText.Text = "Für diesen Termin wurde kein unterstützter Meeting-Link gefunden.";
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo(joinUrl) { UseShellExecute = true });
            DismissMeeting();
        }
        catch (Exception ex)
        {
            FooterStatusText.Text = $"Meeting-Link konnte nicht geöffnet werden: {ex.Message}";
        }
    }

    private void TestAlarm_Click(object sender, RoutedEventArgs e)
    {
        var now = DateTime.Now;
        var testId = $"test-{Guid.NewGuid():N}";
        var testMeeting = new Meeting(
            testId,
            testId,
            "TEST – Aufmerksamkeit prüfen",
            now.AddSeconds(35),
            now.AddMinutes(15),
            "Mehrbildschirm-Test",
            null);

        _currentMeeting = testMeeting;
        _reminderAt = now;
        _dismissedMeetingIds.Remove(testMeeting.EntryId);
        StartAlarm(testMeeting);
    }

    private void Refresh_Click(object sender, RoutedEventArgs e)
    {
        _nextCalendarPoll = DateTime.MinValue;
        PollCalendar();
    }

    private void UpdateDashboard(DateTime now)
    {
        if (_currentMeeting is null)
        {
            NextMeetingText.Text = "Kein bevorstehender Termin gefunden";
            MeetingDetailsText.Text = "Der Assistent prüft den Outlook-Kalender automatisch alle 15 Sekunden.";
            CountdownText.Text = "Bereit";
            return;
        }

        NextMeetingText.Text = _currentMeeting.Subject;
        MeetingDetailsText.Text =
            $"{_currentMeeting.StartTime:dddd, dd. MMMM yyyy · HH:mm}  ·  {_currentMeeting.Location}".TrimEnd(' ', '·');

        CountdownText.Text = _alarmActive
            ? FormatCountdown(_currentMeeting.StartTime - now)
            : $"Erinnerung um {_reminderAt:HH:mm:ss}";
    }

    private static string FormatCountdown(TimeSpan remaining)
    {
        var prefix = remaining.TotalSeconds >= 0 ? "Beginn in " : "Überfällig um ";
        var totalSeconds = Math.Abs((int)remaining.TotalSeconds);
        return $"{prefix}{totalSeconds / 60:00}:{totalSeconds % 60:00}";
    }

    private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        _timer.Stop();
        _overlays.CloseAll();

        if (_hotKeyRegistered && _windowHandle != IntPtr.Zero)
        {
            NativeMethods.UnregisterHotKey(_windowHandle, NativeMethods.EmergencyHotKeyId);
        }

        _source?.RemoveHook(WindowMessageHook);
    }
}
