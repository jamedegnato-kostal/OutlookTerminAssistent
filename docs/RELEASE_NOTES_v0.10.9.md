# Outlook Termin Assistent v0.10.9

## Sicherheit und Datenschutz

- Meeting-Link-Kandidaten werden als URI geparst und nur bei HTTPS, Standardport und passendem Anbieter-Host sowie URL-Pfad akzeptiert.
- Teams-Links müssen exakt den Host `teams.microsoft.com` verwenden. Zoom- und Webex-Links dürfen die jeweilige Basisdomain oder eine echte Subdomain verwenden.
- Anbieterähnliche Fremddomains, irreführende Subdomain-Konstruktionen, URI-Benutzerdaten, abweichende Ports und nicht unterstützte Pfade werden abgelehnt.
- Fehlt Outlooks normale `EntryID`, wird die globale Outlook-Termin-ID zusammen mit der Startzeit als Identität verwendet. Fehlen beide IDs, wird der Eintrag übersprungen. Terminbetreffzeilen werden niemals als persistierbare Ersatz-ID verwendet.

## Robustheit

- Der Outlook-Enumerationscursor wird erst weitergeschaltet, nachdem das aktuelle COM-Objekt freigegeben wurde. Fehlende Terminidentitäten führen nicht mehr zu einer vorzeitigen Cursorbewegung innerhalb des `try`-Blocks.
- Ein Regex-Match-Timeout bei der Meeting-Link-Erkennung wird abgefangen und als nicht erkannter Meeting-Link behandelt. Der Kalenderabruf wird nicht durch eine problematische Terminbeschreibung abgebrochen.
- Die Link-Suche setzt nach einem abgelehnten Kandidaten fort, sodass ein späterer gültiger Teams-, Zoom- oder Webex-Link noch gefunden werden kann.

## Tests und Repository

- Regressionstests decken unterstützte Provider-Hosts, Look-alike-Domains, ungültige URI-Varianten und einen gültigen Teams-Link nach einem abgelehnten Look-alike-Link ab.
- Die datensparsame Outlook-Identitätsauflösung besitzt eigene Tests.
- README, Roadmap, Changelog und technisches Design entsprechen dem Sicherheits- und Funktionsstand.
- Commit-Signierung, Mitwirkungsregeln und Schutz lokaler Signaturdateien sind dokumentiert.

## Unverändert

- Kalenderzugriff auf das klassische Outlook, Vorlaufzeit, Countdown, Testalarm, Snooze, Mehrmonitor-Erinnerung, Meeting-Link-Aktionen nach bewusstem Klick und Notausstieg.
- Kein Präsentationsschutz, keine Microsoft-Graph-Anmeldung und keine Windows-/Vollbild-Erkennung.

## Downloads

- **Self-contained:** `OutlookTerminAssistent-0.10.9-win-x64-self-contained.exe` – benötigt keine separate .NET-Installation.
- **Fast-Start:** `OutlookTerminAssistent-0.10.9-win-x64-fast-start-dotnet10.exe` – setzt die .NET 10 Desktop Runtime für Windows x64 voraus.

Beide Windows-x64-Einzeldateien werden nach erfolgreichem Windows-Build und Testlauf automatisch an diesen GitHub-Release angehängt. Die CI erstellt und prüft die Authenticode-Signaturen.
