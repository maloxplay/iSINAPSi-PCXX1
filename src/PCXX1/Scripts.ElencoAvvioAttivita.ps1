<#
  ElencoAvvioAttivita.ps1 - iSINAPSi PCXX1 (solo lettura)
  Attivita' pianificate che partono all'accesso o all'avvio del sistema.
  Cmdlet: Get-ScheduledTask (modulo ScheduledTasks, documentazione Microsoft Learn).
  I trigger sono oggetti CIM MSFT_TaskLogonTrigger / MSFT_TaskBootTrigger (gli stessi creati da New-ScheduledTaskTrigger -AtLogOn / -AtStartup).
  Uscita: TASK|TaskPath|TaskName|State|Author|Azione|Trigger
#>
$ErrorActionPreference = 'SilentlyContinue'
$n = 0
foreach ($t in Get-ScheduledTask) {
  $tr = @($t.Triggers | Where-Object { $_.CimClass.CimClassName -in 'MSFT_TaskLogonTrigger', 'MSFT_TaskBootTrigger' })
  if ($tr.Count -eq 0) { continue }
  $kind = (($tr | ForEach-Object { if ($_.CimClass.CimClassName -eq 'MSFT_TaskLogonTrigger') { 'accesso' } else { 'avvio' } }) | Select-Object -Unique) -join ','
  $act = (@($t.Actions) | ForEach-Object { if ($_.Execute) { ($_.Execute + ' ' + $_.Arguments).Trim() } else { $_.CimClass.CimClassName } }) -join ' ; '
  $act = $act -replace '\|', '/'
  $auth = ($t.Author -replace '\|', '/')
  "TASK|$($t.TaskPath)|$($t.TaskName)|$($t.State)|$auth|$act|$kind"
  $n++
}
"Attivita' all'accesso/avvio trovate: $n"
