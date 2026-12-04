using System.Runtime.InteropServices;

namespace OutlookTerminAssistent.Interop;

internal static class NativeMethods
{
    internal const int WmHotKey = 0x0312;
    internal const int WmSettingChange = 0x001A;
    internal const int WmWtsSessionChange = 0x02B1;
    internal const int EmergencyHotKeyId = 0x4A31;
    internal const uint ModControl = 0x0002;
    internal const uint ModShift = 0x0004;
    internal const uint ModNoRepeat = 0x4000;
    internal const uint VkT = 0x54;
    internal const int SwRestore = 9;

    internal const int WtsSessionLogon = 0x5;
    internal const int WtsSessionLogoff = 0x6;
    internal const int WtsSessionLock = 0x7;
    internal const int WtsSessionUnlock = 0x8;
    internal const int WtsConsoleConnect = 0x1;
    internal const int WtsConsoleDisconnect = 0x2;
    internal const int WtsRemoteConnect = 0x3;
    internal const int WtsRemoteDisconnect = 0x4;
    internal const int WtsNotifyForThisSession = 0;

    [DllImport("shell32.dll", ExactSpelling = true)]
    internal static extern int SHQueryUserNotificationState(out int state);

    [DllImport("wtsapi32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool WTSRegisterSessionNotification(IntPtr hWnd, int flags);

    [DllImport("wtsapi32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool WTSUnRegisterSessionNotification(IntPtr hWnd);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool RegisterHotKey(IntPtr hWnd, int id, uint modifiers, uint virtualKey);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool BringWindowToTop(IntPtr hWnd);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool ShowWindow(IntPtr hWnd, int command);

    [DllImport("user32.dll")]
    internal static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool FlashWindowEx(ref FlashWindowInfo info);

    [StructLayout(LayoutKind.Sequential)]
    internal struct FlashWindowInfo
    {
        public uint Size;
        public IntPtr HWnd;
        public uint Flags;
        public uint Count;
        public uint Timeout;
    }
}
