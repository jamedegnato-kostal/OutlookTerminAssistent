# Technischer Entwurf

## Leitidee

Die Anwendung soll als eigenständiger Windows-Prozess konzipiert werden. Damit kann sie unabhängig vom Outlook-Fenster laufen und ihre Erinnerungsoberfläche getrennt vom Outlook-Hauptfenster verwalten.

Eine direkte Outlook-Add-in-Oberfläche kann später ergänzt werden, ist aber nicht automatisch die beste Grundlage für eine zuverlässige, anwendungsübergreifende Alarmoberfläche.

## Vorgeschlagene Komponenten

### 1. Calendar Integration
Verantwortlich für das Lesen von Terminen und Änderungen aus dem Outlook-/Microsoft-365-Kalender.

Zu prüfen:
- Outlook Object Model / COM für das klassische Outlook-Profil
- Microsoft Graph für Microsoft-365-Kalender und moderne Authentifizierung
- Einschränkungen durch Unternehmensrichtlinien, MFA und lokale Outlook-Profile

Die Entscheidung wird erst nach einem kleinen technischen Prototyp getroffen.

### 2. Meeting Monitor
- Normalisiert Kalendereinträge in ein internes Terminmodell.
- Erkennt neue, geänderte, abgesagte und gelöschte Termine.
- Behandelt Wiederholungsserien und Zeitzonen.
- Verhindert doppelte Alarme.

### 3. Alarm Engine
- Berechnet die geplanten Erinnerungsstufen.
- Verwaltet Snooze und Überfälligkeit.
- Liefert Ereignisse an die Benutzeroberfläche.
- Bleibt unabhängig vom Rendering der Fenster.

### 4. Focus Manager
- Zeigt das Erinnerungsfenster als Topmost.
- Fordert Vordergrundaktivierung an, soweit Windows dies gestattet.
- Erkennt, ob die App den Vordergrund erhalten hat.
- Aktiviert bei Bedarf Fallbacks: Taskleistenblinken, Ton, erneute Aktivierungsversuche.
- Darf keine Windows-Sicherheitsgrenzen umgehen.

### 5. Reminder UI
- Meeting-Titel, Startzeit und Countdown.
- Großflächige Teilnahme- und Snooze-Aktionen.
- Überfällig-Zustand.
- Skalierung und Monitorwahl.
- Keine versehentlichen Aktionen durch Standard-Tastaturverhalten.

### 6. Settings and Diagnostics
- Konfiguration für Erinnerungsstufen und Töne.
- Testalarm.
- Diagnoseprotokoll mit Datenminimierung.
- Keine Meeting-URLs oder sensiblen Inhalte standardmäßig protokollieren.

## Technologieentscheidung: noch offen

Vor dem ersten produktiven Code ist ein kurzer Architektur-Prototyp erforderlich. Er soll mindestens Folgendes vergleichen:

| Option | Vorteile | Risiken / offene Fragen |
|---|---|---|
| C# / .NET Desktop (z. B. WPF) + Outlook COM | Direkter Zugriff auf klassisches Outlook-Profil; Windows-native Fenstersteuerung | Outlook-Prozess/COM-Lebenszyklus; Outlook muss verfügbar sein |
| C# / .NET Desktop + Microsoft Graph | Microsoft-365-Kalenderzugriff unabhängig vom Outlook-Fenster | OAuth, Berechtigungen, Admin-Consent und Unternehmensrichtlinien |
| Eigenständige App mit beiden Providern | Flexibler Betrieb für unterschiedliche Profile | Mehr Implementierungs- und Testaufwand |

Die konkrete .NET-Version und das UI-Framework werden nach Prüfung der aktuellen Support-Lage und einem lauffähigen POC festgelegt.

## Windows-Fokus: realistische Erwartungen

Ein normales Desktop-Fenster kann:
- Topmost gesetzt werden,
- Vordergrundaktivierung anfordern,
- regelmäßig erneut versuchen, aktiviert zu werden,
- über die Taskleiste Aufmerksamkeit anfordern,
- akustische und visuelle Fallbacks auslösen.

Windows kann eine erzwungene Fokusübernahme blockieren. Der UAC Secure Desktop ist ein geschützter Sicherheitsbereich und kein zulässiges Ziel für die Anwendung. Es wird keine UAC-Imitation und kein Umgehen dieser Schutzmechanismen implementiert.

## Sicherheit und Datenschutz

- OAuth-Tokens nur über geeignete Windows-/Microsoft-Token-Speicher verwalten.
- So wenige Kalenderberechtigungen wie möglich anfordern.
- Meeting-Links nur für die Teilnahmefunktion aus dem Termin verwenden.
- Keine Tokens, Einladungsinhalte oder Meeting-URLs in Logs oder Git speichern.
- Externe KI- oder Cloud-Dienste sind nicht Teil des MVP.

## Teststrategie

- Unit-Tests für Vorwarnzeiten, Snooze und Terminänderungen.
- Tests für Sommerzeitwechsel, Zeitzonen und ganztägige Termine.
- Integrationstests mit klassischem Outlook.
- Manuelle Fokus-Tests mit Vollbild, mehreren Monitoren, hoher DPI und minimiertem Fenster.
- Tests nach Standby, Netzwerkverlust und Outlook-Neustart.
