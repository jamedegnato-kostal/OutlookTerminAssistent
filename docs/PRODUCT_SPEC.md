# Product requirements

## 1. User problem

Outlook's standard reminder can be missed when it appears behind the application currently in use or is not sufficiently noticeable. As a result, users may join meetings late or miss them entirely.

The assistant should reduce this risk by notifying users in advance and actively requesting attention shortly before a meeting starts.

## 2. Target platform

- Primary target: Windows 10/11 and classic Outlook for Microsoft 365 (desktop).
- Calendar access must work with the actually signed-in Outlook/Microsoft 365 profile.
- Other Outlook variants are supported only after separate validation.

## 3. Must-have requirements (MVP)

### Calendar
- Detect appointments in the default calendar.
- Handle new, changed, cancelled and deleted appointments correctly.
- Handle recurring appointments without duplicates.
- Exclude all-day appointments from meeting reminders by default.
- Respect local time, time zones and daylight-saving time.

### Reminder and alarm engine
- Support multiple advance reminders per appointment.
- Configure reminder rules centrally and transparently.
- Display a countdown to the start time and an overdue state.
- Support snooze in seconds and minutes.
- Prevent parallel calendar checks from generating duplicate alarms for the same appointment.
- Recalculate the next reminder correctly after restart or resume from sleep.

### Attention
- Provide a large, clearly visible reminder window.
- Optional multi-monitor interruption mode: display a borderless, dimmed, topmost full-screen window on every connected monitor; synchronize the countdown and meeting actions across all displays.
- Overlay windows intercept normal mouse interaction on covered monitors so underlying applications cannot be clicked during the reminder.
- Provide a subtle, small emergency-exit text action and the global emergency shortcut Ctrl + Shift + T. Register the shortcut only while a reminder is active and release it afterwards. Normal reminder actions must not block the emergency exit.
- Detect monitor changes (connect/disconnect, resolution and DPI changes) during an alarm and safely reposition the overlays.
- Display windows as topmost and request foreground activation.
- If foreground activation is blocked, use taskbar flashing, a repeating sound and activation retries.
- Define behavior when focus is lost or the window is minimized.
- Never attempt to imitate or bypass Windows Secure Desktop or UAC.

### Actions
- Show the Join button only when a supported meeting link is detected.
- Open a meeting link only after an explicit click.
- Offer snooze, deliberate dismissal and opening the Outlook appointment.
- Do not trigger an action merely because Enter is pressed accidentally while typing.

### Diagnostics and configuration
- Provide a test reminder from the settings.
- Keep diagnostic logs free of unnecessary calendar or meeting content.
- Show a clear status when Outlook or the calendar connection is unavailable.
- Make volume, reminder sound, repetition, reminder stages and focus behavior configurable.

## 4. Quality requirements

- Stable operation throughout a normal workday.
- Low CPU and memory usage while idle.
- No persistent storage of OAuth tokens or plain-text calendar details.
- Fully operable with keyboard and mouse.
- Support multiple monitors and Windows display scaling.
- Errors must not cause already scheduled reminders to be lost.

## 5. Proposed escalation profile (initial suggestion)

All values must be configurable:

| Time | Proposed response |
|---|---|
| 5 minutes before | Small advance notice |
| 1 minute before | Large reminder window |
| 30 seconds before | Repeating reminder sound |
| 10 seconds before | Stronger reminder level |
| At start | Countdown changes to “Now” and alarm continues |
| After start | Show overdue state and remind again at configurable intervals |

## 6. Non-goals

- No UAC or Secure Desktop imitation.
- No bypassing Windows security mechanisms or focus rules.
- No global blocking of operating-system shortcuts, Secure Desktop, Ctrl+Alt+Delete, Task Manager or sign-in/security screens.
- No suspending other processes, disabling system-wide input devices or installing hooks to suppress emergency shortcuts.
- No presentation protection in the current version: Windows presentation states, full-screen applications and Teams presence are not evaluated; reminders continue normally.
- No automatic meeting join.
- No replacement for Outlook calendar, email or Teams.
- No covert recording of the screen, keyboard input or audio.

## 7. Open product decisions

- Should multi-monitor interruption mode be enabled by default or per appointment profile?
- How long should an alarm repeat without a response?
- Which action ends an escalation: join, snooze or explicit acknowledgement?
- How should overlapping meetings be prioritized?
- Which spoken prompts and sounds should be included by default?
