param(
    [string]$Solution = "./DemoApp.sln"
)

$ErrorActionPreference = "Stop"

Write-Host "[INFO] Running dotnet test for solution: $Solution"
if (-not (Test-Path $Solution)) {
    Write-Error "Solution file not found: $Solution"
}

dotnet test $Solution --nologo --verbosity minimal
