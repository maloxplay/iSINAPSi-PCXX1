<#
  TestRemoto.ps1 - iSINAPSi PCXX1 Pro (remoting BETA, sola lettura)
  Per ogni host: Test-WSMan, New-PSSession, lettura di nome, sistema operativo, versione di PowerShell e privilegi.
  Non modifica WinRM, TrustedHosts o firewall. Credenziali: quelle correnti di Windows oppure un utente con password
  protetta da DPAPI (ConvertTo-SecureString senza chiave = DPAPI dell'utente corrente), in un file eliminato subito dopo.
  Uscita: HOST|host|ok/errore|codice|messaggio
#>
param([Parameter(Mandatory = $true)][string]$Job)
$ErrorActionPreference = 'Stop'
$j = Get-Content -LiteralPath $Job -Raw -Encoding UTF8 | ConvertFrom-Json
$cred = $null
if ($j.utente) {
  $sec = (Get-Content -LiteralPath $j.credFile -Raw).Trim() | ConvertTo-SecureString
  $cred = New-Object System.Management.Automation.PSCredential ($j.utente, $sec)
}
if ($j.credFile) { Remove-Item -LiteralPath $j.credFile -Force -ErrorAction SilentlyContinue }
$hosts = @($j.host)
$i = 0
foreach ($h in $hosts) {
  $i++
  Write-Output ("##PROGRESS|{0}|Test di {1}..." -f [int](($i - 1) * 100 / $hosts.Count), $h)
  $p = @{ ComputerName = $h; ErrorAction = 'Stop' }
  if ($j.ssl) { $p.UseSSL = $true }
  try {
    $t = @{} + $p
    if ($cred) { $t.Credential = $cred; $t.Authentication = 'Negotiate' }
    Test-WSMan @t | Out-Null
    if ($cred) { $p.Credential = $cred }
    $s = New-PSSession @p
    try {
      $info = Invoke-Command -Session $s -ScriptBlock {
        $os = Get-CimInstance Win32_OperatingSystem
        $adm = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
        $net = (Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full' -ErrorAction SilentlyContinue).Release
        "{0}: {1} build {2}, PowerShell {3}, amministratore: {4}, .NET 4.8: {5}" -f $env:COMPUTERNAME, $os.Caption, $os.BuildNumber, $PSVersionTable.PSVersion, $(if ($adm) { 'sì' } else { 'NO' }), $(if ($net -ge 528040) { 'sì' } else { 'NO' })
      }
      "HOST|$h|ok|0|$($info -replace '[\|\r\n]', ' ')"
    } finally { Remove-PSSession $s }
  } catch {
    $m = $_.Exception.Message -replace '[\|\r\n]', ' '
    "HOST|$h|errore|1|$m"
  }
}
Write-Output "##PROGRESS|100|Test completato"
