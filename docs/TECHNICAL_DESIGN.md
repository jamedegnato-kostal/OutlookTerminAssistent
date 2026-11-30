# Technischer Entwurf – Outlook Termin Assistent

## Ziel und unterstützte Plattform

- Sprache / Runtime: C# auf .NET 10 für Windows
- Hauptfenster: WPF
- Erinnerungsfenster und Bildschirm-Dimmer: WinForms
- Kalenderzugriff: Outlook Object Model (COM), ausschließlich zur bereits laufenden klassischen Outlook-Instanz
- Ziel: Windows 10/11 x64 und klassisches Outlook für Windows
- Nicht unterstützt: neues Outlook für Windows und Outlook im Browser

Die Anwendung startet Outlook nicht selbst und erstellt kein neues MAPI-Profil.
Sie bindet sich an die in der Windows Running Object Table registrierte Instanz
von `Outlook.Application`.

## Architektur

### Start und Prozesslebenszyklus

- Das WPF-Hauptfenster wird unmittelbar erstellt.
- Die Outlook-COM-Komponente wird verzögert über einen Hintergrundtask initialisiert, damit die erste Fensterdarstellung nicht auf Outlook wartet.
- Ein langlebiger STA-Dispatcher mit Windows-Nachrichtenpumpe serialisiert sämtliche Outlook Object Model-Aufrufe.
- Das Hauptfenster verwendet einen DispatcherTimer mit einem Sekundentakt für Countdown und Alarmplanung.
- Im versteckten Tray-Modus werden keine unsichtbaren Dashboard-Texte sekündlich neu geschrieben; Kalender-Polling und Alarmplanung laufen weiter.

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
- Einzelne nicht mehr verfügbare bzw. nicht konvertierbare Kalendereinträge werden übersprungen; kritische COM-Fehler werden mit Schritt und HRESULT weitergegeben.
- COM-Referenzen werden explizit freigegeben.
- Kalender-Polling erfolgt alle 15 Sekunden; parallele Scans werden verhindert.

### Outlook-COM-Robustheit

- Ein OLE Message Filter behandelt vorübergehende Server-Busy-/Call-Rejected-Antworten.
- Aufrufe werden alle 250 ms bis maximal 15 Sekunden erneut versucht.
- Alle COM-Aufrufe bleiben auf demselben STA-Thread; es wird kein neuer COM-Thread pro Poll erzeugt.
- Der Message Filter wird nach dem Kalenderaufruf zurückgesetzt.
- Diese Architektur ersetzt keine Tests gegen echte Outlook-Profile und produktive Microsoft-365-Synchronisierung.

### MeetingLinkExtractor

- Erkennt Beitrittslinks für Microsoft Teams, Zoom und Webex im Outlook-Terminkörper.
- Es findet kein automatischer Meeting-Beitritt statt.
- Ein gefundener Link wird nur nach bewusstem Klick auf „Meeting beitreten“ geöffnet.

### Alarmplanung

- Konfigurierbare Vorlaufzeit: 1, 2, 5, 10, 15 oder 30 Minuten.
- Alarmton wird während des aktiven Alarms alle fünf Sekunden wiederholt.
- Die Anwendung fordert den Vordergrund während des Alarms alle zwei Sekunden erneut an.
- Snooze: eine oder fünf Minuten.
- Ein erledigter Termin wird während der laufenden Anwendung über eine In-Memory-ID-Menge unterdrückt.
- Wiederkehrende Vorkommen werden anhand von Outlook-Element-ID und Startzeit getrennt.
- Die Liste erledigter Termine wird derzeit nicht über einen Prozessneustart hinweg gespeichert.
- Überlappende Besprechungen und mehrere gestaffelte Erinnerungen pro Termin sind noch nicht vollständig umgesetzt.

### MultiMonitorOverlayService

- Erstellt pro erkanntem `Screen.AllScreens`-Monitor ein rahmenloses Dimmer-Fenster und ein synchronisiertes Erinnerungsfenster.
- Die Fenster werden als Topmost angezeigt und fangen normale Mausinteraktionen auf den abgedeckten Monitoren ab.
- Die Fokusanforderung wird für die Monitore koordiniert.
- Bei blockierter Windows-Fokusübernahme laufen Alarmton und erneute Aktivierungsversuche weiter.
- UAC Secure Desktop, Strg+Alt+Entf, Task-Manager und geschützte Systemoberflächen werden nicht nachgebildet oder umgangen.

### FocusManager und Notausstieg

- Die Anwendung versucht normale Windows-Fensteraktivierung über dokumentierte Fensterfunktionen.
- Wenn Windows die Fokusübernahme blockiert, wird zusätzlich ein Taskleisten-Blinkhinweis angefordert.
- Der globale Notausstieg `Strg + Shift + T` wird nur während eines aktiven Alarms registriert und danach freigegeben.
- Ist die Tastenkombination belegt, bleibt der anklickbare Notausstieg im Alarmfenster verfügbar.
- Es werden keine globalen Low-Level-Tastatur- oder Maushooks installiert.

