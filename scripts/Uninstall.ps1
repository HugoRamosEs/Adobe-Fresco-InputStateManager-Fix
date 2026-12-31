<#
.SYNOPSIS
    Stops FrescoFix and removes everything that Install.ps1 created.

.EXAMPLE
    .\Uninstall.ps1
#>
[CmdletBinding(SupportsShouldProcess)]
param()

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$installDirectory = Join-Path $env:LOCALAPPDATA 'Programs\FrescoFix'
$dataDirectory = Join-Path $env:LOCALAPPDATA 'FrescoFix'
$taskName = "FrescoFix-$([Security.Principal.WindowsIdentity]::GetCurrent().User.Value)"

if (-not $PSCmdlet.ShouldProcess($installDirectory, 'Uninstall FrescoFix')) {
    return
}

Unregister-ScheduledTask -TaskName $taskName -Confirm:$false -ErrorAction SilentlyContinue

Get-Process FrescoFix -ErrorAction SilentlyContinue |
    Where-Object Path -Like (Join-Path $installDirectory '*') |
    ForEach-Object { Stop-Process $_ -Force; $null = $_.WaitForExit(5000) }

# Version 1.0.0 started at sign-in.
Remove-ItemProperty 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run' -Name 'FrescoFix' -ErrorAction SilentlyContinue

# Remove known files only. A directory is deleted only when nothing else is left in it.
$files = @(
    'FrescoFix.exe', 'FrescoFix.new.exe', 'FrescoFix.old.exe' | ForEach-Object { Join-Path $installDirectory $_ }
    'FrescoFix.log', 'update-later.txt' | ForEach-Object { Join-Path $dataDirectory $_ }
)
Remove-Item $files -Force -ErrorAction SilentlyContinue
foreach ($directory in $installDirectory, $dataDirectory) {
    if ((Test-Path $directory) -and -not (Get-ChildItem $directory -Force)) {
        Remove-Item $directory
    }
}

Write-Output 'FrescoFix has been removed. A running Fresco stays protected until you close it.'
