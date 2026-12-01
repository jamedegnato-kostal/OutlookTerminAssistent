# Startverhalten, Leistung und Hintergrundbetrieb

## Leistungsverbesserungen

- Der Outlook-Scan liest den potenziell großen Terminkörper nicht mehr für jeden Kalender-Eintrag, sondern nur für den nächsten nicht erledigten und den aktuell überwachten Termin.
- Im unsichtbaren Tray-Modus werden keine Dashboard-Texte mehr sekündlich geschrieben.
- WPF-Countdown-Pinsel werden eingefroren und wiederverwendet; das Alarmfenster aktualisiert seinen Status nur beim Wechsel über den Terminbeginn.
- Outlook wird nicht im Fensterkonstruktor initialisiert. Das Hauptfenster wird zuerst dargestellt; die COM-Verbindung erfolgt anschließend asynchron auf einem langlebigen STA-Dispatcher.

## Schnellstart

Die Outlook-Initialisierung wird aus dem synchronen Fensterkonstruktor herausgehalten:

- Das WPF-Hauptfenster wird zuerst erstellt und angezeigt.
- Der langlebige Outlook-STA-Dispatcher wird erst beim ersten Kalenderabruf über einen Hintergrundtask initialisiert.
- Der Kalenderabruf läuft weiter asynchron, sodass die erste Darstellung nicht auf eine Outlook-COM-Verbindung wartet.
- Die Outlook-STA-Thread-Erzeugung blockiert nicht den synchronen WPF-Fensterkonstruktor.
- Das Release bietet eine Framework-dependent Fast-Start-Einzel-EXE sowie eine portable selbstenthaltende Einzel-EXE.

Die selbstenthaltende Einzel-EXE verwendet `IncludeNativeLibrariesForSelfExtract=true`. Dadurch werden native .NET-Laufzeitbibliotheken aus dem Bundle nach `%TEMP%\\.net` extrahiert, bevor der verwaltete App-Code und damit auch das WPF-Fenster starten kann. Deshalb reichte das verzögerte Initialisieren des Outlook-STA-Threads allein nicht aus, um den sichtbaren Prozessstart deutlich zu beschleunigen.

Die Framework-dependent Fast-Start-EXE bündelt weiterhin die App in einer einzelnen EXE, nutzt aber die auf Windows installierte .NET 10 Desktop Runtime und enthält die native Laufzeit nicht selbst. Dadurch entfällt das Bundle-Entpacken der nativen .NET-Runtime beim App-Start. Voraussetzung ist die einmalige Installation der .NET 10 Desktop Runtime x64. Die vollständig selbstenthaltende EXE bleibt als portable Alternative erhalten.

ReadyToRun wird für beide Release-Publish-Varianten aktiviert (`PublishReadyToRun=true`):

- .NET-Assemblies werden beim Veröffentlichen zusätzlich als native ReadyToRun-Images vorkompiliert. Das reduziert den JIT-Aufwand beim Prozessstart und bei erstmalig ausgeführten Codepfaden.
- Die Option gilt nur für die Release-Publish-Schritte; Debug- und normale Build-Ausgaben bleiben unverändert.
- Nachteile sind größere EXE-Dateien und längere Publish-Zeiten. ReadyToRun ersetzt den JIT nicht vollständig.
- Es wird kein Geschwindigkeitsgewinn behauptet, bevor Kaltstart und Warmstart auf dem Ziel-PC gemessen wurden. Die Größen beider EXE-Dateien stehen im GitHub-Actions-Buildlog.

Die Anwendung bleibt bei .NET 10, WPF/WinForms und klassischem Outlook-COM. NativeAOT, Server-GC, feste ThreadPool-Minimumwerte sowie `Span<T>`/`ArrayPool<T>` werden nicht pauschal aktiviert: Die Diskussionen zu ThreadPool-Werten beziehen sich überwiegend auf Serverlast; Speichertechniken dieser Art sind erst nach einem Allocation-Profil sinnvoll. Für die Laufzeitanalyse sind `dotnet-counters` und `dotnet-trace` geeigneter als ungemessene Mikrooptimierungen.

