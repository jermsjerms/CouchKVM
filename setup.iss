; CouchKVM Inno Setup script - built by the Release workflow (pass /DMyAppVersion=x.y.z)
#define MyAppName "CouchKVM"
#define MyAppExeName "PowerToys.MouseWithoutBorders.exe"
#define ServiceName "PowerToys.MWB.Service"
#define ServiceExe "PowerToys.MouseWithoutBordersService.exe"
#define FireWallRule "SplitKVM MouseWithoutBorders"
#ifndef MyAppVersion
  #define MyAppVersion "0.0.0"
#endif

[Setup]
AppId={{1733F8CC-215E-48FC-BAC4-616D2DC641FC}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisherURL=https://github.com/jermsjerms/CouchKVM
DefaultDirName={autopf}\SplitKVM
DefaultGroupName=SplitKVM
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
Name: "{autoprograms}\SplitKVM\CouchKVM (Mouse Without Borders)"; Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"

[Run]
Filename: "sc.exe"; Parameters: "create {#ServiceName} binPath= ""{app}\{#ServiceExe}"" start= demand"; Flags: runhidden
Filename: "sc.exe"; Parameters: "description {#ServiceName} ""Launches Mouse Without Borders on the active console session."" "; Flags: runhidden
Filename: "netsh.exe"; Parameters: "advfirewall firewall add rule name=""{#FireWallRule}"" dir=in action=allow program=""{app}\{#MyAppExeName}"" profile=private"; Flags: runhidden
Filename: "sc.exe"; Parameters: "start {#ServiceName}"; Flags: runhidden

[UninstallRun]
Filename: "sc.exe"; Parameters: "stop {#ServiceName}"; Flags: runhidden
Filename: "sc.exe"; Parameters: "delete {#ServiceName}"; Flags: runhidden
Filename: "netsh.exe"; Parameters: "advfirewall firewall delete rule name=""{#FireWallRule}"""; Flags: runhidden