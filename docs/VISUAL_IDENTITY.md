# Visuelles Erscheinungsbild

Die Anwendung verwendet eine fest definierte Blau- und Graupalette. Die Farbwerte wurden für den vorgesehenen Einsatz bei KOSTAL vorgegeben und werden zentral in der Anwendung gepflegt. Das Farbsystem ist eine Gestaltungsgrundlage – keine eigene Produktedition und keine Aussage über eine offizielle Unternehmensveröffentlichung.

## Kernpalette

| Token | Verwendung | HEX |
|---|---|---:|
| Dunkelblau | Primärfarbe, wichtige Aktionen, Countdown-Akzent | #4b73a5 |
| Mittelblau | Sekundärflächen und Akzente | #8cafd2 |
| Hellblau | Flächen für Timer, Hinweise und sekundäre Elemente | #d2e3eb |
| Schwarz | Neutrale Grundfarbe | #000000 |
| Dunkelgrau | Zurückhaltende und deaktivierte Elemente | #828787 |
| Mittelgrau | Rahmen und Trennlinien | #c8cdcd |
| Hellgrau | App-Hintergrund und ruhige Flächen | #ebeded |

## Semantische UI-Tokens

Die Kernfarben werden nicht unkritisch als kleine Textfarben eingesetzt. Für gut lesbaren Text auf hellblauen und grauen Flächen gelten:

- Primärer Text: #1f2a34
- Sekundärer Text: #505c66
- Karten und Overlay-Inhalt: #ffffff
- Primäre Schaltfläche: #4b73a5 mit weißer Schrift
- Hover/Pressed: abgeleitete Zustände #3f6593 / #355780

Die abgeleiteten Zustände dienen nur der Interaktion und ersetzen nicht die vorgegebenen Kernfarben. Warnungen und Fehler behalten eindeutige Statusfarben.

## Kontrast und Bedienbarkeit

| Vordergrund / Hintergrund | Kontrast | Bewertung |
|---|---:|---|
| Weiß auf Dunkelblau #4b73a5 | 4,89:1 | WCAG-AA für normalen Text erfüllt |
| Text #1f2a34 auf Hellblau #d2e3eb | 11,07:1 | Sehr gut |
| Text #1f2a34 auf Hellgrau #ebeded | 12,42:1 | Sehr gut |
| Sekundärtext #505c66 auf Weiß | 6,85:1 | WCAG-AA erfüllt |
| Mittelblau auf Weiß | 2,29:1 | Nicht als kleiner Text verwenden |
| Dunkelblau auf Hellblau | 3,71:1 | Nicht für kleinen Fließtext verwenden |

Hauptaktionen sind mindestens 44 px hoch. Der Notausstieg bleibt als kleine, aber sichtbare Textaktion verfügbar; die globale Tastenkombination lautet **Strg + Shift + T** und wird nur während eines aktiven Alarms registriert.

## Umgesetzte Bereiche

- WPF-Hauptfenster: zentrale Palette, helle neutrale Karten und sichtbare Tastatur-Fokusrahmen.
- WinForms-Meeting-Overlay: dieselbe Palette und konsistente Text-Hierarchie.
- Mehrmonitor-Dimmer: neutrales dunkelblaues Overlay.
- App- und Tray-Icon: eigenständiges Kalender-Symbol in Blau, Hellblau und Grau.
- Repository-Banner und Status-Badges: gleiche Farbwelt.

## Projekt- und Markenkontext

Outlook Termin Assistent ist eine eigenständige Entwicklung von Jeff Amedegnato. Die Farbgestaltung ist für den vorgesehenen Einsatz bei KOSTAL abgestimmt. Die im README angezeigte KOSTAL-Wortmarke dient ausschließlich zur Einordnung des Einsatzkontexts und bleibt Eigentum der Leopold Kostal GmbH & Co. KG.

Das Projekt ist keine offizielle KOSTAL-Softwareveröffentlichung. Eine Freigabe, Partnerschaft oder Unterstützung durch das Unternehmen wird nicht behauptet. Entwicklung und Projektverantwortung liegen bei Jeff Amedegnato.
