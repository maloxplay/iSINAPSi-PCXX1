using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ISinapsiPCXX1;

internal static class Winget
{
	public sealed class Package
	{
		public string Name = "";

		public string Id = "";

		public string Version = "";

		public string Available = "";

		public string Source = "";

		public override string ToString()
		{
			return Name + " (" + Id + ") " + Version + " → " + Available;
		}
	}

	private static readonly Regex IdRegex = new Regex("^[A-Za-z0-9][A-Za-z0-9._+\\-]{0,127}$", RegexOptions.Compiled);

	public static bool IsAvailable => FindExe() != null;

	public static bool IsValidId(string id)
	{
		return IdRegex.IsMatch(id ?? "");
	}

	public static string? FindExe()
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft", "WindowsApps", "winget.exe");
			if (File.Exists(text))
			{
				return text;
			}
			string[] array = (Environment.GetEnvironmentVariable("PATH") ?? "").Split(new char[1] { ';' });
			foreach (string text2 in array)
			{
				if (text2.Trim().Length != 0)
				{
					string text3 = Path.Combine(text2.Trim(), "winget.exe");
					if (File.Exists(text3))
					{
						return text3;
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	public static bool IsNoise(string line)
	{
		string text = line.Trim();
		if (text.Length == 0)
		{
			return false;
		}
		if (text.Length <= 2 && Enumerable.Contains("-\\|/", text[0]))
		{
			return true;
		}
		if (text.IndexOf('█') < 0)
		{
			return text.IndexOf('▒') >= 0;
		}
		return true;
	}

	public static List<Package> ParseUpgradeTable(IEnumerable<string> rawLines)
	{
		List<string> list = (from l in rawLines
			select l.TrimEnd(new char[1] { '\r' }) into l
			where !IsNoise(l)
			select l).ToList();
		List<Package> list2 = new List<Package>();
		for (int i = 1; i < list.Count; i++)
		{
			string text = list[i].Trim();
			if (text.Length < 10 || text.Any((char c) => c != '-'))
			{
				continue;
			}
			string text2 = list[i - 1];
			int num = text2.LastIndexOf('\r');
			if (num >= 0)
			{
				text2 = text2.Substring(num + 1);
			}
			List<int> starts = new List<int>();
			for (int j = 0; j < text2.Length; j++)
			{
				if (text2[j] != ' ' && (j == 0 || text2[j - 1] == ' '))
				{
					starts.Add(j);
				}
			}
			if (starts.Count < 4)
			{
				continue;
			}
			for (int m = i + 1; m < list.Count; m++)
			{
				string row = list[m];
				if (row.Trim().Length == 0 || row.Length <= starts[2])
				{
					break;
				}
				Package package = new Package
				{
					Name = Col(0),
					Id = Col(1),
					Version = Col(2),
					Available = Col(3),
					Source = ((starts.Count > 4) ? Col(4) : "")
				};
				if (IsValidId(package.Id) && package.Available.Length != 0)
				{
					list2.Add(package);
				}
				string Col(int k)
				{
					int num2 = starts[k];
					if (num2 >= row.Length)
					{
						return "";
					}
					int num3 = ((k + 1 < starts.Count) ? Math.Min(starts[k + 1], row.Length) : row.Length);
					return row.Substring(num2, num3 - num2).Trim();
				}
			}
			break;
		}
		return list2;
	}

	public static async Task<(int code, List<Package> packages)> ListUpgradesAsync(ProcessRunner runner, Action<string>? onLine)
	{
		Action<string> onLine2 = onLine;
		string fileName = FindExe() ?? throw new FileNotFoundException("winget non è presente su questo PC (Programma di installazione app di Microsoft).");
		List<string> lines = new List<string>();
		return (code: await runner.RunAsync(fileName, "upgrade --include-unknown --accept-source-agreements --disable-interactivity", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), delegate(string l)
		{
			lock (lines)
			{
				lines.Add(l);
			}
			if (!IsNoise(l))
			{
				onLine2?.Invoke(l);
			}
		}).ConfigureAwait(continueOnCapturedContext: false), packages: ParseUpgradeTable(lines));
	}

	public static async Task<int> UpgradeAsync(ProcessRunner runner, IList<string> ids, bool all, Action<string>? onLine)
	{
		Action<string> onLine2 = onLine;
		string exe = FindExe() ?? throw new FileNotFoundException("winget non è presente su questo PC.");
		int failed = 0;
		if (all)
		{
			onLine2?.Invoke("> winget upgrade --all --silent --accept-package-agreements --accept-source-agreements --disable-interactivity");
			return (await runner.RunAsync(exe, "upgrade --all --silent --accept-package-agreements --accept-source-agreements --disable-interactivity", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), delegate(string l)
			{
				if (!IsNoise(l))
				{
					onLine2?.Invoke(l);
				}
			}).ConfigureAwait(continueOnCapturedContext: false) != 0) ? 1 : 0;
		}
		foreach (string id in ids)
		{
			if (runner.CancelRequested)
			{
				break;
			}
			if (!IsValidId(id))
			{
				onLine2?.Invoke("ID winget non valido, saltato: " + id);
				failed++;
				continue;
			}
			onLine2?.Invoke("> winget upgrade --id " + id + " --exact --silent --accept-package-agreements --accept-source-agreements --disable-interactivity");
			int num = await runner.RunAsync(exe, "upgrade --id " + id + " --exact --silent --accept-package-agreements --accept-source-agreements --disable-interactivity", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), delegate(string l)
			{
				if (!IsNoise(l))
				{
					onLine2?.Invoke(l);
				}
			}).ConfigureAwait(continueOnCapturedContext: false);
			if (num != 0)
			{
				failed++;
				onLine2?.Invoke($"{id}: winget ha restituito il codice 0x{num:X8}.");
			}
		}
		return failed;
	}
}
