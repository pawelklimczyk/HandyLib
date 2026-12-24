param (
    [string]$Filter
)

$ErrorActionPreference = "Stop"
$env:DOTNET_CLI_UI_LANGUAGE = "en"

Write-Host "Running unit tests from Gmtl.HandyLib.sln"

$scriptRoot = Split-Path -Path $MyInvocation.MyCommand.Definition -Parent

Push-Location (Join-Path $scriptRoot "src")
try {
    $testProjects = @(
        "Gmtl.HandyLib.Tests"
    )

    foreach ($project in $testProjects) {
        Write-Host "Testing $project"

        if ($Filter) {
            $output = dotnet test $project --filter $Filter -v quiet 2>&1
        } else {
            $output = dotnet test $project -v quiet 2>&1
        }

        if ($LASTEXITCODE -ne 0) {
            $output | Write-Host
            throw "$project failed with exit code $LASTEXITCODE."
        }

        # One summary line per target framework.
        $output | Where-Object { $_ -match '^(Passed!|Failed!)' } | ForEach-Object { Write-Host $_ }
    }

    Write-Host "All unit tests passed."
} finally {
    Pop-Location
}
