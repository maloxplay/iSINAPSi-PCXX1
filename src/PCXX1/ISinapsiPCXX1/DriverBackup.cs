using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

namespace ISinapsiPCXX1;

internal static class DriverBackup
{
	internal sealed class Device
	{
		public string Name = "";

		public string Class = "";

		public string Provider = "";

		public string Version = "";

		public string Date = "";

		public string Inf = "";

		public string HardwareId = "";

		public bool Signed;

		public bool Inbox;
	}

	public static string PnpUtil => ProcessRunner.Sys32("pnputil.exe");

	internal static string ExportArgs(string folder)
	{
		return "/export-driver * \"" + folder.TrimEnd(new char[1] { '\\' }) + "\"";
	}

	internal static string RestoreArgs(string folder)
	{
		return "/add-driver \"" + Path.Combine(folder.TrimEnd(new char[1] { '\\' }), "*.inf") + "\" /subdirs /install";
	}

	internal static string SafePc(string pc)
	{
		string text = new string((pc ?? "").Select((char c) => (!char.IsLetterOrDigit(c) && c != '-' && c != '_') ? '_' : c).ToArray()).Trim(new char[1] { '_' });
		if (text.Length != 0)
		{
			if (text.Length <= 40)
			{
				return text;
			}
			return text.Substring(0, 40);
		}
		return "PC";
	}

	internal static string BaseName(string pc, DateTime when)
	{
		return $"Driver_{SafePc(pc)}_{when:yyyyMMdd_HHmm}";
	}

