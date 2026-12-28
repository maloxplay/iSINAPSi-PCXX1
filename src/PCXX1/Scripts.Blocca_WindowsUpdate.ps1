<#
  Blocca_WindowsUpdate.ps1  -  iSINAPSi PCXX1 (Windows 10 e 11)
  Blocco permanente di Windows Update (qualita', feature, driver).
  Eseguire come Amministratore:
    powershell -ExecutionPolicy RemoteSigned -File .\Blocca_WindowsUpdate.ps1
  Lo script si copia in C:\ProgramData\BloccoWU e crea un'attivita' SYSTEM
  che riapplica il blocco a ogni avvio e ogni 6 ore (contro WaaSMedic/USO).
  Attivita': \iSINAPSi\BloccoWU. L'eventuale attivita' delle versioni precedenti
  (percorso legacy \ELECTROSYSTEM\BloccoWU) viene rimossa per evitare doppioni.
#>
#Requires -RunAsAdministrator
$ErrorActionPreference = 'SilentlyContinue'
$Dir  = 'C:\ProgramData\BloccoWU'
$Self = Join-Path $Dir 'Blocca_WindowsUpdate.ps1'
$Log  = Join-Path $Dir 'BloccoWU.log'
New-Item -ItemType Directory -Path $Dir -Force | Out-Null
# La copia dello script viene eseguita come SYSTEM: cartella riservata ad Administrators e SYSTEM, senza ereditarieta'
try {
  $sec = New-Object System.Security.AccessControl.DirectorySecurity
  $sec.SetAccessRuleProtection($true, $false)
  $inh = [System.Security.AccessControl.InheritanceFlags]'ContainerInherit, ObjectInherit'
  $none = [System.Security.AccessControl.PropagationFlags]::None
  foreach ($sid in 'S-1-5-32-544', 'S-1-5-18') {
    $id = New-Object System.Security.Principal.SecurityIdentifier($sid)
    $sec.AddAccessRule((New-Object System.Security.AccessControl.FileSystemAccessRule($id, 'FullControl', $inh, $none, 'Allow')))
  }
  $sec.SetOwner((New-Object System.Security.Principal.SecurityIdentifier('S-1-5-32-544')))
  [System.IO.Directory]::SetAccessControl($Dir, $sec)
} catch { "ATTENZIONE: impossibile impostare i permessi di $Dir : $($_.Exception.Message)" }
function Log($m){ "$(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')  $m" | Tee-Object -FilePath $Log -Append }
function SetReg($Path,$Name,$Value,$Type='DWord'){
  if(-not (Test-Path $Path)){ New-Item -Path $Path -Force | Out-Null }
  New-ItemProperty -Path $Path -Name $Name -Value $Value -PropertyType $Type -Force | Out-Null
}
Log '=== Avvio blocco Windows Update ==='

# 1) Criteri di gruppo (equivalenti a gpedit)
$WU = 'HKLM:\SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate'
$AU = "$WU\AU"
SetReg $AU 'NoAutoUpdate' 1
SetReg $AU 'AUOptions' 1
SetReg $AU 'UseWUServer' 1
SetReg $WU 'WUServer' 'http://127.0.0.1:8530' 'String'      # WSUS fittizio
SetReg $WU 'WUStatusServer' 'http://127.0.0.1:8530' 'String'
SetReg $WU 'UpdateServiceUrlAlternate' 'http://127.0.0.1:8530' 'String'
SetReg $WU 'DoNotConnectToWindowsUpdateInternetLocations' 1
SetReg $WU 'DisableWindowsUpdateAccess' 1
SetReg $WU 'SetDisableUXWUAccess' 1
SetReg $WU 'ExcludeWUDriversInQualityUpdate' 1
SetReg $WU 'DisableDualScan' 1
# Blocca la versione attuale (niente feature update, es. 25H2 -> successiva)
$cv = Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion'
SetReg $WU 'TargetReleaseVersion' 1
if ([int]$cv.CurrentBuildNumber -ge 22000) { $prod = 'Windows 11' } else { $prod = 'Windows 10' }
SetReg $WU 'ProductVersion' $prod 'String'
SetReg $WU 'TargetReleaseVersionInfo' $cv.DisplayVersion 'String'
# Niente driver da Windows Update / Device Installation
SetReg 'HKLM:\SOFTWARE\Policies\Microsoft\Windows\DriverSearching' 'SearchOrderConfig' 0
SetReg 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\DriverSearching' 'SearchOrderConfig' 0
# Niente Delivery Optimization P2P e upgrade "consigliati"
SetReg 'HKLM:\SOFTWARE\Policies\Microsoft\Windows\DeliveryOptimization' 'DODownloadMode' 0
SetReg 'HKLM:\SOFTWARE\Policies\Microsoft\WindowsStore' 'AutoDownload' 2
Log "Criteri applicati (versione bloccata: $prod $($cv.DisplayVersion))"

# 2) Servizi
$svcs = 'wuauserv','UsoSvc','WaaSMedicSvc','uhssvc','DoSvc'
foreach($s in $svcs){
  Stop-Service -Name $s -Force
  $k = "HKLM:\SYSTEM\CurrentControlSet\Services\$s"
  if(Test-Path $k){
    SetReg $k 'Start' 4
    # Nega a SYSTEM la riscrittura di Start (impedisce a WaaSMedic di riattivare)
    try{
      $acl = Get-Acl $k
      $rule = New-Object System.Security.AccessControl.RegistryAccessRule('SYSTEM','SetValue','Deny')
      $acl.AddAccessRule($rule); Set-Acl -Path $k -AclObject $acl
    }catch{}
    $st = (Get-ItemProperty $k).Start
    Log "Servizio $s -> Start=$st"
  }
}
# FailureActions: nessun riavvio automatico del servizio
sc.exe failure wuauserv reset= 0 actions= "" | Out-Null

# 3) Attivita' pianificate di aggiornamento
$paths = '\Microsoft\Windows\WindowsUpdate\','\Microsoft\Windows\UpdateOrchestrator\',
         '\Microsoft\Windows\WaaSMedic\','\Microsoft\Windows\InstallService\'
foreach($p in $paths){
  Get-ScheduledTask -TaskPath $p | ForEach-Object {
    Disable-ScheduledTask -TaskPath $_.TaskPath -TaskName $_.TaskName | Out-Null
    Log "Task disattivato: $($_.TaskPath)$($_.TaskName) -> $((Get-ScheduledTask -TaskPath $_.TaskPath -TaskName $_.TaskName).State)"
  }
}

# 4) Pausa massima come ulteriore barriera
$ux = 'HKLM:\SOFTWARE\Microsoft\WindowsUpdate\UX\Settings'
$now = (Get-Date).ToUniversalTime().ToString('yyyy-MM-ddTHH:mm:ssZ')
$end = (Get-Date).AddYears(20).ToUniversalTime().ToString('yyyy-MM-ddTHH:mm:ssZ')
foreach($n in 'PauseFeatureUpdates','PauseQualityUpdates','PauseUpdates'){
  SetReg $ux "${n}StartTime" $now 'String'; SetReg $ux "${n}EndTime" $end 'String'
}
SetReg $ux 'PauseUpdatesExpiryTime' $end 'String'

# 5) Auto-persistenza: copia + attivita' SYSTEM all'avvio e ogni 6 ore
if($PSCommandPath -and ($PSCommandPath -ne $Self)){ Copy-Item $PSCommandPath $Self -Force }
$act  = New-ScheduledTaskAction -Execute 'powershell.exe' -Argument "-NoProfile -NonInteractive -ExecutionPolicy RemoteSigned -File `"$Self`""
$trg1 = New-ScheduledTaskTrigger -AtStartup
$trg2 = New-ScheduledTaskTrigger -Once -At (Get-Date) -RepetitionInterval (New-TimeSpan -Hours 6)
$prin = New-ScheduledTaskPrincipal -UserId 'SYSTEM' -LogonType ServiceAccount -RunLevel Highest
Register-ScheduledTask -TaskName 'BloccoWU' -TaskPath '\iSINAPSi\' -Action $act -Trigger $trg1,$trg2 -Principal $prin -Force | Out-Null
Log 'Attivita'' \iSINAPSi\BloccoWU registrata (SYSTEM, avvio + ogni 6h)'
# Rimozione dell'attivita' legacy delle versioni precedenti, se presente
if (Get-ScheduledTask -TaskPath '\ELECTROSYSTEM\' -TaskName 'BloccoWU') {
  Unregister-ScheduledTask -TaskPath '\ELECTROSYSTEM\' -TaskName 'BloccoWU' -Confirm:$false
  Log 'Attivita'' legacy \ELECTROSYSTEM\BloccoWU rimossa'
}

gpupdate /force | Out-Null
Log '=== Blocco completato. Riavviare il PC. Log: C:\ProgramData\BloccoWU\BloccoWU.log ==='
