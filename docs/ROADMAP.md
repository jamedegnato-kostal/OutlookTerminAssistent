# Roadmap

## Phase 0 – Grundlagen und erster Prototyp
- [x] Eigenständiges Repository angelegt
- [x] Herkunft von OutlookBetterReminders / Ben Spiller dokumentiert
- [x] Produktanforderungen und Sicherheitsgrenzen definiert
- [x] Windows-Anwendung mit .NET 10, WPF und WinForms angelegt
- [x] Kalenderzugriff auf eine laufende klassische Outlook-Instanz implementiert
- [x] Outlook-Termine im 24-Stunden-Fenster einlesen
- [x] Mehrmonitor-Vollbild-Overlays implementiert
- [x] Normale Mausinteraktionen unter den Overlays abfangen
- [x] Countdown und wiederholten Alarmton implementiert
- [x] Fokusanforderung und erneute Aktivierungsversuche implementiert
- [x] Snooze 20 Sekunden und 1 Minute implementiert
- [x] Teams-/Zoom-/Webex-Link-Erkennung und bewusste Teilnahme-Aktion implementiert
- [x] Sichtbaren Notausstieg und globale Notfall-Tastenkombination implementiert
- [x] Testalarm auf allen Monitoren implementiert
- [x] Windows-CI-Build erfolgreich kompiliert
- [ ] Selbstenthaltendes Windows-ZIP erfolgreich erzeugen und herunterladen
- [ ] Praktischer Test mit Outlook und mehreren Monitoren

## Phase 1 – Prototyp stabilisieren
- [ ] Microsoft 365 klassisches Outlook praktisch testen
- [ ] Monitorwechsel, unterschiedliche DPI und Docking testen
- [ ] Fokusübernahme und Fallback in Browser, Excel, Teams und Vollbild testen
- [ ] Outlook-COM-Aufrufe auf Fehler und Ressourcenfreigabe prüfen
- [ ] Terminverschiebungen, Absagen und Synchronisationsverzögerungen testen
- [ ] Start nach Windows-Anmeldung und Outlook-Neustart testen

## Phase 2 – Zuverlässige Alarm-Engine
- [ ] Mehrere konfigurierbare Erinnerungsstufen
- [ ] Wiederherstellung nach Standby und Ruhezustand
- [ ] Gleichzeitige und überlappende Besprechungen behandeln
- [ ] Konfigurierbare Sounds und Sprachansagen
- [ ] Einstellungen lokal speichern
- [ ] Diagnosemodus ohne vertrauliche Kalenderdaten
- [ ] Unit- und Integrationstests ergänzen

## Phase 3 – Produktreife
- [ ] Moderne Einstellungsoberfläche
- [ ] Kalenderauswahl für mehrere Outlook-Konten
- [ ] Robuste Fehlerbehandlung und Statusmeldungen
- [ ] Signierter Installer
- [ ] Updatekonzept
- [ ] Release-Dokumentation und Screenshots

## Abnahmekriterium für das Kernziel

Ein Termin wird rechtzeitig erkannt. Im Mehrbildschirm-Modus werden alle normalen Desktop-Monitore mit synchronen Alarm-Overlays abgedeckt und darunterliegende App-Klicks abgefangen. Wenn Windows die Fokusübernahme blockiert oder eine Systemoberfläche Vorrang erhält, werden die Grenzen respektiert und Fallbacks ausgelöst. Der Benutzer kann jederzeit den Notausstieg verwenden oder bewusst teilnehmen bzw. snoozen.
