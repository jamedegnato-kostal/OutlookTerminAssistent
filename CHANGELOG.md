# Changelog

Alle für Anwender relevanten Änderungen werden hier nach Version dokumentiert. Interne Refactorings und reine Repository-Wartung werden nur aufgenommen, wenn sie das Nutzungsverhalten beeinflussen.

## Unreleased

### Performance
- Kalender-Scans lesen Terminkörper und Meeting-Links nur noch für den nächsten nicht erledigten Termin und den aktuell überwachten Termin.
- Im Tray-Hintergrundbetrieb werden keine unsichtbaren Dashboard-Elemente sekündlich aktualisiert.
- Countdown-Farben werden als eingefrorene WPF-Ressourcen wiederverwendet; Overlay-Status wird nur beim Wechsel zwischen bevorstehendem und überfälligem Termin geändert.


## 0.7.0 – 2026-11-30

### Verbessert
- Meeting-Timer mit besser lesbaren, getrennten Zeit-Ziffern und klarer Statusanzeige.
- Countdown zeigt den Zustand bis zum Termin und bei überfälligen Terminen deutlicher an.

### Sicherheit und Veröffentlichung
- Windows-Testdateien werden im CI-Build mit einem selbstsignierten Code-Signing-Zertifikat mit dem Betreff „Jeff Amedegnato“ signiert.
- Dokumentation erklärt die Grenzen eines selbstsignierten Zertifikats und mögliche Windows-Warnungen.
