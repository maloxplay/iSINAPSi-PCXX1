using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace ISinapsiPCXX1;

internal static class RemovalPolicy
{
	public enum Outcome
	{
		Riuscito,
		RiavvioRichiesto,
		AnnullatoUtente,
		Fallito,
		Mancante,
		Incompleto
	}

	public sealed class Env
	{
		public string Windows = "C:\\Windows";

		public string ProgramFiles = "C:\\Program Files";

		public string ProgramFilesX86 = "C:\\Program Files (x86)";

		public string ProgramData = "C:\\ProgramData";

		public string Users = "C:\\Users";

		public string CommonFiles = "C:\\Program Files\\Common Files";

		public string CommonFilesX86 = "C:\\Program Files (x86)\\Common Files";

		public string SelfDir = "";
	}

	private static readonly string[] ProfileSystemSubdirs = new string[24]
	{
		"AppData", "AppData\\Roaming", "AppData\\Local", "AppData\\LocalLow", "Desktop", "Documents", "Downloads", "Pictures", "Music", "Videos",
		"AppData\\Local\\Microsoft", "AppData\\Roaming\\Microsoft", "AppData\\Local\\Temp", "AppData\\Local\\Packages", "AppData\\Local\\Programs", "AppData\\Roaming\\Microsoft\\Windows\\Start Menu", "AppData\\Roaming\\Microsoft\\Windows\\Start Menu\\Programs", "AppData\\Roaming\\Microsoft\\Windows\\Start Menu\\Programs\\Startup", "OneDrive", "Favorites",
		"Links", "Saved Games", "Contacts", "Searches"
	};

	private static readonly string[] BannedFragments = new string[25]
	{
		"\\common files\\microsoft shared", "\\windowsapps", "\\microsoft\\windows", "\\windows defender", "\\windows nt", "\\windows kits", "\\reference assemblies", "\\dotnet", "\\microsoft.net", "\\driverstore",
		"\\winsxs", "\\system32", "\\syswow64", "\\microsoft\\edge\\application", "\\packages\\microsoft.", "\\microsoft visual studio\\shared", "\\windows sidebar", "\\windows mail", "\\windows media player", "\\windows photo viewer",
		"\\windows portable devices", "\\windows security", "\\modifiablewindowsapps", "\\isinapsi-pcxx1", "\\isinapsi pcxx1"
	};

	public const string LabelSafe = "sicuro";

	public const string LabelShared = "condiviso o incerto";

	public static Outcome Evaluate(bool exeFound, int? exitCode, bool isMsi, bool uninstallKeyStillPresent)
	{
		if (!exeFound)
		{
			return Outcome.Mancante;
		}
		if (!exitCode.HasValue)
		{
			return Outcome.Fallito;
		}
		int value = exitCode.Value;
		if (isMsi)
		{
			switch (value)
			{
			case 1602:
				return Outcome.AnnullatoUtente;
			case 1641:
			case 3010:
				return Outcome.RiavvioRichiesto;
			case 0:
			case 1605:
				if (!uninstallKeyStillPresent)
				{
					return Outcome.Riuscito;
				}
				return Outcome.Incompleto;
			default:
				return Outcome.Fallito;
			}
		}
		if (!uninstallKeyStillPresent)
		{
			return Outcome.Riuscito;
		}
		if (value != 0)
		{
			return Outcome.Fallito;
		}
		return Outcome.Incompleto;
	}

	public static bool OfferForced(Outcome o)
	{
		if (o != Outcome.Mancante && o != Outcome.Fallito)
		{
			return o == Outcome.Incompleto;
		}
		return true;
	}

	public static string Describe(Outcome o)
	{
		return o switch
		{
			Outcome.Riuscito => "disinstallatore ufficiale completato", 
			Outcome.RiavvioRichiesto => "disinstallatore ufficiale completato, riavvio richiesto", 
			Outcome.AnnullatoUtente => "disinstallatore ufficiale annullato dall'utente", 
			Outcome.Mancante => "disinstallatore ufficiale mancante", 
			Outcome.Incompleto => "disinstallatore ufficiale terminato ma il programma risulta ancora installato", 
			_ => "disinstallatore ufficiale non riuscito", 
		};
	}

	public static string Norm(string p)
	{
		p = (p ?? "").Trim().Trim(new char[1] { '"' }).Replace('/', '\\');
		if (p.StartsWith("\\\\?\\"))
		{
			p = p.Substring(4);
		}
		while (p.Contains("\\\\") && !p.StartsWith("\\\\"))
		{
			p = p.Replace("\\\\", "\\");
		}
		return p.TrimEnd(new char[1] { '\\' });
	}

	public static bool SamePath(string a, string b)
	{
		return string.Equals(Norm(a), Norm(b), StringComparison.OrdinalIgnoreCase);
	}

