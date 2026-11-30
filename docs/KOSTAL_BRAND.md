# Farb- und UI-System

Die Anwendung verwendet die für den Einsatz bei KOSTAL vorgegebenen Blau- und Grauabstufungen. Die Farbwerte sind in der Anwendung zentral definiert und dienen als visuelle Gestaltungsgrundlage für Dashboard, Erinnerungsfenster und Repository-Dokumentation.

## Farbpalette

| Token | Verwendung | HEX |
|---|---|---:|
| Dunkelblau | Primärfarbe, wichtige Aktionen, Countdown-Akzent | #4B73A5 |
| Mittelblau | Sekundärflächen und Akzente | #8CAFD2 |
| Hellblau | Flächen für Timer, Hinweise und sekundäre Elemente | #D2E3EB |
| Schwarz | Neutralfarbe | #000000 |
| Dunkelgrau | Zurückhaltende und deaktivierte Elemente | #828787 |
| Mittelgrau | Rahmen und Trennlinien | #C8CDCD |
| Hellgrau | App-Hintergrund und ruhige Flächen | #EBEDED |

## Semantische UI-Tokens

Die Markenfarben werden nicht unkritisch als kleine Textfarben verwendet. Für gut lesbaren Text auf hellblauen und grauen Flächen gelten:

- Primärer Text: #1F2A34
- Sekundärer Text: #505C66
- Karten und Overlay-Inhalt: #FFFFFF
- Primäre Schaltfläche: #4B73A5 mit weißer Schrift
- Hover/Pressed: abgeleitete Zustände #3F6593 / #355780

Die abgeleiteten Zustände sind UI-Interaktionsfarben und ersetzen nicht die vorgegebenen Kernfarben. Warnungen und Fehler behalten ihre eindeutigen semantischen Statusfarben.

## Kontrast

Berechnete relative Kontrastverhältnisse (gerundet):

| Vordergrund / Hintergrund | Kontrast | Bewertung |
|---|---:|---|
| Weiß auf Dunkelblau #4B73A5 | 4,89:1 | WCAG-AA für normalen Text erfüllt |
| Text #1F2A34 auf Hellblau #D2E3EB | 11,07:1 | Sehr gut |
| Text #1F2A34 auf Hellgrau #EBEDED | 12,42:1 | Sehr gut |
| Sekundärtext #505C66 auf Weiß | 6,85:1 | WCAG-AA erfüllt |
| Mittelblau auf Weiß | 2,29:1 | Nicht als kleiner Text verwenden |
| Dunkelblau auf Hellblau | 3,71:1 | Nicht für kleinen Fließtext verwenden |

## Umgesetzte Bereiche

- WPF-Hauptfenster: Blau-/Graupalette, helle neutrale Karten und sichtbare Tastatur-Fokusrahmen.
- WinForms-Meeting-Overlay: dieselbe Palette und dieselbe Text-Hierarchie.
- Mehrmonitor-Dimmer: neutrales, dunkelblaues Overlay.
- App- und Tray-Icon: eigenständiges Kalender-Symbol in Blau, Hellblau und Grau.
- Repository: Banner, Status-Badges und Dokumentationsdarstellung verwenden die gleiche Farbwelt.
- Bedienbarkeit: Hauptaktionen mindestens 44 px hoch; Erinnerungs-Auswahl 42 px.
- Technische Schutzmaßnahmen: Ein-Instanz-Sperre und atomare Speicherung von Benutzereinstellungen.

## Projektkontext

Die Anwendung wurde von Jeff Amedegnato eigenständig entwickelt und ist für den Einsatz bei KOSTAL vorgesehen. Die README zeigt die KOSTAL-Wortmarke als unveränderte, extern eingebundene Grafik. Das Logo und die Marke bleiben Eigentum der Leopold Kostal GmbH & Co. KG. Die Verwendung der Farben und Wortmarke stellt keine offizielle Freigabe, Partnerschaft oder Unterstützung durch KOSTAL dar.

Die Anwendung ist kein offizielles Unternehmensprodukt. Die Projektverantwortung und Entwicklung liegen bei Jeff Amedegnato.
