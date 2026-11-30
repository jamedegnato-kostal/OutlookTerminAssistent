# Outlook Termin Assistent v0.9.0 – KOSTAL Edition

**Release-Datum:** 30. November 2026  
**Plattform:** Windows 10/11 x64  
**Voraussetzung:** Klassisches Outlook für Windows

## Highlights

### KOSTAL-Farbwelt
- Hauptfenster, Erinnerung, Meeting-Overlay und Mehrmonitor-Dimmer verwenden die KOSTAL-Blau- und Grauabstufungen.
- Tastatur-Fokuszustände, Kontraste und Mindestgrößen der wichtigsten Aktionen wurden verbessert.
- Eigenständiges Kalender-App-Symbol in der KOSTAL-Farbpalette.

### Stabilität
- Einstellungen werden atomar gespeichert, damit ein abgebrochener Schreibvorgang die vorherige Konfiguration nicht überschreibt.
- Eine lokale Ein-Instanz-Sperre verhindert doppelte Countdown- und Alarmprozesse derselben Edition.

### GitHub-Projektseite
- KOSTAL-Wortmarke als unveränderte Grafik von der offiziellen KOSTAL-Website eingebunden.
- Repository-Banner, README, Status-Badges und Branding-Dokumentation auf die KOSTAL-Farbpalette abgestimmt.

## Downloads

Dieser Release stellt zwei Windows-x64-Einzeldateien bereit:

- **Self-contained:** portable EXE ohne separat installierte .NET-Laufzeit.
- **Fast-Start:** kleinere/schneller startende EXE; benötigt die .NET 10 Desktop Runtime x64.

## Kompatibilität

- Unterstützt wird das klassische Outlook für Windows über das Outlook-COM-Objektmodell.
- Das neue Outlook für Windows und Outlook im Browser werden nicht unterstützt.

## Signaturhinweis

Die CI-Builds werden mit einem selbstsignierten Code-Signing-Zertifikat mit dem Betreff `CN=Jeff Amedegnato` signiert, sofern kein öffentlich ausgestelltes Zertifikat als Repository-Secret konfiguriert ist. Eine technisch gültige Signatur bestätigt in diesem Fallback keine öffentlich verifizierte Herausgeberidentität. Windows kann weiterhin „Unbekannter Herausgeber“ oder eine SmartScreen-Warnung anzeigen.

## Teststatus

Der CI-Build prüft Restore, Build, beide Publish-Varianten, Signierung, Signaturprüfung und die Ausgabe jeweils einer einzelnen EXE. Ein zusätzlicher Praxistest mit einem realen Outlook-Profil, Serienbesprechungen, Standby/Ruhezustand und mehreren physischen Monitoren ist auf dem jeweiligen Zielgerät durchzuführen.

## Upgrade

Die EXE kann durch diese Version ersetzt werden. Die Benutzereinstellungen unter `%LOCALAPPDATA%\\OutlookTerminAssistent\\settings.json` bleiben unberührt.

## Markenhinweis

Die KOSTAL-Wortmarke wird ausschließlich als unveränderte Designreferenz angezeigt. KOSTAL und das Logo sind Marken der Leopold Kostal GmbH & Co. KG. Dieses eigenständige Projekt wird nicht als offizielles KOSTAL-Produkt dargestellt; eine Freigabe oder Unterstützung durch KOSTAL wird nicht behauptet.
