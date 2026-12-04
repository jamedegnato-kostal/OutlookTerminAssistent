# Changelog

## 0.10.9 – 2026-12-04

### Sicherheit und Datenschutz
- Meeting-Link-Kandidaten werden als URI geprüft. Akzeptiert werden ausschließlich HTTPS, der Standardport und die vorgesehenen Anbieter-Hosts und URL-Pfade.
- Teams-Links müssen exakt `teams.microsoft.com` verwenden. Zoom- und Webex-Links sind nur auf der jeweiligen Basisdomain oder echten Subdomains zulässig; Look-alike-Domains, URI-Benutzerdaten und abweichende Ports werden abgelehnt.
- Fehlt Outlooks `EntryID`, dient die globale Outlook-Termin-ID zusammen mit der Startzeit als Identität. Sind beide IDs nicht verfügbar, wird der Kalendereintrag übersprungen; ein Terminbetreff wird nicht als Ersatz-ID gespeichert.

### Robustheit
- Der Outlook-Enumerationscursor wird erst nach der Freigabe des aktuellen COM-Objekts weitergeschaltet. Ein Eintrag ohne verwendbare Identität verschiebt den Cursor nicht mehr innerhalb des `try`-Blocks.
- Ein Regex-Match-Timeout wird kontrolliert als „kein erkannter Meeting-Link“ behandelt; der Kalenderabruf wird dadurch nicht durch eine problematische Terminbeschreibung abgebrochen.
- Die Link-Suche setzt nach einem abgelehnten Kandidaten fort, sodass ein späterer gültiger Teams-, Zoom- oder Webex-Link noch gefunden werden kann.

### Tests
- Regressionstest stellt sicher, dass nach einem abgelehnten Zoom-Look-alike-Link ein gültiger Teams-Link weiterhin gefunden wird.
- Tests für die datensparsame Outlook-Identitätsauflösung und die unterstützten bzw. abgelehnten Meeting-URL-Formate ergänzt.

### Repositorypflege
- Einheitliche EditorConfig-Regeln, Git-Commit-Signieranleitung und Mitwirkungsregeln ergänzt.
- Öffentliche Sicherheitsrichtlinie, Schutz lokaler Signaturdateien und automatische Bereinigung veralteter Arbeitsbranches dokumentiert.

## 0.10.8 – 2026-12-04

### Präsentationsschutz entfernt
- Dashboard und Erinnerungsdialog für bessere Lesbarkeit überarbeitet: größere Abschnittslabels, klarere Hierarchie und einheitlichere Abstände.
- KOSTAL-Wortmarke in Dashboard, Mehrmonitor-Dialog und Vorschauen ausschließlich auf weißer Fläche platziert; die Originaldatei bleibt unverändert.
- Automatische Windows-/Vollbild-/Sitzungserkennung und manuelle Schutzschalter vollständig aus der Anwendung entfernt.
- Fällige Erinnerungen werden nicht mehr aufgrund von Präsentations- oder Vollbildzuständen zurückgehalten.
- Windows-Sitzungsbenachrichtigungen und die dazugehörigen Interop-Aufrufe entfernt.
- Die Dashboard-Vorschau, README, Produktspezifikation und technische Dokumentation auf den aktuellen Funktionsumfang abgestimmt.
- Ein möglicher Teams-Schutz über Microsoft Graph ist nur als spätere, optionale Funktion vorgemerkt.

### Unverändert
- Outlook-Kalenderzugriff, Vorlaufzeit, Snooze, Mehrmonitor-Alarm, Testalarm und Notausstieg.

## 0.10.7 – 2026-12-04

### Repository-Vorschau
- Zwei skalierbare SVG-Designvorschauen für Dashboard und Mehrmonitor-Meeting-Erinnerung ergänzt.
- Die Vorschauen sind direkt in der README eingebunden und zusätzlich in `docs/UI_PREVIEW.md` erläutert.
- Beispieltermine und Countdown-Werte sind ausdrücklich als statische Illustrationen gekennzeichnet; sie sind keine Live-Screenshots.

