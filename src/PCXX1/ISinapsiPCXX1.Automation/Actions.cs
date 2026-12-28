using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ISinapsiPCXX1.Automation;

internal static class Actions
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public RunContext ctx;

		internal void _003CBuild_003Eb__9(string l)
		{
			if (!l.StartsWith("WU|", StringComparison.Ordinal))
			{
				ctx.Line(l);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_1
	{
		public Profile.Step s;

		public RunContext ctx;

		internal Outcome _003CBuild_003Eb__13()
		{
			string text = Json.Str(s.Parametri, "cartella");
			if (string.IsNullOrWhiteSpace(text))
			{
				text = ((ctx.ReportDir.Length > 0) ? ctx.ReportDir : AppPaths.ReportDir);
			}
			var (arg, list, list2) = BookmarkExport.ExportAll(Environment.ExpandEnvironmentVariables(text));
			foreach (BookmarkExport.Exported item in list)
			{
				ctx.Line($"{item.Browser} ({item.Profile}): {item.Count} preferiti -> {item.File}");
			}
			foreach (string item2 in list2)
			{
				ctx.Line(item2);
			}
			return Outcome.Success((list.Count == 0) ? ("nessun preferito trovato per l'utente " + Environment.UserName) : $"{list.Sum((BookmarkExport.Exported d) => d.Count)} preferiti da {list.Count} profili in {arg} (password escluse)");
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_2
	{
		public RunContext ctx;

		internal Outcome _003CBuild_003Eb__28()
		{
			QuickClean.Result result = QuickClean.CleanUserTemp(ctx.Token, null);
			ctx.Line($"Temp dell'utente: {result.Files} file eliminati ({DiskSpace.Fmt(result.Bytes)}), {result.Skipped} saltati.");
			int num = QuickClean.EmptyRecycleBin();
			ctx.Line((num == 0) ? "Cestino svuotato." : $"Cestino già vuoto o non svuotabile (0x{num:X8}).");
			long num2 = result.Bytes;
			foreach (BrowserCleaner.Browser item in BrowserCleaner.All().Where(BrowserCleaner.IsInstalled))
			{
				ctx.Token.ThrowIfCancellationRequested();
				if (BrowserCleaner.IsRunning(item))
				{
					ctx.Line(item.Name + ": aperto, saltato.");
					continue;
				}
				QuickClean.Result result2 = BrowserCleaner.Clean(item, history: false, cache: true, cookies: false, ctx.Token);
				num2 += result2.Bytes;
				ctx.Line($"{item.Name}: cache, {result2.Files} file ({DiskSpace.Fmt(result2.Bytes)}).");
			}
			return Outcome.Success(DiskSpace.Fmt(num2) + " eliminati (Cestino escluso dal conteggio)");
		}
	}

	[CompilerGenerated]
	private sealed class _003CBuild_003Ed__9 : IEnumerable<ActionDef>, IEnumerable, IEnumerator<ActionDef>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private ActionDef _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		ActionDef IEnumerator<ActionDef>.Current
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
		public _003CBuild_003Ed__9(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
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
				_003C_003E2__current = new ActionDef
				{
					Id = "inventario",
					Category = "Inventario",
					Description = "Inventario del PC (hardware, software, hotfix, driver, licenza)",
					Parameters = new string[1] { "driver" },
					ParamHelp = "driver: true|false (predefinito true)",
					Validate = (Profile.Step s) => BoolParams(s, "driver"),
					Run = async delegate(RunContext ctx, Profile.Step s)
					{
						var (inventory, num6, _) = await Inventory.CollectAsync(ctx.Runner, B(s, "driver", def: true), showKey: false, ctx.Line);
						ctx.Result.Inventario = inventory;
						foreach (string item3 in inventory.SummaryLines())
						{
							ctx.Log("  " + item3, LogKind.Text);
						}
						return (inventory.Hardware.Count == 0) ? Outcome.Fail($"inventario vuoto (codice {num6})") : Outcome.Success($"{inventory.Programs.Count} programmi, {inventory.HotFixes.Count} hotfix, {inventory.Drivers.Count} driver");
					}
				};
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = new ActionDef
				{
					Id = "audit.sicurezza",
					Category = "Sicurezza",
					Description = "Audit di sicurezza in sola lettura",
					Run = async delegate(RunContext ctx, Profile.Step s)
					{
						var (list4, num7) = await SecurityAudit.RunAsync(ctx.Runner, ctx.Line);
						ctx.Result.Audit = list4;
						foreach (SecurityAudit.Item item4 in list4)
						{
							ctx.Log("  [" + SecurityAudit.Label(item4.State) + "] " + item4.Area + ": " + item4.Value + ((item4.Fix.Length > 0) ? ("  (correzione proposta: " + item4.Fix + ")") : ""), (item4.State == SecurityAudit.State.CRITICO) ? LogKind.Err : ((item4.State == SecurityAudit.State.AVVISO) ? LogKind.Warn : ((item4.State != 0) ? LogKind.Dim : LogKind.Ok)));
						}
						return (list4.Count == 0) ? Outcome.Fail($"nessun controllo eseguito (codice {num7})") : Outcome.Success(SecurityAudit.Summary(list4));
					}
				};
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				_003C_003E2__current = new ActionDef
				{
					Id = "dischi.smart",
					Category = "Dischi",
					Description = "Salute dei dischi (SMART)",
					Run = async delegate(RunContext ctx, Profile.Step s)
					{
						List<(string, DiskHealth.Level)> list3 = DiskHealth.Interpret((await ctx.Runner.CaptureScriptAsync("SaluteDischi.ps1", "")).Item2);
						foreach (var (text4, level) in list3)
						{
							ctx.Log("  " + text4.Trim(), level switch
							{
								DiskHealth.Level.Ok => LogKind.Ok, 
								DiskHealth.Level.Warn => LogKind.Warn, 
								DiskHealth.Level.Err => LogKind.Err, 
								_ => LogKind.Dim, 
							});
						}
						ctx.Result.Smart.AddRange(ClientReport.SmartFrom(list3));
						int num5 = list3.Count<(string, DiskHealth.Level)>(((string text, DiskHealth.Level level) i) => i.level >= DiskHealth.Level.Warn);
						return (num5 > 0) ? Outcome.Success($"{num5} segnalazioni da verificare") : Outcome.Success("nessuna segnalazione");
					}
				};
				_003C_003E1__state = 3;
				return true;
			case 3:
			{
				_003C_003E1__state = -1;
				_003C_003E2__current = new ActionDef
				{
					Id = "eventi.errori",
					Category = "Diagnostica",
					Description = "Eventi critici ed errori recenti (System, Application)",
					Parameters = new string[1] { "giorni" },
					ParamHelp = "giorni: 1-90 (predefinito 7)",
					Validate = (Profile.Step s) => (!s.Parametri.TryGetValue("giorni", out object value) || value == null || (value is double num3 && num3 >= 1.0 && num3 <= 90.0)) ? null : "\"giorni\" deve essere un numero da 1 a 90",
					Run = async delegate(RunContext ctx, Profile.Step s)
					{
						int g = (int)Json.Num(s.Parametri, "giorni").GetValueOrDefault(7.0);
						(int, List<string>) obj = await ctx.Runner.CaptureScriptAsync("EventiErrore.ps1", $"-Giorni {g} -Max 150", ctx.Line);
						int item2 = obj.Item1;
						int num2 = obj.Item2.Count((string l) => l.Contains(" | ID "));
						return (item2 == 0) ? Outcome.Success($"{num2} eventi negli ultimi {g} giorni") : Outcome.Fail($"codice {item2}");
					}
				};
				_003C_003E1__state = 4;
				return true;
			}
			case 4:
				_003C_003E1__state = -1;
				_003C_003E2__current = new ActionDef
				{
					Id = "wu.elenco",
					Category = "Aggiornamenti",
					Description = "Aggiornamenti di Windows disponibili (sola lettura)",
					Run = async delegate(RunContext ctx, Profile.Step s)
					{
						_003C_003Ec__DisplayClass9_0 CS_0024_003C_003E8__locals0 = new _003C_003Ec__DisplayClass9_0
						{
							ctx = ctx
						};
						(int, List<string>) obj2 = await CS_0024_003C_003E8__locals0.ctx.Runner.CaptureScriptAsync("ElencoWU.ps1", "", delegate(string l)
						{
							if (!l.StartsWith("WU|", StringComparison.Ordinal))
							{
								CS_0024_003C_003E8__locals0.ctx.Line(l);
							}
						});
						var (num4, _) = obj2;
						foreach (string item5 in obj2.Item2.Where((string x) => x.StartsWith("WU|", StringComparison.Ordinal)))
						{
							string[] array = item5.Split(new char[1] { '|' });
							string text3 = ((array.Length > 2 && array[2].Length > 0 && !array[1].Contains(array[2])) ? (array[1] + " (" + array[2] + ")") : ((array.Length > 1) ? array[1] : item5));
							CS_0024_003C_003E8__locals0.ctx.Result.WindowsUpdate.Add(text3);
							CS_0024_003C_003E8__locals0.ctx.Log("  " + text3, LogKind.Text);
						}
						return (num4 == 0) ? Outcome.Success($"{CS_0024_003C_003E8__locals0.ctx.Result.WindowsUpdate.Count} aggiornamenti disponibili") : Outcome.Fail("ricerca degli aggiornamenti non riuscita");
					}
				};
				_003C_003E1__state = 5;
				return true;
			case 5:
				_003C_003E1__state = -1;
				_003C_003E2__current = new ActionDef
				{
					Id = "winget.elenco",
					Category = "Aggiornamenti",
					Description = "Programmi da aggiornare con winget (sola lettura)",
					Run = async delegate(RunContext ctx, Profile.Step s)
					{
						if (!Winget.IsAvailable)
						{
							return Outcome.Fail("winget non è presente su questo PC");
						}
						List<Winget.Package> item = (await Winget.ListUpgradesAsync(ctx.Runner, ctx.Line)).Item2;
						ctx.Result.Winget.Clear();
						ctx.Result.Winget.AddRange(item);
						return Outcome.Success($"{item.Count} programmi da aggiornare");
					}
				};
				_003C_003E1__state = 6;
				return true;
			case 6:
				_003C_003E1__state = -1;
				_003C_003E2__current = new ActionDef
				{
					Id = "browser.preferiti",
					Category = "Migrazione",
					Description = "Esporta i SOLI preferiti dei browser (senza password) in HTML",
					Parameters = new string[1] { "cartella" },
					ParamHelp = "cartella: percorso (predefinita: cartella dei report)",
					Run = (RunContext ctx, Profile.Step s) => Task.Run((Func<Outcome>)new _003C_003Ec__DisplayClass9_1
					{
						s = s,
						ctx = ctx
					}._003CBuild_003Eb__13)
				};
				_003C_003E1__state = 7;
				return true;
			case 7:
				_003C_003E1__state = -1;
				_003C_003E2__current = new ActionDef
				{
					Id = "riparazione.dism.verifica",
					Category = "Riparazione",
					Description = "DISM CheckHealth (sola lettura)",
					Run = async (RunContext ctx, Profile.Step s) => FromCode(await Proc(ctx, ProcessRunner.Sys32("Dism.exe"), "/Online /Cleanup-Image /CheckHealth", ProcessRunner.Oem), "immagine verificata", "DISM CheckHealth")
				};
				_003C_003E1__state = 8;
				return true;
			case 8:
				_003C_003E1__state = -1;
				_003C_003E2__current = new ActionDef
				{
					Id = "audit.correggi",
					Category = "Sicurezza",
					Modifies = true,
					Description = "Applica correzioni dell'audit (elenco chiuso)",
					Parameters = new string[1] { "correzioni" },
					ParamHelp = "correzioni: [" + string.Join(", ", SecurityAudit.Fixes.Keys.Select((string k) => "\"" + k + "\"")) + "]",
					Validate = delegate(Profile.Step s)
					{
						List<string> list = Json.StrList(s.Parametri, "correzioni");
						if (list.Count == 0)
						{
							return "indicare \"correzioni\": [ ... ]";
						}
						string text = list.FirstOrDefault((string x) => !SecurityAudit.Fixes.ContainsKey(x));
						return (text != null) ? ("correzione sconosciuta \"" + text + "\" (ammesse: " + string.Join(", ", SecurityAudit.Fixes.Keys) + ")") : null;
					},
					Preview = (Profile.Step s) => string.Join("; ", from x in Json.StrList(s.Parametri, "correzioni")
						select SecurityAudit.Fixes[x].command),
					Run = async delegate(RunContext ctx, Profile.Step s)
					{
						List<string> failed = new List<string>();
						bool reboot = false;
						foreach (string fx in Json.StrList(s.Parametri, "correzioni"))
						{
							ctx.Log("Correzione: " + SecurityAudit.Fixes[fx].title, LogKind.Text);
							switch (await Script(ctx, "CorreggiAudit.ps1", "-Correzione " + fx))
							{
							case 3010:
								reboot = true;
								break;
							default:
								failed.Add(fx);
								break;
							case 0:
								break;
							}
						}
						return new Outcome
						{
							Ok = (failed.Count == 0),
							Reboot = reboot,
							Message = ((failed.Count == 0) ? "correzioni applicate" : ("non riuscite: " + string.Join(", ", failed)))
						};
					}
				};
				_003C_003E1__state = 9;
				return true;
			case 9:
				_003C_003E1__state = -1;
				_003C_003E2__current = new ActionDef
				{
					Id = "winget.aggiorna",
					Category = "Aggiornamenti",
					Modifies = true,
					Description = "Aggiorna programmi con winget",
					Parameters = new string[2] { "id", "tutti" },
					ParamHelp = "id: [\"Mozilla.Firefox\", ...] oppure tutti: true",
					Validate = delegate(Profile.Step s)
					{
						List<string> list2 = Json.StrList(s.Parametri, "id");
						bool valueOrDefault = Json.Bool(s.Parametri, "tutti").GetValueOrDefault();
						if (list2.Count == 0 && !valueOrDefault)
						{
							return "indicare \"id\": [ ... ] oppure \"tutti\": true";
						}
						string text2 = list2.FirstOrDefault((string x) => !Winget.IsValidId(x));
						return (text2 != null) ? ("ID winget non valido \"" + text2 + "\"") : BoolParams(s, "tutti");
					},
					Preview = (Profile.Step s) => (!Json.Bool(s.Parametri, "tutti").GetValueOrDefault()) ? ("winget upgrade --id " + string.Join(", ", Json.StrList(s.Parametri, "id")) + " --exact --silent") : "winget upgrade --all --silent",
					Run = async delegate(RunContext ctx, Profile.Step s)
					{
						if (!Winget.IsAvailable)
						{
							return Outcome.Fail("winget non è presente su questo PC");
						}
						int num = await Winget.UpgradeAsync(ctx.Runner, Json.StrList(s.Parametri, "id"), Json.Bool(s.Parametri, "tutti").GetValueOrDefault(), ctx.Line);
						return (num == 0) ? Outcome.Success("aggiornamenti completati") : Outcome.Fail($"{num} aggiornamenti non riusciti");
					}
				};
				_003C_003E1__state = 10;
				return true;
			case 10:
				_003C_003E1__state = -1;
				_003C_003E2__current = new ActionDef
				{
					Id = "pulizia.rapida",
					Category = "Pulizia",
					Modifies = true,
					Destructive = true,
					Description = "Pulizia rapida (Temp utente > 24 h, Cestino, cache dei browser chiusi)",
					Preview = (Profile.Step s) => "elimina i file Temp dell'utente più vecchi di 24 ore, svuota il Cestino, svuota la cache dei browser chiusi",
					Run = (RunContext ctx, Profile.Step s) => Task.Run((Func<Outcome>)new _003C_003Ec__DisplayClass9_2
					{
						ctx = ctx
					}._003CBuild_003Eb__28)
				};
				_003C_003E1__state = 11;
				return true;
			case 11:
				_003C_003E1__state = -1;
				_003C_003E2__current = new ActionDef
				{
					Id = "pulizia.temp",
					Category = "Pulizia",
					Modifies = true,
					Destructive = true,
					Description = "Pulizia dei file temporanei di utente e sistema",
					Parameters = new string[2] { "prefetch", "dism" },
					ParamHelp = "prefetch: true|false, dism: true|false (WinSxS, lenta)",
					Validate = (Profile.Step s) => BoolParams(s, "prefetch", "dism"),
					Preview = (Profile.Step s) => "PuliziaTemp.ps1 (Temp, INetCache, CrashDumps, cache WU, report errori, Cestino" + (B(s, "prefetch", def: false) ? ", Prefetch" : "") + (B(s, "dism", def: false) ? ", DISM StartComponentCleanup" : "") + ")",
					Run = async (RunContext ctx, Profile.Step s) => FromCode(await Script(ctx, "PuliziaTemp.ps1", string.Format("-Prefetch {0} -Dism {1}", B(s, "prefetch", def: false) ? 1 : 0, B(s, "dism", def: false) ? 1 : 0)), "pulizia completata", "PuliziaTemp")
				};
				_003C_003E1__state = 12;
				return true;
			case 12:
				_003C_003E1__state = -1;
				_003C_003E2__current = new ActionDef
				{
					Id = "pulizia.aggiornamenti",
					Category = "Pulizia",
					Modifies = true,
					Destructive = true,
					Description = "Elimina gli aggiornamenti di Windows già scaricati",
					Parameters = new string[1] { "dism" },
					ParamHelp = "dism: true|false (DISM /StartComponentCleanup)",
					Validate = (Profile.Step s) => BoolParams(s, "dism"),
					Preview = (Profile.Step s) => "arresta wuauserv e BITS, svuota SoftwareDistribution\\Download, riavvia i servizi" + (B(s, "dism", def: false) ? ", DISM /StartComponentCleanup" : ""),
					Run = async (RunContext ctx, Profile.Step s) => FromCode(await Script(ctx, "PuliziaWU.ps1", string.Format("-Dism {0}", B(s, "dism", def: false) ? 1 : 0)), "aggiornamenti scaricati eliminati", "PuliziaWU")
				};
				_003C_003E1__state = 13;
				return true;
			case 13:
				_003C_003E1__state = -1;
				_003C_003E2__current = new ActionDef
				{
					Id = "riparazione.dism",
					Category = "Riparazione",
					Modifies = true,
					Description = "DISM RestoreHealth (ripristino dell'immagine di Windows)",
					Preview = (Profile.Step s) => "DISM /Online /Cleanup-Image /RestoreHealth (15-45 minuti, serve Internet o Windows Update)",
					Run = async (RunContext ctx, Profile.Step s) => FromCode(await Proc(ctx, ProcessRunner.Sys32("Dism.exe"), "/Online /Cleanup-Image /RestoreHealth", ProcessRunner.Oem), "immagine ripristinata (dettagli: C:\\Windows\\Logs\\DISM\\dism.log)", "DISM RestoreHealth")
				};
				_003C_003E1__state = 14;
				return true;
			case 14:
				_003C_003E1__state = -1;
				_003C_003E2__current = new ActionDef
				{
					Id = "riparazione.sfc",
					Category = "Riparazione",
					Modifies = true,
					Description = "SFC /scannow (controllo dei file di sistema)",
					Preview = (Profile.Step s) => "sfc /scannow (10-30 minuti, può sostituire file di sistema danneggiati)",
					Run = async (RunContext ctx, Profile.Step s) => FromCode(await Proc(ctx, ProcessRunner.Sys32("sfc.exe"), "/scannow", Encoding.Unicode), "controllo completato (dettagli: C:\\Windows\\Logs\\CBS\\CBS.log)", "SFC")
				};
				_003C_003E1__state = 15;
				return true;
			case 15:
				_003C_003E1__state = -1;
				_003C_003E2__current = new ActionDef
				{
					Id = "rete.flushdns",
					Category = "Rete",
					Modifies = true,
					Description = "Svuota la cache DNS",
					Preview = (Profile.Step s) => "ipconfig /flushdns",
					Run = async (RunContext ctx, Profile.Step s) => FromCode(await Proc(ctx, ProcessRunner.Sys32("ipconfig.exe"), "/flushdns", ProcessRunner.Oem), "cache DNS svuotata", "ipconfig")
				};
				_003C_003E1__state = 16;
				return true;
			case 16:
				_003C_003E1__state = -1;
				_003C_003E2__current = new ActionDef
				{
					Id = "rete.reset",
					Category = "Rete",
					Modifies = true,
					Destructive = true,
					Description = "Reset dello stack di rete (Winsock, TCP/IP, DNS)",
					Preview = (Profile.Step s) => "netsh winsock reset; netsh int ip reset; ipconfig /flushdns (richiede riavvio; release/renew esclusi per non interrompere le sessioni remote)",
					Run = async delegate(RunContext ctx, Profile.Step s)
					{
						string netsh = ProcessRunner.Sys32("netsh.exe");
						int bad = 0;
						if (await Proc(ctx, netsh, "winsock reset", ProcessRunner.Oem) != 0)
						{
							bad++;
						}
						if (await Proc(ctx, netsh, "int ip reset", ProcessRunner.Oem) != 0)
						{
							bad++;
						}
						if (await Proc(ctx, ProcessRunner.Sys32("ipconfig.exe"), "/flushdns", ProcessRunner.Oem) != 0)
						{
							bad++;
						}
						return new Outcome
						{
							Ok = (bad == 0),
							Reboot = true,
							Message = ((bad == 0) ? "stack di rete reimpostato: serve un riavvio" : $"{bad} comandi non riusciti")
						};
					}
				};
				_003C_003E1__state = 17;
				return true;
			case 17:
				_003C_003E1__state = -1;
				_003C_003E2__current = new ActionDef
				{
					Id = "puntoripristino",
					Category = "Sistema",
					Modifies = true,
					Description = "Crea un punto di ripristino",
					Parameters = new string[1] { "descrizione" },
					ParamHelp = "descrizione: testo (massimo 60 caratteri)",
					Preview = (Profile.Step s) => "Checkpoint-Computer",
					Run = async delegate(RunContext ctx, Profile.Step s)
					{
						string text5 = Settings.Clean(Json.Str(s.Parametri, "descrizione") ?? "iSINAPSi PCXX1 profilo", 60).Replace("\"", "");
						return await Script(ctx, "PuntoRipristino.ps1", "-Descrizione \"" + text5 + "\"") switch
						{
							2 => Outcome.Success("esiste già un punto recente"), 
							0 => Outcome.Success("punto di ripristino creato"), 
							_ => Outcome.Fail("punto di ripristino non creato"), 
						};
					}
				};
				_003C_003E1__state = 18;
				return true;
			case 18:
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
		IEnumerator<ActionDef> IEnumerable<ActionDef>.GetEnumerator()
		{
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				return this;
			}
			return new _003CBuild_003Ed__9(0);
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<ActionDef>)this).GetEnumerator();
		}
	}

	private static readonly Dictionary<string, ActionDef> Catalog = Build().ToDictionary<ActionDef, string>((ActionDef a) => a.Id, StringComparer.Ordinal);

	public static IEnumerable<ActionDef> All => Catalog.Values;

	public static ActionDef? Get(string id)
	{
		if (id == null || !Catalog.TryGetValue(id, out ActionDef value))
		{
			return null;
		}
		return value;
	}

	private static bool B(Profile.Step s, string key, bool def)
	{
		return Json.Bool(s.Parametri, key).GetValueOrDefault(def);
	}

	private static string? BoolParams(Profile.Step s, params string[] keys)
	{
		foreach (string text in keys)
		{
			if (s.Parametri.TryGetValue(text, out object value) && value != null && !(value is bool))
			{
				return "il parametro \"" + text + "\" deve essere true o false";
			}
		}
		return null;
	}

	private static async Task<int> Proc(RunContext ctx, string exe, string args, Encoding enc)
	{
		ctx.Log(("> " + Path.GetFileName(exe) + " " + args).TrimEnd(Array.Empty<char>()), LogKind.Cmd);
		return await ctx.Runner.RunAsync(exe, args, enc, ctx.Line);
	}

	private static Task<int> Script(RunContext ctx, string name, string args = "")
	{
		return ctx.Runner.RunScriptAsync(name, args, ctx.Line);
	}

	private static Outcome FromCode(int code, string okMsg, string what)
	{
		if (code != 0)
		{
			return Outcome.Fail($"{what}: codice di uscita {code}");
		}
		return Outcome.Success(okMsg);
	}

	[IteratorStateMachine(typeof(_003CBuild_003Ed__9))]
	private static IEnumerable<ActionDef> Build()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CBuild_003Ed__9(-2);
	}
}
