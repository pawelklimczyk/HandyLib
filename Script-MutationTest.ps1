#Requires -Version 7.0
<#
.SYNOPSIS
Runs Stryker mutation tests once per target framework and extracts JSON from the HTML reports.

.DESCRIPTION
Frameworks run in parallel. They all build the same projects, so each one gets its own temporary
copy of src\ (tracked and untracked, non-ignored files, uncommitted changes included).
Uses the Stryker version pinned in src\.config\dotnet-tools.json (restored, never upgraded).

Results: src\<TestProject>\StrykerOutput\<timestamp>\<framework>\
  reports\mutation-report.html
  stryker.log, stryker.err.log
  stryker_raw.json  - whole report
  survivors.json    - Survived and NoCoverage mutants
  tests_map.json    - test id -> name and location

.EXAMPLE
.\Script-MutationTest.ps1
.EXAMPLE
.\Script-MutationTest.ps1 -Framework net8.0 -OpenReport
.EXAMPLE
.\Script-MutationTest.ps1 -Sequential
.EXAMPLE
.\Script-MutationTest.ps1 -ExtractFrom path\to\mutation-report.html
Only extracts JSON, next to the given report.
#>
[CmdletBinding(DefaultParameterSetName = "Run")]
param(
  [Parameter(ParameterSetName = "Run")]
  [string]$TestProject = "Gmtl.HandyLib.Tests",
  [Parameter(ParameterSetName = "Run")]
  [string]$SourceProject = "Gmtl.HandyLib",
  [Parameter(ParameterSetName = "Run")]
  [string]$Solution = "Gmtl.HandyLib.sln",
  # Frameworks to mutate under; defaults to the .NET (Core) ones both the test and source project target.
  [Parameter(ParameterSetName = "Run")]
  [string[]]$Framework,
  [Parameter(ParameterSetName = "Run")]
  [switch]$Sequential,
  # Open each HTML report in the browser when it is done.
  [Parameter(ParameterSetName = "Run")]
  [switch]$OpenReport,
  [Parameter(ParameterSetName = "Extract", Mandatory)]
  [string]$ExtractFrom
)

$ErrorActionPreference = "Stop"

function Export-ReportJson([string]$HtmlPath, [string]$OutputDir) {
  # Stryker writes the whole report as one line: app.report = {...};
  $match = Select-String -LiteralPath $HtmlPath -Pattern '^\s*app\.report = (\{.*\});\s*$' | Select-Object -First 1
  if (-not $match) {
    throw "app.report not found in $HtmlPath"
  }

  $json = $match.Matches[0].Groups[1].Value
  $report = ConvertFrom-Json $json -Depth 100

  $survivors = @(foreach ($file in $report.files.PSObject.Properties) {
      foreach ($mutant in $file.Value.mutants) {
        if ($mutant.status -in "Survived", "NoCoverage") {
          [PSCustomObject]@{
            file        = $file.Name
            id          = $mutant.id
            mutator     = $mutant.mutatorName
            replacement = $mutant.replacement
            status      = $mutant.status
            coveredBy   = $mutant.coveredBy -join ","
            startLine   = $mutant.location.start.line
            startColumn = $mutant.location.start.column
            endLine     = $mutant.location.end.line
            endColumn   = $mutant.location.end.column
          }
        }
      }
    })

  $tests = @(foreach ($file in $report.testFiles.PSObject.Properties) {
      foreach ($test in $file.Value.tests) {
        [PSCustomObject]@{
          id          = $test.id
          name        = $test.name
          file        = $file.Name
          startLine   = $test.location.start.line
          startColumn = $test.location.start.column
          endLine     = $test.location.end.line
          endColumn   = $test.location.end.column
        }
      }
    })

  Set-Content -LiteralPath (Join-Path $OutputDir "stryker_raw.json") -Value $json
  ConvertTo-Json -InputObject $survivors | Set-Content -LiteralPath (Join-Path $OutputDir "survivors.json")
  ConvertTo-Json -InputObject $tests | Set-Content -LiteralPath (Join-Path $OutputDir "tests_map.json")
  Write-Host "JSON written to $OutputDir ($($survivors.Count) survivors)"
}

function Get-TargetFrameworks([string]$ProjectPath) {
  # local-name(): the csproj may declare the MSBuild XML namespace.
  $node = Select-Xml -Path $ProjectPath -XPath "//*[local-name()='TargetFrameworks' or local-name()='TargetFramework']" |
    Select-Object -First 1
  if ($node) { $node.Node.InnerText -split ';' | ForEach-Object { $_.Trim() } | Where-Object { $_ } }
}

# Copies the files git knows about or would add; bin, obj and other ignored files stay behind.
function Copy-SourceTree([string]$Source, [string]$Destination) {
  $files = git -C $Source -c core.quotepath=false ls-files --cached --others --exclude-standard
  if ($LASTEXITCODE -ne 0) {
    throw "git ls-files failed (exit code $LASTEXITCODE)"
  }

  foreach ($file in $files) {
    $from = Join-Path $Source $file
    if (-not [System.IO.File]::Exists($from)) {
      continue
    }
    $to = Join-Path $Destination $file
    [System.IO.Directory]::CreateDirectory([System.IO.Path]::GetDirectoryName($to)) | Out-Null
    [System.IO.File]::Copy($from, $to, $true)
  }
}

