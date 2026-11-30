# Technischer Entwurf

## Architekturentscheidung v0.4

- **Sprache / Runtime:** C# auf .NET 10 LTS
- **Hauptfenster:** WPF
- **Mehrbildschirm-Overlays:** WinForms-Fenster, je ein rahmenloses Fenster pro angeschlossenem Monitor
- **Kalenderzugriff:** Outlook Object Model (COM), an eine bereits laufende klassische Outlook-Instanz gebunden
- **COM-Ausführung:** ein dauerhafter STA-Dispatcher mit echtem Windows/WPF-Nachrichtenpump; Kalenderabfragen werden serialisiert. Ein OLE Message Filter wiederholt vorübergehend abgelehnte COM-Aufrufe bis zu 15 Sekunden
- **Alarmplanung:** DispatcherTimer auf dem WPF-UI-Thread; COM-Kalenderzugriffe laufen nicht mehr auf dem UI-Thread
- **Verteilung:** selbstenthaltende Single-File-Veröffentlichung für Windows x64

.NET 10 ist am 27. November 2026 eine unterstützte LTS-Version. Die offizielle Support-Richtlinie nennt den 14. November 2028 als Supportende: https://dotnet.microsoft.com/en-us/platform/support/policy

Microsoft führt das Outlook Object Model als verfügbar für klassisches Outlook und nicht unterstützt für das neue Outlook: https://support.microsoft.com/en-us/outlook/getstarted/feature-comparison-between-new-outlook-and-classic-outlook

## Implementierte Komponenten

### OutlookCalendarService
- Verbindet sich über COM mit einer bereits laufenden Instanz von Outlook.Application.
- Alle Scans laufen nacheinander auf einem langlebigen STA-Dispatcher-Thread mit Nachrichtenpumpe; es wird kein neuer COM-Thread pro Poll erzeugt.
- Ein OLE Message Filter wiederholt RPC_E_CALL_REJECTED und RPC_E_SERVERCALL_RETRYLATER in 250-ms-Abständen, maximal 15 Sekunden.
- Liest den Standardkalender.
- Sucht Termine im nächsten 24-Stunden-Fenster; laufende Termine der letzten drei Minuten werden beim Scan mit berücksichtigt.
- Datumsfilter werden in lokalem Windows-Datums-/Zeitformat an Outlook übergeben.
- Sortiert nach Startzeit und begrenzt die Traversierung auf maximal 200 Einträge pro Scan.
- Der Scheduler materialisiert nur den frühesten nicht erledigten Termin und – falls erforderlich – den zuvor überwachten Outlook-Eintrag. Der Terminkörper (`Body`) und der Meeting-Link werden nur für diese maximal zwei Termine gelesen, nicht für jeden Kalendereintrag.
- Kalender-Scan alle 15 Sekunden; parallele Scans werden verhindert.
- COM-Fehler zeigen Verbindungsschritt, HRESULT-Code und eine passende Handlungsanweisung. Unerwartete Ausnahmen werden im Hauptfenster mit Fehlertyp, Meldung, HRESULT und bis zu drei Ebenen innerer Ausnahmen dargestellt; auch bei leerer Ausnahmemeldung bleibt der Fehlertyp sichtbar.
- Vor dem Lesen wird geprüft, ob `OUTLOOK.EXE` läuft. Die Verbindung zur Running Object Table (ROT) wiederholt `MK_E_UNAVAILABLE` bis zu acht Sekunden, da Office die laufende COM-Instanz verzögert registrieren kann.

### MeetingLinkExtractor
- Extrahiert Teams-, Zoom- und Webex-URLs aus dem Terminkörper.
- Ein Link wird niemals automatisch geöffnet; der Benutzer muss Teilnehmen anklicken.

### Alarmablauf
- Standard-Vorwarnzeit: 60 Sekunden.
- Alarmton wird alle 5 Sekunden wiederholt.
- Vordergrundaktivierung wird alle 2 Sekunden erneut angefordert.
- Snooze: 1 Minute oder 5 Minuten.
- Nach Dismiss wird dieselbe Termininstanz während der laufenden Anwendung nicht erneut alarmiert.
- Wiederholungstermine werden anhand einer Kombination aus Outlook-Element-ID und Startzeit getrennt.

### MultiMonitorOverlayService
- Erstellt auf jedem Screen.AllScreens-Monitor ein eigenes randloses WinForms-Fenster.
- Fenster werden mit TopMost angezeigt und fangen normale Mausinteraktionen auf dem jeweiligen Monitor ab.
- Die primäre Anzeige wird zuletzt aktiviert.
- Ein gemeinsamer Alarmzustand steuert alle Fenster.
- Die Oberfläche verwendet ein helles Grün-/Salbei-Farbsystem; Alarmdialoge nutzen dunkles Waldgrün mit hellgrünen Akzenten.

