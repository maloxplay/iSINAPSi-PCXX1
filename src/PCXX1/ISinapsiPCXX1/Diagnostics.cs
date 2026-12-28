using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace ISinapsiPCXX1;

internal static class Diagnostics
{
	private static readonly Regex UsersPath = new Regex("(?i)\\b([A-Z]:\\\\(?:Users|Utenti|Documents and Settings)\\\\)[^\\\\/\\r\\n\"'<>|]+");

	private static readonly Regex Ipv4 = new Regex("\\b(?:(?:25[0-5]|2[0-4]\\d|1?\\d?\\d)\\.){3}(?:25[0-5]|2[0-4]\\d|1?\\d?\\d)\\b");

	private static readonly Regex Ipv6 = new Regex("(?i)(?<![\\w:.])(?=[0-9a-f:]*::|(?:[0-9a-f]{1,4}:){3}[0-9a-f]{1,4})(?:[0-9a-f]{0,4}:){2,7}[0-9a-f]{0,4}(?:%\\w+)?(?![\\w:])");

	private static readonly Regex Mac = new Regex("(?i)\\b(?:[0-9a-f]{2}[:-]){5}[0-9a-f]{2}\\b");

	private static readonly Regex Mail = new Regex("(?i)\\b[A-Z0-9._%+-]+@[A-Z0-9.-]+\\.[A-Z]{2,}\\b");

	private static readonly Regex Serial = new Regex("(?im)^(.*\\b(?:serie|serial|seriale|SerialNumber|chiave|key|password|SSID)\\b[^:=\\r\\n]*[:=]).*$");

	private static readonly Regex Guid = new Regex("(?i)\\b[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}\\b");

	public static string OsSummary()
	{
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64).OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion");
			string text = (registryKey?.GetValue("ProductName") as string) ?? "Windows";
			string text2 = (registryKey?.GetValue("DisplayVersion") as string) ?? (registryKey?.GetValue("ReleaseId") as string) ?? "";
			string text3 = (registryKey?.GetValue("CurrentBuildNumber") as string) ?? Environment.OSVersion.Version.Build.ToString();
			object obj = registryKey?.GetValue("UBR");
			if (int.TryParse(text3, out var result) && result >= 22000)
			{
				text = text.Replace("Windows 10", "Windows 11");
			}
			stringBuilder.Append(text);
			if (text2.Length > 0)
			{
				stringBuilder.Append(' ').Append(text2);
			}
			stringBuilder.Append(", build ").Append(text3);
			if (obj != null)
			{
				stringBuilder.Append('.').Append(obj);
			}
		}
		catch
		{
			stringBuilder.Append(Environment.OSVersion.VersionString);
		}
		stringBuilder.Append(Environment.Is64BitOperatingSystem ? ", x64" : ", x86");
		if (Environment.Is64BitOperatingSystem && !Environment.Is64BitProcess)
		{
			stringBuilder.Append(" (processo a 32 bit)");
		}
		return stringBuilder.ToString();
	}

	public static string BuildOnly()
	{
		try
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64).OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion");
			string arg = (registryKey?.GetValue("DisplayVersion") as string) ?? (registryKey?.GetValue("ReleaseId") as string) ?? "";
			return string.Format("{0} build {1}.{2}", arg, registryKey?.GetValue("CurrentBuildNumber"), registryKey?.GetValue("UBR")).Trim();
		}
		catch
		{
			return Environment.OSVersion.Version.ToString();
		}
	}

	public static string NetRelease()
	{
		try
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64).OpenSubKey("SOFTWARE\\Microsoft\\NET Framework Setup\\NDP\\v4\\Full");
			return "Release " + (registryKey?.GetValue("Release")?.ToString() ?? "?");
		}
		catch
		{
			return "?";
		}
	}

	public static string Header()
	{
		return "iSINAPSi PCXX1 Pro " + AppPaths.Version + " (edizione Portable)\r\nWindows: " + OsSummary() + "\r\n.NET Framework 4.x: " + NetRelease() + "\r\nLingua di sistema: " + CultureInfo.InstalledUICulture.Name + "\r\n" + $"Blocchi dell'interfaccia rilevati in questa sessione: {UiWatchdog.FreezeCount}";
	}

	public static string Mask(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		string s = UsersPath.Replace(text, "$1<utente>");
		s = ReplaceWord(s, Environment.UserName, "<utente>");
		s = ReplaceWord(s, Environment.MachineName, "<pc>");
		string userDomainName = Environment.UserDomainName;
		if (!string.Equals(userDomainName, Environment.MachineName, StringComparison.OrdinalIgnoreCase))
		{
			s = ReplaceWord(s, userDomainName, "<dominio>");
		}
		s = Mail.Replace(s, "<email>");
		s = Mac.Replace(s, "<mac>");
		s = Ipv4.Replace(s, (Match m) => (!(m.Value == "127.0.0.1") && !(m.Value == "0.0.0.0")) ? "<ip>" : m.Value);
		s = Ipv6.Replace(s, (Match m) => (!(m.Value == "::1")) ? "<ipv6>" : m.Value);
		s = Guid.Replace(s, "<guid>");
		return Serial.Replace(s, "$1 <oscurato>");
	}

	public static string MaskIdentity(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		string s = UsersPath.Replace(text, "$1<utente>");
		s = ReplaceWord(s, Environment.UserName, "<utente>");
		s = ReplaceWord(s, Environment.MachineName, "<pc>");
		string userDomainName = Environment.UserDomainName;
		if (!string.Equals(userDomainName, Environment.MachineName, StringComparison.OrdinalIgnoreCase))
		{
			s = ReplaceWord(s, userDomainName, "<dominio>");
		}
		return s;
	}

	private static string ReplaceWord(string s, string word, string repl)
	{
		if (string.IsNullOrWhiteSpace(word) || word.Length < 2)
		{
			return s;
		}
		return Regex.Replace(s, "(?i)(?<![A-Za-z0-9])" + Regex.Escape(word) + "(?![A-Za-z0-9])", repl);
	}

	public static string LastLogLines(int count)
	{
		try
		{
			string currentFile = FileLog.CurrentFile;
			if (!File.Exists(currentFile))
			{
				return "(registro non disponibile)";
			}
			string text;
			using (FileStream fileStream = new FileStream(currentFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
			{
				using StreamReader streamReader = new StreamReader(fileStream, Encoding.UTF8);
				if (fileStream.Length > 262144)
				{
					fileStream.Seek(-262144L, SeekOrigin.End);
				}
				text = streamReader.ReadToEnd();
			}
			string[] array = text.Replace("\r\n", "\n").TrimEnd(new char[1] { '\n' }).Split(new char[1] { '\n' });
			int num = Math.Max(0, array.Length - count);
			return Mask(string.Join("\r\n", array, num, array.Length - num));
		}
		catch (Exception ex)
		{
			return "(registro non leggibile: " + ex.GetType().Name + ")";
		}
	}
}
