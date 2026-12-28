using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace ISinapsiPCXX1;

internal static class ClientReport
{
	public sealed class Step
	{
		public string Name = "";

		public string Action = "";

		public string Outcome = "";

		public string Message = "";

		public long DurationMs;

		public bool Modifies;
	}

	public sealed class Removal
	{
		public string App = "";

		public string Version = "";

		public string Publisher = "";

		public string Uninstaller = "";

		public string Quarantine = "";

		public string RestorePoint = "";

		public bool Forced;

		public int PendingReboot;

		public List<(string type, string path, string label, string outcome)> Items = new List<(string, string, string, string)>();
	}

	public sealed class ScheduleEvent
	{
		public DateTime When;

		public string Operation = "";

		public string Task = "";

		public string Detail = "";
	}

	public sealed class FileOperation
	{
		public DateTime When;

		public string Operation = "";

		public string Detail = "";

		public int Files;

		public long Bytes;

		public int Failed;
	}

	public sealed class Data
	{
		public Removal? Removal;

		public List<ScheduleEvent> ScheduleEvents = new List<ScheduleEvent>();

		public List<FileOperation> FileOperations = new List<FileOperation>();

		public string Title = "Report di intervento";

		public string Client = "";

		public string Technician = "";

		public string Company = Personalization.Company;

		public string PcName = Environment.MachineName;

		public bool HidePcName;

		public DateTime Date = DateTime.Now;

		public string ProfileName = "";

		public string Outcome = "";

		public bool DryRun;

		public bool RebootRequired;

		public Inventory? Inventory;

		public List<(string text, int level)> Smart = new List<(string, int)>();

		public List<Step> Steps = new List<Step>();

		public Dictionary<string, long>? SpaceBefore;

		public Dictionary<string, long>? SpaceAfter;

		public List<SecurityAudit.Item>? Audit;

		public List<string> WingetUpdates = new List<string>();

		public List<string> WindowsUpdates = new List<string>();

		public string Notes = "";
	}

	internal static string? Stamp;

	private static string H(string? s)
	{
		return WebUtility.HtmlEncode(s ?? "");
	}

	public static string LogoDataUri()
	{
		try
		{
			byte[] array = null;
			string text = Path.Combine(AppPaths.ExeDir, "assets", "logo.png");
			if (File.Exists(text) && new FileInfo(text).Length < 2000000)
			{
				array = File.ReadAllBytes(text);
			}
			else
			{
				using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("logo.png");
				if (stream != null)
				{
					MemoryStream memoryStream = new MemoryStream();
					stream.CopyTo(memoryStream);
					array = memoryStream.ToArray();
				}
			}
			return (array == null) ? "" : ("data:image/png;base64," + Convert.ToBase64String(array));
		}
		catch
		{
			return "";
		}
	}

	private static string Pill(string label, string cls)
	{
		return "<span class=\"pill " + cls + "\">" + H(label) + "</span>";
	}

	private static string OutcomePill(string outcome)
	{
		return outcome switch
		{
			"ok" => Pill("Completato", "ok"), 
			"avvisi" => Pill("Completato con avvisi", "warn"), 
			"errore" => Pill("Errori", "err"), 
			"prova" => Pill("Prova a vuoto", "info"), 
			"saltato" => Pill("Saltato", "nd"), 
			"annullato" => Pill("Annullato", "warn"), 
			"riavvio" => Pill("Al prossimo riavvio", "warn"), 
			"non rimosso" => Pill("Non rimosso", "err"), 
			"rimosso" => Pill("Rimosso", "ok"), 
			"" => "", 
			_ => Pill(outcome, "info"), 
		};
	}

	private static string StateClass(SecurityAudit.State s)
	{
		return s switch
		{
			SecurityAudit.State.OK => "ok", 
			SecurityAudit.State.AVVISO => "warn", 
			SecurityAudit.State.CRITICO => "err", 
			SecurityAudit.State.INFO => "info", 
			_ => "nd", 
		};
	}

