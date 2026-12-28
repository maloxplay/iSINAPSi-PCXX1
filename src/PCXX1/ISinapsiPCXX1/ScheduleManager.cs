using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;

namespace ISinapsiPCXX1;

internal static class ScheduleManager
{
	public static readonly List<ClientReport.ScheduleEvent> Events = new List<ClientReport.ScheduleEvent>();

	private static readonly SecurityIdentifier Admins = new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null);

	private static readonly SecurityIdentifier SystemSid = new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null);

	private static readonly SecurityIdentifier Users = new SecurityIdentifier(WellKnownSidType.BuiltinUsersSid, null);

	public static string StableDir => Pianificazione.StableDir(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData));

	public static string ReportDir => Path.Combine(StableDir, "Report");

	public static void Note(string op, string task, string detail)
	{
		lock (Events)
		{
			Events.Add(new ClientReport.ScheduleEvent
			{
				When = DateTime.Now,
				Operation = op,
				Task = task,
				Detail = detail
			});
		}
		try
		{
			FileLog.Write("Attività schedulate: " + op + " " + task + " - " + detail);
		}
		catch
		{
		}
	}

	public static string EnsureStableDir()
	{
		string directoryName = Path.GetDirectoryName(StableDir);
		string[] array = new string[2] { directoryName, StableDir };
		foreach (string text in array)
		{
			if (Directory.Exists(text))
			{
				if ((File.GetAttributes(text) & FileAttributes.ReparsePoint) != 0)
				{
					throw new UnauthorizedAccessException(text + " è un collegamento (reparse point): uso rifiutato per sicurezza.");
				}
				SecurityIdentifier securityIdentifier = Directory.GetAccessControl(text).GetOwner(typeof(SecurityIdentifier)) as SecurityIdentifier;
				if (securityIdentifier == null || (!securityIdentifier.Equals(Admins) && !securityIdentifier.Equals(SystemSid)))
				{
					if (text == directoryName)
					{
						Secure(text);
					}
					else
					{
						string text2 = text + ".nonsicura-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
						Directory.Move(text, text2);
						FileLog.Write("Cartella non sicura rinominata: " + text2);
					}
				}
			}
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			Secure(text);
		}
		Directory.CreateDirectory(Path.Combine(StableDir, "profili"));
		Directory.CreateDirectory(ReportDir);
		return StableDir;
	}

	private static void Secure(string dir)
	{
		DirectorySecurity directorySecurity = new DirectorySecurity();
		directorySecurity.SetOwner(Admins);
		directorySecurity.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
		directorySecurity.AddAccessRule(new FileSystemAccessRule(Admins, FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
		directorySecurity.AddAccessRule(new FileSystemAccessRule(SystemSid, FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
		directorySecurity.AddAccessRule(new FileSystemAccessRule(Users, FileSystemRights.ReadAndExecute, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
		Directory.SetAccessControl(dir, directorySecurity);
	}

	public static string PrepareExe(out string? warning)
	{
		warning = null;
		string location = Assembly.GetExecutingAssembly().Location;
		EnsureStableDir();
		string text = Path.Combine(StableDir, Path.GetFileName(location));
		if (string.Equals(Path.GetFullPath(location), Path.GetFullPath(text), StringComparison.OrdinalIgnoreCase))
		{
			return text;
		}
		try
		{
			if (!File.Exists(text) || !SameFile(location, text))
			{
				File.Copy(location, text, overwrite: true);
			}
		}
		catch (IOException ex) when (File.Exists(text))
		{
			warning = "Copia dell'eseguibile non aggiornata (in uso): resta la versione già presente. " + ex.Message;
		}
		return text;
	}

	private static bool SameFile(string a, string b)
	{
		SHA256 sha = SHA256.Create();
		try
		{
			return H(a).SequenceEqual(H(b));
		}
		finally
		{
			if (sha != null)
			{
				((IDisposable)sha).Dispose();
			}
		}
		byte[] H(string f)
		{
			using FileStream inputStream = File.OpenRead(f);
			return sha.ComputeHash(inputStream);
		}
	}

	public static string PrepareProfile(string profile, string taskName)
	{
		if (string.IsNullOrWhiteSpace(profile) || !profile.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
		{
			return profile;
		}
		EnsureStableDir();
		string text = Path.Combine(StableDir, "profili", Regex.Replace(taskName, "[^A-Za-z0-9_\\-]", "_") + ".json");
		if (!string.Equals(Path.GetFullPath(profile), Path.GetFullPath(text), StringComparison.OrdinalIgnoreCase))
		{
			File.Copy(profile, text, overwrite: true);
		}
		return text;
	}

	public static List<string> Save(Pianificazione.Job j, string? password, bool isNew)
	{
		List<string> list = new List<string>();
		EnsureStableDir();
		j.Exe = PrepareExe(out string warning);
		if (warning != null)
		{
			list.Add(warning);
		}
		if (j.Action == "profilo")
		{
			j.Profile = PrepareProfile(j.Profile, j.Name);
		}
		if (j.ReportDir == "")
		{
			j.ReportDir = ReportDir;
		}
		j.CreatedBy = AppPaths.Version;
		TaskSchedulerCom.Register(j, password);
		Note(isNew ? "creata" : "modificata", j.Name, Pianificazione.DescribeTrigger(j) + " · " + Pianificazione.ActionLabel(j.Action) + ((j.Profile != "") ? (" (" + j.Profile + ")") : "") + " · " + (j.IsSystem ? "SYSTEM" : j.Account));
		WriteEmergencyScript();
		return list;
	}

	public static void WriteEmergencyScript()
	{
		try
		{
			EnsureStableDir();
			IEnumerable<string> knownNames = from t in TaskSchedulerCom.List()
				where t.Managed
				select t.Name;
			File.WriteAllText(Path.Combine(StableDir, "Rimuovi-attivita-iSINAPSi.cmd"), Pianificazione.EmergencyScript(knownNames, StableDir), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch (Exception ex)
		{
			FileLog.Write("Script di emergenza non scritto: " + ex.Message);
		}
	}

	public static void Remove(string name)
	{
		TaskSchedulerCom.Delete(name);
		Note("rimossa", name, "");
	}

	public static List<string> RemoveAll()
	{
		List<string> list = new List<string>();
		foreach (FixedTask item in from t in TaskSchedulerCom.List()
			where t.Managed
			select t)
		{
			try
			{
				Remove(item.Name);
				list.Add("Rimossa: " + item.Name);
			}
			catch (Exception ex)
			{
				list.Add("Non rimossa: " + item.Name + " (" + ex.Message + ")");
			}
		}
		list.AddRange(CleanupStableDir());
		return list;
	}

	public static List<string> RemoveOrphans()
	{
		List<string> list = new List<string>();
		foreach (FixedTask item in from t in TaskSchedulerCom.List()
			where t.Managed && t.ExeMissing
			select t)
		{
			try
			{
				TaskSchedulerCom.Delete(item.Name);
				Note("rimossa (orfana)", item.Name, "eseguibile mancante: " + item.Job.Exe);
				list.Add("Rimossa attività orfana: " + item.Name + " (" + item.Job.Exe + ")");
			}
			catch (Exception ex)
			{
				list.Add("Non rimossa: " + item.Name + " (" + ex.Message + ")");
			}
		}
		if (list.Count == 0)
		{
			list.Add("Nessuna attività orfana.");
		}
		WriteEmergencyScript();
		return list;
	}

	public static List<string> CleanupStableDir()
	{
		List<string> list = new List<string>();
		List<FixedTask> list2 = TaskSchedulerCom.List();
		if (list2.Count == 0)
		{
			try
			{
				TaskSchedulerCom.DeleteFolderIfEmpty();
				list.Add("Cartella \\iSINAPSi\\PCXX1 dell'Utilità di pianificazione rimossa.");
			}
			catch
			{
			}
		}
		if (!Directory.Exists(StableDir))
		{
			return list;
		}
		if (Pianificazione.StableDirInUse(StableDir, list2.Select((FixedTask r) => (Exe: r.Job.Exe, Arguments: r.Job.Arguments))))
		{
			WriteEmergencyScript();
			list.Add("La cartella " + StableDir + " resta: altre attività la usano.");
			return list;
		}
		if (RemovalPolicy.IsUnder(Assembly.GetExecutingAssembly().Location, StableDir))
		{
			list.Add("La cartella " + StableDir + " resta: questa copia di PCXX1 è in esecuzione da lì.");
			return list;
		}
		try
		{
			Directory.Delete(StableDir, recursive: true);
			Note("rimossa cartella", StableDir, "nessuna attività la usa più");
			list.Add("Cartella rimossa: " + StableDir);
			string directoryName = Path.GetDirectoryName(StableDir);
			if (Directory.Exists(directoryName) && !Directory.EnumerateFileSystemEntries(directoryName).Any())
			{
				Directory.Delete(directoryName);
			}
		}
		catch (Exception ex)
		{
			list.Add("Cartella non rimossa: " + StableDir + " (" + ex.Message + ")");
		}
		return list;
	}
}
