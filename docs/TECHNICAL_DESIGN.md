# Technischer Entwurf – Outlook Termin Assistent

## Ziel und unterstützte Plattform

- Sprache / Runtime: C# auf .NET 10 für Windows
- Hauptfenster: WPF
- Erinnerungsfenster und Bildschirm-Dimmer: WinForms
- Kalenderzugriff: Outlook Object Model (COM), ausschließlich zur bereits laufenden klassischen Outlook-Instanz
- Ziel: Windows 10/11 x64 und klassisches Outlook für Windows
- Nicht unterstützt: neues Outlook für Windows und Outlook im Browser

Die Anwendung startet Outlook nicht selbst und erstellt kein neues MAPI-Profil. Sie bindet sich an die in der Windows Running Object Table registrierte Instanz von `Outlook.Application`.

## Architektur

### Start und Prozesslebenszyklus

- Das WPF-Hauptfenster wird unmittelbar erstellt.
- Die Outlook-COM-Komponente wird verzögert über einen Hintergrundtask initialisiert, damit die erste Fensterdarstellung nicht auf Outlook wartet.
- Ein langlebiger STA-Dispatcher mit Windows-Nachrichtenpumpe serialisiert sämtliche Outlook Object Model-Aufrufe.
- Das Hauptfenster verwendet einen DispatcherTimer mit einem Sekundentakt für Countdown und Alarmplanung.
- Im versteckten Tray-Modus werden keine unsichtbaren Dashboard-Texte sekündlich neu geschrieben; Kalender-Polling und Alarmplanung laufen weiter.
- Eine lokale Mutex-Sperre mit dem Namen `Local\\OutlookTerminAssistent` verhindert doppelte Anwendungsinstanzen.

### OutlookCalendarService

- Prüft zunächst, ob `OUTLOOK.EXE` läuft.
- Verbindet sich über `CLSIDFromProgID` und `GetActiveObject` mit der laufenden COM-Instanz.
- Wiederholt eine verzögerte ROT-Registrierung (`MK_E_UNAVAILABLE`) bis zu acht Sekunden in 250-ms-Abständen.
- Öffnet den Standardkalender des MAPI-Namespace.
- Sortiert nach `[Start]`, aktiviert `IncludeRecurrences` und filtert auf das Zeitfenster.
- Zeitfilter werden im lokalen Windows-Datums-/Zeitformat an Outlook übergeben.
- Berücksichtigt den Zeitraum der nächsten 24 Stunden sowie die letzten drei Minuten für bereits begonnene Termine.
- Begrenzt die Traversierung auf maximal 200 Einträge pro Scan.
- Materialisiert nur den frühesten nicht erledigten Termin und – sofern ein anderer Termin bereits überwacht wird – eine aktualisierte Kopie dieses Termins.
- Der potenziell große Outlook-Terminkörper (`Body`) und der darin erkannte Beitrittslink werden nur für diese maximal zwei Termine gelesen.
- Einzelne nicht mehr verfügbare oder nicht konvertierbare Kalendereinträge werden übersprungen und ohne Betreff, Ort, Body oder Meeting-Link lokal protokolliert.
- Das Erreichen des 200-Einträge-Limits wird protokolliert, weil spätere Termine in einem stark belegten Kalender sonst außerhalb des Scans liegen können.
- COM-Referenzen werden explizit freigegeben.
- Kalender-Polling erfolgt alle 15 Sekunden; parallele Scans werden verhindert.

### Outlook-COM-Robustheit

- Ein OLE Message Filter behandelt vorübergehende Server-Busy-/Call-Rejected-Antworten.
- Aufrufe werden alle 250 ms bis maximal 15 Sekunden erneut versucht.
- Alle COM-Aufrufe bleiben auf demselben STA-Thread; es wird kein neuer COM-Thread pro Poll erzeugt.
- Der Message Filter wird nach dem Kalenderaufruf zurückgesetzt.
- Kritische COM-Fehler werden mit betroffenem Schritt und HRESULT angezeigt und lokal protokolliert.
- Diese Architektur ersetzt keine Tests gegen echte Outlook-Profile und produktive Microsoft-365-Synchronisierung.

### MeetingLinkExtractor

- Erkennt Beitrittslinks für Microsoft Teams, Zoom und Webex im Outlook-Terminkörper.
- Es findet kein automatischer Meeting-Beitritt statt.
- Ein gefundener Link wird nur nach bewusstem Klick auf „Meeting beitreten“ geöffnet.

### Alarmplanung und persistenter Zustand

