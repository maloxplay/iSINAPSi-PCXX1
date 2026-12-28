using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Microsoft.Win32;

namespace ISinapsiPCXX1;

internal static class StartupManager
{
	private const string RunPath = "Software\\Microsoft\\Windows\\CurrentVersion\\Run";

	private const string ApprovedPath = "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\";

	public static string BackupFolder => Path.Combine(AppPaths.BackupDir, "Avvio");

	private static RegistryKey Base(RegistryHive hive)
	{
		return RegistryKey.OpenBaseKey(hive, Environment.Is64BitOperatingSystem ? RegistryView.Registry64 : RegistryView.Default);
	}

	public static List<StartupEntry> ListRegistryAndFolders()
	{
		List<StartupEntry> list = new List<StartupEntry>();
		AddRun(list, RegistryHive.CurrentUser, Environment.Is64BitOperatingSystem ? RegistryView.Registry64 : RegistryView.Default, "Run", "HKCU\\...\\Run");
		AddRun(list, RegistryHive.LocalMachine, Environment.Is64BitOperatingSystem ? RegistryView.Registry64 : RegistryView.Default, "Run", "HKLM\\...\\Run");
		if (Environment.Is64BitOperatingSystem)
		{
			AddRun(list, RegistryHive.LocalMachine, RegistryView.Registry32, "Run32", "HKLM\\...\\WOW6432Node\\...\\Run (32 bit)");
		}
		AddFolder(list, Environment.GetFolderPath(Environment.SpecialFolder.Startup), RegistryHive.CurrentUser, "Esecuzione automatica dell'utente");
		AddFolder(list, Environment.GetFolderPath(Environment.SpecialFolder.CommonStartup), RegistryHive.LocalMachine, "Esecuzione automatica di tutti gli utenti");
		return list;
	}

