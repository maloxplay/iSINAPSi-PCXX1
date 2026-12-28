<#
  EventiErrore.ps1 - iSINAPSi PCXX1 (solo lettura)
  Eventi critici (Level 1) ed errori (Level 2) degli ultimi N giorni nei registri System e Application.
  Cmdlet: Get-WinEvent -FilterHashtable (Microsoft.PowerShell.Diagnostics, documentazione Microsoft Learn).
#>
param([int]$Giorni = 7, [int]$Max = 300)
$ErrorActionPreference = 'SilentlyContinue'
foreach ($log in 'System', 'Application') {
  "===== Registro $log - critici ed errori degli ultimi $Giorni giorni (max $Max) ====="
  $ev = @(Get-WinEvent -FilterHashtable @{ LogName = $log; Level = 1, 2; StartTime = (Get-Date).AddDays(-$Giorni) } -MaxEvents $Max)
  if ($ev.Count -eq 0) { "Nessun evento."; ""; continue }
  foreach ($e in $ev) {
    $msg = if ($e.Message) { ($e.Message -split "`r?`n")[0] } else { '(messaggio non disponibile)' }
    "$($e.TimeCreated.ToString('yyyy-MM-dd HH:mm:ss')) | $($e.LevelDisplayName) | ID $($e.Id) | $($e.ProviderName) | $msg"
  }
  ""
}
