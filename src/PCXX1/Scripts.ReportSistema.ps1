<#
  ReportSistema.ps1 - iSINAPSi PCXX1
  Solo lettura: classi CIM/WMI e cmdlet Storage/NetTCPIP documentati da Microsoft.
#>
$ErrorActionPreference = 'SilentlyContinue'
# Righe "##PROGRESS|pct|testo": avanzamento reale per sezioni completate (non finiscono nel report)
Write-Output "##PROGRESS|0|Sezione 1 di 8: identificazione"
$os   = Get-CimInstance Win32_OperatingSystem
$cs   = Get-CimInstance Win32_ComputerSystem
$bios = Get-CimInstance Win32_BIOS
$cv   = Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion'
$up   = (Get-Date) - $os.LastBootUpTime

"==================================================================="
" iSINAPSi PCXX1 - Report di sistema"
" Generato: $(Get-Date -Format 'dd/MM/yyyy HH:mm:ss')"
"==================================================================="
"Computer        : $env:COMPUTERNAME"
"Utente          : $env:USERDOMAIN\$env:USERNAME"
"Produttore      : $($cs.Manufacturer)"
"Modello         : $($cs.Model)"
"Numero di serie : $($bios.SerialNumber)"
"BIOS            : $($bios.SMBIOSBIOSVersion) ($($bios.Manufacturer))"
""
Write-Output "##PROGRESS|12|Sezione 2 di 8: Sistema operativo"
"--- Sistema operativo ---------------------------------------------"
"Edizione        : $($os.Caption) $($cv.DisplayVersion)"
"Versione/Build  : $($os.Version)  build $($os.BuildNumber).$($cv.UBR)  $($os.OSArchitecture)"
"Edizione (ID)   : $($cv.EditionID)"
"Installato il   : $($os.InstallDate)"
"Ultimo avvio    : $($os.LastBootUpTime)"
"Uptime          : {0} giorni, {1} ore, {2} minuti" -f $up.Days, $up.Hours, $up.Minutes
$lic = Get-CimInstance SoftwareLicensingProduct -Filter 'PartialProductKey IS NOT NULL' | Where-Object { $_.Name -like 'Windows*' } | Select-Object -First 1
$stati = @{ 0 = 'Senza licenza'; 1 = 'Attivato'; 2 = 'Periodo di tolleranza iniziale'; 3 = 'Periodo di tolleranza aggiuntivo'; 4 = 'Periodo di tolleranza (non originale)'; 5 = 'Notifica (non attivato)'; 6 = 'Periodo di tolleranza esteso' }
if ($lic) { "Attivazione     : $($stati[[int]$lic.LicenseStatus]) (canale: $($lic.ProductKeyChannel), chiave parziale: *****-$($lic.PartialProductKey))" } else { "Attivazione     : non determinata" }
""
Write-Output "##PROGRESS|25|Sezione 3 di 8: CPU"
"--- CPU -----------------------------------------------------------"
Get-CimInstance Win32_Processor | ForEach-Object {
  "$($_.Name.Trim())"
  "  Core: $($_.NumberOfCores)   Thread: $($_.NumberOfLogicalProcessors)   Frequenza max: $($_.MaxClockSpeed) MHz   Carico: $($_.LoadPercentage)%"
}
""
Write-Output "##PROGRESS|37|Sezione 4 di 8: Memoria RAM"
"--- Memoria RAM ---------------------------------------------------"
"Totale          : {0:N1} GB" -f ($cs.TotalPhysicalMemory / 1GB)
"Libera          : {0:N1} GB" -f ($os.FreePhysicalMemory * 1KB / 1GB)
Get-CimInstance Win32_PhysicalMemory | ForEach-Object {
  "  {0,-12} {1,6:N0} GB  {2,5} MHz  {3} {4}" -f $_.DeviceLocator, ($_.Capacity / 1GB), $_.Speed, $_.Manufacturer, ($_.PartNumber -as [string]).Trim()
}
""
Write-Output "##PROGRESS|50|Sezione 5 di 8: Dischi fisici"
"--- Dischi fisici -------------------------------------------------"
$pd = Get-PhysicalDisk
if ($pd) {
  $pd | Sort-Object DeviceId | ForEach-Object {
    $r = $_ | Get-StorageReliabilityCounter
    "[$($_.DeviceId)] $($_.FriendlyName)"
    "  Tipo: $($_.MediaType)  Bus: $($_.BusType)  Capacita': {0:N0} GB" -f ($_.Size / 1GB)
    "  Stato salute: $($_.HealthStatus)   Stato operativo: $($_.OperationalStatus)"
    if ($r) {
      $t = if ($r.Temperature) { "$($r.Temperature) C" } else { 'n.d.' }
      $wr = if ($null -ne $r.Wear) { "$($r.Wear)%" } else { 'n.d.' }
      $ph = if ($r.PowerOnHours) { "$($r.PowerOnHours)" } else { 'n.d.' }
      "  Temperatura: $t   Usura: $wr   Ore di accensione: $ph"
    }
  }
} else { "  Get-PhysicalDisk non disponibile." }
""
"Stato SMART (WMI):"
$smart = Get-CimInstance -Namespace root\wmi -ClassName MSStorageDriver_FailurePredictStatus
if ($smart) {
  $smart | ForEach-Object {
    $esito = if ($_.PredictFailure) { 'GUASTO PREVISTO - fare subito un backup' } else { 'OK' }
    "  $($_.InstanceName): $esito"
  }
} else { "  Non disponibile via WMI (comune con NVMe, RAID o dischi USB)." }
Get-CimInstance Win32_DiskDrive | ForEach-Object {
  "  {0}  stato: {1}" -f $_.Model, $_.Status
}
""
Write-Output "##PROGRESS|62|Sezione 6 di 8: Volumi"
"--- Volumi --------------------------------------------------------"
Get-CimInstance Win32_LogicalDisk -Filter 'DriveType=3' | ForEach-Object {
  $pct = if ($_.Size) { 100 * $_.FreeSpace / $_.Size } else { 0 }
  "  {0} {1,-14} {2,-6} totale {3,8:N1} GB   libero {4,8:N1} GB ({5:N0}%)" -f $_.DeviceID, $_.VolumeName, $_.FileSystem, ($_.Size / 1GB), ($_.FreeSpace / 1GB), $pct
}
""
Write-Output "##PROGRESS|75|Sezione 7 di 8: Schede di rete"
"--- Schede di rete ------------------------------------------------"
Get-NetAdapter | Sort-Object Status, Name | ForEach-Object {
  "  $($_.Name) [$($_.InterfaceDescription)]"
  "    Stato: $($_.Status)   Velocita': $($_.LinkSpeed)   MAC: $($_.MacAddress)"
}
""
Write-Output "##PROGRESS|87|Sezione 8 di 8: Configurazione IP"
"--- Configurazione IP ---------------------------------------------"
Get-NetIPConfiguration | Where-Object { $_.IPv4Address } | ForEach-Object {
  "  $($_.InterfaceAlias)"
  "    IPv4   : $(($_.IPv4Address.IPAddress) -join ', ')"
  "    Gateway: $(($_.IPv4DefaultGateway.NextHop) -join ', ')"
  "    DNS    : $(($_.DNSServer | Where-Object AddressFamily -eq 2).ServerAddresses -join ', ')"
}
""
"Fine report."
Write-Output "##PROGRESS|100|Report completato"
