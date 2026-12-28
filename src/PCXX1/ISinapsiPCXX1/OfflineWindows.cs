using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;

namespace ISinapsiPCXX1;

internal sealed class OfflineInstall
{
	public string Drive = "";
	public string WindowsDir = "";
	public string Version = "";
	public string Build = "";
	public bool BitLockerLocked;
	public string BitLockerRaw = "";
	public string PartitionStyle = "";

	public override string ToString()
	{
		return Drive + "  Windows " + Version + "  build " + Build + "  " + PartitionStyle + (BitLockerLocked ? "  BITLOCKER BLOCCATO" : "");
	}
}

internal static class OfflineWindows
{
	public static List<OfflineInstall> Scan(IEnumerable<string>? roots = null)
	{
		List<OfflineInstall> list = new List<OfflineInstall>();
		IEnumerable<string> drives = roots ?? CandidateRoots();
		foreach (string root in drives)
		{
			OfflineInstall? found = Inspect(root);
			if (found != null)
			{
				list.Add(found);
			}
		}
		return list;
	}

	public static OfflineInstall? Inspect(string root)
	{
		string drive = root.TrimEnd('\\', '/');
		if (drive.Length == 1)
		{
			drive += ":";
		}
		string win = Path.Combine(drive + (drive.EndsWith(":") ? "\\" : ""), "Windows");
		string ntos = Path.Combine(win, "System32", "ntoskrnl.exe");
		string hive = Path.Combine(win, "System32", "config", "SYSTEM");
		if (!File.Exists(ntos) && !File.Exists(hive))
		{
			return null;
		}
		OfflineInstall inst = new OfflineInstall
		{
			Drive = drive.TrimEnd('\\'),
			WindowsDir = win
		};
		try
		{
			FileVersionInfo vi = FileVersionInfo.GetVersionInfo(ntos);
			inst.Version = vi.ProductVersion ?? vi.FileVersion ?? "";
			inst.Build = vi.FileBuildPart > 0 ? vi.FileBuildPart.ToString() : inst.Version;
		}
		catch
		{
			inst.Version = "Windows (versione non letta)";
		}
		try
		{
			inst.PartitionStyle = PartitionStyle.Detect(drive);
		}
		catch
		{
			inst.PartitionStyle = "sconosciuto";
		}
		return inst;
	}

