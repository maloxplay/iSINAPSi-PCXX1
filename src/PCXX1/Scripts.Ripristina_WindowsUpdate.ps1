<#
  Ripristina_WindowsUpdate.ps1 - iSINAPSi PCXX1 - annulla Blocca_WindowsUpdate.ps1
  Eseguire come Amministratore.
  Rimuove l'attivita' \iSINAPSi\BloccoWU e quella legacy delle versioni precedenti (\ELECTROSYSTEM\BloccoWU).
#>
#Requires -RunAsAdministrator
$ErrorActionPreference = 'SilentlyContinue'
foreach ($tp in '\iSINAPSi\', '\ELECTROSYSTEM\') {
  if (Get-ScheduledTask -TaskPath $tp -TaskName 'BloccoWU') {
    Unregister-ScheduledTask -TaskPath $tp -TaskName 'BloccoWU' -Confirm:$false
    if (Get-ScheduledTask -TaskPath $tp -TaskName 'BloccoWU') { "ATTENZIONE: impossibile rimuovere l'attivita' ${tp}BloccoWU" } else { "Attivita' ${tp}BloccoWU rimossa" }
  }
}
# La copia dello script usata dall'attivita' non serve piu' (il log BloccoWU.log resta)
Remove-Item -LiteralPath 'C:\ProgramData\BloccoWU\Blocca_WindowsUpdate.ps1' -Force
Remove-Item 'HKLM:\SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate' -Recurse -Force
Remove-ItemProperty 'HKLM:\SOFTWARE\Policies\Microsoft\Windows\DriverSearching' -Name SearchOrderConfig
Set-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\DriverSearching' -Name SearchOrderConfig -Value 1
Remove-ItemProperty 'HKLM:\SOFTWARE\Policies\Microsoft\Windows\DeliveryOptimization' -Name DODownloadMode
Remove-ItemProperty 'HKLM:\SOFTWARE\Policies\Microsoft\WindowsStore' -Name AutoDownload
$ux='HKLM:\SOFTWARE\Microsoft\WindowsUpdate\UX\Settings'
'PauseFeatureUpdatesStartTime','PauseFeatureUpdatesEndTime','PauseQualityUpdatesStartTime','PauseQualityUpdatesEndTime',
'PauseUpdatesStartTime','PauseUpdatesEndTime','PauseUpdatesExpiryTime' | ForEach-Object { Remove-ItemProperty $ux -Name $_ }
$def = @{ wuauserv=3; UsoSvc=2; WaaSMedicSvc=3; uhssvc=3; DoSvc=2 }
foreach($s in $def.Keys){
  $k="HKLM:\SYSTEM\CurrentControlSet\Services\$s"
  if(Test-Path $k){
    $acl=Get-Acl $k
    $acl.Access | Where-Object { $_.IdentityReference -match 'SYSTEM' -and $_.AccessControlType -eq 'Deny' } |
      ForEach-Object { [void]$acl.RemoveAccessRule($_) }
    Set-Acl -Path $k -AclObject $acl
    Set-ItemProperty $k -Name Start -Value $def[$s]
  }
}
foreach($p in '\Microsoft\Windows\WindowsUpdate\','\Microsoft\Windows\UpdateOrchestrator\','\Microsoft\Windows\WaaSMedic\','\Microsoft\Windows\InstallService\'){
  Get-ScheduledTask -TaskPath $p | Enable-ScheduledTask | Out-Null
}
Start-Service wuauserv
gpupdate /force | Out-Null
Write-Host 'Windows Update ripristinato. Riavviare il PC.'
