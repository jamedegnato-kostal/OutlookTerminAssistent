# Sign Git commits

Git commit signing is independent of the Authenticode signature applied to published Windows EXE files. Executable signing is described in [RELEASE_SIGNING.md](RELEASE_SIGNING.md); this document covers Git commits only.

New commits in this project should carry a cryptographic signature. GitHub displays a correctly configured and verified signature as **Verified** on the commit.

## Recommended on Windows: SSH signing

Requirements: current Git for Windows with Git 2.34 or newer and a GitHub account with access to this repository.

1. Check the installed Git version:

   ```powershell
   git --version
   ```

2. Generate a dedicated SSH key for commit signing. A passphrase is recommended:

   ```powershell
   New-Item -ItemType Directory -Force "$env:USERPROFILE\.ssh" | Out-Null
   ssh-keygen -t ed25519 -C "Git commit signing" -f "$env:USERPROFILE\.ssh\id_ed25519_signing"
   ```

3. Display only the public key:

   ```powershell
   Get-Content "$env:USERPROFILE\.ssh\id_ed25519_signing.pub"
   ```

4. Add the complete public key to GitHub under **Settings → SSH and GPG keys → New SSH key**. Select **Signing Key** as the key type. The private key without the .pub suffix must remain on your PC only.

5. Configure Git:

   ```powershell
   git config --global gpg.format ssh
   git config --global user.signingkey "$env:USERPROFILE\.ssh\id_ed25519_signing.pub"
   git config --global commit.gpgsign true
   ```

6. Set your name and email to match your GitHub commit identity. Use an email address that is registered and verified on GitHub. If email privacy is enabled, you can use the noreply address displayed by GitHub:

   ```powershell
   git config --global user.name "YOUR GITHUB NAME"
   git config --global user.email "YOUR VERIFIED GITHUB EMAIL"
   ```

7. Verify the active configuration:

   ```powershell
   git config --show-origin --get-regexp "^(user\.(name|email|signingkey)|gpg\.format|commit\.gpgsign)$"
   ```

## Create and verify a commit

Create a new, explicitly signed commit:

```powershell
git add .
git commit -S -m "Improve repository maintenance"
git log --show-signature -1
```

After pushing, GitHub should mark the commit as **Verified**. Check the commit view and pull request before making the PR ready for merge.

A signature cannot be retroactively added to an existing commit without creating a new commit with a new SHA. Existing unsigned commits therefore need to be recreated as signed commits on a new branch. Do not rewrite an existing review history with a force push.

## Security

- Never commit or share the private key (id_ed25519_signing) or its passphrase.
- Register only the public key (.pub) with GitHub.
- Do not publish key files or passphrases in issues, pull requests, screenshots or logs.
- A green **Verified** label confirms GitHub's verification of the commit signature; it does not confirm that the code is technically correct.

## Official guidance

- [GitHub: Signing commits](https://docs.github.com/en/authentication/managing-commit-signature-verification/signing-commits)
- [GitHub: Telling Git about your SSH signing key](https://docs.github.com/en/authentication/managing-commit-signature-verification/telling-git-about-your-signing-key?platform=windows)
- [GitHub: Adding an SSH key to your account](https://docs.github.com/en/authentication/connecting-to-github-with-ssh/adding-a-new-ssh-key-to-your-github-account)
