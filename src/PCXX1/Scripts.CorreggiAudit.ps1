<#
  CorreggiAudit.ps1 - iSINAPSi PCXX1 Pro
  Applica UNA correzione dell'elenco chiuso, dopo la conferma dell'utente nell'app (o --si da riga di comando).
  Solo comandi documentati da Microsoft:
   defender.firme      Update-MpSignature
   defender.temporeale apre Sicurezza di Windows (PCXX1 non modifica le impostazioni di Microsoft Defender)
   firewall.attiva     Set-NetFirewallProfile -Profile Domain,Private,Public -Enabled True
   smb1.disattiva      Set-SmbServerConfiguration -EnableSMB1Protocol $false -Force
                       Disable-WindowsOptionalFeature -Online -FeatureName SMB1Protocol -NoRestart
                       (guida Microsoft "How to detect, enable and disable SMBv1, SMBv2, and SMBv3 in Windows")
   rdp.nla             Win32_TSGeneralSetting.SetUserAuthenticationRequired(1)
   uac.attiva          HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System EnableLUA = 1
                       (Microsoft Learn, "User Account Control settings and configuration"; richiede riavvio)
  Codici di uscita: 0 fatto, 1 errore, 2 correzione sconosciuta, 3010 fatto, riavvio richiesto.
#>
param([Parameter(Mandatory = $true)][string]$Correzione)
$ErrorActionPreference = 'Stop'
try {
  switch ($Correzione) {
    'defender.firme' { Update-MpSignature; 'Firme di Microsoft Defender aggiornate.'; exit 0 }
    'defender.temporeale' {
      # Nessuna modifica alle impostazioni di Defender da parte di PCXX1: si apre la pagina ufficiale e l'utente attiva l'interruttore
      try { Start-Process 'windowsdefender://threatsettings' -ErrorAction Stop; 'Aperta Sicurezza di Windows › Protezione da virus e minacce › Gestisci impostazioni: attiva "Protezione in tempo reale".' }
      catch { 'Apri Sicurezza di Windows › Protezione da virus e minacce › Gestisci impostazioni e attiva "Protezione in tempo reale".' }
      exit 0
    }
    'firewall.attiva' { Set-NetFirewallProfile -Profile Domain, Private, Public -Enabled True; 'Firewall attivato su tutti i profili.'; exit 0 }
    'smb1.disattiva' {
      Set-SmbServerConfiguration -EnableSMB1Protocol $false -Force
      'Server SMBv1 disattivato.'
      $f = Get-WindowsOptionalFeature -Online -FeatureName SMB1Protocol -ErrorAction SilentlyContinue
      if ($f -and [string]$f.State -eq 'Enabled') {
        $r = Disable-WindowsOptionalFeature -Online -FeatureName SMB1Protocol -NoRestart
        'Funzionalità SMB1Protocol rimossa.'
        if ($r.RestartNeeded) { 'Serve un riavvio per completare.'; exit 3010 }
      }
      exit 0
    }
    'rdp.nla' {
      $s = Get-CimInstance -Namespace root\cimv2\TerminalServices -ClassName Win32_TSGeneralSetting -Filter "TerminalName='RDP-Tcp'"
      $r = Invoke-CimMethod -InputObject $s -MethodName SetUserAuthenticationRequired -Arguments @{ UserAuthenticationRequired = [uint32]1 }
      if ($r.ReturnValue -ne 0) { "Il metodo ha restituito $($r.ReturnValue)."; exit 1 }
      'Autenticazione a livello di rete (NLA) attivata per Desktop remoto.'; exit 0
    }
    'uac.attiva' {
      Set-ItemProperty -Path 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System' -Name EnableLUA -Value 1 -Type DWord
      'Controllo account utente riattivato (EnableLUA = 1). Serve un riavvio.'; exit 3010
    }
    default { "Correzione sconosciuta: $Correzione"; exit 2 }
  }
} catch { "ERRORE: $($_.Exception.Message)"; exit 1 }
