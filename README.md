<div align="center">

<img src="https://www.kostal.com/_assets/f775f199efc6aa2a4b7036a982c93afe/Images/Frontend/group_logo.svg" alt="KOSTAL" width="210" />

</div>

<p align="center">
  <img src="docs/repository-banner.svg" alt="Outlook Termin Assistent – Projektbanner" width="100%" />
</p>

<div align="center">

# Outlook Termin Assistent

**Wichtige Besprechungen. Im Blick. Zur richtigen Zeit.**

Ein Windows-Assistent für das **klassische Microsoft Outlook**. Er überwacht den Standardkalender und erinnert rechtzeitig mit Live-Countdown und einem bildschirmübergreifenden Alarmfenster.

**Entwickelt von Jeff Amedegnato – für den Einsatz bei KOSTAL.**

[Download](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/releases/latest) · [Dokumentation](#dokumentation) · [Roadmap](docs/ROADMAP.md) · [Fehler melden](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/issues)

[![Build](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/actions/workflows/build.yml/badge.svg?branch=main)](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/actions/workflows/build.yml)
[![Latest Release](https://img.shields.io/github/v/release/jamedegnato-kostal/OutlookTerminAssistent?style=flat-square&color=4B73A5)](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/releases/latest)
![.NET 10](https://img.shields.io/badge/.NET-10-8CAFD2?style=flat-square&logo=dotnet&logoColor=203246)
![Windows](https://img.shields.io/badge/Windows-10%20%7C%2011-4B73A5?style=flat-square&logo=windows&logoColor=white)
![Outlook](https://img.shields.io/badge/Outlook-Classic-828787?style=flat-square)

</div>

---

## Auf einen Blick

| | |
|---|---|
| **Plattform** | Windows 10 / 11, 64-Bit |
| **Kalender** | Klassisches Microsoft Outlook für Windows |
| **Technologie** | C# · .NET 10 · WPF · WinForms |
| **Aktuelle Version** | [v0.9.0](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/releases/tag/v0.9.0) |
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
- **Stabilität:** Ein-Instanz-Sperre und atomare Speicherung der Einstellungen

## Download

**Aktuelle Version: v0.9.0**

Die beiden Windows-x64-Versionen stehen als Einzeldateien im GitHub-Release bereit.

| Paket | Download | Voraussetzung |
|---|---|---|
| **Self-contained** | [EXE herunterladen](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/releases/download/v0.9.0/OutlookTerminAssistent-0.9.0-win-x64-self-contained.exe) | Keine separate .NET-Installation erforderlich |
| **Fast-Start** | [EXE herunterladen](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/releases/download/v0.9.0/OutlookTerminAssistent-0.9.0-win-x64-fast-start-dotnet10.exe) | .NET 10 Desktop Runtime für Windows x64 |

[Alle Releases und Versionshinweise öffnen](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/releases)

## Schnellstart

1. Das **klassische Outlook für Windows** starten und warten, bis der Kalender geladen ist.
2. Eine der EXE-Dateien aus dem aktuellen Release herunterladen.
3. Den Assistenten starten und zunächst **Testalarm** auslösen.
4. Über **Jetzt aktualisieren** den Kalenderzugriff prüfen.
5. Vorlaufzeit einstellen. Tray- und Autostart-Betrieb sind optional.

**Notausstieg:** Während eines aktiven Alarms Strg + Shift + T drücken.

## Voraussetzungen und Grenzen

- Windows 10 oder Windows 11 (64-Bit)
- Klassisches Outlook für Windows, geöffnet und mit einem Profil angemeldet
- Zugriff auf den Outlook-Standardkalender

Das **neue Outlook für Windows** und Outlook im Browser werden nicht unterstützt. Die Anwendung verwendet das Outlook-COM-Objektmodell und benötigt daher eine laufende klassische Outlook-Instanz.

## Oberfläche und Farbgestaltung

Die Benutzeroberfläche verwendet die Blau- und Grauabstufungen, die für den Einsatz bei KOSTAL vorgegeben wurden. Die Farbwerte sind zentral in der Anwendung und in der Dokumentation festgehalten.

| Farbton | HEX |
|---|---|
| Dunkelblau | #4B73A5 |
| Mittelblau | #8CAFD2 |
| Hellblau | #D2E3EB |
| Dunkelgrau | #828787 |
| Mittelgrau | #C8CDCD |
| Hellgrau | #EBEDED |

Weitere Details: [Farb- und UI-System](docs/KOSTAL_BRAND.md).

## Dokumentation

| Dokument | Inhalt |
|---|---|
| [Roadmap](docs/ROADMAP.md) | Umgesetzte und geplante Arbeiten |
| [Produktspezifikation](docs/PRODUCT_SPEC.md) | Funktionsumfang und Produktverhalten |
| [Technisches Design](docs/TECHNICAL_DESIGN.md) | Architektur und technische Entscheidungen |
| [Farb- und UI-System](docs/KOSTAL_BRAND.md) | Farbwerte, Kontrast und UI-Regeln |
| [Performance & Hintergrundbetrieb](docs/PERFORMANCE_AND_BACKGROUND_MODE.md) | Tray-Modus und Performance |
| [Release-Signierung](docs/RELEASE_SIGNING.md) | Code-Signing und Vertrauensmodell |
| [Support](SUPPORT.md) | Hilfe und Fehlerbehebung |
| [Sicherheit](SECURITY.md) | Sicherheitsmeldungen |
| [Mitwirken](CONTRIBUTING.md) | Hinweise für Beiträge |
| [Changelog](CHANGELOG.md) | Änderungen nach Version |

## Lokal bauen

Zum Kompilieren werden Windows und das **.NET 10 SDK** benötigt.

~~~powershell
dotnet restore OutlookTerminAssistent.sln
dotnet build OutlookTerminAssistent.sln --configuration Release
dotnet publish src/OutlookTerminAssistent/OutlookTerminAssistent.csproj --configuration Release --runtime win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
~~~

## Signatur und Sicherheit

Die aktuellen CI-Testdateien werden mit einem selbstsignierten Code-Signing-Zertifikat mit dem Betreff **Jeff Amedegnato** signiert. Da keine öffentliche Zertifizierungsstelle diese Identität bestätigt, kann Windows weiterhin „Unbekannter Herausgeber“ oder eine SmartScreen-Warnung anzeigen. Das ist keine öffentliche Vertrauensbestätigung.

Weitere Informationen: [Release-Signierung](docs/RELEASE_SIGNING.md).

## Fehlerbehebung

| Problem | Prüfen |
|---|---|
| Kalenderzugriff nicht möglich | Klassisches Outlook geöffnet und Postfach vollständig geladen? |
| Outlook wird nicht erkannt | Outlook und Assistent unter demselben Windows-Benutzer und mit derselben Berechtigungsstufe starten |
| Kalenderfehler | Fehlertyp, Meldung, HRESULT und angezeigten Verbindungsschritt notieren |

Weitere Hinweise: [Support & Fehlerbehebung](SUPPORT.md).

---

<div align="center">

**Outlook Termin Assistent**

Entwickelt von **Jeff Amedegnato** · für den Einsatz bei **KOSTAL**

</div>

> Hinweis: Dieses Repository dokumentiert ein eigenständiges, persönlich entwickeltes Werkzeug. KOSTAL-Farbwerte und die Wortmarke werden zur Kennzeichnung des vorgesehenen Einsatzkontexts verwendet. Das Projekt ist keine offizielle KOSTAL-Softwareveröffentlichung; eine Freigabe oder Unterstützung durch das Unternehmen wird nicht behauptet. Markenrechte verbleiben bei ihren jeweiligen Inhabern.
