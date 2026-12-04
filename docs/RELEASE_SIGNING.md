# Authenticode signing for Windows

## Current signing process

Both Windows x64 EXEs are signed with SHA-256 during the GitHub Actions build and then verified with SignTool. If no externally provided PFX certificate is configured in the repository secrets, the CI runner creates a temporary self-signed code-signing certificate with the subject:

`CN=Jeff Amedegnato`

The self-signed fallback does not include a trusted timestamp. When a PFX certificate is provided through repository secrets, the build uses the DigiCert RFC 3161 timestamp service. The certificate is installed temporarily on the disposable CI runner so SignTool can verify the signature. The certificate and private key are removed from the runner afterwards. The private key is never written to the repository or uploaded as a build artifact.

**Important:** “Jeff Amedegnato” is a self-selected certificate name in this self-signed certificate. No public certificate authority has verified that identity. On a Windows PC that does not independently trust this certificate, “Unknown Publisher” and a SmartScreen warning may still appear. This is expected for a self-signed certificate.

A new certificate is generated for each CI run. Each build therefore has a new fingerprint; the unchanged subject name alone does not establish a permanently trusted publisher identity.

## Use your own certificate from a certificate authority

A publicly trusted code-signing certificate can replace the temporary self-signed fallback. Use an exportable PFX certificate and add two repository secrets under GitHub **Settings → Secrets and variables → Actions**:

- `WINDOWS_SIGNING_CERTIFICATE_BASE64`: Base64 content of the PFX file.
- `WINDOWS_SIGNING_CERTIFICATE_PASSWORD`: PFX password.

Create the Base64 value locally with PowerShell:

```powershell
[Convert]::ToBase64String([IO.File]::ReadAllBytes("C:\Certificates\codesigning.pfx"))
```

The workflow uses this certificate, signs both EXEs and verifies each signature with `signtool verify /pa /v`. Never upload the certificate or password to the Git repository or chat.

## SignTool parameters

The pipeline uses SHA-256 for file and timestamp digests and the DigiCert RFC 3161 endpoint:

`http://timestamp.digicert.com`

A timestamp alone does not establish publisher identity and does not replace a code-signing certificate. To sign manually with a certificate already installed in the Windows certificate store:

```powershell
signtool sign /a /fd SHA256 /tr http://timestamp.digicert.com /td SHA256 "C:\Path\OutlookTerminAssistent.exe"
signtool verify /pa /v "C:\Path\OutlookTerminAssistent.exe"
```

## SmartScreen and publisher display

Windows does not trust a self-signed certificate by default. SmartScreen may therefore continue to show a warning or block execution until the user deliberately allows the file or independently installs the certificate as trusted on the device. A self-signed certificate name is not an identity verified by a certificate authority.

A publicly trusted code-signing certificate is required for a verified publisher identity. SmartScreen reputation may still matter even when the file has a valid signature.

Further Microsoft documentation:

- [Self-signed certificates with PowerShell](https://learn.microsoft.com/en-us/powershell/module/microsoft.powershell.core/about/about_signing)
- [Code-signing options for Windows apps](https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/code-signing-options)
- [New-SelfSignedCertificate](https://learn.microsoft.com/en-us/powershell/module/pki/new-selfsignedcertificate)
- [SignTool and signing commands](https://learn.microsoft.com/en-us/windows/win32/seccrypto/using-signtool-to-sign-a-file)
