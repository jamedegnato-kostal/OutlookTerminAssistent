# Startverhalten, Leistung und Hintergrundbetrieb

## Schnellstart

Version 0.5 nimmt die Outlook-Initialisierung aus dem synchronen Fensterkonstruktor:

- Das WPF-Hauptfenster wird zuerst erstellt und angezeigt.
- Der langlebige Outlook-STA-Dispatcher wird erst beim ersten Kalenderabruf über einen Hintergrundtask initialisiert.
- Der Kalenderabruf läuft weiter asynchron, sodass die erste Darstellung nicht auf eine Outlook-COM-Verbindung wartet.
- Die Outlook-STA-Thread-Erzeugung blockiert nicht mehr den synchronen WPF-Fensterkonstruktor.
- Das Standard-Publish bleibt eine einzelne, selbstenthaltende EXE ohne ReadyToRun.

ReadyToRun wurde im CI testweise aktiviert. Die unkomprimierte EXE-Datei maß dabei rund 190,9 MB gegenüber rund 173,1 MB ohne ReadyToRun (+17,8 MB). Die komprimierten GitHub-Artefakte lagen bei rund 77,1 MB bzw. 71,2 MB. Ohne belastbare Messung auf dem Zielgerät ist dieser Mehrumfang nicht Teil des Standardbuilds: eine größere Datei kann Ladezeit und Virenscanner-Prüfung verlängern und den möglichen JIT-Vorteil teilweise aufheben. Die Single-EXE-Konfiguration bleibt bestehen; native Laufzeitbestandteile dürfen beim ersten Start weiterhin nach `%TEMP%\.net` entpackt werden.

## Hintergrundmodus

Über die Schaltfläche **Im Hintergrund weiterlaufen** wird der Hauptdialog in den Windows-Infobereich ausgeblendet. Die App bleibt aktiv, hält den Outlook-STA-Dispatcher am Leben und prüft den Kalender alle 15 Sekunden.

Das Kontextmenü des Infobereich-Symbols bietet:

- **Fenster anzeigen**: Dashboard manuell öffnen.
- **Im Hintergrund weiterlaufen**: Hintergrundmodus ein- oder ausschalten.
- **Mit Windows starten**: Eintrag unter `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` setzen oder entfernen. Wird diese Option aktiviert, wird der Hintergrundmodus ebenfalls eingeschaltet.
- **Beenden**: Prozess vollständig schließen.

Ist der Hintergrundmodus aktiv, wird das Dashboard beim Start ohne sichtbares Fenster aufgebaut. 60 Sekunden vor dem nächsten Termin zeigt der Assistent das Dashboard und startet die bestehenden Mehrmonitor-Erinnerungsfenster. Nach Snooze, Erledigt oder Notausstieg kehrt die App in den Infobereich zurück.

Das Schließen-Symbol des Fensters blendet die Anwendung bei aktiviertem Hintergrundmodus nur aus. **Beenden** im Tray-Kontextmenü beendet den Prozess tatsächlich.

## Einstellungen

Die Benutzereinstellungen liegen in:

`%LOCALAPPDATA%\OutlookTerminAssistent\settings.json`

Der Autostart-Eintrag ist benutzerbezogen und benötigt keine Administratorrechte. Er kann jederzeit über das Tray-Kontextmenü entfernt werden.

## Messung nach Installation

Für einen aussagekräftigen Vorher-/Nachher-Vergleich jeweils mehrere Kaltstarts und Warmstarts getrennt messen. Zusätzlich die Zeit bis zur ersten sichtbaren Oberfläche und die Zeit bis zur ersten erfolgreichen Kalenderantwort getrennt betrachten. Das verhindert, dass die Outlook-Verbindungszeit fälschlich als Fensterstartzeit bewertet wird.
