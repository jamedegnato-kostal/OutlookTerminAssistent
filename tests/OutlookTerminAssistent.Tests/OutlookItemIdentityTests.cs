using OutlookTerminAssistent.Services;
using Xunit;

namespace OutlookTerminAssistent.Tests;

public sealed class OutlookItemIdentityTests
{
    [Fact]
    public void PrefersEntryIdWhenAvailable()
    {
        Assert.Equal(
            "entry-id",
            OutlookItemIdentity.Resolve("entry-id", "global-id"));
    }

    [Fact]
    public void UsesGlobalAppointmentIdWhenEntryIdIsMissing()
    {
        Assert.Equal(
            "global-id",
            OutlookItemIdentity.Resolve(null, "global-id"));
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("", " ")]
    [InlineData(" ", null)]
    public void ReturnsNullWhenBothOutlookIdentifiersAreMissing(
        string? entryId,
        string? globalAppointmentId)
    {
        Assert.Null(OutlookItemIdentity.Resolve(entryId, globalAppointmentId));
    }
}
