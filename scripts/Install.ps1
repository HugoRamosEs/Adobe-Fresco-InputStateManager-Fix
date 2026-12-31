<#
.SYNOPSIS
    Installs FrescoFix for the current user and starts it.

.DESCRIPTION
    Copies the executable to %LOCALAPPDATA%\Programs\FrescoFix and runs it at sign-in.
    Administrator rights are not required.

.PARAMETER ExecutablePath
    Path of FrescoFix.exe. Defaults to the release archive or to the output of Publish.ps1.

.EXAMPLE
    .\Install.ps1
#>
[CmdletBinding(SupportsShouldProcess)]
param(
    [ValidateScript({ Test-Path $_ -PathType Leaf })]
    [string] $ExecutablePath
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$installDirectory = Join-Path $env:LOCALAPPDATA 'Programs\FrescoFix'
$installedPath = Join-Path $installDirectory 'FrescoFix.exe'
$logPath = Join-Path $env:LOCALAPPDATA 'FrescoFix\FrescoFix.log'
$runKey = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'

if (-not $ExecutablePath) {
    $ExecutablePath = @(
        (Join-Path $PSScriptRoot 'FrescoFix.exe')
        (Join-Path $PSScriptRoot '..\artifacts\package\FrescoFix.exe')
    ) | Where-Object { Test-Path $_ } | Select-Object -First 1

    if (-not $ExecutablePath) {
        throw 'FrescoFix.exe was not found. Download a release or run Publish.ps1 first.'
    }
}

if (-not $PSCmdlet.ShouldProcess($installDirectory, 'Install FrescoFix')) {
    return
}

# Stop only the installed copy, so that the file can be replaced.
Get-Process FrescoFix -ErrorAction SilentlyContinue |
    Where-Object Path -EQ $installedPath |
    ForEach-Object { Stop-Process $_ -Force; $null = $_.WaitForExit(5000) }

$null = New-Item $installDirectory -ItemType Directory -Force
Copy-Item $ExecutablePath $installedPath -Force
Unblock-File $installedPath
Set-ItemProperty $runKey -Name 'FrescoFix' -Value "`"$installedPath`""

$process = Start-Process $installedPath -PassThru
if ($process.WaitForExit(1000)) {
    throw "FrescoFix exited with code $($process.ExitCode). Antivirus or Smart App Control may have blocked it."
}

Write-Output 'FrescoFix is installed and running. It will start when you sign in.'
Write-Output "Open Fresco and look for PROTECTED in $logPath"
