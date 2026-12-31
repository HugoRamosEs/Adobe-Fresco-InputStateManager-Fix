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
$installedPath = Join-Path $installDirectory 'FrescoFix.exe'
$logDirectory = Join-Path $env:LOCALAPPDATA 'FrescoFix'
$runKey = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'

if (-not $PSCmdlet.ShouldProcess($installDirectory, 'Uninstall FrescoFix')) {
    return
}

Get-Process FrescoFix -ErrorAction SilentlyContinue |
    Where-Object Path -EQ $installedPath |
    ForEach-Object { Stop-Process $_ -Force; $null = $_.WaitForExit(5000) }

Remove-ItemProperty $runKey -Name 'FrescoFix' -ErrorAction SilentlyContinue

# Remove known files only. A directory is deleted only when nothing else is left in it.
Remove-Item $installedPath, (Join-Path $logDirectory 'FrescoFix.log') -Force -ErrorAction SilentlyContinue
foreach ($directory in $installDirectory, $logDirectory) {
    if ((Test-Path $directory) -and -not (Get-ChildItem $directory -Force)) {
        Remove-Item $directory
    }
}

Write-Output 'FrescoFix has been removed. A running Fresco stays protected until you close it.'
