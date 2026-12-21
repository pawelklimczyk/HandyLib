<#
.SYNOPSIS
  Bumps the Gmtl.HandyLib version and pushes a v<version> tag; GitHub Actions publishes it to NuGet.

.DESCRIPTION
  Publishing uses nuget.org Trusted Publishing (OIDC) from .github/workflows/release.yml, so no
  API key is stored anywhere. This script prepares and triggers the release:

    1. Check the working tree is clean and the branch is in sync with origin (git access works).
    2. Compute the new version (bump of <Version> in the csproj, or -Version) and check against
       nuget.org that it does not exist yet (listed or unlisted) and is not lower than the latest
       listed version, and that tag v<version> does not exist locally or on origin.
    3. Write the version to the csproj, run the tests and pack locally as a pre-flight check.
    4. Print a release summary and ask for confirmation (type 'yes'; -Yes skips).
    5. Commit "Release <version>", tag v<version>, push branch and tag atomically.
       The tag push starts the release workflow, which tests, packs and pushes to nuget.org.
  If anything fails before the commit, the csproj change is rolled back.

.EXAMPLE
  pwsh scripts/release.ps1                 # patch bump: 1.0.170 -> 1.0.171
  pwsh scripts/release.ps1 -Bump minor     # 1.0.170 -> 1.1.0
  pwsh scripts/release.ps1 -Version 2.0.0  # explicit version
  pwsh scripts/release.ps1 -DryRun         # checks, tests, pack and summary only
