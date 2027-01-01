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
- Optional auto-start of the app when Windows boots (not at logon), so it also works on the admin window and lock screen via the CouchKVM service.
- Standalone stand-ins replace the PowerToys runtime dependencies, so the app,
  helper, and service run without a full PowerToys installation.

## Credits & Attribution

CouchKVM is a fork of **Mouse Without Borders**, originally created in 2011 by
**Truong Do ([truong2d](https://github.com/truong2d))** as a Microsoft Garage
side project (standalone releases: [truong2d/mm](https://github.com/truong2d/mm),
info: [aka.ms/mm](http://aka.ms/mm)), and later adopted into **Microsoft
PowerToys** where it is maintained by Microsoft and the community
([microsoft/PowerToys](https://github.com/microsoft/PowerToys)).

This project is based on the PowerToys source at **v0.104.3581** (MIT license).
Microsoft's LICENSE file and copyright headers are retained throughout the
source tree. CouchKVM's contribution is decoupling the app from the PowerToys
runtime (stand-in shims for the settings, telemetry, GPO, and logging
dependencies) plus the CouchKVM branding, installer, and release automation.

- Upstream PowerToys source: [microsoft/PowerToys](https://github.com/microsoft/PowerToys) â€” `src/modules/MouseWithoutBorders`, `src/modules/MouseWithoutBordersHelper`, `src/modules/MouseWithoutBordersSvc`
- Original standalone project: [truong2d/mm](https://github.com/truong2d/mm)

## Requirements

- Windows 10/11 x64
- .NET SDK 11.0 (for building)
- Two or more PCs on the same network, each with CouchKVM installed

## Build

From the repository root, publish the three projects (App, Helper, Service) into `.\publish`:

```powershell
dotnet publish src\App\CouchKVM.csproj           -c Release -r win-x64 --self-contained true -o .\publish
dotnet publish src\App\Helper\CouchKVM.Helper.csproj -c Release -r win-x64 --self-contained true -o .\publish
dotnet publish src\App\Service\CouchKVM.Service.csproj -c Release -r win-x64 --self-contained true -o .\publish
```

## Install

### Which release file should I download?

Each release provides two files â€” you only need one:

| File | What it is | Use it when |
|---|---|---|
| `CouchKVM-Setup-<version>.exe` | **Installer (recommended).** Installs to `C:\Program Files\CouchKVM`, registers the Windows service and firewall rule, adds Start Menu shortcuts and an uninstaller entry, and automatically removes old SplitKVM/PowerToys-era leftovers when upgrading. | Normal use. If in doubt, download this. |
| `CouchKVM-v<version>-win-x64.zip` | **Portable build.** The raw application files, nothing more. No registry changes, no service registration, no firewall rule, no shortcuts. | Quick testing, running from a USB stick, or when you don't want to install anything. |

**Installer:** download the `.exe`, right-click -> *Run as administrator*, follow the wizard.

**Portable:** unzip anywhere and run CouchKVM.exe (it lives inside the publish folder of the zip). Input sharing works the same,
but the service and firewall rule are not registered â€” if Windows Firewall prompts,
allow access on private networks.

### Install from source

Run the install script elevated (it copies `.\publish` to `C:\Program Files\CouchKVM`
and registers the service):

```powershell
# elevated PowerShell
.\scripts\install.ps1
```

On each machine, launch `CouchKVM.exe` from
`C:\Program Files\CouchKVM`, enter the pairing key of `<PC-NAME>`, and accept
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
## v1.0.3

- Installer no longer removes the Mouse Without Borders service that belongs to PowerToys
- Finish page: the service options now run with administrator rights, and automatic start is unticked by default
- Finish page: options to launch CouchKVM and to create a desktop shortcut
## v1.0.2

- Auto-start now happens when Windows boots, not at logon, so the admin window and lock screen are covered
- New installer option (unchecked by default): *Enable admin window and lock screen support* sets the CouchKVM service to start automatically with Windows; you can also enable it later via *Start automatically with Windows* under Other Options, then restart
- Installer now stops the CouchKVM service during upgrade and restarts it afterwards if it was running, and only kills CouchKVM.exe / CouchKVM.Helper.exe processes launched from the install directory
- Firewall rule is deleted before being re-added, so stale rules no longer accumulate
- Portable zip: CouchKVM.exe is located inside the publish folder

## v1.0.1

- Full rebrand to **CouchKVM**: executables renamed to `CouchKVM.exe`, `CouchKVM.Helper.exe` and `CouchKVM.Service.exe`; install folder is now `C:\Program Files\CouchKVM`
- Windows service, firewall rule and Start Menu entries renamed accordingly (service `CouchKVM.Service`, rule `CouchKVM`)
- New Inno Setup installer (`CouchKVM-Setup-1.0.1.exe`) that automatically removes legacy SplitKVM/PowerToys-era services, processes, firewall rules and install folders when upgrading
- Satellite resource folders trimmed to English only, greatly shrinking the installer
- Existing pairing and security settings are preserved across the upgrade

<!-- RELEASE-NOTES:END -->