### Anwendung
- Keine Änderung am Laufzeitverhalten, an der Outlook-Anbindung oder an der Erinnerungslogik.

## 0.10.6 – 2026-12-04

### Präsentationserkennung und Testalarm
- Mehrdeutiges `QUNS_BUSY` wird nicht mehr allein als Präsentationsnachweis verwendet.
- Sichtbare Vollbildfenster anderer Prozesse werden anhand ihrer Monitorabdeckung erkannt; Fenster des eigenen Prozesses werden ausgeschlossen, damit der eigene Alarm-Dimmer den Alarm nicht beendet.
- Windows-Präsentations- und Sitzungseinstellungen lösen über `WM_SETTINGCHANGE` eine sofortige Neuauswertung aus.
- Sitzungs-Sperren, Entsperrungen sowie Konsolen- und Remote-Sitzungswechsel werden über `WTSRegisterSessionNotification` berücksichtigt.
- Regressionstests decken den mehrdeutigen Busy-Status, externe Vollbildfenster und die Monitorabdeckung ab.
- Die manuelle Schutzfunktion bleibt der verlässliche Weg für Teams-/Zoom-Bildschirmfreigaben, die Windows lokal nicht eindeutig als Präsentation meldet.

### Oberfläche
- Hauptfenster mit stärkerer visueller Hierarchie neu gestaltet: heller Terminbereich, dunkelblaues Countdown-Panel und klar getrennte Einstellungsbereiche.
- KOSTAL-Blau- und Grautöne sowie die vorhandene lokale Wortmarke bleiben erhalten.
- Meeting-Erinnerung über alle Monitore mit klarerer KOSTAL-Akzentlinie, kontrastreichem Countdown und ruhigerer Flächenaufteilung überarbeitet.
- Abstände und Footer-Anordnung in der nächsten-Besprechung-Karte korrigiert.

### Unverändert
- Outlook-Kalenderzugriff, Vorlaufzeit, Snooze, Erledigt-Aktion und Notausstieg `Strg + Shift + T`.
- Keine UAC-/Secure-Desktop-Imitation und keine systemweiten Input-Blocker.

## 0.10.5 – 2026-12-04

### Oberfläche im KOSTAL-Design
- Hauptfenster mit klarer Hierarchie für den nächsten Termin und den Live-Countdown neu strukturiert.
- Glasartige Transparenzen, dekorative Verläufe und starke Schatten durch helle Flächen, feine Konturen und moderate Radien ersetzt.
- Erinnerungszeit und Präsentationsschutz als eigenständige Funktionsbereiche angeordnet.
- Zentrale KOSTAL-Farbressourcen in der WPF-Oberfläche wiederverwendet; offizielle Blau- und Grautöne unverändert beibehalten.
- Mehrmonitor-Erinnerungsfenster mit deckender Oberfläche, moderaten Radien und sichtbarem Tastatur-Fokusrahmen an das Dashboard angeglichen.

### Präsentationsschutz
- Windows-Präsentationsmodus, Vollbildanwendungen und gesperrte bzw. nicht aktive Sitzungen werden automatisch erkannt.
- Fällige Erinnerungen werden während des Schutzes zurückgehalten und nach dessen Ende erneut ausgelöst.
- Manuelle Aktivierung über Dashboard und Infobereich ergänzt, insbesondere für Teams-/Zoom-Sitzungen und Bildschirmfreigaben.
- Unit-Tests für die Klassifizierung der Windows-Benachrichtigungszustände ergänzt.

### Funktionsumfang
- Keine Änderung an Outlook-Kalenderzugriff, Erinnerungszeitberechnung, Snooze-Verhalten, Meeting-Link-Aktionen oder Notausstieg.

## 0.10.4 – 2026-12-01

### Logo-Darstellung
- Weißen Hintergrund, Rahmen und abgerundeten Container um die KOSTAL-Wortmarke im normalen Hauptfenster entfernt.
- Auch im Mehrmonitor-Erinnerungsfenster wird die Wortmarke ohne PictureBox-Hintergrund und ohne Rahmen angezeigt.
- Die transparente PNG-Datei und Positionierung des Logos bleiben erhalten; Layout, Kalenderfunktionen und Erinnerungsaktionen wurden nicht verändert.