	public static List<Device> ListDevices()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		List<Device> list = new List<Device>();
		ManagementObjectSearcher val = new ManagementObjectSearcher("SELECT DeviceName, DeviceClass, DriverProviderName, DriverVersion, DriverDate, InfName, HardWareID, IsSigned FROM Win32_PnPSignedDriver");
		try
		{
			var enumerator = val.Get().GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					ManagementObject mo = (ManagementObject)enumerator.Current;
					string text = S("DeviceName");
					if (text.Length == 0)
					{
						continue;
					}
					string text2 = S("InfName");
					string text3 = S("DriverDate");
					try
					{
						if (text3.Length >= 8)
						{
							text3 = ManagementDateTimeConverter.ToDateTime(text3).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
						}
					}
					catch
					{
					}
					bool.TryParse(S("IsSigned"), out var result);
					list.Add(new Device
					{
						Name = text,
						Class = S("DeviceClass"),
						Provider = S("DriverProviderName"),
						Version = S("DriverVersion"),
						Date = text3,
						Inf = text2,
						HardwareId = S("HardWareID"),
						Signed = result,
						Inbox = !text2.StartsWith("oem", StringComparison.OrdinalIgnoreCase)
					});
					string S(string p)
					{
						try
						{
							return Convert.ToString(((ManagementBaseObject)mo)[p], CultureInfo.InvariantCulture)?.Trim() ?? "";
						}
						catch
						{
							return "";
						}
					}
				}
			}
			finally
			{
				((IDisposable)enumerator)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return (from d in list
			orderby d.Class, d.Name
			select d).ToList();
	}

	internal static string DevicesCsv(IEnumerable<Device> devs)
	{
		return CsvText.Csv(new string[9] { "Periferica", "Classe", "Produttore", "Versione", "Data", "INF", "ID hardware", "Firmato", "Origine" }, devs.Select((Func<Device, IEnumerable<string>>)((Device d) => new string[9]
		{
			d.Name,
			d.Class,
			d.Provider,
			d.Version,
			d.Date,
			d.Inf,
			d.HardwareId,
			d.Signed ? "sì" : "no",
			d.Inbox ? "Windows" : "terze parti (nel backup)"
		})));
	}

	internal static string RestoreReadme(string pc, DateTime when, int devices, int packages)
	{
		return "BACKUP DRIVER - iSINAPSi PCXX1 Pro\r\n" + $"PC: {pc}   Data: {when:dd/MM/yyyy HH:mm}   Pacchetti driver: {packages}   Periferiche elencate: {devices}\r\n\r\n" + "Contenuto: una cartella per ogni pacchetto driver di terze parti (esportati con pnputil /export-driver *),\r\nperiferiche.csv con l'elenco di tutte le periferiche e dei driver in uso.\r\n\r\nRIPRISTINO\r\n1) iSINAPSi PCXX1 Pro Pro › SISTEMA › DRIVER › «Ripristina driver da backup...» e scegliere questo zip; oppure\r\n2) estrarre lo zip e da un prompt dei comandi come amministratore:\r\n   pnputil /add-driver \"<cartella estratta>\\*.inf\" /subdirs /install\r\n\r\nUsare il backup solo sullo stesso PC o su hardware identico. Dopo l'installazione può servire un riavvio.\r\n\r\niSINAPSi · powered by Manuele overnext\r\n";
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetDiskFreeSpaceEx(string directoryName, out ulong freeBytesAvailable, out ulong totalBytes, out ulong totalFreeBytes);

	public static long FreeBytes(string path)
	{
		try
		{
			ulong freeBytesAvailable;
			ulong totalBytes;
			ulong totalFreeBytes;
			return GetDiskFreeSpaceEx(path.EndsWith("\\", StringComparison.Ordinal) ? path : (path + "\\"), out freeBytesAvailable, out totalBytes, out totalFreeBytes) ? ((long)Math.Min(freeBytesAvailable, 9223372036854775807uL)) : (-1L);
		}
		catch
		{
			return -1L;
		}
	}

	internal static string ValidateTarget(string path)
	{
		string text = (path ?? "").Trim();
		if (text.Length == 0)
		{
			return "Scegli la cartella di destinazione (Sfoglia...).";
		}
		if (text.StartsWith("\\\\", StringComparison.Ordinal))
		{
			if (text.Substring(2).Split(new char[1] { '\\' }, StringSplitOptions.RemoveEmptyEntries).Length < 2)
			{
				return "Percorso di rete incompleto: usa \\\\server\\condivisione\\cartella.";
			}
			return "";
		}
		if (text.Length < 3 || text[1] != ':' || (text[2] != '\\' && text[2] != '/') || !char.IsLetter(text[0]))
		{
			return "Usa un percorso completo (es. E:\\Backup o \\\\server\\condivisione).";
		}
		return "";
	}

	public static int ThirdPartyPackages()
	{
		try
		{
			return Directory.GetFiles(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "INF"), "oem*.inf").Length;
		}
		catch
		{
			return 0;
		}
	}

	internal static long EstimateNeed(int packages, bool zip)
	{
		long num = Math.Max(536870912L, (long)packages * 25L * 1024 * 1024);
		if (!zip)
		{
			return num;
		}
		return num * 2;
	}

	internal static string CheckSpace(long free, long need)
	{
		if (free >= 0)
		{
			if (free >= need)
			{
				return "";
			}
			return "Spazio libero insufficiente: " + HardwareInfo.Bytes(free) + " disponibili, ne servono circa " + HardwareInfo.Bytes(need) + ".";
		}
		return "";
	}

	internal static string? ExportedPackage(string line)
	{
		Match match = Regex.Match(line ?? "", "\\b(oem\\d+\\.inf)\\b", RegexOptions.IgnoreCase);
		if (!match.Success)
		{
			return null;
		}
		return match.Groups[1].Value.ToLowerInvariant();
	}

	private static string H(string s)
	{
		return (s ?? "").Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;")
			.Replace("\"", "&quot;");
	}

	internal static string DevicesHtml(IEnumerable<Device> devs, string pc, DateTime when)
	{
		List<Device> list = devs.ToList();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<!DOCTYPE html><html lang=\"it\"><head><meta charset=\"utf-8\"><title>Periferiche e driver - ").Append(H(pc)).Append("</title><style>");
		stringBuilder.Append("body{font-family:Segoe UI,Arial,sans-serif;font-size:10pt;color:#111;margin:18px}h1{font-size:15pt;color:#5b21b6}table{border-collapse:collapse;width:100%}");
		stringBuilder.Append("th{background:#6D28D9;color:#fff;text-align:left;padding:4px}td{border-bottom:1px solid #ddd;padding:3px 4px}tr.t td{background:#f3e8ff}footer{margin-top:14px;color:#555;font-size:9pt}");
		stringBuilder.Append("</style></head><body>");
		stringBuilder.Append("<h1>Periferiche e driver</h1><p>PC: <b>").Append(H(pc)).Append("</b> · ")
			.Append(when.ToString("dd/MM/yyyy HH:mm"))
			.Append($" · {list.Count} periferiche, {list.Count((Device d) => !d.Inbox)} con driver di terze parti (evidenziate, incluse nel backup)</p>");
		string text = Personalization.Line();
		if (text != "")
		{
			stringBuilder.Append("<p>").Append(H(text)).Append("</p>");
		}
		stringBuilder.Append("<table><tr><th>Periferica</th><th>Classe</th><th>Produttore</th><th>Versione</th><th>Data</th><th>INF</th><th>Firmato</th></tr>");
		foreach (Device item in list)
		{
			stringBuilder.Append(item.Inbox ? "<tr>" : "<tr class=\"t\">").Append("<td>").Append(H(item.Name))
				.Append("</td><td>")
				.Append(H(item.Class))
				.Append("</td><td>")
				.Append(H(item.Provider))
				.Append("</td><td>")
				.Append(H(item.Version))
				.Append("</td><td>")
				.Append(H(item.Date))
				.Append("</td><td>")
				.Append(H(item.Inf))
				.Append("</td><td>")
				.Append(item.Signed ? "sì" : "no")
				.Append("</td></tr>");
		}
		stringBuilder.Append("</table><footer>").Append(H("iSINAPSi PCXX1 Pro " + AppPaths.Version)).Append(" · ")
			.Append(H("iSINAPSi · powered by Manuele overnext"))
			.Append("</footer></body></html>\n");
		return stringBuilder.ToString();
	}

	internal static int CountPackages(string folder)
	{
		try
		{
			return Directory.Exists(folder) ? Directory.GetFiles(folder, "*.inf", SearchOption.AllDirectories).Length : 0;
		}
		catch
		{
			return 0;
		}
	}

	internal static string Zip(string folder, Action<long, long>? progress = null)
	{
		folder = folder.TrimEnd('\\', '/');
		string text = folder + ".zip";
		if (File.Exists(text))
		{
			throw new IOException("esiste già " + text);
		}
		string[] files = Directory.GetFiles(folder, "*", SearchOption.AllDirectories);
		long arg = files.Sum((string f) => new FileInfo(f).Length);
		long num = 0L;
		using (ZipArchive destination = ZipFile.Open(text, ZipArchiveMode.Create))
		{
			string[] array = files;
			foreach (string text2 in array)
			{
				destination.CreateEntryFromFile(text2, text2.Substring(folder.Length + 1).Replace('\\', '/'), CompressionLevel.Optimal);
				num += new FileInfo(text2).Length;
				progress?.Invoke(num, arg);
			}
		}
		using (ZipArchive zipArchive = ZipFile.OpenRead(text))
		{
			if (zipArchive.Entries.Count == 0)
			{
				throw new IOException("zip vuoto");
			}
		}
		Directory.Delete(folder, recursive: true);
		return text;
	}

	internal static string Extract(string zip)
	{
		string text = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(zip)), Path.GetFileNameWithoutExtension(zip) + "_ripristino");
		string text2 = Path.GetFullPath(text).TrimEnd(new char[1] { Path.DirectorySeparatorChar });
		char directorySeparatorChar = Path.DirectorySeparatorChar;
		string value = text2 + directorySeparatorChar;
		using ZipArchive zipArchive = ZipFile.OpenRead(zip);
		foreach (ZipArchiveEntry entry in zipArchive.Entries)
		{
			if (!Path.GetFullPath(Path.Combine(text, entry.FullName)).StartsWith(value, StringComparison.OrdinalIgnoreCase))
			{
				throw new InvalidDataException("percorso non valido nello zip: " + entry.FullName);
			}
		}
		Directory.CreateDirectory(text);
		foreach (ZipArchiveEntry entry2 in zipArchive.Entries)
		{
			string fullPath = Path.GetFullPath(Path.Combine(text, entry2.FullName));
			if (entry2.FullName.EndsWith("/", StringComparison.Ordinal) || entry2.FullName.EndsWith("\\", StringComparison.Ordinal) || entry2.Name.Length == 0)
			{
				Directory.CreateDirectory(fullPath);
				continue;
			}
			Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
			entry2.ExtractToFile(fullPath, overwrite: true);
		}
		return text;
	}
}
