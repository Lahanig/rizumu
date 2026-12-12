; Rizumu - Windows installer (Inno Setup 6)
;
; The player is a self contained .NET build plus a native GTK4 runtime, so the
; installer only has to copy a folder, create shortcuts and register the file
; type. Build it with build/make-installer-win.sh, which publishes the app,
; bundles GTK and calls ISCC with BundleDir pointing at the staged folder.

#ifndef BundleDir
  #define BundleDir "..\artifacts\installer\rizumu-win-x64"
#endif

#ifndef OutputDir
  #define OutputDir "..\artifacts\installer"
#endif

#ifndef AppVersion
  #define AppVersion "0.1.1"
#endif

#define AppName "Rizumu"
#define AppExe "rizumu.exe"
#define AppPublisher "Lahanig"

; Must match DefaultAppService.RegisteredName in the application: the association
; dialog looks the program up under this name.
#define AppRegName "Rizumu"

[Setup]
; A stable AppId is what lets a newer installer upgrade an older installation
; instead of landing next to it. Never change it.
AppId={{35EB8957-CC08-4C2B-8C5E-59664A851C30}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher={#AppPublisher}
VersionInfoVersion={#AppVersion}.0
VersionInfoCompany={#AppPublisher}
VersionInfoDescription={#AppName} music player setup

; Per user by default: no UAC prompt, and file associations belong to the user
; anyway. The overrides dialog still lets somebody install for all users.
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog

ArchitecturesAllowed=x64compatible
MinVersion=10.0

OutputDir={#OutputDir}
OutputBaseFilename={#AppName}-{#AppVersion}-win-x64-setup
SetupIconFile=rizumu.ico
UninstallDisplayIcon={app}\{#AppExe}
UninstallDisplayName={#AppName}
WizardStyle=modern
LicenseFile=..\LICENSE

Compression=lzma2/max
SolidCompression=yes
LZMAUseSeparateProcess=yes

; Makes Inno tell the shell that associations changed, so Explorer picks up the
; new handler without a logoff.
ChangesAssociations=yes
CloseApplications=yes
RestartApplications=no
AllowNoIcons=yes

[Languages]
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[CustomMessages]
russian.AdditionalIcons=Дополнительно:
russian.CreateDesktopIcon=Создать ярлык на рабочем столе
russian.AssocGroup=Проигрыватель по умолчанию:
russian.SetDefault=Сделать {#AppName} проигрывателем по умолчанию
russian.LaunchApp=Запустить {#AppName}
english.AdditionalIcons=Additional icons:
english.CreateDesktopIcon=Create a &desktop shortcut
english.AssocGroup=Default player:
english.SetDefault=Make {#AppName} the default music player
english.LaunchApp=Launch {#AppName}

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"
Name: "setdefault"; Description: "{cm:SetDefault}"; GroupDescription: "{cm:AssocGroup}"

[Files]
; Everything: the player, the .NET runtime and the GTK4 runtime with its icon
; themes, schemas and mime database. Symbols and import libraries are build
; leftovers and only add weight.
Source: "{#BundleDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs; Excludes: "*.pdb,*.dll.a,*.lib,*.exp,*.ilk"

[Icons]
Name: "{autoprograms}\{#AppName}"; Filename: "{app}\{#AppExe}"; WorkingDir: "{app}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExe}"; WorkingDir: "{app}"; Tasks: desktopicon

[Registry]
; --- the file type itself -------------------------------------------------
Root: HKA; Subkey: "Software\Classes\{#AppRegName}.mp3"; ValueType: string; ValueName: ""; ValueData: "MP3 audio file"; Flags: uninsdeletekey
Root: HKA; Subkey: "Software\Classes\{#AppRegName}.mp3\DefaultIcon"; ValueType: string; ValueName: ""; ValueData: "{app}\{#AppExe},0"
Root: HKA; Subkey: "Software\Classes\{#AppRegName}.mp3\shell\open\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#AppExe}"" ""%1"""

; Only "open with", never the default value of .mp3 - overwriting it would steal
; the association from whatever the user chose before. Becoming the default is
; the job of the dialog the checkbox opens.
Root: HKA; Subkey: "Software\Classes\.mp3\OpenWithProgids"; ValueType: string; ValueName: "{#AppRegName}.mp3"; ValueData: ""; Flags: uninsdeletevalue

; --- so that Rizumu is a candidate in "Open with" and in Default apps -------
Root: HKA; Subkey: "Software\Classes\Applications\{#AppExe}"; ValueType: string; ValueName: "FriendlyAppName"; ValueData: "{#AppName}"; Flags: uninsdeletekey
Root: HKA; Subkey: "Software\Classes\Applications\{#AppExe}\shell\open\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#AppExe}"" ""%1"""
Root: HKA; Subkey: "Software\Classes\Applications\{#AppExe}\SupportedTypes"; ValueType: string; ValueName: ".mp3"; ValueData: ""

Root: HKA; Subkey: "Software\{#AppRegName}"; ValueType: string; ValueName: "Version"; ValueData: "{#AppVersion}"; Flags: uninsdeletevalue uninsdeletekeyifempty

Root: HKA; Subkey: "Software\{#AppRegName}\Capabilities"; ValueType: string; ValueName: "ApplicationName"; ValueData: "{#AppName}"; Flags: uninsdeletekey
Root: HKA; Subkey: "Software\{#AppRegName}\Capabilities"; ValueType: string; ValueName: "ApplicationDescription"; ValueData: "A lightweight, modern music player built with C#, GTK4 and raylib"
Root: HKA; Subkey: "Software\{#AppRegName}\Capabilities"; ValueType: string; ValueName: "ApplicationIcon"; ValueData: "{app}\{#AppExe},0"
Root: HKA; Subkey: "Software\{#AppRegName}\Capabilities\FileAssociations"; ValueType: string; ValueName: ".mp3"; ValueData: "{#AppRegName}.mp3"
Root: HKA; Subkey: "Software\RegisteredApplications"; ValueType: string; ValueName: "{#AppRegName}"; ValueData: "Software\{#AppRegName}\Capabilities"; Flags: uninsdeletevalue

[Run]
; Windows does not let an application take a file type silently - the user has to
; confirm it. The flag opens the system association dialog with Rizumu already
; selected, so confirming is one click.
Filename: "{app}\{#AppExe}"; Parameters: "--set-default"; Description: "{cm:SetDefault}"; Flags: nowait; Check: WizardIsTaskSelected('setdefault')

Filename: "{app}\{#AppExe}"; Description: "{cm:LaunchApp}"; Flags: nowait postinstall skipifsilent