## Hintergrundmodus

Über die Schaltfläche **Im Hintergrund weiterlaufen** wird der Hauptdialog in den Windows-Infobereich ausgeblendet. Die App bleibt aktiv, hält den Outlook-STA-Dispatcher am Leben und prüft den Kalender alle 15 Sekunden.

Das Kontextmenü des Infobereich-Symbols bietet:

- **Fenster anzeigen**: Dashboard manuell öffnen.
- **Im Hintergrund weiterlaufen**: Hintergrundmodus ein- oder ausschalten.
- **Mit Windows starten**: Eintrag unter `HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Run` setzen oder entfernen. Wird diese Option aktiviert, wird der Hintergrundmodus ebenfalls eingeschaltet.
- **Beenden**: Prozess vollständig schließen.

Ist der Hintergrundmodus aktiv, wird das Dashboard beim Start ohne sichtbares Fenster aufgebaut. Zur vom Benutzer ausgewählten Vorlaufzeit (1, 2, 5, 10, 15 oder 30 Minuten) zeigt der Assistent das Dashboard und startet die Mehrmonitor-Erinnerungsfenster. Nach Snooze, Erledigt oder Notausstieg kehrt die App in den Infobereich zurück.

Das Schließen-Symbol des Fensters blendet die Anwendung bei aktiviertem Hintergrundmodus nur aus. **Beenden** im Tray-Kontextmenü beendet den Prozess tatsächlich.

## Einstellungen und Alarmzustand

Die Benutzereinstellungen liegen in:

`%LOCALAPPDATA%\\OutlookTerminAssistent\\settings.json`

Die Datei enthält Hintergrundmodus, Autostart und Vorlaufzeit. Zusätzlich werden die zuletzt erledigten Termininstanzen (maximal 256 IDs) sowie ein aktiver Snooze-Zeitpunkt und die zugehörige Outlook-Termin-ID gespeichert. Dadurch bleiben diese Zustände nach einem Neustart erhalten.

Die Einstellungen werden in eine temporäre Datei im selben Verzeichnis geschrieben und anschließend atomar ersetzt. Ein fehlerhaftes JSON wird vor dem Laden von Standardwerten in eine zeitgestempelte Sicherungsdatei verschoben. Schema-Versionierung und automatische Migrationen sind noch offen.

Der lokale Mutex `Local\\OutlookTerminAssistent` verhindert doppelte Anwendungsinstanzen. Wird die App ein zweites Mal gestartet, erscheint ein Hinweis und der zweite Prozess wird beendet.

## Diagnoseprotokoll

Das technische Protokoll liegt unter:

`%LOCALAPPDATA%\\OutlookTerminAssistent\\logs\\application.log`

Es hält technische Kategorien, Zeitstempel, Exception-Typen und HRESULT-Werte fest, aber keine Terminbetreffzeilen, Nachrichtentexte, Orte oder Meeting-Links. Die Datei ist auf 512 KB begrenzt; eine vorherige Logdatei wird als `.1` aufbewahrt.

## Konfigurierbare Erinnerung

Die Erinnerung vor einem Meeting kann auf 1, 2, 5, 10, 15 oder 30 Minuten gesetzt werden. Die Auswahl wird gespeichert und nach einem Neustart wiederhergestellt. Eine Änderung während ein Meeting überwacht wird, berechnet den Erinnerungszeitpunkt neu; ein bereits laufender Alarm wird nicht zurückgesetzt. Snooze um eine oder fünf Minuten wird nur auf die betreffende Termininstanz angewendet.

## Messung nach Installation

Für einen aussagekräftigen Vorher-/Nachher-Vergleich jeweils mehrere Kaltstarts und Warmstarts getrennt messen. Zusätzlich die Zeit bis zur ersten sichtbaren Oberfläche und die Zeit bis zur ersten erfolgreichen Kalenderantwort getrennt betrachten. Das verhindert, dass die Outlook-Verbindungszeit fälschlich als Fensterstartzeit bewertet wird. Kaltstart, Outlook-COM-Verbindung und erster erfolgreicher Kalenderabruf müssen separat gemessen werden.
