<#
.SYNOPSIS
  Runs Stryker mutation tests once per test target framework.

.DESCRIPTION
  Uses the Stryker version pinned in .config/dotnet-tools.json (restored, never upgraded).
  Each framework gets its own report under <TestProject>/StrykerOutput/<timestamp>/<framework>/.

.EXAMPLE
  pwsh scripts/run-mutation.ps1
  pwsh scripts/run-mutation.ps1 -Framework net8.0 -OpenReport
#>
param(
  [string]$TestProject = "Gmtl.HandyLib.Tests",
  [string]$SourceProject = "Gmtl.HandyLib",
  [string]$Solution = "Gmtl.HandyLib.sln",
  # Frameworks to mutate under; defaults to those both the test and source project target.
  [string[]]$Framework,
  # Open each HTML report in the browser when it is done.
  [switch]$OpenReport
)

$ErrorActionPreference = 'Stop'

$scriptRoot = Split-Path -Path $MyInvocation.MyCommand.Definition -Parent
$repoRoot = Split-Path -Path $scriptRoot -Parent
$testDir = Join-Path $repoRoot $TestProject
$csproj = Join-Path $testDir "$TestProject.csproj"
$sourceCsproj = Join-Path $repoRoot "$SourceProject/$SourceProject.csproj"
# Stryker needs the solution to build .NET Framework targets.
$solution = Join-Path $repoRoot $Solution

if (-not (Test-Path (Join-Path $repoRoot '.config/dotnet-tools.json'))) {
  throw "Tool manifest .config/dotnet-tools.json not found under $repoRoot."
}

function Get-TargetFrameworks([string]$projectPath) {
  # local-name(): the csproj may declare the MSBuild XML namespace.
  $node = Select-Xml -Path $projectPath -XPath "//*[local-name()='TargetFrameworks' or local-name()='TargetFramework']" |
    Select-Object -First 1
  if ($node) { $node.Node.InnerText -split ';' | ForEach-Object { $_.Trim() } | Where-Object { $_ } }
}

if (-not $Framework) {
  # Stryker applies --target-framework to the mutated project as well as the test project, and silently
  # falls back to another framework when the library lacks it. So run only frameworks both projects target
  # (e.g. test net462 has no library net461 counterpart; net48 covers the same NETFULL code).
  $testTfms = Get-TargetFrameworks $csproj
  $sourceTfms = Get-TargetFrameworks $sourceCsproj
  $Framework = $testTfms | Where-Object { $sourceTfms -contains $_ }
  foreach ($skipped in $testTfms | Where-Object { $sourceTfms -notcontains $_ }) {
    Write-Warning "Skipping $skipped`: $SourceProject does not target it, so Stryker would mutate another framework."
  }
}
if (-not $Framework) { throw "No target framework shared by $TestProject and $SourceProject; pass -Framework." }

$stamp = Get-Date -Format 'yyyy-MM-dd.HH-mm-ss'
$outputRoot = Join-Path $testDir "StrykerOutput/$stamp"
$results = @()

Push-Location $repoRoot
try {
  # Restore the version pinned in .config/dotnet-tools.json; 'dotnet tool install' would upgrade it.
  dotnet tool restore
  if ($LASTEXITCODE -ne 0) { throw "dotnet tool restore failed ($LASTEXITCODE)." }

  Set-Location $testDir
  foreach ($tfm in $Framework) {
    Write-Host ""
    Write-Host "=== Mutation testing $TestProject on $tfm ===" -ForegroundColor Cyan
    $output = Join-Path $outputRoot $tfm
    $strykerArgs = @('stryker', '--solution', $solution, '--target-framework', $tfm, '--output', $output)
    if ($OpenReport) { $strykerArgs += '--open-report' }

    $score = $null
    dotnet @strykerArgs | ForEach-Object {
      Write-Host $_
      if ($_ -match 'final mutation score is ([\d.,]+)\s*%') { $score = $Matches[1] }
    }
    $results += [pscustomobject]@{
      Framework = $tfm
      ExitCode  = $LASTEXITCODE
      Score     = if ($score) { "$score %" } else { 'n/a' }
      Report    = Join-Path $output 'reports/mutation-report.html'
    }
  }
}
finally {
  Pop-Location
}

Write-Host ""
Write-Host "=== Mutation summary ===" -ForegroundColor Cyan
$results | Format-Table -AutoSize | Out-String | Write-Host

if ($results | Where-Object { $_.ExitCode -ne 0 }) { exit 1 }
