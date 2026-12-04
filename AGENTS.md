# Working rules for AI and code assistants

## Project goal

Develop **Outlook Meeting Assistant**, a Windows meeting assistant that signals important Outlook meetings prominently and reliably. Before making changes, read `README.md`, `docs/PRODUCT_SPEC.md`, `docs/TECHNICAL_DESIGN.md` and `docs/ROADMAP.md`.

## Product identity and visual design

- The product name is **Outlook Meeting Assistant** in this English branch. Do not use “KOSTAL Edition”, “KOSTAL release” or similar edition labels.
- The project is an independent development by Jeff Amedegnato, designed for the intended use at KOSTAL. Never claim an official KOSTAL release, approval or support.
- Preserve the blue and gray shades documented in `docs/VISUAL_IDENTITY.md) when changing the UI.
- Use the KOSTAL wordmark and logo only in the documented context and with clear ownership/non-affiliation wording.

## Core rules

- Work in small, traceable steps.
- Do not claim a feature is complete unless it is implemented and tested.
- Update the roadmap and technical documentation when architecture or behavior changes.
- Never commit secrets, tokens, calendar data or meeting URLs.
- No external AI/cloud calls in the MVP.
- No automatic meeting join.
- The optional multi-monitor mode may cover and intercept normal app interaction only through its own full-screen overlays. Always provide and test a visible emergency exit and the emergency shortcut **Ctrl + Shift + T**.
- Do not remove the emergency exit or make it excessively prominent; the small text action in the reminder window must remain visible.
- Never block or imitate Ctrl+Alt+Delete, Windows security features, Task Manager, Secure Desktop or the sign-in screen. Do not implement system-wide input blockers, process suspension or global hooks to suppress system shortcuts.
- No UAC imitation, no Secure Desktop access and no bypassing Windows security boundaries.

## Origin and licensing

- This project is an independent redevelopment inspired by Ben Spiller's OutlookBetterReminders: https://github.com/ben-spiller/OutlookBetterReminders
- Do not copy source files from the original project without complying with the MIT license and copyright notices.
- If original code is incorporated, document the origin of the affected files and the applicable license clearly in the repository.

## Quality

- Add tests for time calculation, snooze, recurrence, time zones and daylight-saving transitions.
- Keep COM calls in an appropriate STA context.
- Keep UI, calendar access, reminder scheduling and Windows focus logic separated.
- Never present focus changes as guaranteed; account for Windows restrictions and fallbacks.
- Diagnostic logs must not contain appointment subjects, message bodies, locations, meeting URLs or participant data.
- User actions must be unambiguous and must not be triggered accidentally by Enter/Esc.
