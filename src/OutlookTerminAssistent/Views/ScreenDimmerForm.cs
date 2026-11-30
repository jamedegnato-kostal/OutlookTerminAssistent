using System.Drawing;
using System.Windows.Forms;

namespace OutlookTerminAssistent.Views;

/// <summary>
/// A normal translucent desktop overlay. It softens the background while keeping
/// the user's desktop context visible. It does not emulate or access UAC Secure Desktop.
/// </summary>
internal sealed class ScreenDimmerForm : Form
{
    public ScreenDimmerForm(Screen screen)
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        Bounds = screen.Bounds;
        ShowInTaskbar = false;
        TopMost = true;
        BackColor = Color.FromArgb(19, 34, 26);
        Opacity = 0.46;
        DoubleBuffered = true;
    }
}
