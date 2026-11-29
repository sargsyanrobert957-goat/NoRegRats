<#
.SYNOPSIS
  Turns NoRegRats run logs (run_*.json, written by the game's RunLog) into one HTML report with graphs.

.DESCRIPTION
  Collect the "Analytics" folders from every machine the game was played on (the title screen's
  "Playtest data" link opens it; on Windows it is %USERPROFILE%\AppData\LocalLow\Rob\NoRegRats\Analytics)
  into one folder, then run this script on it. It writes NoRegRats_Analytics_Report.html in that
  folder: outcomes, run times, deaths by part of the level and by cause, time spent in each part,
  how far players got, items taken and the Rat King fight. Open it in any browser.

.EXAMPLE
  powershell -ExecutionPolicy Bypass -File Analytics\MakeReport.ps1
  (reads this machine's game folder)

.EXAMPLE
  powershell -ExecutionPolicy Bypass -File Analytics\MakeReport.ps1 -Folder C:\Showcase\Logs
#>
param(
    [string]$Folder = (Join-Path $env:USERPROFILE "AppData\LocalLow\Rob\NoRegRats\Analytics")
)

$files = @(Get-ChildItem -Path $Folder -Filter "run_*.json" -Recurse -ErrorAction SilentlyContinue)
if ($files.Count -eq 0) { Write-Host "No run_*.json files in $Folder"; exit 1 }
$runs = @($files | ForEach-Object { Get-Content $_.FullName -Raw | ConvertFrom-Json })
$n = $runs.Count
$sections = @("Street", "Station", "Sewers", "Arena")

function Enc([string]$s) { return [System.Net.WebUtility]::HtmlEncode($s) }
function Pct([double]$part, [double]$whole) { if ($whole -le 0) { return "0%" } return ("{0:N0}%" -f (100.0 * $part / $whole)) }
function Mins([double]$s) { return ("{0}:{1:00}" -f [math]::Floor($s / 60), [math]::Floor($s % 60)) }
function Median([double[]]$v) { if ($v.Count -eq 0) { return 0 } $s = $v | Sort-Object; $m = [math]::Floor($s.Count / 2); if ($s.Count % 2) { return $s[$m] } return ($s[$m - 1] + $s[$m]) / 2 }

# Horizontal bar chart as inline SVG: rows of (label, value, text shown).
function Bars($title, $rows, [string]$color = "#c0392b") {
    if ($rows.Count -eq 0) { return "<h3>$(Enc $title)</h3><p class='none'>No data.</p>" }
    $max = ($rows | Measure-Object -Property Value -Maximum).Maximum; if ($max -le 0) { $max = 1 }
    $h = 30 * $rows.Count + 10
    $svg = "<svg viewBox='0 0 640 $h' width='100%' role='img' aria-label='$(Enc $title)'>"
    $y = 5
    foreach ($r in $rows) {
        $w = [math]::Max(2, 380 * $r.Value / $max)
        $svg += "<text x='0' y='$($y + 17)' class='lbl'>$(Enc $r.Label)</text><rect x='200' y='$y' width='$w' height='22' rx='3' fill='$color'/><text x='$(205 + $w)' y='$($y + 17)' class='val'>$(Enc $r.Text)</text>"
        $y += 30
    }
    return "<h3>$(Enc $title)</h3>$svg</svg>"
}
function Row($label, $value, $text) { return [pscustomobject]@{ Label = $label; Value = [double]$value; Text = $text } }

# --- Numbers ---
$won = @($runs | Where-Object outcome -eq "won").Count
$lost = @($runs | Where-Object outcome -eq "lost").Count
$quit = @($runs | Where-Object { $_.outcome -eq "quit" -or $_.outcome -eq "playing" }).Count
$times = @($runs | ForEach-Object { [double]$_.seconds })
$wonTimes = @($runs | Where-Object outcome -eq "won" | ForEach-Object { [double]$_.seconds })
$deaths = @($runs | ForEach-Object { $_.deathList } | Where-Object { $_ -ne $null })
$avgDeaths = ($runs | Measure-Object -Property deaths -Average).Average

$deathsBySection = foreach ($s in $sections) { $c = @($deaths | Where-Object section -eq $s).Count; Row $s $c "$c" }
$causes = $deaths | Group-Object cause | Sort-Object Count -Descending | Select-Object -First 10
$deathsByCause = foreach ($g in $causes) { Row $g.Name $g.Count "$($g.Count)" }
$timeBySection = foreach ($s in $sections) {
    $avg = ($runs | ForEach-Object { ($_.sections | Where-Object name -eq $s).seconds } | Measure-Object -Average).Average
    Row $s $avg (Mins $avg)
}
$reach = @(
    (Row "Started" $n "$n"),
    (Row "Checkpoint 1 (station)" @($runs | Where-Object { $_.checkpoints.name -contains "Checkpoint 1" }).Count ""),
    (Row "Checkpoint 2 (sewers)" @($runs | Where-Object { $_.checkpoints.name -contains "Checkpoint 2" }).Count ""),
    (Row "Checkpoint 3 (boss)" @($runs | Where-Object { $_.checkpoints.name -contains "Checkpoint 3" }).Count ""),
    (Row "Reached the Rat King" @($runs | Where-Object { $_.boss.reached }).Count ""),
    (Row "Got him to phase 2" @($runs | Where-Object { $_.boss.phaseTwo }).Count ""),
    (Row "Beat him" @($runs | Where-Object { $_.boss.defeated }).Count ""),
    (Row "Won (escaped)" $won "")
)
foreach ($r in $reach) { $r.Text = "$([int]$r.Value) ($(Pct $r.Value $n))" }
$items = foreach ($it in @("Brass knuckles", "Skateboard", "Heart")) { $c = @($runs | Where-Object { $_.items.name -contains $it }).Count; Row $it $c "$c ($(Pct $c $n))" }
$cheeseTaken = ($runs | ForEach-Object { @($_.items | Where-Object { $_.name -like "cheese*" }).Count } | Measure-Object -Average).Average
$cheeseEaten = ($runs | Measure-Object -Property cheeseEaten -Average).Average
$tired = ($runs | ForEach-Object { $_.boss.timesTired } | Measure-Object -Sum).Sum
$missed = ($runs | ForEach-Object { $_.boss.finishersMissed } | Measure-Object -Sum).Sum
$fights = ($runs | ForEach-Object { $_.boss.fightsStarted } | Measure-Object -Sum).Sum

# --- Page ---
$table = ($runs | Sort-Object started | ForEach-Object {
    "<tr><td>$(Enc $_.started)</td><td>$(Enc $_.outcome)</td><td>$(Mins $_.seconds)</td><td>$($_.deaths)</td><td>$(Enc (($_.items | ForEach-Object name) -join ', '))</td><td>$(if ($_.boss.defeated) { 'beaten' } elseif ($_.boss.reached) { 'reached' } else { '-' })</td></tr>"
}) -join "`n"

$html = @"
<!doctype html><html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
<title>NoRegRats Analytics</title>
<style>
 body { font-family: Segoe UI, Arial, sans-serif; margin: 24px auto; max-width: 900px; padding: 0 16px; color: #222; background: #f7f5ef; }
 h1 { margin-bottom: 0; } .sub { color: #666; margin-top: 4px; }
 .cards { display: grid; grid-template-columns: repeat(auto-fit, minmax(150px, 1fr)); gap: 12px; margin: 20px 0; }
 .card { background: #fff; border: 2px solid #222; border-radius: 6px; padding: 12px; }
 .card b { display: block; font-size: 26px; } .card span { color: #555; font-size: 13px; }
 section { background: #fff; border: 2px solid #222; border-radius: 6px; padding: 8px 16px 16px; margin: 16px 0; }
 svg text { font-size: 14px; fill: #222; } .val { font-weight: bold; } .none { color: #888; }
 table { border-collapse: collapse; width: 100%; font-size: 13px; } td, th { border-bottom: 1px solid #ddd; padding: 4px 6px; text-align: left; }
</style></head><body>
<h1>NoRegRats: playtest analytics</h1>
<p class="sub">$n runs from $(Enc $Folder), made $(Get-Date -Format "yyyy-MM-dd HH:mm").</p>
<div class="cards">
 <div class="card"><b>$n</b><span>runs</span></div>
 <div class="card"><b>$(Pct $won $n)</b><span>won ($won), lost $lost, quit $quit</span></div>
 <div class="card"><b>$(Mins (Median $times))</b><span>median run length</span></div>
 <div class="card"><b>$(if ($wonTimes.Count) { Mins (Median $wonTimes) } else { '-' })</b><span>median time to win</span></div>
 <div class="card"><b>$("{0:N1}" -f $avgDeaths)</b><span>deaths per run</span></div>
</div>
<section>$(Bars "How far players got" $reach "#2e86c1")</section>
<section>$(Bars "Deaths by part of the level" $deathsBySection)</section>
<section>$(Bars "What killed them (the last hit)" $deathsByCause)</section>
<section>$(Bars "Average time in each part (minutes:seconds)" $timeBySection "#7d6608")</section>
<section>$(Bars "Items taken (share of runs)" $items "#1e8449")
<p>Cheese: $("{0:N1}" -f $cheeseTaken) picked up and $("{0:N1}" -f $cheeseEaten) eaten per run.</p></section>
<section><h3>The Rat King</h3>
<p>Fights started: $fights. Times he was left tired: $tired; finishing blows missed: $missed ($(Pct $missed $tired) of chances).</p></section>
<section><h3>Every run</h3><table><tr><th>Started</th><th>Outcome</th><th>Length</th><th>Deaths</th><th>Items</th><th>Rat King</th></tr>
$table
</table></section>
</body></html>
"@
$out = Join-Path $Folder "NoRegRats_Analytics_Report.html"
[IO.File]::WriteAllText($out, $html, (New-Object Text.UTF8Encoding($false)))
Write-Host "Report: $out"
