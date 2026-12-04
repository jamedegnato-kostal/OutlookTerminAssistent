# Outlook Termin Assistent

<p align="center">
  <img src="docs/repository-banner.svg" alt="Outlook Termin Assistent – Windows-Assistent für klassisches Outlook mit Kalender-Uhr-Symbol" width="100%" />
</p>

<div align="center">

Ein Windows-Assistent für das **klassische Microsoft Outlook**. Er überwacht den Standardkalender und erinnert rechtzeitig mit Live-Countdown und einem bildschirmübergreifenden Alarmfenster.

**Eigenständig von Jeff Amedegnato entwickelt – für den vorgesehenen Einsatz bei KOSTAL.**

[Download](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/releases/latest) · [Dokumentation](#dokumentation) · [Roadmap](docs/ROADMAP.md) · [Fehler melden](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/issues)

[![Build](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/actions/workflows/build.yml/badge.svg?branch=main)](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/actions/workflows/build.yml)
[![Latest Release](https://img.shields.io/github/v/release/jamedegnato-kostal/OutlookTerminAssistent?style=flat-square&color=4B73A5)](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/releases/latest)
![.NET 10](https://img.shields.io/badge/.NET-10-8CAFD2?style=flat-square&logo=dotnet&logoColor=203246)
![Windows](https://img.shields.io/badge/Windows-10%20%7C%2011-4B73A5?style=flat-square&logo=windows&logoColor=white)
![Outlook](https://img.shields.io/badge/Outlook-Classic-828787?style=flat-square)

</div>

---

## UI-Vorschau

<p align="center">
  <img src="docs/assets/preview-dashboard.svg" alt="Designvorschau des Outlook Termin Assistent Dashboards" width="100%" />
</p>

<p align="center">
  <img src="docs/assets/preview-reminder.svg" alt="Designvorschau des Mehrmonitor-Meeting-Overlays" width="92%" />
</p>

<sub>Statische Designvorschau mit Beispielterminen – keine Live-Aufnahme der Anwendung. Die Vorschau folgt der KOSTAL-Blau- und Graupalette. [Vorschau und Erläuterungen](docs/UI_PREVIEW.md).</sub>

## Auf einen Blick

| | |
|---|---|
| **Plattform** | Windows 10 / 11, 64-Bit |
| **Kalender** | Klassisches Microsoft Outlook für Windows |
| **Technologie** | C# · .NET 10 · WPF · WinForms |
| **Aktuelle Version** | [0.10.8](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/releases/tag/v0.10.8) |
| **Projektverantwortung** | Jeff Amedegnato |

## Was das Tool macht

Der Assistent liest Termine aus dem Outlook-Standardkalender und löst vor Beginn eine Erinnerung aus. Bei aktiver Erinnerung wird der Bildschirm abgedunkelt und ein deutlich sichtbares Fenster mit Countdown eingeblendet. Das Alarmfenster kann auf allen angeschlossenen Monitoren erscheinen.

### Funktionen

- **Kalenderüberwachung:** Termine aus dem Standardkalender des klassischen Outlook
- **Flexible Vorlaufzeit:** 1, 2, 5, 10, 15 oder 30 Minuten
- **Mehrmonitor-Alarm:** Abdunklung und Erinnerungsfenster auf allen angeschlossenen Bildschirmen
- **Live-Countdown:** Restzeit und überfällige Termine auf einen Blick
- **Direktaktionen:** Meeting-Link öffnen, später erinnern oder Termin erledigen
- **Hintergrundbetrieb:** Optional im Windows-Infobereich weiterlaufen
- **Bedienung:** Testalarm und Notausstieg über Strg + Shift + T
- **Zustandserhalt:** Erledigte Termine und Snooze-Zeitpunkte bleiben nach einem Neustart gespeichert
- **Diagnose:** Lokales, datensparsames Fehlerprotokoll ohne Kalenderbetreff, Textkörper oder Meeting-Links

## Download

Die zuletzt veröffentlichte Version ist **[0.10.8](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/releases/tag/v0.10.8)** vom 4. Dezember 2026. Die beiden Windows-x64-Pakete stehen im [GitHub Release v0.10.8](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/releases/tag/v0.10.8) bereit. Frühere Versionen findest du unter [Releases](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/releases).

Die Windows-x64-Einzeldateien werden mit ReadyToRun veröffentlicht. Das kann den JIT-Aufwand beim Start reduzieren; ein tatsächlicher Zeitgewinn muss auf dem Ziel-PC gemessen werden.

Die Pakete sind:

| Paket | Voraussetzung |
|---|---|
| **Self-contained** | Keine separate .NET-Installation erforderlich |
| **Fast-Start** | .NET 10 Desktop Runtime für Windows x64 |

## Schnellstart

1. Das **klassische Outlook für Windows** starten und warten, bis der Kalender geladen ist.
2. Eine EXE-Datei aus dem aktuellen GitHub-Release herunterladen.
3. Den Assistenten starten und zunächst **Testalarm** auslösen.
4. Über **Jetzt aktualisieren** den Kalenderzugriff prüfen.
5. Vorlaufzeit einstellen. Tray- und Autostart-Betrieb sind optional.

**Notausstieg:** Während eines aktiven Alarms Strg + Shift + T drücken. Der Notausstieg ist zusätzlich als kleine Textaktion im Alarmfenster verfügbar.

## Voraussetzungen und Grenzen

- Windows 10 oder Windows 11 (64-Bit)
- Klassisches Outlook für Windows, geöffnet und mit einem Profil angemeldet
- Zugriff auf den Outlook-Standardkalender

Das **neue Outlook für Windows** und Outlook im Browser werden nicht unterstützt. Die Anwendung verwendet das Outlook-COM-Objektmodell und benötigt daher eine laufende klassische Outlook-Instanz.

Die aktuelle Version enthält keinen Präsentationsschutz: Windows-Präsentationszustände, Vollbildanwendungen und Teams-Präsenz werden nicht erkannt. Erinnerungen werden auch während einer Präsentation normal ausgelöst.

Die Mehrmonitor-Overlays decken den normalen Windows-Desktop ab. Sie sind keine UAC- oder Secure-Desktop-Sperre und umgehen keine geschützten Windows-Oberflächen.

## Oberfläche und Farbgestaltung

Die Benutzeroberfläche verwendet die abgestimmten Blau- und Grauabstufungen. Die Farbwerte sind zentral in der Anwendung definiert; die Entwicklung und Projektverantwortung liegen bei Jeff Amedegnato.

| Farbton | HEX |
|---|---|
| Dunkelblau | #4b73a5 |
| Mittelblau | #8cafd2 |
| Hellblau | #d2e3eb |
| Schwarz | #000000 |
| Dunkelgrau | #828787 |
| Mittelgrau | #c8cdcd |
| Hellgrau | #ebeded |

Weitere Details: [Visuelles Erscheinungsbild](docs/VISUAL_IDENTITY.md).

## Diagnoseprotokoll

Kalender- und Anwendungsfehler werden lokal unter

`%LOCALAPPDATA%\OutlookTerminAssistent\logs\application.log`

protokolliert. Das Protokoll enthält technische Fehlerkategorien und HRESULT-Werte, aber keine Terminbetreffzeilen, Nachrichtentexte oder Meeting-Links. Die Datei kann bei der Fehlersuche gezielt bereitgestellt werden.

## Dokumentation

| Dokument | Inhalt |
|---|---|
| [Roadmap](docs/ROADMAP.md) | Umgesetzte und geplante Arbeiten |
| [Produktspezifikation](docs/PRODUCT_SPEC.md) | Funktionsumfang und Produktverhalten |
| [Technisches Design](docs/TECHNICAL_DESIGN.md) | Architektur und technische Entscheidungen |
| [Visuelles Erscheinungsbild](docs/VISUAL_IDENTITY.md) | Farbwerte, Kontrast und UI-Regeln |
| [Performance & Hintergrundbetrieb](docs/PERFORMANCE_AND_BACKGROUND_MODE.md) | Tray-Modus und Performance |
| [Release-Signierung](docs/RELEASE_SIGNING.md) | Code-Signing und Vertrauensmodell |
| [Git-Commit-Signierung](docs/COMMIT_SIGNING.md) | Signierte Commits und GitHub-Verifizierung |
| [Support](SUPPORT.md) | Hilfe und Fehlerbehebung |
| [Sicherheit](SECURITY.md) | Sicherheitsmeldungen |
| [Mitwirken](CONTRIBUTING.md) | Hinweise für Beiträge |
| [Changelog](CHANGELOG.md) | Änderungen nach Version |

## Lokal bauen und testen

Zum Kompilieren werden Windows und das **.NET 10 SDK** benötigt.

```powershell
dotnet restore OutlookTerminAssistent.sln
dotnet build OutlookTerminAssistent.sln --configuration Release
dotnet test tests/OutlookTerminAssistent.Tests/OutlookTerminAssistent.Tests.csproj --configuration Release
dotnet publish src/OutlookTerminAssistent/OutlookTerminAssistent.csproj --configuration Release --runtime win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

## Signatur und Sicherheit

Die aktuellen CI-Build-Dateien werden mit einem selbstsignierten Code-Signing-Zertifikat mit dem Betreff **Jeff Amedegnato** signiert. Da keine öffentliche Zertifizierungsstelle diese Identität bestätigt, kann Windows weiterhin „Unbekannter Herausgeber“ oder eine SmartScreen-Warnung anzeigen. Das ist keine öffentliche Vertrauensbestätigung.

Weitere Informationen: [Release-Signierung](docs/RELEASE_SIGNING.md).

## Git-Commits signieren

Die Git-Commit-Signatur ist unabhängig von der Authenticode-Signatur der Windows-EXEs. Neue Projekt-Commits werden mit `git commit -S` signiert. Die Einrichtung für Windows und GitHub ist in der [Anleitung zur Commit-Signierung](docs/COMMIT_SIGNING.md) beschrieben.

## Fehlerbehebung

| Problem | Prüfen |
|---|---|
| Kalenderzugriff nicht möglich | Klassisches Outlook geöffnet und Postfach vollständig geladen? |
| Outlook wird nicht erkannt | Outlook und Assistent unter demselben Windows-Benutzer und mit derselben Berechtigungsstufe starten |
| Kalenderfehler | Fehlertyp, Meldung, HRESULT und angezeigten Verbindungsschritt notieren |
| Termin wird erneut erinnert | Prüfen, ob die Termininstanz nach einer Änderung eine neue Outlook-ID erhalten hat |

Weitere Hinweise: [Support & Fehlerbehebung](SUPPORT.md).

---

<div align="center">

**Outlook Termin Assistent**

Eigenständige Entwicklung von **Jeff Amedegnato** · vorgesehen für den Einsatz bei **KOSTAL**

</div>

> Hinweis: Dieses Repository dokumentiert ein eigenständiges, persönlich entwickeltes Werkzeug. KOSTAL-Farbwerte und die Wortmarke werden zur Kennzeichnung des vorgesehenen Einsatzkontexts verwendet. Das Projekt ist keine offizielle KOSTAL-Softwareveröffentlichung; eine Freigabe oder Unterstützung durch das Unternehmen wird nicht behauptet. Markenrechte verbleiben bei ihren jeweiligen Inhabern.
