# KOSTAL Edition – Farb- und UI-System

Diese Ausgabe wird bewusst getrennt von der allgemeinen Version auf dem Branch
`brand/kostal-edition` geführt. Die veröffentlichte allgemeine Version auf
`main` bleibt optisch unverändert.

## Verbindliche Markenfarben

Die folgenden HEX-Werte wurden für diese Edition aus den bereitgestellten
KOSTAL-Farbwerten übernommen:

| Token | Verwendung | HEX |
|---|---|---:|
| KOSTAL-Blau, dunkel | Primärfarbe, wichtige Aktionen, Countdown-Akzent | `#4B73A5` |
| KOSTAL-Blau, mittel | Sekundärflächen, gedrückte Flächen, Akzent | `#8CAFD2` |
| Hellblau | Flächen für Timer, Hinweise und sekundäre Elemente | `#D2E3EB` |
| Schwarz | Marken-Neutralfarbe | `#000000` |
| Grau dunkel | Zurückhaltende/disabled Elemente | `#828787` |
| Grau mittel | Rahmen und Trennlinien | `#C8CDCD` |
| Grau hell | App-Hintergrund und ruhige Flächen | `#EBEDED` |

## Semantische UI-Tokens

Die vorgegebenen Markenfarben werden nicht unkritisch als kleine Textfarben
verwendet. Für gut lesbaren Text auf hellblauen und grauen Flächen gelten:

- Primärer Text: `#1F2A34`
- Sekundärer Text: `#505C66`
- Karten und Overlay-Inhalt: `#FFFFFF`
- Primäre Schaltfläche: `#4B73A5` mit weißer Schrift
- Hover/Pressed: aus KOSTAL-Blau abgeleitete Zustände `#3F6593` / `#355780`

Die abgeleiteten Zustände sind UI-Interaktionsfarben und ersetzen nicht die
offiziell vorgegebenen Kernfarben. Warnungen und Fehler behalten ihre
eindeutigen semantischen Statusfarben; der normale Verbindungs- und
Countdown-Akzent ist KOSTAL-Blau, nicht Grün.

## Kontrast

Berechnete relative Kontrastverhältnisse (gerundet):

| Vordergrund / Hintergrund | Kontrast | Bewertung |
|---|---:|---|
| Weiß auf KOSTAL-Blau dunkel `#4B73A5` | 4,89:1 | WCAG-AA für normalen Text erfüllt |
| Text `#1F2A34` auf Hellblau `#D2E3EB` | 11,07:1 | Sehr gut |
| Text `#1F2A34` auf Grau hell `#EBEDED` | 12,42:1 | Sehr gut |
| Sekundärtext `#505C66` auf Weiß | 6,85:1 | WCAG-AA erfüllt |
| KOSTAL-Blau mittel auf Weiß | 2,29:1 | Nicht als kleiner Text verwenden |
| KOSTAL-Blau dunkel auf Hellblau | 3,71:1 | Nicht für kleinen Fließtext verwenden |

Daraus folgt: Blau mittel und Hellblau sind überwiegend Flächen- und
Akzentfarben. Kleine Labels und Statusbeschriftungen auf diesen Flächen
verwenden dunkle neutrale Schrift.

## Umgesetzte Bereiche

Die weiße Overlay-Inhaltsfläche ist als eigener Token `KostalPalette.Surface` in
`#FFFFFF` definiert, damit alle verwendeten Oberflächen zentral benannt sind.

- WPF-Hauptfenster: KOSTAL-Blau/Grau, helle neutrale Karten und sichtbare
  Tastatur-Fokusrahmen.
- WinForms-Meeting-Overlay: dieselbe Palette und dieselbe Text-Hierarchie.
- Mehrmonitor-Dimmer: neutrales, dunkelblaues Overlay statt grünstichigem Schwarz.
- App- und Tray-Icon: eigenständiges Kalender-Symbol in KOSTAL-Blau, Hellblau
  und Grau; kein KOSTAL-Unternehmenslogo.
- Bedienbarkeit: Hauptaktionen mindestens 44 px hoch; Erinnerungs-Auswahl 42 px.
- Technische Schutzmaßnahmen: editionsspezifische Ein-Instanz-Sperre und
  atomare Speicherung von Benutzereinstellungen.

## Abgrenzung und Freigabe

Die KOSTAL-Edition verwendet die bereitgestellten Farbwerte, aber kein
offizielles KOSTAL-Logo und behauptet keine offizielle Freigabe oder
Unterstützung durch KOSTAL. Die allgemeine Ausgabe auf `main` bleibt getrennt.

Die KOSTAL-EXE ist noch nicht als Release veröffentlicht. Erst nach
erfolgreichem Windows-CI-Build und praktischem Test mit klassischem Outlook,
mehreren Monitoren und unterschiedlichen DPI-Einstellungen sollte ein
separater Release-Tag erstellt werden.
