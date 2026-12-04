# Visual identity

The application uses the defined KOSTAL blue and gray shades as a consistent visual system. The original values remain unchanged; derived shades are used only for interaction states and readable text colors.

## Design principles

The interface is a native Windows desktop application with a calm, functional information hierarchy.

The layout uses a clear split: a light, information-focused meeting area and a dark-blue countdown panel as the primary visual focus. The countdown remains high-contrast through status changes; actions follow a clear primary/secondary hierarchy. The reminder dialog uses the same contrast structure.

- Clear, light surfaces instead of transparent glass or frosted effects; the reminder dialog keeps a white content area and a neutral light-gray outer frame.
- No decorative background gradients or large shadows.
- Cards use subtle borders and moderate corner radii (approximately 8–12 px).
- Consistent 8 px spacing grid with sufficient breathing room between functional groups.
- One primary action per view; secondary actions remain visually restrained.
- The interface prioritizes the next meeting and countdown. Lead time and optional background operation form the second information level.
- The countdown uses a continuous dark-blue surface with white typography as the primary visual focus; the meeting area stays light and information-oriented.
- Very subtle shadows separate primary surfaces only; they are not decorative effects.
- No purely decorative elements that compete visually with status or actions.

## Core palette

| Token | Usage | HEX |
|---|---|---:|
| KOSTAL blue, dark | Primary color, key actions, countdown | #4b73a5 |
| KOSTAL blue, medium | Secondary surfaces and accents | #8cafd2 |
| Light blue | Timer surfaces, hints and secondary elements | #d2e3eb |
| Black | Neutral base color | #000000 |
| Gray, dark | Restrained and disabled elements | #828787 |
| Gray, medium | Borders and separators | #c8cdcd |
| Gray, light | App background and calm surfaces | #ebeded |

## Semantic UI tokens

Core colors are not used indiscriminately for small text. For readable text on light surfaces:

- Primary text: #1f2a34
- Secondary text: #505c66
- Cards and overlay content: #ffffff
- Primary button: #4b73a5 with white text
- Hover/pressed: #3f6593 / #355780
- Focus border: #1f2a34 with a visible outline
- Connection, warning and error colors remain semantically distinct.

Derived interaction colors do not replace the defined core colors. Warnings and errors retain distinct status colors.

## Typography

- Font family: Segoe UI; Segoe UI Variable Display may be used for the countdown.
- Body text: 13 px with a comfortable line height.
- Section labels: 12 px, semibold and in the secondary text color.
- Main meeting title: 26 px, semibold.
- Dashboard countdown: 54 px, bold; larger in the reminder dialog while remaining within the fixed card height.
- Labels stay short and functional; uppercase is limited to small section headings.

## Wordmark and placement

The KOSTAL wordmark supplied by the project owner is stored locally at:

- `docs/assets/kostal-logo.png` for the README and repository banner
- `src/OutlookTerminAssistent/Assets/kostal-logo.png` for the application header and multi-monitor reminder

The wordmark is displayed unchanged and only on a pure white background (#FFFFFF). It is not recolored, stretched or cropped. In the repository banner it sits freely on the white banner surface, without an additional box, border or shadow. In the application it appears in a clearly defined white header area. The multi-monitor reminder explicitly gives the logo image a white background. A local file keeps the README and application independent of an external logo server.

## Application icon

The independent Outlook Meeting Assistant icon combines two immediately recognizable elements:

- Calendar page to indicate the Outlook appointment context
- Clock to indicate lead time, countdown and reminders

The icon uses KOSTAL blue, medium blue, light blue and neutral gray tones. It is intentionally not a replacement for the KOSTAL wordmark. The Windows application uses `Assets/OutlookTerminAssistent.ico`; the editable SVG source is at `docs/assets/outlook-termin-assistent-icon.svg`.

## Contrast and usability

| Foreground / background | Contrast | Assessment |
|---|---:|---|
| White on dark blue #4b73a5 | 4.89:1 | Meets WCAG AA for normal text |
| Text #1f2a34 on light blue #d2e3eb | 11.07:1 | Very good |
| Text #1f2a34 on light gray #ebeded | 12.42:1 | Very good |
| Secondary text #505c66 on white | 6.85:1 | Meets WCAG AA |
| Medium blue on white | 2.29:1 | Do not use for small text |
| Dark blue on light blue | 3.71:1 | Do not use for small body text |

Primary actions are at least 44 px high. The emergency exit remains available as a small but visible text action; the global shortcut is **Ctrl + Shift + T** and is registered only while an alarm is active.

## Implemented areas

- WPF main window: asymmetric split between the light meeting area and dark-blue countdown panel, clear brand header, subtle surface separation, consistent typography and visible keyboard focus borders. Colors are drawn from the central resources in `App.xaml`.
- WinForms meeting overlay: same core palette through `BrandPalette`, opaque light-gray outer frame, white content surface, prominent dark-blue countdown surface, subtle blue header accent, moderate corner radii and a high-contrast keyboard focus border. The local KOSTAL wordmark remains in the upper-right on white.
- Multi-monitor dimmer: neutral dark-blue overlay.
- App and tray icon: independent calendar-clock symbol in blue, light blue and gray.
- Repository banner and status badges: restrained, light design in the same visual language; the wordmark sits on white without an extra border.

## Project and brand context

Outlook Meeting Assistant is an independent development by Jeff Amedegnato for the intended use at KOSTAL. The KOSTAL wordmark and color values identify this usage context; they do not make the application an official KOSTAL software release. No company approval, partnership or support is implied. Trademark rights remain with their respective owners.
