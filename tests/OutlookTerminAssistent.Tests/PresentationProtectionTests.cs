using OutlookTerminAssistent.Services;
using Xunit;

namespace OutlookTerminAssistent.Tests;

public sealed class PresentationProtectionTests
{
    [Theory]
    [InlineData((int)UserNotificationState.NotPresent, true)]
    [InlineData((int)UserNotificationState.Busy, true)]
    [InlineData((int)UserNotificationState.RunningD3dFullScreen, true)]
    [InlineData((int)UserNotificationState.PresentationMode, true)]
    public void DefersRemindersForProtectedWindowsStates(int rawState, bool expected)
    {
        var state = (UserNotificationState)rawState;
        Assert.Equal(expected, PresentationProtectionService.ShouldDeferReminder(state));
    }

    [Fact]
    public void DoesNotTreatOwnReminderOverlayAsAFullscreenBusyApplication()
    {
        Assert.False(PresentationProtectionService.ShouldDeferReminder(
            UserNotificationState.Busy,
            ownReminderOverlayVisible: true));
    }

    [Theory]
    [InlineData((int)UserNotificationState.NotPresent)]
    [InlineData((int)UserNotificationState.RunningD3dFullScreen)]
    [InlineData((int)UserNotificationState.PresentationMode)]
    public void KeepsRealProtectedStatesActiveWhileOwnOverlayIsVisible(int rawState)
    {
        var state = (UserNotificationState)rawState;
        Assert.True(PresentationProtectionService.ShouldDeferReminder(
            state,
            ownReminderOverlayVisible: true));
    }

    [Fact]
    public void DefersBusyStateBeforeAnyReminderOverlayIsShown()
    {
        Assert.True(PresentationProtectionService.ShouldDeferReminder(
            UserNotificationState.Busy,
            ownReminderOverlayVisible: false));
    }

    [Theory]
    [InlineData((int)UserNotificationState.AcceptsNotifications)]
    [InlineData((int)UserNotificationState.QuietTime)]
    [InlineData((int)UserNotificationState.App)]
    public void AllowsRemindersForOtherWindowsStates(int rawState)
    {
        var state = (UserNotificationState)rawState;
        Assert.False(PresentationProtectionService.ShouldDeferReminder(state));
    }
}
