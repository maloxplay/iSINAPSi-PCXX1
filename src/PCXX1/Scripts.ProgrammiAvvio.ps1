<#
  ProgrammiAvvio.ps1 - iSINAPSi PCXX1 (solo lettura)
  Fonte: classe CIM Win32_StartupCommand (chiavi Run e cartelle Esecuzione automatica).
#>
$ErrorActionPreference = 'SilentlyContinue'
$list = Get-CimInstance Win32_StartupCommand | Sort-Object Location, Name
if (-not $list) { "Nessun programma all'avvio trovato."; exit 0 }
"Programmi all'avvio trovati: $(@($list).Count)"
""
foreach ($i in $list) {
  "* $($i.Name)"
  "    Comando : $($i.Command)"
  "    Origine : $($i.Location)"
  "    Utente  : $($i.User)"
}
""
"Nota: elenco in sola lettura. Per disattivare un elemento usare Gestione attivita' > App di avvio."
