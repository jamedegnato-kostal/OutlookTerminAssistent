# Rust migration plan

## Objective

Replace the existing C#/.NET 10, WPF and WinForms application with a native Rust Windows desktop application while preserving the behavior currently implemented and tested. Work is isolated to the `rust` branch. This migration does not publish releases or modify `main` or `english`.

## Architecture

| Concern | Rust implementation |
|---|---|
| Windows desktop UI | eframe / egui |
| Outlook automation | COM Automation through `wincom` and the Windows API |
| COM apartment | One long-lived dedicated STA worker thread |
| Domain model | Plain Rust data types, independent of COM |
| Settings | Serde JSON in the user's local application data directory |
| Diagnostics | Local rotating log; no meeting content or URLs |
| Meeting URLs | Strict HTTPS host/path validation for Teams, Zoom and Webex |
| Reminder engine | Pure Rust functions with unit tests |
| Branding | Centralized KOSTAL blue and gray palette |

COM interfaces are apartment-bound. The worker creates and uses Outlook COM objects on the same STA thread and sends only owned Rust data to the UI thread. COM pointers never cross into the UI thread.

## Milestones

### Phase 1 – Core and Outlook proof of integration

- [x] Add a Rust crate and Windows CI workflow.
- [x] Add a domain model, reminder-time calculation and tests.
- [x] Add strict Teams, Zoom and Webex link extraction and tests.
- [x] Add settings persistence and dismissed-item normalization.
- [x] Add a local rotating diagnostics log.
- [x] Add an eframe/egui dashboard using the approved palette.
- [x] Add a dedicated COM STA worker and a first read of the default Outlook calendar.
- [ ] Verify COM behavior against real classic Outlook profiles and recurring appointments.
- [ ] Complete Windows CI compilation and resolve all compiler/test findings.

### Phase 2 – Match the existing reminder behavior

- [x] Add multi-monitor dimmer and synchronized reminder viewport windows (physical display validation remains open).
- [x] Register emergency exit Ctrl + Shift + T only while an alarm is active (Windows runtime validation remains open).
- [x] Add periodic focus requests to active overlay viewports without low-level hooks.
- [ ] Add taskbar attention fallback when Windows denies foreground activation.
- [ ] Add robust display and DPI change handling.
- [x] Persist snooze and dismissed-item state across restarts.
- [x] Add system tray icon, background mode and HKCU startup registration.
- [x] Add a named Windows single-instance mutex.

### Phase 3 – Reliability and parity

- [x] Add a per-STA OLE IMessageFilter with bounded 250 ms retries (maximum 15 seconds) for rejected/busy calls; live Outlook validation remains open.
- [ ] Verify recurring appointment exceptions, edits, cancellations, deletions and timezone/DST transitions.
- [ ] Preserve scan bounds and avoid reading large appointment bodies except for selected candidates.
- [ ] Add tests for overlapping appointments, wake-from-sleep and wall-clock changes.
- [ ] Run side-by-side behavior checks against the current C# implementation.

### Phase 4 – Replace the legacy implementation

- [ ] Remove the C# project and WPF/WinForms code only after parity is demonstrated.
- [x] Update the Rust migration documentation and add an unsigned Windows-x64 GitHub Actions build artifact (no GitHub Release).
- [ ] Remove legacy release automation from the Rust branch only after the release strategy is finalized.
- [ ] Build and inspect the single-file Windows x64 artifact.
- [ ] Perform manual tests on the target Windows system with classic Outlook and multiple monitors.
- [ ] Review signing and release configuration. No release is part of this migration step.

## Security and privacy invariants

- Never log appointment subject, location, body text, attendee details or meeting URLs.
- Never auto-join a meeting. Open a validated link only after an explicit user action.
- Do not imitate or bypass UAC or Windows Secure Desktop.
- Do not install global low-level input hooks or disable system shortcuts.
- Keep all COM object use on the owning STA thread.
- Do not silently fall back to new Outlook or a Microsoft Graph sign-in flow.

## Current limitations

This milestone is intentionally incomplete. The dashboard reads the next eligible default-calendar meeting through classic Outlook COM and displays it. The reminder engine and link validator have unit tests, but the UI does not yet execute the complete alarm workflow. Multi-monitor overlay, tray/background behavior, emergency hotkey and basic restart persistence now have first implementations. Physical multi-monitor behavior, Windows hotkey registration, tray event handling and live Outlook COM operation are not yet validated. Periodic overlay focus requests and a repeating Windows system warning sound are implemented. The native tray context menu supports show, background-mode toggle and exit. Taskbar attention fallback, display/DPI change handling, and live Outlook COM behavior under mailbox synchronization and RPC rejection still needs validation. Do not treat this branch as a daily-use replacement or distribute its binaries.
