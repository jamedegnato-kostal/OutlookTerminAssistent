# Outlook Meeting Assistant v0.10.0

## Product identity
- Unified the product name across executable metadata, mutex, main window, tray menu and reminder overlay.
- Removed “KOSTAL Edition” as a product label; the application remains an independent development.
- Kept the agreed blue and gray palette unchanged.

## Reliability
- Persisted dismissed appointment instances and snooze times across application restarts.
- Bound snooze state to the corresponding appointment instance.
- Rebuilt active multi-monitor overlays when the display layout changes.
- Added local diagnostic logging for Outlook item and settings failures.
- Added tests for reminder timing and snooze behavior.

## Build and quality
- Added automated tests to the CI pipeline before publishing.
- Kept artifact names derived from the application version.
