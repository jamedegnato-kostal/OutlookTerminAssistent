# Outlook Termin Assistent v0.10.0

## Änderungen

### Einheitliche Produktidentität
- Die Anwendung heißt durchgehend **Outlook Termin Assistent**.
- Die Bezeichnung „KOSTAL Edition“ wurde aus Oberfläche, EXE-Metadaten und internen Bezeichnern entfernt.
- Die abgestimmte Blau-/Graupalette bleibt erhalten und ist als visuelles Erscheinungsbild dokumentiert.

### Erinnerungen und Stabilität
- Erledigte Termininstanzen werden lokal gespeichert und nach einem Neustart nicht erneut erinnert.
- Snooze-Zeitpunkte bleiben nach einem Neustart erhalten und sind an die konkrete Termininstanz gebunden.
- Aktive Erinnerungsfenster werden bei geänderter Monitoranordnung neu aufgebaut.
- Outlook-Einzelfehler werden datensparsam protokolliert.
- Fehlerhaftes Einstellungs-JSON wird vor dem Laden von Standardwerten als Sicherung erhalten.
- Unbehandelte UI-Ausnahmen werden protokolliert; die Anwendung versucht nicht, nach einem unbekannten Fehlerzustand weiterzulaufen.

### Qualität und Build
- Tests für Erinnerungszeit, Snooze und Terminzuordnung ergänzt.
- Die CI-Pipeline führt die Tests vor dem Publish aus.
- Namen der Build-Artefakte werden aus der Projektversion abgeleitet.

## Downloads

- Self-contained: `OutlookTerminAssistent-0.10.0-win-x64-self-contained.exe`
- Fast-Start: `OutlookTerminAssistent-0.10.0-win-x64-fast-start-dotnet10.exe`

Hinweis: Outlook-COM, Fokusverhalten und Monitorwechsel müssen zusätzlich mit klassischem Outlook auf echten Windows-Geräten geprüft werden. Der CI-Build ersetzt diese Praxistests nicht.
