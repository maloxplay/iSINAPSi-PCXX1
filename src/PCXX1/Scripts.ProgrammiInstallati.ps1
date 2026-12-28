<#
  ProgrammiInstallati.ps1 - iSINAPSi PCXX1 (sola lettura)
  Fonte: chiavi Uninstall documentate da Windows Installer (HKLM 64/32 bit e HKCU).
#>
$ErrorActionPreference = 'SilentlyContinue'
$keys = 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\*',
        'HKLM:\SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall\*',
        'HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\*'
$list = Get-ItemProperty $keys | Where-Object { $_.DisplayName -and $_.SystemComponent -ne 1 } |
  Sort-Object DisplayName -Unique
"Programmi installati: $(@($list).Count)"
""
foreach ($p in $list) {
  $v = if ($p.DisplayVersion) { " $($p.DisplayVersion)" } else { '' }
  $pub = if ($p.Publisher) { "  -  $($p.Publisher)" } else { '' }
  "* $($p.DisplayName)$v$pub"
}
""
"Per disinstallare usare Impostazioni > App installate oppure Programmi e funzionalita' (pulsanti qui accanto)."
