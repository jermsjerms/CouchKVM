# SplitKVM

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
- .NET SDK 8.0 (for building)
- Two or more PCs on the same network, each with SplitKVM installed

## Build

From the repository root, publish the three projects (App, Helper, Service) into `.\publish`:

```powershell
dotnet publish src\App\MouseWithoutBorders.csproj           -c Release -o .\publish
dotnet publish src\App\Helper\MouseWithoutBordersHelper.csproj -c Release -o .\publish
dotnet publish src\App\Service\MouseWithoutBordersService.csproj -c Release -o .\publish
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

- Do **not** run SplitKVM alongside PowerToys Mouse Without Borders on the same
  machines; they conflict over input hooks and the network protocol.
