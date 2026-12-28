using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using ISinapsiPCXX1.Automation;

namespace ISinapsiPCXX1;

internal static class Cli
{
	private sealed class Opts
	{
		public readonly List<string> Positional = new List<string>();

		public readonly HashSet<string> Flags = new HashSet<string>();

		public readonly Dictionary<string, string> Values = new Dictionary<string, string>();

		public bool Has(string f)
		{
			return Flags.Contains(f);
		}

		public string? Val(string k)
		{
			if (!Values.TryGetValue(k, out string value))
			{
				return null;
			}
			return value;
		}
	}

	[CompilerGenerated]
	private sealed class _003CHelpLines_003Ed__21 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private string _003Cexe_003E5__2;

		string IEnumerator<string>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CHelpLines_003Ed__21(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Cexe_003E5__2 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Cexe_003E5__2 = Path.GetFileName(Assembly.GetExecutingAssembly().Location);
				_003C_003E2__current = "Uso:  " + _003Cexe_003E5__2 + " [comando] [opzioni]";
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = "  (senza comando)                apre l'interfaccia grafica";
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				_003C_003E2__current = "  --scheda <nome>                apre l'interfaccia grafica su una scheda (es. --scheda Rete)";
				_003C_003E1__state = 3;
				return true;
			case 3:
				_003C_003E1__state = -1;
				_003C_003E2__current = "  --aiuto | --versione";
				_003C_003E1__state = 4;
				return true;
			case 4:
				_003C_003E1__state = -1;
				_003C_003E2__current = "  --pulizia-rapida --si          Temp dell'utente (> 24 ore), Cestino, cache dei browser chiusi (senza --si: solo anteprima)";
				_003C_003E1__state = 5;
				return true;
			case 5:
				_003C_003E1__state = -1;
				_003C_003E2__current = "  --report [cartella]            report di sistema .txt";
				_003C_003E1__state = 6;
				return true;
			case 6:
				_003C_003E1__state = -1;
				_003C_003E2__current = "  --inventario [--completo] [--json] [--output f.json] [--mostra-chiave]";
				_003C_003E1__state = 7;
				return true;
			case 7:
				_003C_003E1__state = -1;
				_003C_003E2__current = "                                 hardware, programmi, hotfix, driver, licenza; chiave OEM sempre mascherata,";
				_003C_003E1__state = 8;
				return true;
			case 8:
				_003C_003E1__state = -1;
				_003C_003E2__current = "                                 completa solo con --mostra-chiave e solo a schermo (mai in log o JSON)";
				_003C_003E1__state = 9;
				return true;
			case 9:
				_003C_003E1__state = -1;
				_003C_003E2__current = "  --audit [--json] [--output f]  audit di sicurezza in sola lettura (codice 4 se ci sono criticità)";
				_003C_003E1__state = 10;
				return true;
			case 10:
				_003C_003E1__state = -1;
				_003C_003E2__current = "  --report-html [cartella] [--cliente \"nome\"] [--oscura-pc]   report per il cliente (HTML stampabile in PDF)";
				_003C_003E1__state = 11;
				return true;
			case 11:
				_003C_003E1__state = -1;
				_003C_003E2__current = "  --esporta-preferiti [cartella] [--zip]   solo preferiti dei browser in HTML (mai password, cookie o cronologia);";
				_003C_003E1__state = 12;
				return true;
			case 12:
				_003C_003E1__state = -1;
				_003C_003E2__current = "                                 --zip: un archivio AES-256 con la password della variabile PCXX1_ZIP_PASSWORD (min. 8 caratteri)";
				_003C_003E1__state = 13;
				return true;
			case 13:
				_003C_003E1__state = -1;
				_003C_003E2__current = "  --smart | --elenco-avvio | --diagnostica <file.zip>";
				_003C_003E1__state = 14;
				return true;
			case 14:
				_003C_003E1__state = -1;
				_003C_003E2__current = "  --profilo <file.json|ricetta> [--prova] [--si] [--json] [--output f] [--silenzioso] [--cliente \"nome\"] [--report-cartella dir]";
				_003C_003E1__state = 15;
				return true;
			case 15:
				_003C_003E1__state = -1;
				_003C_003E2__current = "  --ricette | --azioni | --valida-profilo <file> | --esporta-ricetta <nome> <file>";
				_003C_003E1__state = 16;
				return true;
			case 16:
				_003C_003E1__state = -1;
				_003C_003E2__current = "  --audit-correggi <id[,id]> --si   correzioni dell'audit (elenco chiuso, vedi --azioni)";
				_003C_003E1__state = 17;
				return true;
			case 17:
				_003C_003E1__state = -1;
				_003C_003E2__current = "  --wu-elenco                    aggiornamenti di Windows disponibili (sola lettura)";
				_003C_003E1__state = 18;
				return true;
			case 18:
				_003C_003E1__state = -1;
				_003C_003E2__current = "  --winget-elenco [--json]       programmi aggiornabili con winget";
				_003C_003E1__state = 19;
				return true;
			case 19:
				_003C_003E1__state = -1;
				_003C_003E2__current = "  --winget-aggiorna (--id <id>[,<id>] | --tutti) --si";
				_003C_003E1__state = 20;
				return true;
			case 20:
				_003C_003E1__state = -1;
				_003C_003E2__current = "  --test-remoto --host <pc1,pc2> [--ssl] [--credenziale <nome>]                       (BETA)";
				_003C_003E1__state = 21;
				return true;
			case 21:
				_003C_003E1__state = -1;
				_003C_003E2__current = "  --remoto --host <pc1,pc2> --profilo <p> [--ssl] [--credenziale <nome>] [--prova] [--si]  (BETA)";
				_003C_003E1__state = 22;
				return true;
			case 22:
				_003C_003E1__state = -1;
				_003C_003E2__current = "      --credenziale = nome salvato in Gestione credenziali di Windows (dall'interfaccia). Nessuna password in riga di comando.";
				_003C_003E1__state = 23;
				return true;
			case 23:
				_003C_003E1__state = -1;
				_003C_003E2__current = "  /schedule-list [--json]        attività schedulate da PCXX1 (cartella \\iSINAPSi\\PCXX1\\), anche da una copia portable";
				_003C_003E1__state = 24;
				return true;
			case 24:
				_003C_003E1__state = -1;
				_003C_003E2__current = "  /unschedule <nome>             rimuove un'attività schedulata da PCXX1";
				_003C_003E1__state = 25;
				return true;
			case 25:
				_003C_003E1__state = -1;
				_003C_003E2__current = "  /unschedule-all                rimuove tutte le attività schedulate da PCXX1 e la cartella stabile se non serve più";
				_003C_003E1__state = 26;
				return true;
			case 26:
				_003C_003E1__state = -1;
				_003C_003E2__current = "      alias italiani: --attivita-elenco, --attivita-rimuovi <nome>, --attivita-rimuovi-tutte";
				_003C_003E1__state = 27;
				return true;
			case 27:
				_003C_003E1__state = -1;
				_003C_003E2__current = "L'edizione Pro richiede un prompt dei comandi come amministratore.";
				_003C_003E1__state = 28;
				return true;
			case 28:
				_003C_003E1__state = -1;
				_003C_003E2__current = "Alias inglesi: --profile --dry-run --yes --json --output --quiet --inventory --audit-fix --html-report --remote ...";
				_003C_003E1__state = 29;
				return true;
			case 29:
				_003C_003E1__state = -1;
				_003C_003E2__current = "Il prompt non attende le app grafiche: usare  start \"\" /wait " + _003Cexe_003E5__2 + " ...  per leggere %ERRORLEVEL%.";
				_003C_003E1__state = 30;
				return true;
			case 30:
				_003C_003E1__state = -1;
				_003C_003E2__current = "Codici di uscita: 0 ok, 1 errore, 2 argomenti non validi, 3 conferma --si mancante, 4 completato con avvisi,";
				_003C_003E1__state = 31;
				return true;
			case 31:
				_003C_003E1__state = -1;
				_003C_003E2__current = "                  5 servono privilegi di amministratore, 6 profilo non valido, 3010 completato, riavvio richiesto.";
				_003C_003E1__state = 32;
				return true;
			case 32:
				_003C_003E1__state = -1;
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				return this;
			}
			return new _003CHelpLines_003Ed__21(0);
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<string>)this).GetEnumerator();
		}
	}

	private const int ATTACH_PARENT_PROCESS = -1;

	private static readonly Dictionary<string, string> Aliases = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		["--help"] = "--aiuto",
		["/?"] = "--aiuto",
		["-h"] = "--aiuto",
		["--version"] = "--versione",
		["--quick-clean"] = "--pulizia-rapida",
		["--profile"] = "--profilo",
		["--recipes"] = "--ricette",
		["--export-recipe"] = "--esporta-ricetta",
		["--validate"] = "--valida-profilo",
		["--actions"] = "--azioni",
		["--inventory"] = "--inventario",
		["--audit-fix"] = "--audit-correggi",
		["--html-report"] = "--report-html",
		["--export-bookmarks"] = "--esporta-preferiti",
		["--winget-list"] = "--winget-elenco",
		["--winget-upgrade"] = "--winget-aggiorna",
		["--wu-list"] = "--wu-elenco",
		["--remote"] = "--remoto",
		["--remote-test"] = "--test-remoto",
		["--dry-run"] = "--prova",
		["--whatif"] = "--prova",
		["--yes"] = "--si",
		["--quiet"] = "--silenzioso",
		["--client"] = "--cliente",
		["--report-dir"] = "--report-cartella",
		["--show-key"] = "--mostra-chiave",
		["--all"] = "--tutti",
		["--host"] = "--host",
		["--credential"] = "--credenziale",
		["--full"] = "--completo",
		["/schedule-list"] = "--attivita-elenco",
		["--schedule-list"] = "--attivita-elenco",
		["/unschedule-all"] = "--attivita-rimuovi-tutte",
		["--unschedule-all"] = "--attivita-rimuovi-tutte",
		["/unschedule"] = "--attivita-rimuovi",
		["--unschedule"] = "--attivita-rimuovi",
		["/json"] = "--json",
		["/quiet"] = "--silenzioso"
	};

	private static readonly string[] Commands = new string[25]
	{
		"--aiuto", "--pulizia-rapida", "--report", "--versione", "--inventario", "--audit", "--report-html", "--esporta-preferiti", "--smart", "--diagnostica",
		"--elenco-avvio", "--profilo", "--ricette", "--esporta-ricetta", "--valida-profilo", "--azioni", "--audit-correggi", "--winget-elenco", "--winget-aggiorna", "--wu-elenco",
		"--remoto", "--test-remoto", "--attivita-elenco", "--attivita-rimuovi-tutte", "--attivita-rimuovi"
	};

	private static readonly StringBuilder _out = new StringBuilder();

	private static bool _quiet;

	private static readonly string[] ValueOptions = new string[6] { "--output", "--cliente", "--report-cartella", "--id", "--host", "--credenziale" };

	private static readonly string[] FlagOptions = new string[10] { "--si", "--prova", "--json", "--silenzioso", "--mostra-chiave", "--tutti", "--ssl", "--completo", "--oscura-pc", "--zip" };

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool AttachConsole(int dwProcessId);

	private static string Canon(string a)
	{
		if (!Aliases.TryGetValue(a, out string value))
		{
			return a.ToLowerInvariant();
		}
		return value;
	}

	public static bool IsCliRequest(string[] args)
	{
		if (args.Length != 0)
		{
			return Commands.Contains(Canon(args[0]));
		}
		return false;
	}

	public static bool IsUnknownOption(string[] args)
	{
		if (args.Length != 0 && (args[0].StartsWith("--") || args[0] == "/?") && !IsCliRequest(args))
		{
			return !args[0].Equals("--scheda", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public static void AttachParent()
	{
		try
		{
			AttachConsole(-1);
		}
		catch
		{
		}
	}

	public static void W(string s = "")
	{
		_out.AppendLine(s);
		if (!_quiet)
		{
			try
			{
				Console.WriteLine(s);
			}
			catch
			{
			}
		}
	}

	private static void Machine(string s)
	{
		try
		{
			Console.WriteLine(s);
		}
		catch
		{
		}
	}

	private static Opts Parse(string[] args)
	{
		Opts opts = new Opts();
		for (int i = 1; i < args.Length; i++)
		{
			string text = Canon(args[i]);
			if (ValueOptions.Contains(text))
			{
				if (i + 1 >= args.Length)
				{
					throw new ArgumentException("manca il valore di " + text);
				}
				opts.Values[text] = args[++i];
			}
			else if (FlagOptions.Contains(text))
			{
				opts.Flags.Add(text);
			}
			else
			{
				if (text.StartsWith("--"))
				{
					throw new ArgumentException("opzione sconosciuta: " + args[i]);
				}
				opts.Positional.Add(args[i]);
			}
		}
		return opts;
	}

	public static int Run(string[] args)
	{
		string text = Canon(args[0]);
		Opts opts;
		try
		{
			opts = Parse(args);
		}
		catch (ArgumentException ex)
		{
			W();
			return Bad(ex.Message);
		}
		_quiet = opts.Has("--silenzioso");
		W();
		W("iSINAPSi PCXX1 Pro " + AppPaths.Version + " (Portable) - riga di comando");
		int num;
		try
		{
			switch (text)
			{
			case "--versione":
				num = 0;
				break;
			case "--pulizia-rapida":
				num = QuickCleanCmd(opts.Has("--si"));
				break;
			case "--report":
				num = ReportCmd((opts.Positional.Count > 0) ? opts.Positional[0] : AppPaths.ReportDir);
				break;
			case "--inventario":
				num = InventoryCmd(opts);
				break;
			case "--audit":
				num = AuditCmd(opts);
				break;
			case "--report-html":
				num = HtmlReportCmd(opts);
				break;
			case "--esporta-preferiti":
				num = BookmarksCmd(opts);
				break;
			case "--smart":
				num = SmartCmd();
				break;
			case "--diagnostica":
				num = ((opts.Positional.Count > 0) ? DiagCmd(opts.Positional[0]) : Bad("Indicare il file .zip da creare, es. --diagnostica C:\\Assistenza\\diagnostica.zip"));
				break;
			case "--elenco-avvio":
				num = StartupCmd();
				break;
			case "--profilo":
				num = ProfileCmd(opts);
				break;
			case "--ricette":
				num = RecipesCmd();
				break;
			case "--esporta-ricetta":
				num = ((opts.Positional.Count >= 2) ? ExportRecipeCmd(opts.Positional[0], opts.Positional[1]) : Bad("uso: --esporta-ricetta <nome> <file.json>"));
				break;
			case "--valida-profilo":
				num = ((opts.Positional.Count > 0) ? ValidateCmd(opts.Positional[0]) : Bad("uso: --valida-profilo <file.json>"));
				break;
			case "--azioni":
				num = ActionsCmd();
				break;
			case "--audit-correggi":
				num = AuditFixCmd(opts);
				break;
			case "--winget-elenco":
				num = WingetListCmd(opts);
				break;
			case "--winget-aggiorna":
				num = WingetUpgradeCmd(opts);
				break;
			case "--wu-elenco":
				num = WuListCmd(opts);
				break;
			case "--test-remoto":
				num = RemoteTestCmd(opts);
				break;
			case "--remoto":
				num = RemoteCmd(opts);
				break;
			case "--attivita-elenco":
				num = ScheduleListCmd(opts);
				break;
			case "--attivita-rimuovi-tutte":
				num = UnscheduleAllCmd();
				break;
			case "--attivita-rimuovi":
				num = ((opts.Positional.Count > 0) ? UnscheduleCmd(string.Join(" ", opts.Positional)) : Bad("uso: /unschedule <nome>"));
				break;
			default:
				Help();
				num = 0;
				break;
			}
		}
		catch (Exception ex2)
		{
			W("ERRORE: " + ex2.Message);
			num = 1;
		}
		W($"Codice di uscita: {num}");
		SaveLog(text);
		return num;
	}

	private static int ScheduleListCmd(Opts o)
	{
		List<FixedTask> list = TaskSchedulerCom.List();
		if (list.Count == 0)
		{
			W("Nessuna attività nella cartella \\iSINAPSi\\PCXX1\\.");
		}
		foreach (FixedTask item in list)
		{
			W(item.Name + (item.Managed ? "" : "  (non creata da PCXX1)"));
			W("   " + item.TriggerText + " · " + item.StateText + " · ultima: " + ((item.LastRun.Year < 2000) ? "-" : item.LastRun.ToString("dd/MM/yyyy HH:mm")) + " (" + item.ResultText + ") · prossima: " + ((item.NextRun.Year < 2000) ? "-" : item.NextRun.ToString("dd/MM/yyyy HH:mm")));
			W("   " + (item.ExeMissing ? "ESEGUIBILE MANCANTE: " : "") + item.Job.Exe + " " + item.Job.Arguments);
		}
		WriteJson(o, list.Select((FixedTask t) => new Dictionary<string, object>
		{
			["nome"] = t.Name,
			["gestita"] = t.Managed,
			["attiva"] = t.Enabled,
			["pianificazione"] = t.TriggerText,
			["ultima"] = ((t.LastRun.Year < 2000) ? null : t.LastRun.ToString("s")),
			["prossima"] = ((t.NextRun.Year < 2000) ? null : t.NextRun.ToString("s")),
			["esito"] = t.LastResult,
			["eseguibile"] = t.Job.Exe,
			["eseguibileMancante"] = t.ExeMissing,
			["argomenti"] = t.Job.Arguments
		}).ToList());
		if (!list.Any((FixedTask t) => t.ExeMissing))
		{
			return 0;
		}
		return 4;
	}

	private static int UnscheduleAllCmd()
	{
		List<string> list = ScheduleManager.RemoveAll();
		foreach (string item in list)
		{
			W(item);
		}
		if (!list.Any((string m) => m.StartsWith("Non rimossa")))
		{
			return 0;
		}
		return 4;
	}

	private static int UnscheduleCmd(string name)
	{
		string name2 = name;
		FixedTask fixedTask = TaskSchedulerCom.List().FirstOrDefault((FixedTask x) => x.Name.Equals(name2, StringComparison.OrdinalIgnoreCase));
		if (fixedTask == null)
		{
			W("Attività non trovata: " + name2);
			return 1;
		}
		if (!fixedTask.Managed)
		{
			W("«" + fixedTask.Name + "» non porta il marcatore di PCXX1: non viene rimossa.");
			return 1;
		}
		ScheduleManager.Remove(fixedTask.Name);
		W("Rimossa: " + fixedTask.Name);
		foreach (string item in ScheduleManager.CleanupStableDir())
		{
			W(item);
		}
		ScheduleManager.WriteEmergencyScript();
		return 0;
	}

	public static int Bad(string msg)
	{
		W("Argomenti non validi: " + msg);
		W("Usare --aiuto per l'elenco dei comandi.");
		return 2;
	}

	[IteratorStateMachine(typeof(_003CHelpLines_003Ed__21))]
	public static IEnumerable<string> HelpLines()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CHelpLines_003Ed__21(-2);
	}

	public static void Help()
	{
		W();
		foreach (string item in HelpLines())
		{
			W(item);
		}
	}

	private static void WriteJson(Opts o, object payload)
	{
		string text = Json.Serialize(payload);
		string text2 = o.Val("--output");
		if (text2 != null)
		{
			string fullPath = Path.GetFullPath(text2);
			Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
			File.WriteAllText(fullPath, text + "\n", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			W("JSON salvato: " + fullPath);
		}
		if (o.Has("--json"))
		{
			Machine(text);
		}
	}

	private static int QuickCleanCmd(bool yes)
	{
		(long, long)? tuple = QuickClean.RecycleBinInfo();
		W("Pulizia rapida: Temp dell'utente (più vecchi di 24 ore), Cestino" + ((!tuple.HasValue) ? "" : $" ({tuple.Value.Item1} elementi, {DiskSpace.Fmt(tuple.Value.Item2)})") + ", cache dei browser chiusi.");
		if (!yes)
		{
			W("Nessuna modifica: aggiungere --si per confermare.");
			return 3;
		}
		FileLog.Write("Riga di comando: pulizia rapida");
		using (CancellationTokenSource cancellationTokenSource = new CancellationTokenSource())
		{
			QuickClean.Result result = QuickClean.CleanUserTemp(cancellationTokenSource.Token, null);
			W($"Temp dell'utente: {result.Files} file eliminati ({DiskSpace.Fmt(result.Bytes)}), {result.Skipped} saltati.");
			int num = QuickClean.EmptyRecycleBin();
			W((num == 0) ? "Cestino svuotato." : $"Cestino già vuoto o non svuotabile (0x{num:X8}).");
			foreach (BrowserCleaner.Browser item in BrowserCleaner.All().Where(BrowserCleaner.IsInstalled))
			{
				if (BrowserCleaner.IsRunning(item))
				{
					W(item.Name + ": aperto, saltato.");
					continue;
				}
				QuickClean.Result result2 = BrowserCleaner.Clean(item, history: false, cache: true, cookies: false, cancellationTokenSource.Token);
				W($"{item.Name}: cache, {result2.Files} file ({DiskSpace.Fmt(result2.Bytes)}).");
			}
		}
		return 0;
	}

	private static List<string> Script(string name, string args)
	{
		var (num, list) = new ProcessRunner().CaptureScriptAsync(name, args).GetAwaiter().GetResult();
		if (num != 0)
		{
			list.Add($"(lo script ha restituito il codice {num})");
		}
		return list;
	}

	private static int ReportCmd(string folder)
	{
		if (!Directory.Exists(folder))
		{
			return Bad("cartella inesistente: " + folder);
		}
		W("Raccolta delle informazioni di sistema...");
		List<string> values = Script("ReportSistema.ps1", "");
		string text = Path.Combine(folder, string.Format("{0}_Report_{1}_{2:yyyyMMdd_HHmmss}.txt", "PCXX1", Environment.MachineName, DateTime.Now));
		File.WriteAllText(text, string.Join(Environment.NewLine, values) + Environment.NewLine + Environment.NewLine + "iSINAPSi · powered by Manuele overnext" + Environment.NewLine, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
		GeneratedFiles.Register(text);
		W("Report salvato: " + text);
		return 0;
	}

	private static int InventoryCmd(Opts o)
	{
		W("Inventario del PC (sola lettura)...");
		var (inventory, num, text) = Inventory.CollectAsync(new ProcessRunner(), drivers: true, o.Has("--mostra-chiave"), null).GetAwaiter().GetResult();
		if (inventory.Hardware.Count == 0)
		{
			W($"Inventario non disponibile (codice {num}).");
			return 1;
		}
		foreach (string item in o.Has("--completo") ? inventory.FullText() : inventory.SummaryLines())
		{
			W(item);
		}
		if (o.Has("--mostra-chiave"))
		{
			try
			{
				Console.WriteLine((text == null) ? "Chiave OEM completa: non presente." : ("Chiave OEM completa (solo a schermo, non registrata): " + text));
			}
			catch
			{
			}
			FileLog.Write("Riga di comando: chiave OEM mostrata a schermo su richiesta (non registrata).");
		}
		WriteJson(o, inventory.ToJson());
		return 0;
	}

	private static int AuditCmd(Opts o)
	{
		W("Audit di sicurezza (sola lettura)...");
		var (list, num) = SecurityAudit.RunAsync(new ProcessRunner(), null).GetAwaiter().GetResult();
		if (list.Count == 0)
		{
			W($"Nessun controllo eseguito (codice {num}).");
			return 1;
		}
		foreach (SecurityAudit.Item item in list)
		{
			W($"[{SecurityAudit.Label(item.State),-7}] {item.Id,-16} {item.Area}: {item.Value}" + ((item.Fix.Length > 0) ? ("  (correzione: " + item.Fix + ")") : ""));
		}
		W("Riepilogo: " + SecurityAudit.Summary(list));
		WriteJson(o, new Dictionary<string, object>
		{
			["formato"] = "isinapsi-pcxx1-audit/1",
			["pc"] = Environment.MachineName,
			["data"] = DateTime.Now,
			["controlli"] = SecurityAudit.ToJson(list)
		});
		if (SecurityAudit.Worst(list) != SecurityAudit.State.CRITICO)
		{
			return 0;
		}
		return 4;
	}

	private static int HtmlReportCmd(Opts o)
	{
		string text = ((o.Positional.Count > 0) ? o.Positional[0] : AppPaths.ReportDir);
		if (!Directory.Exists(text))
		{
			return Bad("cartella inesistente: " + text);
		}
		Settings settings = Settings.Load();
		ProcessRunner processRunner = new ProcessRunner();
		W("Raccolta di inventario, salute dei dischi e audit (sola lettura)...");
		Inventory item = Inventory.CollectAsync(processRunner, drivers: false, showKey: false, null).GetAwaiter().GetResult()
			.inv;
		List<string> item2 = processRunner.CaptureScriptAsync("SaluteDischi.ps1", "").GetAwaiter().GetResult()
			.lines;
		List<SecurityAudit.Item> item3 = SecurityAudit.RunAsync(processRunner, null).GetAwaiter().GetResult()
			.items;
		ClientReport.Data data = new ClientReport.Data
		{
			Title = "Report di controllo",
			Client = Settings.Clean(o.Val("--cliente") ?? settings.Cliente, 120),
			Technician = settings.Tecnico,
			HidePcName = (o.Has("--oscura-pc") || settings.OscuraNomePC),
			Inventory = ((item.Hardware.Count > 0) ? item : null),
			Audit = ((item3.Count > 0) ? item3 : null)
		};
		data.Smart.AddRange(ClientReport.SmartFrom(DiskHealth.Interpret(item2)));
		string text2 = ClientReport.Save(data, text);
		InterventionLog.Append(data.Client, new Dictionary<string, object>
		{
			["data"] = DateTime.Now,
			["pc"] = (data.HidePcName ? "(oscurato)" : Environment.MachineName),
			["tecnico"] = settings.Tecnico,
			["profilo"] = "",
			["esito"] = "controllo",
			["report"] = text2
		});
		W("Report per il cliente: " + text2);
		return 0;
	}

	private static int BookmarksCmd(Opts o)
	{
		string text = ((o.Positional.Count > 0) ? o.Positional[0] : AppPaths.ReportDir);
		if (!Directory.Exists(text))
		{
			return Bad("cartella inesistente: " + text);
		}
		string text2 = null;
		if (o.Has("--zip"))
		{
			text2 = Environment.GetEnvironmentVariable("PCXX1_ZIP_PASSWORD") ?? "";
			string text3 = AesZip.CheckPassword(text2, text2);
			if (text3 != null)
			{
				return Bad("--zip richiede la variabile d'ambiente PCXX1_ZIP_PASSWORD: " + text3);
			}
		}
		W("Esportazione dei soli preferiti dei browser dell'utente " + Environment.UserName + " (password, cookie e cronologia esclusi)" + ((text2 != null) ? " in zip AES-256" : "") + "...");
		(string dir, List<BookmarkExport.Exported> done, List<string> notes) tuple = BookmarkExport.ExportAll(text, text2);
		string item = tuple.dir;
		List<BookmarkExport.Exported> item2 = tuple.done;
		List<string> item3 = tuple.notes;
		text2 = null;
		foreach (BookmarkExport.Exported item4 in item2)
		{
			W($"{item4.Browser} ({item4.Profile}): {item4.Count} preferiti -> {item4.File}");
		}
		foreach (string item5 in item3)
		{
			W(item5);
		}
		W((item2.Count == 0) ? "Nessun preferito trovato." : ("Cartella: " + item));
		return 0;
	}

	private static int SmartCmd()
	{
		List<string> lines = Script("SaluteDischi.ps1", "");
		DiskHealth.Level level = DiskHealth.Level.Info;
		foreach (var (s, level2) in DiskHealth.Interpret(lines))
		{
			W(s);
			if (level2 > level)
			{
				level = level2;
			}
		}
		return (level >= DiskHealth.Level.Warn) ? 1 : 0;
	}

	private static int DiagCmd(string zip)
	{
		if (!zip.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
		{
			return Bad("il file deve avere estensione .zip");
		}
		string fullPath = Path.GetFullPath(zip);
		if (!Directory.Exists(Path.GetDirectoryName(fullPath)))
		{
			return Bad("cartella inesistente: " + Path.GetDirectoryName(fullPath));
		}
		DiagBundle.CreateAsync(fullPath, new ProcessRunner(), delegate(string s)
		{
			W("... " + s);
		}).GetAwaiter().GetResult();
		W("Pacchetto creato: " + fullPath + " (" + DiskSpace.Fmt(new FileInfo(fullPath).Length) + ")");
		W("Contiene dati che identificano il PC: condividerlo solo con chi assiste.");
		return 0;
	}

	private static int StartupCmd()
	{
		foreach (StartupEntry item in StartupManager.ListRegistryAndFolders())
		{
			W((item.Enabled ? "attivo      " : "DISATTIVATO ") + " " + item.Location + " | " + item.Name + " | " + item.Command);
		}
		foreach (string item2 in Script("ElencoAvvioAttivita.ps1", ""))
		{
			StartupEntry startupEntry = StartupManager.ParseTaskLine(item2);
			W((startupEntry == null) ? item2 : ((startupEntry.Enabled ? "attivo      " : "DISATTIVATO ") + " " + startupEntry.Location + " | " + startupEntry.Command));
		}
		return 0;
	}

	private static Profile? LoadProfile(string spec, out int code)
	{
		code = 0;
		try
		{
			List<string> warnings;
			Profile result = Profile.Load(spec, out warnings);
			foreach (string item in warnings)
			{
				W("Avviso profilo: " + item);
			}
			return result;
		}
		catch (ProfileException ex)
		{
			W("Profilo non valido: " + ex.Message);
			code = 6;
			return null;
		}
	}

	private static int ProfileCmd(Opts o)
	{
		string text = o.Val("--profilo") ?? ((o.Positional.Count > 0) ? o.Positional[0] : null);
		if (text == null)
		{
			return Bad("uso: --profilo <file.json | nome-ricetta>");
		}
		int code;
		Profile profile = LoadProfile(text, out code);
		if (profile == null)
		{
			return code;
		}
		Settings settings = Settings.Load();
		string text2 = o.Val("--report-cartella") ?? AppPaths.ReportDir;
		if (!Directory.Exists(text2))
		{
			return Bad("cartella dei report inesistente: " + text2);
		}
		FileLog.Write("Riga di comando: profilo " + profile.Nome + " (" + profile.Source + ")" + (o.Has("--prova") ? " prova a vuoto" : "") + (o.Has("--si") ? " confermato con --si" : ""));
		RunContext runContext = new RunContext
		{
			DryRun = o.Has("--prova"),
			Confirmed = o.Has("--si"),
			Client = Settings.Clean(o.Val("--cliente") ?? settings.Cliente, 120),
			Technician = settings.Tecnico,
			ReportDir = text2,
			Log = delegate(string t, LogKind k)
			{
				W((k == LogKind.Header) ? ("--- " + t) : t);
				FileLog.Write(t);
			}
		};
		runContext.Raw = delegate(string l)
		{
			if (!l.StartsWith("##PROGRESS|", StringComparison.Ordinal) && l.Trim().Length > 0)
			{
				W("    " + l);
			}
		};
		RunResult result = Engine.RunAsync(profile, runContext).GetAwaiter().GetResult();
		Output.Write(profile, result, settings, text2, o.Val("--output"), o.Has("--oscura-pc") || settings.OscuraNomePC, delegate(string t, LogKind k)
		{
			W(t);
		});
		if (o.Has("--json"))
		{
			Machine(Json.Serialize(result.ToJson()));
		}
		return result.CodiceUscita;
	}

	private static int RecipesCmd()
	{
		string[] recipes = Profile.Recipes;
		foreach (string text in recipes)
		{
			List<string> warnings;
			Profile profile = Profile.Parse(Profile.RecipeText(text), "ricetta:" + text, out warnings);
			W(string.Format("{0,-26} {1}{2}", text, profile.Nome, profile.Modifies ? " [modifica il sistema]" : " [sola lettura]"));
			W(string.Format("{0,-26} {1}", "", profile.Descrizione));
		}
		return 0;
	}

	private static int ExportRecipeCmd(string name, string file)
	{
		string contents = Profile.RecipeText(name);
		File.WriteAllText(Path.GetFullPath(file), contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		W("Ricetta esportata: " + Path.GetFullPath(file));
		return 0;
	}

	private static int ValidateCmd(string file)
	{
		int code;
		Profile profile = LoadProfile(file, out code);
		if (profile == null)
		{
			return code;
		}
		W($"Profilo valido: «{profile.Nome}», {profile.Passi.Count} passi.");
		foreach (Profile.Step item in profile.Passi)
		{
			W(string.Format("  {0,-16} {1,-28} {2}{3}", item.Id, item.Azione, Actions.Get(item.Azione).Modifies ? "MODIFICA" : "lettura", (item.Se != null) ? ("  se: " + string.Join(", ", item.Se.Select<KeyValuePair<string, object>, string>((KeyValuePair<string, object> kv) => kv.Key + "=" + Json.Serialize(kv.Value, indent: false)))) : ""));
		}
		return 0;
	}

	private static int ActionsCmd()
	{
		foreach (ActionDef item in Actions.All)
		{
			W(string.Format("{0,-28} {1} {2}", item.Id, item.Modifies ? "MODIFICA" : "lettura ", item.Description) + ((item.ParamHelp.Length > 0) ? ("  [" + item.ParamHelp + "]") : ""));
		}
		W("Condizioni (\"se\"): " + string.Join(", ", Profile.ConditionKeys));
		W("Correzioni dell'audit: " + string.Join(", ", SecurityAudit.Fixes.Keys));
		return 0;
	}

	private static int AuditFixCmd(Opts o)
	{
		List<string> list = (from x in string.Join(",", o.Positional).Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries)
			select x.Trim()).ToList();
		if (list.Count == 0)
		{
			return Bad("indicare una o più correzioni: " + string.Join(", ", SecurityAudit.Fixes.Keys));
		}
		string text = list.FirstOrDefault((string x) => !SecurityAudit.Fixes.ContainsKey(x));
		if (text != null)
		{
			return Bad("correzione sconosciuta: " + text);
		}
		foreach (string item in list)
		{
			W("- " + SecurityAudit.Fixes[item].title + ": " + SecurityAudit.Fixes[item].command);
		}
		if (!o.Has("--si"))
		{
			W("Nessuna modifica: aggiungere --si per confermare.");
			return 3;
		}
		ProcessRunner processRunner = new ProcessRunner();
		string text2 = "iSINAPSi PCXX1 correzioni audit";
		processRunner.RunScriptAsync("PuntoRipristino.ps1", "-Descrizione \"" + text2 + "\"", delegate
		{
		}).GetAwaiter().GetResult();
		int num = 0;
		bool flag = false;
		foreach (string item2 in list)
		{
			FileLog.Write("Riga di comando: correzione audit " + item2);
			switch (processRunner.RunScriptAsync("CorreggiAudit.ps1", "-Correzione " + item2, delegate(string l)
			{
				W("    " + l);
			}).GetAwaiter().GetResult())
			{
			case 3010:
				flag = true;
				break;
			default:
				num++;
				break;
			case 0:
				break;
			}
		}
		if (num <= 0)
		{
			if (!flag)
			{
				return 0;
			}
			return 3010;
		}
		return 1;
	}

	private static int WingetListCmd(Opts o)
	{
		if (!Winget.IsAvailable)
		{
			W("winget non è presente su questo PC.");
			return 1;
		}
		List<Winget.Package> item = Winget.ListUpgradesAsync(new ProcessRunner(), null).GetAwaiter().GetResult()
			.packages;
		foreach (Winget.Package item2 in item)
		{
			W($"{item2.Id,-40} {item2.Version,-16} -> {item2.Available,-16} {item2.Name}");
		}
		W($"{item.Count} programmi aggiornabili.");
		WriteJson(o, ((IEnumerable<Winget.Package>)item).Select((Func<Winget.Package, object>)((Winget.Package p) => new Dictionary<string, object>
		{
			["nome"] = p.Name,
			["id"] = p.Id,
			["versione"] = p.Version,
			["disponibile"] = p.Available,
			["origine"] = p.Source
		})).ToList());
		return 0;
	}

	private static int WingetUpgradeCmd(Opts o)
	{
		List<string> list = (from x in (o.Val("--id") ?? "").Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries)
			select x.Trim()).ToList();
		bool flag = o.Has("--tutti");
		if (list.Count == 0 && !flag)
		{
			return Bad("indicare --id <id>[,<id>] oppure --tutti");
		}
		string text = list.FirstOrDefault((string x) => !Winget.IsValidId(x));
		if (text != null)
		{
			return Bad("ID winget non valido: " + text);
		}
		if (!Winget.IsAvailable)
		{
			W("winget non è presente su questo PC.");
			return 1;
		}
		W(flag ? "Aggiornamento di tutti i programmi con winget." : ("Aggiornamento con winget: " + string.Join(", ", list)));
		if (!o.Has("--si"))
		{
			W("Nessuna modifica: aggiungere --si per confermare.");
			return 3;
		}
		FileLog.Write("Riga di comando: winget upgrade " + (flag ? "--all" : string.Join(",", list)));
		if (Winget.UpgradeAsync(new ProcessRunner(), list, flag, delegate(string l)
		{
			W("    " + l);
		}).GetAwaiter().GetResult() != 0)
		{
			return 4;
		}
		return 0;
	}

	private static int WuListCmd(Opts o)
	{
		(int code, List<string> lines) result = new ProcessRunner().CaptureScriptAsync("ElencoWU.ps1", "").GetAwaiter().GetResult();
		int item = result.code;
		List<string> item2 = result.lines;
		List<object> list = new List<object>();
		foreach (string item3 in item2)
		{
			if (!item3.StartsWith("WU|"))
			{
				W(item3);
				continue;
			}
			string[] array = item3.Split(new char[1] { '|' });
			W("* " + array[1]);
			list.Add(new Dictionary<string, object>
			{
				["titolo"] = array[1],
				["kb"] = ((array.Length > 2) ? array[2] : ""),
				["categoria"] = ((array.Length > 3) ? array[3] : ""),
				["mb"] = ((array.Length > 4) ? array[4] : "")
			});
		}
		WriteJson(o, list);
		return (item != 0) ? 1 : 0;
	}

	private static CredentialStore.Protected? RemoteCred(Opts o, out bool ok)
	{
		ok = true;
		string text = o.Val("--credenziale");
		if (text == null)
		{
			return null;
		}
		CredentialStore.Protected? @protected = CredentialStore.Read(text);
		if (@protected == null)
		{
			W("Credenziale \"" + text + "\" non trovata in Gestione credenziali di Windows (si salva dall'interfaccia, scheda Automazione › Credenziali...).");
			ok = false;
		}
		return @protected;
	}

	private static int RemoteTestCmd(Opts o)
	{
		List<string> invalid;
		List<string> list = Remoting.ParseHosts(o.Val("--host") ?? "", out invalid);
		if (invalid.Count > 0 || list.Count == 0)
		{
			return Bad("indicare --host <pc1,pc2> con nomi o IP validi");
		}
		bool ok;
		CredentialStore.Protected cred = RemoteCred(o, out ok);
		if (!ok)
		{
			return 2;
		}
		W("Remoting (BETA): prova di connessione...");
		List<Remoting.HostResult> result = Remoting.TestAsync(new ProcessRunner(), list, o.Has("--ssl"), cred, delegate
		{
		}).GetAwaiter().GetResult();
		foreach (Remoting.HostResult item in result)
		{
			W(item.Host + ": " + item.Status + " - " + item.Message);
		}
		if (result.Count != list.Count || !result.All((Remoting.HostResult h) => h.Status == "ok"))
		{
			return 4;
		}
		return 0;
	}

	private static int RemoteCmd(Opts o)
	{
		List<string> invalid;
		List<string> list = Remoting.ParseHosts(o.Val("--host") ?? "", out invalid);
		if (invalid.Count > 0 || list.Count == 0)
		{
			return Bad("indicare --host <pc1,pc2> con nomi o IP validi");
		}
		if (list.Count > 50)
		{
			return Bad("massimo 50 PC per esecuzione nella beta");
		}
		string text = o.Val("--profilo") ?? ((o.Positional.Count > 0) ? o.Positional[0] : null);
		if (text == null)
		{
			return Bad("indicare --profilo <file.json | ricetta>");
		}
		int code;
		Profile profile = LoadProfile(text, out code);
		if (profile == null)
		{
			return code;
		}
		bool ok;
		CredentialStore.Protected cred = RemoteCred(o, out ok);
		if (!ok)
		{
			return 2;
		}
		bool flag = o.Has("--prova");
		if (profile.Modifies && !flag && !o.Has("--si"))
		{
			W("Il profilo modifica il sistema dei PC remoti: aggiungere --si per confermare, oppure --prova.");
			return 3;
		}
		W("Remoting (BETA): " + profile.Nome + " su " + string.Join(", ", list));
		FileLog.Write("Riga di comando: remoting " + profile.Nome + " su " + string.Join(",", list) + (flag ? " (prova)" : ""));
		Settings settings = Settings.Load();
		var (list2, text2) = Remoting.RunProfileAsync(new ProcessRunner(), list, profile, o.Has("--ssl"), cred, o.Has("--si"), flag, Settings.Clean(o.Val("--cliente") ?? settings.Cliente, 120), o.Val("--report-cartella") ?? AppPaths.ReportDir, delegate
		{
		}).GetAwaiter().GetResult();
		foreach (Remoting.HostResult item in list2)
		{
			W($"{item.Host}: {item.Status} - codice {item.Code} ({ExitCodes.Describe(item.Code)}) {item.Message}");
		}
		W("Risultati in: " + text2);
		WriteJson(o, Json.Parse(File.Exists(Path.Combine(text2, "riepilogo.json")) ? File.ReadAllText(Path.Combine(text2, "riepilogo.json")) : "{}"));
		if (list2.Count != list.Count || !list2.All((Remoting.HostResult h) => h.Status == "ok" && (h.Code == 0 || h.Code == 3010)))
		{
			if (!list2.Any((Remoting.HostResult h) => h.Status == "ok"))
			{
				return 1;
			}
			return 4;
		}
		return 0;
	}

	private static void SaveLog(string cmd)
	{
		try
		{
			Directory.CreateDirectory(AppPaths.LogDir);
			string text = Path.Combine(AppPaths.LogDir, string.Format("{0}_CLI_{1:yyyyMMdd_HHmmss}.log", "PCXX1", DateTime.Now));
			File.WriteAllText(text, _out.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
			if (!_quiet)
			{
				try
				{
					Console.WriteLine("Uscita salvata anche in: " + text);
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch
		{
		}
	}
}
