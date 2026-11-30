# OutlookTerminAssistent

**Ein Windows-Terminassistent für Microsoft Outlook, der wichtige Besprechungen deutlich und zuverlässig in den Mittelpunkt rückt.**

> Aktueller Stand: Windows-Prototyp v0.7. Der Windows-x64-Release bietet eine schnelle Framework-dependent Einzel-EXE sowie eine portable selbstenthaltende Einzel-EXE. Der reale Outlook- und Mehrmonitorbetrieb muss weiterhin praktisch getestet werden.

## Funktionen im Prototyp

- Eigenständige Windows-Anwendung auf .NET 10 und WPF
- Kalenderlesen über das Outlook Object Model des klassischen Outlooks
- Kalenderzugriff über einen dauerhaften STA-Dispatcher mit Nachrichtenpumpe; COM-Abfragen werden serialisiert
- Wiederholungsversuche bei vorübergehend beschäftigtem Outlook
- Erkennung bevorstehender Besprechungen im Standardkalender
- Konfigurierbare Terminerinnerung: 1, 2, 5, 10, 15 oder 30 Minuten vor Beginn; Auswahl wird gespeichert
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
- Zwei Einzeldatei-Pakete: schnelles Framework-dependent EXE und portable selbstenthaltende EXE
- Optionaler Tray-Hintergrundbetrieb: das Hauptfenster bleibt verborgen und öffnet sich erst zur ausgewählten Terminerinnerung
- Optionaler Windows-Autostart direkt im Hintergrund
- Eigenes grünes Kalender-App-Icon für EXE, Taskleiste und Infobereich
- Authenticode-Signatur mit selbstsigniertem Herausgeber-Subjekt „Jeff Amedegnato“ (nicht CA-verifiziert)
- Digitaler Countdown mit klar getrennten Zeit-Ziffern, Status und Erinnerungs-Vorlaufzeit

## Windows-Testbuild herunterladen

Nach einem erfolgreichen GitHub-Actions-Lauf findest du unter **Actions → neuester erfolgreicher Build → Artifacts** zwei Varianten:

- **OutlookTerminAssistent-v0.7-win-x64-fast-start-dotnet10** – empfohlen für schnellen Start. Einzelne EXE, benötigt einmalig die **.NET 10 Desktop Runtime x64** auf dem PC. Siehe [offizieller Microsoft-Download](https://dotnet.microsoft.com/en-us/download/dotnet/10.0).
- **OutlookTerminAssistent-v0.7-win-x64-self-contained** – portable Einzel-EXE ohne separat installierte .NET-Laufzeit. Sie enthält native Laufzeitbibliotheken, die beim Start vor Ausführung des App-Codes temporär unter %TEMP%\.net entpackt werden können.

Die Fast-Start-Variante ist Framework-dependent: sie verwendet die bereits installierte .NET 10 Desktop Runtime für WPF und Windows Forms. Dafür muss diese Laufzeit einmalig vorhanden sein. Die portable Variante bleibt vollständig selbstenthaltend, benötigt aber diesen Extraktionsschritt. Die Single-File-Komprimierung bleibt deaktiviert, ReadyToRun ist nicht standardmäßig aktiv.

Beide EXEs werden im GitHub-Build selbstsigniert mit dem Zertifikat-Subjekt **Jeff Amedegnato**. Das Zertifikat wird temporär auf dem CI-Runner erstellt; der private Schlüssel wird weder im Repository gespeichert noch im Artefakt ausgeliefert. Da es selbstsigniert ist, ist der Name nicht durch eine Zertifizierungsstelle bestätigt: Windows kann weiterhin „Unbekannter Herausgeber“ und SmartScreen eine Warnung anzeigen. Ein öffentlich vertrauenswürdiges PFX-Zertifikat kann später über die Actions-Secrets `WINDOWS_SIGNING_CERTIFICATE_BASE64` und `WINDOWS_SIGNING_CERTIFICATE_PASSWORD` verwendet werden. Hinweise dazu stehen in [RELEASE_SIGNING.md](docs/RELEASE_SIGNING.md). Die Artefakte werden nach 14 Tagen automatisch aus GitHub Actions entfernt.

## Voraussetzungen

- Windows 10 oder Windows 11 x64
- Klassisches Outlook für Windows, geöffnet und mit einem Profil angemeldet
- Zugriff auf den Standardkalender im klassischen Outlook

Das neue Outlook und Outlook im Browser werden vom aktuellen Prototyp nicht unterstützt.

## Lokal bauen und starten

    dotnet restore OutlookTerminAssistent.sln
    dotnet build OutlookTerminAssistent.sln --configuration Release
    # Portable Einzel-EXE (selbstenthaltend)
    dotnet publish src/OutlookTerminAssistent/OutlookTerminAssistent.csproj --configuration Release --runtime win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=false -p:DebugType=embedded -p:DebugSymbols=false

    # Fast-Start Einzel-EXE (benötigt .NET 10 Desktop Runtime x64)
    dotnet publish src/OutlookTerminAssistent/OutlookTerminAssistent.csproj --configuration Release --runtime win-x64 --self-contained false -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=false -p:DebugType=embedded -p:DebugSymbols=false

In der Oberfläche zuerst **Testalarm** verwenden. Der Testalarm zeigt die transparenten Overlays mit dem neuen Meeting-Dialog sofort auf allen angeschlossenen Monitoren. Notausstieg: Strg + Shift + T.

Danach klassisches Outlook öffnen und **Jetzt aktualisieren** wählen, um die Kalenderverbindung zu testen.

## Fehlerbehebung: Outlook-Kalender wird nicht verbunden

- Unterstützt wird das **klassische Outlook für Windows**. Das neue Outlook stellt das benötigte COM-Objektmodell nicht bereit.
- Nach dem Start muss Outlook das Postfach vollständig geladen haben. Die App wartet beim Verbinden bis zu acht Sekunden auf die Registrierung der laufenden Outlook-COM-Instanz.
- Falls Outlook bereits geöffnet ist, aber noch nicht verbunden wird: Outlook-Hauptfenster einmal aktivieren und danach in der App **Jetzt aktualisieren** wählen.
- COM-Fehlermeldungen nennen den betroffenen Verbindungsschritt und den HRESULT-Code. Unerwartete Fehler zeigen zusätzlich Fehlertyp, Meldung, HRESULT und vorhandene innere Ausnahmen im Hauptfenster an. Diese Angaben bei weiteren Problemen vollständig notieren.
- Outlook und der Assistent müssen unter demselben Windows-Benutzer und mit derselben Berechtigungsstufe laufen.

## Hintergrundbetrieb und Autostart

Über **Im Hintergrund weiterlaufen** wird die App in den Windows-Infobereich minimiert. Sie prüft Outlook weiterhin alle 15 Sekunden. Zur ausgewählten Vorlaufzeit vor dem nächsten Termin öffnet sich das Hauptfenster und der Mehrmonitor-Alarm startet. Über das Kontextmenü des Tray-Symbols lassen sich das Fenster anzeigen, der Hintergrundmodus ändern, der Windows-Autostart aktivieren und die App vollständig beenden. Das Schließen des Fensters blendet es bei aktivem Hintergrundmodus nur aus.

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