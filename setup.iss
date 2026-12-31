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

[Run]
Filename: "sc.exe"; Parameters: "create {#ServiceName} binPath= ""{app}\{#ServiceExe}"" start= demand"; Flags: runhidden
Filename: "sc.exe"; Parameters: "description {#ServiceName} ""Launches CouchKVM on the active console session."" "; Flags: runhidden
Filename: "netsh.exe"; Parameters: "advfirewall firewall add rule name=""{#FireWallRule}"" dir=in action=allow program=""{app}\{#MyAppExeName}"" profile=private"; Flags: runhidden
Filename: "sc.exe"; Parameters: "start {#ServiceName}"; Flags: runhidden

[UninstallRun]
Filename: "sc.exe"; Parameters: "stop {#ServiceName}"; Flags: runhidden
Filename: "sc.exe"; Parameters: "delete {#ServiceName}"; Flags: runhidden
Filename: "netsh.exe"; Parameters: "advfirewall firewall delete rule name=""{#FireWallRule}"""; Flags: runhidden

[Code]
function PrepareToInstall(var NeedsRestart: Boolean): String;
var
  ResultCode: Integer;
begin
  Result := '';
  // Remove legacy SplitKVM / PowerToys-era leftovers so upgrades are clean.
  Exec(ExpandConstant('{cmd}'),
    '/C sc stop "PowerToys.MWB.Service" >nul 2>&1 & ' +
    'sc delete "PowerToys.MWB.Service" >nul 2>&1 & ' +
    'netsh advfirewall firewall delete rule name="SplitKVM MouseWithoutBorders" >nul 2>&1 & ' +
    'taskkill /IM "PowerToys.MouseWithoutBorders.exe" /F >nul 2>&1 & ' +
    'taskkill /IM "PowerToys.MouseWithoutBordersService.exe" /F >nul 2>&1 & ' +
    'taskkill /IM "MouseWithoutBordersHelper.exe" /F >nul 2>&1 & ' +
    'rmdir /S /Q "C:\Program Files\SplitKVM" >nul 2>&1',
    '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
end;