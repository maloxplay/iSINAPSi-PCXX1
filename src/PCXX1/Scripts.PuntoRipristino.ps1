<#
  PuntoRipristino.ps1 - iSINAPSi PCXX1
  Exit code: 0 = creato, 2 = non creato perche' ne esiste uno recente (limite Windows 24h), 1 = errore
#>
param([string]$Descrizione = 'iSINAPSi PCXX1')
$ErrorActionPreference = 'Stop'
try {
  $w = $null
  Checkpoint-Computer -Description $Descrizione -RestorePointType MODIFY_SETTINGS -WarningVariable w -WarningAction SilentlyContinue
  if ($w) {
    Write-Output "AVVISO: $($w -join ' ')"
    Write-Output "Windows crea al massimo un punto di ripristino ogni 24 ore: si usa quello esistente."
    exit 2
  }
  Write-Output "Punto di ripristino creato: '$Descrizione'"
  exit 0
} catch {
  Write-Output "ERRORE: $($_.Exception.Message)"
  Write-Output "Verificare che la Protezione sistema sia attiva sull'unita' C: (sysdm.cpl > Protezione sistema)."
  exit 1
}
