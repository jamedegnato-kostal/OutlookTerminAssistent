# Arbeitsregeln für KI- und Code-Assistenten

## Projektziel
Entwickle den **Outlook Termin Assistent**, einen Windows-Terminassistenten, der wichtige Outlook-Besprechungen auffällig und zuverlässig signalisiert. Lies vor Änderungen zuerst `README.md`, `docs/PRODUCT_SPEC.md`, `docs/TECHNICAL_DESIGN.md` und `docs/ROADMAP.md`.

## Produktidentität und visuelle Gestaltung
- Der Produktname lautet **Outlook Termin Assistent**. Nicht „KOSTAL Edition“, „KOSTAL-Ausgabe“ oder ähnliche Editionsbezeichnungen verwenden.
- Das Projekt ist eine eigenständige Entwicklung von Jeff Amedegnato und für den vorgesehenen Einsatz bei KOSTAL gestaltet. Niemals eine offizielle KOSTAL-Veröffentlichung, Freigabe oder Unterstützung behaupten.
- Die in `docs/VISUAL_IDENTITY.md` dokumentierten Blau- und Grautöne müssen bei UI-Änderungen erhalten bleiben.
- Die KOSTAL-Wortmarke und das Logo nur im dokumentierten Einsatzkontext und mit klarer Eigentums-/Nicht-Affiliation-Kennzeichnung verwenden.

## Grundregeln
- Arbeite in kleinen, nachvollziehbaren Schritten.
- Behaupte keine Funktion als fertig, wenn sie nicht implementiert und getestet wurde.
- Aktualisiere Roadmap und technische Dokumentation, wenn sich Architektur oder Verhalten ändert.
- Keine Secrets, Tokens, Kalenderdaten oder Meeting-URLs committen.
- Keine externen KI-/Cloud-Aufrufe im MVP.
- Kein automatischer Meeting-Beitritt.
- Der optionale Mehrbildschirmmodus darf normale App-Interaktion nur durch eigene Vollbild-Overlays abdecken und abfangen. Immer einen sichtbaren Notausstieg und die Notfall-Tastenkombination **Strg + Shift + T** bereitstellen und testen.
- Den Notausstieg nicht entfernen oder übermäßig prominent machen; die kleine Textaktion im Alarmfenster bleibt sichtbar.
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
- Diagnoseprotokolle dürfen keine Betreffzeilen, Nachrichtentexte, Orte, Meeting-URLs oder Teilnehmerdaten enthalten.
- Nutzeraktionen müssen eindeutig sein und dürfen nicht versehentlich durch Enter/Esc ausgelöst werden.