## Einstellungen und Hintergrundbetrieb

Die Benutzereinstellungen liegen lokal unter:

`%LOCALAPPDATA%\\OutlookTerminAssistent\\settings.json`

Gespeichert werden:
- `RunInBackground`
- `StartWithWindows`
- `ReminderLeadTimeSeconds`

Der optionale Windows-Autostart verwendet den benutzerbezogenen Registry-Pfad
`HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Run` und benötigt keine Administratorrechte.

Die KOSTAL-Ausgabe schreibt die Einstellungen zunächst in eine temporäre
Datei im selben Verzeichnis und ersetzt anschließend die Zieldatei. Damit wird
ein teilweise geschriebener JSON-Zustand bei einem Prozessabbruch vermieden.
Ein versioniertes Konfigurationsschema und automatische Migrationen sind noch
offen.

Die App verwendet eine lokale Mutex-Sperre
`Local\\OutlookTerminAssistent.KostalEdition`. Ein zweiter Start zeigt einen
Hinweis an und beendet den zusätzlichen Prozess, damit keine doppelten
Countdown- und Alarmprozesse entstehen.

## KOSTAL-Edition – visuelles System in main

Die KOSTAL-Farbgestaltung und das eigenständige Kalender-Symbol wurden in PR
#23 geprüft und am 30. November 2026 nach `main` gemergt. Die vor dem Branding
veröffentlichte Release-Version `v0.8.0` bleibt unverändert und enthält diese
visuellen Änderungen nicht.

| Farbe | HEX | Verwendung |
|---|---:|---|
| KOSTAL-Blau dunkel | `#4B73A5` | Primäre Aktion, Countdown, Branding |
| KOSTAL-Blau mittel | `#8CAFD2` | Sekundärflächen und Akzente |
| Hellblau | `#D2E3EB` | Karten-/Timerflächen |
| Schwarz | `#000000` | Marken-Neutralfarbe |
| Grau dunkel | `#828787` | Zurückhaltende/disabled Elemente |
| Grau mittel | `#C8CDCD` | Rahmen und Trennlinien |
| Grau hell | `#EBEDED` | App-Hintergrund |

Für kleine Texte werden kontraststarke neutrale Textfarben verwendet:
`#1F2A34` und `#505C66`. Weißer Text auf KOSTAL-Blau dunkel erreicht
4,89:1 Kontrast. Die Farb- und Kontrastregeln sind in
[KOSTAL_BRAND.md](KOSTAL_BRAND.md) dokumentiert.

Das App-Symbol ist ein eigenständiges Kalender-Symbol in dieser Farbpalette;
es verwendet kein offizielles KOSTAL-Unternehmenslogo und stellt keine
offizielle Freigabe oder Unterstützung durch KOSTAL dar.

## Build und Verteilung

- Windows x64, Single-File-Publish.
- Fast-Start-Ausgabe benötigt die .NET 10 Desktop Runtime x64.
- Self-contained-Ausgabe enthält die .NET-Laufzeit.
- CI baut beide Varianten, signiert sie und prüft die Authenticode-Signaturen.
- Ohne öffentlich vertrauenswürdiges Zertifikat kann Windows weiterhin „Unbekannter Herausgeber“ bzw. eine SmartScreen-Warnung anzeigen.
- Der Release `v0.8.0` bleibt der vorherige Stand ohne KOSTAL-Branding. Ein neuer KOSTAL-Release erfordert noch praktische Tests mit klassischem Outlook, mehreren Monitoren und DPI-Skalierung.

## Bekannte Einschränkungen und nächste technische Schritte

1. Es gibt noch keinen automatisierten Test-Lauf für Outlook-Serientermine, Terminänderungen, Sommerzeit und Dismissal-Verhalten.
2. Der COM-Zugriff ist an den Standardkalender gebunden; zusätzliche Konten und freigegebene Kalender sind offen.
3. Mehrere gleichzeitig beginnende Termine und mehrere Erinnerungsstufen sind offen.
4. Eine Dismissal-Liste geht beim Beenden der Anwendung verloren.
5. Die Einstellungsdatei hat noch keine Schema-Version oder Migration; fehlerhaftes JSON führt derzeit zum Rückfall auf Standardwerte.
6. Standby/Wiederaufnahme, Uhrzeitänderung und lange Synchronisationsunterbrechungen benötigen Tests auf Zielgeräten.
7. Monitorwechsel, unterschiedliche DPI-Skalierung und Fokusverhalten müssen auf realer Windows-Hardware geprüft werden.

Ein erfolgreicher CI-Build belegt Kompilierung, Publish und Signaturprüfung. Er
belegt ausdrücklich keinen erfolgreichen Outlook-COM-Laufzeittest auf einem
bestimmten Benutzer-PC.
