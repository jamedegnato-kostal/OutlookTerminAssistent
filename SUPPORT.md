# Hilfe und Support

## Vor einer Fehlermeldung

1. Prüfe, ob du das **klassische Outlook für Windows** verwendest. Das neue Outlook und Outlook im Browser werden vom aktuellen Stand nicht unterstützt.
2. Warte, bis Outlook vollständig gestartet und das Profil geladen ist.
3. Starte Outlook und den Assistenten unter demselben Windows-Benutzer und mit derselben Berechtigungsstufe.
4. Prüfe zuerst den **Testalarm**. So lässt sich die Anzeige unabhängig vom Kalenderzugriff testen.
5. Wähle anschließend **Jetzt aktualisieren**, um die Kalenderverbindung zu prüfen.

## Diagnoseprotokoll

Die Anwendung schreibt technische Fehlerdaten lokal nach:

`%LOCALAPPDATA%\OutlookTerminAssistent\logs\application.log`

Das Protokoll enthält Zeitstempel, Fehlerkategorien, Exception-Typen und HRESULT-Werte. Kalenderbetreff, Ort, Beschreibungstext und Meeting-Links werden nicht protokolliert. Eine rotierte vorherige Datei kann als `application.log.1` vorliegen.

## Angaben für eine hilfreiche Fehlerbeschreibung

- App-Version und Windows-Version
- Klassisches Outlook oder neues Outlook
- Reproduzierbare Schritte
- Erwartetes und tatsächliches Verhalten
- Vollständiger Fehlertyp, Meldung und HRESULT, falls angezeigt
- Relevante Zeilen aus dem lokalen Diagnoseprotokoll

Bitte vor dem Teilen alle persönlichen und vertraulichen Informationen entfernen. Keine Kalenderexporte, Teilnehmerlisten, Meeting-Links, E-Mail-Adressen, Tokens oder Zugangsdaten anhängen.

## Fehler melden und Funktionen vorschlagen

Nutze nach Möglichkeit die passenden Vorlagen unter **Issues**: „Fehler melden“ oder „Funktionswunsch“. Das Repository ist öffentlich; erstelle bei Bedarf ein Issue mit einer reproduzierbaren Fehlerbeschreibung und ohne vertrauliche Kalenderdaten.

Weitere Informationen stehen im [README](README.md) und in der [Projektdokumentation](docs/).