## 0.10.3 – 2026-12-01

### Performance und Kalenderabruf
- Countdown-Aktualisierung von statischen Meeting-Texten getrennt, sodass der Sekundentakt keine unnötigen UI-Textupdates mehr ausführt.
- WPF-Statuspinsel und WinForms-Schriftarten werden wiederverwendet; Overlay-Schleifen vermeiden zusätzliche LINQ-Enumerationen.
- Outlook-Anwendung, MAPI-Sitzung und Kalenderordner werden auf dem dedizierten STA-Thread wiederverwendet. Die `Items`-Sammlung wird pro Abruf frisch gelesen, um Serientermine und Ausnahmen korrekt abzubilden.
- Ganztägige Termine werden bereits im Outlook-Filter ausgeschlossen.
- Langsame Kalenderabfragen erhalten getrennte Zeitmessungen pro Phase, ohne Kalenderinhalte zu protokollieren.

### Meeting-Link-Erkennung und Qualität
- Meeting-Link-Erkennung auf .NET `GeneratedRegex` umgestellt.
- Automatisierte Tests für Teams, Zoom, Webex, Satzzeichen, Groß-/Kleinschreibung und ungültige Eingaben ergänzt.

### Build und Veröffentlichung
- Beide Windows-x64-Publish-Varianten verwenden ReadyToRun, um JIT-Arbeit beim Start zu reduzieren.
- Die bestehende Self-contained- und Fast-Start-Ausgabe bleiben als getrennte Einzeldateien verfügbar.
- Ein messbarer Startzeitgewinn wird erst nach Vergleich auf dem Ziel-PC behauptet.

## 0.10.2 – 2026-12-01

### Erinnerungsfenster
- KOSTAL-Wortmarke oben rechts in die eigentliche Mehrmonitor-Erinnerung aufgenommen.
- Die Wortmarke wird als eingebettete Ressource aus der lokalen PNG-Datei geladen; keine externe Verbindung erforderlich.
- Das bestehende helle Layout, der große Countdown und die vier Alarmaktionen bleiben in ihrer Anordnung erhalten.
- Die Kopfzeile des Erinnerungsfensters verwendet die Funktionsbezeichnung „Meeting-Erinnerung“ statt „KOSTAL Edition“.

### Oberfläche
- Hauptfenster und Erinnerungsfenster verwenden die gleiche lokale Wortmarke.
- Keine Änderung an Outlook-Kalenderzugriff, Erinnerungszeitpunkten, Snooze-Verhalten oder Alarmsteuerung.

## 0.10.1 – 2026-12-01

### KOSTAL-Branding und Programmsymbol
- Die bereitgestellte KOSTAL-Wortmarke wird lokal im Repository und im Anwendungskopf eingebunden; die Oberfläche ist nicht mehr von einem externen Logo-Server abhängig.
- Das Programmsymbol wurde als Kalender mit integrierter Uhr neu gestaltet und in mehreren Auflösungen als Windows-ICO eingebunden.
- Repository-Banner, README und visuelle Richtlinien wurden auf die neue Markenintegration abgestimmt.
- Die offiziellen KOSTAL-Blau- und Grautöne bleiben unverändert.

### Einordnung
- Eigenständige Entwicklung von Jeff Amedegnato; keine Behauptung einer offiziellen KOSTAL-Softwareveröffentlichung.
- Keine Änderung an Kalenderzugriff, Erinnerungslogik oder Alarmverhalten.

Alle für Anwender relevanten Änderungen werden hier nach Version dokumentiert. Interne Refactorings und reine Repository-Wartung werden nur aufgenommen, wenn sie das Nutzungsverhalten beeinflussen.

## 0.10.0 – 2026-11-30

