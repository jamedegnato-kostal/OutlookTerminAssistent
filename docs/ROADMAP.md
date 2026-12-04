# Roadmap – Outlook Termin Assistent

## Bis einschließlich Version 0.10.9 umgesetzt

- [x] Eigenständiges Repository und klare technische Abgrenzung zum Inspirationsprojekt
- [x] C#/.NET 10 Windows-Anwendung mit WPF-Dashboard und WinForms-Overlays
- [x] Bindung ausschließlich an eine bereits laufende klassische Outlook-Instanz
- [x] Langlebiger STA-Dispatcher für Outlook-COM-Aufrufe und OLE Message Filter
- [x] Kalenderabfrage im 24-Stunden-Fenster mit begrenzter Traversierung
- [x] Mehrmonitor-Dimmer und Erinnerungsfenster auf allen erkannten Monitoren
- [x] Aktive Overlays werden nach Änderungen der Windows-Monitoranordnung neu aufgebaut
- [x] Countdown, wiederholter Alarmton, Fokus-Wiederholungsversuche und Notausstieg
- [x] Meeting-Link-Erkennung für Teams, Zoom und Webex; Beitritt nur nach bewusstem Klick
- [x] Snooze um 1 oder 5 Minuten und Termin als erledigt markieren
- [x] Erledigte Termininstanzen werden lokal gespeichert (maximal 256 Einträge)
- [x] Snooze-Zeitpunkte bleiben nach einem Neustart erhalten und sind an die Termininstanz gebunden
- [x] Vorlaufzeit 1, 2, 5, 10, 15 oder 30 Minuten konfigurierbar
- [x] Tray-Hintergrundmodus und benutzerbezogener Windows-Autostart
- [x] Atomare Speicherung der Benutzereinstellungen
- [x] Beschädigte Einstellungsdateien werden vor dem Rückfall auf Standardwerte gesichert
- [x] Datensparsames lokales Diagnoseprotokoll ohne Kalenderbetreff, Textkörper oder Meeting-Links
- [x] Einheitliche Produktidentität in EXE-Metadaten, Fenstern, Tray und Ressourcen
- [x] Zwei Windows-x64-Einzel-EXE-Varianten: Fast-Start mit .NET 10 Desktop Runtime und self-contained
- [x] CI-Build, Authenticode-Signierung und Signaturprüfung
- [x] Automatisierte Tests für die Erinnerungszeit- und Snooze-Berechnung
- [x] Blau-/Graufarbgestaltung für den vorgesehenen Einsatz bei KOSTAL
- [x] Eigenständiges Kalender-App-Icon ohne Unternehmenslogo
- [x] Lokale KOSTAL-Wortmarke im Repository und im Anwendungskopf eingebunden
- [x] Kalender-Uhr-Programmsymbol als mehrskaliges Windows-ICO und SVG-Vorlage bereitgestellt
- [x] Repository-Banner und visuelle Richtlinien aktualisiert
- [x] KOSTAL-Wortmarke im Mehrmonitor-Erinnerungsfenster ergänzt
- [x] KOSTAL-Branding in Hauptfenster und Alarmkarte ohne „KOSTAL Edition“-Produktbezeichnung vereinheitlicht
- [x] Repository-Auftritt mit Projektbanner, Dokumentation und Release-Downloads überarbeitet
- [x] Präsentationsschutz aus Anwendung und Infobereich entfernt; keine Windows-/Vollbild-Erkennung oder Microsoft-Graph-Anmeldung in v0.10.8
- [x] Meeting-Link-Hosts und URL-Pfade werden nach URI-Parsing strikt validiert; Look-alike-Domains, Benutzerdaten und abweichende Ports werden abgelehnt
- [x] Fehlende Outlook-`EntryID` wird datensparsam über `GlobalAppointmentID` und Startzeit ersetzt; Einträge ohne beide Kennungen werden übersprungen
- [x] COM-Enumerationscursor wird erst nach Freigabe des aktuellen Outlook-Objekts weitergeschaltet
- [x] Regex-Timeout in der Meeting-Link-Erkennung wird kontrolliert abgefangen
- [x] Regressionstests für Meeting-Link-Validierung und Outlook-Identitätsauflösung ergänzt
- [x] Git-Commit-Signierung, Repository-Konventionen und Schutz lokaler Signaturdateien dokumentiert
- [x] Arbeitsbranches werden nach PR-Abschluss automatisch bereinigt; `main` bleibt der dauerhafte Projektbranch

## Priorität 1 – Stabilität auf echten Zielgeräten

