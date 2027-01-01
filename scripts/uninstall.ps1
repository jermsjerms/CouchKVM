#requires -Version 5.1
[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'

$InstallDir  = 'C:\Program Files\CouchKVM'
$ServiceName = 'CouchKVM.Service'
$DisplayName = 'CouchKVM'

$identity = [Security.Principal.WindowsIdentity]::GetCurrent()
$principal = New-Object Security.Principal.WindowsPrincipal($identity)
if (-not $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
    Write-Error 'This uninstaller must be run elevated. Re-run PowerShell as Administrator.'
    exit 1
}

Get-Process -Name 'CouchKVM*' -ErrorAction SilentlyContinue |
    Where-Object { $_.Path -and $_.Path.StartsWith($InstallDir, [StringComparison]::OrdinalIgnoreCase) } |
    Stop-Process -Force -ErrorAction SilentlyContinue

# Stop CouchKVM and CouchKVM.Helper processes running from the install dir.
foreach ($procName in @('CouchKVM', 'CouchKVM.Helper')) {
    Get-Process -Name $procName -ErrorAction SilentlyContinue |
        Where-Object { $_.Path -and $_.Path.StartsWith($InstallDir, [StringComparison]::OrdinalIgnoreCase) } |
        Stop-Process -Force -ErrorAction SilentlyContinue
}

$svc = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
if ($svc) {
    if ($svc.Status -ne 'Stopped') { Stop-Service -Name $ServiceName -Force }
    & sc.exe delete $ServiceName | Out-Null
}

Remove-NetFirewallRule -DisplayName 'CouchKVM' -ErrorAction SilentlyContinue

$lnk = Join-Path $env:ProgramData 'Microsoft\Windows\Start Menu\Programs\CouchKVM'
if (Test-Path $lnk) { Remove-Item $lnk -Recurse -Force }

if (Test-Path $InstallDir) { Remove-Item $InstallDir -Recurse -Force -ErrorAction SilentlyContinue }

Write-Host 'Uninstall complete.' -ForegroundColor Green
