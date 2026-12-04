# Security policy

## Supported versions

Security fixes apply to the latest published version and the current development state on `main`. Please include the affected app version and, where known, the commit or release tag.

## Reporting a security issue

This repository is public. Do not publish exploitable vulnerabilities, exploit steps or confidential technical details in a regular issue or public discussion.

If GitHub's **Security** tab offers **Report a vulnerability**, use that private reporting channel. If the feature is not available, contact the repository owner through their [GitHub profile](https://github.com/jamedegnato-kostal) and ask for an appropriate private disclosure method. This repository does not claim to provide a confidential reporting channel unless GitHub explicitly enables one.

Share only the information needed for investigation. Do not submit real calendar data, participant lists, email addresses, credentials, tokens or confidential meeting links. Use synthetic data in examples.

## Security boundaries

The assistant uses the classic Outlook COM object model and normal desktop overlays. It must not bypass Windows security features, Secure Desktop, UAC, Ctrl+Alt+Delete or system-wide protection mechanisms. In particular, report unexpected interference with keyboard, focus or window behavior.

If you suspect data exposure or compromised credentials, revoke the affected keys or tokens with the relevant provider immediately. Never include secrets in issues, pull requests or logs while troubleshooting.