#>
[CmdletBinding()]
param(
  [ValidateSet('patch', 'minor', 'major')]
  [string]$Bump = 'patch',

  # Explicit version (overrides -Bump), e.g. 3.1.0 or 3.1.0-beta1.
  [string]$Version,

  # Run all checks, tests, pack and print the summary, but do not commit, tag or push.
  [switch]$DryRun,

  # Skip local tests (the release workflow still runs them).
  [switch]$SkipTests,

  # Allow a version lower than the latest listed one on nuget.org.
  [switch]$AllowLowerVersion,

  # Allow uncommitted changes in the working tree (only the csproj is committed).
  [switch]$AllowDirty,

  # Skip the confirmation prompt (for non-interactive use).
  [switch]$Yes
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

$PackageId   = 'Gmtl.HandyLib'
$Workflow    = 'release.yml'
$scriptRoot  = Split-Path -Parent $MyInvocation.MyCommand.Definition
$solutionDir = Split-Path -Parent $scriptRoot
$repoRoot    = (git -C $solutionDir rev-parse --show-toplevel).Trim()
$csproj      = Join-Path $solutionDir 'Gmtl.HandyLib/Gmtl.HandyLib.csproj'
$testProj    = Join-Path $solutionDir 'Gmtl.HandyLib.Tests/Gmtl.HandyLib.Tests.csproj'
$outDir      = Join-Path $solutionDir 'artifacts/release'

function Write-Step([string]$msg) { Write-Host "`n==> $msg" -ForegroundColor Cyan }
function Fail([string]$msg) { Write-Host "ERROR: $msg" -ForegroundColor Red; exit 1 }
function Invoke-Checked([string]$what, [scriptblock]$cmd) {
  & $cmd
  if ($LASTEXITCODE -ne 0) { throw "$what failed (exit code $LASTEXITCODE)" }
}
function Invoke-Git { git -C $repoRoot @args }

# ---------------------------------------------------------------- 1. git state + access
Write-Step "Checking git"
if (-not (Test-Path (Join-Path $repoRoot ".github/workflows/$Workflow"))) {
  Fail ".github/workflows/$Workflow not found; nothing would publish the tag."
}
if (-not $AllowDirty) {
  $dirty = Invoke-Git status --porcelain
  if ($dirty) { Fail "Working tree is not clean (use -AllowDirty to override):`n$dirty" }
}
$branch = (Invoke-Git rev-parse --abbrev-ref HEAD).Trim()
if ($branch -eq 'HEAD') { Fail "Detached HEAD; check out a branch first." }

Invoke-Git fetch origin $branch --tags --quiet
if ($LASTEXITCODE -ne 0) { Fail "git fetch from origin failed; check your git credentials / network." }
$behind = [int](Invoke-Git rev-list --count "HEAD..origin/$branch")
if ($behind -gt 0) { Fail "$branch is $behind commit(s) behind origin/$branch. Pull first." }
$remoteUrl = (Invoke-Git remote get-url origin).Trim()
Write-Host "Branch $branch, in sync with $remoteUrl"

# ---------------------------------------------------------------- 2. compute + check version
Write-Step "Computing version"
$bytes    = [IO.File]::ReadAllBytes($csproj)
$hasBom   = $bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF
$original = [IO.File]::ReadAllText($csproj)
$m = [regex]::Match($original, '<Version>\s*(\d+)\.(\d+)\.(\d+)([-+][^<\s]*)?\s*</Version>')
if (-not $m.Success) { Fail "No <Version>x.y.z</Version> found in $csproj" }
$current = "$($m.Groups[1].Value).$($m.Groups[2].Value).$($m.Groups[3].Value)$($m.Groups[4].Value)"

if ($Version) {
  if ($Version -notmatch '^\d+\.\d+\.\d+(-[0-9A-Za-z.-]+)?$') { Fail "Invalid -Version '$Version'" }
  $newVersion = $Version
} else {
  [int]$maj = $m.Groups[1].Value; [int]$min = $m.Groups[2].Value; [int]$pat = $m.Groups[3].Value
  switch ($Bump) {
    'major' { $maj++; $min = 0; $pat = 0 }
    'minor' { $min++; $pat = 0 }
    'patch' { $pat++ }
  }
  $newVersion = "$maj.$min.$pat"
}
$tag = "v$newVersion"
Write-Host "Version: $current -> $newVersion"

if (Invoke-Git tag --list $tag) { Fail "Tag $tag already exists locally." }
if (Invoke-Git ls-remote --tags origin "refs/tags/$tag") { Fail "Tag $tag already exists on origin." }

# Registration lists every version with its listed flag. Unlisted versions still block re-use of
# the number, but are ignored for "latest" (nuget.org hides them and NuGet does not resolve to them).
$published = @(); $listed = @()
$reg = Invoke-WebRequest -Uri "https://api.nuget.org/v3/registration5-semver1/$($PackageId.ToLowerInvariant())/index.json" -SkipHttpErrorCheck
if ($reg.StatusCode -eq 200) {
  foreach ($page in ($reg.Content | ConvertFrom-Json).items) {
    $entries = if ($page.PSObject.Properties['items']) { $page.items } else { (Invoke-RestMethod $page.'@id').items }
    foreach ($e in $entries) {
      $published += $e.catalogEntry.version.ToLowerInvariant()
      if ($e.catalogEntry.listed -ne $false) { $listed += $e.catalogEntry.version }
    }
  }
} elseif ($reg.StatusCode -ne 404) {
  Fail "Could not read $PackageId versions from nuget.org (HTTP $($reg.StatusCode))."
}
if ($published -contains $newVersion.ToLowerInvariant()) {
  Fail "$PackageId $newVersion already exists on nuget.org (listed or unlisted); NuGet never allows re-using a version. Use -Version or -Bump to pick another."
}
$latest = $null
if ($listed.Count -gt 0) {
  $toSemVer = { param($v) [System.Management.Automation.SemanticVersion]::new(($v -replace '\+.*$', '')) }
  $latest = $listed | Sort-Object { & $toSemVer $_ } | Select-Object -Last 1
  Write-Host "Latest listed version on nuget.org: $latest"
  if ((& $toSemVer $newVersion) -lt (& $toSemVer $latest)) {
    $msg = "$newVersion is lower than the latest listed version $latest; consumers would not get it by default."
    if ($AllowLowerVersion) { Write-Warning $msg } else { Fail "$msg Use -Version, or -AllowLowerVersion to override." }
  }
}

# ---------------------------------------------------------------- 3. write version, test, pack
$updated = $original.Substring(0, $m.Index) + "<Version>$newVersion</Version>" + $original.Substring($m.Index + $m.Length)
[IO.File]::WriteAllText($csproj, $updated, [Text.UTF8Encoding]::new($hasBom))
$committed = $false

try {
  Push-Location $solutionDir

  if (-not $SkipTests) {
    Write-Step "Running tests"
    Invoke-Checked 'dotnet test' { dotnet test $testProj -c Release --nologo }
  }

  Write-Step "Packing $PackageId $newVersion (local pre-flight; CI builds the published package)"
  if (Test-Path $outDir) { Remove-Item $outDir -Recurse -Force }
  # GeneratePackageOnBuild=false: with it on, pack skips its own build and packs whatever is in bin/
  # (the test build does not compile netstandard2.0, so that asset would be stale or missing).
  Invoke-Checked 'dotnet pack' { dotnet pack $csproj -c Release -p:GeneratePackageOnBuild=false -o $outDir --nologo }
  $nupkg = Join-Path $outDir "$PackageId.$newVersion.nupkg"
  if (-not (Test-Path $nupkg)) { throw "Expected package not found: $nupkg" }

  # ------------------------------------------------------------ 4. summary + confirmation
  Write-Step "Release summary"
  $head = (Invoke-Git rev-parse --short HEAD).Trim()
  $rows = [ordered]@{
    'Package' = $PackageId
    'Version' = "$current -> $newVersion" + $(if ($latest) { "   (latest on nuget.org: $latest)" } else { '' })
    'Branch'  = "$branch @ $head"
    'Tests'   = if ($SkipTests) { 'SKIPPED locally (CI runs them)' } else { 'passed' }
    'Git'     = "commit 'Release $newVersion', tag $tag, push both to origin"
    'Publish' = "GitHub Actions workflow $Workflow (trusted publishing) on tag $tag"
  }
  foreach ($k in $rows.Keys) { Write-Host ('  {0,-8} {1}' -f $k, $rows[$k]) }
  Write-Host '  Local package:'
  Get-ChildItem $outDir | ForEach-Object { Write-Host ('    {0}  ({1:N0} KB)' -f $_.Name, ($_.Length / 1KB)) }
  $notes = [regex]::Match($updated, '<PackageReleaseNotes>([\s\S]*?)</PackageReleaseNotes>')
  if ($notes.Success) {
    $firstLines = ($notes.Groups[1].Value.Trim() -split "`r?`n" | Select-Object -First 3) -join "`n    "
    Write-Host "  Release notes (start):`n    $firstLines"
  }

  if ($DryRun) {
    Write-Step "Dry run: no commit, tag or push"
    return
  }

  if (-not $Yes) {
    Write-Host ''
    Write-Host "Pushing tag $tag starts the GitHub Actions release workflow, which publishes to nuget.org; a published version can only be unlisted, never re-used." -ForegroundColor Yellow
    $answer = Read-Host "Release $PackageId ${newVersion}? Type 'yes' to continue"
    if ($answer -ne 'yes') { throw "Release cancelled by user." }
  }

  # ------------------------------------------------------------ 5. commit, tag, push
  Write-Step "Committing and tagging $tag"
  Invoke-Git add -- $csproj
  $docXml = Join-Path $solutionDir 'Gmtl.HandyLib/HandyLib-Documentation.xml'
  if (Invoke-Git status --porcelain -- $docXml) { Invoke-Git add -- $docXml }
  Invoke-Checked 'git commit' { Invoke-Git commit -m "Release $newVersion" }
  $committed = $true
  Invoke-Checked 'git tag' { Invoke-Git tag -a $tag -m "Release $newVersion" }
}
catch {
  Write-Host "ERROR: $_" -ForegroundColor Red
  exit 1
}
finally {
  Pop-Location
  if (-not $committed) {
    # Nothing committed (failure, cancel or dry run): restore the csproj byte-for-byte.
    [IO.File]::WriteAllBytes($csproj, $bytes)
    if (-not $DryRun) { Write-Host "Rolled back version change in csproj." -ForegroundColor Yellow }
  }
}

Write-Step "Pushing $branch and $tag to origin"
Invoke-Git push --atomic origin $branch $tag
if ($LASTEXITCODE -ne 0) {
  Fail ("Push failed; nothing was published. The commit and tag $tag exist locally only. " +
        "Retry: git push --atomic origin $branch $tag   or undo: git tag -d $tag; git reset --soft HEAD~1")
}

$repoWeb = $remoteUrl -replace '^git@github\.com:', 'https://github.com/' -replace '\.git$', ''
Write-Host "`nTag $tag pushed. The release workflow now tests, packs and publishes to nuget.org:" -ForegroundColor Green
Write-Host "  $repoWeb/actions/workflows/$Workflow"
if (Get-Command gh -ErrorAction SilentlyContinue) { Write-Host "  or follow it here: gh run watch" }
