# OutlookTerminAssistent

**Ein Windows-Terminassistent für Microsoft Outlook, der wichtige Besprechungen deutlich und zuverlässig in den Mittelpunkt rückt.**

> Aktueller Stand: Windows-Prototyp v0.5. Der Windows-x64-Release wird als einzelne, selbstenthaltende EXE gebaut. Der reale Outlook- und Mehrmonitorbetrieb muss weiterhin praktisch getestet werden.

## Funktionen im Prototyp

- Eigenständige Windows-Anwendung auf .NET 10 und WPF
- Kalenderlesen über das Outlook Object Model des klassischen Outlooks
- Kalenderzugriff über einen dauerhaften STA-Dispatcher mit Nachrichtenpumpe; COM-Abfragen werden serialisiert
- Wiederholungsversuche bei vorübergehend beschäftigtem Outlook
- Erkennung bevorstehender Besprechungen im Standardkalender
- Standard-Erinnerung 60 Sekunden vor Beginn
- Mehrbildschirm-Alarm: ein transparenter, abdunkelnder Overlay-Layer pro Monitor
- Aufgeräumter Meeting-Dialog mit hellem Liquid-Glass-Rahmen und kontrastreicher Terminfläche
- Lesbarer Countdown und klare Aktionen: Meeting beitreten, 1 Minute später, 5 Minuten später oder erledigt
- Normale Maus-Klicks auf darunterliegenden Apps werden während des Alarms abgefangen
- Countdown bis zum Beginn und Anzeige überfälliger Termine
- Wiederholter System-Alarmton
- Fokusanforderung beim Anzeigen und erneute Versuche alle zwei Sekunden
- Direkter Teams-/Zoom-/Webex-Link nur nach bewusstem Klick
- Dezenter Notausstieg als kleiner Textlink und globale Tastenkombination Strg + Shift + T (nur während eines aktiven Alarms registriert)
- Testalarm auf allen Monitoren
- Frühe Anzeige des WPF-Fensters; der Outlook-STA-Dispatcher wird erst danach im Hintergrund initialisiert
- Optionaler Tray-Hintergrundbetrieb: das Hauptfenster bleibt verborgen und öffnet sich erst zur 60-Sekunden-Erinnerung
- Optionaler Windows-Autostart direkt im Hintergrund
- Eigenes grünes Kalender-App-Icon für EXE, Taskleiste und Infobereich

## Windows-Testbuild herunterladen

Nach einem erfolgreichen GitHub-Actions-Lauf findest du unter **Actions → neuester erfolgreicher Build → Artifacts**:

**OutlookTerminAssistent-v0.5-win-x64-single-exe**

Das Artefakt enthält nur OutlookTerminAssistent.exe. Es muss kein Anwendungsordner mit DLL-Dateien entpackt werden. Die eingebetteten nativen .NET-Laufzeitbestandteile können beim Start temporär unter %TEMP%\.net entpackt werden. Die Single-File-Komprimierung ist deaktiviert, um zusätzliche Dekomprimierungsarbeit beim Start zu vermeiden. ReadyToRun ist im Standardbuild bewusst nicht aktiviert: Ein CI-Vergleich der unkomprimierten EXE-Dateien ergab ca. 173,1 MB ohne ReadyToRun und ca. 190,9 MB mit ReadyToRun (+17,8 MB). Die zugehörigen komprimierten GitHub-Artefakte lagen bei ca. 71,2 MB bzw. 77,1 MB. Ohne gemessenen Startzeitgewinn auf dem Zielgerät wird ReadyToRun nicht standardmäßig ausgeliefert.

