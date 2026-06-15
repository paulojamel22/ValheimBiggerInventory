param(
    [string]$Configuration = "Release"
)

$ValheimPath = "C:\Program Files (x86)\Steam\steamapps\common\Valheim"
$projectDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$outputDir = "$projectDir\bin\$Configuration\net462"

dotnet build "$projectDir\ValheimBiggerInventory.csproj" -c $Configuration

if ($LASTEXITCODE -eq 0) {
    $pluginDll = "$outputDir\ValheimBiggerInventory.dll"
    $bepInExPlugins = "$ValheimPath\BepInEx\plugins\ValheimBiggerInventory"

    if (-not (Test-Path $bepInExPlugins)) {
        New-Item -ItemType Directory -Path $bepInExPlugins -Force | Out-Null
    }

    Copy-Item -LiteralPath $pluginDll -Destination "$bepInExPlugins\ValheimBiggerInventory.dll" -Force
    Write-Host "Deployed ValheimBiggerInventory.dll to $bepInExPlugins" -ForegroundColor Green
} else {
    Write-Error "Build failed"
}