### FocusManager
- Ruft Activate, BringToFront, ShowWindow, BringWindowToTop und SetForegroundWindow auf.
- Prüft, ob das Overlay tatsächlich das Vordergrundfenster ist.
- Wenn der Fokuswechsel abgelehnt wird, wird FlashWindowEx als zusätzlicher Hinweis angefordert.
- Der Alarmton läuft unabhängig davon weiter.

## Bedienung und Notausstieg
- Testalarm über das Hauptfenster.
- Dezenter, kleiner Textlink „Notausstieg“ am unteren Rand jedes Alarmfensters.
- Globale Tastenkombination: Strg + Shift + T.
- Die Tastenkombination wird nur während eines aktiven Alarms registriert und nach Snooze, Bestätigung oder Notausstieg wieder freigegeben.
- Ist die Tastenkombination bereits belegt, bleibt der anklickbare Textlink verfügbar.
- Die Anwendung installiert keinen globalen Low-Level-Tastatur- oder Maushook.

## Windows-Build – einzelne EXE
- Windows-x64, self-contained, PublishSingleFile.
- Managed Abhängigkeiten und .NET-Runtime werden in OutlookTerminAssistent.exe gebündelt.
- Native Laufzeitbibliotheken werden mit IncludeNativeLibrariesForSelfExtract ebenfalls in die EXE eingebettet und beim Programmstart in einen temporären .NET-Ordner entpackt.
- Der veröffentlichte Ordner enthält nur die EXE; das GitHub-Actions-Artefakt wird als einzelnes EXE-Artefakt bereitgestellt.
- Die Single-File-Komprimierung ist deaktiviert, um Dekomprimierungsarbeit beim Start zu vermeiden; die ausführbare Datei kann dadurch größer sein.
- Beide Windows-EXEs werden im CI mit einem selbstsignierten Code-Signing-Zertifikat mit dem Subjekt `CN=Jeff Amedegnato` signiert. Da es nicht von einer öffentlichen Zertifizierungsstelle bestätigt ist, können „Unbekannter Herausgeber“ und SmartScreen-Warnungen weiterhin auftreten.

## Fensterverhalten und Sicherheitsgrenzen
Die Overlays sind normale Topmost-Fenster in der angemeldeten Windows-Sitzung. Sie decken die Monitorflächen ab und fangen normale Maus-Klicks auf darunterliegenden Apps ab. Sie sind kein UAC-Fenster und kein Secure Desktop.

Windows kann eine erzwungene Fokusübernahme blockieren. Die Anwendung darf und kann nicht den UAC Secure Desktop übernehmen. Systemtastenkombinationen, Strg+Alt+Entf, Task-Manager, Anmeldebildschirm sowie geschützte oder exklusive Vollbildoberflächen bleiben außerhalb der Kontrolle der Anwendung. Diese Grenzen werden nicht umgangen.

## Bekannte Einschränkungen v0.4
- Noch kein klassischer Installer und keine automatische Anmeldung beim Windows-Start.
- Noch keine dauerhafte Benutzereinstellung oder Konfigurationsdatei.
- Klassisches Outlook muss laufen und sein Profil geladen haben, bevor die Kalenderabfrage funktioniert. Bei der ROT-Registrierung wird bis zu acht Sekunden auf die COM-Verfügbarkeit gewartet.
- Der Prototyp berücksichtigt zunächst nur den Standardkalender.
- Mehrere gleichzeitig beginnende Termine werden noch nicht vollständig behandelt.
- Verpasste Termine nach längerer Abwesenheit oder nach Ruhezustand werden noch nicht zuverlässig rekonstruiert.
- Fokus- und Mehrmonitorverhalten müssen auf realer Windows-Hardware getestet werden.
- Ein echter Outlook-Laufzeittest ist nicht durch einen erfolgreichen CI-Build ersetzt.

## Nächste technische Schritte
1. Single-File-Build mit klassischem Outlook unter Microsoft 365 praktisch testen.
2. Mehrmonitor-Tests mit unterschiedlichen Auflösungen und Skalierungen durchführen.
3. COM-Verhalten bei Outlook-Synchronisierung und geöffneten Dialogen prüfen.
4. Scheduler und Konfiguration langfristig aus dem Hauptfenster auslagern.
5. Tests für Snooze, Terminänderungen, Zeitzonen und Sommerzeit ergänzen.
6. Installer und automatische Anmeldung optional ergänzen.
