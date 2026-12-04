using System.Diagnostics;
using System.Globalization;
using System.Media;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using OutlookTerminAssistent.Branding;
using OutlookTerminAssistent.Interop;
using OutlookTerminAssistent.Models;
using OutlookTerminAssistent.Services;

namespace OutlookTerminAssistent;

public partial class MainWindow : Window
{
    private TimeSpan ReminderLeadTime =>
        TimeSpan.FromSeconds(_settings.ReminderLeadTimeSeconds);
    private static readonly TimeSpan CalendarPollInterval = TimeSpan.FromSeconds(15);
    private static readonly TimeSpan AlarmRepeatInterval = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan FocusRetryInterval = TimeSpan.FromSeconds(2);

    // Countdown colors are immutable and reused instead of allocating two new
    // SolidColorBrush instances on every one-second dashboard refresh.
    private static readonly SolidColorBrush CountdownNormalBrush = CreateFrozenBrush(255, 255, 255);
    private static readonly SolidColorBrush CountdownOverdueBrush = CreateFrozenBrush(255, 255, 255);
    private static readonly SolidColorBrush CountdownUnavailableBrush = CreateFrozenBrush(255, 255, 255);
    private static readonly SolidColorBrush CountdownStateNormalBrush = CreateFrozenBrush(255, 255, 255);
    private static readonly SolidColorBrush OutlookConnectedBrush = CreateFrozenBrush(75, 115, 165);
    private static readonly SolidColorBrush OutlookWarningBrush = CreateFrozenBrush(217, 153, 54);
    private static readonly SolidColorBrush OutlookErrorBrush = CreateFrozenBrush(198, 71, 71);

    private readonly Lazy<Task<OutlookCalendarService>> _calendarInitialization =
        new(() => Task.Run(static () => new OutlookCalendarService()));
    private readonly AppSettings _settings;
    private readonly MultiMonitorOverlayService _overlays = new();
    private readonly DispatcherTimer _timer;
    private readonly HashSet<string> _dismissedMeetingIds = new(StringComparer.OrdinalIgnoreCase);

    private Meeting? _currentMeeting;
    private DateTime _reminderAt;
    private DateTime _nextCalendarPoll = DateTime.MinValue;
    private DateTime _nextAlarmAt;
    private DateTime _nextFocusAttemptAt;
    private bool _alarmActive;
    private bool _calendarPollInProgress;
    private bool _calendarErrorActive;
    private IntPtr _windowHandle;
    private HwndSource? _source;
    private bool _hotKeyRegistered;
    private bool _runInBackground;
    private bool _isExiting;
    private System.Windows.Forms.NotifyIcon? _trayIcon;
    private System.Drawing.Icon? _trayIconImage;
    private System.Windows.Forms.ToolStripMenuItem? _backgroundMenuItem;
    private System.Windows.Forms.ToolStripMenuItem? _startupMenuItem;

    internal MainWindow(AppSettings settings)
    {
        _settings = settings;
        foreach (var entryId in (settings.DismissedMeetingIds ?? []).TakeLast(256))
        {
            if (!string.IsNullOrWhiteSpace(entryId))
            {
                _dismissedMeetingIds.Add(entryId);
            }
        }
        _runInBackground = settings.RunInBackground;
        InitializeComponent();
        BackgroundModeButton.Content = _runInBackground
            ? "Exit background mode"
            : "Background mode";
        ReminderLeadTimeComboBox.SelectedValue =
            settings.ReminderLeadTimeSeconds.ToString(CultureInfo.InvariantCulture);
        ReminderLeadTimeComboBox.SelectionChanged += ReminderLeadTimeComboBox_SelectionChanged;
        UpdateReminderLeadDescription();
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += Timer_Tick;
        SourceInitialized += MainWindow_SourceInitialized;
        Loaded += MainWindow_Loaded;
        Closing += MainWindow_Closing;
        StateChanged += MainWindow_StateChanged;
    }

