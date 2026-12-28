<#
  PuliziaWU.ps1 - iSINAPSi PCXX1
  Elimina gli aggiornamenti scaricati (C:\Windows\SoftwareDistribution\Download).
  Righe "##PROGRESS|<percentuale>|<testo>" = avanzamento per l'app.
#>
param([int]$Dism = 0)
$ErrorActionPreference = 'SilentlyContinue'
$dir = Join-Path $env:SystemRoot 'SoftwareDistribution\Download'
$fine = if ($Dism -eq 1) { 50 } else { 95 }
function Dim($p) { [double]((Get-ChildItem -LiteralPath $p -Force -Recurse -File -ErrorAction SilentlyContinue | Measure-Object -Property Length -Sum).Sum) }

Write-Output "##PROGRESS|2|Calcolo dimensione aggiornamenti scaricati..."
$files = @(Get-ChildItem -LiteralPath $dir -Force -Recurse -File -ErrorAction SilentlyContinue)
$prima = [double](($files | Measure-Object -Property Length -Sum).Sum)
Write-Output ("Dimensione attuale di {0}: {1:N1} MB in {2} file" -f $dir, ($prima / 1MB), $files.Count)
$attivi = @()
foreach ($s in 'wuauserv', 'bits') {
  $svc = Get-Service -Name $s
  if ($svc -and $svc.Status -eq 'Running') {
    Write-Output "##PROGRESS|5|Arresto servizio $s..."
    Write-Output "Arresto servizio $s..."
    $attivi += $s; Stop-Service -Name $s -Force
  }
}
$n = $files.Count; $i = 0; $ogni = [math]::Max(1, [int]($n / 50))
foreach ($f in $files) {
  $i++
  Remove-Item -LiteralPath $f.FullName -Force -ErrorAction SilentlyContinue
  if ($i % $ogni -eq 0 -or $i -eq $n) {
    $p = 10 + [int](($i / [math]::Max(1, $n)) * ($fine - 15))
    Write-Output "##PROGRESS|$p|Eliminazione file $i/$n"
  }
}
Get-ChildItem -LiteralPath $dir -Force -Directory | Remove-Item -Force -Recurse -ErrorAction SilentlyContinue
foreach ($s in $attivi) { Write-Output "##PROGRESS|$fine|Riavvio servizio $s..."; Write-Output "Riavvio servizio $s..."; Start-Service -Name $s }
$dopo = Dim $dir
Write-Output ("Aggiornamenti scaricati eliminati: {0:N1} MB (rimasti {1:N1} MB di file in uso)" -f (($prima - $dopo) / 1MB), ($dopo / 1MB))

if ($Dism -eq 1) {
  # Nessun dato di avanzamento da DISM: la barra resta sulla fase completata (nessuna percentuale inventata)
  Write-Output "##PROGRESS|$fine|DISM /StartComponentCleanup in corso (fase 2 di 2)..."
  $free1 = (Get-PSDrive C).Free
  Write-Output "DISM /StartComponentCleanup in corso (puo' richiedere diversi minuti)..."
  Dism.exe /Online /Cleanup-Image /StartComponentCleanup | Out-Null
  $free2 = (Get-PSDrive C).Free
  Write-Output ("DISM completato (codice {0}). Spazio recuperato da DISM: {1:N1} MB" -f $LASTEXITCODE, (($free2 - $free1) / 1MB))
}
Write-Output "##PROGRESS|100|Pulizia aggiornamenti completata"
