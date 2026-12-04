using OutlookTerminAssistent.Interop;

namespace OutlookTerminAssistent.Services;

internal enum UserNotificationState
{
    NotPresent = 1,
    Busy = 2,
    RunningD3dFullScreen = 3,
    PresentationMode = 4,
    AcceptsNotifications = 5,
    QuietTime = 6,
    App = 7
}

internal readonly record struct PresentationProtectionResult(
    bool IsAvailable,
    bool IsProtected,
    UserNotificationState? State,
    string Description,
    int? HResult,
    bool HasExternalFullscreenWindow);

internal static class PresentationProtectionService
{
    public static PresentationProtectionResult Query()
    {
        UserNotificationState? state = null;
        int? hResult = null;
        var isAvailable = false;

        try
        {
            var result = NativeMethods.SHQueryUserNotificationState(out var rawState);
            if (result >= 0)
            {
                state = (UserNotificationState)rawState;
                isAvailable = true;
            }
            else
            {
                hResult = result;
            }
        }
        catch (Exception ex) when (
            ex is DllNotFoundException or EntryPointNotFoundException or BadImageFormatException)
        {
            hResult = ex.HResult;
        }

        // QUNS_BUSY is deliberately not trusted on its own: Windows uses it for
        // both presentation settings and any full-screen application. The
        // independent window check excludes our own reminder/dimmer process.
        var externalFullscreenDetected = FullscreenWindowDetector.HasExternalFullscreenWindow();
        var isProtected = externalFullscreenDetected ||
                          state is UserNotificationState.NotPresent
                              or UserNotificationState.RunningD3dFullScreen
                              or UserNotificationState.PresentationMode;

        var description = externalFullscreenDetected
            ? "Vollbildfenster einer anderen Anwendung erkannt"
            : state is { } knownState
                ? Describe(knownState)
                : "Windows-Präsentationsstatus ist nicht verfügbar.";

        return new PresentationProtectionResult(
            isAvailable,
            isProtected,
            state,
            description,
            hResult,
            externalFullscreenDetected);
    }

    internal static bool IsPresentationSettingsChangeActive(
        UserNotificationState? state,
        bool externalFullscreenWindowDetected) =>
        state == UserNotificationState.Busy && !externalFullscreenWindowDetected;

    internal static bool ShouldDeferReminder(UserNotificationState state) =>
        state is UserNotificationState.NotPresent
            or UserNotificationState.RunningD3dFullScreen
            or UserNotificationState.PresentationMode;

    internal static bool ShouldDeferReminder(
        UserNotificationState state,
        bool externalFullscreenWindowDetected) =>
        externalFullscreenWindowDetected || ShouldDeferReminder(state);

    private static string Describe(UserNotificationState state) => state switch
    {
        UserNotificationState.NotPresent => "Windows-Sitzung gesperrt oder nicht aktiv",
        UserNotificationState.Busy => "Windows meldet einen allgemeinen Busy-Zustand",
        UserNotificationState.RunningD3dFullScreen => "Exklusive Direct3D-Vollbildanwendung",
        UserNotificationState.PresentationMode => "Windows-Präsentationseinstellungen aktiv",
        UserNotificationState.AcceptsNotifications => "Windows erlaubt Benachrichtigungen",
        UserNotificationState.QuietTime => "Windows-Ruhezeit",
        UserNotificationState.App => "Windows-App aktiv",
        _ => "Unbekannter Windows-Benachrichtigungsstatus"
    };
}
