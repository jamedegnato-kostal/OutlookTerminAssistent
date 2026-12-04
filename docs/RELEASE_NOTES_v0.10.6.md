# Outlook Meeting Assistant v0.10.6

## Presentation detection and test reminder
- No longer treated the ambiguous QUNS_BUSY state alone as proof of presentation.
- Detected visible full-screen windows from other processes by their monitor coverage; excluded the application's own windows so its reminder dimmer could not dismiss its own alarm.
- Re-evaluated presentation and session settings immediately after WM_SETTINGCHANGE notifications.
- Added handling for session lock/unlock and console or remote-session changes through WTSRegisterSessionNotification.
- Added regression tests for ambiguous busy states, external full-screen windows and monitor coverage.
- Kept the manual protection switch as the reliable option for Teams/Zoom screen sharing that Windows cannot reliably identify as a presentation.

## Interface
- Improved the dashboard hierarchy with a light meeting area, dark-blue countdown panel and distinct settings sections.
- Preserved the KOSTAL blue and gray palette and the local wordmark.
- Refined the multi-monitor reminder with a clearer KOSTAL accent line, high-contrast countdown and calmer surface layout.
- Corrected spacing and footer alignment in the next-meeting card.
