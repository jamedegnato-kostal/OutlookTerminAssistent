# Outlook Termin Assistent v0.8.0

**Release-Datum:** 30. November 2026  
**Plattform:** Windows 10/11 x64  
**Voraussetzung:** Klassisches Outlook für Windows

## Highlights

### Schnellere Kalenderabfragen
Der Scheduler liest den Outlook-Terminkörper und extrahiert Meeting-Links nur noch für den nächsten nicht erledigten Termin und den aktuell überwachten Termin. Andere Kalendereinträge werden nicht mehr vollständig materialisiert. Die Suche bleibt auf das konfigurierte 24-Stunden-Fenster und maximal 200 Einträge pro Scan begrenzt.

### Weniger Arbeit im Hintergrund
- Versteckte Dashboard-Elemente werden im Tray-Modus nicht mehr sekündlich aktualisiert.
- Countdown-Farben werden über wiederverwendete, eingefrorene WPF-Ressourcen dargestellt.
- Das Alarmfenster aktualisiert seinen Statustext nur beim Wechsel zwischen bevorstehendem und überfälligem Termin.
- Eine doppelte Font-Erzeugung im Overlay wurde entfernt.

### Release- und Build-Verbesserungen
- Projektversion, README, Changelog und Artefaktnamen sind auf 0.8.0 synchronisiert.
- Windows x64 wird als Fast-Start- und als portable self-contained EXE gebaut.
- Beide Dateien werden im CI mit SignTool signiert und die Signaturen geprüft.

## Downloads

Im GitHub-Actions-Lauf **Build** für den Release-Commit sind zwei Artefakte enthalten:

- `OutlookTerminAssistent-v0.8.0-win-x64-fast-start-dotnet10`: benötigt die .NET 10 Desktop Runtime x64.
- `OutlookTerminAssistent-v0.8.0-win-x64-self-contained`: portable Variante ohne separat installierte .NET-Laufzeit.

## Signaturhinweis

Ohne hinterlegtes CA-ausgestelltes PFX-Zertifikat verwendet CI ein temporäres selbstsigniertes Code-Signing-Zertifikat mit dem Subjekt `CN=Jeff Amedegnato`. Die Signatur wird technisch geprüft, bestätigt aber keine öffentlich verifizierte Herausgeberidentität. Windows kann weiterhin „Unbekannter Herausgeber“ und SmartScreen-Warnungen anzeigen. Im selbstsignierten Fallback wird kein öffentlicher Zeitstempel angefügt.

## Kompatibilität und Teststatus

- Unterstützt wird das klassische Outlook für Windows über dessen COM-Objektmodell.
- Neues Outlook und Outlook im Browser werden nicht unterstützt.
- CI bestätigt Restore, Build, beide Publish-Varianten, Signaturprüfung und Einzel-EXE-Ausgabe.
- Tests mit echtem Outlook-Profil, Serienbesprechungen, Standby/Ruhezustand und mehreren physischen Monitoren müssen auf dem jeweiligen Windows-PC ausgeführt werden.

## Upgrade

Die vorhandene Version kann durch die neue EXE ersetzt werden. Die Benutzereinstellungen unter `%LOCALAPPDATA%\\OutlookTerminAssistent\\settings.json` bleiben unberührt.