- Konfigurierbare Vorlaufzeit: 1, 2, 5, 10, 15 oder 30 Minuten.
- Alarmton wird während des aktiven Alarms alle fünf Sekunden wiederholt.
- Die Anwendung fordert den Vordergrund während des Alarms alle zwei Sekunden erneut an.
- Snooze: eine oder fünf Minuten.
- Erledigte Termininstanzen werden lokal in den Benutzereinstellungen gespeichert. Die Liste ist auf 256 Einträge begrenzt.
- Wiederkehrende Vorkommen werden anhand von Outlook-Element-ID und Startzeit getrennt.
- Ein Snooze speichert die zugehörige Termininstanz und den lokalen Zeitpunkt. Beim Neustart wird der Zeitpunkt nur auf diese Termininstanz angewendet.
- Die Erinnerungszeit-Berechnung liegt in einer separaten, automatisiert getesteten Klasse.
- Überlappende Besprechungen und mehrere gestaffelte Erinnerungen pro Termin sind noch nicht vollständig umgesetzt.

### MultiMonitorOverlayService

- Erstellt pro erkanntem `Screen.AllScreens`-Monitor ein rahmenloses Dimmer-Fenster und ein synchronisiertes Erinnerungsfenster.
- Die Fenster werden als Topmost angezeigt und fangen normale Mausinteraktionen auf den abgedeckten Monitoren ab.
- Die Fokusanforderung wird für die Monitore koordiniert.
- Bei blockierter Windows-Fokusübernahme laufen Alarmton und erneute Aktivierungsversuche weiter.
- Änderungen an der Windows-Monitoranordnung werden über `SystemEvents.DisplaySettingsChanged` erkannt. Aktive Dimmer und Erinnerungsfenster werden auf dem WPF-UI-Thread mit der neuen Monitorliste neu aufgebaut.
- UAC Secure Desktop, Strg+Alt+Entf, Task-Manager und geschützte Systemoberflächen werden nicht nachgebildet oder umgangen.

### Präsentationsschutz

- PresentationProtectionService fragt SHQueryUserNotificationState aus shell32.dll ab.
- QUNS_NOT_PRESENT, QUNS_RUNNING_D3D_FULL_SCREEN und QUNS_PRESENTATION_MODE blockieren die Alarmdarstellung.
- QUNS_BUSY wird nicht allein als Beweis für eine Präsentation verwendet, da Windows damit sowohl beliebige Vollbildanwendungen als auch aktive Präsentationseinstellungen meldet. Stattdessen erkennt `FullscreenWindowDetector` sichtbare Fenster fremder Prozesse, deren Fensterrechteck einen Monitor vollständig abdeckt. Fenster des eigenen Prozesses werden ausgeschlossen, damit Dimmer und Erinnerungsdialog den Alarm nicht selbst unterdrücken.
- Das Hauptfenster registriert sich über WTSRegisterSessionNotification für Sitzungswechsel. Sperren, Entsperren, An-/Abmeldung und Konsolen-/Remote-Disconnect werden direkt behandelt. WM_SETTINGCHANGE löst eine erneute Abfrage aus, wenn Windows Präsentationseinstellungen oder den Sitzungszustand ändert.
- QUNS_ACCEPTS_NOTIFICATIONS gibt die normale Alarmdarstellung frei. QUNS_QUIET_TIME wird nicht als Präsentationsschutz behandelt, da es kein aktiver Präsentationszustand ist.
- Während ein eigenes Mehrmonitor-Erinnerungs-Overlay sichtbar ist, wird nur QUNS_BUSY nicht erneut als externer Präsentationsstatus gewertet. Der Status wird vor dem Öffnen des Overlays weiterhin normal geprüft; QUNS_NOT_PRESENT, QUNS_RUNNING_D3D_FULL_SCREEN und QUNS_PRESENTATION_MODE bleiben auch während eines aktiven Overlays geschützt. Damit verhindert die Anwendung, dass ihr eigener Vollbild-Dimmer den Alarm selbst beendet.
- Bei aktivem Schutz werden vorhandene Overlays geschlossen, der globale Notausstieg freigegeben und die Alarmplanung nicht als erledigt markiert. Nach Ende des Schutzes löst der nächste Timer-Tick den überfälligen Alarm aus.
- Die Zustandsabfrage erfolgt im bestehenden Ein-Sekunden-Timer und zusätzlich ereignisgesteuert bei Windows-Einstellungs- und Sitzungsänderungen. Ein Fehler der Shell-API wird protokolliert; die unabhängige Vollbildfenster-Erkennung und die manuelle Schutzfunktion bleiben verfügbar.
- Die Erkennung ist standardmäßig aktiviert und über das Tray-Menü abschaltbar. Eine zusätzliche manuelle Aktivierung ist über Dashboard und Tray möglich; sie bleibt absichtlich nur bis zum Prozessende aktiv.

### FocusManager und Notausstieg

