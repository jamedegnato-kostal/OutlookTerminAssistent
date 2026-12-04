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
    [InlineData(
        "Join: https://zoom.us/j/123456789",
        "https://zoom.us/j/123456789")]
    [InlineData(
        "Join: https://webex.com/meet/alex",
        "https://webex.com/meet/alex")]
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

    [Theory]
    [InlineData("https://attackerzoom.us/j/123456789")]
    [InlineData("https://attackerwebex.com/meet/alex")]
    [InlineData("https://zoom.us.attacker.example/j/123456789")]
    [InlineData("https://company.webex.com.attacker.example/meet/alex")]
    [InlineData("https://teams.microsoft.com.attacker.example/l/meetup-join/token")]
    [InlineData("https://company.webex.com:444/meet/alex")]
    [InlineData("https://user@company.webex.com/meet/alex")]
    [InlineData("https://us02web.zoom.us/other/123456789")]
    public void RejectsLookAlikeHostsAndUnsupportedUris(string body)
    {
        Assert.Null(MeetingLinkExtractor.Extract(body));
    }

    [Fact]
    public void ContinuesSearchingAfterAnUnsupportedLookAlikeUrl()
    {
        const string expected = "https://teams.microsoft.com/l/meetup-join/token";
        const string body = "Fake link: https://attackerzoom.us/j/1 " +
                            "Valid link: https://teams.microsoft.com/l/meetup-join/token";

        Assert.Equal(expected, MeetingLinkExtractor.Extract(body));
    }

    [Fact]
    public void MatchesSupportedUrlHostsWithoutCaseSensitivity()
    {
        const string expected = "HTTPS://COMPANY.WEBEX.COM/MEET/ALEX";

        Assert.Equal(expected, MeetingLinkExtractor.Extract(expected));
    }
}
