<#
  AuditSicurezza.ps1 - iSINAPSi PCXX1 (SOLA LETTURA: non modifica nulla)
  Fonti (documentazione Microsoft Learn): Get-MpComputerStatus (Defender), root\SecurityCenter2 AntiVirusProduct,
  Get-NetFirewallProfile, Get-BitLockerVolume, Confirm-SecureBootUEFI, Get-Tpm, Get-LocalGroupMember / Get-LocalUser,
  Get-SmbShare / Get-SmbShareAccess, Get-SmbServerConfiguration, Get-WindowsOptionalFeature (SMB1Protocol),
  HKLM\SYSTEM\CurrentControlSet\Control\Terminal Server fDenyTSConnections, Win32_TSGeneralSetting (UserAuthenticationRequired),
  HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System (EnableLUA, ConsentPromptBehaviorAdmin, PromptOnSecureDesktop),
  Get-HotFix (data dell'ultimo aggiornamento installato), root\Microsoft\Windows\DeviceGuard Win32_DeviceGuard (integrità della memoria, 1.4.0-beta8).
  Uscita: CHK|id|area|stato|valore|raccomandazione|correzione      stato = OK, AVVISO, CRITICO, INFO, ND
#>
$ErrorActionPreference = 'SilentlyContinue'
function C($s) { (([string]$s) -replace '[\|\r\n\t]', ' ').Trim() }
function Out($id, $area, $stato, $valore, $racc = '', $fix = '') { "CHK|$id|$area|$stato|$(C $valore)|$(C $racc)|$fix" }
$admin = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
$nd = if ($admin) { 'non disponibile' } else { 'non disponibile (servono i privilegi di amministratore)' }

Write-Output "##PROGRESS|5|Antivirus..."
$mp = Get-MpComputerStatus
$av3 = @(Get-CimInstance -Namespace root\SecurityCenter2 -ClassName AntiVirusProduct | Where-Object { $_.displayName -notmatch 'Defender' })
if ($mp) {
  if ($mp.AntivirusEnabled -and $mp.RealTimeProtectionEnabled) { Out 'defender' 'Antivirus' 'OK' 'Microsoft Defender attivo, protezione in tempo reale attiva' }
  elseif ($av3.Count -gt 0) { Out 'defender' 'Antivirus' 'INFO' ("Antivirus di terze parti: " + (($av3 | ForEach-Object displayName) -join ', ')) }
  elseif (-not $mp.RealTimeProtectionEnabled) { Out 'defender' 'Antivirus' 'CRITICO' 'Protezione in tempo reale disattivata' 'Riattivare la protezione in tempo reale' 'defender.temporeale' }
  else { Out 'defender' 'Antivirus' 'CRITICO' 'Microsoft Defender non attivo' 'Verificare l''antivirus in Sicurezza di Windows' }
  if ($mp.AntivirusEnabled) {
    $age = [int]$mp.AntivirusSignatureAge
    if ($age -gt 7) { Out 'defender.firme' 'Antivirus' 'AVVISO' "Firme antivirus vecchie di $age giorni" 'Aggiornare le firme' 'defender.firme' }
    else { Out 'defender.firme' 'Antivirus' 'OK' "Firme aggiornate ($age giorni)" }
  }
} elseif ($av3.Count -gt 0) { Out 'defender' 'Antivirus' 'INFO' ("Antivirus di terze parti: " + (($av3 | ForEach-Object displayName) -join ', ')) }
else { Out 'defender' 'Antivirus' 'ND' $nd }

Write-Output "##PROGRESS|15|Firewall..."
$fw = @(Get-NetFirewallProfile)
if ($fw.Count -gt 0) {
  $off = @($fw | Where-Object { -not $_.Enabled } | ForEach-Object Name)
  if ($off.Count -eq 0) { Out 'firewall' 'Firewall' 'OK' 'Attivo su tutti i profili (dominio, privato, pubblico)' }
  else { Out 'firewall' 'Firewall' 'CRITICO' ("Disattivato sui profili: " + ($off -join ', ')) 'Attivare Windows Defender Firewall su tutti i profili' 'firewall.attiva' }
} else { Out 'firewall' 'Firewall' 'ND' $nd }

Write-Output "##PROGRESS|25|BitLocker..."
$bl = Get-BitLockerVolume -MountPoint $env:SystemDrive
if ($bl) {
  if ([string]$bl.ProtectionStatus -eq 'On') { Out 'bitlocker' 'Cifratura' 'OK' "Unità $env:SystemDrive cifrata e protetta ($(C $bl.EncryptionMethod))" 'Conservare la chiave di ripristino in un luogo sicuro' }
  elseif ([string]$bl.VolumeStatus -ne 'FullyDecrypted') { Out 'bitlocker' 'Cifratura' 'AVVISO' "Unità $env:SystemDrive: $(C $bl.VolumeStatus), protezione $(C $bl.ProtectionStatus)" 'Verificare lo stato di BitLocker (protezione sospesa?)' }
  else { Out 'bitlocker' 'Cifratura' 'AVVISO' "Unità $env:SystemDrive non cifrata" 'Valutare BitLocker o la crittografia del dispositivo (salvare la chiave di ripristino prima)' }
} else { Out 'bitlocker' 'Cifratura' 'ND' "BitLocker $nd (o non presente in questa edizione di Windows)" }

Write-Output "##PROGRESS|35|Avvio protetto e TPM..."
try {
  $sb = Confirm-SecureBootUEFI -ErrorAction Stop
  if ($sb) { Out 'secureboot' 'Firmware' 'OK' 'Avvio protetto (Secure Boot) attivo' } else { Out 'secureboot' 'Firmware' 'AVVISO' 'Avvio protetto disattivato' 'Attivarlo nelle impostazioni UEFI del firmware' }
} catch [System.PlatformNotSupportedException] { Out 'secureboot' 'Firmware' 'AVVISO' 'Avvio in modalità BIOS legacy: Secure Boot non supportato' 'Valutare la conversione a UEFI (MBR2GPT) con cautela' }
catch { Out 'secureboot' 'Firmware' 'ND' $nd }
$tpm = Get-Tpm
if ($tpm) {
  $ver = (Get-CimInstance -Namespace root\cimv2\Security\MicrosoftTpm -ClassName Win32_Tpm).SpecVersion
  $v = if ($ver) { ' (versione ' + (([string]$ver) -split ',')[0].Trim() + ')' } else { '' }
  if ($tpm.TpmPresent -and $tpm.TpmReady) { Out 'tpm' 'Firmware' 'OK' "TPM presente e pronto$v" }
  elseif ($tpm.TpmPresent) { Out 'tpm' 'Firmware' 'AVVISO' "TPM presente ma non pronto$v" 'Verificare con tpm.msc' }
  else { Out 'tpm' 'Firmware' 'AVVISO' 'TPM non presente o disattivato nel firmware' }
} else { Out 'tpm' 'Firmware' 'ND' $nd }

Write-Output "##PROGRESS|50|Account amministratori..."
$adm = @(Get-LocalGroupMember -SID 'S-1-5-32-544')
if ($adm.Count -gt 0) {
  $names = ($adm | ForEach-Object Name) -join ', '
  $st = if ($adm.Count -gt 3) { 'AVVISO' } else { 'INFO' }
  Out 'admin.locali' 'Account' $st "$($adm.Count) membri del gruppo Administrators: $names" 'Ridurre al minimo gli account amministratori; usare un account standard per il lavoro quotidiano'
} else { Out 'admin.locali' 'Account' 'ND' $nd }
$a500 = Get-LocalUser | Where-Object { $_.SID.Value -like '*-500' }
if ($a500) {
  if ($a500.Enabled) { Out 'admin.integrato' 'Account' 'AVVISO' "L'account Administrator integrato ($($a500.Name)) è attivo" 'Disattivarlo se non serve (lusrmgr.msc)' }
  else { Out 'admin.integrato' 'Account' 'OK' "Account Administrator integrato disattivato" }
}
$guest = Get-LocalUser | Where-Object { $_.SID.Value -like '*-501' }
if ($guest -and $guest.Enabled) { Out 'guest' 'Account' 'AVVISO' "L'account Guest è attivo" 'Disattivarlo (lusrmgr.msc)' }

Write-Output "##PROGRESS|65|Condivisioni e SMB..."
$shares = @(Get-SmbShare | Where-Object { $_.Name -notmatch '^(ADMIN\$|IPC\$|print\$|[A-Z]\$)$' })
if ($shares.Count -eq 0) { Out 'condivisioni' 'Rete' 'OK' 'Nessuna cartella condivisa (oltre a quelle amministrative)' }
else {
  $everyone = @()
  foreach ($s in $shares) {
    $acc = @(Get-SmbShareAccess -Name $s.Name | Where-Object { [string]$_.AccessControlType -eq 'Allow' -and ($_.AccountName -match '(^|\\)(Everyone|Tutti)$') })
    if ($acc | Where-Object { [string]$_.AccessRight -eq 'Full' -or [string]$_.AccessRight -eq 'Change' }) { $everyone += $s.Name }
  }
  $list = ($shares | ForEach-Object { "$($_.Name) ($($_.Path))" }) -join '; '
  if ($everyone.Count -gt 0) { Out 'condivisioni' 'Rete' 'AVVISO' "Condivisioni scrivibili da Everyone: $($everyone -join ', '). Tutte: $list" 'Limitare i permessi delle condivisioni (fsmgmt.msc)' }
  else { Out 'condivisioni' 'Rete' 'INFO' "$($shares.Count) condivisioni: $list" 'Verificare che servano ancora' }
}
$smb = Get-SmbServerConfiguration
$f1 = Get-WindowsOptionalFeature -Online -FeatureName SMB1Protocol
if ($smb -or $f1) {
  $srv = [bool]$smb.EnableSMB1Protocol
  $feat = $f1 -and ([string]$f1.State -eq 'Enabled')
  if ($srv -or $feat) { Out 'smb1' 'Rete' 'CRITICO' ("SMBv1 attivo" + $(if ($feat) { ' (funzionalità installata)' } else { '' })) 'Disattivare SMBv1 (protocollo obsoleto, sfruttato da WannaCry)' 'smb1.disattiva' }
  else { Out 'smb1' 'Rete' 'OK' 'SMBv1 disattivato' }
} else { Out 'smb1' 'Rete' 'ND' $nd }

Write-Output "##PROGRESS|80|Desktop remoto..."
$ts = Get-ItemProperty 'HKLM:\SYSTEM\CurrentControlSet\Control\Terminal Server'
if ($null -ne $ts.fDenyTSConnections) {
  if ($ts.fDenyTSConnections -eq 1) { Out 'rdp' 'Accesso remoto' 'OK' 'Desktop remoto disattivato' }
  else {
    $nla = Get-CimInstance -Namespace root\cimv2\TerminalServices -ClassName Win32_TSGeneralSetting -Filter "TerminalName='RDP-Tcp'"
    if ($nla -and $nla.UserAuthenticationRequired -eq 1) { Out 'rdp' 'Accesso remoto' 'INFO' 'Desktop remoto attivo, con autenticazione a livello di rete (NLA)' 'Non esporlo direttamente su Internet: usare una VPN' }
    elseif ($nla) { Out 'rdp' 'Accesso remoto' 'CRITICO' 'Desktop remoto attivo SENZA autenticazione a livello di rete (NLA)' 'Attivare NLA' 'rdp.nla' }
    else { Out 'rdp' 'Accesso remoto' 'AVVISO' "Desktop remoto attivo; stato NLA $nd" 'Verificare NLA' }
  }
} else { Out 'rdp' 'Accesso remoto' 'ND' $nd }

Write-Output "##PROGRESS|90|Controllo account utente (UAC)..."
$uac = Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System'
if ($null -ne $uac.EnableLUA) {
  if ($uac.EnableLUA -eq 0) { Out 'uac' 'Account' 'CRITICO' 'Controllo account utente (UAC) disattivato (EnableLUA = 0)' 'Riattivare UAC (richiede riavvio)' 'uac.attiva' }
  elseif ($uac.ConsentPromptBehaviorAdmin -eq 0) { Out 'uac' 'Account' 'AVVISO' 'UAC attivo ma gli amministratori vengono elevati senza richiesta (ConsentPromptBehaviorAdmin = 0)' 'Ripristinare il livello predefinito da Impostazioni controllo account utente' }
  elseif ($uac.PromptOnSecureDesktop -eq 0) { Out 'uac' 'Account' 'AVVISO' 'UAC attivo ma senza desktop sicuro (PromptOnSecureDesktop = 0)' 'Ripristinare il livello predefinito da Impostazioni controllo account utente' }
  else { Out 'uac' 'Account' 'OK' 'Controllo account utente attivo' }
} else { Out 'uac' 'Account' 'ND' $nd }
Write-Output "##PROGRESS|100|Audit completato"

Write-Output "##PROGRESS|94|Aggiornamenti di Windows..."
$hf = @(Get-HotFix | Where-Object { $_.InstalledOn } | Sort-Object InstalledOn -Descending)
if ($hf.Count -gt 0) {
  $last = [datetime]$hf[0].InstalledOn; $days = [int]((Get-Date) - $last).TotalDays
  $txt = "Ultimo aggiornamento installato: $($hf[0].HotFixID) del $($last.ToString('dd/MM/yyyy')) ($days giorni fa)"
  if ($days -gt 90) { Out 'aggiornamenti' 'Aggiornamenti' 'CRITICO' $txt 'Installare gli aggiornamenti da Windows Update' }
  elseif ($days -gt 45) { Out 'aggiornamenti' 'Aggiornamenti' 'AVVISO' $txt 'Verificare Windows Update' }
  else { Out 'aggiornamenti' 'Aggiornamenti' 'OK' $txt }
} else { Out 'aggiornamenti' 'Aggiornamenti' 'ND' $nd }

Write-Output "##PROGRESS|97|Integrità della memoria..."
$dg = Get-CimInstance -Namespace root\Microsoft\Windows\DeviceGuard -ClassName Win32_DeviceGuard
if ($dg) {
  if (@($dg.SecurityServicesRunning) -contains 2) { Out 'memoria.integrita' 'Isolamento core' 'OK' 'Integrità della memoria (HVCI) attiva' }
  else { Out 'memoria.integrita' 'Isolamento core' 'AVVISO' 'Integrità della memoria (HVCI) non attiva' 'Valutarla in Sicurezza di Windows > Sicurezza dispositivi > Isolamento core (alcuni driver vecchi la impediscono)' }
} else { Out 'memoria.integrita' 'Isolamento core' 'ND' $nd }
