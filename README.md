![Outlook Termin Assistent](docs/repository-banner.svg)

<div align="center">

# Outlook Termin Assistent – KOSTAL Edition

**Wichtige Besprechungen. Im Blick. Zur richtigen Zeit.**

Ein schlanker Windows-Assistent für das klassische Microsoft Outlook – mit KOSTAL-Blau/Grau-Farbsystem, gut sichtbarem Meeting-Alarm, Mehrmonitor-Overlay und Live-Countdown.

[Builds & Downloads](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/actions) · [Fehler melden](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/issues) · [Projekt ansehen](https://github.com/jamedegnato-kostal/OutlookTerminAssistent)

![Build](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/actions/workflows/build.yml/badge.svg?branch=main)
![Version](https://img.shields.io/badge/version-0.8.0--kostal-4b73a5)
![.NET](https://img.shields.io/badge/.NET-10-512bd4)
![Platform](https://img.shields.io/badge/platform-Windows%20x64-0078d4)
![Outlook](https://img.shields.io/badge/Outlook-classic%20only-0b6a3b)

</div>

---

## Überblick

Der Outlook Termin Assistent beobachtet den Standardkalender des **klassischen Outlook für Windows** und macht bevorstehende Besprechungen deutlich sichtbar. Zum gewählten Erinnerungszeitpunkt öffnet sich ein fokussierter Alarm auf allen angeschlossenen Monitoren.

> **Projektstatus:** Windows-Testversion v0.8.0. Die Windows-x64-Pakete werden über GitHub Actions gebaut. Outlook-COM-Verhalten, Autostart und Mehrmonitorbetrieb sollten auf dem jeweiligen Ziel-PC praktisch getestet werden.

## Funktionen

| Bereich | Was enthalten ist |
|---|---|
| Kalender | Termine aus dem Outlook-Standardkalender lesen |
| Erinnerung | Vorlaufzeit von 1, 2, 5, 10, 15 oder 30 Minuten |
| Mehrmonitor | Abdunkelnder Overlay-Alarm auf jedem angeschlossenen Monitor |
| Timer | Gut lesbarer Live-Countdown und Status bei überfälligen Terminen |
| Aktionen | Meeting-Link öffnen, 1 oder 5 Minuten später erinnern, Termin erledigen |
| Fokus | Wiederholte Fokusanforderung und System-Alarmton |
| Bedienung | Testalarm, Notausstieg mit **Strg + Shift + T** |
| Hintergrund | Optionaler Tray-Modus und Windows-Autostart |
| Oberfläche | KOSTAL-Blau/Grau-Design mit zugänglichen Fokuszuständen |
| Start | Edition-spezifische Ein-Instanz-Sperre gegen doppelte Alarme |
| Einstellungen | Atomare Speicherung der Benutzereinstellungen |

## Download für Windows

**Wichtig:** Der veröffentlichte Release `v0.8.0` auf `main` ist die allgemeine Ausgabe und enthält noch nicht das KOSTAL-Branding. Diese getrennte KOSTAL-Edition wird auf dem Branch `brand/kostal-edition` entwickelt und ist noch nicht als Release freigegeben.

[Allgemeinen Release v0.8.0 ansehen](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/releases/latest)

[Alle CI-Builds und Test-Artefakte ansehen](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/actions)

Die beiden unten dokumentierten EXE-Pakete beziehen sich derzeit auf den allgemeinen Release `v0.8.0`; sie sind **kein KOSTAL-Build**. Der KOSTAL-Branch muss erst den Windows-CI-Build und den praktischen Outlook-Test bestehen.

| Paket | Geeignet für |
|---|---|
| `OutlookTerminAssistent-v0.8.0-win-x64-fast-start-dotnet10` | Schneller Start; benötigt die **.NET 10 Desktop Runtime x64** |
| `OutlookTerminAssistent-v0.8.0-win-x64-self-contained` | Portable Variante ohne separat installierte .NET-Laufzeit |

Microsoft-Laufzeit: [ .NET 10 Download ](https://dotnet.microsoft.com/en-us/download/dotnet/10.0).

### Hinweis zur Signatur

Die CI-Builds werden mit einem temporär erzeugten, selbstsignierten Code-Signing-Zertifikat mit dem Betreff **Jeff Amedegnato** signiert. Der private Schlüssel wird nicht im Repository oder im Download gespeichert. Da keine öffentliche Zertifizierungsstelle diese Identität bestätigt, kann Windows weiterhin **„Unbekannter Herausgeber“** oder eine SmartScreen-Warnung anzeigen. Details: [Release-Signierung](docs/RELEASE_SIGNING.md).

GitHub Actions-Artefakte sind zeitlich begrenzt verfügbar (derzeit 14 Tage). Für einen Download daher den neuesten erfolgreichen Build verwenden.

## Voraussetzungen & Kompatibilität

- Windows 10 oder Windows 11 (64-Bit)
- Klassisches Outlook für Windows, geöffnet und mit einem Profil angemeldet
- Zugriff auf den Standardkalender

**Nicht unterstützt:** das neue Outlook für Windows und Outlook im Browser. Der aktuelle Prototyp verwendet das Outlook-COM-Objektmodell.

## Schnellstart

1. Klassisches Outlook starten und warten, bis der Kalender geladen ist.
2. Eine der beiden EXE-Varianten herunterladen und starten.
3. In der App zunächst **Testalarm** auslösen.
4. Mit **Jetzt aktualisieren** den Zugriff auf den Outlook-Kalender prüfen.
5. Erinnerungs-Vorlaufzeit einstellen; optional den Hintergrundbetrieb aktivieren.

**Notausstieg:** Während eines aktiven Alarms jederzeit **Strg + Shift + T** drücken.

## KOSTAL-Edition – Branding

Die dedizierte Farbvariante nutzt die bereitgestellten KOSTAL-Farbwerte für Bildschirm- und Office-Anwendungen. Die Farbdefinitionen, Kontrastbetrachtung und Abgrenzung zur allgemeinen Ausgabe stehen in [KOSTAL-Branding](docs/KOSTAL_BRAND.md).

Die KOSTAL-Edition verwendet die KOSTAL-Farbpalette, jedoch kein offizielles Unternehmenslogo. Die Farbvariante allein ist keine Aussage über eine offizielle Freigabe oder Unterstützung durch KOSTAL.

## Basisversion 0.8.0 – Neuerungen

- Schnellere Kalender-Scans: Terminkörper und Meeting-Links werden nur für den nächsten nicht erledigten und den aktuell überwachten Termin gelesen.
- Weniger UI-Arbeit im Hintergrundmodus und weniger unnötige Ressourcen-Neuerzeugung beim Countdown.
- Bestehende Alarmaktionen, Outlook-COM-Verbindung und Notausstieg bleiben erhalten.

## Lokal bauen

Voraussetzung: .NET 10 SDK und Windows.

```powershell
dotnet restore OutlookTerminAssistent.sln
dotnet build OutlookTerminAssistent.sln --configuration Release

# Portable Einzel-EXE (self-contained)
dotnet publish src/OutlookTerminAssistent/OutlookTerminAssistent.csproj `
  --configuration Release --runtime win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:EnableCompressionInSingleFile=false -p:DebugType=embedded -p:DebugSymbols=false

# Fast-Start Einzel-EXE (benötigt .NET 10 Desktop Runtime x64)
dotnet publish src/OutlookTerminAssistent/OutlookTerminAssistent.csproj `
  --configuration Release --runtime win-x64 --self-contained false `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=false `
  -p:DebugType=embedded -p:DebugSymbols=false
```

## Fehlerbehebung

- **Kalenderzugriff nicht möglich:** Prüfen, ob wirklich das klassische Outlook läuft und das Postfach vollständig geladen ist.
- **Outlook wird nicht erkannt:** Outlook und Assistent unter demselben Windows-Benutzer und mit derselben Berechtigungsstufe starten. Danach Outlook aktivieren und in der App **Jetzt aktualisieren** wählen.
- **Kalenderfehler:** Fehlertyp, Meldung, HRESULT und angezeigten Verbindungsschritt vollständig notieren. Diese Angaben helfen, den Fehler gezielt einzugrenzen.

Weitere Hinweise: [Hintergrundbetrieb & Performance](docs/PERFORMANCE_AND_BACKGROUND_MODE.md).

## Dokumentation

- [Produktspezifikation](docs/PRODUCT_SPEC.md)
- [Technisches Design](docs/TECHNICAL_DESIGN.md)
- [Roadmap](docs/ROADMAP.md)
- [Performance & Hintergrundbetrieb](docs/PERFORMANCE_AND_BACKGROUND_MODE.md)
- [Release-Signierung](docs/RELEASE_SIGNING.md)
- [Release-Notizen v0.8.0](docs/RELEASE_NOTES_v0.8.0.md)
- [Änderungsprotokoll](CHANGELOG.md)
- [Support & Fehlerbehebung](SUPPORT.md)
- [Sicherheitsrichtlinie](SECURITY.md)
- [Mitwirken](CONTRIBUTING.md)
- [Hinweise & Herkunft](NOTICE.md)

## Herkunft

Die Idee und der Funktionsumfang wurden durch [OutlookBetterReminders von Ben Spiller](https://github.com/ben-spiller/OutlookBetterReminders) inspiriert. Dieses Repository ist eine eigenständige Neuentwicklung und kein Fork; es übernimmt keine Quelldateien aus dem Originalprojekt.

---

<div align="center">

**Outlook Termin Assistent · KOSTAL Edition · Basis v0.8.0**  
Eigenständige interne Farbvariante · Basisprojekt von **Jeff Amedegnato**

</div>
