#requires -Version 5.1
[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'

$RepoRoot   = Split-Path -Parent $PSScriptRoot
$PublishDir = Join-Path $RepoRoot 'publish'
$InstallDir = 'C:\Program Files\SplitKVM'
$ServiceName = 'PowerToys.MWB.Service'
$ServiceExe  = 'PowerToys.MouseWithoutBordersService.exe'
$AppExe      = 'PowerToys.MouseWithoutBorders.exe'
$DisplayName = 'Mouse Without Borders Service (SplitKVM)'

# --- admin check ---
$identity = [Security.Principal.WindowsIdentity]::GetCurrent()
$principal = New-Object Security.Principal.WindowsPrincipal($identity)
if (-not $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
    Write-Error 'This installer must be run elevated. Re-run PowerShell as Administrator.'
    exit 1
}

# --- conflict checks ---
$existing = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
$prevStartup = if ($existing) { $existing.StartType } else { "Manual" }
if ($existing) {
    Write-Host "Stopping existing service '$ServiceName'..."
    Stop-Service -Name $ServiceName -Force -ErrorAction SilentlyContinue
    & sc.exe delete $ServiceName | Out-Null
    Start-Sleep -Seconds 2
}

# Stop app processes running from the install dir so files can be replaced
Get-Process -Name 'PowerToys.MouseWithoutBorders*' -ErrorAction SilentlyContinue |
    Where-Object { $_.Path -and $_.Path.StartsWith($InstallDir, [StringComparison]::OrdinalIgnoreCase) } |
    ForEach-Object { Write-Host "Stopping $($_.Name) (PID $($_.Id))..."; Stop-Process -Id $_.Id -Force }
Start-Sleep -Seconds 1
$conflict = Get-Process -Name 'PowerToys.MouseWithoutBorders*' -ErrorAction SilentlyContinue |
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
if (-not (Get-NetFirewallRule -DisplayName "SplitKVM MouseWithoutBorders" -ErrorAction SilentlyContinue)) {
    New-NetFirewallRule -DisplayName 'SplitKVM MouseWithoutBorders' -Direction Inbound -Program $appPath -Action Allow -Profile Private | Out-Null
}

# --- Start Menu shortcut ---
$lnkDir = Join-Path $env:ProgramData 'Microsoft\Windows\Start Menu\Programs\SplitKVM'
New-Item -ItemType Directory -Force -Path $lnkDir | Out-Null
$ws = New-Object -ComObject WScript.Shell
$sc = $ws.CreateShortcut((Join-Path $lnkDir 'SplitKVM.lnk'))
$sc.TargetPath = $appPath
$sc.WorkingDirectory = $InstallDir
$sc.Description = 'Launch Mouse Without Borders (SplitKVM)'
$sc.Save()

Write-Host ''
Start-Service -Name $ServiceName

Write-Host 'Install complete.' -ForegroundColor Green
Write-Host 'Next steps:'
Write-Host "  1. Start the service:  Start-Service $ServiceName"
Write-Host '  2. Or run the app directly from the Start Menu shortcut.'
Write-Host '  3. Configure hosts/keys in the Mouse Without Borders UI.'
