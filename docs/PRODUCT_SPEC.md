# Produktanforderungen

## 1. Nutzerproblem

Die Standard-Erinnerung von Outlook kann übersehen werden, wenn sie hinter der gerade verwendeten Anwendung erscheint oder akustisch nicht ausreichend auffällt. Das führt dazu, dass Besprechungen zu spät oder gar nicht besucht werden.

Der Terminassistent soll dieses Risiko reduzieren, indem er vorab erinnert und kurz vor Beginn aktiv Aufmerksamkeit anfordert.

## 2. Zielplattform

- Primär: Windows 10/11 und klassisches Outlook für Microsoft 365 (Desktop).
- Der Zugriff auf Kalenderdaten muss mit dem tatsächlich angemeldeten Outlook-/Microsoft-365-Profil funktionieren.
- Andere Outlook-Varianten werden erst nach separater Prüfung unterstützt.

## 3. Muss-Anforderungen (MVP)

### Kalender
- Termine aus dem Standardkalender erkennen.
- Neue, geänderte, abgesagte und gelöschte Termine korrekt verarbeiten.
- Wiederkehrende Termine ohne Duplikate behandeln.
- Ganztägige Termine standardmäßig nicht als Meeting-Alarm behandeln.
- Lokale Zeit, Zeitzone und Sommerzeit korrekt berücksichtigen.

### Erinnerungs- und Alarm-Engine
- Pro Termin mehrere Vorwarnzeiten unterstützen.
- Alarmregeln zentral und nachvollziehbar konfigurieren.
- Countdown bis zum Beginn und Anzeige der Überfälligkeit.
- Snooze in Sekunden und Minuten.
- Ein Termin darf nicht durch parallele Prüfungen mehrfach denselben Alarm erzeugen.
- Nach Neustart oder Ruhezustand die nächste Erinnerung korrekt neu berechnen.

### Aufmerksamkeit
- Großes, gut sichtbares Erinnerungsfenster.
- Optionaler Mehrbildschirm-Unterbrechungsmodus: auf jedem angeschlossenen Monitor ein randloses, abgedunkeltes Topmost-Vollbildfenster anzeigen; Countdown und Meeting-Aktionen synchron auf allen Displays darstellen.
- Die Overlay-Fenster fangen normale Mausinteraktionen auf den abgedeckten Monitoren ab, sodass darunterliegende Anwendungen während des Alarms nicht angeklickt werden können.
- Einen dezenten, kleinen Notausstieg als Textaktion und die globale Notfall-Tastenkombination Strg + Shift + T bereitstellen; die Tastenkombination nur während eines aktiven Alarms registrieren und nach dessen Ende freigeben. Der Notausstieg darf nicht durch normale Alarmaktionen blockiert werden.
- Monitoränderungen (Anschluss, Trennung, Auflösungs-/DPI-Wechsel) während des Alarms erkennen und die Overlay-Fenster sicher neu anordnen.
- Fenster als Topmost anzeigen und Vordergrundaktivierung anfordern.
- Bei blockierter Fokusübernahme: Taskleistenblinken, wiederholbarer Ton und erneute Aktivierungsversuche.
- Verhalten beim Verlust des Fokus und beim Minimieren explizit definieren.
- Kein Versuch, den Windows Secure Desktop oder UAC nachzubilden oder zu umgehen.

