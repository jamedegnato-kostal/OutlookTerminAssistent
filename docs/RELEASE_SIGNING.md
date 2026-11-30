# Authenticode-Signatur für Windows

## Signatur in v0.8.0

Beide Windows-EXEs werden im GitHub-Actions-Build signiert. Wenn keine extern bereitgestellte PFX-Datei in den Repository-Secrets hinterlegt ist, erzeugt der CI-Runner ein temporäres selbstsigniertes Code-Signing-Zertifikat mit dem Subjekt:

`CN=Jeff Amedegnato`

Die EXEs werden mit SHA-256 signiert. Beim selbstsignierten Fallback wird kein vertrauenswürdiger Zeitstempel angefügt; bei einem über die Repository-Secrets bereitgestellten PFX-Zertifikat verwendet der Build den DigiCert-RFC-3161-Zeitstempel. Der Build installiert das Zertifikat nur vorübergehend in den Zertifikatsspeicher des Wegwerf-CI-Runners, damit SignTool die Signatur prüfen kann. Danach werden Zertifikat und privater Schlüssel vom Runner entfernt. Der private Schlüssel wird weder in das Repository geschrieben noch als Build-Artefakt hochgeladen.

**Wichtig:** „Jeff Amedegnato“ ist bei diesem selbstsignierten Zertifikat ein selbst gewählter Zertifikatsname. Eine öffentliche Zertifizierungsstelle bestätigt damit keine Identität. Auf einem Windows-PC, der dieses Zertifikat nicht selbst als vertrauenswürdig installiert hat, können weiterhin „Unbekannter Herausgeber“ und eine SmartScreen-Warnung erscheinen. Das ist bei einem selbstsignierten Zertifikat erwartetes Verhalten.

Das Zertifikat wird pro CI-Lauf neu erzeugt. Dadurch hat jeder Build einen neuen Fingerabdruck; die gleichbleibende Subjektbezeichnung allein schafft keine dauerhaft vertrauenswürdige Herausgeberidentität.

## Ein eigenes Zertifikat einer Zertifizierungsstelle verwenden

Ein öffentlich vertrauenswürdiges Code-Signing-Zertifikat kann den temporären selbstsignierten Fallback ersetzen. Dafür ein exportierbares PFX-Zertifikat verwenden und in GitHub unter **Settings → Secrets and variables → Actions** zwei Repository-Secrets eintragen:

- `WINDOWS_SIGNING_CERTIFICATE_BASE64`: Base64-Inhalt der PFX-Datei.
- `WINDOWS_SIGNING_CERTIFICATE_PASSWORD`: Kennwort der PFX-Datei.

Base64 lokal mit PowerShell erzeugen:

```powershell
[Convert]::ToBase64String([IO.File]::ReadAllBytes("C:\Zertifikate\codesigning.pfx"))
```

Der Workflow verwendet dieses Zertifikat, signiert beide EXEs und prüft die Signatur mit `signtool verify /pa /v`. Zertifikat und Kennwort niemals in das Git-Repository oder in den Chat hochladen.

## SignTool-Parameter

Die Pipeline verwendet SHA-256 für Datei- und Zeitstempeldigest sowie den DigiCert-RFC-3161-Endpunkt:

`http://timestamp.digicert.com`

Ein Zeitstempel allein stellt keine Herausgeberidentität her und ersetzt kein Code-Signing-Zertifikat. Für manuelles Signieren mit einem bereits im Windows-Zertifikatsspeicher vorhandenen Zertifikat:

```powershell
signtool sign /a /fd SHA256 /tr http://timestamp.digicert.com /td SHA256 "C:\Pfad\OutlookTerminAssistent.exe"
signtool verify /pa /v "C:\Pfad\OutlookTerminAssistent.exe"
```

## SmartScreen und Herausgeberanzeige

Ein selbstsigniertes Zertifikat wird von Windows nicht standardmäßig als vertrauenswürdig eingestuft. SmartScreen kann deshalb weiterhin warnen oder die Ausführung blockieren, bis der Benutzer die Datei bewusst freigibt oder das Zertifikat auf dem Gerät selbst als vertrauenswürdig installiert wird. Ein selbstsignierter Zertifikatsname ist keine durch eine Zertifizierungsstelle bestätigte Identität.

Für eine bestätigte Herausgeberidentität ist ein öffentlich vertrauenswürdiges Code-Signing-Zertifikat erforderlich. SmartScreen-Reputation kann auch bei gültiger Signatur weiterhin eine Rolle spielen.

Weiterführende Microsoft-Dokumentation:

- [Selbstsignierte Zertifikate mit PowerShell](https://learn.microsoft.com/de-de/powershell/module/microsoft.powershell.core/about/about_signing?view=powershell-7.6)
- [Code-Signing-Optionen für Windows-Apps](https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/code-signing-options)
- [New-SelfSignedCertificate](https://learn.microsoft.com/de-de/powershell/module/pki/new-selfsignedcertificate?view=windowsserver2025-ps)
- [SignTool und Signaturbefehle](https://learn.microsoft.com/en-us/windows/win32/seccrypto/using-signtool-to-sign-a-file)
