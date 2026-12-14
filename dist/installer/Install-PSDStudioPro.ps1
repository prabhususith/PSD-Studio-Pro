param([string]$InstallDir = "$env:ProgramFiles\PSD Studio Pro")
New-Item -ItemType Directory -Force -Path $InstallDir | Out-Null
Copy-Item "$PSScriptRoot\..\PSDStudioPro.exe" "$InstallDir\PSDStudioPro.exe" -Force
Copy-Item "$PSScriptRoot\..\..\shared" "$InstallDir\shared" -Recurse -Force
Write-Output "Installed PSD Studio Pro to $InstallDir"
