# Startup behavior, performance and background mode

## Performance improvements

- The Outlook scan no longer reads the potentially large appointment body for every calendar item. It reads the body only for the next pending appointment and the appointment currently being monitored.
- Hidden tray mode no longer writes dashboard text every second.
- WPF countdown brushes are frozen and reused; the reminder window updates its status only when the appointment crosses its start time.
- Outlook is not initialized in the window constructor. The main window is rendered first; the COM connection is established asynchronously afterwards on a long-lived STA dispatcher.

## Fast startup

Outlook initialization is kept out of the synchronous window constructor:

- The WPF main window is created and displayed first.
- The long-lived Outlook STA dispatcher is initialized by a background task during the first calendar scan.
- Calendar retrieval continues asynchronously, so the first render does not wait for an Outlook COM connection.
- Creating the Outlook STA thread does not block the synchronous WPF window constructor.
- The release provides a framework-dependent fast-start single EXE and a portable self-contained single EXE.

The self-contained single EXE uses `IncludeNativeLibrariesForSelfExtract=true`. Native .NET runtime libraries are extracted from the bundle to `%TEMP%\.net` before managed application code and therefore before the WPF window can start. Deferring Outlook STA initialization alone was therefore not enough to significantly speed up visible process startup.

The framework-dependent fast-start EXE still bundles the app into one EXE, but uses the .NET 10 Desktop Runtime installed on Windows and does not bundle the native runtime itself. This avoids unpacking the native .NET runtime during application startup. The .NET 10 Desktop Runtime x64 must be installed once. The fully self-contained EXE remains available as a portable alternative.

ReadyToRun is enabled for both release publish variants (`PublishReadyToRun=true`):

- .NET assemblies are additionally precompiled into native ReadyToRun images during publishing. This reduces JIT work at process startup and in code paths executed for the first time.
- The option applies only to release publish steps; debug and normal build outputs remain unchanged.
- Trade-offs include larger EXE files and longer publish times. ReadyToRun does not eliminate JIT entirely.
- No speed improvement is claimed until cold and warm starts have been measured on the target PC. The sizes of both EXE files are available in the GitHub Actions build log.

The application remains on .NET 10, WPF/WinForms and classic Outlook COM. NativeAOT, Server GC, fixed ThreadPool minimums and blanket use of `Span<T>`/`ArrayPool<T>` are not enabled without evidence: most ThreadPool recommendations concern server workloads, and allocation-focused memory techniques should follow an allocation profile. `dotnet-counters` and `dotnet-trace` are more appropriate for runtime analysis than unmeasured micro-optimizations.

## Background mode

The **Keep running in the background** button hides the main dashboard in the Windows notification area. The app remains active, keeps the Outlook STA dispatcher alive and checks the calendar every 15 seconds.

The notification-area context menu offers:

- **Show window**: open the dashboard manually.
- **Keep running in the background**: toggle background mode.
- **Start with Windows**: add or remove the entry under `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`. Enabling this option also enables background mode.
- **Exit**: fully close the process.

When background mode is enabled, the dashboard is initialized at startup without a visible window. At the selected lead time (1, 2, 5, 10, 15 or 30 minutes), the assistant displays the dashboard and starts the multi-monitor reminder windows. After snooze, dismissal or emergency exit, the app returns to the notification area.

Closing the window while background mode is active only hides the application. Selecting **Exit** in the tray context menu actually terminates the process.

## Settings and reminder state

User settings are stored at:

`%LOCALAPPDATA%\OutlookTerminAssistent\settings.json`

The file contains background mode, startup behavior and reminder lead time. It also stores recently dismissed appointment instances (maximum 256 IDs), plus an active snooze time and the associated Outlook appointment ID. These states survive an application restart.

Settings are written to a temporary file in the same directory and then atomically replaced. Invalid JSON is moved to a timestamped backup before defaults are loaded. Schema versioning and automatic migrations remain open.

The local mutex `Local\OutlookTerminAssistent` prevents multiple application instances. If the app is started a second time, a notice appears and the second process exits.

## Diagnostic log

The technical log is stored at:

`%LOCALAPPDATA%\OutlookTerminAssistent\logs\application.log`

It records technical categories, timestamps, exception types and HRESULT values, but no appointment subjects, message bodies, locations or meeting links. The file is limited to 512 KB; the previous log is retained as `.1`.

## Configurable reminder

The reminder lead time can be set to 1, 2, 5, 10, 15 or 30 minutes. The selection is saved and restored after a restart. Changing it while an appointment is being monitored recalculates the reminder time; an alarm that is already active is not reset. Snooze for one or five minutes applies only to the relevant appointment instance.

## Measurements after installation

For a useful before/after comparison, measure several cold starts and warm starts separately. Also measure time to the first visible UI separately from time to the first successful calendar response. This prevents Outlook connection time from being incorrectly reported as window startup time. Cold start, Outlook COM connection and first successful calendar scan must be measured independently.
