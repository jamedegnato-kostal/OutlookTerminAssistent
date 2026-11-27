using System.Windows.Forms;
using OutlookTerminAssistent.Interop;

namespace OutlookTerminAssistent.Services;

internal static class FocusManager
{
    public static bool RequestForeground(Form window)
    {
        if (window.IsDisposed || !window.IsHandleCreated)
        {
            return false;
        }

        if (window.WindowState == FormWindowState.Minimized)
        {
            window.WindowState = FormWindowState.Normal;
        }

        window.TopMost = true;
        window.BringToFront();
        window.Activate();

        var handle = window.Handle;
        NativeMethods.ShowWindow(handle, NativeMethods.SwRestore);
        NativeMethods.BringWindowToTop(handle);

        var activated = NativeMethods.SetForegroundWindow(handle);
        var isForeground = NativeMethods.GetForegroundWindow() == handle;

        if (!activated || !isForeground)
        {
            var flash = new NativeMethods.FlashWindowInfo
            {
                Size = (uint)System.Runtime.InteropServices.Marshal.SizeOf<NativeMethods.FlashWindowInfo>(),
                HWnd = handle,
                Flags = 0x00000003 | 0x0000000C,
                Count = 5,
                Timeout = 0
            };
            NativeMethods.FlashWindowEx(ref flash);
        }

        return isForeground;
    }
}