    public void PrepareForBackgroundStartup()
    {
        Opacity = 0;
        ShowInTaskbar = false;
        ShowActivated = false;
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        InitializeTrayIcon();
        _timer.Start();
        _ = PollCalendarAsync();

        if (_runInBackground)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                Hide();
                Opacity = 1;
            }), DispatcherPriority.ContextIdle);
        }
    }

    private void InitializeTrayIcon()
    {
        var menu = new System.Windows.Forms.ContextMenuStrip();
        var showItem = new System.Windows.Forms.ToolStripMenuItem("Show window");
        showItem.Click += (_, _) => ShowDashboard();
        menu.Items.Add(showItem);
        menu.Items.Add(new System.Windows.Forms.ToolStripSeparator());

        _backgroundMenuItem = new System.Windows.Forms.ToolStripMenuItem(
            "Keep running in the background (show window only at meeting time)")
        {
            CheckOnClick = true,
            Checked = _runInBackground
        };
        _backgroundMenuItem.CheckedChanged += (_, _) => SetBackgroundMode(_backgroundMenuItem.Checked);
        menu.Items.Add(_backgroundMenuItem);

        menu.Items.Add(new System.Windows.Forms.ToolStripSeparator());

        _startupMenuItem = new System.Windows.Forms.ToolStripMenuItem("Start with Windows")
        {
            CheckOnClick = true,
            Checked = _settings.StartWithWindows
        };
        _startupMenuItem.CheckedChanged += (_, _) => SetStartWithWindows(_startupMenuItem.Checked);
        menu.Items.Add(_startupMenuItem);
        menu.Items.Add(new System.Windows.Forms.ToolStripSeparator());

        var exitItem = new System.Windows.Forms.ToolStripMenuItem("Exit");
        exitItem.Click += (_, _) =>
        {
            _isExiting = true;
            Close();
        };
        menu.Items.Add(exitItem);

        var executable = Environment.ProcessPath;
        _trayIconImage = !string.IsNullOrWhiteSpace(executable)
            ? System.Drawing.Icon.ExtractAssociatedIcon(executable)
            : null;
        _trayIconImage ??= (System.Drawing.Icon)System.Drawing.SystemIcons.Application.Clone();
        _trayIcon = new System.Windows.Forms.NotifyIcon
        {
            Icon = _trayIconImage,
            Text = "Outlook Meeting Assistant",
            ContextMenuStrip = menu,
            Visible = true
        };
        _trayIcon.DoubleClick += (_, _) => ShowDashboard();
    }

    private void SetBackgroundMode(bool enabled)
    {
        if (_runInBackground == enabled)
        {
            return;
        }

        _runInBackground = enabled;
        _settings.RunInBackground = enabled;
        SaveSettingsSafely("BackgroundMode");

        if (_backgroundMenuItem is not null && _backgroundMenuItem.Checked != enabled)
        {
            _backgroundMenuItem.Checked = enabled;
        }

        BackgroundModeButton.Content = enabled
            ? "Exit background mode"
            : "Background mode";

        if (enabled)
        {
            HideToTray();
        }
        else
        {
            ShowDashboard();
        }
    }

    private void SetStartWithWindows(bool enabled)
    {
        try
        {
            AppSettingsStore.SetStartWithWindows(enabled);
            _settings.StartWithWindows = enabled;
            AppSettingsStore.Save(_settings);

            if (enabled && !_runInBackground)
            {
                SetBackgroundMode(true);
            }
        }
        catch (Exception ex)
        {
            if (_startupMenuItem is not null)
            {
                _startupMenuItem.Checked = _settings.StartWithWindows;
            }

            System.Windows.MessageBox.Show(
                $"Could not configure startup:\n{ex.Message}",
                "Outlook Meeting Assistant",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }

    private void BackgroundMode_Click(object sender, RoutedEventArgs e) =>
        SetBackgroundMode(!_runInBackground);

    private void ReminderLeadTimeComboBox_SelectionChanged(
        object sender,
        System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (ReminderLeadTimeComboBox.SelectedValue is not string rawValue ||
            !int.TryParse(rawValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out var seconds) ||
            seconds is not (60 or 120 or 300 or 600 or 900 or 1800) ||
            seconds == _settings.ReminderLeadTimeSeconds)
        {
            return;
        }

        _settings.ReminderLeadTimeSeconds = seconds;
        SaveSettingsSafely("ReminderLeadTime");

        if (_currentMeeting is not null && !_alarmActive)
        {
            _reminderAt = _currentMeeting.StartTime - ReminderLeadTime;
        }

        UpdateReminderLeadDescription();
        FooterStatusText.Text = $"Reminder {FormatReminderLeadTime(seconds)} before the meeting.";
        if (!_calendarErrorActive && _currentMeeting is not null)
        {
            UpdateDashboard(DateTime.Now);
        }
    }

    private void UpdateReminderLeadDescription()
    {
        ReminderLeadDescriptionText.Text =
            $"Reminder {FormatReminderLeadTime(_settings.ReminderLeadTimeSeconds)} before start";
    }

    private static string FormatReminderLeadTime(int seconds)
    {
        var minutes = seconds / 60;
        return minutes == 1 ? "1 minute" : $"{minutes} minutes";
    }

    private void HideToTray()
    {
        if (_trayIcon is null)
        {
            WindowState = WindowState.Minimized;
            return;
        }

        ShowInTaskbar = false;
        Hide();
    }

    private void ShowDashboard()
    {
        Opacity = 1;
        ShowInTaskbar = true;

        if (!IsVisible)
        {
            Show();
        }

        if (WindowState == WindowState.Minimized)
        {
            WindowState = WindowState.Normal;
        }

        Activate();
    }

    private void MainWindow_StateChanged(object? sender, EventArgs e)
    {
        if (_runInBackground && WindowState == WindowState.Minimized)
        {
            HideToTray();
        }
    }

    private void NotifyBackgroundError(string message)
    {
        if (_runInBackground && _trayIcon?.Visible == true)
        {
            _trayIcon.ShowBalloonTip(
                5000,
                "Outlook Meeting Assistant",
                message,
                System.Windows.Forms.ToolTipIcon.Warning);
        }
    }

    private void MainWindow_SourceInitialized(object? sender, EventArgs e)
    {
        _windowHandle = new WindowInteropHelper(this).Handle;
        _source = HwndSource.FromHwnd(_windowHandle);
        _source?.AddHook(WindowMessageHook);

        FooterStatusText.Text =
            "Emergency exit: Ctrl + Shift + T (active only during a reminder)";
    }

    private void SetEmergencyHotKeyEnabled(bool enabled)
    {
        if (_windowHandle == IntPtr.Zero)
        {
            return;
        }

        if (enabled)
        {
            if (_hotKeyRegistered)
            {
                return;
            }

            _hotKeyRegistered = NativeMethods.RegisterHotKey(
                _windowHandle,
                NativeMethods.EmergencyHotKeyId,
                NativeMethods.ModControl | NativeMethods.ModShift | NativeMethods.ModNoRepeat,
                NativeMethods.VkT);

            if (!_hotKeyRegistered)
            {
                FooterStatusText.Text =
                    "Ctrl + Shift + T is already in use; the emergency exit remains available through the link.";
            }

            return;
        }

        if (_hotKeyRegistered)
        {
            NativeMethods.UnregisterHotKey(_windowHandle, NativeMethods.EmergencyHotKeyId);
            _hotKeyRegistered = false;
        }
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

            UpdateCountdownDisplay(_currentMeeting.StartTime - now);
            return;
        }

        if (now >= _nextCalendarPoll)
        {
            _ = PollCalendarAsync();
        }

        if (_currentMeeting is not null && now >= _reminderAt)
        {
            StartAlarm(_currentMeeting);
        }

        // The meeting title and details change only after a calendar poll.
        // On the one-second timer tick, update only the visible countdown.
        // In tray mode there is no visible dashboard to refresh.
        if (!_calendarErrorActive && IsVisible && _currentMeeting is not null)
        {
            UpdateCountdownDisplay(_currentMeeting.StartTime - now);
        }
    }

    private async Task PollCalendarAsync()
    {
        if (_calendarPollInProgress || !IsLoaded)
        {
            return;
        }

        _calendarPollInProgress = true;
        _nextCalendarPoll = DateTime.Now.Add(CalendarPollInterval);
        FooterStatusText.Text = "Refreshing Outlook calendar …";

        try
        {
            var now = DateTime.Now;
            var calendar = await _calendarInitialization.Value;
            // OutlookCalendarService creates the immutable snapshot synchronously
            // before dispatching to its dedicated STA thread. Avoid copying this set twice.
            var preferredOutlookItemId = _currentMeeting?.OutlookItemId;
            var upcoming = await calendar.GetUpcomingMeetingsAsync(
                now,
                TimeSpan.FromHours(24),
                _dismissedMeetingIds,
                preferredOutlookItemId);
            _calendarErrorActive = false;

            OutlookStatusDot.Fill = OutlookConnectedBrush;
            OutlookStatusText.Text = "Connected · automatic checks are active";

            var nextCandidate = upcoming.FirstOrDefault(meeting =>
                !_dismissedMeetingIds.Contains(meeting.EntryId));

            if (_currentMeeting is not null)
            {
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

                    _currentMeeting = selected;
                    ScheduleReminderForCurrentMeeting(selected, now);
                    FooterStatusText.Text = "Calendar refreshed successfully.";
                    UpdateDashboard(now);
                    return;
                }

                if (_currentMeeting.EndTime > now && !_dismissedMeetingIds.Contains(_currentMeeting.EntryId))
                {
                    FooterStatusText.Text = "Outlook is connected. The current meeting is still being monitored.";
                    UpdateDashboard(now);
                    return;
                }

                _currentMeeting = null;
            }

            _currentMeeting = nextCandidate;

            if (_currentMeeting is not null)
            {
                ScheduleReminderForCurrentMeeting(_currentMeeting, now);
            }

            FooterStatusText.Text = _currentMeeting is null
                ? "Connected. No other pending meetings in the next 24 hours."
                : "Calendar refreshed successfully.";
            UpdateDashboard(now);
        }
        catch (InvalidOperationException ex)
        {
            DiagnosticsLog.Write("CalendarConnectionFailed", ex);
            var notifyBackground = !_calendarErrorActive;
            _calendarErrorActive = true;
            OutlookStatusDot.Fill = OutlookWarningBrush;
            OutlookStatusText.Text = "Calendar access unavailable";
            NextMeetingText.Text = "Outlook calendar unavailable";
            MeetingDetailsText.Text = FormatExceptionDetails(ex);
            SetCountdownUnavailable("WARTE AUF OUTLOOK");
            FooterStatusText.Text = "Check Outlook, then refresh again.";
            if (notifyBackground)
            {
                NotifyBackgroundError("Calendar access unavailable. Check the Outlook connection.");
            }
        }
        catch (Exception ex)
        {
            DiagnosticsLog.Write("CalendarPollFailed", ex);
            var notifyBackground = !_calendarErrorActive;
            _calendarErrorActive = true;
            OutlookStatusDot.Fill = OutlookErrorBrush;
            OutlookStatusText.Text = "Calendar error";
            NextMeetingText.Text = "Unexpected calendar error";
            MeetingDetailsText.Text = FormatExceptionDetails(ex);
            SetCountdownUnavailable("CALENDAR ERROR");
            FooterStatusText.Text = $"Error: {ex.GetType().Name} · HRESULT 0x{ex.HResult:X8}";
            if (notifyBackground)
            {
                NotifyBackgroundError("Unexpected calendar error. Open the system tray menu for details.");
            }
        }
        finally
        {
            _calendarPollInProgress = false;
        }
    }

    private void StartAlarm(Meeting meeting)
    {
        ShowDashboard();
        _alarmActive = true;
        _nextAlarmAt = DateTime.MinValue;
        _nextFocusAttemptAt = DateTime.MinValue;
        SetEmergencyHotKeyEnabled(true);

        _overlays.Show(
            meeting,
            JoinMeeting,
            () => Snooze(TimeSpan.FromMinutes(1)),
            () => Snooze(TimeSpan.FromMinutes(5)),
            DismissMeeting,
            EmergencyExit,
            _hotKeyRegistered);

        var monitorCount = Math.Max(1, System.Windows.Forms.Screen.AllScreens.Length);
        FooterStatusText.Text = _hotKeyRegistered
            ? $"Reminder active on {monitorCount} monitor(s). Emergency exit: Ctrl + Shift + T."
            : $"Reminder active on {monitorCount} monitor(s). Emergency exit available through the link.";
        UpdateDashboard(DateTime.Now);
    }

    private void Snooze(TimeSpan delay)
    {
        if (_currentMeeting is null)
        {
            return;
        }

        SetEmergencyHotKeyEnabled(false);
        _alarmActive = false;
        _settings.SnoozedMeetingEntryId = _currentMeeting.EntryId;
        _settings.SnoozedUntilLocal = DateTime.Now.Add(delay);
        _reminderAt = _settings.SnoozedUntilLocal.Value;
        SaveSettingsSafely("Snooze");
        _overlays.CloseAll();
        _nextCalendarPoll = DateTime.Now.AddSeconds(5);
        FooterStatusText.Text = $"Reminder snoozed for {delay.TotalMinutes:0} minute(s).";
        UpdateDashboard(DateTime.Now);
        if (_runInBackground)
        {
            HideToTray();
        }
    }

    private void DismissMeeting()
    {
        SetEmergencyHotKeyEnabled(false);

        if (_currentMeeting is not null)
        {
            _dismissedMeetingIds.Add(_currentMeeting.EntryId);
            PersistDismissedMeeting(_currentMeeting.EntryId);
        }

        _alarmActive = false;
        _overlays.CloseAll();
        _currentMeeting = null;
        _nextCalendarPoll = DateTime.MinValue;
        FooterStatusText.Text = "Meeting reminder dismissed.";
        _ = PollCalendarAsync();
        if (_runInBackground)
        {
            HideToTray();
        }
    }

    private void PersistDismissedMeeting(string entryId)
    {
        _settings.DismissedMeetingIds = _dismissedMeetingIds.TakeLast(256).ToList();
        ClearPersistedSnooze(entryId);
        SaveSettingsSafely("DismissedMeeting");
    }

    private void ClearPersistedSnooze(string entryId)
    {
        if (!string.Equals(_settings.SnoozedMeetingEntryId, entryId, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        _settings.SnoozedMeetingEntryId = null;
        _settings.SnoozedUntilLocal = null;
    }

    private void ScheduleReminderForCurrentMeeting(Meeting meeting, DateTime now)
    {
        _reminderAt = ReminderSchedule.GetReminderAt(
            meeting.StartTime,
            ReminderLeadTime,
            meeting.EntryId,
            _settings.SnoozedMeetingEntryId,
            _settings.SnoozedUntilLocal,
            now);

        var hasPersistedSnooze =
            !string.IsNullOrWhiteSpace(_settings.SnoozedMeetingEntryId) ||
            _settings.SnoozedUntilLocal is not null;
        var snoozeExpired = _settings.SnoozedUntilLocal is null ||
                            _settings.SnoozedUntilLocal.Value <= now;

        // Keep a snooze for its original appointment even when an earlier
        // appointment temporarily becomes the selected calendar candidate.
        if (hasPersistedSnooze && snoozeExpired)
        {
            _settings.SnoozedMeetingEntryId = null;
            _settings.SnoozedUntilLocal = null;
            SaveSettingsSafely("ClearExpiredSnooze");
        }
    }

    private void SaveSettingsSafely(string operation)
    {
        try
        {
            AppSettingsStore.Save(_settings);
        }
        catch (Exception ex)
        {
            DiagnosticsLog.Write("SettingsSaveFailed", ex, $"Operation={operation}");
            FooterStatusText.Text = "Settings could not be saved. See the local diagnostic log for details.";
        }
    }

    private void EmergencyExit()
    {
        SetEmergencyHotKeyEnabled(false);

        if (_currentMeeting is not null)
        {
            _dismissedMeetingIds.Add(_currentMeeting.EntryId);
            PersistDismissedMeeting(_currentMeeting.EntryId);
        }

        _alarmActive = false;
        _overlays.CloseAll();
        _currentMeeting = null;
        _nextCalendarPoll = DateTime.MinValue;
        FooterStatusText.Text = "Emergency exit used — the current reminder was dismissed.";
        _ = PollCalendarAsync();
        if (_runInBackground)
        {
            HideToTray();
        }
    }

    private void JoinMeeting()
    {
        if (_currentMeeting?.JoinUrl is not { Length: > 0 } joinUrl)
        {
            FooterStatusText.Text = "No supported meeting link was found for this appointment.";
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo(joinUrl) { UseShellExecute = true });
            DismissMeeting();
        }
        catch (Exception ex)
        {
            DiagnosticsLog.Write("MeetingLinkOpenFailed", ex);
            FooterStatusText.Text = $"Could not open the meeting link: {ex.Message}";
        }
    }

    private void TestAlarm_Click(object sender, RoutedEventArgs e)
    {
        var now = DateTime.Now;
        var testId = $"test-{Guid.NewGuid():N}";
        var testMeeting = new Meeting(
            testId,
            testId,
            "TEST — verify that the reminder is noticeable",
            now.AddSeconds(35),
            now.AddMinutes(15),
            "Mehrbildschirm-Test",
            null);

        _currentMeeting = testMeeting;
        _reminderAt = now;
        _dismissedMeetingIds.Remove(testMeeting.EntryId);
        StartAlarm(testMeeting);
    }

    private async void Refresh_Click(object sender, RoutedEventArgs e)
    {
        _nextCalendarPoll = DateTime.MinValue;
        await PollCalendarAsync();
    }

    private void UpdateDashboard(DateTime now)
    {
        if (_currentMeeting is null)
        {
            NextMeetingText.Text = "No upcoming meeting";
            MeetingDetailsText.Text = "Outlook is connected. The assistant automatically checks the next 24 hours.";
            SetCountdownUnavailable("READY FOR THE NEXT MEETING");
            return;
        }

        NextMeetingText.Text = _currentMeeting.Subject;
        MeetingDetailsText.Text =
            $"{_currentMeeting.StartTime:dddd, dd. MMMM yyyy · HH:mm}  ·  {_currentMeeting.Location}".TrimEnd(' ', '·');

        UpdateCountdownDisplay(_currentMeeting.StartTime - now);
    }

    private static string FormatExceptionDetails(Exception exception)
    {
        var details = new List<string>();
        Exception? current = exception;
        var depth = 0;

        while (current is not null && depth < 4)
        {
            var typeName = current.GetType().FullName ?? current.GetType().Name;
            var message = string.IsNullOrWhiteSpace(current.Message)
                ? "(no error message provided)"
                : current.Message.Trim();
            var label = depth == 0 ? "Error type" : "Inner exception";

            details.Add($"{label}: {typeName}");
            details.Add($"Message: {message}");
            details.Add($"HRESULT: 0x{current.HResult:X8}");

            current = current.InnerException;
            depth++;
        }

        if (exception.InnerException is null)
        {
            details.Add("No inner exception is available.");
        }

        return string.Join(Environment.NewLine, details);
    }

    private void UpdateCountdownDisplay(TimeSpan remaining)
    {
        var overdue = remaining.TotalSeconds < 0;
        CountdownText.Text = FormatCountdown(remaining);
        CountdownStateText.Text = overdue ? "OVERDUE" : "UNTIL MEETING";
        CountdownText.Foreground = overdue ? CountdownOverdueBrush : CountdownNormalBrush;
        CountdownStateText.Foreground = overdue ? CountdownOverdueBrush : CountdownStateNormalBrush;
    }

    private void SetCountdownUnavailable(string status)
    {
        CountdownText.Text = "--:--";
        CountdownStateText.Text = status;
        CountdownText.Foreground = CountdownUnavailableBrush;
        CountdownStateText.Foreground = CountdownUnavailableBrush;
    }

    private static SolidColorBrush CreateFrozenBrush(byte red, byte green, byte blue)
    {
        var brush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(red, green, blue));
        brush.Freeze();
        return brush;
    }

    private static string FormatCountdown(TimeSpan remaining)
    {
        var totalSeconds = Math.Abs((int)remaining.TotalSeconds);
        return $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
    }

    private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (_runInBackground && !_isExiting)
        {
            e.Cancel = true;
            HideToTray();
            return;
        }

        _timer.Stop();
        _overlays.Dispose();

        SetEmergencyHotKeyEnabled(false);
        _source?.RemoveHook(WindowMessageHook);
        if (_trayIcon is not null)
        {
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
            _trayIcon = null;
        }
        _trayIconImage?.Dispose();

        if (_calendarInitialization.IsValueCreated)
        {
            _ = _calendarInitialization.Value.ContinueWith(task =>
            {
                if (task.Status == TaskStatus.RanToCompletion)
                {
                    task.Result.Dispose();
                }
            }, TaskScheduler.Default);
        }
    }
}