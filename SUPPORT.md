# Help and support

## Before reporting a problem

1. Check that you are using **classic Outlook for Windows**. New Outlook and Outlook on the web are not supported by the current version.
2. Wait until Outlook has fully started and the profile has loaded.
3. Run Outlook and the assistant as the same Windows user and at the same privilege level.
4. Run the **test reminder** first. This tests the display independently of calendar access.
5. Then select **Refresh now** to check the calendar connection.

## Diagnostic log

The application writes technical error data locally to:

`%LOCALAPPDATA%\OutlookTerminAssistent\logs\application.log`

The log contains timestamps, error categories, exception types and HRESULT values. Appointment subjects, locations, body text and meeting links are not logged. A rotated previous file may be available as `application.log.1`.

## Information needed for a useful bug report

- App version and Windows version
- Classic Outlook or new Outlook
- Reproducible steps
- Expected and actual behavior
- Full error type, message and HRESULT, if displayed
- Relevant lines from the local diagnostic log

Remove all personal and confidential information before sharing. Do not attach calendar exports, participant lists, meeting links, email addresses, tokens or credentials.

## Report bugs and suggest features

Where possible, use the matching templates under **Issues**: “Report a bug” or “Feature request”. This repository is public; create an issue with reproducible details and without confidential calendar data.

See the [README](README.md) and [project documentation](docs/) for more information.
