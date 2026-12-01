using System.Text.RegularExpressions;

namespace OutlookTerminAssistent.Services;

internal static partial class MeetingLinkExtractor
{
    private const string MeetingUrlPattern =
        @"https://(?:teams\.microsoft\.com/(?:l/meetup-join|meet)/|[\w.-]*zoom\.us/(?:j|wc)/|[\w.-]*webex\.com/meet/)[^\s<>""']+";

    // The .NET regex source generator emits the matcher at build time.
    // Keep the existing case-insensitive behavior and 250 ms safety timeout.
    [GeneratedRegex(MeetingUrlPattern, RegexOptions.IgnoreCase, 250)]
    private static partial Regex MeetingUrlRegex();

    public static string? Extract(string? body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return null;
        }

        var match = MeetingUrlRegex().Match(body);
        return match.Success ? match.Value.TrimEnd('.', ',', ';', ')', ']') : null;
    }
}
