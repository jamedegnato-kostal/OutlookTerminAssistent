using OutlookTerminAssistent.Services;
using Xunit;

namespace OutlookTerminAssistent.Tests;

public sealed class PresentationProtectionTests
{
    [Theory]
    [InlineData(UserNotificationState.NotPresent, true)]
    [InlineData(UserNotificationState.Busy, true)]
    [InlineData(UserNotificationState.RunningD3dFullScreen, true)]
    [InlineData(UserNotificationState.PresentationMode, true)]
    public void DefersRemindersForProtectedWindowsStates(
        UserNotificationState state,
        bool expected)
    {
        Assert.Equal(expected, PresentationProtectionService.ShouldDeferReminder(state));
    }

    [Theory]
    [InlineData(UserNotificationState.AcceptsNotifications)]
    [InlineData(UserNotificationState.QuietTime)]
    [InlineData(UserNotificationState.App)]
    public void AllowsRemindersForOtherWindowsStates(UserNotificationState state)
    {
        Assert.False(PresentationProtectionService.ShouldDeferReminder(state));
    }
}
