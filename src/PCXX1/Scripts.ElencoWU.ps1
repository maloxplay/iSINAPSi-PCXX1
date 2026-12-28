<#
  ElencoWU.ps1 - iSINAPSi PCXX1 (solo lettura)
  Aggiornamenti di Windows disponibili e non installati, con la Windows Update Agent API documentata da Microsoft
  (oggetto COM Microsoft.Update.Session, IUpdateSearcher.Search("IsInstalled=0 and IsHidden=0")). Non scarica e non installa nulla.
  Uscita: WU|titolo|KB|categoria|dimensioneMB|obbligatorio
#>
$ErrorActionPreference = 'Stop'
try {
  Write-Output "##PROGRESS|10|Ricerca degli aggiornamenti di Windows (può richiedere alcuni minuti)..."
  $s = New-Object -ComObject Microsoft.Update.Session
  $s.ClientApplicationID = 'iSINAPSi PCXX1'
  $r = $s.CreateUpdateSearcher().Search("IsInstalled=0 and IsHidden=0")
  foreach ($u in $r.Updates) {
    $kb = (@($u.KBArticleIDs) | ForEach-Object { "KB$_" }) -join ','
    $cat = (@($u.Categories) | Select-Object -First 1).Name
    $mb = [math]::Round([double]$u.MaxDownloadSize / 1MB, 1)
    "WU|$(($u.Title -replace '[\|\r\n]', ' '))|$kb|$cat|$mb|$(if ($u.IsMandatory) { 'sì' } else { 'no' })"
  }
  "Totale aggiornamenti disponibili: $($r.Updates.Count)"
  exit 0
} catch {
  "ERRORE: ricerca non riuscita: $($_.Exception.Message)"
  "Se Windows Update è bloccato (scheda Windows Update › Blocca) la ricerca non può funzionare."
  exit 1
}
