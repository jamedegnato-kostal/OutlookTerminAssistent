# OutlookTerminAssistent

**Ein Windows-Terminassistent für Microsoft Outlook, der wichtige Besprechungen deutlich und zuverlässig in den Mittelpunkt rückt.**

> Status: Konzept- und Architekturphase. Noch kein installierbares Programm.

## Ziel

OutlookTerminAssistent soll verhindern, dass Besprechungen übersehen werden, weil eine gewöhnliche Outlook-Erinnerung im Hintergrund bleibt. Bei wichtigen Terminen soll die Anwendung aktiv Aufmerksamkeit anfordern: mit einem gut sichtbaren Erinnerungsfenster, Countdown, wiederholbarem Ton und einer direkten Aktion zum Beitreten.

Das Ziel ist eine **vom Benutzer konfigurierbare, deutliche Unterbrechung** – nicht bloß eine weitere unauffällige Windows-Benachrichtigung.

## Geplante Funktionen

- Kalendertermine aus dem klassischen Outlook-/Microsoft-365-Profil erkennen
- Mehrere frei konfigurierbare Erinnerungsstufen pro Termin
- Großes, zentriertes und stets oben liegendes Erinnerungsfenster
- Optionaler **Mehrbildschirm-Unterbrechungsmodus**: abgedunkelte Vollbild-Overlays auf allen Monitoren mit synchronisiertem Meeting-Alarm
- Fokusübernahme versuchen; wenn Windows sie verhindert, auf Taskleistenblinken und wiederholten Alarmton zurückfallen
- Sichtbarer Countdown bis zum Beginn und Anzeige überfälliger Termine
- Wiederholbarer Alarmton und optional Sprachansage
- Direkter Beitritt zu unterstützten Onlinebesprechungen nach ausdrücklichem Klick
- Snooze in Sekunden und Minuten
- Unterstützung mehrerer Monitore und verschiedener Windows-Skalierungen
- Diagnoseprotokoll, Testalarm und verständliche Statusanzeige
- Einstellungen für Arbeitszeiten, Ausnahmen und Eskalationsstufen

## Geplantes Verhalten eines Meeting-Alarms

1. Eine frühe Erinnerungsstufe kündigt den Termin an.
2. Kurz vor Beginn erscheint das große Erinnerungsfenster.
3. Die Anwendung fordert den Vordergrund an und startet den konfigurierten Alarm.
4. Falls Windows die Fokusübernahme blockiert, bleiben sichtbare und akustische Fallbacks aktiv.
5. Der Benutzer kann teilnehmen, snoozen oder die Erinnerung bewusst schließen.

## Technische und sicherheitsbezogene Grenzen

- Ein normales Windows-Programm kann den geschützten UAC-/Secure-Desktop nicht übernehmen. Diese Anwendung wird **keine UAC-Oberfläche imitieren und keine Windows-Sicherheitsgrenzen umgehen**.
- Der Mehrbildschirm-Modus kann jeden normalen Desktop-Monitor mit eigenen Topmost-Vollbildfenstern überdecken und Mausinteraktionen mit darunterliegenden Apps verhindern. Betriebssystem-Shortcuts, Secure Desktop, Anmeldebildschirm und bestimmte exklusive Vollbild-/geschützte Inhalte bleiben außerhalb der Kontrolle der Anwendung.
- Windows kann verhindern, dass ein Programm den Tastaturfokus stiehlt. Deshalb ist ein mehrstufiger Fallback zwingend.
- Die Anwendung tritt Besprechungen niemals ohne bewusste Benutzeraktion bei.
- Der Mehrbildschirm-Modus blockiert normale App-Interaktion nur durch eigene Fenster und bietet immer einen sichtbaren Notausstieg sowie eine konfigurierbare Notfall-Tastenkombination.
- Kalenderinhalte und Meeting-Links sind vertraulich. Zugriff, Speicherung und Protokollierung müssen minimal und transparent sein.
- Das klassische Outlook ist das primäre Ziel. Neues Outlook und Outlook im Browser sind nicht automatisch eingeschlossen.

## Entwicklungsprinzipien

- Kleine, überprüfbare Schritte statt eines großen Rewrite ohne Tests
- Klare Trennung zwischen Kalenderzugriff, Terminüberwachung, Alarm-Engine und Benutzeroberfläche
- Keine Zugangsdaten, Tokens oder persönlichen Kalenderinhalte in Git
- Jede Alarmregel erhält Tests, insbesondere für Zeitzonen, Sommerzeit und geänderte Termine
- Keine Behauptung „garantiert immer im Vordergrund“: Windows-Sicherheitsgrenzen müssen ehrlich dokumentiert werden

## Herkunft und Danksagung

Die Idee und der Funktionsumfang wurden durch **OutlookBetterReminders von Ben Spiller** inspiriert:

- Originalprojekt: https://github.com/ben-spiller/OutlookBetterReminders
- Autor des Originalprojekts: **Ben Spiller**
- Das Originalprojekt ist unter der MIT License veröffentlicht.

Dieses Repository ist eine eigenständige Neuentwicklung und kein Fork. Zum Start wurden keine Quelldateien aus dem Originalprojekt übernommen. Falls künftig Code daraus übernommen oder angepasst wird, müssen die MIT-Lizenzbedingungen und ursprünglichen Copyright-Hinweise für die übernommenen Teile erhalten bleiben.

## Projektstatus

Siehe [Roadmap](docs/ROADMAP.md), [Produktanforderungen](docs/PRODUCT_SPEC.md) und [technischen Entwurf](docs/TECHNICAL_DESIGN.md).
