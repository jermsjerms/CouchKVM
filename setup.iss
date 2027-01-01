; CouchKVM Inno Setup script - built by the Release workflow (pass /DMyAppVersion=x.y.z)
#define MyAppName "CouchKVM"
#define MyAppExeName "CouchKVM.exe"
#define ServiceName "CouchKVM.Service"
#define ServiceExe "CouchKVM.Service.exe"
#define FireWallRule "CouchKVM"
#ifndef MyAppVersion
  #define MyAppVersion "0.0.0"
#endif

[Setup]
AppId={{1733F8CC-215E-48FC-BAC4-616D2DC641FC}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisherURL=https://github.com/jermsjerms/CouchKVM
DefaultDirName={autopf}\CouchKVM
DefaultGroupName=CouchKVM
UninstallDisplayName={#MyAppName}
PrivilegesRequired=admin
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64
Compression=lzma2/max
SolidCompression=yes
OutputDir=output
OutputBaseFilename=CouchKVM-Setup-{#MyAppVersion}
WizardStyle=modern
DisableProgramGroupPage=yes

[Files]
Source: "publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\CouchKVM\CouchKVM"; Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"

[Tasks]
Name: "autostart"; Description: "Enable admin window and lock screen support (starts the CouchKVM service with Windows)"; Flags: unchecked

[Run]
Filename: "sc.exe"; Parameters: "create {#ServiceName} binPath= ""{app}\{#ServiceExe}"" start= demand"; Flags: runhidden
Filename: "sc.exe"; Parameters: "description {#ServiceName} ""Launches CouchKVM on the active console session."" "; Flags: runhidden
Filename: "netsh.exe"; Parameters: "advfirewall firewall delete rule name=""{#FireWallRule}"""; Flags: runhidden
Filename: "netsh.exe"; Parameters: "advfirewall firewall add rule name=""{#FireWallRule}"" dir=in action=allow program=""{app}\{#MyAppExeName}"" profile=private"; Flags: runhidden
Filename: "sc.exe"; Parameters: "config {#ServiceName} start= auto"; Description: "Start CouchKVM automatically when Windows starts"; Flags: runhidden postinstall skipifsilent; Tasks: autostart
Filename: "sc.exe"; Parameters: "start {#ServiceName}"; Description: "Start CouchKVM now"; Flags: runhidden postinstall skipifsilent; Tasks: autostart
Filename: "{win}\System32\WindowsPowerShell\v1.0\powershell.exe"; Parameters: "-NoProfile -NonInteractive -Command ""$s=New-Object -ComObject WScript.Shell;$c=$s.CreateShortcut('{userdesktop}\CouchKVM.lnk');$c.TargetPath='{app}\{#MyAppExeName}';$c.WorkingDirectory='{app}';$c.Save()"""; Description: "Create a desktop shortcut for CouchKVM"; Flags: runhidden postinstall skipifsilent

[UninstallRun]
Filename: "sc.exe"; Parameters: "stop {#ServiceName}"; Flags: runhidden
Filename: "sc.exe"; Parameters: "delete {#ServiceName}"; Flags: runhidden
Filename: "netsh.exe"; Parameters: "advfirewall firewall delete rule name=""{#FireWallRule}"""; Flags: runhidden

[Code]
var
  CouchKvmWasRunning: Boolean;

function PrepareToInstall(var NeedsRestart: Boolean): String;
var
  ResultCode: Integer;
  ImagePath: String;
begin
  Result := '';
  // Remove legacy SplitKVM / PowerToys-era leftovers so upgrades are clean.
  Exec(ExpandConstant('{cmd}'),
    '/C sc stop "PowerToys.MWB.Service" >nul 2>&1 & ' +
    'sc delete "PowerToys.MWB.Service" >nul 2>&1 & ' +
    'netsh advfirewall firewall delete rule name="SplitKVM MouseWithoutBorders" >nul 2>&1 & ' +
    'rmdir /S /Q "C:\Program Files\SplitKVM" >nul 2>&1',
    '', SW_HIDE, ewWaitUntilTerminated, ResultCode);

  // Only delete the legacy MWB service if it actually points at the old SplitKVM folder.
  if RegQueryStringValue(HKLM, 'SYSTEM\CurrentControlSet\Services\PowerToys.MWB.Service', 'ImagePath', ImagePath) then
    if Pos('C:\Program Files\SplitKVM', ImagePath) > 0 then
      Exec(ExpandConstant('{cmd}'), '/C sc delete "PowerToys.MWB.Service" >nul 2>&1',
        '', SW_HIDE, ewWaitUntilTerminated, ResultCode);

  // Stop the CouchKVM service (net stop waits) and remember if it was running.
  CouchKvmWasRunning := False;
  Exec(ExpandConstant('{cmd}'), '/C sc query "{#ServiceName}" | find "RUNNING" >nul',
    '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
  if ResultCode = 0 then
    CouchKvmWasRunning := True;
  Exec(ExpandConstant('{cmd}'), '/C net stop "{#ServiceName}" >nul 2>&1',
    '', SW_HIDE, ewWaitUntilTerminated, ResultCode);

  // Kill only CouchKVM.exe / CouchKVM.Helper.exe running from the install dir.
  Exec(ExpandConstant('{win}\System32\WindowsPowerShell\v1.0\powershell.exe'),
    '-NoProfile -Command "Get-CimInstance Win32_Process | Where-Object { $_.Name -in ''CouchKVM.exe'',''CouchKVM.Helper.exe'' -and $_.ExecutablePath -like ''{app}\*'' } | ForEach-Object { Stop-Process -Id $_.ProcessId -Force }"',
    '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
end;

procedure CurStepChanged(CurStep: TSetupStep);
var
  ResultCode: Integer;
begin
  if (CurStep = ssPostInstall) and CouchKvmWasRunning then
    Exec(ExpandConstant('{cmd}'), '/C net start "{#ServiceName}" >nul 2>&1',
      '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
end;
