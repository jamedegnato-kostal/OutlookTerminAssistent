# Authenticode-Signatur für Windows

## Was die Signatur bewirkt

Eine gültige, öffentlich vertrauenswürdige Authenticode-Codesignatur sorgt dafür, dass Windows den bestätigten Herausgeber der EXE anzeigen kann und Änderungen an der Datei erkannt werden. Das Signieren entfernt nicht automatisch jede SmartScreen-Warnung: Microsoft bewertet zusätzlich die Reputation des Herausgebers und des konkreten Datei-Hashes. Neue Releases können deshalb trotz gültiger Signatur zunächst weiterhin eine SmartScreen-Warnung zeigen.

Ein Zeitstempel allein stellt keinen Herausgeber fest und ersetzt kein Codesignatur-Zertifikat. `signtool /a` wählt nur ein bereits installiertes, geeignetes Zertifikat aus dem Zertifikatsspeicher aus; es beschafft kein Zertifikat.

## Manuelles Signieren auf Windows

Benötigt wird ein gültiges, öffentlich vertrauenswürdiges Code-Signing-Zertifikat (beispielsweise von DigiCert oder einer anderen anerkannten Zertifizierungsstelle) mit privatem Schlüssel. Auf einem Rechner, auf dem das Zertifikat im Zertifikatsspeicher verfügbar ist, lautet der DigiCert-RFC-3161-Zeitstempel-Endpunkt:

`http://timestamp.digicert.com`

Beispiel mit einem Zertifikat im Windows-Zertifikatsspeicher:

```powershell
signtool sign /a /fd SHA256 /tr http://timestamp.digicert.com /td SHA256 "C:\Pfad\OutlookTerminAssistent.exe"
signtool verify /pa /v "C:\Pfad\OutlookTerminAssistent.exe"
```

Der Zeitstempel-Endpunkt ist **nicht** `http://digicert.com`, sondern `http://timestamp.digicert.com`.

## Signieren in GitHub Actions

Der Build-Workflow unterstützt optional ein exportierbares PFX-Zertifikat. Das Zertifikat und sein Kennwort dürfen niemals in das Git-Repository oder in den Chat hochgeladen werden.

1. In GitHub das private Repository öffnen: **Settings → Secrets and variables → Actions**.
2. Zwei Repository-Secrets anlegen:
   - `WINDOWS_SIGNING_CERTIFICATE_BASE64`: Inhalt der PFX-Datei Base64-kodiert.
   - `WINDOWS_SIGNING_CERTIFICATE_PASSWORD`: Kennwort der PFX-Datei.
3. Den Build erneut ausführen. Die Pipeline importiert die PFX-Datei temporär in den SignTool-Aufruf, signiert mit SHA-256 und versieht die Signatur mit dem DigiCert-Zeitstempel. Danach wird die Signatur mit `signtool verify /pa /v` geprüft; die temporäre PFX-Datei wird entfernt.

Base64 für das PFX kann lokal in PowerShell erzeugt werden:

```powershell
[Convert]::ToBase64String([IO.File]::ReadAllBytes("C:\Zertifikate\codesigning.pfx"))
```

Das PFX-Kennwort als separates Secret speichern. Ist kein Zertifikat-Secret hinterlegt, wird der Build bewusst unsigniert erstellt und als solcher gekennzeichnet.

Nicht exportierbare Hardware-Token- oder HSM-Zertifikate benötigen einen dazu passenden Remote-/Cloud-Signing-Prozess; der oben beschriebene PFX-Weg funktioniert damit nicht ohne Weiteres. Bei einem Firmenzertifikat sollte die Freigabe und sichere Verwahrung mit der IT abgestimmt werden.

## SmartScreen

Eine gültige Signatur ändert den angezeigten Herausgeber von „Unbekannter Herausgeber“ auf den im Zertifikat bestätigten Namen. Sie garantiert nicht, dass SmartScreen bei einem neuen oder wenig verbreiteten Build keine Warnung zeigt. Selbst EV-Zertifikate umgehen die SmartScreen-Reputationsprüfung nicht mehr automatisch.

Weiterführende Microsoft-Dokumentation:

- [SignTool und Signaturbefehle](https://learn.microsoft.com/en-us/windows/win32/seccrypto/using-signtool-to-sign-a-file)
- [SmartScreen-Reputation für Windows-Apps](https://learn.microsoft.com/de-de/windows/apps/package-and-deploy/smartscreen-reputation)
