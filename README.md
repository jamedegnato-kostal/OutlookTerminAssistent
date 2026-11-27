# OutlookTerminAssistent

**Ein Windows-Terminassistent für Microsoft Outlook, der wichtige Besprechungen deutlich und zuverlässig in den Mittelpunkt rückt.**

> Aktueller Stand: Windows-Prototyp v0.1. Der .NET-10-Build wurde auf einem Windows-GitHub-Runner erfolgreich kompiliert. Der reale Outlook- und Mehrmonitorbetrieb ist noch nicht praktisch abgenommen.

## Was bereits im Prototyp enthalten ist

- Eigenständige Windows-Anwendung auf .NET 10 und WPF
- Kalenderlesen über das Outlook Object Model des klassischen Outlooks
- Erkennung bevorstehender Besprechungen im Standardkalender
- Standard-Erinnerung 60 Sekunden vor Beginn
- Mehrbildschirm-Alarm: ein randloses Topmost-Fenster auf jedem angeschlossenen Monitor
- Dunkle Vollbild-Overlays fangen normale Maus-Klicks auf den abgedeckten Monitoren ab
- Countdown bis zum Beginn und Anzeige überfälliger Termine
- Wiederholter System-Alarmton
- Fokusanforderung beim Anzeigen und erneute Versuche alle zwei Sekunden
- Snooze für 20 Sekunden oder 1 Minute
- Direkter Teams-/Zoom-/Webex-Link nur nach bewusstem Klick
- Sichtbarer Notausstieg und globale Notfall-Tastenkombination Strg + Shift + F12
- Testalarm auf allen Monitoren

## Windows-Testbuild herunterladen

Nach einem erfolgreichen GitHub-Actions-Lauf findest du ein ZIP unter:

1. Repository öffnen und auf **Actions** klicken.
2. Den neuesten erfolgreichen **Build**-Workflow öffnen.
3. Unter **Artifacts** das Paket OutlookTerminAssistent-v0.1-win-x64 herunterladen.
4. ZIP entpacken und OutlookTerminAssistent.exe starten.

Das Paket ist ein selbstenthaltender, unsignierter Entwicklungstest – kein installierbares Produkt. Windows SmartScreen oder Unternehmensrichtlinien können eine Warnung anzeigen. Das Paket wird nach 14 Tagen automatisch aus den GitHub-Actions-Artefakten entfernt.

## Voraussetzungen

- Windows 10 oder Windows 11 x64
- Klassisches Outlook für Windows, geöffnet und mit einem Profil angemeldet
- Zugriff auf den Standardkalender im klassischen Outlook

Das neue Outlook und Outlook im Browser werden vom aktuellen Prototyp nicht unterstützt.

## Lokal bauen und starten

    dotnet restore OutlookTerminAssistent.sln
    dotnet build OutlookTerminAssistent.sln --configuration Release
    dotnet run --project src/OutlookTerminAssistent/OutlookTerminAssistent.csproj

In der Oberfläche zuerst TESTALARM AUF ALLEN BILDSCHIRMEN verwenden. Der Testalarm zeigt die Overlays sofort auf allen angeschlossenen Monitoren. Notausstieg: Strg + Shift + F12.

Danach klassisches Outlook öffnen und Jetzt aktualisieren wählen, um die Kalenderverbindung zu testen.

## Projektstruktur

- src/OutlookTerminAssistent/Services/OutlookCalendarService.cs: Outlook-COM-Kalenderzugriff
- Services/MultiMonitorOverlayService.cs: Overlay auf allen Monitoren
- Services/FocusManager.cs: Topmost-/Vordergrundanforderung und Taskleisten-Fallback
- Views/ReminderOverlayForm.cs: Alarmoberfläche
- MainWindow.xaml.cs: Polling, Countdown, Alarm, Snooze und Aktionen

## Grenzen und Sicherheit

Das sind normale Fenster in der angemeldeten Windows-Sitzung, kein UAC- oder Secure-Desktop. Windows kann eine Vordergrundaktivierung blockieren. Systemfunktionen, Strg + Alt + Entf, Task-Manager, Anmeldebildschirm und geschützte/exklusive Vollbildoberflächen bleiben außerhalb der Kontrolle der Anwendung. Die Anwendung versucht nicht, diese Grenzen zu umgehen.

## Herkunft und Danksagung

Die Idee und der Funktionsumfang wurden durch OutlookBetterReminders von Ben Spiller inspiriert:

- Originalprojekt: https://github.com/ben-spiller/OutlookBetterReminders
- Ursprünglicher Entwickler: **Ben Spiller**
- Das Originalprojekt ist unter der MIT License veröffentlicht.

Dieses Repository ist eine eigenständige Neuentwicklung und kein Fork. Der aktuelle Prototyp enthält neu geschriebenen Code und übernimmt keine Quelldateien aus dem Originalprojekt. Die ursprüngliche Inspiration und der Entwickler werden ausdrücklich genannt.

## Dokumentation

- docs/PRODUCT_SPEC.md
- docs/TECHNICAL_DESIGN.md
- docs/ROADMAP.md
- AGENTS.md
