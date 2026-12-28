<#
  Spooler.ps1 - iSINAPSi PCXX1
  -Pulisci 1 : arresta lo Spooler, svuota la coda (%SystemRoot%\System32\spool\PRINTERS) e lo riavvia.
  Mostra sempre l'elenco delle stampanti installate (Win32_Printer).
#>
param([int]$Pulisci = 0)
$ErrorActionPreference = 'SilentlyContinue'
if ($Pulisci -eq 1) {
  $q = Join-Path $env:SystemRoot 'System32\spool\PRINTERS'
  Write-Output "##PROGRESS|10|Arresto servizio Spooler..."
  Write-Output "Arresto servizio Spooler..."
  Stop-Service -Name Spooler -Force
  Write-Output "##PROGRESS|40|Eliminazione file in coda..."
  $files = Get-ChildItem -LiteralPath $q -Force -File
  $n = @($files).Count; $size = [double](($files | Measure-Object -Property Length -Sum).Sum)
  $files | Remove-Item -Force -ErrorAction SilentlyContinue
  $rest = @(Get-ChildItem -LiteralPath $q -Force -File).Count
  Write-Output ("File di coda eliminati: {0} ({1:N1} KB). Rimasti: {2}" -f ($n - $rest), ($size / 1KB), $rest)
  Write-Output "##PROGRESS|70|Avvio servizio Spooler..."
  Write-Output "Avvio servizio Spooler..."
  Start-Service -Name Spooler
  Write-Output "Stato Spooler: $((Get-Service -Name Spooler).Status)"
  Write-Output ""
}
Write-Output "##PROGRESS|90|Lettura stampanti installate..."
Write-Output "Stampanti installate:"
$pr = Get-CimInstance Win32_Printer | Sort-Object Name
if (-not $pr) { Write-Output "  Nessuna stampante trovata." }
foreach ($p in $pr) {
  $def = if ($p.Default) { ' [PREDEFINITA]' } else { '' }
  $off = if ($p.WorkOffline) { ' [OFFLINE]' } else { '' }
  Write-Output "* $($p.Name)$def$off"
  Write-Output "    Driver: $($p.DriverName)   Porta: $($p.PortName)   Condivisa: $($p.Shared)"
}
Write-Output "##PROGRESS|100|Completato"
