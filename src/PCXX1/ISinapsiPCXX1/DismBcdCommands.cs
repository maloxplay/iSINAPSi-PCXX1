using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace ISinapsiPCXX1;

internal static class DismBcdCommands
{
	public static string NormalizeDrive(string drive)
	{
		string d = (drive ?? "").Trim().TrimEnd('\\', '/');
		if (d.Length == 1)
		{
			d += ":";
		}
		if (d.Length >= 2 && d[1] == ':')
		{
			return char.ToUpperInvariant(d[0]) + ":";
		}
		throw new ArgumentException("Lettera di unità non valida: " + drive);
	}

	public static string ImageRoot(string drive)
	{
		return NormalizeDrive(drive) + "\\";
	}

	public static string WindowsDir(string drive)
	{
		return NormalizeDrive(drive) + @"\Windows";
	}

	public static string RevertPending(string drive)
	{
		return "/Image:" + ImageRoot(drive) + " /Cleanup-Image /RevertPendingActions";
	}

	public static string GetPackages(string drive)
	{
		return "/Image:" + ImageRoot(drive) + " /Get-Packages /Format:Table";
	}

	public static string RemovePackage(string drive, string packageIdentity)
	{
		if (string.IsNullOrWhiteSpace(packageIdentity) || packageIdentity.IndexOfAny(new[] { '"', '&', '|', '<', '>' }) >= 0)
		{
			throw new ArgumentException("Identità pacchetto non valida.");
		}
		return "/Image:" + ImageRoot(drive) + " /Remove-Package /PackageName:" + packageIdentity.Trim();
	}

	public static string GetDrivers(string drive)
	{
		return "/Image:" + ImageRoot(drive) + " /Get-Drivers /Format:Table";
	}

	public static string RemoveDriver(string drive, string publishedName)
	{
		if (string.IsNullOrWhiteSpace(publishedName) || !Regex.IsMatch(publishedName.Trim(), @"^oem\d+\.inf$", RegexOptions.IgnoreCase))
		{
			throw new ArgumentException("Nome driver pubblicato non valido (atteso oemNN.inf).");
		}
		return "/Image:" + ImageRoot(drive) + " /Remove-Driver /Driver:" + publishedName.Trim();
	}

	public static string SfcOffline(string drive)
	{
		string d = NormalizeDrive(drive);
		return "/scannow /offbootdir=" + d + "\\ /offwindir=" + d + @"\Windows";
	}

	public static string BcdStore(string drive, bool uefi)
	{
		string d = NormalizeDrive(drive);
		return uefi ? d + @"\EFI\Microsoft\Boot\BCD" : d + @"\Boot\BCD";
	}

	public static string BcdBootUefi(string windowsDrive, string efiDrive)
	{
		return WindowsDir(windowsDrive) + " /s " + NormalizeDrive(efiDrive) + " /f UEFI";
	}

	public static string BcdBootBios(string windowsDrive, string systemDrive)
	{
		return WindowsDir(windowsDrive) + " /s " + NormalizeDrive(systemDrive) + " /f BIOS";
	}

	public static string BootsectNt60(string drive)
	{
		return "/nt60 " + NormalizeDrive(drive) + " /mbr";
	}

	public static string SafeMode(string bcdStore, bool networking)
	{
		string store = Quote(bcdStore);
		return "/store " + store + " /set {default} safeboot " + (networking ? "network" : "minimal");
	}

	public static string SafeModeOff(string bcdStore)
	{
		return "/store " + Quote(bcdStore) + " /deletevalue {default} safeboot";
	}

	public static string ManageBdeStatus(string drive)
	{
		return "-status " + NormalizeDrive(drive);
	}

	public static string ManageBdeUnlock(string drive, string recoveryKey)
	{
		string key = (recoveryKey ?? "").Trim();
		if (!Regex.IsMatch(key, @"^\d{6}(-\d{6}){7}$"))
		{
			throw new ArgumentException("La chiave di ripristino BitLocker deve avere 8 gruppi da 6 cifre.");
		}
		return "-unlock " + NormalizeDrive(drive) + " -RecoveryPassword " + key;
	}

