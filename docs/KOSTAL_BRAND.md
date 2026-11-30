# KOSTAL Edition – Farb- und UI-System

Die KOSTAL-Farbgestaltung ist seit dem 30. November 2026 Bestandteil des
Hauptentwicklungsstands auf `main` und wird mit `v0.9.0` veröffentlicht.
Der ältere Release `v0.8.0` bleibt unverändert als Vorgängerversion erhalten.

## Verbindliche Markenfarben

Die folgenden HEX-Werte wurden aus den bereitgestellten KOSTAL-Farbwerten
übernommen:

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

Blau mittel und Hellblau sind überwiegend Flächen- und Akzentfarben. Kleine
Labels und Statusbeschriftungen auf diesen Flächen verwenden dunkle neutrale
Schrift.

## Umgesetzte Bereiche auf main

Die weiße Overlay-Inhaltsfläche ist als eigener Token `KostalPalette.Surface`
in `#FFFFFF` definiert, damit alle verwendeten Oberflächen zentral benannt sind.

- WPF-Hauptfenster: KOSTAL-Blau/Grau, helle neutrale Karten und sichtbare
  Tastatur-Fokusrahmen.
- WinForms-Meeting-Overlay: dieselbe Palette und dieselbe Text-Hierarchie.
- Mehrmonitor-Dimmer: neutrales, dunkelblaues Overlay statt grünstichigem Schwarz.
- App- und Tray-Icon: eigenständiges Kalender-Symbol in KOSTAL-Blau, Hellblau
  und Grau.
- GitHub-Projektseite: KOSTAL-Wortmarke im README als unveränderte, extern
  eingebundene Grafik von der offiziellen KOSTAL-Website; das Repository-Banner,
  die Status-Badges und die Dokumentationsdarstellung verwenden die KOSTAL-Palette.
- Bedienbarkeit: Hauptaktionen mindestens 44 px hoch; Erinnerungs-Auswahl 42 px.
- Technische Schutzmaßnahmen: Ein-Instanz-Sperre und atomare Speicherung von
  Benutzereinstellungen.

## Abgrenzung und Freigabe

Die Anwendung verwendet die bereitgestellten Farbwerte. Die GitHub-README zeigt
zusätzlich die unveränderte KOSTAL-Wortmarke, die direkt von der offiziellen
KOSTAL-Website geladen wird: https://www.kostal.com/ . Die Marke und das Logo
bleiben Eigentum der Leopold Kostal GmbH & Co. KG. Die Verwendung dient hier
lediglich der Kennzeichnung der Designreferenz und stellt keine offizielle
Freigabe, Partnerschaft oder Unterstützung durch KOSTAL dar.

Der GitHub-Release `v0.9.0` enthält die KOSTAL-Farbvariante und stellt beide
Windows-x64-Einzel-EXE-Pakete dauerhaft bereit. Der frühere Release `v0.8.0`
bleibt unverändert. Der CI-Build für `v0.9.0` war erfolgreich; praktische
Tests mit dem konkreten Outlook-Profil, mehreren physischen Monitoren sowie
unterschiedlichen DPI-Einstellungen sind weiterhin auf Zielgeräten
durchzuführen.
