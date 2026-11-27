using System.Text.RegularExpressions;

namespace OutlookTerminAssistent.Services;

internal static class MeetingLinkExtractor
{
    private static readonly Regex MeetingUrlRegex = new(
        @"https://(?:teams\.microsoft\.com/(?:l/meetup-join|meet)/|[\w.-]*zoom\.us/(?:j|wc)/|[\w.-]*webex\.com/meet/)[^\s<>""']+",
        RegexOptions.IgnoreCase | RegexOptions.Compiled,
        TimeSpan.FromMilliseconds(250));

    public static string? Extract(string? body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return null;
        }

        var match = MeetingUrlRegex.Match(body);
        return match.Success ? match.Value.TrimEnd('.', ',', ';', ')', ']') : null;
    }
}
