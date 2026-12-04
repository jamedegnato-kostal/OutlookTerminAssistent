using System.Drawing;
using System.Runtime.InteropServices;

namespace OutlookTerminAssistent.Services;

/// <summary>
/// Detects real full-monitor windows owned by other processes.
/// The current process is excluded so the reminder's own dimmer/forms
/// cannot make the presentation detector suppress its alarm.
/// </summary>
internal static class FullscreenWindowDetector
{
    private const uint MonitorDefaultToNearest = 2;
    private static readonly uint CurrentProcessId = (uint)Environment.ProcessId;

    public static bool HasExternalFullscreenWindow()
    {
        var found = false;
        EnumWindows((window, _) =>
        {
            if (IsExternalFullscreenWindow(window))
            {
                found = true;
                return false;
            }

            return true;
        }, IntPtr.Zero);

        return found;
    }

    internal static bool CoversMonitor(Rectangle windowBounds, Rectangle monitorBounds, int tolerance = 8)
    {
        if (windowBounds.Width <= 0 || windowBounds.Height <= 0 ||
            monitorBounds.Width <= 0 || monitorBounds.Height <= 0)
        {
            return false;
        }

        return windowBounds.Left <= monitorBounds.Left + tolerance &&
               windowBounds.Top <= monitorBounds.Top + tolerance &&
               windowBounds.Right >= monitorBounds.Right - tolerance &&
               windowBounds.Bottom >= monitorBounds.Bottom - tolerance;
    }

    private static bool IsExternalFullscreenWindow(IntPtr window)
    {
        if (window == IntPtr.Zero || !IsWindowVisible(window) || IsIconic(window))
        {
            return false;
        }

        _ = GetWindowThreadProcessId(window, out var processId);
        if (processId == 0 || processId == CurrentProcessId)
        {
            return false;
        }

        if (!GetWindowRect(window, out var windowRect))
        {
            return false;
        }

        var monitor = MonitorFromWindow(window, MonitorDefaultToNearest);
        if (monitor == IntPtr.Zero)
        {
            return false;
        }

        var monitorInfo = new MonitorInfo
        {
            Size = (uint)Marshal.SizeOf<MonitorInfo>()
        };
        if (!GetMonitorInfo(monitor, ref monitorInfo))
        {
            return false;
        }

        var windowBounds = Rectangle.FromLTRB(
            windowRect.Left,
            windowRect.Top,
            windowRect.Right,
            windowRect.Bottom);
        var monitorBounds = Rectangle.FromLTRB(
            monitorInfo.Monitor.Left,
            monitorInfo.Monitor.Top,
            monitorInfo.Monitor.Right,
            monitorInfo.Monitor.Bottom);

        return CoversMonitor(windowBounds, monitorBounds);
    }

    private delegate bool EnumWindowsCallback(IntPtr window, IntPtr lParam);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool EnumWindows(EnumWindowsCallback callback, IntPtr lParam);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool IsWindowVisible(IntPtr window);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool IsIconic(IntPtr window);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetWindowRect(IntPtr window, out NativeRect rectangle);

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);

    [DllImport("user32.dll")]
    private static extern IntPtr MonitorFromWindow(IntPtr window, uint flags);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetMonitorInfo(IntPtr monitor, ref MonitorInfo monitorInfo);

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeRect
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MonitorInfo
    {
        public uint Size;
        public NativeRect Monitor;
        public NativeRect Work;
        public uint Flags;
    }
}
