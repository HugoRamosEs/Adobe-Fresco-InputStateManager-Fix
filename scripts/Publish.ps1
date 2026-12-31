<#
.SYNOPSIS
    Builds the native executable, the release archive and the file with its hash.

.DESCRIPTION
    Requires the .NET 10 SDK and the "Desktop development with C++" workload of Visual Studio or Build Tools.

.PARAMETER Version
    Version stamped on the executable and the archive name. Defaults to the version in Directory.Build.props.

.OUTPUTS
    System.IO.FileInfo. The release archive.

.EXAMPLE
    .\scripts\Publish.ps1 -Version 1.2.0
#>
[CmdletBinding()]
[OutputType([System.IO.FileInfo])]
param(
    [ValidatePattern('^\d+\.\d+\.\d+$')]
    [string] $Version
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$root = Split-Path $PSScriptRoot
$packageDirectory = Join-Path $root 'artifacts\package'

if (-not $Version) {
    $Version = ([xml](Get-Content (Join-Path $root 'Directory.Build.props') -Raw)).SelectSingleNode('//Version').InnerText
}

# The native linker step expects vswhere.exe on the PATH.
$env:PATH += ";${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer"

if (Test-Path $packageDirectory) {
    Remove-Item $packageDirectory -Recurse -Force
}

$project = Join-Path $root 'src\Adobe.Fresco.Fix\Adobe.Fresco.Fix.csproj'
dotnet publish $project --configuration Release --output $packageDirectory -p:Version=$Version -p:DebugType=none | Out-Host
if ($LASTEXITCODE -ne 0) {
    throw "dotnet publish failed with exit code $LASTEXITCODE."
}

Remove-Item (Join-Path $packageDirectory '*') -Include '*.pdb', '*.xml'
foreach ($file in 'Install.cmd', 'Install.ps1', 'Uninstall.cmd', 'Uninstall.ps1') {
    Copy-Item (Join-Path $PSScriptRoot $file) $packageDirectory
}
Copy-Item (Join-Path $root 'LICENSE') (Join-Path $packageDirectory 'LICENSE.txt')

$archive = Join-Path $root "artifacts\FrescoFix-$Version-win-x64.zip"
Compress-Archive -Path (Join-Path $packageDirectory '*') -DestinationPath $archive -Force

# FrescoFix checks its updates with this file.
"$((Get-FileHash $archive -Algorithm SHA256).Hash)  $(Split-Path $archive -Leaf)" | Set-Content "$archive.sha256" -Encoding ascii
Get-Item $archive
