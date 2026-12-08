#define MyAppName "Lyravoxen Equipe"
#define MyAppVersion "1.1.0"
#define MyAppPublisher "Lyravoxen"

[Setup]
AppId={{C9D8E2A1-75B4-4F31-AE62-9A5E7D2C8410}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppComments=Estúdio de letras, sincronização musical e projeção
UninstallDisplayName={#MyAppName}
VersionInfoVersion=1.1.0.0
VersionInfoCompany={#MyAppPublisher}
VersionInfoDescription=Estúdio de letras, sincronização musical e projeção
VersionInfoProductName={#MyAppName}
DefaultDirName={localappdata}\Programs\Lyravoxen Equipe
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
OutputDir=..\artifacts\installer
OutputBaseFilename=Lyravoxen-Equipe-Setup-Windows-x64
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
SetupIconFile=..\artifacts\Lyravoxen.ico
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64
UninstallDisplayIcon={app}\LyravoxenEquipe.exe
SetupLogging=yes

[Languages]
Name: "portuguese"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"

[Tasks]
Name: "desktopicon"; Description: "Criar atalho na área de trabalho"; GroupDescription: "Atalhos adicionais:"; Flags: unchecked

[Files]
Source: "..\artifacts\windows-x64\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\Lyravoxen Equipe"; Filename: "{app}\LyravoxenEquipe.exe"; WorkingDir: "{app}"
Name: "{autodesktop}\Lyravoxen Equipe"; Filename: "{app}\LyravoxenEquipe.exe"; WorkingDir: "{app}"; Tasks: desktopicon

[Run]
Filename: "{app}\LyravoxenEquipe.exe"; Description: "Abrir Lyravoxen Equipe"; Flags: postinstall nowait skipifsilent
