<#
  SaluteDischi.ps1 - iSINAPSi PCXX1 (solo lettura)
  Fonti (documentazione Microsoft):
   - Get-PhysicalDisk (modulo Storage): HealthStatus, OperationalStatus, MediaType, BusType
   - Get-StorageReliabilityCounter (modulo Storage): Temperature, TemperatureMax, Wear, ReadErrorsUncorrected, WriteErrorsUncorrected, PowerOnHours
   - classe WMI root\wmi MSStorageDriver_FailurePredictStatus: PredictFailure (previsione di guasto SMART del firmware), Reason (codice del produttore)
  I contatori dipendono dal disco e dal driver: molti valori possono mancare (vuoti).
  Uscita: DISCO|Id|Nome|Tipo|Bus|GB|Salute|Stato|Temp|TempMax|Usura|ErrLettura|ErrScrittura|OreAccensione
          SMART|InstanceName|PredictFailure|Reason
#>
$ErrorActionPreference = 'SilentlyContinue'
$disks = @(Get-PhysicalDisk | Sort-Object DeviceId)
foreach ($d in $disks) {
  $c = $d | Get-StorageReliabilityCounter
  $gb = if ($d.Size) { [math]::Round($d.Size / 1GB) } else { '' }
  $name = ($d.FriendlyName -replace '\|', '/')
  "DISCO|$($d.DeviceId)|$name|$($d.MediaType)|$($d.BusType)|$gb|$($d.HealthStatus)|$((@($d.OperationalStatus)) -join ',')|$($c.Temperature)|$($c.TemperatureMax)|$($c.Wear)|$($c.ReadErrorsUncorrected)|$($c.WriteErrorsUncorrected)|$($c.PowerOnHours)"
}
if ($disks.Count -eq 0) { "Nessun disco fisico restituito da Get-PhysicalDisk." }
foreach ($s in @(Get-CimInstance -Namespace root\wmi -ClassName MSStorageDriver_FailurePredictStatus)) {
  "SMART|$($s.InstanceName -replace '\|', '/')|$($s.PredictFailure)|$($s.Reason)"
}
