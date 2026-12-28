using System;
using System.IO;
using System.Reflection;
using System.Security.AccessControl;
using System.Security.Principal;

namespace ISinapsiPCXX1;

internal static class AppPaths
{
	public const bool IsPortable = true;

	public const string Edition = "Portable";

#if LITE
	public const bool IsLite = true;

	public const string Flavor = "Lite";

	public const string FolderName = "iSINAPSi-PCXX1-Lite";

	public const string LegacyFolderName = "PCTOOLS-iSINAPSi";

	public const string ProductName = "iSINAPSi PCXX1 Lite";
#else
	public const bool IsLite = false;

	public const string Flavor = "Pro";

	public const string FolderName = "iSINAPSi-PCXX1-Pro";

	public const string LegacyFolderName = "PCTOOLS-iSINAPSi";

	public const string ProductName = "iSINAPSi PCXX1 Pro";
#endif

	private static readonly SecurityIdentifier Admins = new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null);

	private static readonly SecurityIdentifier LocalSystem = new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null);

	private static readonly SecurityIdentifier TrustedInstaller = new SecurityIdentifier("S-1-5-80-956008885-3418522649-1831038044-1853292631-2271478464");

	private static readonly object BinLock = new object();

	public static string ExeDir { get; } = AppDomain.CurrentDomain.BaseDirectory;


	public static string DataDir { get; private set; } = "";


	public static string LogDir => Path.Combine(DataDir, "Log");

	public static string ReportDir { get; private set; } = "";


	public static string BackupDir => Path.Combine(DataDir, "Backup");

	public static string ProgramDataRoot => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), FolderName);

	public static string BinDir => Path.Combine(ProgramDataRoot, "bin");

	public static string MigrationNote { get; private set; } = "";


	private static string LegacyRoot => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "PCTOOLS-iSINAPSi");

	public static string Version
	{
		get
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			string text = executingAssembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
			if (!string.IsNullOrWhiteSpace(text))
			{
				return text.Split(new char[1] { '+' })[0];
			}
			Version version = executingAssembly.GetName().Version;
			if (!(version == null))
			{
				return $"{version.Major}.{version.Minor}.{version.Build}";
			}
			return "1.4.0";
		}
	}

	public static string EnsureSecureBinDir()
	{
		lock (BinLock)
		{
			string programDataRoot = ProgramDataRoot;
			Directory.CreateDirectory(programDataRoot);
			if (IsReparsePoint(programDataRoot))
			{
				throw new UnauthorizedAccessException("La cartella " + programDataRoot + " è un collegamento (reparse point): uso rifiutato per sicurezza.");
			}
			SecurityIdentifier sid = OwnerOf(programDataRoot);
			if (!IsTrusted(sid))
			{
				try
				{
					DirectorySecurity directorySecurity = new DirectorySecurity();
					directorySecurity.SetOwner(Admins);
					directorySecurity.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
					directorySecurity.AddAccessRule(Full(Admins));
					directorySecurity.AddAccessRule(Full(LocalSystem));
					directorySecurity.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinUsersSid, null), FileSystemRights.ReadAndExecute, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
					Directory.SetAccessControl(programDataRoot, directorySecurity);
				}
				catch (Exception ex)
				{
					throw new UnauthorizedAccessException("La cartella " + programDataRoot + " appartiene a " + Name(sid) + " e non può essere messa in sicurezza: eliminarla o correggerne i permessi prima di usare gli strumenti. " + ex.Message);
				}
				if (!IsTrusted(OwnerOf(programDataRoot)))
				{
					throw new UnauthorizedAccessException("Impossibile impostare Administrators come proprietario di " + programDataRoot + ".");
				}
			}
			string binDir = BinDir;
			if (Directory.Exists(binDir) && !IsSecureBin(binDir))
			{
				string text = binDir + ".nonsicura-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + "-" + Guid.NewGuid().ToString("N").Substring(0, 6);
				Directory.Move(binDir, text);
				FileLog.Write("Cartella bin con permessi non conformi rinominata in " + text);
			}
			if (!Directory.Exists(binDir))
			{
				DirectorySecurity directorySecurity2 = new DirectorySecurity();
				directorySecurity2.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
				directorySecurity2.AddAccessRule(Full(Admins));
				directorySecurity2.AddAccessRule(Full(LocalSystem));
				Directory.CreateDirectory(binDir, directorySecurity2);
			}
			if (!IsSecureBin(binDir))
			{
				throw new UnauthorizedAccessException("La cartella " + binDir + " non ha i permessi attesi (solo Administrators e SYSTEM): operazione annullata.");
			}
			return binDir;
		}
	}

	public static string EnsureSecureDataSubDir(string name)
	{
		string directoryName = Path.GetDirectoryName(EnsureSecureBinDir());
		lock (BinLock)
		{
			string text = Path.Combine(directoryName, name);
			if (Directory.Exists(text) && !IsSecureBin(text))
			{
				string text2 = text + ".nonsicura-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + "-" + Guid.NewGuid().ToString("N").Substring(0, 6);
				Directory.Move(text, text2);
				FileLog.Write("Cartella " + name + " con permessi non conformi rinominata in " + text2);
			}
			if (!Directory.Exists(text))
			{
				DirectorySecurity directorySecurity = new DirectorySecurity();
				directorySecurity.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
				directorySecurity.AddAccessRule(Full(Admins));
				directorySecurity.AddAccessRule(Full(LocalSystem));
				Directory.CreateDirectory(text, directorySecurity);
			}
			if (!IsSecureBin(text))
			{
				throw new UnauthorizedAccessException("La cartella " + text + " non ha i permessi attesi (solo Administrators e SYSTEM): operazione annullata.");
			}
			return text;
		}
	}

	public static string EnsureSecureBinSubDir(string name)
	{
		string text = Path.Combine(EnsureSecureBinDir(), name);
		Directory.CreateDirectory(text);
		if (IsReparsePoint(text) || !IsTrusted(OwnerOf(text)) || !OnlyTrustedAces(Directory.GetAccessControl(text)))
		{
			throw new UnauthorizedAccessException("La cartella " + text + " non ha i permessi attesi: operazione annullata.");
		}
		return text;
	}

	private static FileSystemAccessRule Full(SecurityIdentifier sid)
	{
		return new FileSystemAccessRule(sid, FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow);
	}

	private static bool IsSecureBin(string dir)
	{
		if (IsReparsePoint(dir))
		{
			return false;
		}
		DirectorySecurity accessControl = Directory.GetAccessControl(dir, AccessControlSections.Access | AccessControlSections.Owner);
		if (!accessControl.AreAccessRulesProtected)
		{
			return false;
		}
		if (!IsTrusted(accessControl.GetOwner(typeof(SecurityIdentifier)) as SecurityIdentifier))
		{
			return false;
		}
		return OnlyTrustedAces(accessControl);
	}

	private static bool OnlyTrustedAces(DirectorySecurity ds)
	{
		bool result = false;
		foreach (FileSystemAccessRule accessRule in ds.GetAccessRules(includeExplicit: true, includeInherited: true, typeof(SecurityIdentifier)))
		{
			if (accessRule.AccessControlType != AccessControlType.Deny)
			{
				SecurityIdentifier securityIdentifier = accessRule.IdentityReference as SecurityIdentifier;
				if (securityIdentifier == null || (!securityIdentifier.Equals(Admins) && !securityIdentifier.Equals(LocalSystem)))
				{
					return false;
				}
				result = true;
			}
		}
		return result;
	}

	private static SecurityIdentifier? OwnerOf(string dir)
	{
		return Directory.GetAccessControl(dir, AccessControlSections.Owner).GetOwner(typeof(SecurityIdentifier)) as SecurityIdentifier;
	}

	private static bool IsTrusted(SecurityIdentifier? sid)
	{
		if (sid != null)
		{
			if (!sid.Equals(Admins) && !sid.Equals(LocalSystem))
			{
				return sid.Equals(TrustedInstaller);
			}
			return true;
		}
		return false;
	}

	private static bool IsReparsePoint(string path)
	{
		return (File.GetAttributes(path) & FileAttributes.ReparsePoint) == FileAttributes.ReparsePoint;
	}

	private static string Name(SecurityIdentifier? sid)
	{
		if (sid == null)
		{
			return "?";
		}
		try
		{
			return sid.Translate(typeof(NTAccount)).Value;
		}
		catch
		{
			return sid.Value;
		}
	}

	private static void MigrateLegacy(string oldDir, string newDir)
	{
		try
		{
			if (!Directory.Exists(newDir) && Directory.Exists(oldDir) && !IsReparsePoint(oldDir))
			{
				Directory.Move(oldDir, newDir);
				MigrationNote = MigrationNote + "Dati della versione precedente spostati in " + newDir + ". ";
			}
		}
		catch (Exception ex)
		{
			MigrationNote = MigrationNote + "Dati della versione precedente non spostati (" + ex.GetType().Name + "): restano nella cartella della versione precedente. ";
		}
	}

	public static void Init()
	{
		MigrateLegacy(LegacyRoot, ProgramDataRoot);
		MigrateLegacy(Path.Combine(ExeDir, "PCTOOLS-iSINAPSi-Dati"), Path.Combine(ExeDir, FolderName + "-Dati"));
		string text = Path.Combine(ExeDir, FolderName + "-Dati");
		DataDir = (IsWritable(text) ? text : ProgramDataRoot);
		ReportDir = Path.Combine(DataDir, "Report");
		string[] array = new string[4] { DataDir, LogDir, ReportDir, BackupDir };
		foreach (string path in array)
		{
			try
			{
				Directory.CreateDirectory(path);
			}
			catch
			{
			}
		}
	}

	private static bool IsWritable(string dir)
	{
		try
		{
			Directory.CreateDirectory(dir);
			string path = Path.Combine(dir, ".scrittura_" + Guid.NewGuid().ToString("N"));
			File.WriteAllText(path, "ok");
			File.Delete(path);
			return true;
		}
		catch
		{
			return false;
		}
	}
}
