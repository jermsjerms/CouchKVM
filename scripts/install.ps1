#requires -Version 5.1
[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'

$RepoRoot   = Split-Path -Parent $PSScriptRoot
$PublishDir = Join-Path $RepoRoot 'publish'
$InstallDir = 'C:\Program Files\CouchKVM'
$LegacyDir  = 'C:\Program Files\SplitKVM'
$ServiceName = 'CouchKVM.Service'
$ServiceExe  = 'CouchKVM.Service.exe'
$AppExe      = 'CouchKVM.exe'
$DisplayName = 'CouchKVM Service'

# --- admin check ---
$identity = [Security.Principal.WindowsIdentity]::GetCurrent()
$principal = New-Object Security.Principal.WindowsPrincipal($identity)
if (-not $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
    Write-Error 'This installer must be run elevated. Re-run PowerShell as Administrator.'
    exit 1
}

# --- legacy cleanup (SplitKVM / PowerToys-era builds) ---
$legacySvc = Get-Service 'PowerToys.MWB.Service' -ErrorAction SilentlyContinue
if ($legacySvc) {
    $legacyImgPath = (Get-ItemProperty -Path 'HKLM:\SYSTEM\CurrentControlSet\Services\PowerToys.MWB.Service' -Name ImagePath -ErrorAction SilentlyContinue).ImagePath
    if ($legacyImgPath -and $legacyImgPath.IndexOf($LegacyDir, [StringComparison]::OrdinalIgnoreCase) -ge 0) {
        if ($legacySvc.Status -ne 'Stopped') { Stop-Service 'PowerToys.MWB.Service' -Force -ErrorAction SilentlyContinue }
        & sc.exe delete 'PowerToys.MWB.Service' | Out-Null
        Start-Sleep -Seconds 1
    }
}
Remove-NetFirewallRule -DisplayName 'SplitKVM MouseWithoutBorders' -ErrorAction SilentlyContinue
Get-Process -Name 'PowerToys.MouseWithoutBorders*' -ErrorAction SilentlyContinue |
    Where-Object { $_.Path -and $_.Path.StartsWith($LegacyDir, [StringComparison]::OrdinalIgnoreCase) } |
    Stop-Process -Force
Start-Sleep -Seconds 1
if (Test-Path $LegacyDir) { Remove-Item $LegacyDir -Recurse -Force -ErrorAction SilentlyContinue }

# --- conflict checks ---
$existing = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
$prevStartup = if ($existing) { $existing.StartType } else { "Manual" }
$wasRunning = $false
if ($existing) {
    $wasRunning = ($existing.Status -eq 'Running')
    if ($wasRunning) {
        Write-Host "Stopping existing service '$ServiceName'..."
        Stop-Service -Name $ServiceName -Force -ErrorAction SilentlyContinue
        # Wait for the service to fully stop before copying files.
        $existing.WaitForStatus('Stopped', [TimeSpan]::FromSeconds(30))
    }
    & sc.exe delete $ServiceName | Out-Null
    Start-Sleep -Seconds 2
}

# Stop app processes running from the install dir so files can be replaced
Get-Process -Name 'CouchKVM*' -ErrorAction SilentlyContinue |
    Where-Object { $_.Path -and $_.Path.StartsWith($InstallDir, [StringComparison]::OrdinalIgnoreCase) } |
    ForEach-Object { Write-Host "Stopping $($_.Name) (PID $($_.Id))..."; Stop-Process -Id $_.Id -Force }
Start-Sleep -Seconds 1
$conflict = Get-Process -Name 'CouchKVM*' -ErrorAction SilentlyContinue |
    Where-Object { $_.Path -and $_.Path.StartsWith($InstallDir, [StringComparison]::OrdinalIgnoreCase) -eq $false }
if ($conflict) {
    $paths = ($conflict | Select-Object -ExpandProperty Path -Unique) -join '; '
    Write-Error ("Another Mouse Without Borders is running from: $paths`n" +
        'Turn OFF "Mouse Without Borders" and "Use Service" in PowerToys settings, quit PowerToys completely, then re-run this installer.')
    exit 1
}

if (-not (Test-Path (Join-Path $PublishDir $ServiceExe))) {
    Write-Error "Publish folder not found or incomplete: $PublishDir. Build first."
    exit 1
}

# --- copy files (works from \\share paths) ---
New-Item -ItemType Directory -Force -Path $InstallDir | Out-Null
Copy-Item -Path (Join-Path $PublishDir '*') -Destination $InstallDir -Recurse -Force

# --- create service (manual start; service self-launches app on demand) ---
$binPath = '"' + (Join-Path $InstallDir $ServiceExe) + '"'
New-Service -Name $ServiceName -DisplayName $DisplayName -BinaryPathName $binPath -StartupType $prevStartup | Out-Null
sc.exe description $ServiceName "Launches Mouse Without Borders on the active console session." | Out-Null

# --- firewall: inbound for app exe, Private profile only ---
$appPath = Join-Path $InstallDir $AppExe
Remove-NetFirewallRule -DisplayName 'CouchKVM' -ErrorAction SilentlyContinue
New-NetFirewallRule -DisplayName 'CouchKVM' -Direction Inbound -Program $appPath -Action Allow -Profile Private | Out-Null

# --- Start Menu shortcut ---
$lnkDir = Join-Path $env:ProgramData 'Microsoft\Windows\Start Menu\Programs\CouchKVM'
New-Item -ItemType Directory -Force -Path $lnkDir | Out-Null
$ws = New-Object -ComObject WScript.Shell
$sc = $ws.CreateShortcut((Join-Path $lnkDir 'CouchKVM.lnk'))
$sc.TargetPath = $appPath
$sc.WorkingDirectory = $InstallDir
$sc.Description = 'Launch CouchKVM'
$sc.Save()

# --- start service (default: keep admin/UAC coverage active after install) ---
Write-Host "Starting service '$ServiceName'..."
Start-Service -Name $ServiceName -ErrorAction SilentlyContinue

Write-Host ''
# Service is registered and started (best effort) so admin/UAC coverage is active.

Write-Host 'Install complete.' -ForegroundColor Green
Write-Host 'Next steps:'
Write-Host "  1. Run the app from the Start Menu shortcut (it runs in user mode)."
Write-Host '  2. Optional service mode:  Start-Service $ServiceName'
Write-Host '  3. Configure hosts/keys in the CouchKVM UI.'
