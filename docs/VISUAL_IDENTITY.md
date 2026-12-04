# Visuelles Erscheinungsbild

Die Anwendung nutzt die vorgegebenen KOSTAL-Blau- und Grauabstufungen als konsistentes Gestaltungssystem. Die Farbwerte bleiben unverändert; abgeleitete Töne werden ausschließlich für Interaktionszustände und lesbare Textfarben eingesetzt.

## Gestaltungsprinzip

Die Oberfläche ist eine native Windows-Desktop-Anwendung und folgt einer ruhigen, sachlichen Informationshierarchie:

Die Gestaltung nutzt eine klare Zweiteilung: eine helle, informationsorientierte Terminfläche und ein dunkelblaues Countdown-Panel als primären visuellen Fokus. Der Countdown bleibt auch bei Statuswechseln kontraststark; Aktionen folgen einer eindeutigen Primär-/Sekundärhierarchie. Der Alarmdialog verwendet denselben Kontrastaufbau.

- Klare, helle Flächen statt transparenter Glas- oder Frost-Effekte; im Alarmdialog bleibt der Inhaltsbereich weiß und der Außenrahmen neutral hellgrau.
- Keine dekorativen Hintergrundverläufe oder großflächigen Schatten.
- Karten mit feinen Konturen und moderaten Radien (etwa 8–12 px).
- Einheitliches 8-px-Abstands­raster und ausreichend Freiraum zwischen Funktionsgruppen.
- Eine primäre Aktion je Ansicht; sekundäre Aktionen bleiben visuell zurückhaltend.
- Die Oberfläche priorisiert den nächsten Termin und den Countdown. Die Vorlaufzeit und der optionale Hintergrundbetrieb bilden die zweite Informationsebene.
- Der Countdown nutzt eine durchgehende Dunkelblaufläche mit weißer Typografie als primären visuellen Fokus; der Terminbereich bleibt hell und informationsorientiert.
- Sehr dezente Schatten dienen nur zur Trennung der Hauptflächen, nicht als dekorativer Effekt.
- Keine rein dekorativen Elemente, die Status oder Aktionen visuell konkurrieren lassen.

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
- Fokusrahmen: #1f2a34 mit sichtbarer Kontur
- Statusfarben für Verbindung, Warnung und Fehler bleiben semantisch eindeutig.

Die abgeleiteten Interaktionsfarben ersetzen nicht die vorgegebenen Kernfarben. Warnungen und Fehler behalten eindeutige Statusfarben.

## Typografie

- Schriftfamilie: Segoe UI; für den Countdown darf Segoe UI Variable Display verwendet werden.
- Fließtext: 13 px mit gut lesbarem Zeilenabstand.
- Abschnittsbezeichnungen: 12 px, semibold und in Sekundärtextfarbe.
- Haupttermin: 26 px, semibold.
- Countdown im Dashboard: 54 px, bold; im Alarmdialog größer, aber innerhalb der festen Kartenhöhe.
- Beschriftungen bleiben kurz und funktional; Großbuchstaben sind auf kleine Abschnittsüberschriften begrenzt.

## Wortmarke und Platzierung

Die vom Projektverantwortlichen bereitgestellte KOSTAL-Wortmarke liegt lokal unter:

- `docs/assets/kostal-logo.png` für README und Repository-Banner
- `src/OutlookTerminAssistent/Assets/kostal-logo.png` für den Anwendungskopf und das Mehrmonitor-Erinnerungsfenster

Die Wortmarke wird unverändert und ausschließlich auf reinweißem Grund (#FFFFFF) dargestellt. Sie wird weder neu eingefärbt noch gestaucht oder angeschnitten. Im Repository-Banner steht sie frei auf der weißen Bannerfläche – ohne zusätzliche Box, Rahmen oder Schatten. In der Anwendung befindet sie sich in einem klar abgegrenzten weißen Kopfbereich. Auch im Mehrmonitor-Erinnerungsdialog erhält die Bildfläche des Logos ausdrücklich einen weißen Hintergrund. Eine lokale Datei stellt sicher, dass README und Programm nicht von einem externen Logo-Server abhängig sind.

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

- WPF-Hauptfenster: asymmetrische Zweiteilung aus hellem Terminbereich und dunkelblauem Countdown-Panel, klarer Marken-Kopfbereich, dezente Flächentrennung, konsistente Typografie und sichtbare Tastatur-Fokusrahmen. Die Oberfläche bezieht ihre Farben aus den zentralen Ressourcen in `App.xaml`.
- WinForms-Meeting-Overlay: dieselbe Kernpalette über `BrandPalette`, deckender hellgrauer Außenrahmen, weiße Inhaltsfläche, markante dunkelblaue Countdown-Fläche, dezente blaue Kopfakzentlinie, moderate Radien und ein kontrastreicher Tastatur-Fokusrahmen. Die lokale KOSTAL-Wortmarke bleibt oben rechts auf weißer Fläche.
- Mehrmonitor-Dimmer: neutrales dunkelblaues Overlay.
- App- und Tray-Icon: eigenständiges Kalender-Uhr-Symbol in Blau, Hellblau und Grau.
- Repository-Banner und Status-Badges: reduzierte, helle Gestaltung in der gleichen Farbwelt; die Wortmarke steht ohne zusätzliche Umrandung auf weißem Grund.

## Projekt- und Markenkontext

Outlook Termin Assistent ist eine eigenständige Entwicklung von Jeff Amedegnato für den vorgesehenen Einsatz bei KOSTAL. Die KOSTAL-Wortmarke und die Farbwerte kennzeichnen diesen Einsatzkontext; sie machen das Programm nicht zu einer offiziellen KOSTAL-Softwareveröffentlichung. Eine Freigabe, Partnerschaft oder Unterstützung durch das Unternehmen wird nicht behauptet. Markenrechte verbleiben bei ihren jeweiligen Inhabern.
