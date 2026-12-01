# Visuelles Erscheinungsbild

Die Anwendung nutzt die vorgegebenen KOSTAL-Blau- und Grauabstufungen als konsistentes Gestaltungssystem. Die Farbwerte bleiben unverändert; abgeleitete Töne werden ausschließlich für Interaktionszustände und lesbare Textfarben eingesetzt.

## Kernpalette

| Token | Verwendung | HEX |
|---|---|---:|
| KOSTAL-Blau, dunkel | Primärfarbe, wichtige Aktionen, Countdown | #4b73a5 |
| KOSTAL-Blau, mittel | Sekundärflächen und Akzente | #8cafd2 |
| Hellblau | Timer-Flächen, Hinweise und sekundäre Elemente | #d2e3eb |
| Schwarz | Neutrale Grundfarbe | #000000 |
| Grau, dunkel | Zurückhaltende und deaktivierte Elemente | #828787 |
| Grau, mittel | Rahmen und Trennlinien | #c8cdcd |
| Grau, hell | App-Hintergrund und ruhige Flächen | #ebeded |

## Semantische UI-Tokens

Die Kernfarben werden nicht unkritisch als kleine Textfarben eingesetzt. Für gut lesbaren Text auf hellen Flächen gelten:

- Primärer Text: #1f2a34
- Sekundärer Text: #505c66
- Karten und Overlay-Inhalt: #ffffff
- Primäre Schaltfläche: #4b73a5 mit weißer Schrift
- Hover/Pressed: #3f6593 / #355780

Die abgeleiteten Interaktionsfarben ersetzen nicht die vorgegebenen Kernfarben. Warnungen und Fehler behalten eindeutige Statusfarben.

## Wortmarke und Platzierung

Die vom Projektverantwortlichen bereitgestellte KOSTAL-Wortmarke liegt lokal unter:

- `docs/assets/kostal-logo.png` für README und Repository-Banner
- `src/OutlookTerminAssistent/Assets/kostal-logo.png` für den Anwendungskopf und das Mehrmonitor-Erinnerungsfenster

Die Wortmarke wird unverändert auf weißem Grund dargestellt. Sie wird weder neu eingefärbt noch gestaucht oder angeschnitten. Im Repository-Banner steht sie frei auf der weißen Bannerfläche – ohne zusätzliche Box, Rahmen oder Schatten. Eine lokale Datei stellt sicher, dass README und Programm nicht von einem externen Logo-Server abhängig sind.

## Programmsymbol

Das eigenständige Symbol des Outlook Termin Assistenten verbindet zwei unmittelbar verständliche Elemente:

- Kalenderblatt als Hinweis auf den Outlook-Terminbezug
- Uhr als Hinweis auf Vorlaufzeit, Countdown und Erinnerung

Das Symbol verwendet KOSTAL-Blau, Mittelblau, Hellblau und neutrale Grautöne. Es ist bewusst kein Ersatz für die KOSTAL-Wortmarke. Die Windows-Anwendung verwendet `Assets/OutlookTerminAssistent.ico`; die editierbare SVG-Vorlage liegt unter `docs/assets/outlook-termin-assistent-icon.svg`.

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

- WPF-Hauptfenster: zentrale Palette, helle neutrale Karten, KOSTAL-Wortmarke und sichtbare Tastatur-Fokusrahmen.
- WinForms-Meeting-Overlay: dieselbe Palette, konsistente Text-Hierarchie und lokale KOSTAL-Wortmarke oben rechts auf weißer Fläche.
- Mehrmonitor-Dimmer: neutrales dunkelblaues Overlay.
- App- und Tray-Icon: eigenständiges Kalender-Uhr-Symbol in Blau, Hellblau und Grau.
- Repository-Banner und Status-Badges: reduzierte, helle Gestaltung in der gleichen Farbwelt; die Wortmarke steht ohne zusätzliche Umrandung auf weißem Grund.

## Projekt- und Markenkontext

Outlook Termin Assistent ist eine eigenständige Entwicklung von Jeff Amedegnato für den vorgesehenen Einsatz bei KOSTAL. Die KOSTAL-Wortmarke und die Farbwerte kennzeichnen diesen Einsatzkontext; sie machen das Programm nicht zu einer offiziellen KOSTAL-Softwareveröffentlichung. Eine Freigabe, Partnerschaft oder Unterstützung durch das Unternehmen wird nicht behauptet. Markenrechte verbleiben bei ihren jeweiligen Inhabern.