Der Build ist selbstenthaltend. Eine Authenticode-Signatur wird im GitHub-Build nur dann gesetzt, wenn die Secrets `WINDOWS_SIGNING_CERTIFICATE_BASE64` und `WINDOWS_SIGNING_CERTIFICATE_PASSWORD` hinterlegt sind; ohne Zertifikat bleibt die EXE unsigniert. Hinweise dazu stehen in [RELEASE_SIGNING.md](docs/RELEASE_SIGNING.md). Das Paket wird nach 14 Tagen automatisch aus den GitHub-Actions-Artefakten entfernt.

## Voraussetzungen

- Windows 10 oder Windows 11 x64
- Klassisches Outlook für Windows, geöffnet und mit einem Profil angemeldet
- Zugriff auf den Standardkalender im klassischen Outlook

Das neue Outlook und Outlook im Browser werden vom aktuellen Prototyp nicht unterstützt.

## Lokal bauen und starten

    dotnet restore OutlookTerminAssistent.sln
    dotnet build OutlookTerminAssistent.sln --configuration Release
    dotnet publish src/OutlookTerminAssistent/OutlookTerminAssistent.csproj --configuration Release --runtime win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=false -p:DebugType=embedded -p:DebugSymbols=false

In der Oberfläche zuerst **Testalarm** verwenden. Der Testalarm zeigt die transparenten Overlays mit dem neuen Meeting-Dialog sofort auf allen angeschlossenen Monitoren. Notausstieg: Strg + Shift + T.

Danach klassisches Outlook öffnen und **Jetzt aktualisieren** wählen, um die Kalenderverbindung zu testen.

## Fehlerbehebung: Outlook-Kalender wird nicht verbunden

- Unterstützt wird das **klassische Outlook für Windows**. Das neue Outlook stellt das benötigte COM-Objektmodell nicht bereit.
- Nach dem Start muss Outlook das Postfach vollständig geladen haben. Die App wartet beim Verbinden bis zu acht Sekunden auf die Registrierung der laufenden Outlook-COM-Instanz.
- Falls Outlook bereits geöffnet ist, aber noch nicht verbunden wird: Outlook-Hauptfenster einmal aktivieren und danach in der App **Jetzt aktualisieren** wählen.
- COM-Fehlermeldungen nennen den betroffenen Verbindungsschritt und den HRESULT-Code. Unerwartete Fehler zeigen zusätzlich Fehlertyp, Meldung, HRESULT und vorhandene innere Ausnahmen im Hauptfenster an. Diese Angaben bei weiteren Problemen vollständig notieren.
- Outlook und der Assistent müssen unter demselben Windows-Benutzer und mit derselben Berechtigungsstufe laufen.

## Hintergrundbetrieb und Autostart

Über **Im Hintergrund weiterlaufen** wird die App in den Windows-Infobereich minimiert. Sie prüft Outlook weiterhin alle 15 Sekunden. 60 Sekunden vor dem nächsten Termin öffnet sich das Hauptfenster und der Mehrmonitor-Alarm startet. Über das Kontextmenü des Tray-Symbols lassen sich das Fenster anzeigen, der Hintergrundmodus ändern, der Windows-Autostart aktivieren und die App vollständig beenden. Das Schließen des Fensters blendet es bei aktivem Hintergrundmodus nur aus.

## Herkunft und Danksagung

Die Idee und der Funktionsumfang wurden durch OutlookBetterReminders von Ben Spiller inspiriert:

- Originalprojekt: https://github.com/ben-spiller/OutlookBetterReminders
- Ursprünglicher Entwickler: **Ben Spiller**
- Das Originalprojekt ist unter der MIT License veröffentlicht.

Dieses Repository ist eine eigenständige Neuentwicklung und kein Fork. Der aktuelle Prototyp enthält neu geschriebenen Code und übernimmt keine Quelldateien aus dem Originalprojekt.

## Dokumentation

- docs/PRODUCT_SPEC.md
- docs/TECHNICAL_DESIGN.md
- docs/ROADMAP.md
- docs/PERFORMANCE_AND_BACKGROUND_MODE.md
- docs/RELEASE_SIGNING.md
- AGENTS.md