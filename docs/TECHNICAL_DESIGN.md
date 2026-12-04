# Technical design — Outlook Meeting Assistant

## Goal and supported platform

- Language/runtime: C# on .NET 10 for Windows
- Main window: WPF
- Reminder windows and screen dimmers: WinForms
- Calendar access: Outlook Object Model (COM), only through an already running classic Outlook instance
- Target: Windows 10/11 x64 and classic Outlook for Windows
- Not supported: new Outlook for Windows and Outlook on the web

The application does not start Outlook and does not create a new MAPI profile. It attaches to the registered `Outlook.Application` instance in the Windows Running Object Table.

## Architecture

### Startup and process lifecycle

- The WPF main window is created immediately.
- Outlook COM initialization is deferred to a background task so the first window render does not wait for Outlook.
- A long-lived STA dispatcher with a Windows message pump serializes all Outlook Object Model calls.
- The main window uses a DispatcherTimer with a one-second interval for the countdown and reminder scheduling.
- In hidden tray mode, invisible dashboard text is not rewritten every second; calendar polling and reminder scheduling continue.
- A local mutex named `Local\OutlookTerminAssistent` prevents multiple application instances.

### OutlookCalendarService

- First checks whether `OUTLOOK.EXE` is running.
- Connects to the running COM instance through `CLSIDFromProgID` and `GetActiveObject`.
- Retries delayed ROT registration (`MK_E_UNAVAILABLE`) for up to eight seconds in 250 ms intervals.
- Opens the default calendar in the MAPI namespace.
- Sorts by `[Start]`, enables `IncludeRecurrences` and filters to the requested time window.
- Passes time filters to Outlook using the local Windows date/time format.
- Scans the next 24 hours and includes the previous three minutes for appointments that have already started.
- Limits traversal to a maximum of 200 items per scan.
- Materializes only the earliest pending appointment and, if a different appointment is already being monitored, an updated copy of that appointment.
- Reads the potentially large Outlook appointment body and any meeting link found in it only for those maximum two appointments.
- Skips individual calendar items that are unavailable or cannot be converted; logs them locally without subject, location, body or meeting link.
- If the normal `EntryID` is missing, uses `GlobalAppointmentID` together with the start time as the identity. If both IDs are missing, the item is skipped; an appointment subject is never used as a persistent identifier.
- Logs when the 200-item limit is reached, because later appointments in a busy calendar may otherwise fall outside the scan.
- Explicitly releases COM references.
- Polls the calendar every 15 seconds and prevents concurrent scans.

### Outlook COM robustness

- An OLE Message Filter handles temporary server-busy and call-rejected responses.
- Calls are retried every 250 ms for up to 15 seconds.
- All COM calls remain on the same STA thread; a new COM thread is not created for every poll.
- The Message Filter is reset after the calendar call.
- Critical COM errors are displayed with the affected stage and HRESULT and are logged locally.
- This architecture does not replace tests with real Outlook profiles and production Microsoft 365 synchronization.

### MeetingLinkExtractor

- Detects Microsoft Teams, Zoom and Webex join links in the Outlook appointment body.
- Parses candidates as URIs and accepts them only when HTTPS, the standard port and an approved URL path format are used.
- Teams links must use exactly the host `teams.microsoft.com`. Zoom and Webex links must belong to their base domain or a genuine subdomain with a DNS label boundary; look-alike domains are rejected.
- Links containing URI user information or non-standard ports are not offered as supported meeting links.
- No automatic meeting join takes place. A detected link is opened only after the user deliberately selects “Join meeting”.

### Reminder scheduling and persisted state

- Configurable lead time: 1, 2, 5, 10, 15 or 30 minutes.
- Reminder sound repeats every five seconds while the reminder is active.
- The application requests foreground activation every two seconds during the alarm.
- Snooze: one or five minutes.
- Dismissed appointment instances are stored locally in user settings. The list is limited to 256 entries.
- Recurring occurrences are distinguished by Outlook item ID and start time.
- A snooze stores the associated appointment instance and local time. After restart, the snooze is applied only to that appointment instance.
- Reminder-time calculation is implemented in a separate, automatically tested class.
- Overlapping meetings and multiple staged reminders per appointment are not yet fully implemented.

