param(
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $root

$ref = Join-Path $root ".build\net48ref\build\.NETFramework\v4.8"
if (-not (Test-Path $ref)) {
    Write-Host "Downloading .NET Framework 4.8 reference assemblies..."
    $buildDir = Join-Path $root ".build"
    New-Item -ItemType Directory -Path $buildDir -Force | Out-Null
    $pkg = Join-Path $buildDir "net48ref.nupkg"
    $zip = Join-Path $buildDir "net48ref.zip"
    Invoke-WebRequest -Uri "https://api.nuget.org/v3-flatcontainer/microsoft.netframework.referenceassemblies.net48/1.0.3/microsoft.netframework.referenceassemblies.net48.1.0.3.nupkg" -OutFile $pkg
    Copy-Item $pkg $zip -Force
    Expand-Archive -Path $zip -DestinationPath (Join-Path $buildDir "net48ref") -Force
}

dotnet build WowItemCopy.sln -c $Configuration -p:FrameworkPathOverride="$ref"
if ($LASTEXITCODE -ne 0) { throw "Build failed" }
Write-Host "Output: $(Join-Path $root "WowItemCopy\bin\$Configuration\WowItemCopy.exe")"