	public static IEnumerable<string> CandidateRoots()
	{
		List<string> list = new List<string>();
		try
		{
			foreach (DriveInfo d in DriveInfo.GetDrives())
			{
				try
				{
					if (d.IsReady && (d.DriveType == DriveType.Fixed || d.DriveType == DriveType.Removable))
					{
						list.Add(d.Name);
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		return list;
	}

	public static string BackupHives(string drive, string backupRoot)
	{
		string d = DismBcdCommands.NormalizeDrive(drive);
		string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
		string dest = Path.Combine(backupRoot, "Hive_" + d.TrimEnd(':') + "_" + stamp);
		Directory.CreateDirectory(dest);
		string config = Path.Combine(d + "\\", "Windows", "System32", "config");
		foreach (string hive in new[] { "SYSTEM", "SOFTWARE" })
		{
			string src = Path.Combine(config, hive);
			if (!File.Exists(src))
			{
				throw new FileNotFoundException("Hive offline non trovato: " + src);
			}
			File.Copy(src, Path.Combine(dest, hive), overwrite: false);
		}
		File.WriteAllText(Path.Combine(dest, "LEGGIMI.txt"),
			"Backup di sicurezza degli hive SYSTEM e SOFTWARE di " + d + "\r\nCreato il " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "\r\n" + Brand.PoweredBy + "\r\n",
			Encoding.UTF8);
		return dest;
	}

	public static string PauseWindowsUpdate(string drive)
	{
		string d = DismBcdCommands.NormalizeDrive(drive);
		string software = Path.Combine(d + "\\", "Windows", "System32", "config", "SOFTWARE");
		if (!File.Exists(software))
		{
			throw new FileNotFoundException("Hive SOFTWARE offline non trovato.");
		}
		string mount = "PCXX1_OFF_SOFTWARE";
		Run("reg.exe", "unload HKLM\\" + mount);
		int load = Run("reg.exe", "load HKLM\\" + mount + " \"" + software + "\"");
		if (load != 0)
		{
			throw new InvalidOperationException("Impossibile caricare l'hive SOFTWARE offline (codice " + load + ").");
		}
		try
		{
			string key = "HKLM\\" + mount + "\\Microsoft\\WindowsUpdate\\UX\\Settings";
			string until = DateTime.UtcNow.AddDays(35).ToString("yyyy-MM-ddTHH:mm:ssZ");
			Run("reg.exe", "add \"" + key + "\" /v PauseUpdatesExpiryTime /t REG_SZ /d " + until + " /f");
			Run("reg.exe", "add \"" + key + "\" /v PauseFeatureUpdatesEndTime /t REG_SZ /d " + until + " /f");
			Run("reg.exe", "add \"" + key + "\" /v PauseQualityUpdatesEndTime /t REG_SZ /d " + until + " /f");
			return until;
		}
		finally
		{
			Run("reg.exe", "unload HKLM\\" + mount);
		}
	}

	public static List<OfflineService> ListThirdPartyServices(string drive)
	{
		List<OfflineService> list = new List<OfflineService>();
		string d = DismBcdCommands.NormalizeDrive(drive);
		string system = Path.Combine(d + "\\", "Windows", "System32", "config", "SYSTEM");
		string mount = "PCXX1_OFF_SYSTEM";
		Run("reg.exe", "unload HKLM\\" + mount);
		if (Run("reg.exe", "load HKLM\\" + mount + " \"" + system + "\"") != 0)
		{
			throw new InvalidOperationException("Impossibile caricare l'hive SYSTEM offline.");
		}
		try
		{
			string output = RunCapture("reg.exe", "query HKLM\\" + mount + "\\ControlSet001\\Services /s /f ImagePath");
			OfflineService? current = null;
			foreach (string raw in output.Replace("\r\n", "\n").Split('\n'))
			{
				string line = raw.Trim();
				if (line.StartsWith("HKEY_", StringComparison.OrdinalIgnoreCase))
				{
					if (current != null && IsThirdParty(current))
					{
						list.Add(current);
					}
					int slash = line.LastIndexOf('\\');
					current = new OfflineService { Name = slash >= 0 ? line.Substring(slash + 1) : line };
				}
				else if (current != null && line.StartsWith("ImagePath", StringComparison.OrdinalIgnoreCase))
				{
					int idx = line.IndexOf("REG_", StringComparison.OrdinalIgnoreCase);
					current.ImagePath = idx >= 0 ? line.Substring(idx).Split(new[] { ' ' }, 2).Last().Trim() : line;
				}
				else if (current != null && line.StartsWith("Start", StringComparison.OrdinalIgnoreCase))
				{
					string[] bits = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
					current.Start = bits.Last();
				}
			}
			if (current != null && IsThirdParty(current))
			{
				list.Add(current);
			}
		}
		finally
		{
			Run("reg.exe", "unload HKLM\\" + mount);
		}
		return list.OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase).ToList();
	}

	public static void DisableService(string drive, string serviceName)
	{
		if (string.IsNullOrWhiteSpace(serviceName) || serviceName.IndexOfAny(new[] { '\\', '/', '"', '&' }) >= 0)
		{
			throw new ArgumentException("Nome servizio non valido.");
		}
		string d = DismBcdCommands.NormalizeDrive(drive);
		string system = Path.Combine(d + "\\", "Windows", "System32", "config", "SYSTEM");
		string mount = "PCXX1_OFF_SYSTEM";
		Run("reg.exe", "unload HKLM\\" + mount);
		if (Run("reg.exe", "load HKLM\\" + mount + " \"" + system + "\"") != 0)
		{
			throw new InvalidOperationException("Impossibile caricare l'hive SYSTEM offline.");
		}
		try
		{
			int code = Run("reg.exe", "add HKLM\\" + mount + "\\ControlSet001\\Services\\" + serviceName + " /v Start /t REG_DWORD /d 4 /f");
			if (code != 0)
			{
				throw new InvalidOperationException("Disattivazione non riuscita (codice " + code + ").");
			}
		}
		finally
		{
			Run("reg.exe", "unload HKLM\\" + mount);
		}
	}

	private static bool IsThirdParty(OfflineService s)
	{
		string p = (s.ImagePath ?? "").ToLowerInvariant();
		if (p.Length == 0)
		{
			return false;
		}
		return p.IndexOf(@"\windows\", StringComparison.Ordinal) < 0 && p.IndexOf("system32\\drivers\\", StringComparison.Ordinal) < 0;
	}

	internal static int Run(string exe, string args)
	{
		ProcessStartInfo psi = new ProcessStartInfo(ProcessRunner.Sys32(exe), args)
		{
			UseShellExecute = false,
			CreateNoWindow = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true
		};
		using Process p = Process.Start(psi) ?? throw new InvalidOperationException("Avvio non riuscito: " + exe);
		p.WaitForExit();
		return p.ExitCode;
	}

	internal static string RunCapture(string exe, string args)
	{
		ProcessStartInfo psi = new ProcessStartInfo(exe.IndexOf('\\') >= 0 ? exe : ProcessRunner.Sys32(exe), args)
		{
			UseShellExecute = false,
			CreateNoWindow = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true
		};
		using Process p = Process.Start(psi) ?? throw new InvalidOperationException("Avvio non riuscito: " + exe);
		string output = p.StandardOutput.ReadToEnd() + p.StandardError.ReadToEnd();
		p.WaitForExit();
		return output;
	}
}

internal sealed class OfflineService
{
	public string Name = "";
	public string ImagePath = "";
	public string Start = "";
}
