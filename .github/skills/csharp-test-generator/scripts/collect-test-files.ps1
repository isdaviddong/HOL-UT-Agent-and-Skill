$ErrorActionPreference = "Stop"

Write-Host "[INFO] Source files (.cs)"
Get-ChildItem -Path ./src -Recurse -Filter *.cs | ForEach-Object { $_.FullName }

Write-Host ""
Write-Host "[INFO] Test files (.cs)"
Get-ChildItem -Path ./tests -Recurse -Filter *.cs | ForEach-Object { $_.FullName }
