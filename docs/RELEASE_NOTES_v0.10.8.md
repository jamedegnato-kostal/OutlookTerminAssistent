# Outlook Termin Assistent v0.10.8

## Präsentationsschutz entfernt
- Die automatische Windows-Präsentations-, Vollbild- und Sitzungserkennung wurde entfernt.
- Die manuelle Schutzfunktion wurde aus Dashboard und Infobereich entfernt.
- Erinnerungen werden nicht mehr aufgrund von Präsentations- oder Vollbildzuständen zurückgehalten.
- Windows-Sitzungsbenachrichtigungen und die dazugehörigen Interop-Aufrufe wurden entfernt.
- Ein möglicher Teams-Schutz über Microsoft Graph ist ausschließlich als spätere Option in der Roadmap dokumentiert. In diesem Release gibt es keine Graph-Anmeldung und keine Ersatz-Erkennung.

## Oberfläche und Dokumentation
- Dashboard und Erinnerungsdialog mit besser lesbarer Typografie, ruhigeren Abständen und konsistenter Kartenform überarbeitet.
- Die unveränderte KOSTAL-Wortmarke erscheint ausschließlich auf weißem Hintergrund.
- Die Präsentationsschutz-Karte wurde aus dem Dashboard entfernt; die Erinnerungseinstellung nutzt jetzt die gesamte Kartenbreite.
- README, Produktspezifikation, technische Dokumentation und Dashboard-Vorschau entsprechen dem aktuellen Funktionsumfang.

## Unverändert
- Outlook-Kalenderzugriff, Countdown, Vorlaufzeit, Testalarm, Snooze, Mehrmonitor-Erinnerung, Meeting-Link-Aktionen und Notausstieg.
- Bestehende Benutzereinstellungen bleiben erhalten. Der nicht mehr verwendete Schlüssel `PresentationProtectionEnabled` wird beim Laden ignoriert.

## Downloads
- **Self-contained:** `OutlookTerminAssistent-0.10.8-win-x64-self-contained.exe` – benötigt keine separate .NET-Installation.
- **Fast-Start:** `OutlookTerminAssistent-0.10.8-win-x64-fast-start-dotnet10.exe` – setzt die .NET 10 Desktop Runtime für Windows x64 voraus.

Die beiden ausführbaren Dateien werden nach erfolgreichem Windows-Build und Testlauf automatisch an diesen GitHub-Release angehängt.
