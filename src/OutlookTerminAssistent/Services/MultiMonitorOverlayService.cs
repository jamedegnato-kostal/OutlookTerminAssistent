using System.Windows.Forms;
using OutlookTerminAssistent.Models;
using OutlookTerminAssistent.Views;

namespace OutlookTerminAssistent.Services;

internal sealed class MultiMonitorOverlayService
{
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

        // Show secondary displays first and the primary display last.
        var screens = Screen.AllScreens.OrderBy(screen => screen.Primary).ToArray();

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
    }
}
