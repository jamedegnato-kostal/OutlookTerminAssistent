# OutlookTerminAssistent

**Ein Windows-Terminassistent für Microsoft Outlook, der wichtige Besprechungen deutlich und zuverlässig in den Mittelpunkt rückt.**

> Aktueller Stand: Windows-Prototyp v0.4. Der Windows-x64-Release wird als einzelne, selbstenthaltende EXE gebaut. Der reale Outlook- und Mehrmonitorbetrieb muss weiterhin praktisch getestet werden.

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

## Windows-Testbuild herunterladen

Nach einem erfolgreichen GitHub-Actions-Lauf findest du unter **Actions → neuester erfolgreicher Build → Artifacts**:

**OutlookTerminAssistent-v0.4-win-x64-single-exe**

Das Artefakt enthält nur OutlookTerminAssistent.exe. Es muss kein Anwendungsordner mit DLL-Dateien entpackt werden. Die eingebetteten nativen .NET-Laufzeitbestandteile können beim Start temporär unter %TEMP%\.net entpackt werden. Die Single-File-Komprimierung ist deaktiviert, um zusätzliche Dekomprimierungsarbeit beim Start zu vermeiden; dadurch kann die EXE größer ausfallen.

Der Build ist selbstenthaltend, aber noch nicht digital signiert. Windows SmartScreen kann deshalb weiterhin „Unbekannter Herausgeber“ anzeigen. Das Paket wird nach 14 Tagen automatisch aus den GitHub-Actions-Artefakten entfernt.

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
- AGENTS.md