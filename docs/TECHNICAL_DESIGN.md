# Technischer Entwurf

## Architekturentscheidung v0.1

- **Sprache / Runtime:** C# auf .NET 10 LTS
- **Hauptfenster:** WPF
- **Mehrbildschirm-Overlays:** WinForms-Fenster, je ein rahmenloses Fenster pro angeschlossenem Monitor
- **Kalenderzugriff:** Outlook Object Model (COM), an eine bereits laufende klassische Outlook-Instanz gebunden
- **Alarmplanung:** DispatcherTimer auf dem WPF-STA-Thread im ersten Prototyp

.NET 10 ist am 27. November 2026 eine unterstützte LTS-Version. Die offizielle Support-Richtlinie nennt den 14. November 2028 als Supportende: https://dotnet.microsoft.com/en-us/platform/support/policy

Microsoft führt das Outlook Object Model als verfügbar für klassisches Outlook und nicht unterstützt für das neue Outlook: https://support.microsoft.com/en-us/outlook/getstarted/feature-comparison-between-new-outlook-and-classic-outlook

## Implementierte Komponenten

### OutlookCalendarService
- Verbindet sich über COM mit einer bereits laufenden Instanz von Outlook.Application.
- Liest den Standardkalender.
- Sucht Termine im nächsten 24-Stunden-Fenster; laufende Termine der letzten drei Minuten werden beim Scan mit berücksichtigt.
- Sortiert nach Startzeit und verarbeitet bis zu 200 Treffer.
- Kalender-Scan alle 15 Sekunden.
- Alle Outlook-COM-Aufrufe laufen derzeit synchron auf dem WPF-STA-Thread.

### MeetingLinkExtractor
- Extrahiert Teams-, Zoom- und Webex-URLs aus dem Terminkörper.
- Ein Link wird niemals automatisch geöffnet; der Benutzer muss Teilnehmen anklicken.

### Alarmablauf
- Standard-Vorwarnzeit: 60 Sekunden.
- Alarmton wird alle 5 Sekunden wiederholt.
- Vordergrundaktivierung wird alle 2 Sekunden erneut angefordert.
- Snooze: 20 Sekunden oder 1 Minute.
- Nach Dismiss wird dieselbe Termininstanz während der laufenden Anwendung nicht erneut alarmiert.
- Wiederholungstermine werden anhand einer Kombination aus Outlook-Element-ID und Startzeit getrennt.

### MultiMonitorOverlayService
- Erstellt auf jedem Screen.AllScreens-Monitor ein eigenes randloses WinForms-Fenster.
- Fenster werden mit TopMost angezeigt und fangen normale Mausinteraktionen auf dem jeweiligen Monitor ab.
- Die primäre Anzeige wird zuletzt aktiviert.
- Ein gemeinsamer Alarmzustand steuert alle Fenster.

### FocusManager
- Ruft Activate, BringToFront, ShowWindow, BringWindowToTop und SetForegroundWindow auf.
- Prüft, ob das Overlay tatsächlich das Vordergrundfenster ist.
- Wenn der Fokuswechsel abgelehnt wird, wird FlashWindowEx als zusätzlicher Hinweis angefordert.
- Der Alarmton läuft unabhängig davon weiter.

## Bedienung und Notausstieg
- Testalarm über das Hauptfenster.
- Sichtbarer Button NOTAUSSTIEG auf jedem Overlay.
- Globale Tastenkombination: Strg + Shift + F12.
- Die Anwendung registriert nur diese einzelne Tastenkombination. Sie installiert keinen globalen Low-Level-Tastatur- oder Maushook.

## Windows-Build
GitHub Actions baut das Projekt auf Windows mit .NET 10. Der Workflow erstellt zusätzlich einen selbstenthaltenden win-x64-Publish-Ordner, packt ihn als ZIP und lädt ihn als 14 Tage verfügbares Workflow-Artefakt hoch. Der Build ist kompiliert; ein echter Lauf mit Outlook und mehreren physischen Monitoren ist noch nicht bestätigt.

## Fensterverhalten und Sicherheitsgrenzen
Die Overlays sind normale Topmost-Fenster in der angemeldeten Windows-Sitzung. Sie decken die Monitorflächen ab und fangen normale Maus-Klicks auf darunterliegenden Apps ab. Sie sind kein UAC-Fenster und kein Secure Desktop.

Windows kann eine erzwungene Fokusübernahme blockieren. Die Anwendung darf und kann nicht den UAC Secure Desktop übernehmen. Systemtastenkombinationen, Strg+Alt+Entf, Task-Manager, Anmeldebildschirm sowie geschützte oder exklusive Vollbildoberflächen bleiben außerhalb der Kontrolle der Anwendung. Diese Grenzen werden nicht umgangen.

## Bekannte Einschränkungen v0.1
- Noch kein klassischer Installer und keine automatische Anmeldung beim Windows-Start.
- Noch keine dauerhafte Benutzereinstellung oder Konfigurationsdatei.
- Outlook muss laufen, bevor die Kalenderabfrage funktioniert.
- COM-Kalenderabfragen laufen synchron auf dem UI-Thread; sehr große Kalender könnten die Oberfläche kurzzeitig verzögern.
- Der Prototyp berücksichtigt zunächst nur den Standardkalender.
- Mehrere gleichzeitig beginnende Termine werden noch nicht vollständig behandelt.
- Verpasste Termine nach längerer Abwesenheit oder nach Ruhezustand werden noch nicht zuverlässig rekonstruiert.
- Fokus- und Mehrmonitorverhalten müssen auf realer Windows-Hardware getestet werden.

## Nächste technische Schritte
1. Self-contained ZIP erzeugen und als Artefakt aus dem Workflow laden.
2. COM-Zugriff mit Microsoft 365 klassischem Outlook praktisch testen.
3. Mehrmonitor-Tests mit unterschiedlichen Auflösungen und Skalierungen durchführen.
4. Scheduler und Konfiguration aus dem Hauptfenster in eigene Services auslagern.
5. Tests für Snooze, Terminänderungen, Zeitzonen und Sommerzeit ergänzen.
6. COM-Aufrufe aus dem UI-Thread herauslösen, ohne die Outlook-STA-Anforderungen zu verletzen.
