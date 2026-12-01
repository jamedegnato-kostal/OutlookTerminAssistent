using OutlookTerminAssistent.Services;
using Xunit;

namespace OutlookTerminAssistent.Tests;

public sealed class MeetingLinkExtractorTests
{
    [Theory]
    [InlineData(
        "Join: https://teams.microsoft.com/l/meetup-join/19%3ameeting_abc",
        "https://teams.microsoft.com/l/meetup-join/19%3ameeting_abc")]
    [InlineData(
        "Join: https://us02web.zoom.us/j/123456789?pwd=ABC",
        "https://us02web.zoom.us/j/123456789?pwd=ABC")]
    [InlineData(
        "Join: https://company.webex.com/meet/alex",
        "https://company.webex.com/meet/alex")]
    public void ExtractsSupportedMeetingUrls(string body, string expected)
    {
        Assert.Equal(expected, MeetingLinkExtractor.Extract(body));
    }

    [Fact]
    public void TrimsTrailingSentencePunctuation()
    {
        const string expected = "https://company.webex.com/meet/alex";

        Assert.Equal(
            expected,
            MeetingLinkExtractor.Extract($"Bitte teilnehmen: {expected}."));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Kein unterstützter Meeting-Link vorhanden.")]
    [InlineData("https://example.com/meet/alex")]
    public void ReturnsNullWhenNoSupportedMeetingUrlExists(string? body)
    {
        Assert.Null(MeetingLinkExtractor.Extract(body));
    }

    [Fact]
    public void MatchesSupportedUrlHostsWithoutCaseSensitivity()
    {
        const string expected = "HTTPS://COMPANY.WEBEX.COM/MEET/ALEX";

        Assert.Equal(expected, MeetingLinkExtractor.Extract(expected));
    }
}
