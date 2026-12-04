# Outlook Meeting Assistant v0.10.9

## Security and privacy

- Meeting-link candidates are parsed as URIs and accepted only when they use HTTPS, the standard port and an approved provider host and URL path.
- Teams links must use exactly the host `teams.microsoft.com`. Zoom and Webex links may use the respective base domain or a genuine subdomain.
- Look-alike external domains, misleading subdomain constructions, URI user information, non-standard ports and unsupported paths are rejected.
- If Outlook's normal `EntryID` is missing, the global Outlook appointment ID and start time are used as the identity. If both IDs are missing, the item is skipped. Appointment subjects are never used as persistent fallback identifiers.

## Robustness

- The Outlook enumeration cursor advances only after the current COM object has been released. Missing appointment identities no longer cause premature cursor movement inside the `try` block.
- Regex match timeouts in meeting-link detection are caught and treated as an unrecognized meeting link. A problematic appointment description can no longer abort the calendar scan.
- Link scanning continues after a rejected candidate, so a later valid Teams, Zoom or Webex link can still be found.

## Tests and repository

- Regression tests cover supported provider hosts, look-alike domains, invalid URI variants and a valid Teams link after a rejected look-alike link.
- Privacy-conscious Outlook identity resolution has dedicated tests.
- README, roadmap, changelog and technical design now reflect the security and feature baseline.
- Commit signing, contribution rules and protection of local signing material are documented.

## Unchanged

- Classic Outlook calendar access, lead time, countdown, test reminder, snooze, multi-monitor reminder, explicit-click meeting-link actions and emergency exit.
- No presentation protection, Microsoft Graph sign-in or Windows/full-screen detection.

## Downloads

- **Self-contained:** `OutlookTerminAssistent-0.10.9-win-x64-self-contained.exe` — no separate .NET installation required.
- **Fast-start:** `OutlookTerminAssistent-0.10.9-win-x64-fast-start-dotnet10.exe` — requires the .NET 10 Desktop Runtime for Windows x64.

Both Windows x64 single-file packages are attached to the GitHub release automatically after a successful Windows build and test run. CI creates and verifies the Authenticode signatures.
