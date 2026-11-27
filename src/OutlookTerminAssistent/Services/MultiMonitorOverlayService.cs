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
        Action snooze20,
        Action snooze60,
        Action dismiss,
        Action emergencyExit)
    {
        CloseAll();

        var screens = Screen.AllScreens.OrderBy(screen => screen.Primary).ToArray();

        // First place a translucent shade on each monitor. These windows catch normal
        // clicks on the covered desktop without disabling system shortcuts.
        foreach (var screen in screens)
        {
            var dimmer = new ScreenDimmerForm(screen);
            _dimmers.Add(dimmer);
            dimmer.Show();
        }

        // Then show a compact, opaque-enough dialog centered on each monitor.
        foreach (var screen in screens)
        {
            var form = new ReminderOverlayForm(
                screen, meeting, join, snooze20, snooze60, dismiss, emergencyExit);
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
