# Roadmap – Outlook Termin Assistent

## Bereits umgesetzt (Basis v0.8.0 plus KOSTAL-Branding in main)

- [x] Eigenständiges Repository und klare technische Abgrenzung zum Inspirationsprojekt
- [x] C#/.NET 10 Windows-Anwendung mit WPF-Dashboard und WinForms-Overlays
- [x] Bindung ausschließlich an eine bereits laufende klassische Outlook-Instanz
- [x] Langlebiger STA-Dispatcher für Outlook-COM-Aufrufe und OLE Message Filter
- [x] Kalenderabfrage im 24-Stunden-Fenster mit begrenzter Traversierung
- [x] Mehrmonitor-Dimmer und Erinnerungsfenster auf allen erkannten Monitoren
- [x] Countdown, wiederholter Alarmton, Fokus-Wiederholungsversuche und Notausstieg
- [x] Meeting-Link-Erkennung für Teams, Zoom und Webex; Beitritt nur nach bewusstem Klick
- [x] Snooze um 1 oder 5 Minuten und Termin als erledigt markieren
- [x] Vorlaufzeit 1, 2, 5, 10, 15 oder 30 Minuten konfigurierbar
- [x] Tray-Hintergrundmodus und benutzerbezogener Windows-Autostart
- [x] Lokale Benutzereinstellungen unter `%LOCALAPPDATA%\\OutlookTerminAssistent\\settings.json`
- [x] Zwei Windows-x64-Einzel-EXE-Varianten: Fast-Start mit .NET 10 Desktop Runtime und self-contained
- [x] CI-Build, Authenticode-Signierung und Signaturprüfung
- [x] KOSTAL-Blau/Grau-Farbgestaltung in WPF-Dashboard, WinForms-Alarm und Mehrmonitor-Dimmer
- [x] Eigenständiges KOSTAL-farbenes Kalender-App-Icon ohne Unternehmenslogo
- [x] Tastatur-Fokuszustände, Kontrastregeln und Mindesthöhen für Hauptaktionen verbessert
- [x] Ein-Instanz-Sperre gegen doppelte Countdown- und Alarmprozesse
- [x] Atomare Speicherung der Benutzereinstellungen
- [x] KOSTAL-Änderungen in PR #23 geprüft und am 30.11.2026 nach main gemergt

## Priorität 1 – Stabilität auf echten Zielgeräten

Diese Punkte benötigen praktische Tests auf Windows mit klassischem Outlook; ein erfolgreicher CI-Build reicht dafür nicht aus.

- [ ] Microsoft 365 klassisches Outlook mit dem tatsächlich verwendeten Profil testen
- [ ] Neue, geänderte, abgesagte und gelöschte Termine während des Betriebs prüfen
- [ ] Serientermine, Ausnahmen und verschobene einzelne Vorkommen prüfen
- [ ] Lokale Zeit, Zeitzonenwechsel und Sommer-/Winterzeit testen
- [ ] Outlook-Neustart, Anmeldewechsel und längere Synchronisierungsunterbrechung testen
- [ ] Standby, Ruhezustand und Aufwachen mit fälliger Erinnerung testen
- [ ] Ein- und Ausstecken von Monitoren, Docking, Auflösung und DPI-Skalierung testen
- [ ] Fokusübernahme, Taskleisten-Fallback und Vollbild-Apps mit Browser, Teams und Office testen
- [ ] Tageslauf mit hoher Kalenderlast sowie Speicher- und CPU-Verbrauch messen

## Priorität 2 – Automatisierte Qualitätssicherung

Vor einer größeren Erweiterung sollte die Kernlogik ohne laufendes Outlook testbar werden.

- [ ] Kalenderzugriff hinter einer testbaren Schnittstelle kapseln; Outlook-COM bleibt ein Adapter
- [ ] Unit-Tests für Terminidentität, Dismissal, Snooze und Alarmzeitpunkte ergänzen
- [ ] Tests für Serien- und Einzeltermine sowie Terminverschiebungen ergänzen
- [ ] Tests für Zeitzonen, Sommerzeit und verspätete Timer-Ticks ergänzen
- [ ] Tests für fehlerhafte/fehlende Einstellungen und Settings-Migration ergänzen
- [ ] Integrationstests mit simulierten Outlook-Antworten ergänzen
- [ ] Reproduzierbare Diagnosedaten ohne Betreff, Body oder vertrauliche Kalenderinhalte anbieten

## Priorität 3 – Produktfunktionen

- [ ] Mehrere gestaffelte Erinnerungen pro Termin und Eskalationsstufen
- [ ] Überlappende Besprechungen erkennen und sinnvoll priorisieren
- [ ] Mehrere Kalender und zusätzliche Outlook-Konten gezielt auswählen
- [ ] Einstellungsseite für Ton, Lautstärke, Wiederholung, Fokus und Overlay-Verhalten
- [ ] Kalender-/Verbindungsstatus mit klaren Wiederherstellungsaktionen
- [ ] Signierter Installer und optionale verwaltete Verteilung (z. B. Unternehmenssoftware)
- [ ] Updatekonzept mit nachvollziehbarem Rollback
- [ ] Konfigurationsschema versionieren und Migrationen bereitstellen

## Nächster Release-Schritt

Die KOSTAL-Farbgestaltung ist bereits Bestandteil von `main`. Der bestehende
Release `v0.8.0` bleibt unverändert. Ein eigener neuer Release wird erst
erstellt, wenn der Push-Build auf `main` erfolgreich abgeschlossen ist und
praktische Outlook-, Mehrmonitor- und DPI-Tests durchgeführt wurden.

## Abnahmekriterium für das Kernziel

Ein Termin wird zuverlässig erkannt. Im Mehrbildschirm-Modus erscheinen
synchronisierte Alarmfenster auf allen normalen Desktop-Monitoren. Normale
Klicks auf die abgedeckten Anwendungen werden abgefangen. Wenn Windows eine
Fokusübernahme blockiert oder eine geschützte Systemoberfläche Vorrang hat,
werden die Grenzen respektiert und Fallbacks ausgelöst. Der Benutzer kann
jederzeit den Notausstieg verwenden oder bewusst teilnehmen bzw. snoozen.
