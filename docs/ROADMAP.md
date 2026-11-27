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

Ein Termin wird rechtzeitig erkannt. Das Alarmfenster wird sichtbar über normalen Anwendungen angezeigt. Wenn Windows die Fokusübernahme blockiert, wird dieser Zustand erkannt und ein klar definierter Fallback ausgelöst. Der Benutzer kann bewusst teilnehmen, snoozen oder schließen.
