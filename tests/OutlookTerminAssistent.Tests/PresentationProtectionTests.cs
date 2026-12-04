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
