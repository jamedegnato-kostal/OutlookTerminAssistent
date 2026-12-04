# Sicherheitsrichtlinie

## Unterstützte Version

Sicherheitskorrekturen beziehen sich auf die aktuelle veröffentlichte Version und den Entwicklungsstand auf `main`. Bitte gib die betroffene App-Version und – soweit bekannt – den verwendeten Commit oder Release-Tag an.

## Sicherheitsprobleme melden

Dieses Repository ist öffentlich. Bitte veröffentliche keine ausnutzbaren Schwachstellen, Exploit-Schritte oder vertraulichen technischen Details als normales Issue oder in einer öffentlichen Diskussion.

Falls GitHub auf der Registerkarte **Security** die Funktion **Report a vulnerability** anbietet, nutze diesen vertraulichen Meldeweg. Falls diese Funktion nicht verfügbar ist, kontaktiere den Repository-Inhaber über sein [GitHub-Profil](https://github.com/jamedegnato-kostal) und frage nach einem geeigneten privaten Übermittlungsweg. Ein vertraulicher Meldekanal wird hier nicht zugesichert, solange er nicht in GitHub ausdrücklich aktiviert ist.

Bitte übermittle nur die zur Prüfung notwendigen Informationen. Sende keine echten Kalenderdaten, Teilnehmerlisten, E-Mail-Adressen, Zugangsdaten, Tokens oder vertraulichen Meeting-Links. Verwende für Beispiele ausschließlich synthetische Daten.

## Sicherheitsgrenzen

Der Assistent verwendet das COM-Objektmodell des klassischen Outlooks und normale Desktop-Overlays. Er darf keine Windows-Sicherheitsfunktionen, den Secure Desktop, UAC, Strg+Alt+Entf oder systemweite Schutzmechanismen umgehen. Bitte melde insbesondere unerwartete Eingriffe in Tastatur-, Fokus- oder Fensterverhalten.

Bei vermuteten Datenabflüssen oder kompromittierten Zugangsdaten widerrufe betroffene Schlüssel bzw. Tokens umgehend über den jeweiligen Anbieter. Füge Geheimnisse nicht zur Fehlersuche in Issues, Pull Requests oder Logs ein.
