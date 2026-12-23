#ifndef AppVersion
  #define AppVersion "1.1.0"
#endif

[Setup]
AppId={{8D4F2E1A-9C3B-4E7A-B612-5A8E9C1D3F42}
AppName=Better Audio
AppVersion={#AppVersion}
AppVerName=Better Audio {#AppVersion}
AppPublisher=Better Audio
AppPublisherURL=https://github.com/baigsf/better-audio
AppSupportURL=https://github.com/baigsf/better-audio/issues
AppUpdatesURL=https://github.com/baigsf/better-audio/releases
DefaultDirName={autopf}\Better Audio
DefaultGroupName=Better Audio
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
OutputDir=..\dist\installer
OutputBaseFilename=BetterAudio-Setup
SetupIconFile=..\BetterAudio\Assets\AppIcon.ico
UninstallDisplayIcon={app}\BetterAudio.exe
UninstallDisplayName=Better Audio
Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern
CloseApplications=force
CloseApplicationsFilter=BetterAudio.exe

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "autostart"; Description: "Start Better Audio automatically when Windows starts"; GroupDescription: "Additional options:"
Name: "desktopicon"; Description: "Create a &desktop shortcut"; GroupDescription: "Additional options:"; Flags: unchecked

[Files]
Source: "..\dist\portable\BetterAudio.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\dist\portable\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs; Excludes: "BetterAudio.exe"

[Icons]
Name: "{autoprograms}\Better Audio"; Filename: "{app}\BetterAudio.exe"
Name: "{autodesktop}\Better Audio"; Filename: "{app}\BetterAudio.exe"; Tasks: desktopicon

[Registry]
Root: HKA; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "Better Audio"; ValueData: """{app}\BetterAudio.exe"""; Flags: uninsdeletevalue; Tasks: autostart

[Run]
Filename: "{app}\BetterAudio.exe"; Description: "Launch Better Audio"; Flags: nowait postinstall skipifsilent

[Code]
procedure StopRunningBetterAudio();
var
  ResultCode: Integer;
begin
  Exec('taskkill.exe', '/F /IM BetterAudio.exe', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  StopRunningBetterAudio();
  Result := '';
end;

function InitializeUninstall(): Boolean;
begin
  StopRunningBetterAudio();
  Result := True;
end;