	private static string Dur(long ms)
	{
		if (ms >= 1000)
		{
			if (ms >= 60000)
			{
				return $"{ms / 60000} min {ms / 1000 % 60} s";
			}
			return $"{(double)ms / 1000.0:0.0} s";
		}
		return $"{ms} ms";
	}

	public static string BuildHtml(Data d)
	{
		CultureInfo cultureInfo = CultureInfo.GetCultureInfo("it-IT");
		string s = (d.HidePcName ? "(nome oscurato)" : d.PcName);
		string text = LogoDataUri();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<!doctype html>\n<html lang=\"it\"><head><meta charset=\"utf-8\">\n");
		stringBuilder.Append("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">\n");
		stringBuilder.Append($"<title>{H(d.Title)} - {H(s)} - {d.Date:dd/MM/yyyy}</title>\n");
		stringBuilder.Append("<meta name=\"generator\" content=\"").Append(H("iSINAPSi PCXX1 Pro " + AppPaths.Version)).Append("\">\n");
		stringBuilder.Append("<style>\n@page{size:A4;margin:14mm 12mm 18mm 12mm}\n*{box-sizing:border-box}\nbody{margin:0;font-family:'Segoe UI',Arial,Helvetica,sans-serif;font-size:10.5pt;color:#1f2937;background:#f3f4f6}\n.page{max-width:210mm;margin:0 auto;background:#fff;padding:0 0 10mm 0;box-shadow:0 0 12px rgba(0,0,0,.08)}\nheader{display:flex;align-items:center;gap:16px;background:#6D28D9;color:#fff;padding:16px 22px;border-bottom:5px solid #B0FF00}\nheader img{width:64px;height:64px;border-radius:12px;background:#fff1}\nheader h1{margin:0;font-size:20pt;font-weight:600;letter-spacing:.2px}\nheader .sub{color:#f5f3ff;font-size:10pt;margin-top:2px}\nheader .badge{margin-left:auto;text-align:right;font-size:9.5pt;color:#f5f3ff}\nheader .badge b{display:inline-block;background:#FBBF24;color:#3b0764;border-radius:6px;padding:2px 8px;margin-bottom:4px}\nmain{padding:6px 22px 0 22px}\nh2{font-size:12.5pt;color:#5b21b6;border-bottom:2px solid #ede9fe;padding-bottom:3px;margin:18px 0 8px 0;page-break-after:avoid}\ntable{width:100%;border-collapse:collapse;margin:4px 0 6px 0;page-break-inside:auto}\ntr{page-break-inside:avoid}\nth,td{text-align:left;padding:4px 6px;border-bottom:1px solid #e5e7eb;vertical-align:top}\nth{background:#f5f3ff;color:#4c1d95;font-weight:600;font-size:9.5pt}\ntd.k{width:34%;color:#4b5563}\n.grid{display:grid;grid-template-columns:1fr 1fr;gap:4px 18px}\n.box{border:1px solid #e5e7eb;border-radius:8px;padding:8px 10px}\n.big{font-size:15pt;font-weight:600;color:#111827}\n.muted{color:#5f6368;font-size:9pt}\n.pill{display:inline-block;border-radius:999px;padding:1px 8px;font-size:8.5pt;font-weight:600;white-space:nowrap}\n.ok{background:#dcfce7;color:#166534}.warn{background:#fef3c7;color:#92400e}.err{background:#fee2e2;color:#991b1b}\n.info{background:#e0f2fe;color:#075985}.nd{background:#f3f4f6;color:#4b5563}\nul{margin:4px 0 4px 18px;padding:0}\nfooter{margin:22px 22px 0 22px;padding-top:8px;border-top:3px solid #6D28D9;display:flex;align-items:center;gap:12px;font-size:9pt;color:#4b5563}\nfooter img{width:30px;height:30px;border-radius:6px}\nfooter .stamp{font-family:Consolas,'Courier New',monospace;color:#5b21b6;border:1.5px solid #6D28D9;border-radius:4px;padding:3px 8px;transform:rotate(-2deg)}\nfooter .sig{margin-left:auto;text-align:right}\nfooter .sig b{color:#5b21b6;font-size:11pt;letter-spacing:.6px}\n.firma{margin-top:26px;display:grid;grid-template-columns:1fr 1fr;gap:30px}\n.firma div{border-top:1px solid #9ca3af;padding-top:4px;font-size:9pt;color:#5f6368}\n@media print{body{background:#fff}.page{box-shadow:none;max-width:none}header{-webkit-print-color-adjust:exact;print-color-adjust:exact}\n th,.pill,footer{-webkit-print-color-adjust:exact;print-color-adjust:exact}.noprint{display:none}}\n</style></head><body><div class=\"page\">\n");
		stringBuilder.Append("<header>");
		if (text.Length > 0)
		{
			stringBuilder.Append("<img src=\"" + text + "\" alt=\"iSINAPSi PCXX1\">");
		}
		stringBuilder.Append("<div><h1>" + H(d.Title) + "</h1><div class=\"sub\">" + H("iSINAPSi PCXX1 Pro") + " " + H(AppPaths.Version) + " · " + d.Date.ToString("dddd d MMMM yyyy, HH:mm", cultureInfo) + "</div></div>");
		stringBuilder.Append("<div class=\"badge\"><b>" + H("iSINAPSi") + "</b>" + ((d.Company.Trim().Length > 0) ? ("<br>Azienda: " + H(d.Company.Trim())) : "") + ((d.Client.Length > 0) ? ("<br>Cliente: " + H(d.Client)) : "") + "</div>");
		stringBuilder.Append("</header><main>\n");
		stringBuilder.Append("<p class=\"noprint muted\">Per salvarlo in PDF: Stampa (Ctrl+P) › Salva come PDF.</p>\n");
		stringBuilder.Append("<h2>Riepilogo</h2><div class=\"grid\">");
		stringBuilder.Append("<div class=\"box\"><div class=\"muted\">Computer</div><div class=\"big\">" + H(s) + "</div>");
		if (d.Inventory != null)
		{
			stringBuilder.Append("<div class=\"muted\">" + H(d.Inventory.HardwareValue("Produttore")) + " " + H(d.Inventory.HardwareValue("Modello")) + "</div>");
		}
		stringBuilder.Append("</div>");
		stringBuilder.Append("<div class=\"box\"><div class=\"muted\">Esito</div><div class=\"big\">");
		stringBuilder.Append((d.Outcome.Length > 0) ? OutcomePill(d.Outcome) : Pill("Controllo", "info"));
		if (d.RebootRequired)
		{
			stringBuilder.Append(" ").Append(Pill("Riavvio richiesto", "warn"));
		}
		stringBuilder.Append("</div>");
		if (d.ProfileName.Length > 0)
		{
			stringBuilder.Append("<div class=\"muted\">Profilo: " + H(d.ProfileName) + (d.DryRun ? " (prova a vuoto: nessuna modifica)" : "") + "</div>");
		}
		if (d.Technician.Length > 0)
		{
			stringBuilder.Append("<div class=\"muted\">Tecnico: " + H(d.Technician) + "</div>");
		}
		stringBuilder.Append("</div>");
		if (d.SpaceBefore != null && d.SpaceAfter != null)
		{
			long num = 0L;
			foreach (KeyValuePair<string, long> item3 in d.SpaceAfter)
			{
				if (d.SpaceBefore.TryGetValue(item3.Key, out var value))
				{
					num += Math.Max(0L, item3.Value - value);
				}
			}
			stringBuilder.Append("<div class=\"box\"><div class=\"muted\">Spazio recuperato</div><div class=\"big\">" + H(DiskSpace.Fmt(num)) + "</div></div>");
		}
		if (d.Audit != null && d.Audit.Count > 0)
		{
			SecurityAudit.State state = SecurityAudit.Worst(d.Audit);
			stringBuilder.Append("<div class=\"box\"><div class=\"muted\">Sicurezza</div><div class=\"big\">" + Pill(state switch
			{
				SecurityAudit.State.AVVISO => "Punti da migliorare", 
				SecurityAudit.State.CRITICO => "Criticità da risolvere", 
				_ => "Nessuna criticità", 
			}, StateClass(state)) + "</div><div class=\"muted\">" + H(SecurityAudit.Summary(d.Audit)) + "</div></div>");
		}
		stringBuilder.Append("</div>\n");
		if (d.Steps.Count > 0)
		{
			stringBuilder.Append("<h2>Azioni eseguite</h2><table><tr><th>#</th><th>Attività</th><th>Esito</th><th>Durata</th><th>Note</th></tr>");
			int num2 = 0;
			foreach (Step step in d.Steps)
			{
				stringBuilder.Append(string.Format("<tr><td>{0}</td><td>{1}<div class=\"muted\">{2}{3}</div></td><td>{4}</td><td>{5}</td><td>{6}</td></tr>", ++num2, H(step.Name), H(step.Action), step.Modifies ? " · modifica il sistema" : " · sola lettura", OutcomePill(step.Outcome), H(Dur(step.DurationMs)), H(step.Message)));
			}
			stringBuilder.Append("</table>\n");
		}
		if (d.Removal != null)
		{
			Removal removal = d.Removal;
			stringBuilder.Append("<h2>Disinstallazione" + (removal.Forced ? " con rimozione forzata" : "") + "</h2><table>");
			stringBuilder.Append("<tr><td class=\"k\">Programma</td><td>" + H(removal.App) + " " + H(removal.Version) + ((removal.Publisher != "") ? (" · " + H(removal.Publisher)) : "") + "</td></tr>");
			stringBuilder.Append("<tr><td class=\"k\">Disinstallatore ufficiale</td><td>" + H(removal.Uninstaller) + "</td></tr>");
			stringBuilder.Append("<tr><td class=\"k\">Punto di ripristino</td><td>" + H(removal.RestorePoint) + "</td></tr>");
			if (removal.Quarantine != "")
			{
				stringBuilder.Append("<tr><td class=\"k\">Copia di sicurezza</td><td>" + H(removal.Quarantine) + "<div class=\"muted\">backup .reg delle chiavi e quarantena dei file, ripristinabili da Disinstalla › Ripristina</div></td></tr>");
			}
			if (removal.PendingReboot > 0)
			{
				stringBuilder.Append(string.Format("<tr><td class=\"k\">Da completare</td><td>{0} {1} elementi in uso verranno eliminati al prossimo riavvio</td></tr>", Pill("Riavvio necessario", "warn"), removal.PendingReboot));
			}
			stringBuilder.Append("</table>");
			if (removal.Items.Count > 0)
			{
				stringBuilder.Append("<table><tr><th>#</th><th>Tipo</th><th>Elemento</th><th>Valutazione</th><th>Esito</th></tr>");
				int num3 = 0;
				foreach (var item4 in removal.Items)
				{
					stringBuilder.Append($"<tr><td>{++num3}</td><td>{H(item4.type)}</td><td style=\"word-break:break-all\">{H(item4.path)}</td><td>{H(item4.label)}</td><td>{OutcomePill(item4.outcome)}</td></tr>");
				}
				stringBuilder.Append("</table>");
			}
			stringBuilder.Append("<p class=\"muted\">Operazione registrata da <b>" + H("iSINAPSi") + "</b> · " + H("powered by Manuele overnext") + ".</p>\n");
		}
		if (d.ScheduleEvents.Count > 0)
		{
			stringBuilder.Append("<h2>Attività pianificate</h2><table><tr><th>Data</th><th>Operazione</th><th>Attività</th><th>Dettagli</th></tr>");
			foreach (ScheduleEvent scheduleEvent in d.ScheduleEvents)
			{
				stringBuilder.Append($"<tr><td>{scheduleEvent.When:dd/MM/yyyy HH:mm}</td><td>{H(scheduleEvent.Operation)}</td><td>{H(scheduleEvent.Task)}</td><td>{H(scheduleEvent.Detail)}</td></tr>");
			}
			stringBuilder.Append("</table><p class=\"muted\">Attività nella cartella \\iSINAPSi\\PCXX1\\ dell'Utilità di pianificazione, firmate <b>" + H("iSINAPSi") + "</b> · " + H("powered by Manuele overnext") + "; gestibili da qualsiasi copia di PCXX1 Pro.</p>\n");
		}
		if (d.FileOperations.Count > 0)
		{
			stringBuilder.Append("<h2>Operazioni sui file</h2><table><tr><th>Data</th><th>Operazione</th><th>File</th><th>Dimensione</th><th>Non riusciti</th><th>Dettagli</th></tr>");
			foreach (FileOperation fileOperation in d.FileOperations)
			{
				stringBuilder.Append(string.Format("<tr><td>{0:dd/MM/yyyy HH:mm}</td><td>{1}</td><td>{2}</td><td>{3}</td><td>{4}</td><td>{5}</td></tr>", fileOperation.When, H(fileOperation.Operation), fileOperation.Files, H(DiskSpace.Fmt(fileOperation.Bytes)), (fileOperation.Failed > 0) ? Pill(fileOperation.Failed.ToString(), "warn") : "0", H(fileOperation.Detail)));
			}
			stringBuilder.Append("</table>\n");
		}
		if (d.SpaceBefore != null && d.SpaceAfter != null && d.SpaceBefore.Count > 0)
		{
			stringBuilder.Append("<h2>Spazio libero prima e dopo</h2><table><tr><th>Unità</th><th>Prima</th><th>Dopo</th><th>Differenza</th></tr>");
			foreach (KeyValuePair<string, long> item5 in d.SpaceBefore)
			{
				d.SpaceAfter.TryGetValue(item5.Key, out var value2);
				long num4 = value2 - item5.Value;
				stringBuilder.Append("<tr><td>" + H(item5.Key.TrimEnd(new char[1] { '\\' })) + "</td><td>" + H(DiskSpace.Fmt(item5.Value)) + "</td><td>" + H(DiskSpace.Fmt(value2)) + "</td><td>" + ((num4 >= 0) ? "+" : "−") + H(DiskSpace.Fmt(Math.Abs(num4))) + "</td></tr>");
			}
			stringBuilder.Append("</table>\n");
		}
		if (d.Inventory != null && d.Inventory.Hardware.Count > 0)
		{
			stringBuilder.Append("<h2>Hardware e sistema</h2><table>");
			foreach (KeyValuePair<string, string> item6 in d.Inventory.Hardware)
			{
				string s2 = ((item6.Key == "Nome PC" && d.HidePcName) ? "(oscurato)" : item6.Value);
				stringBuilder.Append("<tr><td class=\"k\">" + H(item6.Key) + "</td><td>" + H(s2) + "</td></tr>");
			}
			stringBuilder.Append("<tr><td class=\"k\">Licenza di Windows</td><td>" + H(d.Inventory.LicenseSummary) + "</td></tr>");
			stringBuilder.Append("<tr><td class=\"k\">Chiave OEM nel firmware</td><td>" + ((!d.Inventory.OemKeyPresent) ? "assente" : ((d.Inventory.OemKeyMasked.Length > 0) ? ("presente (" + H(d.Inventory.OemKeyMasked) + ")") : "presente")) + "</td></tr>");
			stringBuilder.Append($"<tr><td class=\"k\">Software</td><td>{d.Inventory.Programs.Count} programmi installati · {d.Inventory.HotFixes.Count} aggiornamenti · {d.Inventory.Drivers.Count} driver</td></tr>");
			stringBuilder.Append("</table>\n");
		}
		if (d.Smart.Count > 0)
		{
			stringBuilder.Append("<h2>Salute dei dischi (SMART)</h2><ul>");
			foreach (var item7 in d.Smart)
			{
				string item = item7.text;
				int item2 = item7.level;
				string text2 = ((item2 >= 3) ? "err" : (item2 switch
				{
					1 => "ok", 
					2 => "warn", 
					_ => "", 
				}));
				stringBuilder.Append((text2.Length > 0) ? ("<li><span class=\"pill " + text2 + "\">" + ((item2 >= 3) ? "!" : ((item2 == 2) ? "attenzione" : "ok")) + "</span> " + H(item.Trim()) + "</li>") : ("<li>" + H(item.Trim()) + "</li>"));
			}
			stringBuilder.Append("</ul><p class=\"muted\">I valori sono forniti dal disco e dal driver tramite Windows: possono mancare o essere imprecisi. Non sono una diagnosi.</p>\n");
		}
		if (d.Audit != null && d.Audit.Count > 0)
		{
			stringBuilder.Append("<h2>Controllo di sicurezza</h2><table><tr><th>Area</th><th>Stato</th><th>Rilevato</th><th>Raccomandazione</th></tr>");
			foreach (SecurityAudit.Item item8 in d.Audit.OrderByDescending((SecurityAudit.Item x) => x.State))
			{
				stringBuilder.Append("<tr><td>" + H(item8.Area) + "</td><td>" + Pill(SecurityAudit.Label(item8.State), StateClass(item8.State)) + "</td><td>" + H(item8.Value) + "</td><td>" + H(item8.Advice) + "</td></tr>");
			}
			stringBuilder.Append("</table><p class=\"muted\">Controllo in sola lettura delle impostazioni principali: non è una certificazione di sicurezza né di conformità.</p>\n");
		}
		if (d.WindowsUpdates.Count > 0 || d.WingetUpdates.Count > 0)
		{
			stringBuilder.Append("<h2>Aggiornamenti disponibili</h2>");
			if (d.WindowsUpdates.Count > 0)
			{
				stringBuilder.Append($"<p><b>Windows Update</b> ({d.WindowsUpdates.Count})</p><ul>");
				foreach (string item9 in d.WindowsUpdates.Take(40))
				{
					stringBuilder.Append("<li>" + H(item9) + "</li>");
				}
				stringBuilder.Append("</ul>");
			}
			if (d.WingetUpdates.Count > 0)
			{
				stringBuilder.Append($"<p><b>Programmi (winget)</b> ({d.WingetUpdates.Count})</p><ul>");
				foreach (string item10 in d.WingetUpdates.Take(60))
				{
					stringBuilder.Append("<li>" + H(item10) + "</li>");
				}
				stringBuilder.Append("</ul>");
			}
		}
		if (d.Notes.Trim().Length > 0)
		{
			stringBuilder.Append("<h2>Note</h2><p>" + H(d.Notes).Replace("\n", "<br>") + "</p>");
		}
		stringBuilder.Append("<div class=\"firma\"><div>Il tecnico</div><div>Per presa visione (cliente)</div></div>");
		stringBuilder.Append("</main>\n<footer>");
		if (text.Length > 0)
		{
			stringBuilder.Append("<img src=\"" + text + "\" alt=\"\">");
		}
		stringBuilder.Append("<div>" + H("iSINAPSi PCXX1 Pro") + " " + H(AppPaths.Version) + "</div>");
		string text3 = SafeStamp();
		if (text3.Length > 0)
		{
			stringBuilder.Append("<div class=\"stamp\">" + H(text3) + "</div>");
		}
		stringBuilder.Append("<div class=\"sig\">Intervento a cura di<br><b>" + H("iSINAPSi") + "</b> · " + H("powered by Manuele overnext") + "</div>");
		stringBuilder.Append("</footer></div></body></html>\n");
		return stringBuilder.ToString();
	}

