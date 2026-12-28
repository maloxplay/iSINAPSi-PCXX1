using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISinapsiPCXX1;

internal static class DiagBundle
{
	public static async Task<string> CreateAsync(string zipPath, ProcessRunner runner, Action<string> progress)
	{
		Action<string> progress2 = progress;
		ProcessRunner runner2 = runner;
		string tmp = Path.Combine(Path.GetTempPath(), "PCXX1_diagnostica_" + Guid.NewGuid().ToString("N").Substring(0, 8));
		Directory.CreateDirectory(tmp);
		List<string> summary = new List<string>();
		try
		{
			await Script("01_sistema.txt", "ReportSistema.ps1", "", "Informazioni di sistema");
			await Cmd("02_rete.txt", "Configurazione di rete", new(string, string)[3]
			{
				("ipconfig.exe", "/all"),
				("route.exe", "print"),
				("netsh.exe", "interface ip show config")
			});
			await Script("03_dischi.txt", "SaluteDischi.ps1", "", "Salute dei dischi (SMART)");
			await Script("04_eventi_errore.txt", "EventiErrore.ps1", "-Giorni 7 -Max 300", "Eventi critici ed errori degli ultimi 7 giorni (System, Application)");
			progress2("Programmi all'avvio e servizi");
			IEnumerable<string> second = from e in StartupManager.ListRegistryAndFolders()
				select (e.Enabled ? "attivo      " : "DISATTIVATO ") + " | " + e.TypeText + " | " + e.Location + " | " + e.Name + " | " + e.Command;
			File.WriteAllLines(Path.Combine(tmp, "05_avvio.txt"), new string[2] { "### Programmi all'avvio (chiavi Run e cartelle Esecuzione automatica)", "" }.Concat(second), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
			await Script("05_avvio_attivita.txt", "ElencoAvvioAttivita.ps1", "", "Attività pianificate all'accesso o all'avvio");
			IEnumerable<string> second2 = from s in ServiceManager.List()
				select s.Name + " | " + s.Display + " | " + s.StatusText + " | " + s.StartText;
			File.WriteAllLines(Path.Combine(tmp, "06_servizi.txt"), new string[2] { "### Servizi (nome | nome visualizzato | stato | tipo di avvio)", "" }.Concat(second2), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
			summary.Add("05_avvio.txt, 05_avvio_attivita.txt, 06_servizi.txt");
			await Script("07_programmi.txt", "ProgrammiInstallati.ps1", "", "Programmi installati");
			progress2("Log dell'app");
			string text = Path.Combine(tmp, "log_app");
			Directory.CreateDirectory(text);
			if (Directory.Exists(AppPaths.LogDir))
			{
				foreach (FileInfo item3 in (from f in new DirectoryInfo(AppPaths.LogDir).GetFiles("*.log")
					orderby f.LastWriteTime descending
					select f).Take(10))
				{
					try
					{
						File.Copy(item3.FullName, Path.Combine(text, item3.Name));
					}
					catch
					{
					}
				}
			}
			File.WriteAllText(Path.Combine(tmp, "00_LEGGIMI.txt"), "Pacchetto diagnostico - iSINAPSi PCXX1 Pro " + AppPaths.Version + " (Portable)" + Environment.NewLine + $"Creato il {DateTime.Now:dd/MM/yyyy HH:mm}" + Environment.NewLine + Environment.NewLine + "Contiene solo informazioni tecniche: configurazione di sistema e di rete, salute dei dischi, eventi di errore di Windows," + Environment.NewLine + "programmi all'avvio, servizi, programmi installati e log di questa app. Nessun documento, foto, dato dei browser o posta." + Environment.NewLine + "ATTENZIONE: i file contengono comunque dati che identificano il PC (nome del computer e dell'utente, numero di serie," + Environment.NewLine + "indirizzi IP e MAC, nomi delle reti, percorsi). Condividi il pacchetto solo con chi ti assiste e di cui ti fidi." + Environment.NewLine + Environment.NewLine + string.Join(Environment.NewLine, summary) + Environment.NewLine + Environment.NewLine + "iSINAPSi · powered by Manuele overnext" + Environment.NewLine, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
			progress2("Compressione");
			if (File.Exists(zipPath))
			{
				File.Delete(zipPath);
			}
			ZipFile.CreateFromDirectory(tmp, zipPath, CompressionLevel.Optimal, includeBaseDirectory: false);
			return zipPath;
		}
		finally
		{
			try
			{
				Directory.Delete(tmp, recursive: true);
			}
			catch
			{
			}
		}
		async Task Cmd(string file, string title, params (string exe, string args)[] cmds)
		{
			progress2(title);
			StringBuilder sb = new StringBuilder("### " + title + Environment.NewLine);
			for (int i = 0; i < cmds.Length; i++)
			{
				(string exe, string args) tuple = cmds[i];
				string item = tuple.exe;
				string item2 = tuple.args;
				sb.AppendLine().AppendLine("> " + item + " " + item2);
				List<string> lines = new List<string>();
				try
				{
					int num = await runner2.RunAsync(ProcessRunner.Sys32(item), item2, ProcessRunner.Oem, delegate(string l)
					{
						lock (lines)
						{
							lines.Add(l);
						}
					});
					sb.AppendLine(string.Join(Environment.NewLine, lines)).AppendLine($"(codice {num})");
				}
				catch (Exception ex)
				{
					sb.AppendLine("Errore: " + ex.Message);
				}
			}
			File.WriteAllText(Path.Combine(tmp, file), sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
			summary.Add(file + ": " + title);
		}
		async Task Script(string file, string script, string args, string title)
		{
			progress2(title);
			List<string> lines2 = new List<string>();
			int num2;
			try
			{
				num2 = await runner2.RunScriptAsync(script, args, delegate(string l)
				{
					if (!l.StartsWith("##PROGRESS|", StringComparison.Ordinal))
					{
						lock (lines2)
						{
							lines2.Add(l);
						}
					}
				});
			}
			catch (Exception ex2)
			{
				lines2.Add("Errore: " + ex2.Message);
				num2 = -1;
			}
			File.WriteAllLines(Path.Combine(tmp, file), new string[2]
			{
				"### " + title,
				""
			}.Concat(lines2), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
			summary.Add($"{file}: {title} (codice {num2})");
		}
	}
}
