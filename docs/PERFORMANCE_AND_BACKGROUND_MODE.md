# Startverhalten, Leistung und Hintergrundbetrieb

## Leistungsverbesserungen v0.8.0

- Der Outlook-Scan liest den potenziell großen Terminkörper nicht mehr für jeden Kalender-Eintrag, sondern nur für den nächsten nicht erledigten und den aktuell überwachten Termin.
- Im unsichtbaren Tray-Modus werden keine Dashboard-Texte mehr sekündlich geschrieben.
- WPF-Countdown-Pinsel werden eingefroren und wiederverwendet; das Alarmfenster aktualisiert seinen Status nur beim Wechsel über den Terminbeginn.


## Schnellstart

Version 0.7 nimmt die Outlook-Initialisierung aus dem synchronen Fensterkonstruktor:

- Das WPF-Hauptfenster wird zuerst erstellt und angezeigt.
- Der langlebige Outlook-STA-Dispatcher wird erst beim ersten Kalenderabruf über einen Hintergrundtask initialisiert.
- Der Kalenderabruf läuft weiter asynchron, sodass die erste Darstellung nicht auf eine Outlook-COM-Verbindung wartet.
- Die Outlook-STA-Thread-Erzeugung blockiert nicht mehr den synchronen WPF-Fensterkonstruktor.
- Das Release bietet eine Framework-dependent Fast-Start-Einzel-EXE sowie eine portable selbstenthaltende Einzel-EXE; ReadyToRun ist in keiner Variante standardmäßig aktiviert.

Die bisherige portable Einzel-EXE verwendet `IncludeNativeLibrariesForSelfExtract=true`. Dadurch werden native .NET-Laufzeitbibliotheken aus dem Bundle nach `%TEMP%\\.net` extrahiert, bevor der verwaltete App-Code und damit auch das WPF-Fenster starten kann. Deshalb reichte das verzögerte Initialisieren des Outlook-STA-Threads allein nicht aus, um den sichtbaren Prozessstart deutlich zu beschleunigen.

Version 0.7 veröffentlicht zusätzlich eine Framework-dependent Fast-Start-EXE. Sie bündelt weiterhin die App in einer einzelnen EXE, nutzt aber die auf Windows installierte .NET 10 Desktop Runtime und enthält die native Laufzeit nicht selbst. Dadurch entfällt das Bundle-Entpacken der nativen .NET-Runtime beim App-Start. Voraussetzung ist die einmalige Installation der .NET 10 Desktop Runtime x64. Die vollständig selbstenthaltende EXE bleibt als portable Alternative erhalten.

ReadyToRun wurde im CI testweise aktiviert. Die unkomprimierte EXE-Datei maß dabei rund 190,9 MB gegenüber rund 173,1 MB ohne ReadyToRun (+17,8 MB). Die komprimierten GitHub-Artefakte lagen bei rund 77,1 MB bzw. 71,2 MB. Ohne belastbare Messung auf dem Zielgerät ist ReadyToRun nicht Teil des Standardbuilds. Die Single-EXE-Konfiguration bleibt bestehen; native Laufzeitbestandteile dürfen beim ersten Start weiterhin nach `%TEMP%\.net` entpackt werden.

## Hintergrundmodus

Über die Schaltfläche **Im Hintergrund weiterlaufen** wird der Hauptdialog in den Windows-Infobereich ausgeblendet. Die App bleibt aktiv, hält den Outlook-STA-Dispatcher am Leben und prüft den Kalender alle 15 Sekunden.

Das Kontextmenü des Infobereich-Symbols bietet:

- **Fenster anzeigen**: Dashboard manuell öffnen.
- **Im Hintergrund weiterlaufen**: Hintergrundmodus ein- oder ausschalten.
- **Mit Windows starten**: Eintrag unter `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` setzen oder entfernen. Wird diese Option aktiviert, wird der Hintergrundmodus ebenfalls eingeschaltet.
- **Beenden**: Prozess vollständig schließen.

Ist der Hintergrundmodus aktiv, wird das Dashboard beim Start ohne sichtbares Fenster aufgebaut. Zur vom Benutzer ausgewählten Vorlaufzeit (1, 2, 5, 10, 15 oder 30 Minuten) zeigt der Assistent das Dashboard und startet die bestehenden Mehrmonitor-Erinnerungsfenster. Nach Snooze, Erledigt oder Notausstieg kehrt die App in den Infobereich zurück.

Das Schließen-Symbol des Fensters blendet die Anwendung bei aktiviertem Hintergrundmodus nur aus. **Beenden** im Tray-Kontextmenü beendet den Prozess tatsächlich.

## Einstellungen

Der Meeting-Timer zeigt die verbleibende Zeit bis zum Beginn als große MM:SS-Ziffern. Darunter wird zwischen „BIS ZUM MEETING“ und „ÜBERFÄLLIG“ unterschieden; bei Kalenderfehlern erscheint ein klarer Verbindungsstatus. Die Vorlaufzeit bleibt direkt unter dem Timer sichtbar.

Die Benutzereinstellungen liegen in:

`%LOCALAPPDATA%\OutlookTerminAssistent\settings.json`

Der Autostart-Eintrag ist benutzerbezogen und benötigt keine Administratorrechte. Er kann jederzeit über das Tray-Kontextmenü entfernt werden.

In der getrennten KOSTAL-Edition werden die Einstellungen über eine temporäre Datei im selben Verzeichnis gespeichert und anschließend atomar ersetzt. Das schützt vor einer teilweise geschriebenen JSON-Datei bei einem Prozessabbruch. Ein fehlerhaftes oder nicht lesbares Settings-JSON führt derzeit weiterhin zu Standardwerten; Backup und Schema-Migration sind noch offen.

Die KOSTAL-Edition verwendet außerdem einen eigenen lokalen Mutex. Wird dieselbe Edition ein zweites Mal gestartet, erscheint ein Hinweis und der zweite Prozess wird beendet. Dadurch können nicht zwei Instanzen parallel dieselbe Kalendererinnerung auslösen.

## Konfigurierbare Erinnerung

Die Erinnerung vor einem Meeting kann auf 1, 2, 5, 10, 15 oder 30 Minuten gesetzt werden. Die Auswahl wird in `%LOCALAPPDATA%\\OutlookTerminAssistent\\settings.json` gespeichert und nach einem Neustart wiederhergestellt. Eine Änderung während ein Meeting überwacht wird, berechnet den Erinnerungszeitpunkt neu; ein bereits laufender Alarm wird nicht zurückgesetzt.

## Messung nach Installation

Für einen aussagekräftigen Vorher-/Nachher-Vergleich jeweils mehrere Kaltstarts und Warmstarts getrennt messen. Zusätzlich die Zeit bis zur ersten sichtbaren Oberfläche und die Zeit bis zur ersten erfolgreichen Kalenderantwort getrennt betrachten. Das verhindert, dass die Outlook-Verbindungszeit fälschlich als Fensterstartzeit bewertet wird.
