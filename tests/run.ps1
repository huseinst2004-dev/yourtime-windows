# Compiles and runs the unit tests with the C# compiler that ships with Windows.
$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot)
New-Item -ItemType Directory -Force dist | Out-Null
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$model = Get-ChildItem src\Model -Filter *.cs | ForEach-Object { $_.FullName }
& $csc /nologo /target:exe /out:dist\tests.exe $model tests\Tests.cs
if ($LASTEXITCODE -ne 0) { throw "test build failed" }
& dist\tests.exe
exit $LASTEXITCODE
