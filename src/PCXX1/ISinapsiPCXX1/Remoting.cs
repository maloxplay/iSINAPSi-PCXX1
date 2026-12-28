using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ISinapsiPCXX1.Automation;

namespace ISinapsiPCXX1;

internal static class Remoting
{
	public sealed class HostResult
	{
		public string Host = "";

		public string Status = "";

		public string Message = "";

		public int Code;
	}

	private static readonly Regex HostRegex = new Regex("^[A-Za-z0-9]([A-Za-z0-9\\-\\.]{0,251}[A-Za-z0-9])?$|^\\[?[0-9A-Fa-f:\\.]+\\]?$", RegexOptions.Compiled);

	public static List<string> ParseHosts(string text, out List<string> invalid)
	{
		invalid = new List<string>();
		List<string> list = new List<string>();
		string[] array = (text ?? "").Split(new char[6] { ',', ';', ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].Trim();
			if (!HostRegex.IsMatch(text2) || text2.Length > 253)
			{
				invalid.Add(text2);
			}
			else if (!list.Contains<string>(text2, StringComparer.OrdinalIgnoreCase))
			{
				list.Add(text2);
			}
		}
		return list;
	}

	public static HostResult? ParseHostLine(string l)
	{
		if (!l.StartsWith("HOST|", StringComparison.Ordinal))
		{
			return null;
		}
		string[] array = l.Split(new char[1] { '|' }, 5);
		if (array.Length < 5)
		{
			return null;
		}
		int result;
		return new HostResult
		{
			Host = array[1],
			Status = array[2],
			Code = ((!int.TryParse(array[3], out result)) ? 1 : result),
			Message = array[4]
		};
	}

	private static (string job, string? cred) WriteJob(Dictionary<string, object?> job, CredentialStore.Protected? cred)
	{
		string path = AppPaths.EnsureSecureBinDir();
		string text = Guid.NewGuid().ToString("N").Substring(0, 12);
		string text2 = null;
		if (cred != null)
		{
			text2 = Path.Combine(path, text + "_c.txt");
			using (FileStream fileStream = new FileStream(text2, FileMode.CreateNew, FileAccess.Write, FileShare.None))
			{
				byte[] bytes = Encoding.ASCII.GetBytes(cred.Hex);
				fileStream.Write(bytes, 0, bytes.Length);
			}
			job["utente"] = cred.User;
			job["credFile"] = text2;
		}
		string text3 = Path.Combine(path, text + "_job.json");
		File.WriteAllText(text3, Json.Serialize(job), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		return (job: text3, cred: text2);
	}

	private static void Delete(params string?[] files)
	{
		foreach (string text in files)
		{
			if (text != null)
			{
				try
				{
					File.Delete(text);
				}
				catch
				{
				}
			}
		}
	}

	public static async Task<List<HostResult>> TestAsync(ProcessRunner runner, IList<string> hosts, bool ssl, CredentialStore.Protected? cred, Action<string> onLine)
	{
		Action<string> onLine2 = onLine;
		(string, string) tuple = WriteJob(new Dictionary<string, object>
		{
			["host"] = hosts.ToList(),
			["ssl"] = ssl
		}, cred);
		string job = tuple.Item1;
		string credFile = tuple.Item2;
		List<HostResult> res = new List<HostResult>();
		try
		{
			await runner.RunScriptAsync("TestRemoto.ps1", "-Job \"" + job + "\"", delegate(string l)
			{
				HostResult hostResult = ParseHostLine(l);
				if (hostResult != null)
				{
					lock (res)
					{
						res.Add(hostResult);
					}
				}
				onLine2(l);
			});
		}
		finally
		{
			Delete(job, credFile);
		}
		return res;
	}

	public static async Task<(List<HostResult> results, string outDir)> RunProfileAsync(ProcessRunner runner, IList<string> hosts, Profile profile, bool ssl, CredentialStore.Protected? cred, bool confirmed, bool dryRun, string client, string reportRoot, Action<string> onLine)
	{
		Action<string> onLine2 = onLine;
		string outDir = Path.Combine(reportRoot, "Remoto", DateTime.Now.ToString("yyyyMMdd_HHmmss"));
		Directory.CreateDirectory(outDir);
		string path = AppPaths.EnsureSecureBinDir();
		string profFile = Path.Combine(path, Guid.NewGuid().ToString("N").Substring(0, 12) + "_profilo.json");
		File.WriteAllText(profFile, profile.Text, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		string location = Assembly.GetExecutingAssembly().Location;
		(string, string) tuple = WriteJob(new Dictionary<string, object>
		{
			["host"] = hosts.ToList(),
			["ssl"] = ssl,
			["exe"] = location,
			["profilo"] = profFile,
			["uscita"] = outDir,
			["id"] = Guid.NewGuid().ToString("N").Substring(0, 12),
			["si"] = confirmed && !dryRun,
			["prova"] = dryRun,
			["cliente"] = Settings.Clean(client, 120).Replace("\"", "")
		}, cred);
		string job = tuple.Item1;
		string credFile = tuple.Item2;
		List<HostResult> res = new List<HostResult>();
		try
		{
			await runner.RunScriptAsync("Remoto.ps1", "-Job \"" + job + "\"", delegate(string l)
			{
				HostResult hostResult = ParseHostLine(l);
				if (hostResult != null)
				{
					lock (res)
					{
						res.Add(hostResult);
					}
				}
				onLine2(l);
			});
		}
		finally
		{
			Delete(job, credFile, profFile);
		}
		Dictionary<string, object> value = new Dictionary<string, object>
		{
			["formato"] = "isinapsi-pcxx1-remoto/1",
			["profilo"] = profile.Nome,
			["prova"] = dryRun,
			["data"] = DateTime.Now,
			["cliente"] = client,
			["host"] = ((IEnumerable<HostResult>)res).Select((Func<HostResult, object>)((HostResult h) => new Dictionary<string, object>
			{
				["host"] = h.Host,
				["stato"] = h.Status,
				["codiceUscita"] = h.Code,
				["descrizione"] = ExitCodes.Describe(h.Code),
				["messaggio"] = h.Message
			})).ToList()
		};
		try
		{
			File.WriteAllText(Path.Combine(outDir, "riepilogo.json"), Json.Serialize(value) + "\n", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch
		{
		}
		return (results: res, outDir: outDir);
	}
}
