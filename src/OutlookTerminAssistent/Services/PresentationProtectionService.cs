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
    int? HResult);

internal static class PresentationProtectionService
{
    public static PresentationProtectionResult Query(bool ownReminderOverlayVisible = false)
    {
        try
        {
            var hResult = NativeMethods.SHQueryUserNotificationState(out var rawState);
            if (hResult < 0)
            {
                return new PresentationProtectionResult(
                    false,
                    false,
                    null,
                    "Windows-Präsentationsstatus konnte nicht abgefragt werden.",
                    hResult);
            }

            var state = (UserNotificationState)rawState;
            return new PresentationProtectionResult(
                true,
                ShouldDeferReminder(state, ownReminderOverlayVisible),
                state,
                Describe(state),
                null);
        }
        catch (Exception ex) when (
            ex is DllNotFoundException or EntryPointNotFoundException or BadImageFormatException)
        {
            return new PresentationProtectionResult(
                false,
                false,
                null,
                "Windows-Präsentationsstatus ist nicht verfügbar.",
                ex.HResult);
        }
    }

    internal static bool ShouldDeferReminder(UserNotificationState state) =>
        ShouldDeferReminder(state, ownReminderOverlayVisible: false);

    internal static bool ShouldDeferReminder(
        UserNotificationState state,
        bool ownReminderOverlayVisible)
    {
        // Our own topmost, full-monitor dimmer can make Windows report QUNS_BUSY.
        // An external fullscreen/presentation state is checked before we create
        // the overlays. While our overlay is visible, don't let it self-suppress.
        if (ownReminderOverlayVisible && state == UserNotificationState.Busy)
        {
            return false;
        }

        return state is UserNotificationState.NotPresent
            or UserNotificationState.Busy
            or UserNotificationState.RunningD3dFullScreen
            or UserNotificationState.PresentationMode;
    }

    private static string Describe(UserNotificationState state) => state switch
    {
        UserNotificationState.NotPresent => "Windows-Sitzung gesperrt oder nicht aktiv",
        UserNotificationState.Busy => "Vollbildanwendung oder Windows-Präsentation",
        UserNotificationState.RunningD3dFullScreen => "Exklusive Vollbildanwendung",
        UserNotificationState.PresentationMode => "Windows-Präsentationsmodus",
        UserNotificationState.AcceptsNotifications => "Windows erlaubt Benachrichtigungen",
        UserNotificationState.QuietTime => "Windows-Ruhezeit",
        UserNotificationState.App => "Windows-App aktiv",
        _ => "Unbekannter Windows-Benachrichtigungsstatus"
    };
}
