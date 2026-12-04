# Outlook Meeting Assistant v0.10.5

## KOSTAL visual design
- Restructured the dashboard with a clearer hierarchy for the next meeting and live countdown.
- Replaced glass-like transparency, decorative gradients and strong shadows with light surfaces, subtle borders and moderate corner radii.
- Arranged reminder timing and presentation protection as separate functional areas.
- Reused central KOSTAL color resources in WPF while keeping the official blue and gray values unchanged.
- Aligned the multi-monitor reminder with the dashboard, using an opaque surface, moderate corner radii and a visible keyboard focus border.

## Presentation protection
- Added detection of Windows presentation mode, full-screen applications and locked or inactive sessions.
- Deferred due reminders while protection was active and triggered them after protection ended.
- Added manual activation from the dashboard and notification area, particularly for Teams/Zoom screen sharing.
- Added unit tests for Windows notification-state classification.

## Scope
- No changes to Outlook calendar access, reminder timing, snooze behavior, meeting-link actions or emergency exit.
