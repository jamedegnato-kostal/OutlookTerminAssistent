# Outlook Meeting Assistant

<p align="center">
  <img src="docs/repository-banner.svg" alt="Outlook Meeting Assistant — Windows meeting assistant for classic Outlook" width="100%" />
</p>

<div align="center">

A Windows assistant for **classic Microsoft Outlook**. It monitors the default calendar and provides timely reminders with a live countdown and a multi-monitor alarm window.

**Independently developed by Jeff Amedegnato for the intended use at KOSTAL.**

[Download](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/releases/latest) · [Documentation](#documentation) · [Roadmap](docs/ROADMAP.md) · [Report an issue](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/issues)

[![Build](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/actions/workflows/build.yml/badge.svg?branch=english)](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/actions/workflows/build.yml)
[![Latest Release](https://img.shields.io/github/v/release/jamedegnato-kostal/OutlookTerminAssistent?style=flat-square&color=4B73A5)](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/releases/latest)
![.NET 10](https://img.shields.io/badge/.NET-10-8CAFD2?style=flat-square&logo=dotnet&logoColor=203246)
![Windows](https://img.shields.io/badge/Windows-10%20%7C%2011-4B73A5?style=flat-square&logo=windows&logoColor=white)
![Outlook](https://img.shields.io/badge/Outlook-Classic-828787?style=flat-square)

</div>

---

## UI preview

<p align="center">
  <img src="docs/assets/preview-dashboard.svg" alt="Outlook Meeting Assistant dashboard preview" width="100%" />
</p>

<p align="center">
  <img src="docs/assets/preview-reminder.svg" alt="Multi-monitor meeting reminder preview" width="92%" />
</p>

<sub>Static design previews with sample appointments, not live application screenshots. The previews follow the KOSTAL blue and gray palette. See [preview notes](docs/UI_PREVIEW.md).</sub>

> **Branch note:** This is the English-language development branch. The German version remains on [main](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/tree/main). No separate English release has been published. The download link above still opens the latest published release from main.

## At a glance

| | |
|---|---|
| **Platform** | Windows 10 / 11, 64-bit |
| **Calendar** | Classic Microsoft Outlook for Windows |
| **Technology** | C# · .NET 10 · WPF · WinForms |
| **Current version** | [0.10.9](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/releases/tag/v0.10.9) |
| **Project owner** | Jeff Amedegnato |

## What it does

The assistant reads appointments from the Outlook default calendar and triggers a reminder before a meeting starts. While a reminder is active, the desktop is dimmed and a prominent window with a countdown is displayed. The reminder window can appear on every connected monitor.

### Features

- **Calendar monitoring:** appointments from the classic Outlook default calendar
- **Configurable lead time:** 1, 2, 5, 10, 15 or 30 minutes
- **Multi-monitor reminder:** dimming and reminder windows on all connected displays
- **Live countdown:** remaining time and overdue status at a glance
- **Direct actions:** open the meeting link, snooze or dismiss the reminder
- **Background operation:** optionally keep running in the Windows notification area
- **Controls:** test reminder and emergency exit using Ctrl + Shift + T
- **State persistence:** dismissed appointments and snooze times survive application restarts
- **Diagnostics:** local, data-minimizing error log without calendar subjects, message bodies or meeting links

## Download

The latest published version is **[0.10.9](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/releases/tag/v0.10.9)**, released on December 4, 2026. Both Windows x64 packages are available from [GitHub Release v0.10.9](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/releases/tag/v0.10.9). Earlier versions are listed under [Releases](https://github.com/jamedegnato-kostal/OutlookTerminAssistent/releases).

The Windows x64 single-file packages are published with ReadyToRun enabled. This can reduce JIT work during startup; any actual improvement must be measured on the target PC.

| Package | Requirement |
|---|---|
| **Self-contained** | No separate .NET installation required |
| **Fast-start** | .NET 10 Desktop Runtime for Windows x64 |

## Quick start

1. Start **classic Outlook for Windows** and wait until the calendar has finished loading.
2. Download one of the EXE files from the latest GitHub release.
3. Start the assistant and run **Start test reminder** first.
4. Select **Refresh now** to check calendar access.
5. Set the reminder lead time. Background and Windows startup modes are optional.

**Emergency exit:** press Ctrl + Shift + T while a reminder is active. The reminder window also provides a small clickable emergency-exit link.

## Requirements and limitations

- Windows 10 or Windows 11 (64-bit)
- Classic Outlook for Windows, running and signed in to a profile
- Access to the Outlook default calendar

**New Outlook for Windows** and Outlook on the web are not supported. The application uses the Outlook COM object model and therefore requires a running classic Outlook instance.

The current version does not include presentation protection: Windows presentation states, full-screen applications and Teams presence are not detected. Reminders are triggered normally during presentations.

The multi-monitor overlays cover the normal Windows desktop. They are not a UAC or Secure Desktop lock and do not bypass protected Windows surfaces.

## Interface and colors

The user interface uses the defined blue and gray shades. Color values are centralized in the application; development and project ownership remain with Jeff Amedegnato.

| Color | HEX |
|---|---|
| Dark blue | #4b73a5 |
| Medium blue | #8cafd2 |
| Light blue | #d2e3eb |
| Black | #000000 |
| Dark gray | #828787 |
| Medium gray | #c8cdcd |
| Light gray | #ebeded |

See [Visual identity](docs/VISUAL_IDENTITY.md) for details.

## Diagnostic log

Calendar and application errors are logged locally at:

`%LOCALAPPDATA%\OutlookTerminAssistent\logs\application.log`

The log contains technical error categories and HRESULT values, but no appointment subjects, message bodies or meeting links. The file can be shared selectively when troubleshooting.

## Documentation

| Document | Contents |
|---|---|
| [Roadmap](docs/ROADMAP.md) | Completed and planned work |
| [Product specification](docs/PRODUCT_SPEC.md) | Scope and expected product behavior |
| [Technical design](docs/TECHNICAL_DESIGN.md) | Architecture and technical decisions |
| [Visual identity](docs/VISUAL_IDENTITY.md) | Colors, contrast and interface rules |
| [Performance and background mode](docs/PERFORMANCE_AND_BACKGROUND_MODE.md) | Tray mode and performance |
| [Release signing](docs/RELEASE_SIGNING.md) | Code signing and trust model |
| [Git commit signing](docs/COMMIT_SIGNING.md) | Signed commits and GitHub verification |
| [Support](SUPPORT.md) | Help and troubleshooting |
| [Security](SECURITY.md) | Security reporting |
| [Contributing](CONTRIBUTING.md) | Contribution guidelines |
| [Changelog](CHANGELOG.md) | Changes by version |
| [Language branches](LANGUAGES.md) | Language and release status |

## Build and test locally

Windows and the **.NET 10 SDK** are required.

```powershell
dotnet restore OutlookTerminAssistent.sln
dotnet build OutlookTerminAssistent.sln --configuration Release
dotnet test tests/OutlookTerminAssistent.Tests/OutlookTerminAssistent.Tests.csproj --configuration Release
dotnet publish src/OutlookTerminAssistent/OutlookTerminAssistent.csproj --configuration Release --runtime win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

## Signature and security

Current CI build files are signed with a self-signed code-signing certificate whose subject is **Jeff Amedegnato**. Since no public certificate authority has verified this identity, Windows may still display “Unknown Publisher” or a SmartScreen warning. This is not a public trust assertion.

See [Release signing](docs/RELEASE_SIGNING.md) for details.

## Sign Git commits

Git commit signing is independent of the Authenticode signature applied to the Windows EXE files. New project commits should be signed with `git commit -S`. The Windows and GitHub setup is described in the [commit signing guide](docs/COMMIT_SIGNING.md).

## Troubleshooting

| Problem | Check |
|---|---|
| Calendar access unavailable | Is classic Outlook open and has the mailbox fully loaded? |
| Outlook is not detected | Run Outlook and the assistant as the same Windows user and at the same privilege level |
| Calendar error | Record the error type, message, HRESULT and displayed connection stage |
| Appointment is reminded again | Check whether the appointment instance received a new Outlook ID after it was changed |

See [Support and troubleshooting](SUPPORT.md) for more guidance.

---

<div align="center">

**Outlook Meeting Assistant**

Independent development by **Jeff Amedegnato** · intended for use at **KOSTAL**

</div>

> Note: This repository documents an independently developed personal tool. KOSTAL color values and the wordmark identify the intended usage context. This project is not an official KOSTAL software release, and no company approval or support is implied. Trademark rights remain with their respective owners.
