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
            OutlookItemIdentity.Resolve("entry-id", "global-id", 638999999999999999));
    }

    [Fact]
    public void UsesGlobalAppointmentIdAndOccurrenceStartWhenEntryIdIsMissing()
    {
        Assert.Equal(
            "global-id|638999999999999999",
            OutlookItemIdentity.Resolve(null, "global-id", 638999999999999999));
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("", " ")]
    [InlineData(" ", null)]
    public void ReturnsNullWhenBothOutlookIdentifiersAreMissing(
        string? entryId,
        string? globalAppointmentId)
    {
        Assert.Null(OutlookItemIdentity.Resolve(entryId, globalAppointmentId, 638999999999999999));
    }
}
