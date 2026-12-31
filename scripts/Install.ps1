<#
.SYNOPSIS
    Installs or updates FrescoFix for the current user.

.DESCRIPTION
    Copies the executable to %LOCALAPPDATA%\Programs\FrescoFix and creates a scheduled task that runs it
    when Fresco opens. Nothing runs while Fresco is closed. Administrator rights are not required.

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
$taskName = "FrescoFix-$([Security.Principal.WindowsIdentity]::GetCurrent().User.Value)"

# Windows writes event 201 here each time that a packaged app, such as Fresco, opens.
$eventLog = 'Microsoft-Windows-AppModel-Runtime/Admin'
$subscription = @"
<QueryList><Query Id="0" Path="$eventLog"><Select Path="$eventLog">
*[System[EventID=201]] and *[EventData[Data[@Name='ImageName']='Fresco.exe']]
</Select></Query></QueryList>
"@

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

if (-not (Get-WinEvent -ListLog $eventLog).IsEnabled) {
    throw "The event log '$eventLog' is disabled, so Windows cannot tell when Fresco opens. Enable it in Event Viewer."
}

# Stop only the installed copy, so that the file can be replaced.
Get-Process FrescoFix -ErrorAction SilentlyContinue |
    Where-Object Path -EQ $installedPath |
    ForEach-Object { Stop-Process $_ -Force; $null = $_.WaitForExit(5000) }

$null = New-Item $installDirectory -ItemType Directory -Force
Copy-Item $ExecutablePath $installedPath -Force
Unblock-File $installedPath

# Exit codes 0 to 2 only describe whether Fresco is running and protected.
$check = Start-Process $installedPath -ArgumentList '--status' -PassThru -Wait
if ($check.ExitCode -notin 0..2) {
    throw "FrescoFix exited with code $($check.ExitCode). Antivirus or Smart App Control may have blocked it."
}

$task = @"
<Task version="1.4" xmlns="http://schemas.microsoft.com/windows/2004/02/mit/task">
  <RegistrationInfo>
    <Description>Applies the crash fix when Adobe Fresco opens.</Description>
  </RegistrationInfo>
  <Triggers>
    <EventTrigger>
      <Subscription>$([Security.SecurityElement]::Escape($subscription))</Subscription>
      <ValueQueries>
        <Value name="ProcessId">Event/EventData/Data[@Name='ProcessID']</Value>
      </ValueQueries>
    </EventTrigger>
  </Triggers>
  <Settings>
    <AllowStartOnDemand>false</AllowStartOnDemand>
    <DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries>
    <StopIfGoingOnBatteries>false</StopIfGoingOnBatteries>
    <MultipleInstancesPolicy>Parallel</MultipleInstancesPolicy>
    <ExecutionTimeLimit>PT1H</ExecutionTimeLimit>
    <Priority>5</Priority>
  </Settings>
  <Actions>
    <Exec>
      <Command>$([Security.SecurityElement]::Escape($installedPath))</Command>
      <Arguments>--protect `$(ProcessId)</Arguments>
    </Exec>
  </Actions>
</Task>
"@
$null = Register-ScheduledTask -TaskName $taskName -Xml $task -Force

# Version 1.0.0 started at sign-in and stayed in memory.
Remove-ItemProperty 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run' -Name 'FrescoFix' -ErrorAction SilentlyContinue

# The task only sees the next start, so protect Fresco now if it is already open.
Get-Process Fresco -ErrorAction SilentlyContinue |
    ForEach-Object { Start-Process $installedPath -ArgumentList '--protect', $_.Id }

Write-Output 'FrescoFix is installed. It will run by itself each time that Fresco opens.'
Write-Output "Open Fresco and look for PROTECTED in $logPath"
