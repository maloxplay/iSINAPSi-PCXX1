using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ISinapsiPCXX1;

internal static class SecurityAudit
{
	public enum State
	{
		OK,
		INFO,
		ND,
		AVVISO,
		CRITICO
	}

	public sealed class Item
	{
		public string Id = "";

		public string Area = "";

		public string Value = "";

		public string Advice = "";

		public string Fix = "";

		public State State;
	}

	public static readonly Dictionary<string, (string title, string command, bool reboot)> Fixes = new Dictionary<string, (string, string, bool)>
	{
		["defender.firme"] = ("Aggiorna le firme di Microsoft Defender", "Update-MpSignature", false),
		["defender.temporeale"] = ("Apri Sicurezza di Windows per riattivare la protezione in tempo reale", "windowsdefender://threatsettings (l'interruttore lo attiva l'utente; PCXX1 non modifica le impostazioni di Defender)", false),
		["firewall.attiva"] = ("Attiva Windows Defender Firewall su tutti i profili", "Set-NetFirewallProfile -Profile Domain,Private,Public -Enabled True", false),
		["smb1.disattiva"] = ("Disattiva SMBv1", "Set-SmbServerConfiguration -EnableSMB1Protocol $false -Force; Disable-WindowsOptionalFeature -Online -FeatureName SMB1Protocol -NoRestart", true),
		["rdp.nla"] = ("Attiva l'autenticazione a livello di rete (NLA) per Desktop remoto", "Win32_TSGeneralSetting.SetUserAuthenticationRequired(1)", false),
		["uac.attiva"] = ("Riattiva il Controllo account utente (UAC)", "EnableLUA = 1 in HKLM\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System", true)
	};

	public static List<Item> Parse(IEnumerable<string> lines)
	{
		List<Item> list = new List<Item>();
		foreach (string line in lines)
		{
			if (!line.StartsWith("CHK|", StringComparison.Ordinal))
			{
				continue;
			}
			string[] array = line.TrimEnd(Array.Empty<char>()).Split(new char[1] { '|' });
			if (array.Length >= 7)
			{
				if (!Enum.TryParse<State>(array[3], out var result))
				{
					result = State.ND;
				}
				string fix = (Fixes.ContainsKey(array[6]) ? array[6] : "");
				list.Add(new Item
				{
					Id = array[1],
					Area = array[2],
					State = result,
					Value = array[4],
					Advice = array[5],
					Fix = fix
				});
			}
		}
		return list;
	}

	public static async Task<(List<Item> items, int code)> RunAsync(ProcessRunner runner, Action<string>? onLine)
	{
		Action<string> onLine2 = onLine;
		(int, List<string>) obj = await runner.CaptureScriptAsync("AuditSicurezza.ps1", "", delegate(string l)
		{
			if (!l.StartsWith("CHK|", StringComparison.Ordinal))
			{
				onLine2?.Invoke(l);
			}
		}).ConfigureAwait(continueOnCapturedContext: false);
		var (item, _) = obj;
		return (items: Parse(obj.Item2), code: item);
	}

	public static string Label(State s)
	{
		return s switch
		{
			State.OK => "OK", 
			State.INFO => "INFO", 
			State.AVVISO => "AVVISO", 
			State.CRITICO => "CRITICO", 
			_ => "N/D", 
		};
	}

	public static State Worst(IEnumerable<Item> items)
	{
		return items.Select((Item i) => i.State).DefaultIfEmpty(State.OK).Max();
	}

	public static string Summary(IList<Item> items)
	{
		return $"{items.Count((Item i) => i.State == State.OK)} OK, {items.Count((Item i) => i.State == State.AVVISO)} avvisi, {items.Count((Item i) => i.State == State.CRITICO)} critici, " + $"{items.Count((Item i) => i.State == State.INFO)} informativi, {items.Count((Item i) => i.State == State.ND)} non disponibili";
	}

	public static List<object?> ToJson(IEnumerable<Item> items)
	{
		return items.Select((Func<Item, object>)((Item i) => new Dictionary<string, object>
		{
			["id"] = i.Id,
			["area"] = i.Area,
			["stato"] = Label(i.State),
			["valore"] = i.Value,
			["raccomandazione"] = i.Advice,
			["correzione"] = ((i.Fix.Length > 0) ? i.Fix : null)
		})).ToList();
	}
}
