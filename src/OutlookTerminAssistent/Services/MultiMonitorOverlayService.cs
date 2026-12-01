using System.Threading;
using System.Windows.Forms;
using System.Windows.Threading;
using Microsoft.Win32;
using OutlookTerminAssistent.Models;
using OutlookTerminAssistent.Views;

namespace OutlookTerminAssistent.Services;

internal sealed class MultiMonitorOverlayService : IDisposable
{
    private readonly List<ScreenDimmerForm> _dimmers = [];
    private readonly List<ReminderOverlayForm> _forms = [];
    private readonly Dispatcher _dispatcher;
    private Meeting? _meeting;
    private Action? _join;
    private Action? _snooze1;
    private Action? _snooze5;
    private Action? _dismiss;
    private Action? _emergencyExit;
    private bool _emergencyHotKeyAvailable;
    private bool _disposed;
    private int _refreshScheduled;

    public MultiMonitorOverlayService()
    {
        _dispatcher = Dispatcher.CurrentDispatcher;
        SystemEvents.DisplaySettingsChanged += OnDisplaySettingsChanged;
    }

    public bool IsVisible => _forms.Any(form => !form.IsDisposed && form.Visible);

    public void Show(
        Meeting meeting,
        Action join,
        Action snooze1,
        Action snooze5,
        Action dismiss,
        Action emergencyExit,
        bool emergencyHotKeyAvailable)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        _meeting = meeting;
        _join = join;
        _snooze1 = snooze1;
        _snooze5 = snooze5;
        _dismiss = dismiss;
        _emergencyExit = emergencyExit;
        _emergencyHotKeyAvailable = emergencyHotKeyAvailable;

        RenderOnCurrentScreens();
    }

    public void UpdateCountdown(DateTime now)
    {
        // This runs once per second while a reminder is active. A simple indexed
        // loop avoids creating a LINQ iterator on every countdown tick.
        for (var index = 0; index < _forms.Count; index++)
        {
            var form = _forms[index];
            if (!form.IsDisposed)
            {
                form.UpdateCountdown(now);
            }
        }
    }

    public void RequestForegroundAll()
    {
        for (var index = 0; index < _forms.Count; index++)
        {
            var form = _forms[index];
            if (!form.IsDisposed)
            {
                FocusManager.RequestForeground(form);
            }
        }
    }

    public void CloseAll()
    {
        _meeting = null;
        _join = null;
        _snooze1 = null;
        _snooze5 = null;
        _dismiss = null;
        _emergencyExit = null;
        CloseVisuals();
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        SystemEvents.DisplaySettingsChanged -= OnDisplaySettingsChanged;
        CloseAll();
    }

    private void OnDisplaySettingsChanged(object? sender, EventArgs e)
    {
        if (_disposed || _meeting is null || Interlocked.Exchange(ref _refreshScheduled, 1) != 0)
        {
            return;
        }

        try
        {
            _dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
            {
                Interlocked.Exchange(ref _refreshScheduled, 0);
                if (!_disposed && _meeting is not null)
                {
                    DiagnosticsLog.Write("DisplayTopologyChanged", detail: "Refreshing active reminder overlays.");
                    RenderOnCurrentScreens();
                }
            }));
        }
        catch (InvalidOperationException ex)
        {
            Interlocked.Exchange(ref _refreshScheduled, 0);
            DiagnosticsLog.Write("DisplayTopologyRefreshFailed", ex);
        }
    }

    private void RenderOnCurrentScreens()
    {
        CloseVisuals();
        if (_meeting is null)
        {
            return;
        }

        var screens = Screen.AllScreens
            .OrderByDescending(screen => screen.Primary)
            .ToArray();

        foreach (var screen in screens)
        {
            var dimmer = new ScreenDimmerForm(screen);
            _dimmers.Add(dimmer);
            dimmer.Show();
        }

        foreach (var screen in screens)
        {
            var form = new ReminderOverlayForm(
                screen,
                _meeting,
                _join!,
                _snooze1!,
                _snooze5!,
                _dismiss!,
                _emergencyExit!,
                _emergencyHotKeyAvailable);
            _forms.Add(form);
            form.Show();
        }

        RequestForegroundAll();
    }

    private void CloseVisuals()
    {
        foreach (var form in _forms.ToArray())
        {
            if (!form.IsDisposed)
            {
                form.CloseSafely();
            }
        }
        _forms.Clear();

        foreach (var dimmer in _dimmers.ToArray())
        {
            if (!dimmer.IsDisposed)
            {
                dimmer.Close();
            }
        }
        _dimmers.Clear();
    }
}
