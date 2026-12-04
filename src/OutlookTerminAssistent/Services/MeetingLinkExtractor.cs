using System.Text.RegularExpressions;

namespace OutlookTerminAssistent.Services;

internal static partial class MeetingLinkExtractor
{
    // Match candidate HTTPS URLs first, then validate the parsed URI. This avoids
    // accepting look-alike hostnames merely because they contain a provider name.
    private const string CandidateUrlPattern = @"https://[^\s<>""']+";

    // The .NET regex source generator emits the matcher at build time.
    // Keep case-insensitive matching and the existing 250 ms safety timeout.
    [GeneratedRegex(CandidateUrlPattern, RegexOptions.IgnoreCase, 250)]
    private static partial Regex CandidateUrlRegex();

    public static string? Extract(string? body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return null;
        }

        try
        {
            foreach (Match match in CandidateUrlRegex().Matches(body))
            {
                var candidate = match.Value.TrimEnd('.', ',', ';', ')', ']');
                if (!Uri.TryCreate(candidate, UriKind.Absolute, out var uri) ||
                    !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) ||
                    !uri.IsDefaultPort ||
                    !string.IsNullOrEmpty(uri.UserInfo))
                {
                    continue;
                }

                var host = uri.IdnHost;
                var path = uri.AbsolutePath;

                var isTeams = string.Equals(
                                  host,
                                  "teams.microsoft.com",
                                  StringComparison.OrdinalIgnoreCase) &&
                              (path.StartsWith("/l/meetup-join/", StringComparison.OrdinalIgnoreCase) ||
                               path.StartsWith("/meet/", StringComparison.OrdinalIgnoreCase));

                var isZoom = IsHostOrSubdomainOf(host, "zoom.us") &&
                             (path.StartsWith("/j/", StringComparison.OrdinalIgnoreCase) ||
                              path.StartsWith("/wc/", StringComparison.OrdinalIgnoreCase));

                var isWebex = IsHostOrSubdomainOf(host, "webex.com") &&
                              path.StartsWith("/meet/", StringComparison.OrdinalIgnoreCase);

                if (isTeams || isZoom || isWebex)
                {
                    return candidate;
                }
            }
        }
        catch (RegexMatchTimeoutException)
        {
            // A pathological appointment body must not block calendar polling.
            return null;
        }

        return null;
    }

    private static bool IsHostOrSubdomainOf(string host, string domain) =>
        string.Equals(host, domain, StringComparison.OrdinalIgnoreCase) ||
        host.EndsWith("." + domain, StringComparison.OrdinalIgnoreCase);
}
