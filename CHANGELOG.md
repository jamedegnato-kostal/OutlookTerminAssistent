# Changelog

Alle für Anwender relevanten Änderungen werden hier nach Version dokumentiert. Interne Refactorings und reine Repository-Wartung werden nur aufgenommen, wenn sie das Nutzungsverhalten beeinflussen.

## Unreleased – KOSTAL Edition

### Branding und Bedienung
- KOSTAL-Blau und Grauabstufungen in Hauptfenster, Countdown, Meeting-Overlay und Mehrmonitor-Dimmer übernommen.
- Eigenständiges Kalender-App-Symbol in der KOSTAL-Farbpalette ergänzt; kein offizielles KOSTAL-Unternehmenslogo.
- Tastatur-Fokuszustände, Farbkontrast und Mindestgrößen der Hauptaktionen verbessert.

### Stabilität
- Benutzereinstellungen werden über eine temporäre Datei atomar gespeichert.
- Zweiter Prozess derselben KOSTAL-Ausgabe wird durch eine lokale Mutex-Sperre abgefangen, um doppelte Alarme zu verhindern.

### Status
- PR #23 am 30.11.2026 nach `main` gemergt.
- Windows-CI auf dem PR-Kopfstand erfolgreich: Restore, Build, beide Publish-Varianten, Signierung, Signaturprüfung und Einzel-EXE-Prüfung.
- Praktischer Outlook-/Mehrmonitor-/DPI-Test auf dem Zielgerät noch ausstehend.
- Der veröffentlichte Release `v0.8.0` bleibt unverändert und enthält das KOSTAL-Branding nicht.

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
- Windows-Testdateien werden im CI-Build mit einem selbstsignierten Code-Signing-Zertifikat mit dem Betreff „Jeff Amedegnato“ signiert.
- Dokumentation erklärt die Grenzen eines selbstsignierten Zertifikats und mögliche Windows-Warnungen.
