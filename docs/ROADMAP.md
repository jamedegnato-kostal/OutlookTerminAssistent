# Roadmap — Outlook Meeting Assistant

## Implemented through version 0.10.9

- [x] Independent repository and clear technical separation from the inspiration project
- [x] C#/.NET 10 Windows application with WPF dashboard and WinForms overlays
- [x] Connection only to an already running classic Outlook instance
- [x] Long-lived STA dispatcher for Outlook COM calls and OLE Message Filter
- [x] Calendar scan across a 24-hour window with bounded traversal
- [x] Multi-monitor dimmer and reminder windows on all detected displays
- [x] Active overlays are rebuilt after Windows display topology changes
- [x] Countdown, repeating reminder sound, foreground retry and emergency exit
- [x] Teams, Zoom and Webex meeting-link detection; joining requires an explicit click
- [x] Snooze for 1 or 5 minutes and dismiss an appointment
- [x] Dismissed appointment instances stored locally (maximum 256 entries)
- [x] Snooze times persist across restarts and remain associated with their appointment instance
- [x] Configurable lead time of 1, 2, 5, 10, 15 or 30 minutes
- [x] Tray background mode and per-user Windows startup
- [x] Atomic persistence of user settings
- [x] Invalid settings files are backed up before defaults are loaded
- [x] Privacy-conscious local diagnostic log without calendar subjects, bodies or meeting links
- [x] Consistent product identity in executable metadata, windows, tray and resources
- [x] Two Windows x64 single-EXE variants: fast-start with .NET 10 Desktop Runtime and self-contained
- [x] CI build, Authenticode signing and signature verification
- [x] Automated tests for reminder timing and snooze calculation
- [x] Blue and gray visual system for the intended KOSTAL usage context
- [x] Independent calendar application icon without the corporate wordmark
- [x] Local KOSTAL wordmark included in the repository and application header
- [x] Multi-resolution calendar-clock application icon and editable SVG source
- [x] Repository banner and visual guidelines
- [x] KOSTAL wordmark added to the multi-monitor reminder
- [x] Consistent branding in the dashboard and reminder card without a “KOSTAL Edition” product label
- [x] Repository presentation updated with project banner, documentation and release downloads
- [x] Presentation protection removed from the application and tray; no Windows/full-screen detection or Microsoft Graph sign-in in v0.10.8
- [x] Meeting-link hosts and URL paths strictly validated after URI parsing; look-alike domains, user information and non-standard ports are rejected
- [x] Missing Outlook `EntryID` handled through `GlobalAppointmentID` and start time; items without either identity are skipped
- [x] COM enumeration cursor advances only after releasing the current Outlook object
- [x] Regex timeout during meeting-link detection is handled safely
- [x] Regression tests for meeting-link validation and Outlook identity resolution
- [x] Git commit signing, repository conventions and protection of local signing files documented
- [x] Work branches are automatically cleaned up after PR completion; `main` remains the permanent project branch

## Priority 1 — Stability on real target devices

These items require hands-on testing on Windows with classic Outlook. A successful CI build alone is not sufficient.

- [ ] Test Microsoft 365 classic Outlook with the actual user profile
- [ ] Verify new, changed, cancelled and deleted appointments during operation
- [ ] Verify recurring appointments, exceptions and individually rescheduled occurrences
- [ ] Test local time, time-zone changes and daylight-saving transitions
- [ ] Test Outlook restart, account changes and extended synchronization interruptions
- [ ] Test sleep, hibernation and resume when a reminder becomes due
- [ ] Test monitor docking/undocking, resolution and DPI scaling changes
- [ ] Test foreground activation, taskbar fallback and full-screen applications with browsers, Teams and Office
- [ ] Measure a full workday under a busy calendar, including memory and CPU usage

## Priority 2 — Automated quality assurance

- [ ] Put calendar access behind a testable interface; keep Outlook COM as an adapter
- [ ] Expand unit tests for appointment identity, dismissal, snooze and reminder timing
- [ ] Add tests for recurring and single appointments and rescheduling
- [ ] Add tests for time zones, daylight saving and delayed timer ticks
- [ ] Add tests for missing or invalid settings and settings migration
- [ ] Add integration tests with simulated Outlook responses
- [ ] Provide reproducible diagnostic data without subjects, bodies or confidential calendar content
- [ ] Test persisted reminder state and settings migration behavior

## Priority 3 — Product capabilities

- [ ] Multiple staged reminders per appointment and escalation levels
- [ ] Detect and prioritize overlapping meetings
- [ ] Select multiple calendars and additional Outlook accounts
- [ ] Settings page for sound, volume, repetition, focus and overlay behavior
- [ ] Calendar/connection status with clear recovery actions
- [ ] Signed installer and optional managed deployment
- [ ] Update approach with a documented rollback path
- [ ] Version the configuration schema and provide migrations
- [ ] Optionally evaluate Teams presentation protection exclusively through Microsoft Graph (`availability=DoNotDisturb` and `activity=Presenting`); requires a work or school account and delegated `Presence.Read`, without Windows or full-screen fallbacks

## Next release step

Version 0.10.9 is published automatically after a successful Windows build on `main`. The next version should follow only after the prioritized stability and quality-assurance work is completed and should include its own release notes. The build pipeline publishes both Windows x64 single-EXE variants after a successful build on `main`. Before wider use, complete the outstanding hands-on tests with classic Outlook, multiple monitors, docking and different DPI settings.

## Core acceptance criteria

An appointment is detected reliably. In multi-monitor mode, synchronized reminder windows appear on all normal desktop displays. Normal clicks on covered applications are intercepted. If Windows blocks foreground activation or a protected system surface takes priority, the application respects those boundaries and uses its fallbacks. The user can always use the emergency exit or deliberately join or snooze.

A successful CI build confirms compilation and automated tests; it does not replace a live test with a real Outlook profile.