	public static bool IsUnder(string path, string folder)
	{
		string text = Norm(path);
		string text2 = Norm(folder);
		if (text2.Length == 0)
		{
			return false;
		}
		if (!text.Equals(text2, StringComparison.OrdinalIgnoreCase))
		{
			return text.StartsWith(text2 + "\\", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	public static bool IsBlacklisted(string path, Env env)
	{
		string text = Norm(path);
		if (text.Length <= 3 || !Regex.IsMatch(text, "^([A-Za-z]:\\\\|\\\\\\\\)"))
		{
			return true;
		}
		if (text.StartsWith("\\\\") && text.Count((char ch) => ch == '\\') < 4)
		{
			return true;
		}
		if (IsUnder(text, env.Windows))
		{
			return true;
		}
		string[] array = new string[13]
		{
			env.ProgramFiles,
			env.ProgramFilesX86,
			env.CommonFiles,
			env.CommonFilesX86,
			env.ProgramData,
			env.Users,
			env.ProgramData + "\\Microsoft",
			env.ProgramData + "\\Packages",
			env.ProgramData + "\\Package Cache",
			env.ProgramFiles + "\\WindowsApps",
			env.ProgramData + "\\Microsoft\\Windows\\Start Menu",
			env.ProgramData + "\\Microsoft\\Windows\\Start Menu\\Programs",
			env.ProgramData + "\\Microsoft\\Windows\\Start Menu\\Programs\\Startup"
		};
		foreach (string b2 in array)
		{
			if (SamePath(text, b2))
			{
				return true;
			}
		}
		if (IsUnder(text, env.ProgramData + "\\Microsoft"))
		{
			return true;
		}
		if (env.SelfDir != "" && (IsUnder(text, env.SelfDir) || IsUnder(env.SelfDir, text)))
		{
			return true;
		}
		if (IsUnder(text, env.Users))
		{
			string[] array2 = Norm(text).Substring(Norm(env.Users).Length).TrimStart(new char[1] { '\\' }).Split(new char[1] { '\\' });
			if (array2.Length == 1)
			{
				return true;
			}
			string sub = string.Join("\\", array2.Skip(1));
			if (ProfileSystemSubdirs.Any((string s) => sub.Equals(s, StringComparison.OrdinalIgnoreCase)))
			{
				return true;
			}
			if (array2[0].Equals("Public", StringComparison.OrdinalIgnoreCase) && array2.Length == 2)
			{
				return true;
			}
		}
		string lower = text.ToLowerInvariant() + "\\";
		return BannedFragments.Any((string b) => lower.Contains(b + "\\"));
	}

	public static string? SharedReason(string path, Env env, IDictionary<string, int>? sharedDlls, IEnumerable<(string name, string location)>? otherApps)
	{
		string p = Norm(path);
		if (IsUnder(p, env.CommonFiles) || IsUnder(p, env.CommonFilesX86))
		{
			return "in Common Files: componenti che più programmi possono usare";
		}
		if (Regex.IsMatch(p, "(?i)\\\\(microsoft visual c\\+\\+|vc_?redist|directx|\\.net|java\\\\|jre\\d*|python\\d*\\\\?$|nodejs|webview2|msvc)"))
		{
			return "runtime o componente di sviluppo condiviso";
		}
		if (sharedDlls != null)
		{
			List<KeyValuePair<string, int>> list = sharedDlls.Where<KeyValuePair<string, int>>((KeyValuePair<string, int> kv) => kv.Value > 1 && IsUnder(kv.Key, p)).ToList();
			if (list.Count > 0)
			{
				return $"contiene {list.Count} file condivisi registrati (SharedDLLs, es. {LastPart(list[0].Key)} usato da {list[0].Value} programmi)";
			}
		}
		if (otherApps != null)
		{
			foreach (var (text, text2) in otherApps)
			{
				if (text2 != "" && IsUnder(text2, p) && !SamePath(text2, p))
				{
					return "contiene la cartella di installazione di «" + text + "»";
				}
				if (text2 != "" && SamePath(text2, p))
				{
					return "è la cartella di installazione di «" + text + "»";
				}
			}
		}
		return null;
	}

	private static string LastPart(string p)
	{
		string text = Norm(p);
		int num = text.LastIndexOf('\\');
		if (num < 0)
		{
			return text;
		}
		return text.Substring(num + 1);
	}

	public static void Reclassify(Leftover l, Env env, IDictionary<string, int>? sharedDlls, IEnumerable<(string, string)>? otherApps)
	{
		if (l.Type == Leftover.Kind.Cartella || l.Type == Leftover.Kind.File)
		{
			string text = SharedReason(l.Path, env, sharedDlls, otherApps);
			if (text != null)
			{
				l.Safe = false;
				l.Reason = ((l.Reason == "") ? "" : (l.Reason + "; ")) + text;
			}
		}
	}

	public static string Label(bool safe)
	{
		if (!safe)
		{
			return "condiviso o incerto";
		}
		return "sicuro";
	}

	public static string RuleField(string rule, string field)
	{
		string[] array = (rule ?? "").Split(new char[1] { '|' });
		foreach (string text in array)
		{
			int num = text.IndexOf('=');
			if (num > 0 && text.Substring(0, num).Equals(field, StringComparison.OrdinalIgnoreCase))
			{
				return text.Substring(num + 1);
			}
		}
		return "";
	}

	public static string Expand(string s, Func<string, string>? expand)
	{
		if (expand != null)
		{
			return expand(s);
		}
		return s;
	}

	public static string CommandPath(string cmd)
	{
		cmd = (cmd ?? "").Trim();
		if (cmd.StartsWith("\""))
		{
			int num = cmd.IndexOf('"', 1);
			if (num <= 1)
			{
				return cmd.Trim(new char[1] { '"' });
			}
			return cmd.Substring(1, num - 1);
		}
		Match match = Regex.Match(cmd, "(?i)^(.+?\\.(exe|dll|bat|cmd|com|vbs|ps1))(\\s|,|$)");
		if (match.Success)
		{
			string value = match.Groups[1].Value;
			if (!Regex.Match(value, "(?i)^(?:.*\\\\)?rundll32(\\.exe)?$").Success)
			{
				return value;
			}
			return CommandPath(cmd.Substring(match.Length).Trim().Split(new char[1] { ',' })[0]);
		}
		return cmd.Split(new char[1] { ' ' })[0];
	}

	public static bool CommandInFolder(string cmd, string folder, Func<string, string>? expand = null)
	{
		if (folder != "")
		{
			return IsUnder(CommandPath(Expand(cmd, expand)), folder);
		}
		return false;
	}
}