### Präsentationsschutz
- Automatische Erkennung von Windows-Präsentationsmodus, Vollbildanwendungen, exklusivem Direct3D-Vollbild sowie gesperrten oder nicht aktiven Windows-Sitzungen über SHQueryUserNotificationState.
- Während eines erkannten Schutzstatus keine Erinnerungs-Overlays, Fokusübernahme, Alarmtöne oder Hintergrund-Balloon-Benachrichtigungen anzeigen.
- Fällige Erinnerungen bleiben vorgemerkt und werden nach Ende des Schutzstatus nachgeholt; eine bereits laufende Erinnerung wird ohne Erledigt-/Snooze-Markierung geschlossen und später erneut angezeigt.
- Automatische Erkennung ist standardmäßig aktiviert und kann im Infobereich-Menü deaktiviert werden.
- Manuelle Aktivierung über Dashboard und Infobereich für Teams-/Zoom-Besprechungen und Bildschirmfreigaben, die Windows nicht zuverlässig als Präsentation meldet.
- Das manuelle Aktivieren gilt nur bis zum Beenden der Anwendung; es darf nicht versehentlich nach einem Neustart dauerhaft aktiv bleiben.

### Aktionen
- Teilnehmen-Schaltfläche nur anzeigen, wenn ein unterstützter Meeting-Link erkannt wurde.
- Meeting-Link nur nach bewusstem Klick öffnen.
- Snooze, bewusstes Schließen und Öffnen des Outlook-Termins anbieten.
- Keine Aktion allein durch versehentliches Drücken von Enter während des Tippens auslösen.

### Diagnose und Konfiguration
- Testalarm aus den Einstellungen.
- Diagnoseprotokoll ohne unnötige Kalender- oder Meeting-Inhalte.
- Verständlicher Status, wenn Outlook/Kalenderverbindung nicht verfügbar ist.
- Lautstärke, Alarmton, Wiederholung, Erinnerungsstufen und Fokusverhalten konfigurierbar.

## 4. Qualitätsanforderungen

- Stabiler Betrieb über einen normalen Arbeitstag.
- Niedrige CPU- und Speicherauslastung im Leerlauf.
- Keine dauerhafte Speicherung von OAuth-Tokens oder Kalenderdetails im Klartext.
- Bedienbar mit Tastatur und Maus.
- Unterstützung für mehrere Monitore und Windows-Anzeigeskalierung.
- Fehler dürfen nicht zum Verlust von bereits geplanten Erinnerungen führen.

## 5. Gewünschtes Eskalationsprofil (Startvorschlag)

Alle Werte müssen in den Einstellungen änderbar sein:

| Zeitpunkt | Vorgeschlagene Reaktion |
|---|---|
| 5 Minuten vorher | Kleine Vorwarnung |
| 1 Minute vorher | Großes Erinnerungsfenster |
| 30 Sekunden vorher | Wiederholter Alarmton |
| 10 Sekunden vorher | Deutlichere Alarmstufe |
| Zum Beginn | Countdown auf „Jetzt“ und Alarm fortsetzen |
| Nach Beginn | Überfällig anzeigen und in konfigurierbaren Abständen erneut erinnern |

## 6. Nicht-Ziele

- Keine UAC-/Secure-Desktop-Imitation.
- Kein Umgehen von Windows-Sicherheitsmechanismen oder Fokusregeln.
- Keine globale Sperre von Betriebssystem-Shortcuts, Secure Desktop, Strg+Alt+Entf, Task-Manager oder Anmelde-/Sicherheitsbildschirmen.
- Kein Versuch, andere Prozesse zu suspendieren, Eingabegeräte systemweit zu deaktivieren oder Hooks zur Unterdrückung von Notfall-Tastenkombinationen einzusetzen.
- Kein automatischer Beitritt zu Meetings.
- Kein Ersatz für Outlook-Kalender, E-Mail oder Teams.
- Keine heimliche Aufzeichnung von Bildschirm, Tastatureingaben oder Audio.

## 7. Offene Produktentscheidungen

- Soll der Mehrbildschirm-Unterbrechungsmodus standardmäßig aktiviert sein oder pro Terminprofil eingeschaltet werden?
- Wie lange darf ein Alarm ohne Reaktion wiederholt werden?
- Welche Aktion beendet eine Eskalation: Teilnehmen, Snooze oder explizites Bestätigen?
- Wie sollen überlappende Besprechungen priorisiert werden?
- Welche Ansagen und Töne sollen standardmäßig enthalten sein?
