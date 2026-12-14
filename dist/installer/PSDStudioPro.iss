[Setup]
AppName=PSD Studio Pro
AppVersion=1.0.0
AppPublisher=Prabhu Kannan (PSD Technologies)
AppSupportURL=mailto:prabhukannanmail@gmail.com
DefaultDirName={autopf}\PSD Studio Pro
OutputBaseFilename=PSDStudioPro-Setup-x64
Compression=lzma2
SolidCompression=yes
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible

[Files]
Source: "..\PSDStudioPro.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\..\shared\*"; DestDir: "{app}\shared"; Flags: ignoreversion recursesubdirs
