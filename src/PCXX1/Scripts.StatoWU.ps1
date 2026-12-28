<#
  StatoWU.ps1 - iSINAPSi PCXX1 (sola lettura)
#>
$ErrorActionPreference = 'SilentlyContinue'
"Servizi:"
foreach ($s in 'wuauserv', 'bits', 'UsoSvc', 'WaaSMedicSvc', 'DoSvc') {
  $svc = Get-Service -Name $s
  if ($svc) { "  {0,-14} stato: {1,-8} avvio: {2}" -f $s, $svc.Status, $svc.StartType } else { "  {0,-14} non presente" -f $s }
}
""
$t = Get-ScheduledTask -TaskPath '\iSINAPSi\' -TaskName 'BloccoWU'
if ($t) { "Attivita' \iSINAPSi\BloccoWU: presente ($($t.State)) -> blocco BloccoWU attivo" } else { "Attivita' \iSINAPSi\BloccoWU: assente" }
# Percorso legacy delle versioni precedenti
$old = Get-ScheduledTask -TaskPath '\ELECTROSYSTEM\' -TaskName 'BloccoWU'
if ($old) { "Attivita' legacy \ELECTROSYSTEM\BloccoWU: presente ($($old.State)) -> blocco di una versione precedente attivo (Ripristina la rimuove)" }
$au = Get-ItemProperty 'HKLM:\SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate\AU'
if ($au -and $au.NoAutoUpdate -eq 1) { "Criterio NoAutoUpdate: 1 (aggiornamenti automatici disattivati da criterio)" } else { "Criterio NoAutoUpdate: non impostato" }
$dl = Join-Path $env:SystemRoot 'SoftwareDistribution\Download'
$sz = [double]((Get-ChildItem -LiteralPath $dl -Force -Recurse -File | Measure-Object -Property Length -Sum).Sum)
"Aggiornamenti scaricati in {0}: {1:N1} MB" -f $dl, ($sz / 1MB)
