# Outlook Termin Assistent v0.10.5

## Oberfläche im KOSTAL-Design
- Das Hauptfenster erhält ein neu strukturiertes, ruhiges Desktop-Layout mit klarer Priorität für den nächsten Termin und den Live-Countdown.
- Glasartige Transparenzen, dekorative Verläufe und starke Schatten wurden durch helle Flächen, feine Konturen und moderate Radien ersetzt.
- Erinnerungszeit und Präsentationsschutz sind als eigene Funktionsbereiche angeordnet.
- Die WPF-Oberfläche verwendet die zentralen KOSTAL-Farbressourcen aus `App.xaml`; die offiziellen Blau- und Grautöne bleiben unverändert.
- Das Mehrmonitor-Erinnerungsfenster wurde optisch an das Dashboard angepasst. Es verwendet eine deckende Oberfläche, moderate Radien und einen klar sichtbaren Tastatur-Fokusrahmen.
- Bedienaktionen und Steuerelemente behalten ihre bisherigen Funktionen und Bezeichnungen im Code.

## Präsentationsschutz
- Windows-Präsentationsmodus, Vollbildanwendungen und gesperrte bzw. nicht aktive Sitzungen werden automatisch erkannt.
- Fällige Erinnerungen werden während des Schutzes ohne Overlay und Alarm zurückgehalten und nach dessen Ende nachgeholt.
- Die manuelle Aktivierung über Dashboard und Infobereich unterstützt auch Teams-/Zoom-Sitzungen und Bildschirmfreigaben, die Windows nicht zuverlässig als Präsentationszustand meldet.
- Unit-Tests für die Klassifizierung der Windows-Benachrichtigungszustände sind enthalten.

## Unverändert
- Outlook-Kalenderzugriff, Terminüberwachung, Countdown-Berechnung und Vorlaufzeit.
- Snooze- und Erledigt-Aktionen sowie bewusstes Öffnen eines erkannten Meeting-Links.
- Mehrmonitor-Alarm, Hintergrundmodus und Notausstieg über **Strg + Shift + T**.
- Die Anwendung bleibt eine eigenständige Entwicklung von Jeff Amedegnato für den vorgesehenen Einsatz bei KOSTAL; sie ist keine offizielle KOSTAL-Softwareveröffentlichung.

## Downloads
- **Self-contained:** `OutlookTerminAssistent-0.10.5-win-x64-self-contained.exe` – benötigt keine separate .NET-Installation.
- **Fast-Start:** `OutlookTerminAssistent-0.10.5-win-x64-fast-start-dotnet10.exe` – setzt die .NET 10 Desktop Runtime für Windows x64 voraus.
