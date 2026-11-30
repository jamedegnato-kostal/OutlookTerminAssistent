<div align="center">

<img src="https://www.kostal.com/_assets/f775f199efc6aa2a4b7036a982c93afe/Images/Frontend/group_logo.svg" alt="KOSTAL Logo" width="250" />

</div>

![Outlook Termin Assistent – KOSTAL Edition](docs/repository-banner.svg)

<div align="center">

# Outlook Termin Assistent

### Wichtige Besprechungen. Im Blick. Zur richtigen Zeit.

Ein fokussierter Windows-Assistent für das **klassische Microsoft Outlook**. Er überwacht den Standardkalender und macht bevorstehende Termine mit Countdown und einem monitorübergreifenden Erinnerungsfenster sichtbar.

[**Aktuelle Builds**](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/actions) · [Dokumentation](#dokumentation) · [Fehler melden](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/issues) · [Roadmap](docs/ROADMAP.md)

[![Build](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/actions/workflows/build.yml/badge.svg?branch=main)](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/actions/workflows/build.yml)
![Edition](https://img.shields.io/badge/Edition-KOSTAL%20Palette-4b73a5?style=flat-square)
![.NET](https://img.shields.io/badge/.NET-10-8cafd2?style=flat-square&logo=dotnet&logoColor=203246)
![Windows](https://img.shields.io/badge/Windows-10%20%2F%2011-4b73a5?style=flat-square&logo=windows&logoColor=white)
![Outlook](https://img.shields.io/badge/Outlook-Classic%20only-828787?style=flat-square)

</div>

---

## Überblick

Der Assistent liest Termine aus dem Outlook-Standardkalender und erinnert zum konfigurierten Zeitpunkt. Der Alarm ist bewusst deutlich gestaltet: Er erscheint auf allen angeschlossenen Bildschirmen, zeigt einen Live-Countdown und bietet direkte Aktionen.

### Projektstatus

| Bereich | Status |
|---|---|
| Hauptentwicklung | KOSTAL-Farbvariante ist in `main` |
| Windows-CI | Erfolgreich für den aktuellen KOSTAL-Anwendungsstand |
| Build-Ausgaben | Zwei signierte Einzel-EXE-Varianten |
| Praxistest | Outlook-Profil, mehrere Monitore und DPI auf Zielgeräten noch zu prüfen |
| Release | **v0.9.0 KOSTAL Edition** ist veröffentlicht; beide Windows-x64-Downloads sind verfügbar |

Der [erfolgreiche v0.9.0-Build](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/actions/runs/46434924905) hat Restore, Build, beide Publish-Varianten, Signierung, Signaturprüfung und die Prüfung auf jeweils eine einzelne EXE abgeschlossen.

## Funktionen

| Funktion | Beschreibung |
|---|---|
| **Kalenderüberwachung** | Termine aus dem Standardkalender des klassischen Outlook lesen |
| **Flexible Erinnerung** | Vorlaufzeit von 1, 2, 5, 10, 15 oder 30 Minuten |
| **Mehrmonitor-Alarm** | Abdunkelnder Alarm auf allen angeschlossenen Monitoren |
| **Live-Countdown** | Restzeit und überfällige Termine klar anzeigen |
| **Direktaktionen** | Meeting-Link öffnen, später erinnern oder Termin erledigen |
| **Fokus** | Alarmfenster fordert wiederholt den Fokus an und gibt einen Systemton aus |
| **Hintergrundbetrieb** | Optional im Infobereich (Tray) weiterlaufen |
| **Bedienung** | Testalarm und Notausstieg mit **Strg + Shift + T** |
| **Stabilität** | Ein-Instanz-Sperre und atomare Speicherung der Einstellungen |

## Download & Installation

**[KOSTAL Release v0.9.0 – alle Downloads](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/releases/tag/v0.9.0)**

| Paket | Download | Voraussetzung |
|---|---|---|
| **Self-contained** | [EXE herunterladen](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/releases/download/v0.9.0/OutlookTerminAssistent-0.9.0-win-x64-self-contained.exe) | Portable Einzel-EXE; keine separate .NET-Installation erforderlich |
| **Fast-Start** | [EXE herunterladen](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/releases/download/v0.9.0/OutlookTerminAssistent-0.9.0-win-x64-fast-start-dotnet10.exe) | Benötigt die .NET 10 Desktop Runtime für Windows x64 |

Der Build wurde erfolgreich geprüft: [GitHub Actions – v0.9.0](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/actions/runs/46434924905).

Der frühere [Release v0.8.0](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/releases/tag/v0.8.0) bleibt unverändert als Vorgängerversion verfügbar.

### Schnellstart

1. Das **klassische Outlook für Windows** starten und warten, bis der Kalender geladen ist.
2. Eine der beiden EXE-Dateien aus dem Release v0.9.0 herunterladen.
3. Den Assistenten starten und zuerst **Testalarm** auslösen.
4. Über **Jetzt aktualisieren** den Kalenderzugriff prüfen.
5. Erinnerungs-Vorlaufzeit einstellen. Der Tray- und Autostart-Betrieb sind optional.

**Notausstieg:** Während eines aktiven Alarms jederzeit **Strg + Shift + T** drücken.

## Voraussetzungen & Kompatibilität

- Windows 10 oder Windows 11, jeweils 64-Bit
- Klassisches Outlook für Windows, geöffnet und mit einem Profil angemeldet
- Zugriff auf den Outlook-Standardkalender

**Nicht unterstützt:** das neue Outlook für Windows und Outlook im Browser. Die Anwendung verwendet das Outlook-COM-Objektmodell und benötigt deshalb das klassische Outlook.

## Designsystem

Die Oberfläche verwendet die bereitgestellte KOSTAL-Blau- und Graupalette. Farben, Kontrastwerte, Komponentenregeln und Zustände sind zentral dokumentiert.

| Farbtoken | HEX |
|---|---|
| KOSTAL-Blau, dunkel | `#4B73A5` |
| KOSTAL-Blau, mittel | `#8CAFD2` |
| Hellblau | `#D2E3EB` |
| Grau, dunkel | `#828787` |
| Grau, mittel | `#C8CDCD` |
| Grau, hell | `#EBEDED` |

Details: [KOSTAL-Farb- und UI-System](docs/KOSTAL_BRAND.md).

Die GitHub-Projektseite zeigt die unveränderte KOSTAL-Wortmarke, die direkt von der offiziellen KOSTAL-Website geladen wird. Das eigenständige Projekt verwendet die bereitgestellte Farbpalette, ist aber kein offizielles KOSTAL-Produkt. Markenrechte bleiben bei der Leopold Kostal GmbH & Co. KG; eine Freigabe, Partnerschaft oder Unterstützung durch KOSTAL wird nicht behauptet.

## Dokumentation

| Dokument | Inhalt |
|---|---|
| [Roadmap](docs/ROADMAP.md) | Geplante und offene Arbeiten |
| [Produktspezifikation](docs/PRODUCT_SPEC.md) | Funktionsumfang und Produktverhalten |
| [Technisches Design](docs/TECHNICAL_DESIGN.md) | Architektur und technische Entscheidungen |
| [KOSTAL-Branding](docs/KOSTAL_BRAND.md) | Farben, Kontrast und UI-Regeln |
| [Performance & Hintergrundbetrieb](docs/PERFORMANCE_AND_BACKGROUND_MODE.md) | Tray-Modus und Performance |
| [Release-Signierung](docs/RELEASE_SIGNING.md) | Code-Signing und Vertrauensmodell |
| [Support](SUPPORT.md) | Hilfe und Fehlerbehebung |
| [Sicherheit](SECURITY.md) | Sicherheitsmeldungen |
| [Mitwirken](CONTRIBUTING.md) | Hinweise für Beiträge |
| [Changelog](CHANGELOG.md) | Änderungen nach Version |

## Lokal bauen

Zum Kompilieren werden Windows und das **.NET 10 SDK** benötigt.

```powershell
dotnet restore OutlookTerminAssistent.sln
dotnet build OutlookTerminAssistent.sln --configuration Release

# Portable Einzel-EXE ohne separate .NET-Laufzeit
dotnet publish src/OutlookTerminAssistent/OutlookTerminAssistent.csproj `
  --configuration Release --runtime win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:EnableCompressionInSingleFile=false -p:DebugType=embedded -p:DebugSymbols=false

# Schnellstart-Einzel-EXE mit .NET 10 Desktop Runtime
dotnet publish src/OutlookTerminAssistent/OutlookTerminAssistent.csproj `
  --configuration Release --runtime win-x64 --self-contained false `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=false `
  -p:DebugType=embedded -p:DebugSymbols=false
```

## Signatur & Sicherheitshinweis

Die aktuellen CI-Testdateien werden mit einem selbstsignierten Code-Signing-Zertifikat mit dem Betreff **Jeff Amedegnato** signiert. Der private Schlüssel wird nicht im Repository gespeichert. Da keine öffentliche Zertifizierungsstelle diese Identität bestätigt, kann Windows weiterhin **„Unbekannter Herausgeber“** oder eine SmartScreen-Warnung anzeigen. Das ist keine öffentliche Vertrauensbestätigung.

Weitere Informationen: [Release-Signierung](docs/RELEASE_SIGNING.md).

## Fehlerbehebung

- **Kalenderzugriff nicht möglich:** Prüfen, ob das klassische Outlook geöffnet ist und das Postfach vollständig geladen wurde.
- **Outlook wird nicht erkannt:** Outlook und Assistent unter demselben Windows-Benutzer und mit derselben Berechtigungsstufe starten. Danach **Jetzt aktualisieren** wählen.
- **Kalenderfehler:** Fehlertyp, Meldung, HRESULT und den angezeigten Verbindungsschritt notieren.

Weitere Hinweise stehen unter [Support & Fehlerbehebung](SUPPORT.md).

---

<div align="center">

**Outlook Termin Assistent · KOSTAL-Farbvariante · main**

Eigenständiges Projekt von **Jeff Amedegnato**

</div>
