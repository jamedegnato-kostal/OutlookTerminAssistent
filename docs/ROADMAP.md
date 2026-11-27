# Roadmap

## Phase 0 – Grundlagen (aktuell)
- [x] Eigenständiges Repository angelegt
- [x] Produktziel und Grenzen dokumentiert
- [x] Herkunft des ursprünglichen Projekts dokumentiert
- [ ] Ziel-Framework und Outlook-Kalenderzugriff anhand eines POC festlegen
- [ ] Minimales internes Terminmodell definieren

## Phase 1 – Funktionierender Kalender-Prototyp
- [ ] Verbindung zum klassischen Outlook-/Microsoft-365-Kalender
- [ ] Nächsten Termin lesen und Änderungen erkennen
- [ ] Zeitzonen und Wiederholungstermine testen
- [ ] Statusanzeige bei Verbindungsfehlern

## Phase 2 – Alarm-Kern
- [ ] Mehrstufige Erinnerungsplanung
- [ ] Sekunden-genaues Snooze
- [ ] Countdown und Überfälligkeitsstatus
- [ ] Schutz gegen doppelte Alarme
- [ ] Wiederherstellung nach Standby/Neustart

## Phase 3 – Fokus-Oberfläche
- [ ] Großes, zentriertes Topmost-Fenster
- [ ] Vordergrundaktivierung anfordern
- [ ] Erkennen, ob Fokus erlangt wurde
- [ ] Fallback: Taskleistenblinken, wiederholter Ton und Aktivierungsversuche
- [ ] Mehrmonitor- und DPI-Unterstützung
- [ ] Optionaler Unterbrechungsmodus mit synchronen Vollbild-Overlays auf allen Monitoren
- [ ] Mausinteraktionen mit darunterliegenden Apps während des Alarms abfangen
- [ ] Sichtbaren Notausstieg und Notfall-Tastenkombination implementieren und testen
- [ ] Verhalten im Vollbild dokumentieren und testen

## Phase 4 – Meeting-Aktionen
- [ ] Teams-/Online-Meeting-Link erkennen
- [ ] Teilnehmen nur nach bewusstem Klick
- [ ] Outlook-Termin öffnen
- [ ] Überlappende Termine behandeln

## Phase 5 – Härtung und Release
- [ ] Einstellungsoberfläche
- [ ] Testalarm und Diagnose
- [ ] Datenschutz- und Berechtigungsprüfung
- [ ] Automatisierte Tests und manuelle Abnahmeliste
- [ ] Signierter Installer und Updatekonzept
- [ ] Öffentliche Release-Dokumentation

## Abnahmekriterium für das Kernziel

Ein Termin wird rechtzeitig erkannt. Im Mehrbildschirm-Unterbrechungsmodus werden alle normalen Desktop-Monitore mit synchronen Alarm-Overlays abgedeckt und darunterliegende App-Klicks abgefangen. Wenn Windows die Fokusübernahme blockiert oder eine Systemoberfläche Vorrang erhält, werden die Grenzen respektiert und Fallbacks ausgelöst. Der Benutzer kann jederzeit den Notausstieg verwenden oder bewusst teilnehmen bzw. snoozen.
