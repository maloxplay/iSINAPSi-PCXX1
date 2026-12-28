using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ISinapsiPCXX1;

internal enum FileRisk
{
	Sicuro,
	Attenzione,
	CriticoDiSistema
}

internal sealed class FileExplanation
{
	public string Title = "";
	public string What = "";
	public FileRisk Risk;
	public string Action = "";
	public string Metadata = "";
}

internal static class FileExplain
{
	private sealed class Entry
	{
		public string Pattern = "";
		public string Title = "";
		public string What = "";
		public FileRisk Risk;
		public string Action = "";
	}

	private static readonly Entry[] Dictionary =
	{
		E("hiberfil.sys", "Ibernazione", "File di ibernazione di Windows: contiene la RAM salvata per il riavvio rapido.", FileRisk.Attenzione, "Non cancellarlo a mano. Per liberare spazio: powercfg /h off (disattiva ibernazione e avvio rapido)."),
		E("pagefile.sys", "File di paging", "Memoria virtuale di Windows. Serve al sistema anche con molta RAM.", FileRisk.CriticoDiSistema, "Non eliminare. Si può spostare o ridimensionare da Sistema > Impostazioni avanzate."),
		E("swapfile.sys", "Swap delle app", "File di swap usato dalle app di Windows (UWP).", FileRisk.CriticoDiSistema, "Non eliminare: Windows lo ricrea e le app possono chiudersi."),
		E("windows.old", "Windows precedente", "Copia della precedente installazione di Windows dopo un aggiornamento importante.", FileRisk.Attenzione, "Si può rimuovere con Pulizia disco / Storage Sense dopo aver verificato che il nuovo Windows funzioni."),
		E(@"softwaredistribution\download", "Cache Windows Update", "Pacchetti di aggiornamento già scaricati.", FileRisk.Sicuro, "Si può svuotare a servizi Windows Update/BITS fermi. Gli aggiornamenti verranno riscaricati se servono."),
		E("winsxs", "Archivio componenti", "Deposito dei componenti di Windows (WinSxS). Molti file sono hard link: la dimensione in Esplora risorse è fuorviante.", FileRisk.CriticoDiSistema, "Non cancellare a mano. Usare DISM /Online /Cleanup-Image /StartComponentCleanup."),
		E(@"windows\installer", "Cache installer", "Pacchetti MSI/MSP usati per riparare o disinstallare programmi.", FileRisk.CriticoDiSistema, "Non cancellare a mano: le disinstallazioni e le riparazioni possono fallire."),
		E("driverstore", "Archivio driver", "Copie dei driver di terze parti e inbox (FileRepository).", FileRisk.CriticoDiSistema, "Non cancellare a mano. Rimuovere solo driver pubblicati con pnputil / DISM."),
		E("memory.dmp", "Dump completo", "Dump della memoria creato dopo un BSOD.", FileRisk.Sicuro, "Si può spostare o eliminare dopo l'analisi. Conservane una copia se stai diagnosticando il crash."),
		E("cbs.log", "Log CBS", "Registro di manutenzione componenti (TrustedInstaller / CBS).", FileRisk.Sicuro, "Utile in diagnosi; si può archiviare. Non è un file di avvio."),
		E("system volume information", "Ripristino configurazione", "Punti di ripristino, copie shadow e dati di indicizzazione.", FileRisk.Attenzione, "Non cancellare a mano. Ridurre lo spazio da Protezione sistema."),
		E(".ost", "Cache Outlook", "Copia offline della cassetta Exchange/Microsoft 365.", FileRisk.Attenzione, "Non eliminare se Outlook deve restare offline. Si può ricreare riscaricando la posta."),
		E(".pst", "Archivio Outlook", "Archivio locale di posta, calendari e contatti.", FileRisk.Attenzione, "È un dato dell'utente: copiare prima di qualsiasi spostamento."),
		E(@"appdata\local\temp", "Temporanei utente", "File temporanei delle applicazioni dell'utente.", FileRisk.Sicuro, "Si possono eliminare i file non in uso. Chiudere i programmi prima."),
		E(@"\temp\", "Temporanei", "Cartella temporanei.", FileRisk.Sicuro, "Eliminare solo file non in uso."),
		E(@"google\chrome\user data\default\cache", "Cache Chrome", "Cache del browser Chrome.", FileRisk.Sicuro, "Si può svuotare a browser chiuso. I siti riscaricheranno le risorse."),
		E(@"microsoft\edge\user data\default\cache", "Cache Edge", "Cache del browser Edge.", FileRisk.Sicuro, "Si può svuotare a browser chiuso."),
		E(@"mozilla\firefox\profiles", "Profilo Firefox", "Profilo Firefox: cache, ma anche preferiti e impostazioni.", FileRisk.Attenzione, "Svuotare solo cache/cache2, non l'intero profilo."),
		E("$recycle.bin", "Cestino", "File eliminati in attesa di svuotamento.", FileRisk.Sicuro, "Svuotare il Cestino solo dopo aver verificato il contenuto."),
		E("prefetch", "Prefetch", "Tracce di avvio dei programmi per velocizzare l'apertura.", FileRisk.Sicuro, "Si può pulire; Windows le ricrea."),
		E("thumbcache", "Miniature", "Cache delle anteprime di Esplora risorse.", FileRisk.Sicuro, "Si può eliminare a Esplora risorse chiuso."),
		E(@"windows\logs", "Log di Windows", "Registri di installazione, CBS, DISM e aggiornamenti.", FileRisk.Attenzione, "Archiviare prima di pulire se stai diagnosticando un errore."),
		E("dumpstack.log", "Log dump", "File temporaneo usato durante la creazione di un dump.", FileRisk.Sicuro, "Di solito ricreato da Windows."),
		E(@"windows\livekernelreports", "Dump kernel live", "Dump di errori hardware/driver senza BSOD completo.", FileRisk.Sicuro, "Conservare se stai diagnosticando; altrimenti si possono archiviare."),
		E("ntuser.dat", "Registro utente", "Hive del registro dell'utente.", FileRisk.CriticoDiSistema, "Non eliminare: il profilo non si caricherebbe."),
		E(@"windows\system32\config\system", "Hive SYSTEM", "Registro di sistema: servizi, driver, controllo.", FileRisk.CriticoDiSistema, "Non modificare senza backup. In Live: backup automatico prima di ogni scrittura."),
		E(@"windows\system32\config\software", "Hive SOFTWARE", "Registro software del computer.", FileRisk.CriticoDiSistema, "Non modificare senza backup."),
		E("bootmgr", "Boot manager BIOS", "Gestore di avvio Legacy/MBR.", FileRisk.CriticoDiSistema, "Non eliminare. Riparare con bootsect/bcdboot."),
		E(@"efi\microsoft\boot", "Avvio UEFI", "File di avvio UEFI e archivio BCD.", FileRisk.CriticoDiSistema, "Non eliminare. Riparare con bcdboot /f UEFI."),
		E("recovery", "Partizione di ripristino", "Ambiente Windows RE.", FileRisk.CriticoDiSistema, "Non eliminare: serve al ripristino e a WinRE.")
	};

	public static FileExplanation Explain(string path)
	{
		string full = path ?? "";
		string norm = full.Replace('/', '\\').ToLowerInvariant();
		string name = "";
		try
		{
			name = Path.GetFileName(full.TrimEnd('\\', '/')) ?? "";
		}
		catch
		{
			name = full;
		}
		Entry? hit = Dictionary.FirstOrDefault(e => Matches(norm, name, e.Pattern));
		FileExplanation exp = hit == null
			? new FileExplanation
			{
				Title = string.IsNullOrEmpty(name) ? full : name,
				What = "Nessuna voce nel dizionario interno. Valutare tipo, produttore, firma e percorso prima di qualsiasi eliminazione.",
				Risk = GuessRisk(norm),
				Action = GuessRisk(norm) == FileRisk.CriticoDiSistema ? "Non eliminare: percorso di sistema." : "Se non serve, preferire Cestino o Quarantena PCXX1 (ripristinabile)."
			}
			: new FileExplanation
			{
				Title = hit.Title,
				What = hit.What,
				Risk = hit.Risk,
				Action = hit.Action
			};
		exp.Metadata = ReadMetadata(full);
		return exp;
	}

	public static string RiskLabel(FileRisk risk)
	{
		return risk switch
		{
			FileRisk.Sicuro => "Sicuro",
			FileRisk.Attenzione => "Attenzione",
			_ => "Critico di sistema"
		};
	}

	internal static bool Matches(string normPath, string fileName, string pattern)
	{
		string p = pattern.ToLowerInvariant();
		if (p.StartsWith("."))
		{
			return fileName.EndsWith(p, StringComparison.OrdinalIgnoreCase);
		}
		return normPath.IndexOf(p, StringComparison.OrdinalIgnoreCase) >= 0 || string.Equals(fileName, p, StringComparison.OrdinalIgnoreCase);
	}

	private static FileRisk GuessRisk(string norm)
	{
		if (norm.IndexOf(@"\windows\", StringComparison.Ordinal) >= 0 || norm.EndsWith(@"\windows") || norm.IndexOf(@"\program files", StringComparison.Ordinal) >= 0)
		{
			return FileRisk.CriticoDiSistema;
		}
		if (norm.IndexOf(@"\programdata\", StringComparison.Ordinal) >= 0 || norm.IndexOf(@"\appdata\", StringComparison.Ordinal) >= 0)
		{
			return FileRisk.Attenzione;
		}
		return FileRisk.Sicuro;
	}

	private static string ReadMetadata(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				FileInfo fi = new FileInfo(path);
				string ver = "";
				string company = "";
				try
				{
					System.Diagnostics.FileVersionInfo vi = System.Diagnostics.FileVersionInfo.GetVersionInfo(path);
					ver = vi.FileVersion ?? "";
					company = vi.CompanyName ?? "";
				}
				catch
				{
				}
				return "File · " + fi.Length.ToString("N0") + " byte · modificato " + fi.LastWriteTime.ToString("dd/MM/yyyy HH:mm") +
					" · creato " + fi.CreationTime.ToString("dd/MM/yyyy HH:mm") +
					" · attributi " + fi.Attributes +
					(ver != "" ? " · versione " + ver : "") +
					(company != "" ? " · " + company : "") +
					" · firma Authenticode: " + SignatureStatus(path);
			}
			if (Directory.Exists(path))
			{
				DirectoryInfo di = new DirectoryInfo(path);
				return "Cartella · modificata " + di.LastWriteTime.ToString("dd/MM/yyyy HH:mm") + " · attributi " + di.Attributes;
			}
		}
		catch (Exception ex)
		{
			return "Metadati non leggibili: " + ex.Message;
		}
		return "Percorso non trovato.";
	}

	private static string SignatureStatus(string path)
	{
		try
		{
			string ext = Path.GetExtension(path).ToLowerInvariant();
			if (ext != ".exe" && ext != ".dll" && ext != ".sys" && ext != ".msi")
			{
				return "non applicabile";
			}
			// Verifica Authenticode demandata a WinVerifyTrust su Windows; su altri host resta "non verificata".
			return Environment.OSVersion.Platform == PlatformID.Win32NT ? "verifica disponibile su Windows" : "non verificata";
		}
		catch
		{
			return "non verificata";
		}
	}

	private static Entry E(string pattern, string title, string what, FileRisk risk, string action)
	{
		return new Entry { Pattern = pattern, Title = title, What = what, Risk = risk, Action = action };
	}
}
