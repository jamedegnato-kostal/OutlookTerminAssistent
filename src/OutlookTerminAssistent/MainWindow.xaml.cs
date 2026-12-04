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
    private bool _presentationProtectionActive;
    private bool _windowsSessionLocked;
    private bool _windowsPresentationSettingsActive;
    private bool _sessionNotificationsRegistered;
    private bool _manualPresentationProtectionActive;
    private Meeting? _presentationDeferredMeeting;
    private bool _presentationDetectionUnavailableLogged;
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
    private System.Windows.Forms.ToolStripMenuItem? _automaticPresentationProtectionMenuItem;
    private System.Windows.Forms.ToolStripMenuItem? _manualPresentationProtectionMenuItem;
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
            ? "Hintergrundmodus beenden"
            : "Hintergrundmodus";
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
        var showItem = new System.Windows.Forms.ToolStripMenuItem("Fenster anzeigen");
        showItem.Click += (_, _) => ShowDashboard();
        menu.Items.Add(showItem);
        menu.Items.Add(new System.Windows.Forms.ToolStripSeparator());

        _backgroundMenuItem = new System.Windows.Forms.ToolStripMenuItem(
            "Im Hintergrund weiterlaufen (Fenster erst zum Termin)")
        {
            CheckOnClick = true,
            Checked = _runInBackground
        };
        _backgroundMenuItem.CheckedChanged += (_, _) => SetBackgroundMode(_backgroundMenuItem.Checked);
        menu.Items.Add(_backgroundMenuItem);

        _automaticPresentationProtectionMenuItem = new System.Windows.Forms.ToolStripMenuItem(
            "Automatischen Präsentationsschutz verwenden")
        {
            CheckOnClick = true,
            Checked = _settings.PresentationProtectionEnabled,
            ToolTipText = "Windows-Vollbild- und Präsentationszustände automatisch erkennen."
        };
        _automaticPresentationProtectionMenuItem.CheckedChanged +=
            (_, _) => SetAutomaticPresentationProtection(_automaticPresentationProtectionMenuItem.Checked);
        menu.Items.Add(_automaticPresentationProtectionMenuItem);

        _manualPresentationProtectionMenuItem = new System.Windows.Forms.ToolStripMenuItem(
            "Ich präsentiere gerade – Erinnerungen zurückstellen")
        {
            CheckOnClick = true,
            Checked = _manualPresentationProtectionActive,
            ToolTipText = "Manuell aktivieren, z. B. während einer Teams-Besprechung oder Bildschirmfreigabe."
        };
        _manualPresentationProtectionMenuItem.CheckedChanged +=
            (_, _) => SetManualPresentationProtection(_manualPresentationProtectionMenuItem.Checked);
        menu.Items.Add(_manualPresentationProtectionMenuItem);
        menu.Items.Add(new System.Windows.Forms.ToolStripSeparator());

        _startupMenuItem = new System.Windows.Forms.ToolStripMenuItem("Mit Windows starten")
        {
            CheckOnClick = true,
            Checked = _settings.StartWithWindows
        };
        _startupMenuItem.CheckedChanged += (_, _) => SetStartWithWindows(_startupMenuItem.Checked);
        menu.Items.Add(_startupMenuItem);
        menu.Items.Add(new System.Windows.Forms.ToolStripSeparator());

        var exitItem = new System.Windows.Forms.ToolStripMenuItem("Beenden");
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
            Text = "Outlook Termin Assistent",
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
            ? "Hintergrundmodus beenden"
            : "Hintergrundmodus";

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
                $"Autostart konnte nicht eingerichtet werden:\n{ex.Message}",
                "Outlook Termin Assistent",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }

    private void BackgroundMode_Click(object sender, RoutedEventArgs e) =>
        SetBackgroundMode(!_runInBackground);

    private void ManualPresentationProtection_Click(object sender, RoutedEventArgs e) =>
        SetManualPresentationProtection(!_manualPresentationProtectionActive);

    private void SetAutomaticPresentationProtection(bool enabled)
    {
        if (_settings.PresentationProtectionEnabled == enabled)
        {
            return;
        }

        _settings.PresentationProtectionEnabled = enabled;
        SaveSettingsSafely("AutomaticPresentationProtection");
        UpdatePresentationProtectionState(DateTime.Now);
    }

    private void SetManualPresentationProtection(bool enabled)
    {
        if (_manualPresentationProtectionActive == enabled)
        {
            return;
        }

        _manualPresentationProtectionActive = enabled;
        if (_manualPresentationProtectionMenuItem is not null &&
            _manualPresentationProtectionMenuItem.Checked != enabled)
        {
            _manualPresentationProtectionMenuItem.Checked = enabled;
        }

        UpdatePresentationProtectionState(DateTime.Now);
    }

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
        FooterStatusText.Text = $"Erinnerung {FormatReminderLeadTime(seconds)} vor dem Termin.";
        if (!_calendarErrorActive && _currentMeeting is not null)
        {
            UpdateDashboard(DateTime.Now);
        }
    }

    private void UpdateReminderLeadDescription()
    {
        ReminderLeadDescriptionText.Text =
            $"Erinnerung {FormatReminderLeadTime(_settings.ReminderLeadTimeSeconds)} vor Beginn";
    }

    private static string FormatReminderLeadTime(int seconds)
    {
        var minutes = seconds / 60;
        return minutes == 1 ? "1 Minute" : $"{minutes} Minuten";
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
        if (!_presentationProtectionActive && _runInBackground && _trayIcon?.Visible == true)
        {
            _trayIcon.ShowBalloonTip(
                5000,
                "Outlook Termin Assistent",
                message,
                System.Windows.Forms.ToolTipIcon.Warning);
        }
    }

    private void MainWindow_SourceInitialized(object? sender, EventArgs e)
    {
        _windowHandle = new WindowInteropHelper(this).Handle;
        _source = HwndSource.FromHwnd(_windowHandle);
        _source?.AddHook(WindowMessageHook);
        _sessionNotificationsRegistered = NativeMethods.WTSRegisterSessionNotification(
            _windowHandle,
            NativeMethods.WtsNotifyForThisSession);
        if (!_sessionNotificationsRegistered)
        {
            DiagnosticsLog.Write(
                "SessionNotificationRegistrationFailed",
                detail: $"Win32Error={System.Runtime.InteropServices.Marshal.GetLastWin32Error()}");
        }

        FooterStatusText.Text =
            "Notausstieg: Strg + Shift + T (nur während eines Alarms aktiv)";
        RefreshWindowsPresentationSettingsState();
        UpdatePresentationProtectionState(DateTime.Now);
    }

    private void RefreshWindowsPresentationSettingsState()
    {
        var status = PresentationProtectionService.Query();
        _windowsPresentationSettingsActive =
            PresentationProtectionService.IsPresentationSettingsChangeActive(
                status.State,
                status.HasExternalFullscreenWindow);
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
                    "Strg + Shift + T ist belegt; der Notausstieg bleibt über den kleinen Textlink erreichbar.";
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
            return IntPtr.Zero;
        }

        if (message == NativeMethods.WmSettingChange)
        {
            // Windows sends this when Presentation Settings are toggled and
            // when the user session is locked or unlocked. QUNS_BUSY is only
            // interpreted as Presentation Settings here when no foreign
            // fullscreen window already explains the busy state.
            RefreshWindowsPresentationSettingsState();
            UpdatePresentationProtectionState(DateTime.Now);
            return IntPtr.Zero;
        }

        if (message == NativeMethods.WmWtsSessionChange)
        {
            switch (wParam.ToInt32())
            {
                case NativeMethods.WtsSessionLock:
                case NativeMethods.WtsSessionLogoff:
                case NativeMethods.WtsConsoleDisconnect:
                case NativeMethods.WtsRemoteDisconnect:
                    _windowsSessionLocked = true;
                    break;

                case NativeMethods.WtsSessionUnlock:
                case NativeMethods.WtsSessionLogon:
                case NativeMethods.WtsConsoleConnect:
                case NativeMethods.WtsRemoteConnect:
                    _windowsSessionLocked = false;
                    break;
            }

            UpdatePresentationProtectionState(DateTime.Now);
            handled = true;
        }

        return IntPtr.Zero;
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        var now = DateTime.Now;
        var presentationProtected = UpdatePresentationProtectionState(now);

        if (presentationProtected)
        {
            // Preserve a due meeting independently from the rolling Outlook query window.
            if (_currentMeeting is not null && now >= _reminderAt)
            {
                _presentationDeferredMeeting ??= _currentMeeting;
            }

            // Keep the calendar current while deferring all visible reminder activity.
            if (now >= _nextCalendarPoll)
            {
                _ = PollCalendarAsync();
            }

            if (!_calendarErrorActive && IsVisible && _currentMeeting is not null)
            {
                UpdateCountdownDisplay(_currentMeeting.StartTime - now);
            }

            return;
        }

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

        if (_presentationDeferredMeeting is not null)
        {
            var deferredMeeting = _presentationDeferredMeeting;
            _currentMeeting = deferredMeeting;
            _reminderAt = DateTime.MinValue;
            StartAlarm(deferredMeeting);
            return;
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
        FooterStatusText.Text = "Outlook-Kalender wird aktualisiert …";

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
            OutlookStatusText.Text = "Verbunden · automatische Prüfung aktiv";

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
                    FooterStatusText.Text = "Kalender erfolgreich aktualisiert.";
                    UpdateDashboard(now);
                    return;
                }

                if (_currentMeeting.EndTime > now && !_dismissedMeetingIds.Contains(_currentMeeting.EntryId))
                {
                    FooterStatusText.Text = "Outlook ist verbunden. Der aktuelle Termin wird weiterhin überwacht.";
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
                ? "Verbunden. Kein weiterer nicht erledigter Termin in den nächsten 24 Stunden."
                : "Kalender erfolgreich aktualisiert.";
            UpdateDashboard(now);
        }
        catch (InvalidOperationException ex)
        {
            DiagnosticsLog.Write("CalendarConnectionFailed", ex);
            var notifyBackground = !_calendarErrorActive;
            _calendarErrorActive = true;
            OutlookStatusDot.Fill = OutlookWarningBrush;
            OutlookStatusText.Text = "Kalenderzugriff nicht möglich";
            NextMeetingText.Text = "Outlook-Kalender nicht erreichbar";
            MeetingDetailsText.Text = FormatExceptionDetails(ex);
            SetCountdownUnavailable("WARTE AUF OUTLOOK");
            FooterStatusText.Text = "Outlook prüfen und anschließend erneut aktualisieren.";
            if (notifyBackground)
            {
                NotifyBackgroundError("Kalenderzugriff nicht möglich. Outlook-Verbindung prüfen.");
            }
        }
        catch (Exception ex)
        {
            DiagnosticsLog.Write("CalendarPollFailed", ex);
            var notifyBackground = !_calendarErrorActive;
            _calendarErrorActive = true;
            OutlookStatusDot.Fill = OutlookErrorBrush;
            OutlookStatusText.Text = "Kalenderfehler";
            NextMeetingText.Text = "Unerwarteter Kalenderfehler";
            MeetingDetailsText.Text = FormatExceptionDetails(ex);
            SetCountdownUnavailable("KALENDERFEHLER");
            FooterStatusText.Text = $"Fehler: {ex.GetType().Name} · HRESULT 0x{ex.HResult:X8}";
            if (notifyBackground)
            {
                NotifyBackgroundError("Unerwarteter Kalenderfehler. Details über das Tray-Menü anzeigen.");
            }
        }
        finally
        {
            _calendarPollInProgress = false;
        }
    }

    private bool UpdatePresentationProtectionState(DateTime now)
    {
        var windowsStatus = PresentationProtectionService.Query();
        var windowsProtectionActive =
            _settings.PresentationProtectionEnabled &&
            (_windowsSessionLocked ||
             _windowsPresentationSettingsActive ||
             windowsStatus.IsProtected);
        var protectionActive = _manualPresentationProtectionActive || windowsProtectionActive;

        if (!windowsStatus.IsAvailable)
        {
            if (!_presentationDetectionUnavailableLogged)
            {
                DiagnosticsLog.Write(
                    "PresentationProtectionDetectionUnavailable",
                    detail: $"HRESULT=0x{windowsStatus.HResult.GetValueOrDefault():X8}");
                _presentationDetectionUnavailableLogged = true;
            }
        }
        else
        {
            _presentationDetectionUnavailableLogged = false;
        }

        var reason = _manualPresentationProtectionActive
            ? "manuell aktiviert"
            : windowsProtectionActive
                ? windowsStatus.Description
                : _settings.PresentationProtectionEnabled && !windowsStatus.IsAvailable
                    ? "Windows-Erkennung nicht verfügbar – manueller Schutz verfügbar"
                    : _settings.PresentationProtectionEnabled
                        ? "automatische Erkennung aktiv"
                        : "automatische Erkennung deaktiviert";

        if (_presentationProtectionActive != protectionActive)
        {
            DiagnosticsLog.Write(
                protectionActive ? "PresentationProtectionActivated" : "PresentationProtectionReleased",
                detail: reason);
        }

        _presentationProtectionActive = protectionActive;

        var statusText = protectionActive
            ? $"Präsentationsschutz aktiv · {reason}"
            : _settings.PresentationProtectionEnabled
                ? "Präsentationsschutz bereit · automatische Erkennung aktiv"
                : "Präsentationsschutz aus · manuell aktivierbar";
        if (!string.Equals(PresentationProtectionStatusText.Text, statusText, StringComparison.Ordinal))
        {
            PresentationProtectionStatusText.Text = statusText;
        }

        ManualPresentationProtectionButton.Content = _manualPresentationProtectionActive
            ? "Präsentationsschutz beenden"
            : "Präsentation schützen";

        if (_trayIcon is not null)
        {
            _trayIcon.Text = protectionActive
                ? "Outlook Termin Assistent – Präsentationsschutz aktiv"
                : "Outlook Termin Assistent";
        }

        if (protectionActive && _alarmActive)
        {
            SuspendAlarmForPresentation(now);
        }

        return protectionActive;
    }

    private void SuspendAlarmForPresentation(DateTime now)
    {
        if (_currentMeeting is not null)
        {
            _presentationDeferredMeeting = _currentMeeting;
        }

        SetEmergencyHotKeyEnabled(false);
        _alarmActive = false;
        _nextAlarmAt = DateTime.MinValue;
        _nextFocusAttemptAt = DateTime.MinValue;
        _overlays.CloseAll();

        FooterStatusText.Text =
            "Erinnerung zurückgestellt. Sie wird nach Ende des Präsentationsschutzes erneut angezeigt.";
        if (_currentMeeting is not null)
        {
            UpdateDashboard(now);
        }

        if (_runInBackground)
        {
            HideToTray();
        }
    }

    private void StartAlarm(Meeting meeting)
    {
        if (UpdatePresentationProtectionState(DateTime.Now))
        {
            _presentationDeferredMeeting = meeting;
            FooterStatusText.Text =
                "Erinnerung zurückgestellt. Präsentationsschutz ist aktiv; der Termin bleibt vorgemerkt.";
            return;
        }

        _presentationDeferredMeeting = null;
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
            ? $"Erinnerung aktiv auf {monitorCount} Monitor(en). Notausstieg: Strg + Shift + T."
            : $"Erinnerung aktiv auf {monitorCount} Monitor(en). Notausstieg über Textlink verfügbar.";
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
        _presentationDeferredMeeting = null;
        _settings.SnoozedMeetingEntryId = _currentMeeting.EntryId;
        _settings.SnoozedUntilLocal = DateTime.Now.Add(delay);
        _reminderAt = _settings.SnoozedUntilLocal.Value;
        SaveSettingsSafely("Snooze");
        _overlays.CloseAll();
        _nextCalendarPoll = DateTime.Now.AddSeconds(5);
        FooterStatusText.Text = $"Erinnerung um {delay.TotalMinutes:0} Minute(n) verschoben.";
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
        _presentationDeferredMeeting = null;
        _overlays.CloseAll();
        _currentMeeting = null;
        _nextCalendarPoll = DateTime.MinValue;
        FooterStatusText.Text = "Termin-Erinnerung bestätigt.";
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
            FooterStatusText.Text = "Einstellungen konnten nicht gespeichert werden. Details stehen im Diagnoseprotokoll.";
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
        _presentationDeferredMeeting = null;
        _overlays.CloseAll();
        _currentMeeting = null;
        _nextCalendarPoll = DateTime.MinValue;
        FooterStatusText.Text = "Notausstieg verwendet – der aktuelle Alarm wurde beendet.";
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
            DiagnosticsLog.Write("MeetingLinkOpenFailed", ex);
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

    private async void Refresh_Click(object sender, RoutedEventArgs e)
    {
        _nextCalendarPoll = DateTime.MinValue;
        await PollCalendarAsync();
    }

    private void UpdateDashboard(DateTime now)
    {
        if (_currentMeeting is null)
        {
            NextMeetingText.Text = "Kein bevorstehender Termin";
            MeetingDetailsText.Text = "Outlook ist verbunden. Der Assistent prüft die kommenden 24 Stunden automatisch.";
            SetCountdownUnavailable("BEREIT FÜR DEN NÄCHSTEN TERMIN");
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
                ? "(keine Fehlermeldung geliefert)"
                : current.Message.Trim();
            var label = depth == 0 ? "Fehlertyp" : "Innere Ausnahme";

            details.Add($"{label}: {typeName}");
            details.Add($"Meldung: {message}");
            details.Add($"HRESULT: 0x{current.HResult:X8}");

            current = current.InnerException;
            depth++;
        }

        if (exception.InnerException is null)
        {
            details.Add("Keine innere Ausnahme vorhanden.");
        }

        return string.Join(Environment.NewLine, details);
    }

    private void UpdateCountdownDisplay(TimeSpan remaining)
    {
        var overdue = remaining.TotalSeconds < 0;
        CountdownText.Text = FormatCountdown(remaining);
        CountdownStateText.Text = overdue ? "ÜBERFÄLLIG" : "BIS ZUM MEETING";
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
        if (_sessionNotificationsRegistered && _windowHandle != IntPtr.Zero)
        {
            NativeMethods.WTSUnRegisterSessionNotification(_windowHandle);
            _sessionNotificationsRegistered = false;
        }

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