- Die Anwendung versucht normale Windows-Fensteraktivierung über dokumentierte Fensterfunktionen.
- Wenn Windows die Fokusübernahme blockiert, wird zusätzlich ein Taskleisten-Blinkhinweis angefordert.
- Der globale Notausstieg `Strg + Shift + T` wird nur während eines aktiven Alarms registriert und danach freigegeben.
- Ist die Tastenkombination belegt, bleibt der anklickbare Notausstieg im Alarmfenster verfügbar.
- Es werden keine globalen Low-Level-Tastatur- oder Maushooks installiert.

## Einstellungen, Diagnose und Hintergrundbetrieb

Die Benutzereinstellungen liegen lokal unter:

`%LOCALAPPDATA%\\OutlookTerminAssistent\\settings.json`

Gespeichert werden:
- `RunInBackground`
- `StartWithWindows`
- `ReminderLeadTimeSeconds`
- `DismissedMeetingIds` (maximal 256 IDs)
- `SnoozedMeetingEntryId`
- `SnoozedUntilLocal`

Der optionale Windows-Autostart verwendet den benutzerbezogenen Registry-Pfad `HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Run` und benötigt keine Administratorrechte.

Die Einstellungen werden zunächst in eine temporäre Datei im selben Verzeichnis geschrieben, auf den Datenträger geleert und anschließend atomar ersetzt. Fehlerhaftes JSON wird vor dem Rückfall auf Standardwerte unter einem zeitgestempelten Dateinamen gesichert. Eine versionierte Konfigurationsmigration ist noch offen.

Das Diagnoseprotokoll liegt unter `%LOCALAPPDATA%\\OutlookTerminAssistent\\logs\\application.log`. Es speichert Kategorien, Zeitstempel, Exception-Typen und HRESULT-Werte. Kalenderinhalte wie Betreff, Ort, Body und Meeting-URLs gehören nicht in dieses Protokoll. Die Logdatei ist auf 512 KB begrenzt; eine vorherige Datei wird als `.1` aufbewahrt.

## Visuelles Erscheinungsbild

Die Anwendung verwendet eine zentrale Klasse `BrandPalette` mit den abgestimmten Blau- und Grauwerten. Die Originalfarben bleiben unverändert; abgeleitete Farben werden nur für Interaktionszustände und lesbare Textkontraste eingesetzt. Das Produkt selbst bleibt eine eigenständige Entwicklung von Jeff Amedegnato, vorgesehen für den Einsatz bei KOSTAL. Eine offizielle KOSTAL-Veröffentlichung oder -Freigabe wird nicht behauptet.

Die Farb- und Kontrastregeln stehen in [VISUAL_IDENTITY.md](VISUAL_IDENTITY.md). Das App-Symbol ist ein eigenständiges Kalender-Symbol und kein offizielles Unternehmenslogo.

## Build und Verteilung

- Windows x64, Single-File-Publish.
- Fast-Start-Ausgabe benötigt die .NET 10 Desktop Runtime x64.
- Self-contained-Ausgabe enthält die .NET-Laufzeit.
- CI baut beide Varianten, führt automatisierte Tests aus, signiert sie und prüft die Authenticode-Signaturen.
- Ohne öffentlich vertrauenswürdiges Zertifikat kann Windows weiterhin „Unbekannter Herausgeber“ bzw. eine SmartScreen-Warnung anzeigen.
- Das Release wird nach einem erfolgreichen Build auf `main` aus dem zugehörigen Workflow-Artefakt und den passenden Release Notes erzeugt.

## Bekannte Einschränkungen und nächste technische Schritte

1. Die automatisierten Tests decken bislang nur die deterministische Erinnerungszeit- und Snooze-Berechnung ab.
2. Der COM-Zugriff ist an den Standardkalender gebunden; zusätzliche Konten und freigegebene Kalender sind offen.
3. Neue, geänderte, abgesagte und gelöschte Termine sowie Serienausnahmen müssen gegen echte Outlook-Profile getestet werden.
4. Überlappende Besprechungen und mehrere Erinnerungsstufen sind offen.
5. Die Einstellungsdatei hat noch keine Schema-Version oder Migration.
6. Standby/Wiederaufnahme, Uhrzeitänderung und lange Synchronisationsunterbrechungen benötigen Tests auf Zielgeräten.
7. Monitorwechsel, unterschiedliche DPI-Skalierung und Fokusverhalten müssen auf realer Windows-Hardware geprüft werden.

Ein erfolgreicher CI-Build belegt Kompilierung, Publish und automatisierte Tests. Er belegt ausdrücklich keinen erfolgreichen Outlook-COM-Laufzeittest auf einem bestimmten Benutzer-PC.
