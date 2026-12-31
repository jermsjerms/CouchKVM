# CouchKVM

[![Made with Claude](https://img.shields.io/badge/Made%20with-Claude-D97757?style=flat-square&logo=claude&logoColor=white)](https://claude.ai)
![Platform: Windows 10 | 11](https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011-0078D4?style=flat-square&logo=windows&logoColor=white)
![.NET 11](https://img.shields.io/badge/.NET-11-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![Standalone: no PowerToys](https://img.shields.io/badge/Standalone-no%20PowerToys-2ea44f?style=flat-square)
[![Latest release](https://img.shields.io/github/v/release/jermsjerms/CouchKVM?style=flat-square)](https://github.com/jermsjerms/CouchKVM/releases)
![License: MIT](https://img.shields.io/badge/License-MIT-yellow?style=flat-square)

![CouchKVM Machine Setup](assets/screenshot.png)

Unofficial standalone build of Microsoft PowerToys **Mouse Without Borders v0.104.3581**.
This project is **not affiliated with or endorsed by Microsoft**. Microsoft's LICENSE
and copyright headers are retained in the source.

## Changes vs. PowerToys Mouse Without Borders

- Keyboard input follows whichever machine's mouse moved last (focus follows mouse).
- Optional auto-start of the app at logon.
- Standalone stand-ins replace the PowerToys runtime dependencies, so the app,
  helper, and service run without a full PowerToys installation.

## Requirements

- Windows 10/11 x64
- .NET SDK 11.0 (for building)
- Two or more PCs on the same network, each with CouchKVM installed

## Build

From the repository root, publish the three projects (App, Helper, Service) into `.\publish`:

```powershell
dotnet publish src\App\MouseWithoutBorders.csproj           -c Release -r win-x64 --self-contained true -o .\publish
dotnet publish src\App\Helper\MouseWithoutBordersHelper.csproj -c Release -r win-x64 --self-contained true -o .\publish
dotnet publish src\App\Service\MouseWithoutBordersService.csproj -c Release -r win-x64 --self-contained true -o .\publish
```

## Install

Run the installer elevated (it copies `.\publish` to `C:\Program Files\SplitKVM`
and registers the service):

```powershell
# elevated PowerShell
.\scripts\install.ps1
```

On each machine, launch `PowerToys.MouseWithoutBorders.exe` from
`C:\Program Files\SplitKVM`, enter the pairing key of `<PC-NAME>`, and accept
the connection from the other machine.

## Uninstall

```powershell
# elevated PowerShell
.\scripts\uninstall.ps1
```

## Notes

- Do **not** run CouchKVM alongside PowerToys Mouse Without Borders on the same
  machines; they conflict over input hooks and the network protocol.

## Release notes

Each release's notes are pulled automatically from the section between the markers
below by the release workflow. Keep the current version's notes here.

<!-- RELEASE-NOTES:START -->
<!-- RELEASE-NOTES:END -->
