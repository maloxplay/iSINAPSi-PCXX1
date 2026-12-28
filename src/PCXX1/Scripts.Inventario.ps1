<#
  Inventario.ps1 - iSINAPSi PCXX1 (solo lettura)
  Fonti (documentazione Microsoft):
   - Win32_ComputerSystem, Win32_BIOS, Win32_Processor, Win32_OperatingSystem, Win32_VideoController, Win32_LogicalDisk (CIM)
   - Programmi installati: chiavi Uninstall di HKLM (64 e 32 bit) e HKCU. Win32_Product NON viene usata: Microsoft
     avverte che la sua enumerazione è lenta e può avviare la verifica/riparazione dei pacchetti MSI.
   - Get-HotFix (Win32_QuickFixEngineering)
   - Win32_PnPSignedDriver (driver: versione, produttore, data, firma)
   - SoftwareLicensingProduct (LicenseStatus, PartialProductKey) e SoftwareLicensingService (OA3xOriginalProductKey)
  La chiave OEM viene letta solo con -MostraChiave 1 (richiesta esplicita dell'utente); altrimenti solo la presenza (OA3xOriginalProductKeyDescription).
  Uscita: HW|chiave|valore  SW|nome|versione|produttore|data|ambito  HF|id|descrizione|data
          DRV|dispositivo|versione|produttore|data|firmato  LIC|nome|stato|ultime5  OEM|presente|mascherata  [OEMFULL|chiave]
#>
param([int]$Driver = 1, [int]$MostraChiave = 0)
$ErrorActionPreference = 'SilentlyContinue'
function C($s) { (([string]$s) -replace '[\|\r\n\t]', ' ').Trim() }
function D($d) { if ($d -is [datetime]) { $d.ToString('yyyy-MM-dd') } else { C $d } }

Write-Output "##PROGRESS|5|Hardware e sistema operativo..."
$cs = Get-CimInstance Win32_ComputerSystem
$bios = Get-CimInstance Win32_BIOS
$os = Get-CimInstance Win32_OperatingSystem
$cpu = @(Get-CimInstance Win32_Processor)
"HW|Produttore|$(C $cs.Manufacturer)"
"HW|Modello|$(C $cs.Model)"
"HW|Nome PC|$(C $env:COMPUTERNAME)"
"HW|Dominio o gruppo di lavoro|$(C $cs.Domain)$(if ($cs.PartOfDomain) { ' (dominio)' } else { ' (gruppo di lavoro)' })"
"HW|Processore|$(C ($cpu | Select-Object -First 1).Name) ($(($cpu | Measure-Object -Property NumberOfCores -Sum).Sum) core, $(($cpu | Measure-Object -Property NumberOfLogicalProcessors -Sum).Sum) thread)"
if ($cs.TotalPhysicalMemory) { "HW|Memoria RAM|$([math]::Round($cs.TotalPhysicalMemory / 1GB, 1)) GB" }
"HW|BIOS/UEFI|$(C $bios.Manufacturer) $(C $bios.SMBIOSBIOSVersion) ($(D $bios.ReleaseDate))"
"HW|Numero di serie|$(C $bios.SerialNumber)"
$fw = try { if ($env:firmware_type) { $env:firmware_type } else { '' } } catch { '' }
if ($fw) { "HW|Firmware|$fw" }
"HW|Windows|$(C $os.Caption) $(C $os.OSArchitecture)"
$cv = Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion'
"HW|Versione|$(C $cv.DisplayVersion) (build $(C $os.BuildNumber).$(C $cv.UBR))"
"HW|Installato il|$(D $os.InstallDate)"
"HW|Ultimo avvio|$(if ($os.LastBootUpTime) { $os.LastBootUpTime.ToString('yyyy-MM-dd HH:mm') })"
foreach ($v in @(Get-CimInstance Win32_VideoController)) { "HW|Scheda video|$(C $v.Name) (driver $(C $v.DriverVersion))" }
foreach ($l in @(Get-CimInstance Win32_LogicalDisk -Filter 'DriveType=3')) {
  if ($l.Size) { "HW|Unità $($l.DeviceID)|$([math]::Round($l.FreeSpace / 1GB, 1)) GB liberi su $([math]::Round($l.Size / 1GB, 1)) GB ($(C $l.FileSystem))" }
}

Write-Output "##PROGRESS|25|Programmi installati..."
$keys = @(
  @{ P = 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\*'; A = 'Computer' },
  @{ P = 'HKLM:\SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall\*'; A = 'Computer (32 bit)' },
  @{ P = 'HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\*'; A = 'Utente' }
)
$seen = @{}
foreach ($k in $keys) {
  foreach ($e in @(Get-ItemProperty $k.P)) {
    if (-not $e.DisplayName -or $e.SystemComponent -eq 1 -or $e.ParentKeyName) { continue }
    $id = "$($e.DisplayName)|$($e.DisplayVersion)"
    if ($seen.ContainsKey($id)) { continue }
    $seen[$id] = 1
    "SW|$(C $e.DisplayName)|$(C $e.DisplayVersion)|$(C $e.Publisher)|$(C $e.InstallDate)|$($k.A)"
  }
}

Write-Output "##PROGRESS|45|Aggiornamenti installati (hotfix)..."
foreach ($h in @(Get-HotFix | Sort-Object InstalledOn -Descending)) {
  "HF|$(C $h.HotFixID)|$(C $h.Description)|$(D $h.InstalledOn)"
}

if ($Driver -eq 1) {
  Write-Output "##PROGRESS|60|Driver..."
  foreach ($d in @(Get-CimInstance Win32_PnPSignedDriver | Where-Object { $_.DeviceName -and $_.DriverVersion } | Sort-Object DeviceName)) {
    $dd = if ($d.DriverDate) { $d.DriverDate.ToString('yyyy-MM-dd') } else { '' }
    "DRV|$(C $d.DeviceName)|$(C $d.DriverVersion)|$(C $d.DriverProviderName)|$dd|$(if ($d.IsSigned) { 'sì' } else { 'no' })"
  }
}

Write-Output "##PROGRESS|85|Licenza di Windows..."
# LicenseStatus (documentazione della classe SoftwareLicensingProduct): 0 Senza licenza, 1 Con licenza, 2 Periodo di prova OOB,
# 3 Periodo di prova OOT, 4 Periodo di prova non originale, 5 Notifica, 6 Periodo di prova esteso
$stati = @{ 0 = 'Senza licenza'; 1 = 'Attivato (con licenza)'; 2 = 'Periodo di tolleranza iniziale'; 3 = 'Periodo di tolleranza (hardware cambiato)'; 4 = 'Periodo di tolleranza (non originale)'; 5 = 'Notifica (non attivato)'; 6 = 'Periodo di tolleranza esteso' }
$app = '55c92734-d682-4d71-983e-d6ec3f16059f'   # ApplicationID di Windows
foreach ($p in @(Get-CimInstance SoftwareLicensingProduct -Filter "ApplicationID='$app' AND PartialProductKey IS NOT NULL")) {
  $st = if ($stati.ContainsKey([int]$p.LicenseStatus)) { $stati[[int]$p.LicenseStatus] } else { "Stato $($p.LicenseStatus)" }
  "LIC|$(C $p.Name)|$st|$(C $p.PartialProductKey)"
}
$svc = Get-CimInstance SoftwareLicensingService
if ($MostraChiave -eq 1) {
  # Solo su richiesta esplicita dell'utente si legge la chiave (1.4.0-beta7)
  $oem = [string]$svc.OA3xOriginalProductKey
  if ($oem.Length -ge 5) {
    "OEM|sì|XXXXX-XXXXX-XXXXX-XXXXX-$($oem.Substring($oem.Length - 5))"
    "OEMFULL|$oem"
  } else { "OEM|no|" }
} else {
  # Inventario e report: solo la presenza, dalla descrizione (la chiave non viene letta)
  if (([string]$svc.OA3xOriginalProductKeyDescription).Trim().Length -gt 0) { "OEM|sì|" } else { "OEM|no|" }
}
Write-Output "##PROGRESS|100|Inventario completato"