	public static List<DismPackage> ParsePackages(string output)
	{
		List<DismPackage> list = new List<DismPackage>();
		if (string.IsNullOrWhiteSpace(output))
		{
			return list;
		}
		foreach (string raw in output.Replace("\r\n", "\n").Split('\n'))
		{
			string line = raw.Trim();
			if (line.Length == 0 || line.StartsWith("Package Identity", StringComparison.OrdinalIgnoreCase) || line.StartsWith("---") || line.StartsWith("Versione") || line.StartsWith("Deployment") || line.StartsWith("Identit"))
			{
				continue;
			}
			string[] parts = Regex.Split(line, @"\s{2,}|\|");
			if (parts.Length < 2)
			{
				continue;
			}
			string identity = parts[0].Trim();
			if (identity.IndexOf("Package", StringComparison.OrdinalIgnoreCase) < 0 && identity.IndexOf('~') < 0)
			{
				continue;
			}
			DismPackage pkg = new DismPackage
			{
				Identity = identity,
				State = parts.Length > 1 ? parts[1].Trim() : "",
				ReleaseType = parts.Length > 2 ? parts[2].Trim() : "",
				InstallTime = ParseTime(parts.Length > 3 ? parts[3] : "")
			};
			pkg.Highlight = IsRecentServicing(pkg);
			list.Add(pkg);
		}
		return list.OrderByDescending(p => p.InstallTime ?? DateTime.MinValue).ToList();
	}

	public static List<DismDriver> ParseDrivers(string output)
	{
		List<DismDriver> list = new List<DismDriver>();
		if (string.IsNullOrWhiteSpace(output))
		{
			return list;
		}
		foreach (string raw in output.Replace("\r\n", "\n").Split('\n'))
		{
			string line = raw.Trim();
			Match m = Regex.Match(line, @"(oem\d+\.inf)", RegexOptions.IgnoreCase);
			if (!m.Success)
			{
				continue;
			}
			string[] parts = Regex.Split(line, @"\s{2,}|\|");
			list.Add(new DismDriver
			{
				PublishedName = m.Groups[1].Value,
				OriginalName = parts.Length > 1 ? parts[1].Trim() : "",
				Provider = parts.Length > 3 ? parts[3].Trim() : (parts.Length > 2 ? parts[2].Trim() : ""),
				Inbox = line.IndexOf("Yes", StringComparison.OrdinalIgnoreCase) >= 0 || line.IndexOf("Sì", StringComparison.OrdinalIgnoreCase) >= 0
			});
		}
		return list;
	}

	public static BitLockerInfo ParseBitLocker(string output)
	{
		BitLockerInfo info = new BitLockerInfo { Raw = output ?? "" };
		string text = info.Raw;
		info.Locked = ContainsAny(text, "Lock Status: Locked", "Stato blocco: Bloccato", "Conversion Status: Used Space Only Encrypted") && ContainsAny(text, "Locked", "Bloccato");
		if (ContainsAny(text, "Lock Status: Unlocked", "Stato blocco: Sbloccato"))
		{
			info.Locked = false;
			info.ProtectionOn = true;
		}
		if (ContainsAny(text, "Protection Status: Protection On", "Stato protezione: Protezione attivata"))
		{
			info.ProtectionOn = true;
		}
		if (ContainsAny(text, "Fully Decrypted", "Completamente decrittografato", "Protection Off", "Protezione disattivata"))
		{
			info.Locked = false;
		}
		return info;
	}

	public static bool IsRecentServicing(DismPackage pkg)
	{
		string id = (pkg.Identity + " " + pkg.ReleaseType).ToLowerInvariant();
		return id.Contains("rollup") || id.Contains("cumulative") || id.Contains("servicing stack") || id.Contains("ssu") || id.Contains("lcu") || (pkg.InstallTime.HasValue && pkg.InstallTime.Value > DateTime.Now.AddDays(-90));
	}

	private static DateTime? ParseTime(string s)
	{
		s = (s ?? "").Trim();
		if (s.Length == 0)
		{
			return null;
		}
		if (DateTime.TryParse(s, CultureInfo.GetCultureInfo("it-IT"), DateTimeStyles.None, out DateTime it))
		{
			return it;
		}
		if (DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime inv))
		{
			return inv;
		}
		return null;
	}

	private static bool ContainsAny(string text, params string[] needles)
	{
		foreach (string n in needles)
		{
			if (text.IndexOf(n, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
		}
		return false;
	}

	private static string Quote(string path)
	{
		return "\"" + path.Replace("\"", "") + "\"";
	}
}

internal sealed class DismPackage
{
	public string Identity = "";
	public string State = "";
	public string ReleaseType = "";
	public DateTime? InstallTime;
	public bool Highlight;
}

internal sealed class DismDriver
{
	public string PublishedName = "";
	public string OriginalName = "";
	public string Provider = "";
	public bool Inbox;
}

internal sealed class BitLockerInfo
{
	public bool Locked;
	public bool ProtectionOn;
	public string Raw = "";
}