### MultiMonitorOverlayService

- Creates one borderless dimmer window and one synchronized reminder window for each detected `Screen.AllScreens` monitor.
- Windows are displayed as topmost and intercept normal mouse interaction on the covered monitors.
- Foreground activation is coordinated across monitors.
- If Windows blocks foreground activation, the reminder sound and activation retries continue.
- Windows display topology changes are detected through `SystemEvents.DisplaySettingsChanged`. Active dimmers and reminder windows are rebuilt on the WPF UI thread using the new monitor list.
- UAC Secure Desktop, Ctrl+Alt+Delete, Task Manager and protected system surfaces are neither imitated nor bypassed.

### FocusManager and emergency exit

- The application requests normal Windows window activation through documented window functions.
- If Windows blocks foreground activation, it also requests a taskbar flashing notification.
- The global emergency shortcut Ctrl + Shift + T is registered only during an active alarm and released afterwards.
- If the shortcut is already in use, the clickable emergency-exit action remains available in the reminder window.
- No global low-level keyboard or mouse hooks are installed.

## Settings, diagnostics and background mode

User settings are stored locally at:

`%LOCALAPPDATA%\OutlookTerminAssistent\settings.json`

Stored values:
- `RunInBackground`
- `StartWithWindows`
- `ReminderLeadTimeSeconds`
- `DismissedMeetingIds` (maximum 256 IDs)
- `SnoozedMeetingEntryId`
- `SnoozedUntilLocal`

Optional Windows startup uses the per-user registry path `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` and does not require administrator privileges.

Settings are first written to a temporary file in the same directory, flushed to disk and then atomically replaced. Invalid JSON is backed up under a timestamped filename before defaults are loaded. Versioned configuration migration is still open.

The diagnostic log is stored at `%LOCALAPPDATA%\OutlookTerminAssistent\logs\application.log`. It stores categories, timestamps, exception types and HRESULT values. Calendar data such as subject, location, body and meeting URLs must not be written to this log. The log file is limited to 512 KB; the previous file is retained as `.1`.

## Visual identity

The application uses a central `BrandPalette` class with the defined blue and gray values. Original color values remain unchanged; derived colors are used only for interaction states and readable text contrast. The product remains an independent development by Jeff Amedegnato, intended for use at KOSTAL. No official KOSTAL release or approval is claimed.

Color and contrast rules are documented in [VISUAL_IDENTITY.md](VISUAL_IDENTITY.md). The app icon is an independent calendar icon, not an official corporate logo.

## Build and distribution

- Windows x64, single-file publish.
- The fast-start package requires the .NET 10 Desktop Runtime x64.
- The self-contained package includes the .NET runtime.
- CI builds both variants, runs automated tests, signs them and verifies the Authenticode signatures.
- Without a publicly trusted certificate, Windows may still display “Unknown Publisher” or a SmartScreen warning.
- A release is created from the matching workflow artifact and release notes after a successful build on `main`.

## Known limitations and next technical steps

1. Current automated tests cover deterministic reminder-time and snooze calculation as well as meeting-link detection.
2. COM access is limited to the default calendar; additional accounts and shared calendars remain open.
3. New, changed, cancelled and deleted appointments and recurring exceptions must be tested with real Outlook profiles.
4. Overlapping meetings and multiple reminder stages remain open.
5. The settings file does not yet have a schema version or migration.
6. Sleep/resume, clock changes and extended synchronization interruptions require target-device tests.
7. Monitor changes, different DPI scales and focus behavior must be validated on real Windows hardware.

A successful CI build confirms compilation, publishing and automated tests. It does not prove that Outlook COM works on a specific user's PC.