	private static void AddRun(List<StartupEntry> list, RegistryHive hive, RegistryView view, string sub, string label)
	{
		try
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(hive, view);
			using RegistryKey registryKey2 = registryKey.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run");
			if (registryKey2 == null)
			{
				return;
			}
			string[] valueNames = registryKey2.GetValueNames();
			foreach (string text in valueNames)
			{
				if (text.Length != 0)
				{
					StartupEntry startupEntry = new StartupEntry
					{
						Type = StartupEntry.Kind.Registro,
						Name = text,
						Location = label,
						Command = (Convert.ToString(registryKey2.GetValue(text, "", RegistryValueOptions.DoNotExpandEnvironmentNames)) ?? ""),
						ApprovedHive = hive,
						ApprovedSub = sub
					};
					startupEntry.Enabled = IsApproved(hive, sub, text);
					list.Add(startupEntry);
				}
			}
		}
		catch (Exception ex)
		{
			FileLog.Write("Avvio: lettura " + label + " non riuscita: " + ex.Message);
		}
	}

	private static void AddFolder(List<StartupEntry> list, string dir, RegistryHive hive, string label)
	{
		try
		{
			if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir))
			{
				return;
			}
			string[] files = Directory.GetFiles(dir);
			foreach (string text in files)
			{
				string fileName = Path.GetFileName(text);
				if (!fileName.Equals("desktop.ini", StringComparison.OrdinalIgnoreCase) && (File.GetAttributes(text) & FileAttributes.Hidden) == 0)
				{
					list.Add(new StartupEntry
					{
						Type = StartupEntry.Kind.Cartella,
						Name = fileName,
						Location = label,
						Command = text,
						FilePath = text,
						ApprovedHive = hive,
						ApprovedSub = "StartupFolder",
						Enabled = IsApproved(hive, "StartupFolder", fileName)
					});
				}
			}
		}
		catch (Exception ex)
		{
			FileLog.Write("Avvio: lettura cartella " + dir + " non riuscita: " + ex.Message);
		}
	}

	public static bool IsApproved(RegistryHive hive, string sub, string name)
	{
		byte[] array = ReadApproved(hive, sub, name);
		if (array != null && array.Length != 0)
		{
			return (array[0] & 1) == 0;
		}
		return true;
	}

	public static byte[]? ReadApproved(RegistryHive hive, string sub, string name)
	{
		try
		{
			using RegistryKey registryKey = Base(hive);
			using RegistryKey registryKey2 = registryKey.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\" + sub);
			return registryKey2?.GetValue(name) as byte[];
		}
		catch
		{
			return null;
		}
	}

	public static void WriteApproved(RegistryHive hive, string sub, string name, byte[]? data)
	{
		using RegistryKey registryKey = Base(hive);
		using RegistryKey registryKey2 = registryKey.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\" + sub);
		if (registryKey2 == null)
		{
			throw new IOException("Impossibile aprire Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\" + sub);
		}
		if (data == null)
		{
			registryKey2.DeleteValue(name, throwOnMissingValue: false);
		}
		else
		{
			registryKey2.SetValue(name, data, RegistryValueKind.Binary);
		}
	}

	public static byte[] ApprovedData(bool enabled)
	{
		byte[] array = new byte[12]
		{
			(byte)(enabled ? 2 : 3),
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0
		};
		if (!enabled)
		{
			Buffer.BlockCopy(BitConverter.GetBytes(DateTime.UtcNow.ToFileTimeUtc()), 0, array, 4, 8);
		}
		return array;
	}

	public static StartupEntry? ParseTaskLine(string line)
	{
		if (!line.StartsWith("TASK|", StringComparison.Ordinal))
		{
			return null;
		}
		string[] array = line.Split(new char[1] { '|' });
		if (array.Length < 7)
		{
			return null;
		}
		string text = array[1];
		string text2 = array[2];
		bool flag = text.StartsWith("\\Microsoft\\", StringComparison.OrdinalIgnoreCase);
		return new StartupEntry
		{
			Type = StartupEntry.Kind.Attivita,
			Name = text2,
			TaskFullName = text + text2,
			Location = "Attività (" + array[6] + ") " + text,
			Command = array[5],
			Enabled = !array[3].Equals("Disabled", StringComparison.OrdinalIgnoreCase),
			IsMicrosoftTask = flag,
			Note = (flag ? "attività di Windows" : ((array[4] != "") ? array[4] : ""))
		};
	}

	public static string Backup(IEnumerable<StartupEntry> entries)
	{
		Directory.CreateDirectory(BackupFolder);
		string text = Path.Combine(BackupFolder, $"avvio_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("# iSINAPSi PCXX1 - stato originale dei programmi all'avvio prima della modifica");
		stringBuilder.AppendLine("# approved|hive|sottochiave|nome|dati esadecimali (vuoto = valore assente)    task|nome completo|Enabled/Disabled");
		foreach (StartupEntry entry in entries)
		{
			if (entry.Type == StartupEntry.Kind.Attivita)
			{
				stringBuilder.AppendLine("task|" + entry.TaskFullName + "|" + (entry.Enabled ? "Enabled" : "Disabled"));
				continue;
			}
			byte[] array = ReadApproved(entry.ApprovedHive, entry.ApprovedSub, entry.Name);
			stringBuilder.AppendLine("approved|" + entry.ApprovedHive.ToString() + "|" + entry.ApprovedSub + "|" + entry.Name + "|" + ((array == null) ? "" : BitConverter.ToString(array).Replace("-", "")));
		}
		File.WriteAllText(text, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
		return text;
	}

	public static string? SetEnabled(StartupEntry e, bool enabled, Func<string, string, int> runSync)
	{
		try
		{
			if (e.Type == StartupEntry.Kind.Attivita)
			{
				int num = runSync(ProcessRunner.Sys32("schtasks.exe"), "/change /tn \"" + e.TaskFullName + "\" " + (enabled ? "/enable" : "/disable"));
				return (num == 0) ? null : ("schtasks ha restituito il codice " + num);
			}
			WriteApproved(e.ApprovedHive, e.ApprovedSub, e.Name, ApprovedData(enabled));
			return null;
		}
		catch (Exception ex)
		{
			return ex.Message;
		}
	}

	public static List<string> Restore(string file, Func<string, string, int> runSync)
	{
		List<string> list = new List<string>();
		string[] array = File.ReadAllLines(file);
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (text.Length == 0 || text.StartsWith("#"))
			{
				continue;
			}
			string[] array2 = text.Split(new char[1] { '|' });
			try
			{
				if (array2[0] == "task" && array2.Length >= 3)
				{
					int num = runSync(ProcessRunner.Sys32("schtasks.exe"), "/change /tn \"" + array2[1] + "\" " + ((array2[2] == "Disabled") ? "/disable" : "/enable"));
					list.Add(((num == 0) ? "Ripristinata attività " : ("Attività non ripristinata (codice " + num + "): ")) + array2[1]);
				}
				else
				{
					if (!(array2[0] == "approved") || array2.Length < 5)
					{
						continue;
					}
					RegistryHive hive = (RegistryHive)Enum.Parse(typeof(RegistryHive), array2[1]);
					if (array2[2] != "Run" && array2[2] != "Run32" && array2[2] != "StartupFolder")
					{
						list.Add("Riga ignorata (sottochiave non valida): " + text);
						continue;
					}
					byte[] array3 = null;
					if (array2[4].Length > 0)
					{
						array3 = new byte[array2[4].Length / 2];
						for (int j = 0; j < array3.Length; j++)
						{
							array3[j] = Convert.ToByte(array2[4].Substring(j * 2, 2), 16);
						}
					}
					WriteApproved(hive, array2[2], array2[3], array3);
					list.Add("Ripristinato: " + array2[3] + " (" + array2[2] + ")");
					continue;
				}
			}
			catch (Exception ex)
			{
				list.Add("Errore su «" + text + "»: " + ex.Message);
			}
		}
		return list;
	}
}