function Remove-SourceCopy([string]$Path) {
  try {
    Remove-Item -LiteralPath $Path -Recurse -Force
  } catch {
    Write-Warning "Could not remove temporary copy $Path : $($_.Exception.Message)"
  }
}

# The report contains paths of the temporary copy; point them back at the repository.
function Restore-SourcePaths([string]$HtmlPath, [string]$CopyRoot, [string]$SourceRoot) {
  $html = [System.IO.File]::ReadAllText($HtmlPath)
  $html = $html.Replace($CopyRoot.Replace("\", "\\"), $SourceRoot.Replace("\", "\\"))
  [System.IO.File]::WriteAllText($HtmlPath, $html)
}

function Complete-Run($Run, [string]$SourceRoot) {
  $exitCode = $Run.Process.ExitCode
  $report = Join-Path $Run.OutputDir "reports/mutation-report.html"

  Write-Host "`n$($Run.Framework) finished (exit code $exitCode)"
  Get-Content -LiteralPath $Run.Log -Tail 8 | Write-Host

  $score = Select-String -LiteralPath $Run.Log -Pattern 'final mutation score is ([\d.,]+)\s*%' | Select-Object -Last 1
  $result = [PSCustomObject]@{
    Framework = $Run.Framework
    ExitCode  = $exitCode
    Score     = $score ? "$($score.Matches[0].Groups[1].Value) %" : "n/a"
    Report    = $report
  }

  if (Test-Path -LiteralPath $report) {
    Restore-SourcePaths $report $Run.CopyRoot $SourceRoot
    Export-ReportJson $report $Run.OutputDir
  } else {
    Write-Host "No report produced, see $($Run.Log)"
    $result.Report = "none"
  }

  return $result
}

if ($ExtractFrom) {
  $htmlPath = (Resolve-Path -LiteralPath $ExtractFrom).Path
  Export-ReportJson $htmlPath (Split-Path $htmlPath -Parent)
  exit 0
}

$sourceRoot = Join-Path $PSScriptRoot "src"
$testCsproj = Join-Path $sourceRoot "$TestProject/$TestProject.csproj"
$sourceCsproj = Join-Path $sourceRoot "$SourceProject/$SourceProject.csproj"

if (-not (Test-Path (Join-Path $sourceRoot ".config/dotnet-tools.json"))) {
  throw "Tool manifest .config/dotnet-tools.json not found under $sourceRoot."
}

if (-not $Framework) {
  # Stryker applies --target-framework to the mutated project as well as the test project, and silently
  # falls back to another framework when the library lacks it. So run only frameworks both projects target
  # (e.g. test net472 has no library net461 counterpart; net48 covers the same NETFULL code).
  $testTfms = Get-TargetFrameworks $testCsproj
  $sourceTfms = Get-TargetFrameworks $sourceCsproj
  $Framework = $testTfms | Where-Object { $sourceTfms -contains $_ }
  foreach ($skipped in $testTfms | Where-Object { $sourceTfms -notcontains $_ }) {
    Write-Warning "Skipping $skipped`: $SourceProject does not target it, so Stryker would mutate another framework."
  }
  # Stryker's mtp runner fails test discovery on .NET Framework, and its vstest runner kills no mutants of xUnit v3 tests.
  foreach ($skipped in $Framework | Where-Object { $_ -match '^net4\d+$' }) {
    Write-Warning "Skipping $skipped`: Stryker cannot run xUnit v3 tests on .NET Framework."
  }
  $Framework = @($Framework | Where-Object { $_ -notmatch '^net4\d+$' })
}
if (-not $Framework) { throw "No target framework shared by $TestProject and $SourceProject; pass -Framework." }

$timestamp = Get-Date -Format "yyyy-MM-dd.HH-mm-ss"
$resultsDir = Join-Path $sourceRoot $TestProject "StrykerOutput" $timestamp
# Kept short because of the Windows path length limit.
$workDir = Join-Path ([System.IO.Path]::GetTempPath()) "hl-$([guid]::NewGuid().ToString('N').Substring(0, 8))"
$maxParallel = $Sequential ? 1 : $Framework.Count
# Stryker's default is half the cores per process; share that between the parallel runs,
# otherwise the machine is oversubscribed and slow tests show up as timed out mutants.
$concurrency = [Math]::Max(1, [int][Math]::Floor([Environment]::ProcessorCount / 2 / $maxParallel))

Push-Location $sourceRoot
try {
  dotnet tool restore
  if ($LASTEXITCODE -ne 0) {
    throw "dotnet tool restore failed (exit code $LASTEXITCODE)"
  }
} finally {
  Pop-Location
}

$pending = [System.Collections.Generic.Queue[string]]::new([string[]]$Framework)
$running = [System.Collections.Generic.List[object]]::new()
$results = @()
$index = 0

# Build servers would outlive the run and keep files in the temporary copies locked.
$previousNodeReuse = $env:MSBUILDDISABLENODEREUSE
$previousSharedCompilation = $env:UseSharedCompilation
$previousStrykerMtp = $env:StrykerMtp
$env:MSBUILDDISABLENODEREUSE = "1"
$env:UseSharedCompilation = "false"
# Switches the test project to Microsoft.Testing.Platform, see the comment in its csproj.
$env:StrykerMtp = "true"

try {
  while ($pending.Count -gt 0 -or $running.Count -gt 0) {
    while ($pending.Count -gt 0 -and $running.Count -lt $maxParallel) {
      $tfm = $pending.Dequeue()
      $copyRoot = Join-Path $workDir (++$index)
      $outputDir = Join-Path $resultsDir $tfm
      $log = Join-Path $outputDir "stryker.log"
      New-Item -ItemType Directory -Force -Path $outputDir | Out-Null

      Write-Host "Copying sources for $tfm"
      Copy-SourceTree $sourceRoot $copyRoot
      # Stryker cannot analyze a project that was never restored.
      dotnet restore (Join-Path $copyRoot $Solution) --verbosity quiet
      if ($LASTEXITCODE -ne 0) {
        throw "dotnet restore failed (exit code $LASTEXITCODE)"
      }

      # Stryker needs the solution to build .NET Framework targets.
      $strykerArgs = @(
        "stryker",
        "--solution", "`"$(Join-Path $copyRoot $Solution)`"",
        "--target-framework", $tfm,
        "--test-runner", "mtp",
        "--concurrency", $concurrency,
        "--output", "`"$outputDir`""
      )
      if ($OpenReport) {
        $strykerArgs += "--open-report"
      }

      $process = Start-Process dotnet -ArgumentList $strykerArgs -PassThru -NoNewWindow `
        -WorkingDirectory (Join-Path $copyRoot $TestProject) `
        -RedirectStandardOutput $log -RedirectStandardError (Join-Path $outputDir "stryker.err.log")
      $null = $process.Handle # without this ExitCode stays empty

      Write-Host "Started mutation tests for $tfm, log: $log"
      $running.Add([PSCustomObject]@{
          Framework = $tfm
          Process   = $process
          CopyRoot  = $copyRoot
          OutputDir = $outputDir
          Log       = $log
        })
    }

    Start-Sleep -Seconds 2

    foreach ($run in @($running | Where-Object { $_.Process.HasExited })) {
      $running.Remove($run) | Out-Null
      try {
        $results += Complete-Run $run $sourceRoot
      } catch {
        Write-Host "Processing results of $($run.Framework) failed: $($_.Exception.Message)"
        $results += [PSCustomObject]@{ Framework = $run.Framework; ExitCode = -1; Score = "n/a"; Report = "none" }
      }
      Remove-SourceCopy $run.CopyRoot
    }
  }
} finally {
  # Only does something when the script is interrupted.
  foreach ($run in $running) {
    if (-not $run.Process.HasExited) {
      $run.Process.Kill($true)
      $run.Process.WaitForExit()
    }
  }
  if (Test-Path $workDir) {
    Get-ChildItem -LiteralPath $workDir -Directory | ForEach-Object { Remove-SourceCopy $_.FullName }
    Remove-Item -LiteralPath $workDir -Force -ErrorAction SilentlyContinue
  }
  $env:MSBUILDDISABLENODEREUSE = $previousNodeReuse
  $env:UseSharedCompilation = $previousSharedCompilation
  $env:StrykerMtp = $previousStrykerMtp
}

Write-Host "`n=== Mutation summary ===" -ForegroundColor Cyan
$results | Sort-Object Framework | Format-Table -AutoSize | Out-String -Width 250 | Write-Host
Write-Host "Results: $resultsDir"

# Printed only when there is something to work on. Single quotes inside the prompt would break the command.
if (Get-ChildItem -Path $resultsDir -Filter "survivors.json" -Recurse -ErrorAction SilentlyContinue) {
  $relativeResults = [System.IO.Path]::GetRelativePath($sourceRoot, $resultsDir).Replace("\", "/")
  $prompt = @(
    "Read the survivors.json files under $relativeResults."
    "Take the source file with the most surviving mutants and handle only that file."
    "Use tests_map.json from the same folder to find the covering tests (coveredBy ids)."
    "For each mutant add or strengthen a unit test so that the mutant would fail."
    "Do not change production code. Report real bugs and equivalent mutants instead."
  ) -join " "

  Write-Host "`nTo improve the tests with Claude, run this in $sourceRoot`:`n"
  Write-Host "claude '$prompt'" -ForegroundColor Cyan
  Write-Host ""
}

$failed = @($results | Where-Object { $_.ExitCode -ne 0 -or $_.Report -eq "none" })
if ($failed.Count -gt 0) {
  Write-Host "Mutation testing failed for: $($failed.Framework -join ', ')"
  exit 1
}

Write-Host "Mutation testing passed for all frameworks"
