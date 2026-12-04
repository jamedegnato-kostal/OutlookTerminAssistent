# Outlook Termin Assistent – Rust migration

<p align="center">
  <img src="docs/repository-banner.svg" alt="Outlook Termin Assistent" width="100%" />
</p>

**Eigenständige Entwicklung von Jeff Amedegnato.** Dieser Branch enthält die begonnene native Rust-Neuentwicklung des Outlook Termin Assistenten für Windows 10/11 x64 und klassisches Microsoft Outlook.

> **Experimenteller Entwicklungsstand:** Dies ist kein Release und noch kein vollständiger Ersatz der C#-Version. Die vorhandene C#-Implementierung bleibt vorerst als Verhaltensreferenz im Repository. Die Rust-Anwendung ist noch nicht für den täglichen Einsatz freigegeben. Die Alarm-Overlays, Tray-Ereignisse, COM-Anbindung und Autostart-Funktion müssen auf einem echten Windows-PC mit klassischem Outlook geprüft werden.

## Stand der Migration

| Bereich | Status |
|---|---|
| Rust-Crate und Windows-Oberfläche | Implementiert |
| KOSTAL-Blau-/Graupalette | Implementiert |
| Outlook-COM-Zugriff über dedizierten STA-Thread | Erste Integration; Live-Test offen |
| Standardkalender, nächster Termin und 15-Sekunden-Polling | Implementiert; Serien-/Änderungsfälle offen |
| Reminder-/Snooze-Berechnung | Implementiert und Unit-getestet |
| Teams-/Zoom-/Webex-Linkvalidierung | Implementiert und Unit-getestet |
| Lokale Einstellungen und Diagnoseprotokoll | Implementiert |
| Mehrmonitor-Overlays und Dimmer | Implementiert; physischer Mehrmonitor-Test offen |
| Tray- und Hintergrundmodus inkl. Kontextmenü | Implementiert; Windows-Laufzeittest offen |
| Windows-Autostart und Ein-Instanz-Sperre | Implementiert; Windows-Test offen |
| Globaler Notausstieg Ctrl + Shift + T (nur während Alarm aktiv) | Implementiert; Windows-Test offen |
| Vollständige Outlook-Serien-/Änderungsbehandlung | Offen |
| Signierung und Veröffentlichung | Nicht begonnen |

## Technik

- Rust 2021 mit stabiler Toolchain
- eframe / egui für die native Windows-Oberfläche
- `windows` und `wincom` für Windows-COM und Outlook Automation
- Separater, langlebiger STA-Thread für alle Outlook-COM-Aufrufe
- `serde_json` für lokale Einstellungen
- Native Windows-Tray-Integration, Systemwarnton und globaler Alarm-Notausstieg
- Klassisches Outlook für Windows; neues Outlook und Outlook im Browser werden nicht unterstützt

Die Anwendung startet Outlook nicht selbst und erstellt kein neues MAPI-Profil. Der Zugriff erfolgt über die aktive `Outlook.Application`-COM-Instanz.

## Build und Tests

Voraussetzungen: Windows 10/11 x64, Rust stable und klassisches Outlook für einen echten COM-Laufzeittest.

```powershell
cargo fmt --all -- --check
cargo test --all-targets
cargo clippy --all-targets -- -D warnings
cargo build --release --target x86_64-pc-windows-msvc
```

Der Windows-CI-Workflow prüft Formatierung, Tests, Clippy und den Windows-x64-Build und stellt die unsignierte EXE als GitHub-Actions-Artefakt für 14 Tage bereit. Ein erfolgreicher CI-Lauf belegt keinen erfolgreichen Live-Zugriff auf ein individuelles Outlook-Profil oder das Verhalten der Overlays auf realen Mehrmonitor-Systemen. Der Build ist nicht signiert; es wird kein GitHub-Release erstellt.

## Migration

Die geplanten Phasen und Funktionslücken sind in [docs/RUST_MIGRATION.md](docs/RUST_MIGRATION.md) dokumentiert. Die C#-Quellen unter `src/` und `tests/` bleiben erhalten, bis die Rust-Version Funktionsgleichstand erreicht und auf echter Windows-Hardware geprüft wurde.

## Sicherheit und Datenschutz

- Meeting-Links werden nur nach explizitem Benutzerklick geöffnet.
- Keine automatische Meeting-Teilnahme.
- Keine Kalenderbetreffzeilen, Orte, Inhalte oder URLs im Diagnoseprotokoll.
- Keine Nachbildung oder Umgehung von UAC oder Windows Secure Desktop.
- Keine globalen Low-Level-Tastatur- oder Maushooks.

Die KOSTAL-Farbwerte werden für den vorgesehenen Einsatzkontext verwendet. Dieses Repository ist eine eigenständige Entwicklung und keine offizielle KOSTAL-Softwareveröffentlichung oder -Freigabe.
