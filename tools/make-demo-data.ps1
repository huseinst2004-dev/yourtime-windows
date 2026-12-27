# Creates a folder with made-up usage data (no real data) so the app can be shown
# and screenshotted without exposing anyone's habits:
#   powershell -File tools/make-demo-data.ps1 -Dir C:\temp\yt-demo -Lang en
#   dist\YourTime.exe --data=C:\temp\yt-demo
param(
    [Parameter(Mandatory = $true)][string]$Dir,
    [string]$Lang = 'en',
    [int]$Days = 14,
    [int]$Seed = 7
)
$ErrorActionPreference = 'Stop'
New-Item -ItemType Directory -Force $Dir | Out-Null
$rng = New-Object System.Random $Seed
$epoch = [datetime]::SpecifyKind([datetime]'1970-01-01', 'Utc')

# app, weight, display name
$apps = @(
    @('chrome', 36, 'Google Chrome'), @('code', 26, 'Visual Studio Code'), @('winword', 10, 'Microsoft Word'),
    @('excel', 7, 'Microsoft Excel'), @('spotify', 9, 'Spotify'), @('vlc', 7, 'VLC media player'),
    @('windowsterminal', 5, 'Windows Terminal')
)
$bag = @(); foreach ($a in $apps) { for ($i = 0; $i -lt $a[1]; $i++) { $bag += $a[0] } }

$lines = New-Object System.Collections.Generic.List[string]
for ($d = $Days; $d -ge 0; $d--) {
    $day = (Get-Date).Date.AddDays(-$d)
    $weekend = $day.DayOfWeek -in 'Friday', 'Saturday'
    $startH = 9 + $rng.Next(0, 2); $endH = if ($weekend) { 20 } else { 22 }
    $t = $day.AddHours($startH).AddMinutes($rng.Next(0, 40))
    $stop = $day.AddHours($endH)
    $app = $bag[$rng.Next($bag.Count)]
    while ($t -lt $stop) {
        if ($t.Date -eq (Get-Date).Date -and $t -gt (Get-Date).AddMinutes(-1)) { break }
        # a block of one app, 3 to 40 minutes, stored as one-minute rows like the real tracker
        $len = $rng.Next(3, 40)
        if ($rng.Next(0, 5) -eq 0) { $app = $bag[$rng.Next($bag.Count)] }
        for ($m = 0; $m -lt $len; $m++) {
            $s = [int64]([datetime]::SpecifyKind($t, 'Local').ToUniversalTime() - $epoch).TotalMilliseconds
            $lines.Add("$s,$($s + 60000),$app")
            $t = $t.AddMinutes(1)
            if ($t -ge $stop) { break }
        }
        # idle gap (lunch, away, break)
        $gap = if ($rng.Next(0, 6) -eq 0) { $rng.Next(30, 90) } else { $rng.Next(2, 18) }
        $t = $t.AddMinutes($gap)
    }
}
Set-Content -Path (Join-Path $Dir 'sessions.csv') -Value $lines -Encoding ASCII
Set-Content -Path (Join-Path $Dir 'names.txt') -Value ($apps | ForEach-Object { "$($_[0])=$($_[2])" }) -Encoding UTF8
Set-Content -Path (Join-Path $Dir 'settings.txt') -Value @("lang=$Lang", 'idle=5', 'keep=90', 'nudges=0', 'autostart=0', 'onboarded=1',
    'ex=lockapp', 'ex=shellexperiencehost', 'ex=explorer', 'ex=yourtime') -Encoding UTF8
# id|name|kind (0 active, 1 rest)|days bitmask|start minute|end minute|daily limit minutes|on
Set-Content -Path (Join-Path $Dir 'schedules.txt') -Value @(
    '1|Work hours|0|95|540|1020|360|1',
    '2|Sleep|1|127|1380|420|0|1',
    '3|Evening wind-down|1|127|1260|1380|0|1') -Encoding UTF8
"{0} rows in {1}" -f $lines.Count, $Dir
