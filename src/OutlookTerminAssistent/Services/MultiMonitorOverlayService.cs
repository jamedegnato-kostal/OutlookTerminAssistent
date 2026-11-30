using System.Windows.Forms;
using OutlookTerminAssistent.Models;
using OutlookTerminAssistent.Views;

namespace OutlookTerminAssistent.Services;

internal sealed class MultiMonitorOverlayService
{
    private readonly List<ScreenDimmerForm> _dimmers = [];
    private readonly List<ReminderOverlayForm> _forms = [];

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
        CloseAll();

        var screens = Screen.AllScreens.OrderByDescending(screen => screen.Primary).ToArray();

        // The translucent forest-green layer softens the desktop without attempting
        // to reproduce or access the Windows UAC secure desktop.
        foreach (var screen in screens)
        {
            var dimmer = new ScreenDimmerForm(screen);
            _dimmers.Add(dimmer);
            dimmer.Show();
        }

        // The reminder card itself stays high-contrast and readable above the glass layer.
        foreach (var screen in screens)
        {
            var form = new ReminderOverlayForm(
                screen, meeting, join, snooze1, snooze5, dismiss, emergencyExit, emergencyHotKeyAvailable);
            _forms.Add(form);
            form.Show();
        }

        RequestForegroundAll();
    }

    public void UpdateCountdown(DateTime now)
    {
        foreach (var form in _forms.Where(form => !form.IsDisposed))
        {
            form.UpdateCountdown(now);
        }
    }

    public void RequestForegroundAll()
    {
        foreach (var form in _forms.Where(form => !form.IsDisposed))
        {
            FocusManager.RequestForeground(form);
        }
    }

    public void CloseAll()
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