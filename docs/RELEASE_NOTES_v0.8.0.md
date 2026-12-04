# Outlook Meeting Assistant v0.8.0

## Performance
- Reduced calendar scan work by reading appointment bodies and meeting links only for the next pending appointment and the appointment currently being monitored.
- Avoided per-second updates to hidden dashboard elements in tray mode.
- Reused frozen countdown brushes and reduced unnecessary color and font allocations.

## Quality
- Clarified the status message when no further pending appointments are available in the next 24 hours.
- Removed duplicate font creation in the reminder window.
