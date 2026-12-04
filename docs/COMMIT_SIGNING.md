# Git-Commits signieren

Die Git-Commit-Signatur ist unabhängig von der Authenticode-Signatur der veröffentlichten Windows-EXE-Dateien. Die EXE-Signierung wird in [RELEASE_SIGNING.md](RELEASE_SIGNING.md) beschrieben; dieses Dokument behandelt ausschließlich Git-Commits.

Für neue Commits in diesem Projekt ist eine kryptografische Commit-Signatur vorgesehen. GitHub zeigt eine korrekt hinterlegte und verifizierte Signatur am Commit als **Verified** an.

## Empfohlener Weg unter Windows: SSH-Signatur

Voraussetzungen: aktuelles Git for Windows mit Git 2.34 oder neuer und ein GitHub-Konto mit Zugriff auf dieses Repository.

1. Prüfe die installierte Git-Version:

   ```powershell
   git --version
   ```

2. Erzeuge einen dedizierten SSH-Schlüssel für Commit-Signaturen. Eine Passphrase wird empfohlen:

   ```powershell
   New-Item -ItemType Directory -Force "$env:USERPROFILE\.ssh" | Out-Null
   ssh-keygen -t ed25519 -C "Git commit signing" -f "$env:USERPROFILE\.ssh\id_ed25519_signing"
   ```

3. Zeige ausschließlich den öffentlichen Schlüssel an:

   ```powershell
   Get-Content "$env:USERPROFILE\.ssh\id_ed25519_signing.pub"
   ```

4. Füge den vollständigen öffentlichen Schlüssel in GitHub unter **Settings → SSH and GPG keys → New SSH key** hinzu. Wähle als Key type **Signing Key**. Der private Schlüssel ohne die Endung .pub bleibt ausschließlich auf deinem PC.

5. Konfiguriere Git:

   ```powershell
   git config --global gpg.format ssh
   git config --global user.signingkey "$env:USERPROFILE\.ssh\id_ed25519_signing.pub"
   git config --global commit.gpgsign true
   ```

6. Setze Name und E-Mail auf deine GitHub-Commit-Identität. Verwende eine E-Mail-Adresse, die in GitHub hinterlegt und verifiziert ist. Bei aktivierter E-Mail-Privatsphäre kann die von GitHub angezeigte noreply-Adresse verwendet werden:

   ```powershell
   git config --global user.name "DEIN GITHUB NAME"
   git config --global user.email "DEINE VERIFIZIERTE GITHUB-EMAIL"
   ```

7. Prüfe die aktive Konfiguration:

   ```powershell
   git config --show-origin --get-regexp "^(user\.(name|email|signingkey)|gpg\.format|commit\.gpgsign)$"
   ```

## Commit erstellen und prüfen

Erstelle einen neuen Commit ausdrücklich signiert:

```powershell
git add .
git commit -S -m "Improve repository maintenance"
git log --show-signature -1
```

Nach dem Push sollte GitHub den Commit mit **Verified** markieren. Prüfe dies in der Commit-Ansicht und im Pull Request, bevor der PR zur Übernahme bereitgestellt wird.

Eine Signatur kann nicht nachträglich zu einem bereits bestehenden Commit hinzugefügt werden, ohne einen neuen Commit mit neuer SHA zu erstellen. Bestehende unsignierte Commits müssen daher auf einem neuen Branch erneut signiert erstellt werden. Keine bestehende Review-Historie durch Force-Push umschreiben.

## Sicherheit

- Niemals den privaten Schlüssel (id_ed25519_signing) oder eine Passphrase committen oder weitergeben.
- Nur den öffentlichen Schlüssel (.pub) bei GitHub hinterlegen.
- Schlüsseldateien und Passphrasen nicht in Issues, Pull Requests, Screenshots oder Logs veröffentlichen.
- Ein grünes **Verified**-Label bestätigt die Prüfung der Commit-Signatur durch GitHub; es bestätigt nicht die fachliche Korrektheit des Codes.

## Offizielle Anleitung

- [GitHub: Signieren von Commits](https://docs.github.com/de/authentication/managing-commit-signature-verification/signing-commits)
- [GitHub: Git über den SSH-Signaturschlüssel informieren](https://docs.github.com/de/authentication/managing-commit-signature-verification/telling-git-about-your-signing-key?platform=windows)
- [GitHub: SSH-Schlüssel zum Konto hinzufügen](https://docs.github.com/de/authentication/connecting-to-github-with-ssh/adding-a-new-ssh-key-to-your-github-account)