Diese Punkte benötigen praktische Tests auf Windows mit klassischem Outlook; ein erfolgreicher CI-Build reicht dafür nicht aus.

- [ ] Microsoft 365 klassisches Outlook mit dem tatsächlich verwendeten Profil testen
- [ ] Neue, geänderte, abgesagte und gelöschte Termine während des Betriebs prüfen
- [ ] Serientermine, Ausnahmen und verschobene einzelne Vorkommen prüfen
- [ ] Lokale Zeit, Zeitzonenwechsel und Sommer-/Winterzeit testen
- [ ] Outlook-Neustart, Anmeldewechsel und längere Synchronisierungsunterbrechung testen
- [ ] Standby, Ruhezustand und Aufwachen mit fälliger Erinnerung testen
- [ ] Ein- und Ausstecken von Monitoren, Docking, Auflösung und DPI-Skalierung testen
- [ ] Fokusübernahme, Taskleisten-Fallback und Vollbild-Apps mit Browser, Teams und Office testen
- [ ] Tageslauf mit hoher Kalenderlast sowie Speicher- und CPU-Verbrauch messen

## Priorität 2 – Automatisierte Qualitätssicherung

- [ ] Kalenderzugriff hinter einer testbaren Schnittstelle kapseln; Outlook-COM bleibt ein Adapter
- [ ] Unit-Tests für Terminidentität, Dismissal, Snooze und Alarmzeitpunkte erweitern
- [ ] Tests für Serien- und Einzeltermine sowie Terminverschiebungen ergänzen
- [ ] Tests für Zeitzonen, Sommerzeit und verspätete Timer-Ticks ergänzen
- [ ] Tests für fehlerhafte/fehlende Einstellungen und Settings-Migration ergänzen
- [ ] Integrationstests mit simulierten Outlook-Antworten ergänzen
- [ ] Reproduzierbare Diagnosedaten ohne Betreff, Body oder vertrauliche Kalenderinhalte anbieten
- [ ] Persistenz der Alarmzustände und das Verhalten bei einer Settings-Migration testen

## Priorität 3 – Produktfunktionen

- [ ] Mehrere gestaffelte Erinnerungen pro Termin und Eskalationsstufen
- [ ] Überlappende Besprechungen erkennen und sinnvoll priorisieren
- [ ] Mehrere Kalender und zusätzliche Outlook-Konten gezielt auswählen
- [ ] Einstellungsseite für Ton, Lautstärke, Wiederholung, Fokus und Overlay-Verhalten
- [ ] Kalender-/Verbindungsstatus mit klaren Wiederherstellungsaktionen
- [ ] Signierter Installer und optionale verwaltete Verteilung
- [ ] Updatekonzept mit nachvollziehbarem Rollback
- [ ] Konfigurationsschema versionieren und Migrationen bereitstellen
- [ ] Optionalen Teams-Präsentationsschutz ausschließlich über Microsoft Graph prüfen (`availability=DoNotDisturb` und `activity=Presenting`); benötigt ein Geschäfts-/Schulkonto und delegiertes `Presence.Read`, ohne Windows- oder Vollbild-Fallbacks

## Nächster Release-Schritt

Version 0.10.9 wird nach erfolgreichem Windows-Build auf `main` automatisch veröffentlicht. Der nächste Versionssprung folgt erst nach Abschluss der priorisierten Stabilitäts- und Qualitätssicherungsarbeiten und erhält eigene Release Notes. Die Build-Pipeline veröffentlicht die beiden Windows-x64-Einzel-EXE-Varianten nach einem erfolgreichen Build auf `main`. Vor einer breiteren Nutzung sind insbesondere die noch offenen Praxistests mit klassischem Outlook, mehreren Monitoren, Docking und unterschiedlichen DPI-Einstellungen erforderlich.

## Abnahmekriterium für das Kernziel

Ein Termin wird zuverlässig erkannt. Im Mehrbildschirm-Modus erscheinen synchronisierte Alarmfenster auf allen normalen Desktop-Monitoren. Normale Klicks auf die abgedeckten Anwendungen werden abgefangen. Wenn Windows eine Fokusübernahme blockiert oder eine geschützte Systemoberfläche Vorrang hat, werden die Grenzen respektiert und Fallbacks ausgelöst. Der Benutzer kann jederzeit den Notausstieg verwenden oder bewusst teilnehmen bzw. snoozen.

Ein erfolgreicher CI-Build bestätigt Kompilierung und automatisierte Tests, ersetzt aber keinen Live-Test mit einem echten Outlook-Profil.