	private static string SafeStamp()
	{
		try
		{
			return Stamp ?? TechStamp.Current.Text();
		}
		catch
		{
			return "";
		}
	}

	public static string Save(Data d, string folder)
	{
		Directory.CreateDirectory(folder);
		string arg = (d.HidePcName ? "PC" : InterventionLog.SafeFileName(d.PcName));
		string text = Path.Combine(folder, string.Format("{0}_ReportCliente_{1}_{2:yyyyMMdd_HHmmss}.html", "PCXX1", arg, d.Date));
		File.WriteAllText(text, BuildHtml(d), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		try
		{
			GeneratedFiles.Register(text);
		}
		catch
		{
		}
		return text;
	}

	public static List<string> ToPdfLines(Data d)
	{
		return HtmlToLines(BuildHtml(d));
	}

	internal static List<string> HtmlToLines(string html)
	{
		string? text = WebUtility.HtmlDecode(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(html, "<(head|style|script)\\b.*?</\\1>", "", RegexOptions.IgnoreCase | RegexOptions.Singleline), "<p class=\"noprint[^\"]*\">.*?</p>", "", RegexOptions.IgnoreCase | RegexOptions.Singleline), "<h([12])[^>]*>(.*?)</h\\1>", (Match m) => "\n\n" + m.Groups[2].Value.ToUpper(CultureInfo.GetCultureInfo("it-IT")) + "\n", RegexOptions.IgnoreCase | RegexOptions.Singleline), "<h3[^>]*>(.*?)</h3>", "\n$1\n", RegexOptions.IgnoreCase | RegexOptions.Singleline), "<li[^>]*>", "\n  • ", RegexOptions.IgnoreCase), "</t[dh]>\\s*<t[dh][^>]*>", " | ", RegexOptions.IgnoreCase), "<td class=\"k\"[^>]*>(.*?)</td>\\s*\\|", "$1:", RegexOptions.IgnoreCase | RegexOptions.Singleline), "<(br|/p|/div|/tr|/ul|/ol|/li|/header|/footer|/table|/h\\d)\\b[^>]*>", "\n", RegexOptions.IgnoreCase), "<[^>]+>", ""));
		List<string> list = new List<string>();
		string[] array = text.Split(new char[1] { '\n' });
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = Regex.Replace(array[i], "[ \\t\\r]+", " ").TrimEnd(Array.Empty<char>());
			if (text2.Trim().Length == 0)
			{
				if (list.Count > 0 && list[list.Count - 1] != "")
				{
					list.Add("");
				}
			}
			else
			{
				list.Add(text2.StartsWith(" ", StringComparison.Ordinal) ? text2 : text2.Trim());
			}
		}
		while (list.Count > 0 && list[list.Count - 1] == "")
		{
			list.RemoveAt(list.Count - 1);
		}
		return list;
	}

	public static string SavePdf(Data d, string folder, Image? logo)
	{
		Directory.CreateDirectory(folder);
		string arg = (d.HidePcName ? "PC" : InterventionLog.SafeFileName(d.PcName));
		string text = Path.Combine(folder, string.Format("{0}_ReportCliente_{1}_{2:yyyyMMdd_HHmmss}.pdf", "PCXX1", arg, d.Date));
		PdfReport pdfReport = new PdfReport();
		pdfReport.Title = d.Title + ((d.Client.Trim().Length > 0) ? (" - " + d.Client.Trim()) : "");
		pdfReport.PcName = (d.HidePcName ? null : d.PcName);
		pdfReport.Logo = logo;
		pdfReport.FontSize = 8.5f;
		pdfReport.Info = string.Join(" · ", from p in Personalization.Pairs(d.Company, d.Technician, d.Client)
			select p.Label + ": " + p.Value);
		pdfReport.AddRange(ToPdfLines(d));
		pdfReport.Save(text);
		try
		{
			GeneratedFiles.Register(text);
		}
		catch
		{
		}
		return text;
	}

	public static List<(string, int)> SmartFrom(IEnumerable<(string text, DiskHealth.Level level)> items)
	{
		return items.Select<(string, DiskHealth.Level), (string, int)>(((string text, DiskHealth.Level level) x) => (text: x.text, (x.level == DiskHealth.Level.Err) ? 3 : ((x.level == DiskHealth.Level.Warn) ? 2 : ((x.level == DiskHealth.Level.Ok) ? 1 : 0)))).ToList();
	}
}
