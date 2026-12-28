using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;

namespace ISinapsiPCXX1;

internal static class Pianificazione
{
	public enum TriggerKind
	{
		Giornaliera,
		Settimanale,
		Mensile,
		UnaVolta,
		AllAvvio,
		AllAccesso
	}

	public sealed class Job
	{
		public string Name = "";

		public bool Enabled = true;

		public TriggerKind Trigger;

		public DateTime Start = DateTime.Today.AddDays(1.0).AddHours(3.0);

		public int WeeksInterval = 1;

		public DayOfWeek[] Days = new DayOfWeek[1] { DayOfWeek.Monday };

		public int DayOfMonth = 1;

		public int DelayMinutes;

		public string Action = "pulizia-rapida";

		public string Profile = "";

		public string Extra = "";

		public string Client = "";

		public string Exe = "";

		public string ReportDir = "";

		public string Account = "S-1-5-18";

		public string Arguments = "";

		public string CreatedBy = "";

		public bool IsSystem
		{
			get
			{
				if (!(Account == "S-1-5-18") && !Account.Equals("SYSTEM", StringComparison.OrdinalIgnoreCase))
				{
					return Account.Equals("NT AUTHORITY\\SYSTEM", StringComparison.OrdinalIgnoreCase);
				}
				return true;
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003CTokens_003Ed__13 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private string s;

		public string _003C_003E3__s;

		private IEnumerator _003C_003E7__wrap1;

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
		public _003CTokens_003Ed__13(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 1)
			{
				try
				{
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			}
			_003C_003E7__wrap1 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			try
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = Regex.Matches(s ?? "", "\"([^\"]*)\"|(\\S+)").GetEnumerator();
					_003C_003E1__state = -3;
					break;
				case 1:
					_003C_003E1__state = -3;
					break;
				}
				if (_003C_003E7__wrap1.MoveNext())
				{
					Match match = (Match)_003C_003E7__wrap1.Current;
					_003C_003E2__current = (match.Groups[1].Success ? match.Groups[1].Value : match.Groups[2].Value);
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003Em__Finally1();
				_003C_003E7__wrap1 = null;
				return false;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap1 is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			_003CTokens_003Ed__13 _003CTokens_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CTokens_003Ed__ = this;
			}
			else
			{
				_003CTokens_003Ed__ = new _003CTokens_003Ed__13(0);
			}
			_003CTokens_003Ed__.s = _003C_003E3__s;
			return _003CTokens_003Ed__;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<string>)this).GetEnumerator();
		}
	}

	public const string Folder = "\\iSINAPSi\\PCXX1";

	public const string Marker = "iSINAPSi-PCXX1-managed";

	public const string Author = "iSINAPSi · powered by Manuele overnext";

	public const string EmergencyScriptName = "Rimuovi-attivita-iSINAPSi.cmd";

	public const string TaskNs = "http://schemas.microsoft.com/windows/2004/02/mit/task";

	public const string SystemSid = "S-1-5-18";

	public static readonly (string id, string label)[] ActionList = new(string, string)[6]
	{
		("profilo", "Profilo di automazione o ricetta"),
		("pulizia-rapida", "Pulizia rapida"),
		("report-html", "Report per il cliente (HTML)"),
		("audit", "Audit di sicurezza (JSON)"),
		("inventario", "Inventario (JSON)"),
		("winget-aggiorna", "Aggiorna tutti i programmi con winget")
	};

	public static readonly string[] AllowedExtraOptions = new string[8] { "--prova", "--json", "--completo", "--oscura-pc", "--cliente", "--id", "--tutti", "--zip" };

	private static readonly string[] DayIt = new string[7] { "dom", "lun", "mar", "mer", "gio", "ven", "sab" };

	public static string StableDir(string programData)
	{
		return programData.TrimEnd(new char[1] { '\\' }) + "\\iSINAPSi\\PCXX1";
	}

	public static string? ValidateName(string name)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			return "il nome è obbligatorio";
		}
		if (name.Length > 60)
		{
			return "massimo 60 caratteri";
		}
		if (!Regex.IsMatch(name, "^[A-Za-z0-9À-ÿ][A-Za-z0-9À-ÿ _\\-.]*$"))
		{
			return "usare solo lettere, cifre, spazi, trattini, punti e trattini bassi";
		}
		if (name.EndsWith(".") || name.EndsWith(" "))
		{
			return "il nome non può finire con punto o spazio";
		}
		return null;
	}

	public static string? ValidateExtra(string extra)
	{
		extra = (extra ?? "").Trim();
		if (extra == "")
		{
			return null;
		}
		if (extra.IndexOfAny(new char[9] { '&', '|', '<', '>', '^', '%', '\r', '\n', '`' }) >= 0)
		{
			return "caratteri non ammessi (& | < > ^ % `)";
		}
		if (extra.Count((char c) => c == '"') % 2 != 0)
		{
			return "virgolette non bilanciate";
		}
		foreach (string item in Tokens(extra))
		{
			if (item.StartsWith("-") && !AllowedExtraOptions.Contains(item.ToLowerInvariant()))
			{
				return "opzione non ammessa: " + item;
			}
		}
		return null;
	}

	[IteratorStateMachine(typeof(_003CTokens_003Ed__13))]
	public static IEnumerable<string> Tokens(string s)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CTokens_003Ed__13(-2)
		{
			_003C_003E3__s = s
		};
	}

	private static string Q(string s)
	{
		return "\"" + (s ?? "").Replace("\"", "") + "\"";
	}

	public static string BuildArguments(Job j)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string reportDir = j.ReportDir;
		string text = Regex.Replace(j.Name, "[^A-Za-z0-9_\\-]", "_");
		switch (j.Action)
		{
		case "profilo":
			stringBuilder.Append("--profilo ").Append(Q(j.Profile)).Append(" --si");
			if (reportDir != "")
			{
				stringBuilder.Append(" --report-cartella ").Append(Q(reportDir)).Append(" --output ")
					.Append(Q(reportDir.TrimEnd(new char[1] { '\\' }) + "\\" + text + "-ultimo.json"));
			}
			break;
		case "pulizia-rapida":
			stringBuilder.Append("--pulizia-rapida --si");
			break;
		case "report-html":
			stringBuilder.Append("--report-html");
			if (reportDir != "")
			{
				stringBuilder.Append(' ').Append(Q(reportDir));
			}
			break;
		case "audit":
			stringBuilder.Append("--audit");
			if (reportDir != "")
			{
				stringBuilder.Append(" --output ").Append(Q(reportDir.TrimEnd(new char[1] { '\\' }) + "\\" + text + "-audit.json"));
			}
			break;
		case "inventario":
			stringBuilder.Append("--inventario");
			if (reportDir != "")
			{
				stringBuilder.Append(" --output ").Append(Q(reportDir.TrimEnd(new char[1] { '\\' }) + "\\" + text + "-inventario.json"));
			}
			break;
		case "winget-aggiorna":
			stringBuilder.Append("--winget-aggiorna --tutti --si");
			break;
		default:
			throw new ArgumentException("azione non ammessa: " + j.Action);
		}
		if (j.Client.Trim() != "" && (j.Action == "profilo" || j.Action == "report-html"))
		{
			stringBuilder.Append(" --cliente ").Append(Q(j.Client.Trim()));
		}
		if (j.Extra.Trim() != "")
		{
			stringBuilder.Append(' ').Append(j.Extra.Trim());
		}
		stringBuilder.Append(" --silenzioso");
		return stringBuilder.ToString();
	}

	public static void ParseArguments(Job j, string args)
	{
		List<string> t = Tokens(args).ToList();
		if (t.Count == 0)
		{
			return;
		}
		string first = t[0].TrimStart(new char[1] { '-' }).ToLowerInvariant();
		if (ActionList.Any(((string id, string label) a) => a.id == first))
		{
			j.Action = first;
		}
		List<string> list = new List<string>();
		int i;
		for (i = 1; i < t.Count; i++)
		{
			string text = t[i].ToLowerInvariant();
			if (j.Action == "profilo" && i == 1 && !text.StartsWith("--"))
			{
				j.Profile = t[i];
				continue;
			}
			if (j.Action == "report-html" && i == 1 && !text.StartsWith("--"))
			{
				j.ReportDir = t[i];
				continue;
			}
			switch (text)
			{
			case "--tutti":
				if (j.Action == "winget-aggiorna")
				{
					continue;
				}
				break;
			case "--report-cartella":
				j.ReportDir = Next() ?? "";
				continue;
			case "--output":
			{
				string text2 = Next() ?? "";
				if (j.ReportDir == "")
				{
					int num = text2.LastIndexOf('\\');
					if (num > 0)
					{
						j.ReportDir = text2.Substring(0, num);
					}
				}
				continue;
			}
			case "--cliente":
				j.Client = Next() ?? "";
				continue;
			case "--si":
			case "--silenzioso":
				continue;
			}
			list.Add(Enumerable.Contains(t[i], ' ') ? Q(t[i]) : t[i]);
		}
		j.Extra = string.Join(" ", list);
		string? Next()
		{
			if (i + 1 >= t.Count)
			{
				return null;
			}
			return t[++i];
		}
	}

	private static string Iso(DateTime d)
	{
		return d.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture);
	}

	public static string Description(Job j)
	{
		return "Attività schedulata da iSINAPSi · powered by Manuele overnext (iSINAPSi-PCXX1-managed). Azione: " + ActionLabel(j.Action) + ((j.Profile != "") ? (" - " + j.Profile) : "") + ". Creata/modificata con PCXX1 " + j.CreatedBy + ". Gestibile da qualsiasi copia di PCXX1 Pro (scheda Attività schedulate) o con lo script Rimuovi-attivita-iSINAPSi.cmd.";
	}

	public static string ActionLabel(string id)
	{
		string id2 = id;
		return ActionList.FirstOrDefault(((string id, string label) a) => a.id == id2).label ?? id2;
	}

	public static string BuildXml(Job j)
	{
		string text = ValidateName(j.Name) ?? ValidateExtra(j.Extra);
		if (text != null)
		{
			throw new ArgumentException(text);
		}
		if (string.IsNullOrWhiteSpace(j.Exe))
		{
			throw new ArgumentException("eseguibile mancante");
		}
		string value = BuildArguments(j);
		XmlWriterSettings settings = new XmlWriterSettings
		{
			Indent = true,
			Encoding = new UnicodeEncoding(bigEndian: false, byteOrderMark: false),
			OmitXmlDeclaration = false
		};
		StringBuilder stringBuilder = new StringBuilder();
		using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, settings))
		{
			xmlWriter.WriteStartElement("Task", "http://schemas.microsoft.com/windows/2004/02/mit/task");
			xmlWriter.WriteAttributeString("version", "1.2");
			xmlWriter.WriteStartElement("RegistrationInfo", "http://schemas.microsoft.com/windows/2004/02/mit/task");
			xmlWriter.WriteElementString("Date", "http://schemas.microsoft.com/windows/2004/02/mit/task", Iso(DateTime.Now));
			xmlWriter.WriteElementString("Author", "http://schemas.microsoft.com/windows/2004/02/mit/task", "iSINAPSi · powered by Manuele overnext");
			xmlWriter.WriteElementString("Description", "http://schemas.microsoft.com/windows/2004/02/mit/task", Description(j));
			xmlWriter.WriteElementString("Source", "http://schemas.microsoft.com/windows/2004/02/mit/task", "iSINAPSi-PCXX1-managed");
			xmlWriter.WriteElementString("URI", "http://schemas.microsoft.com/windows/2004/02/mit/task", "\\iSINAPSi\\PCXX1\\" + j.Name);
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement("Triggers", "http://schemas.microsoft.com/windows/2004/02/mit/task");
			switch (j.Trigger)
			{
			case TriggerKind.AllAvvio:
				xmlWriter.WriteStartElement("BootTrigger", "http://schemas.microsoft.com/windows/2004/02/mit/task");
				xmlWriter.WriteElementString("Enabled", "http://schemas.microsoft.com/windows/2004/02/mit/task", "true");
				if (j.DelayMinutes > 0)
				{
					xmlWriter.WriteElementString("Delay", "http://schemas.microsoft.com/windows/2004/02/mit/task", $"PT{j.DelayMinutes}M");
				}
				xmlWriter.WriteEndElement();
				break;
			case TriggerKind.AllAccesso:
				xmlWriter.WriteStartElement("LogonTrigger", "http://schemas.microsoft.com/windows/2004/02/mit/task");
				xmlWriter.WriteElementString("Enabled", "http://schemas.microsoft.com/windows/2004/02/mit/task", "true");
				if (j.DelayMinutes > 0)
				{
					xmlWriter.WriteElementString("Delay", "http://schemas.microsoft.com/windows/2004/02/mit/task", $"PT{j.DelayMinutes}M");
				}
				xmlWriter.WriteEndElement();
				break;
			case TriggerKind.UnaVolta:
				xmlWriter.WriteStartElement("TimeTrigger", "http://schemas.microsoft.com/windows/2004/02/mit/task");
				xmlWriter.WriteElementString("StartBoundary", "http://schemas.microsoft.com/windows/2004/02/mit/task", Iso(j.Start));
				xmlWriter.WriteElementString("Enabled", "http://schemas.microsoft.com/windows/2004/02/mit/task", "true");
				xmlWriter.WriteEndElement();
				break;
			default:
				xmlWriter.WriteStartElement("CalendarTrigger", "http://schemas.microsoft.com/windows/2004/02/mit/task");
				xmlWriter.WriteElementString("StartBoundary", "http://schemas.microsoft.com/windows/2004/02/mit/task", Iso(j.Start));
				xmlWriter.WriteElementString("Enabled", "http://schemas.microsoft.com/windows/2004/02/mit/task", "true");
				if (j.Trigger == TriggerKind.Giornaliera)
				{
					xmlWriter.WriteStartElement("ScheduleByDay", "http://schemas.microsoft.com/windows/2004/02/mit/task");
					xmlWriter.WriteElementString("DaysInterval", "http://schemas.microsoft.com/windows/2004/02/mit/task", "1");
					xmlWriter.WriteEndElement();
				}
				else if (j.Trigger == TriggerKind.Settimanale)
				{
					if (j.Days.Length == 0)
					{
						throw new ArgumentException("scegliere almeno un giorno della settimana");
					}
					xmlWriter.WriteStartElement("ScheduleByWeek", "http://schemas.microsoft.com/windows/2004/02/mit/task");
					xmlWriter.WriteStartElement("DaysOfWeek", "http://schemas.microsoft.com/windows/2004/02/mit/task");
					foreach (DayOfWeek item in from x in j.Days.Distinct()
						orderby (int)(x + 6) % 7
						select x)
					{
						xmlWriter.WriteElementString(item.ToString(), "http://schemas.microsoft.com/windows/2004/02/mit/task", "");
					}
					xmlWriter.WriteEndElement();
					xmlWriter.WriteElementString("WeeksInterval", "http://schemas.microsoft.com/windows/2004/02/mit/task", Math.Max(1, j.WeeksInterval).ToString(CultureInfo.InvariantCulture));
					xmlWriter.WriteEndElement();
				}
				else
				{
					if (j.DayOfMonth < 1 || j.DayOfMonth > 31)
					{
						throw new ArgumentException("giorno del mese tra 1 e 31");
					}
					xmlWriter.WriteStartElement("ScheduleByMonth", "http://schemas.microsoft.com/windows/2004/02/mit/task");
					xmlWriter.WriteStartElement("DaysOfMonth", "http://schemas.microsoft.com/windows/2004/02/mit/task");
					xmlWriter.WriteElementString("Day", "http://schemas.microsoft.com/windows/2004/02/mit/task", j.DayOfMonth.ToString(CultureInfo.InvariantCulture));
					xmlWriter.WriteEndElement();
					xmlWriter.WriteStartElement("Months", "http://schemas.microsoft.com/windows/2004/02/mit/task");
					foreach (string item2 in CultureInfo.InvariantCulture.DateTimeFormat.MonthNames.Take(12))
					{
						xmlWriter.WriteElementString(item2, "http://schemas.microsoft.com/windows/2004/02/mit/task", "");
					}
					xmlWriter.WriteEndElement();
					xmlWriter.WriteEndElement();
				}
				xmlWriter.WriteEndElement();
				break;
			}
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement("Principals", "http://schemas.microsoft.com/windows/2004/02/mit/task");
			xmlWriter.WriteStartElement("Principal", "http://schemas.microsoft.com/windows/2004/02/mit/task");
			xmlWriter.WriteAttributeString("id", "Author");
			xmlWriter.WriteElementString("UserId", "http://schemas.microsoft.com/windows/2004/02/mit/task", j.IsSystem ? "S-1-5-18" : j.Account);
			xmlWriter.WriteElementString("LogonType", "http://schemas.microsoft.com/windows/2004/02/mit/task", j.IsSystem ? "ServiceAccount" : "Password");
			xmlWriter.WriteElementString("RunLevel", "http://schemas.microsoft.com/windows/2004/02/mit/task", "HighestAvailable");
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement("Settings", "http://schemas.microsoft.com/windows/2004/02/mit/task");
			xmlWriter.WriteElementString("MultipleInstancesPolicy", "http://schemas.microsoft.com/windows/2004/02/mit/task", "IgnoreNew");
			xmlWriter.WriteElementString("DisallowStartIfOnBatteries", "http://schemas.microsoft.com/windows/2004/02/mit/task", "false");
			xmlWriter.WriteElementString("StopIfGoingOnBatteries", "http://schemas.microsoft.com/windows/2004/02/mit/task", "false");
			xmlWriter.WriteElementString("AllowHardTerminate", "http://schemas.microsoft.com/windows/2004/02/mit/task", "true");
			xmlWriter.WriteElementString("StartWhenAvailable", "http://schemas.microsoft.com/windows/2004/02/mit/task", "true");
			xmlWriter.WriteElementString("RunOnlyIfNetworkAvailable", "http://schemas.microsoft.com/windows/2004/02/mit/task", "false");
			xmlWriter.WriteElementString("AllowStartOnDemand", "http://schemas.microsoft.com/windows/2004/02/mit/task", "true");
			xmlWriter.WriteElementString("Enabled", "http://schemas.microsoft.com/windows/2004/02/mit/task", j.Enabled ? "true" : "false");
			xmlWriter.WriteElementString("Hidden", "http://schemas.microsoft.com/windows/2004/02/mit/task", "false");
			xmlWriter.WriteElementString("ExecutionTimeLimit", "http://schemas.microsoft.com/windows/2004/02/mit/task", "PT4H");
			xmlWriter.WriteElementString("Priority", "http://schemas.microsoft.com/windows/2004/02/mit/task", "7");
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement("Actions", "http://schemas.microsoft.com/windows/2004/02/mit/task");
			xmlWriter.WriteAttributeString("Context", "Author");
			xmlWriter.WriteStartElement("Exec", "http://schemas.microsoft.com/windows/2004/02/mit/task");
			xmlWriter.WriteElementString("Command", "http://schemas.microsoft.com/windows/2004/02/mit/task", j.Exe);
			xmlWriter.WriteElementString("Arguments", "http://schemas.microsoft.com/windows/2004/02/mit/task", value);
			string text2 = ((j.Exe.LastIndexOf('\\') > 0) ? j.Exe.Substring(0, j.Exe.LastIndexOf('\\')) : "");
			if (text2 != "")
			{
				xmlWriter.WriteElementString("WorkingDirectory", "http://schemas.microsoft.com/windows/2004/02/mit/task", text2);
			}
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
		}
		return stringBuilder.ToString();
	}

	public static bool IsManaged(string xml)
	{
		try
		{
			(XmlDocument, XmlNamespaceManager) tuple = Load(xml);
			XmlDocument item = tuple.Item1;
			XmlNamespaceManager item2 = tuple.Item2;
			string obj = item.SelectSingleNode("/t:Task/t:RegistrationInfo/t:Source", item2)?.InnerText ?? "";
			string text = item.SelectSingleNode("/t:Task/t:RegistrationInfo/t:Description", item2)?.InnerText ?? "";
			return obj == "iSINAPSi-PCXX1-managed" || text.Contains("iSINAPSi-PCXX1-managed");
		}
		catch
		{
			return false;
		}
	}

	private static (XmlDocument, XmlNamespaceManager) Load(string xml)
	{
		XmlDocument xmlDocument = new XmlDocument
		{
			XmlResolver = null
		};
		using (XmlReader reader = XmlReader.Create(new StringReader(xml), new XmlReaderSettings
		{
			DtdProcessing = DtdProcessing.Prohibit,
			XmlResolver = null
		}))
		{
			xmlDocument.Load(reader);
		}
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
		xmlNamespaceManager.AddNamespace("t", "http://schemas.microsoft.com/windows/2004/02/mit/task");
		return (xmlDocument, xmlNamespaceManager);
	}

	public static Job ParseXml(string name, string xml)
	{
		(XmlDocument, XmlNamespaceManager) tuple = Load(xml);
		XmlDocument doc = tuple.Item1;
		XmlNamespaceManager ns = tuple.Item2;
		Job job = new Job
		{
			Name = name
		};
		job.Enabled = !S("/t:Task/t:Settings/t:Enabled").Equals("false", StringComparison.OrdinalIgnoreCase);
		job.Exe = S("/t:Task/t:Actions/t:Exec/t:Command");
		job.Arguments = S("/t:Task/t:Actions/t:Exec/t:Arguments");
		string text = S("/t:Task/t:Principals/t:Principal/t:UserId");
		job.Account = ((text == "" || text == "S-1-5-18" || text.Equals("SYSTEM", StringComparison.OrdinalIgnoreCase) || text.Equals("NT AUTHORITY\\SYSTEM", StringComparison.OrdinalIgnoreCase)) ? "S-1-5-18" : text);
		Match match = Regex.Match(S("/t:Task/t:RegistrationInfo/t:Description"), "PCXX1 (\\S+?)\\.");
		if (match.Success)
		{
			job.CreatedBy = match.Groups[1].Value;
		}
		XmlNode trg = doc.SelectSingleNode("/t:Task/t:Triggers/*", ns);
		if (trg != null)
		{
			if (DateTime.TryParse(T("t:StartBoundary"), CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out var result))
			{
				job.Start = result;
			}
			Match match2 = Regex.Match(T("t:Delay"), "PT(?:(\\d+)H)?(?:(\\d+)M)?");
			if (match2.Success)
			{
				job.DelayMinutes = (match2.Groups[1].Success ? (int.Parse(match2.Groups[1].Value) * 60) : 0) + (match2.Groups[2].Success ? int.Parse(match2.Groups[2].Value) : 0);
			}
			switch (trg.LocalName)
			{
			case "BootTrigger":
				job.Trigger = TriggerKind.AllAvvio;
				break;
			case "LogonTrigger":
				job.Trigger = TriggerKind.AllAccesso;
				break;
			case "TimeTrigger":
				job.Trigger = TriggerKind.UnaVolta;
				break;
			case "CalendarTrigger":
			{
				XmlNode xmlNode = trg.SelectSingleNode("t:ScheduleByWeek", ns);
				if (xmlNode != null)
				{
					job.Trigger = TriggerKind.Settimanale;
					job.Days = (from XmlNode n in xmlNode.SelectNodes("t:DaysOfWeek/*", ns)
						select (!Enum.TryParse<DayOfWeek>(n.LocalName, out var result2)) ? null : new DayOfWeek?(result2) into d
						where d.HasValue
						select d.Value).ToArray();
					int.TryParse(xmlNode.SelectSingleNode("t:WeeksInterval", ns)?.InnerText ?? "1", out job.WeeksInterval);
				}
				else
				{
					XmlNode xmlNode2 = trg.SelectSingleNode("t:ScheduleByMonth", ns);
					if (xmlNode2 != null)
					{
						job.Trigger = TriggerKind.Mensile;
						int.TryParse(xmlNode2.SelectSingleNode("t:DaysOfMonth/t:Day", ns)?.InnerText ?? "1", out job.DayOfMonth);
					}
					else
					{
						job.Trigger = TriggerKind.Giornaliera;
					}
				}
				break;
			}
			}
		}
		ParseArguments(job, job.Arguments);
		return job;
		string S(string xp)
		{
			return doc.SelectSingleNode(xp, ns)?.InnerText ?? "";
		}
		string T(string rel)
		{
			return trg.SelectSingleNode(rel, ns)?.InnerText ?? "";
		}
	}

	public static string DescribeTrigger(Job j)
	{
		return j.Trigger switch
		{
			TriggerKind.Giornaliera => $"ogni giorno alle {j.Start:HH:mm}", 
			TriggerKind.Settimanale => ((j.WeeksInterval > 1) ? $"ogni {j.WeeksInterval} settimane" : "ogni settimana") + string.Format(" ({0}) alle {1:HH:mm}", string.Join(", ", from d in j.Days
				orderby (int)(d + 6) % 7
				select DayIt[(int)d]), j.Start), 
			TriggerKind.Mensile => $"ogni mese il giorno {j.DayOfMonth} alle {j.Start:HH:mm}", 
			TriggerKind.UnaVolta => $"una volta il {j.Start:dd/MM/yyyy} alle {j.Start:HH:mm}", 
			TriggerKind.AllAvvio => "all'avvio del PC" + ((j.DelayMinutes > 0) ? $" (dopo {j.DelayMinutes} min)" : ""), 
			_ => "all'accesso di un utente" + ((j.DelayMinutes > 0) ? $" (dopo {j.DelayMinutes} min)" : ""), 
		};
	}

	public static string DescribeResult(int code, DateTime lastRun)
	{
		if (lastRun.Year < 2000)
		{
			return "mai eseguita";
		}
		return code switch
		{
			0 => "OK", 
			1 => "errore (1)", 
			2 => "argomenti non validi (2)", 
			3 => "conferma mancante (3)", 
			4 => "completata con avvisi (4)", 
			5 => "servono privilegi di amministratore (5)", 
			6 => "profilo non valido (6)", 
			3010 => "OK, riavvio richiesto (3010)", 
			267009 => "in esecuzione", 
			267011 => "non ancora eseguita", 
			267014 => "interrotta", 
			-2147020576 => "rifiutata dall'operatore o dall'amministratore", 
			-2147024894 => "eseguibile non trovato", 
			740 => "richiede elevazione (740)", 
			_ => "codice 0x" + code.ToString("X"), 
		};
	}

	public static string EmergencyScript(IEnumerable<string> knownNames, string stableDir)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("@echo off");
		stringBuilder.AppendLine("rem iSINAPSi · powered by Manuele overnext - iSINAPSi-PCXX1-managed");
		stringBuilder.AppendLine("rem Rimuove tutte le attivita' pianificate di iSINAPSi PCXX1 (cartella \\iSINAPSi\\PCXX1\\ dell'Utilita' di pianificazione)");
		stringBuilder.AppendLine("rem e la cartella " + stableDir + ". Da eseguire come amministratore, anche senza PCXX1.");
		stringBuilder.AppendLine("setlocal");
		stringBuilder.AppendLine("net session >nul 2>&1");
		stringBuilder.AppendLine("if errorlevel 1 (echo Eseguire questo file come amministratore: clic destro, Esegui come amministratore. & pause & exit /b 5)");
		stringBuilder.AppendLine("echo Rimozione delle attivita' \\iSINAPSi\\PCXX1\\ ...");
		foreach (string item in knownNames.Where((string n) => ValidateName(n) == null).Distinct<string>(StringComparer.OrdinalIgnoreCase))
		{
			stringBuilder.AppendLine("schtasks /delete /tn \"\\iSINAPSi\\PCXX1\\" + item + "\" /f >nul 2>&1");
		}
		stringBuilder.AppendLine("for /f \"usebackq tokens=1 delims=,\" %%T in (`schtasks /query /fo csv /nh 2^>nul ^| find /i \"\\iSINAPSi\\PCXX1\\\"`) do schtasks /delete /tn %%T /f");
		stringBuilder.AppendLine("rem La cartella vuota \\iSINAPSi\\PCXX1 nell'Utilita' di pianificazione puo' restare: e' innocua.");
		stringBuilder.AppendLine("echo Fatto. Rimozione della cartella " + stableDir + " ...");
		stringBuilder.AppendLine("cd /d \"%SystemRoot%\"");
		stringBuilder.AppendLine("rd \"" + stableDir.Substring(0, stableDir.LastIndexOf('\\')) + "\" >nul 2>&1");
		stringBuilder.AppendLine("(goto) 2>nul & rd /s /q \"" + stableDir + "\" & rd \"" + stableDir.Substring(0, stableDir.LastIndexOf('\\')) + "\" >nul 2>&1");
		return stringBuilder.ToString().Replace("\r\n", "\n").Replace("\n", "\r\n");
	}

	public static bool IsOrphan(bool managed, string exe, Func<string, bool> exists)
	{
		if (managed)
		{
			if (!string.IsNullOrWhiteSpace(exe))
			{
				return !exists(Environment.ExpandEnvironmentVariables(exe));
			}
			return true;
		}
		return false;
	}

	public static bool StableDirInUse(string stableDir, IEnumerable<(string exe, string args)> remaining)
	{
		string stableDir2 = stableDir;
		return remaining.Any<(string, string)>(((string exe, string args) r) => RemovalPolicy.IsUnder(r.exe, stableDir2) || (r.args ?? "").IndexOf(stableDir2, StringComparison.OrdinalIgnoreCase) >= 0);
	}
}
