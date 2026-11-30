using System.Drawing;
using System.Windows.Forms;

namespace OutlookTerminAssistent.Views;

/// <summary>
/// Translucent full-monitor shade. It dims the current desktop but does not emulate
/// or access the Windows UAC secure desktop.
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
        BackColor = Color.FromArgb(13, 30, 21);
        Opacity = 0.56;
        DoubleBuffered = true;
    }
}