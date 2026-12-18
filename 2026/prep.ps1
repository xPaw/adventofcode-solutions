param([int] $Day = (Get-Date).Day)

$ErrorActionPreference = "Stop"

$Year = (Get-Date).Year

foreach ($Folder in "Data", "DataExamples") {
	$FolderPath = Join-Path $PSScriptRoot $Folder
	New-Item -Path $FolderPath -ItemType Directory -Force | Out-Null

	# Pad answers to one "part1 | part2" line per day, line N being day N
	$AnswersPath = Join-Path $FolderPath "answers.txt"
	$Answers = @()

	if (Test-Path $AnswersPath) {
		$Text = [IO.File]::ReadAllText($AnswersPath).Replace("`r", "").TrimEnd()

		if ($Text.Length -gt 0) {
			$Answers = $Text.Split("`n")
		}
	}

	if ($Answers.Count -lt $Day) {
		$Answers += @("0 | 0") * ($Day - $Answers.Count)
		[IO.File]::WriteAllText($AnswersPath, ($Answers -join "`n") + "`n")
	}
}

$ExamplePath = Join-Path $PSScriptRoot "DataExamples\day$Day.txt"

if (-not (Test-Path $ExamplePath)) {
	New-Item -Path $ExamplePath -ItemType File | Out-Null
}

$SolutionPath = Join-Path $PSScriptRoot "Answers\Solutions\Day$Day.cs"

if (-not (Test-Path $SolutionPath)) {
	$Template = Get-Content -Path (Join-Path $PSScriptRoot "Answers\Solutions\Day0.cs") -Raw
	$Template = $Template -replace [regex]::Escape("[Answer(0)]"), "[Answer($Day)]" -replace "class Day0", "class Day$Day"
	Set-Content -Path $SolutionPath -Value $Template -NoNewline
}

$InputPath = Join-Path $PSScriptRoot "Data\day$Day.txt"

if (-not (Test-Path $InputPath) -or (Get-Item $InputPath).Length -eq 0) {
	$CookiePath = Join-Path $PSScriptRoot ".cookie"

	if (-not (Test-Path $CookiePath)) {
		throw "Missing $CookiePath, it must contain the adventofcode.com session cookie value"
	}

	$Cookie = (Get-Content -Path $CookiePath -Raw).Trim()

	# Download to a temporary file so a failed request leaves no partial input
	$TempPath = "$InputPath.tmp"
	Invoke-WebRequest -UseBasicParsing -Uri "https://adventofcode.com/$Year/day/$Day/input" -Headers @{ Cookie = "session=$Cookie" } -OutFile $TempPath
	Move-Item -Path $TempPath -Destination $InputPath -Force
}

Start-Process "https://adventofcode.com/$Year/day/$Day"

code $PSScriptRoot
code $SolutionPath
