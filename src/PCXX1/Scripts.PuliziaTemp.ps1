<#
  PuliziaTemp.ps1 - iSINAPSi PCXX1
  Pulizia dei file temporanei con misura dello spazio liberato per cartella.
  Righe "##PROGRESS|<percentuale>|<testo>" = avanzamento per l'app (non mostrate nel registro).
  Il punto di ripristino viene creato dall'app prima di avviare lo script.
#>
param([int]$Prefetch = 0, [int]$Dism = 0)
$ErrorActionPreference = 'SilentlyContinue'
$script:totale = [double]0
$script:step = 0
$script:steps = 7 + $Dism

function Prog([double]$frac, [string]$text) {
  $p = [int][math]::Min(100, [math]::Floor((($script:step + $frac) / $script:steps) * 100))
  Write-Output "##PROGRESS|$p|$text"
}
function NextStep([string]$titolo) {
  Write-Output $titolo
  Prog 0 $titolo.Trim()
}
function Dim($path) {
  [double]((Get-ChildItem -LiteralPath $path -Force -Recurse -File -ErrorAction SilentlyContinue | Measure-Object -Property Length -Sum).Sum)
}
function Pulisci($path) {
  if (-not (Test-Path -LiteralPath $path)) { return }
  $files = @(Get-ChildItem -LiteralPath $path -Force -Recurse -File -ErrorAction SilentlyContinue)
  $prima = [double](($files | Measure-Object -Property Length -Sum).Sum)
  $n = $files.Count; $i = 0
  $ogni = [math]::Max(1, [int]($n / 50))
  foreach ($f in $files) {
    $i++
    Remove-Item -LiteralPath $f.FullName -Force -ErrorAction SilentlyContinue
    if ($i % $ogni -eq 0 -or $i -eq $n) { Prog ($i / [math]::Max(1, $n)) "Eliminazione file $i/$n in $path" }
  }
  # cartelle rimaste vuote
  Get-ChildItem -LiteralPath $path -Force -Directory -ErrorAction SilentlyContinue |
    Remove-Item -Force -Recurse -ErrorAction SilentlyContinue
  $dopo = Dim $path
  $lib = [math]::Max(0, $prima - $dopo)
  $script:totale += $lib
  Write-Output ("  {0,-62} {1,10:N1} MB" -f $path, ($lib / 1MB))
}

$freeBefore = (Get-PSDrive C).Free
Write-Output ("Spazio libero su C: prima della pulizia: {0:N2} GB" -f ($freeBefore / 1GB))

NextStep "[1] Temp dell'utente corrente e di tutti i profili"
Pulisci $env:TEMP
Get-ChildItem 'C:\Users' -Directory -Force | ForEach-Object {
  foreach ($sub in 'AppData\Local\Temp', 'AppData\Local\Microsoft\Windows\INetCache', 'AppData\Local\CrashDumps') {
    $p = Join-Path $_.FullName $sub
    if ($p -ne $env:TEMP) { Pulisci $p }
  }
}

$script:step = 1
NextStep "[2] Temp di sistema"
Pulisci 'C:\Windows\Temp'

$script:step = 2
if ($Prefetch -eq 1) {
  NextStep "[3] Prefetch (verra' ricostruito da Windows: i primi avvii delle app saranno piu' lenti)"
  Pulisci 'C:\Windows\Prefetch'
} else {
  NextStep "[3] Prefetch: escluso"
}

$script:step = 3
NextStep "[4] Cache download di Windows Update"
$attivi = @()
foreach ($s in 'wuauserv', 'bits') {
  $svc = Get-Service -Name $s
  if ($svc -and $svc.Status -eq 'Running') { Prog 0 "Arresto servizio $s..."; $attivi += $s; Stop-Service -Name $s -Force }
}
Pulisci 'C:\Windows\SoftwareDistribution\Download'
foreach ($s in $attivi) { Prog 1 "Riavvio servizio $s..."; Start-Service -Name $s }

$script:step = 4
NextStep "[5] Cache Ottimizzazione recapito"
Delete-DeliveryOptimizationCache -Force
Write-Output "  Cache Ottimizzazione recapito svuotata."

$script:step = 5
NextStep "[6] Report errori e dump di memoria"
Pulisci 'C:\ProgramData\Microsoft\Windows\WER\ReportArchive'
Pulisci 'C:\ProgramData\Microsoft\Windows\WER\ReportQueue'
Pulisci 'C:\Windows\Minidump'
if (Test-Path 'C:\Windows\MEMORY.DMP') {
  $m = (Get-Item 'C:\Windows\MEMORY.DMP' -Force).Length
  Remove-Item 'C:\Windows\MEMORY.DMP' -Force
  if (-not (Test-Path 'C:\Windows\MEMORY.DMP')) { $script:totale += $m; Write-Output ("  {0,-62} {1,10:N1} MB" -f 'C:\Windows\MEMORY.DMP', ($m / 1MB)) }
}

$script:step = 6
NextStep "[7] Cestino (tutte le unita')"
$rb = [double]0
Get-PSDrive -PSProvider FileSystem | ForEach-Object {
  $p = Join-Path $_.Root '$Recycle.Bin'
  if (Test-Path -LiteralPath $p) { $rb += Dim $p }
}
Prog 0.5 "Svuotamento Cestino..."
Clear-RecycleBin -Force
$rbAfter = [double]0
Get-PSDrive -PSProvider FileSystem | ForEach-Object {
  $p = Join-Path $_.Root '$Recycle.Bin'
  if (Test-Path -LiteralPath $p) { $rbAfter += Dim $p }
}
$rbLib = [math]::Max(0, $rb - $rbAfter); $script:totale += $rbLib
Write-Output ("  {0,-62} {1,10:N1} MB" -f 'Cestino', ($rbLib / 1MB))

if ($Dism -eq 1) {
  $script:step = 7
  NextStep "[8] DISM /StartComponentCleanup in corso (puo' richiedere diversi minuti)..."
  $f1 = (Get-PSDrive C).Free
  Dism.exe /Online /Cleanup-Image /StartComponentCleanup | Out-Null
  $f2 = (Get-PSDrive C).Free
  Write-Output ("  DISM completato (codice {0}). Spazio recuperato da DISM: {1:N1} MB" -f $LASTEXITCODE, (($f2 - $f1) / 1MB))
}

Write-Output "##PROGRESS|100|Pulizia completata"
$freeAfter = (Get-PSDrive C).Free
Write-Output ""
Write-Output ("Totale misurato nelle cartelle pulite: {0:N2} GB ({1:N0} MB)" -f ($script:totale / 1GB), ($script:totale / 1MB))
Write-Output "I file in uso non possono essere eliminati e restano al loro posto. Si consiglia un riavvio."
