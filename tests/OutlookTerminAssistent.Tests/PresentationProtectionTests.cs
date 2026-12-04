using System.Drawing;
using OutlookTerminAssistent.Services;
using Xunit;

namespace OutlookTerminAssistent.Tests;

public sealed class PresentationProtectionTests
{
    [Theory]
    [InlineData((int)UserNotificationState.NotPresent)]
    [InlineData((int)UserNotificationState.RunningD3dFullScreen)]
    [InlineData((int)UserNotificationState.PresentationMode)]
    public void DefersRemindersForExplicitWindowsPresentationStates(int rawState)
    {
        Assert.True(PresentationProtectionService.ShouldDeferReminder((UserNotificationState)rawState));
    }

    [Fact]
    public void TreatsBusyAsPresentationSettingsOnlyAfterASettingChangeWithoutExternalFullscreen()
    {
        Assert.True(PresentationProtectionService.IsPresentationSettingsChangeActive(
            UserNotificationState.Busy,
            externalFullscreenWindowDetected: false));
    }

    [Fact]
    public void DoesNotTreatBusyAsPresentationSettingsWhenAnExternalFullscreenWindowExplainsIt()
    {
        Assert.False(PresentationProtectionService.IsPresentationSettingsChangeActive(
            UserNotificationState.Busy,
            externalFullscreenWindowDetected: true));
    }

    [Fact]
    public void DoesNotTreatOtherNotificationStatesAsPresentationSettingsChanges()
    {
        Assert.False(PresentationProtectionService.IsPresentationSettingsChangeActive(
            UserNotificationState.AcceptsNotifications,
            externalFullscreenWindowDetected: false));
    }

    [Fact]
    public void DoesNotTreatGenericBusyStateAsProofOfPresentation()
    {
        Assert.False(PresentationProtectionService.ShouldDeferReminder(
            UserNotificationState.Busy,
            externalFullscreenWindowDetected: false));
    }

    [Fact]
    public void DefersBusyStateWhenAnExternalFullscreenWindowIsDetected()
    {
        Assert.True(PresentationProtectionService.ShouldDeferReminder(
            UserNotificationState.Busy,
            externalFullscreenWindowDetected: true));
    }

    [Fact]
    public void ExternalFullscreenWindowIsAnIndependentProtectionSignal()
    {
        Assert.True(PresentationProtectionService.ShouldDeferReminder(
            UserNotificationState.AcceptsNotifications,
            externalFullscreenWindowDetected: true));
    }

    [Theory]
    [InlineData((int)UserNotificationState.AcceptsNotifications)]
    [InlineData((int)UserNotificationState.QuietTime)]
    [InlineData((int)UserNotificationState.App)]
    [InlineData((int)UserNotificationState.Busy)]
    public void AllowsNonPresentationWindowsStatesWithoutFullscreenWindow(int rawState)
    {
        Assert.False(PresentationProtectionService.ShouldDeferReminder((UserNotificationState)rawState));
    }

    [Fact]
    public void FullscreenBoundsCoverTheMonitor()
    {
        Assert.True(FullscreenWindowDetector.CoversMonitor(
            new Rectangle(1920, 0, 1920, 1080),
            new Rectangle(1920, 0, 1920, 1080)));
    }

    [Fact]
    public void MaximizedWindowThatLeavesTaskbarAreaIsNotFullscreen()
    {
        Assert.False(FullscreenWindowDetector.CoversMonitor(
            new Rectangle(0, 0, 1920, 1040),
            new Rectangle(0, 0, 1920, 1080)));
    }

    [Fact]
    public void SmallWindowIsNotFullscreen()
    {
        Assert.False(FullscreenWindowDetector.CoversMonitor(
            new Rectangle(100, 100, 1200, 800),
            new Rectangle(0, 0, 1920, 1080)));
    }
}
