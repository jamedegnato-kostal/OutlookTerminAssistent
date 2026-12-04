# Mitwirken

## Entwicklungsablauf

1. `README.md`, `docs/PRODUCT_SPEC.md` und `docs/TECHNICAL_DESIGN.md` lesen.
2. Die Änderung auf einen klar abgegrenzten Zweck beschränken.
3. Bestehende Architektur und Projektmuster wiederverwenden.
4. Regressionstests für geändertes Verhalten ergänzen.
5. README, Roadmap, Changelog und technische Dokumentation bei Bedarf aktualisieren.
6. Prüfen, dass keine Secrets, Kalenderdaten, Teilnehmernamen oder Meeting-URLs enthalten sind.

## Definition of Done

- Die Änderung ist implementiert und auf den erforderlichen Umfang begrenzt.
- `dotnet restore`, `dotnet build -c Release` und die relevanten Tests laufen erfolgreich.
- Fehlerpfade und Ressourcenfreigabe sind berücksichtigt.
- Dokumentation und Changelog beschreiben den tatsächlichen Stand.
- Windows-Sicherheitsgrenzen und der sichtbare Notausstieg bleiben erhalten.
- Es wurden keine vertraulichen Daten oder Schlüssel hinzugefügt.

## Commit- und Pull-Request-Regeln

- Jeder Projekt-Commit wird signiert: `git commit -S -m "English commit title"`.
- Commit-Titel werden auf Englisch formuliert; Projektdokumentation und Benutzertexte bleiben auf Deutsch.
- Ein Commit enthält eine zusammenhängende Änderung. Keine großen, unverbundenen Sammel-Commits.
- Für jeden Pull Request wird `.github/PULL_REQUEST_TEMPLATE.md` verwendet.
- Keine Force-Pushes auf `main` oder auf bestehende Review-Branches.
- Vor der Übernahme prüfen, dass GitHub den Commit als **Verified** anzeigt.

Die Einrichtung des Signaturschlüssels ist unter [Git-Commit-Signierung](docs/COMMIT_SIGNING.md) beschrieben.
