# Builds dist\YourTime.exe with the C# compiler that ships with Windows (no SDK needed).
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
Add-Type -AssemblyName System.Drawing

if (-not (Test-Path app.ico)) {
    $bmp = New-Object System.Drawing.Bitmap 256, 256
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = 'AntiAlias'; $g.Clear([System.Drawing.Color]::Transparent)
    $bg = New-Object System.Drawing.Drawing2D.LinearGradientBrush ([System.Drawing.Point]::new(0,0)), ([System.Drawing.Point]::new(256,256)), ([System.Drawing.Color]::FromArgb(15,22,32)), ([System.Drawing.Color]::FromArgb(27,60,80))
    $g.FillEllipse($bg, 8, 8, 240, 240)
    $pen = New-Object System.Drawing.Pen ([System.Drawing.Color]::FromArgb(45,212,191)), 18
    $pen.StartCap = 'Round'; $pen.EndCap = 'Round'; $pen.LineJoin = 'Round'
    $g.DrawEllipse($pen, 44, 44, 168, 168)
    $g.DrawLines($pen, @([System.Drawing.Point]::new(128,84), [System.Drawing.Point]::new(128,132), [System.Drawing.Point]::new(164,156)))
    $g.Dispose()
    $ms = New-Object System.IO.MemoryStream
    $bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
    $png = $ms.ToArray()
    $fs = [System.IO.File]::Create((Join-Path $PSScriptRoot 'app.ico'))
    $w = New-Object System.IO.BinaryWriter $fs
    $w.Write([uint16]0); $w.Write([uint16]1); $w.Write([uint16]1)
    $w.Write([byte]0); $w.Write([byte]0); $w.Write([byte]0); $w.Write([byte]0)
    $w.Write([uint16]1); $w.Write([uint16]32); $w.Write([uint32]$png.Length); $w.Write([uint32]22)
    $w.Write($png); $w.Close()
}

New-Item -ItemType Directory -Force dist | Out-Null
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $csc /nologo /target:winexe /optimize+ /out:dist\YourTime.exe /win32icon:app.ico `
    /r:System.Windows.Forms.dll /r:System.Drawing.dll (Get-ChildItem src -Recurse -Filter *.cs | ForEach-Object { $_.FullName })
if ($LASTEXITCODE -ne 0) { throw "build failed" }
Write-Host "OK: dist\YourTime.exe"
