# Outlook Termin Assistent v0.10.2

## Änderungen

### KOSTAL-Logo im Erinnerungsfenster
- Die bereitgestellte KOSTAL-Wortmarke ist jetzt auch im eigentlichen WinForms-Meeting-Overlay sichtbar.
- Sie sitzt oben rechts auf einer weißen Fläche, sodass sie sich vom hellen Hintergrund abhebt und auf allen angeschlossenen Monitoren identisch erscheint.
- Die Grafik wird als eingebettete lokale Ressource geladen; eine Netzwerkverbindung ist nicht nötig.

### Design bleibt erhalten
- Das helle, ruhige Kartenlayout bleibt bestehen.
- Großer Countdown, Meeting-Titel, vier Alarmaktionen, Mehrmonitor-Hinweis und Notausstieg behalten ihre bisherige Anordnung.
- Die Kennzeichnung „KOSTAL Edition“ wird nicht als Produktbezeichnung verwendet. Die Wortmarke bleibt als Logo sichtbar.

### Unverändert
- Keine Änderung an Outlook-COM-Zugriff, Kalenderüberwachung, Vorlaufzeit, Snooze oder Alarmverhalten.
- Eigenständige Entwicklung von Jeff Amedegnato. Die Verwendung der bereitgestellten KOSTAL-Wortmarke und Farbwerte behauptet keine offizielle Freigabe oder Veröffentlichung durch KOSTAL.

## Downloads

- Self-contained: `OutlookTerminAssistent-0.10.2-win-x64-self-contained.exe`
- Fast-Start: `OutlookTerminAssistent-0.10.2-win-x64-fast-start-dotnet10.exe`

Hinweis: Der CI-Build bestätigt Kompilierung, automatisierte Tests und Signaturprüfung. Praktische Tests mit klassischem Outlook und der tatsächlichen Windows-Monitorumgebung bleiben erforderlich.
