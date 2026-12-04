$ErrorActionPreference='Stop'
$shortcutRoot=Split-Path $PSScriptRoot
$shortcutLauncher=Join-Path $shortcutRoot 'Start-Ironclads.ps1'
$shortcutIcon=Join-Path $shortcutRoot 'Builds\Windows-Pantelleria-Resume\Ironclads.exe'
if(-not(Test-Path -LiteralPath $shortcutIcon)){throw 'Build the Pantelleria Resume player before creating the shortcut.'}
$shortcutDesktop=[Environment]::GetFolderPath('Desktop')
$shortcutPath=Join-Path $shortcutDesktop 'Pantelleria - Resume Last Save.lnk'
$shortcutShell=New-Object -ComObject WScript.Shell
$shortcut=$shortcutShell.CreateShortcut($shortcutPath)
$shortcut.TargetPath=Join-Path $env:SystemRoot 'System32\WindowsPowerShell\v1.0\powershell.exe'
$shortcut.Arguments='-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File "'+$shortcutLauncher+'" -ResumePantelleria'
$shortcut.WorkingDirectory=$shortcutRoot
$shortcut.IconLocation=$shortcutIcon+',0'
$shortcut.WindowStyle=7
$shortcut.Description='Open Pantelleria and resume the newest named save or quick save.'
$shortcut.Save()
$shortcutCheck=$shortcutShell.CreateShortcut($shortcutPath)
if($shortcutCheck.Arguments -notlike '*-ResumePantelleria' -or -not(Test-Path -LiteralPath $shortcutCheck.TargetPath)){throw 'Shortcut verification failed.'}
Write-Output $shortcutPath
