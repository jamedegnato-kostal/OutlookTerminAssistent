# Changelog

## 0.10.9 — 2026-12-04

### Security and privacy
- Meeting-link candidates are parsed as URIs. Only HTTPS URLs using the standard port and an approved provider host and path are accepted.
- Teams links must use exactly `teams.microsoft.com`. Zoom and Webex links may use their base domain or a genuine subdomain; look-alike domains, URI user information and non-standard ports are rejected.
- If Outlook's `EntryID` is missing, the global Outlook appointment ID and start time are used as the identity. If neither ID is available, the calendar item is skipped. Appointment subjects are never stored as fallback identifiers.

### Robustness
- The Outlook enumeration cursor advances only after the current COM object has been released. An item without a usable identity no longer moves the cursor prematurely inside the `try` block.
- Regex match timeouts are handled as an unrecognized meeting link, so a problematic appointment description cannot abort the calendar scan.
- Link scanning continues after a rejected candidate, allowing a later valid Teams, Zoom or Webex link to be found.

### Tests and repository
- Regression tests cover supported provider hosts, look-alike domains, invalid URI variants and a valid Teams link after a rejected look-alike link.
- Dedicated tests cover privacy-conscious Outlook item identity resolution.
- EditorConfig rules, commit-signing guidance and contribution rules were added or updated.
- The public security policy, protection of local signing material and automatic cleanup of obsolete work branches are documented.

## 0.10.8 — 2026-12-04

- Removed presentation protection, Windows/full-screen/session detection and the manual protection switches.
- Refined the dashboard and reminder dialog for readability, with clearer hierarchy and more consistent spacing.
- Kept the KOSTAL wordmark on white surfaces in the dashboard, multi-monitor reminder and previews.
- Removed Windows session notifications and related interop calls.
- Updated the dashboard preview, README, product specification and technical documentation to match the actual feature set.
- Recorded Microsoft Graph as a possible future, optional approach for Teams presentation status.

## 0.10.7 — 2026-12-04

- Added scalable SVG design previews for the dashboard and multi-monitor meeting reminder.
- Embedded the previews in the README and documented them in `docs/UI_PREVIEW.md`.
- Clearly marked sample appointments and countdown values as static illustrations, not live screenshots.
- No changes to application runtime behavior, Outlook integration or reminder logic.

## 0.10.6 — 2026-12-04

- Improved presentation-state classification and full-screen window coverage detection.
- Added handling for Windows presentation settings, session locks and remote-session changes.
- Added regression tests for ambiguous busy states and full-screen coverage.
- Updated the dashboard and multi-monitor reminder with a clearer KOSTAL visual hierarchy.

## 0.10.5 — 2026-12-04

- Reworked the dashboard with a clearer next-meeting area and live countdown.
- Replaced glass-like transparency, decorative gradients and strong shadows with light surfaces, subtle borders and moderate corner radii.
- Separated reminder timing and presentation protection into distinct areas.
- Aligned the multi-monitor reminder with the dashboard and improved its keyboard focus indicator.

## 0.10.4 — 2026-12-01

- Removed the background, border and rounded container around the KOSTAL wordmark in the dashboard.
- Kept the logo image transparent and unchanged; layout and reminder behavior were not modified.

## 0.10.3 — 2026-12-01

- Reduced per-second UI work by separating countdown updates from static meeting details.
- Reused WPF status brushes and WinForms fonts.
- Reused the Outlook application, MAPI session and calendar folder on a dedicated STA thread while refreshing the Items collection per scan.
- Excluded all-day appointments in the Outlook filter.
- Added phase-specific timing diagnostics without logging calendar contents.
- Improved meeting-link detection tests and enabled ReadyToRun for both Windows x64 publish variants.

## 0.10.2 — 2026-12-01

- Added the local KOSTAL wordmark to the multi-monitor reminder.
- Loaded the logo from an embedded local resource, with no external network dependency.
- Preserved the existing light layout, large countdown and four reminder actions.

## 0.10.1 — 2026-12-01

- Added the supplied KOSTAL wordmark locally to the repository and application header.
- Redesigned the application icon as a calendar with an integrated clock and included multiple Windows icon sizes.
- Updated the repository banner, README and visual guidelines.
- Kept the official KOSTAL blue and gray values unchanged.

## 0.10.0 — 2026-11-30

- Unified product identity across executable metadata, mutex, main window, tray menu and reminder overlay.
- Removed “KOSTAL Edition” as a product label; the application remains an independent development.
- Persisted dismissed appointment instances and snooze times across restarts.
- Rebuilt active multi-monitor overlays after display topology changes.
- Added local diagnostic logging for Outlook item and settings failures.
- Added automated tests for reminder timing and snooze behavior.
- Added CI build and test steps before publishing the Windows packages.

## 0.9.0 — 2026-11-30

- Applied the defined KOSTAL blue and gray palette across the dashboard, countdown, meeting overlay and multi-monitor dimmer.
- Added an independent calendar app icon, keyboard focus states and improved action sizing.
- Improved settings persistence and single-instance protection.
- Updated the repository banner and documentation.

## 0.8.0 — 2026-11-30

- Reduced Outlook calendar scan work by reading appointment bodies and meeting links only for the next pending and currently monitored appointments.
- Avoided per-second updates to hidden dashboard elements in tray mode.
- Reused frozen countdown brushes and reduced unnecessary overlay updates.
- Clarified the status when no further pending appointments are available within the next 24 hours.

All user-visible changes are documented by version. Internal refactoring and repository-only maintenance are included only when they affect user behavior or project maintenance.
