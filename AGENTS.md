# Arbeitsregeln für KI- und Code-Assistenten

## Projektziel
Entwickle einen Windows-Terminassistenten, der wichtige Outlook-Besprechungen auffällig und zuverlässig signalisiert. Lies vor Änderungen zuerst `README.md`, `docs/PRODUCT_SPEC.md`, `docs/TECHNICAL_DESIGN.md` und `docs/ROADMAP.md`.

## Grundregeln
- Arbeite in kleinen, nachvollziehbaren Schritten.
- Behaupte keine Funktion als fertig, wenn sie nicht implementiert und getestet wurde.
- Aktualisiere Roadmap und technische Dokumentation, wenn sich Architektur oder Verhalten ändert.
- Keine Secrets, Tokens, Kalenderdaten oder Meeting-URLs committen.
- Keine externen KI-/Cloud-Aufrufe im MVP.
- Kein automatischer Meeting-Beitritt.
- Der optionale Mehrbildschirmmodus darf normale App-Interaktion nur durch eigene Vollbild-Overlays abdecken und abfangen. Immer einen sichtbaren Notausstieg und eine Notfall-Tastenkombination bereitstellen und testen.
- Niemals Strg+Alt+Entf, Windows-Sicherheitsfunktionen, Task-Manager, Secure Desktop oder Anmeldebildschirm blockieren oder nachahmen. Keine systemweiten Input-Blocker, Prozess-Suspensionen oder globalen Hooks zur Unterdrückung von Systemshortcuts implementieren.
- Keine UAC-Imitation, kein Zugriff auf den Secure Desktop und kein Umgehen von Windows-Sicherheitsgrenzen.

## Herkunft und Lizenz
- Das Projekt ist eine eigenständige Neuentwicklung, inspiriert von OutlookBetterReminders von Ben Spiller: https://github.com/ben-spiller/OutlookBetterReminders
- Keine Quelldateien aus dem Original übernehmen, ohne die MIT-Lizenzbedingungen und Copyright-Hinweise einzuhalten.
- Falls Originalcode übernommen wird, die Herkunft der betroffenen Dateien und die Lizenz im Repository klar dokumentieren.

## Qualität
- Tests für Zeitberechnung, Snooze, Wiederholungen, Zeitzonen und Sommerzeit ergänzen.
- COM-Aufrufe in einem dafür geeigneten STA-Kontext kapseln.
- UI, Kalenderzugriff, Alarmplanung und Windows-Fokuslogik getrennt halten.
- Fokuswechsel niemals als garantiert darstellen; Fallbacks und Windows-Grenzen berücksichtigen.
- Nutzeraktionen müssen eindeutig sein und dürfen nicht versehentlich durch Enter/Esc ausgelöst werden.