### Produktidentität
- Produktname in EXE-Metadaten, Mutex, Hauptfenster, Tray-Menü und Erinnerungs-Overlay vereinheitlicht.
- „KOSTAL Edition“ als Produktbezeichnung entfernt; die Anwendung bleibt eine eigenständige Entwicklung.
- Farbressourcen und zentrale Palette neutral benannt; die abgestimmten Blau- und Grautöne bleiben unverändert.

### Zuverlässigkeit
- Erledigte Termininstanzen werden lokal gespeichert und nach einem Neustart weiter berücksichtigt.
- Snooze-Zeitpunkte bleiben nach einem Neustart erhalten und sind an die konkrete Termininstanz gebunden.
- Aktive Mehrmonitor-Overlays werden bei geänderter Monitoranordnung neu aufgebaut.
- Outlook-Einzelfehler und Fehler beim Laden von Einstellungen werden lokal protokolliert.
- Fehlerhaftes Einstellungs-JSON wird gesichert, statt stillschweigend überschrieben zu werden.
- Unbehandelte UI-Ausnahmen werden protokolliert; die Anwendung setzt nach einem unbekannten Fehlerzustand nicht einfach fort.

### Qualität und Build
- Tests für Erinnerungszeit und Snooze-Verhalten ergänzt.
- Die CI-Pipeline führt die Tests vor dem Publish aus.
- Namen der Build-Artefakte werden aus der Projektversion abgeleitet.

### Noch erforderlich
- Praktische Tests mit klassischem Outlook, Serienterminen, Docking, mehreren Monitoren und DPI-Wechseln bleiben erforderlich.

## 0.9.0 – 2026-11-30

### Oberfläche und Bedienung
- Blau- und Grauabstufungen für den vorgesehenen Einsatz bei KOSTAL in Hauptfenster, Countdown, Meeting-Overlay und Mehrmonitor-Dimmer übernommen.
- Eigenständiges Kalender-App-Symbol in der abgestimmten Farbpalette ergänzt.
- Tastatur-Fokuszustände, Farbkontrast und Mindestgrößen der Hauptaktionen verbessert.

### Stabilität
- Benutzereinstellungen werden über eine temporäre Datei atomar gespeichert.
- Ein-Instanz-Sperre verhindert doppelte Alarmprozesse.

### Repository
- Projektbanner, README und Dokumentationsgestaltung überarbeitet.
- Projektzuordnung klargestellt: eigenständige Entwicklung von Jeff Amedegnato für den vorgesehenen Einsatz bei KOSTAL.

### Status
- Die Farbgestaltung ist Bestandteil von main und wird mit v0.9.0 veröffentlicht.
- Praktischer Outlook-/Mehrmonitor-/DPI-Test auf dem Zielgerät ist separat durchzuführen.
- Der frühere Release v0.8.0 bleibt unverändert.

## 0.8.0 – 2026-11-30

### Performance
- Kalender-Scans lesen Terminkörper und Meeting-Links nur noch für den nächsten nicht erledigten Termin und den aktuell überwachten Termin.
- Im Tray-Hintergrundbetrieb werden keine unsichtbaren Dashboard-Elemente sekündlich aktualisiert.
- Countdown-Farben werden als eingefrorene WPF-Ressourcen wiederverwendet; Overlay-Status wird nur beim Wechsel zwischen bevorstehendem und überfälligem Termin geändert.

### Qualität
- Statusmeldung präzisiert, wenn in den kommenden 24 Stunden keine weiteren nicht erledigten Termine vorhanden sind.
- Doppelte Font-Erzeugung im Alarmfenster entfernt.

## 0.7.0 – 2026-11-30

### Verbessert
- Meeting-Timer mit besser lesbaren, getrennten Zeit-Ziffern und klarer Statusanzeige.
- Countdown zeigt den Zustand bis zum Termin und bei überfälligen Terminen deutlicher an.

### Sicherheit und Veröffentlichung
- Windows-Testdateien werden im CI-Build mit einem selbstsignierten Code-Signing-Zertifikat mit dem Betreff Jeff Amedegnato signiert.
- Dokumentation erklärt die Grenzen eines selbstsignierten Zertifikats und mögliche Windows-Warnungen.
