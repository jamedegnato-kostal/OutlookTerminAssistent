# Outlook Termin Assistent v0.10.3

## Performance und Kalenderabruf

- Die sekündliche Aktualisierung des Hauptfensters beschränkt sich jetzt auf den Countdown. Statische Termintexte werden nicht unnötig jede Sekunde neu gesetzt.
- Wiederverwendbare WPF-Statuspinsel und WinForms-Schriftarten reduzieren wiederholte Ressourcenallokationen.
- Wiederkehrende Overlay-Schleifen verwenden direkte Indexzugriffe statt zusätzlicher LINQ-Enumerationen.
- Der Outlook-COM-Kontext (Anwendung, MAPI-Sitzung und Kalenderordner) wird auf dem dedizierten STA-Thread wiederverwendet. Die `Items`-Sammlung wird pro Kalenderabfrage frisch bezogen, damit Änderungen an Serienterminen und Ausnahmen korrekt berücksichtigt bleiben.
- Ganztägige Termine werden bereits im Outlook-Filter ausgeschlossen.
- Langsame Kalenderabfragen ab 750 ms erhalten getrennte Zeitmessungen für COM-Kontext, Sammlung/Sortierung, Filterung und Enumeration. Die Diagnose enthält keine Kalenderbetreffzeilen oder Meeting-Inhalte.

## Meeting-Link-Erkennung und Tests

- Die Meeting-Link-Erkennung verwendet .NET `GeneratedRegex` statt zur Laufzeit kompilierter Regex-Muster.
- Automatisierte Tests decken Teams-, Zoom- und Webex-Links, Groß-/Kleinschreibung, Satzzeichen sowie leere oder ungültige Eingaben ab.

## Veröffentlichungs-Build

- Beide Windows-x64-Einzeldateien werden mit ReadyToRun veröffentlicht (`PublishReadyToRun=true`), um den JIT-Aufwand beim Start und bei der ersten Ausführung zu reduzieren.
- ReadyToRun ersetzt den JIT nicht vollständig. Die Veröffentlichung kann größere EXE-Dateien und längere Build-Zeiten verursachen; ein konkreter Geschwindigkeitsgewinn muss auf dem Ziel-PC gemessen werden.

## Downloads

- **Self-contained:** `OutlookTerminAssistent-0.10.3-win-x64-self-contained.exe` – benötigt keine separate .NET-Installation.
- **Fast-Start:** `OutlookTerminAssistent-0.10.3-win-x64-fast-start-dotnet10.exe` – setzt die .NET 10 Desktop Runtime für Windows x64 voraus.

## Hinweise

Die CI-Pipeline bestätigt Build, automatisierte Tests, Erstellung beider Einzeldateien und Signaturprüfung. Die Signatur verwendet – sofern kein eigenes PFX-Zertifikat in den Repository-Secrets hinterlegt ist – ein selbstsigniertes Zertifikat mit dem Betreff Jeff Amedegnato. Windows kann deshalb weiterhin „Unbekannter Herausgeber“ oder eine SmartScreen-Warnung anzeigen.

Praktische Tests mit klassischem Outlook, Serienterminen und der tatsächlichen Windows-Monitorumgebung bleiben erforderlich.
