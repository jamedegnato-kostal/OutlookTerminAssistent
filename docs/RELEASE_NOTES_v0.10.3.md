# Outlook Meeting Assistant v0.10.3

## Performance and calendar retrieval
- Separated countdown updates from static meeting details to avoid unnecessary UI updates every second.
- Reused WPF status brushes and WinForms fonts; reduced unnecessary LINQ enumeration in overlay loops.
- Reused the Outlook application, MAPI session and calendar folder on a dedicated STA thread while refreshing the Items collection for each scan.
- Excluded all-day appointments in the Outlook filter.
- Added phase-specific timing diagnostics without logging calendar contents.

## Meeting-link detection and quality
- Moved meeting-link detection to .NET GeneratedRegex.
- Added automated tests for Teams, Zoom, Webex, punctuation, casing and invalid input.

## Build and distribution
- Enabled ReadyToRun for both Windows x64 publish variants to reduce JIT work at startup.
- Kept the self-contained and fast-start single-file packages as separate options.
- No measurable startup improvement is claimed until it is compared on a target PC.
