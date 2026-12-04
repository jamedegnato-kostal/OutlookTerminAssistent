# Outlook Termin Assistent v0.10.6

## Präsentationserkennung und Testalarm
- Der mehrdeutige Windows-Status `QUNS_BUSY` wird nicht mehr allein als Beweis für eine aktive Präsentation gewertet.
- Sichtbare Vollbildfenster anderer Prozesse werden anhand ihrer Abdeckung des jeweiligen Monitors erkannt. Fenster des Outlook Termin Assistenten selbst werden ausgeschlossen.
- Windows-Präsentationseinstellungen lösen bei `WM_SETTINGCHANGE` eine direkte Neuauswertung aus.
- Windows-Sitzungs-Sperren und -Entsperrungen sowie Konsolen-/Remote-Sitzungswechsel werden über WTS-Sitzungsbenachrichtigungen berücksichtigt.
- Regressionstests für Busy-Status, externe Vollbildfenster und Monitorabdeckung wurden ergänzt.
- Die manuelle Schutzfunktion bleibt für Teams-/Zoom-Bildschirmfreigaben wichtig, weil Windows den lokalen Freigabezustand nicht für alle Anwendungen eindeutig bereitstellt.

## Oberfläche
- Hauptfenster mit deutlich stärkerer Hierarchie: Terminübersicht auf heller Fläche, Countdown als dunkelblaues Fokus-Panel und klar getrennte Einstellungen.
- Das Mehrmonitor-Erinnerungsfenster wurde optisch auf dieselbe KOSTAL-Farbwelt abgestimmt.
- Offizielle KOSTAL-Blau- und Grautöne bleiben unverändert.

## Unverändert
- Outlook-Kalenderzugriff, Terminüberwachung, Vorlaufzeit und Countdown.
- Snooze, Erledigt-Aktion, Mehrmonitor-Alarm, Hintergrundmodus und Notausstieg über **Strg + Shift + T**.
- Die Anwendung bleibt eine eigenständige Entwicklung von Jeff Amedegnato für den vorgesehenen Einsatz bei KOSTAL; sie ist keine offizielle KOSTAL-Softwareveröffentlichung.

## Downloads
- **Self-contained:** `OutlookTerminAssistent-0.10.6-win-x64-self-contained.exe` – benötigt keine separate .NET-Installation.
- **Fast-Start:** `OutlookTerminAssistent-0.10.6-win-x64-fast-start-dotnet10.exe` – setzt die .NET 10 Desktop Runtime für Windows x64 voraus.
