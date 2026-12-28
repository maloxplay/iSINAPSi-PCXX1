<#
  Remoto.ps1 - iSINAPSi PCXX1 Pro (remoting BETA)
  Esegue un profilo sui PC remoti con PowerShell Remoting (WinRM), cmdlet documentati da Microsoft:
  Test-WSMan, New-PSSession, Invoke-Command, Copy-Item -ToSession/-FromSession, Get-FileHash, Remove-PSSession.
  Per ogni host:
   1. cartella %ProgramData%\iSINAPSi-PCXX1-Pro\Remoto\<id> con ACL solo Administrators e SYSTEM
   2. copia dell'exe Pro e del profilo, verifica SHA-256 dell'exe copiato
   3. esecuzione: exe --profilo profilo.json --json --silenzioso --output risultato.json --report-cartella <cartella> [--si] [--prova]
   4. copia di risultato.json e del report HTML in <uscita>\<host> sul PC del tecnico, poi rimozione della cartella remota
  Non modifica WinRM, TrustedHosts o firewall. La password (se indicata) arriva solo come blob DPAPI dell'utente corrente.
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
$hash = (Get-FileHash -LiteralPath $j.exe -Algorithm SHA256).Hash
$config = "$($j.exe).config"
$hosts = @($j.host)
$i = 0
foreach ($h in $hosts) {
  $i++
  $base = [int](($i - 1) * 100 / $hosts.Count)
  Write-Output ("##PROGRESS|{0}|{1}: connessione..." -f $base, $h)
  $dest = Join-Path $j.uscita ($h -replace '[^A-Za-z0-9\.\-_]', '_')
  New-Item -ItemType Directory -Path $dest -Force | Out-Null
  $p = @{ ComputerName = $h; ErrorAction = 'Stop' }
  if ($j.ssl) { $p.UseSSL = $true }
  if ($cred) { $p.Credential = $cred }
  $s = $null
  try {
    $s = New-PSSession @p
    $rdir = Invoke-Command -Session $s -ArgumentList $j.id -ScriptBlock {
      param($id)
      $root = Join-Path $env:ProgramData 'iSINAPSi-PCXX1-Pro\Remoto'
      $d = Join-Path $root $id
      New-Item -ItemType Directory -Path $d -Force | Out-Null
      $acl = New-Object System.Security.AccessControl.DirectorySecurity
      $acl.SetAccessRuleProtection($true, $false)
      foreach ($sid in 'S-1-5-32-544', 'S-1-5-18') {
        $acl.AddAccessRule((New-Object System.Security.AccessControl.FileSystemAccessRule ((New-Object System.Security.Principal.SecurityIdentifier $sid), 'FullControl', 'ContainerInherit,ObjectInherit', 'None', 'Allow')))
      }
      Set-Acl -LiteralPath $d -AclObject $acl
      $d
    }
    Write-Output ("##PROGRESS|{0}|{1}: copia del programma e del profilo..." -f ($base + [int](20 / $hosts.Count)), $h)
    Copy-Item -LiteralPath $j.exe -Destination (Join-Path $rdir 'PCXX1-Pro.exe') -ToSession $s
    if (Test-Path -LiteralPath $config) { Copy-Item -LiteralPath $config -Destination (Join-Path $rdir 'PCXX1-Pro.exe.config') -ToSession $s }
    Copy-Item -LiteralPath $j.profilo -Destination (Join-Path $rdir 'profilo.json') -ToSession $s
    Write-Output ("##PROGRESS|{0}|{1}: esecuzione del profilo..." -f ($base + [int](40 / $hosts.Count)), $h)
    $r = Invoke-Command -Session $s -ArgumentList $rdir, $hash, $j.si, $j.prova, $j.cliente -ScriptBlock {
      param($d, $hash, $si, $prova, $cliente)
      $exe = Join-Path $d 'PCXX1-Pro.exe'
      if ((Get-FileHash -LiteralPath $exe -Algorithm SHA256).Hash -ne $hash) { return @{ codice = -2; msg = 'impronta SHA-256 dell''exe copiato diversa: esecuzione annullata' } }
      $q = { param($x) '"' + ($x -replace '"', '') + '"' }
      $a = '--profilo ' + (& $q (Join-Path $d 'profilo.json')) + ' --json --silenzioso --output ' + (& $q (Join-Path $d 'risultato.json')) + ' --report-cartella ' + (& $q $d)
      if ($si) { $a += ' --si' }
      if ($prova) { $a += ' --prova' }
      if ($cliente) { $a += ' --cliente ' + (& $q $cliente) }
      $proc = Start-Process -FilePath $exe -ArgumentList $a -Wait -PassThru
      @{ codice = $proc.ExitCode; msg = '' }
    }
    $files = @(Invoke-Command -Session $s -ArgumentList $rdir -ScriptBlock { param($d) Get-ChildItem -LiteralPath $d -File | Where-Object { $_.Extension -in '.json', '.html' -and $_.Name -ne 'profilo.json' } | ForEach-Object FullName })
    foreach ($f in $files) { Copy-Item -LiteralPath $f -Destination $dest -FromSession $s }
    Invoke-Command -Session $s -ArgumentList $rdir -ScriptBlock { param($d) Remove-Item -LiteralPath $d -Recurse -Force -ErrorAction SilentlyContinue }
    $c = [int]$r.codice
    $st = if ($c -eq 0 -or $c -eq 3010 -or $c -eq 4 -or $c -eq 3) { 'ok' } else { 'errore' }
    "HOST|$h|$st|$c|$($r.msg -replace '[\|\r\n]', ' ')"
  } catch {
    "HOST|$h|errore|1|$($_.Exception.Message -replace '[\|\r\n]', ' ')"
  } finally {
    if ($s) { Remove-PSSession $s }
  }
}
Write-Output "##PROGRESS|100|Esecuzione remota completata"
