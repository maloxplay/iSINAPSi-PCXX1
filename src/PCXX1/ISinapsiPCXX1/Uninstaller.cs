using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.Win32;

namespace ISinapsiPCXX1;

internal static class Uninstaller
{
	public sealed class Session
	{
		public string Dir = "";

		public string Title = "";

		public long Bytes;

		public int Items;

		public bool Restored;

		public override string ToString()
		{
			return string.Format("{0}  ({1} elementi, {2}){3}", Path.GetFileName(Dir), Items, DiskSpace.Fmt(Bytes), Restored ? "  - già ripristinata" : "");
		}
	}

	[CompilerGenerated]
	private sealed class _003CSafeDirs_003Ed__23 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private string root;

		public string _003C_003E3__root;

		private List<string>.Enumerator _003C_003E7__wrap1;

		string IEnumerator<string>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CSafeDirs_003Ed__23(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 1)
			{
				try
				{
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			}
			_003C_003E7__wrap1 = default(List<string>.Enumerator);
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			try
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
				{
					_003C_003E1__state = -1;
					List<string> list;
					try
					{
						list = Directory.EnumerateDirectories(root).ToList();
					}
					catch
					{
						return false;
					}
					_003C_003E7__wrap1 = list.GetEnumerator();
					_003C_003E1__state = -3;
					break;
				}
				case 1:
					_003C_003E1__state = -3;
					break;
				}
				while (_003C_003E7__wrap1.MoveNext())
				{
					string current = _003C_003E7__wrap1.Current;
					bool flag;
					try
					{
						flag = (File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0;
					}
					catch
					{
						continue;
					}
					if (!flag)
					{
						_003C_003E2__current = current;
						_003C_003E1__state = 1;
						return true;
					}
				}
				_003C_003Em__Finally1();
				_003C_003E7__wrap1 = default(List<string>.Enumerator);
				return false;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap1).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			_003CSafeDirs_003Ed__23 _003CSafeDirs_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CSafeDirs_003Ed__ = this;
			}
			else
			{
				_003CSafeDirs_003Ed__ = new _003CSafeDirs_003Ed__23(0);
			}
			_003CSafeDirs_003Ed__.root = _003C_003E3__root;
			return _003CSafeDirs_003Ed__;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<string>)this).GetEnumerator();
		}
	}

	private static readonly string Win = Environment.GetFolderPath(Environment.SpecialFolder.Windows);

	private static readonly Regex RuntimeName = new Regex("(?i)\\b(microsoft visual c\\+\\+|visual c\\+\\+ \\d{4}|\\.net (framework|runtime|desktop runtime|core)|microsoft \\.net|asp\\.net core|windows (sdk|driver kit|software development kit)|directx|vcredist|microsoft update health|update for windows|security update|hotfix|driver|chipset|windows (10|11) |microsoft edge( webview2)?|microsoft office click-to-run|intel\\(r\\) (management|graphics|serial)|nvidia (graphics|physx|hd audio)|realtek|amd (software|chipset))\\b");

	private static readonly string[] GenericWords = new string[34]
	{
		"the", "and", "for", "with", "software", "update", "version", "edition", "setup", "installer",
		"program", "tools", "tool", "free", "pro", "plus", "inc", "ltd", "llc", "gmbh",
		"corp", "corporation", "company", "limited", "srl", "spa", "x64", "x86", "64-bit", "32-bit",
		"bit", "client", "app", "windows"
	};

	public const string FirewallRulesKey = "SYSTEM\\CurrentControlSet\\Services\\SharedAccess\\Parameters\\FirewallPolicy\\FirewallRules";

	private static string Pf => Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);

	private static string Pf86 => Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);

	private static string PData => Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);

	public static RemovalPolicy.Env CurrentEnv => new RemovalPolicy.Env
	{
		Windows = Win,
		ProgramFiles = Pf,
		ProgramFilesX86 = ((Pf86 == "") ? Pf : Pf86),
		ProgramData = PData,
		Users = (Path.GetDirectoryName(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)) ?? "C:\\Users"),
		CommonFiles = Environment.GetFolderPath(Environment.SpecialFolder.CommonProgramFiles),
		CommonFilesX86 = Environment.GetFolderPath(Environment.SpecialFolder.CommonProgramFilesX86),
		SelfDir = AppDomain.CurrentDomain.BaseDirectory
	};

	public static string QuarantineRoot => Path.Combine(AppPaths.ProgramDataRoot, "Quarantena");

	public static bool IsProtectedPath(string path)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			return true;
		}
		string full;
		try
		{
			full = Path.GetFullPath(path).TrimEnd(new char[1] { '\\' });
		}
		catch
		{
			return true;
		}
		bool Equal(string root)
		{
			if (!string.IsNullOrEmpty(root))
			{
				return full.Equals(root.TrimEnd(new char[1] { '\\' }), StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
		bool Under(string root)
		{
			if (!string.IsNullOrEmpty(root))
			{
				if (!full.Equals(root.TrimEnd(new char[1] { '\\' }), StringComparison.OrdinalIgnoreCase))
				{
					return full.StartsWith(root.TrimEnd(new char[1] { '\\' }) + "\\", StringComparison.OrdinalIgnoreCase);
				}
				return true;
			}
			return false;
		}
		if (full.Length <= 3)
		{
			return true;
		}
		if (Under(Win))
		{
			return true;
		}
		string[] array = new string[13]
		{
			Pf,
			Pf86,
			PData,
			Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
			Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
			Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
			Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu),
			Environment.GetFolderPath(Environment.SpecialFolder.StartMenu),
			Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms),
			Environment.GetFolderPath(Environment.SpecialFolder.Programs),
			Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
			Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory),
			Path.GetDirectoryName(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)) ?? ""
		};
		for (int i = 0; i < array.Length; i++)
		{
			if (Equal(array[i]))
			{
				return true;
			}
		}
		string @object = full.ToLowerInvariant();
		if (new string[17]
		{
			"\\common files\\microsoft shared",
			"\\windowsapps",
			"\\microsoft\\windows",
			"\\windows defender",
			"\\windows nt",
			"\\windows kits",
			"\\reference assemblies",
			"\\dotnet",
			"\\microsoft.net",
			"\\driverstore",
			"\\microsoft\\edge\\application",
			"\\packages\\microsoft.",
			"\\" + "PCTOOLS-iSINAPSi".ToLowerInvariant(),
			"\\" + "PCTOOLS-iSINAPSi".Replace("-", " ").ToLowerInvariant(),
			"\\isinapsi-pcxx1",
			"\\isinapsi pcxx1",
			"\\microsoft visual studio\\shared"
		}.Any(@object.Contains))
		{
			return true;
		}
		if (Path.DirectorySeparatorChar == '\\' && RemovalPolicy.IsBlacklisted(full, CurrentEnv))
		{
			return true;
		}
		array = new string[2]
		{
			Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
			Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)
		};
		foreach (string path2 in array)
		{
			string[] array2 = new string[4] { "Microsoft", "Temp", "Packages", "Programs" };
			foreach (string path3 in array2)
			{
				if (Equal(Path.Combine(path2, path3)))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static void MarkProtected(InstalledApp a)
	{
		if (RuntimeName.IsMatch(a.Name))
		{
			a.Protected = true;
			a.ProtectedReason = "runtime, driver o componente di sistema";
		}
		else if (a.Publisher.StartsWith("Microsoft", StringComparison.OrdinalIgnoreCase) && Regex.IsMatch(a.Name, "(?i)windows|runtime|redistributable|update|webview|\\.net"))
		{
			a.Protected = true;
			a.ProtectedReason = "componente Microsoft condiviso";
		}
		else if (a.Name.IndexOf("PCXX1", StringComparison.OrdinalIgnoreCase) >= 0 || a.Name.IndexOf("PCTOOLS", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			a.Protected = true;
			a.ProtectedReason = "questa app (usare il suo disinstallatore)";
		}
	}

	public static List<InstalledApp> ListPrograms()
	{
		List<InstalledApp> list = new List<InstalledApp>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		(RegistryHive, RegistryView)[] array = new(RegistryHive, RegistryView)[3]
		{
			(RegistryHive.LocalMachine, RegistryView.Registry64),
			(RegistryHive.LocalMachine, RegistryView.Registry32),
			(RegistryHive.CurrentUser, RegistryView.Default)
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (registryHive, registryView) = array[i];
			if (registryView == RegistryView.Registry64 && !Environment.Is64BitOperatingSystem)
			{
				continue;
			}
			try
			{
				using RegistryKey registryKey = RegistryKey.OpenBaseKey(registryHive, registryView);
				using RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall");
				if (registryKey2 == null)
				{
					continue;
				}
				string[] subKeyNames = registryKey2.GetSubKeyNames();
				foreach (string text in subKeyNames)
				{
					using RegistryKey registryKey3 = registryKey2.OpenSubKey(text);
					if (registryKey3 == null)
					{
						continue;
					}
					string text2 = ((registryKey3.GetValue("DisplayName") as string) ?? "").Trim();
					if (text2 == "" || Convert.ToInt32(registryKey3.GetValue("SystemComponent") ?? ((object)0)) == 1 || registryKey3.GetValue("ParentKeyName") != null)
					{
						continue;
					}
					string text3 = (registryKey3.GetValue("ReleaseType") as string) ?? "";
					if (text3.IndexOf("Update", StringComparison.OrdinalIgnoreCase) >= 0 || text3.IndexOf("Hotfix", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						continue;
					}
					string text4 = ((registryKey3.GetValue("UninstallString") as string) ?? "").Trim();
					if (!(text4 == ""))
					{
						InstalledApp installedApp = new InstalledApp();
						installedApp.Name = text2;
						installedApp.Publisher = ((registryKey3.GetValue("Publisher") as string) ?? "").Trim();
						installedApp.Version = ((registryKey3.GetValue("DisplayVersion") as string) ?? "").Trim();
						installedApp.InstallLocation = ((registryKey3.GetValue("InstallLocation") as string) ?? "").Trim().Trim(new char[1] { '"' });
						installedApp.UninstallString = text4;
						installedApp.QuietUninstallString = ((registryKey3.GetValue("QuietUninstallString") as string) ?? "").Trim();
						installedApp.Hive = registryHive;
						installedApp.View = registryView;
						installedApp.SubKey = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\" + text;
						InstalledApp installedApp2 = installedApp;
						try
						{
							installedApp2.SizeKb = Convert.ToInt64(registryKey3.GetValue("EstimatedSize") ?? ((object)0));
						}
						catch
						{
						}
						if (hashSet.Add(installedApp2.Name + "|" + installedApp2.Version + "|" + installedApp2.Publisher))
						{
							MarkProtected(installedApp2);
							list.Add(installedApp2);
						}
					}
				}
			}
			catch
			{
			}
		}
		return list.OrderBy<InstalledApp, string>((InstalledApp a) => a.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
	}

	public static (string exe, string args) SplitCommand(string cmd)
	{
		cmd = cmd.Trim();
		Match match = Regex.Match(cmd, "(?i)^\\s*\"?(?:[a-z]:\\\\[^\"]*\\\\)?msiexec(?:\\.exe)?\"?\\s+(.*)$");
		if (match.Success)
		{
			string item = Regex.Replace(match.Groups[1].Value, "(?i)/I\\s*(\\{[0-9A-F-]{36}\\})", "/X$1");
			return (exe: ProcessRunner.Sys32("msiexec.exe"), args: item);
		}
		if (cmd.StartsWith("\""))
		{
			int num = cmd.IndexOf('"', 1);
			if (num > 1)
			{
				return (exe: cmd.Substring(1, num - 1), args: cmd.Substring(num + 1).Trim());
			}
		}
		Match match2 = Regex.Match(cmd, "(?i)^(.+?\\.exe)(\\s+.*)?$");
		if (match2.Success)
		{
			return (exe: match2.Groups[1].Value, args: match2.Groups[2].Value.Trim());
		}
		return (exe: cmd, args: "");
	}

	public static bool UninstallKeyExists(InstalledApp app)
	{
		if (app.IsStore || app.SubKey == "")
		{
			return false;
		}
		try
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(app.Hive, app.View);
			using RegistryKey registryKey2 = registryKey.OpenSubKey(app.SubKey);
			return registryKey2 != null;
		}
		catch
		{
			return false;
		}
	}

	public static bool IsMsiCommand(string exe)
	{
		return Path.GetFileName(exe ?? "").Equals("msiexec.exe", StringComparison.OrdinalIgnoreCase);
	}

	public static string Normalize(string s)
	{
		return Regex.Replace((s ?? "").ToLowerInvariant(), "[^a-z0-9]", "");
	}

	public static string PublisherCore(string p)
	{
		p = Regex.Replace(p ?? "", "(?i)[,.]?\\s*\\b(inc|ltd|llc|gmbh|corp|corporation|co|company|limited|s\\.?r\\.?l|s\\.?p\\.?a|ag|bv|sa|oy|ab)\\b\\.?", "");
		return p.Trim(' ', ',', '.');
	}

	public static string NameCore(string n)
	{
		n = Regex.Replace(n ?? "", "\\(.*?\\)", " ");
		n = Regex.Replace(n, "(?i)\\b(v?\\d+([.\\-_]\\d+)*|x64|x86|64-bit|32-bit|amd64)\\b", " ");
		return Regex.Replace(n, "\\s+", " ").Trim(' ', '-');
	}

	public static List<Leftover> Scan(InstalledApp app, bool allProfiles, Action<string>? progress = null, IEnumerable<InstalledApp>? others = null)
	{
		InstalledApp app2 = app;
		List<Leftover> res = new List<Leftover>();
		HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		string text = NameCore(app2.Name);
		string text2 = Normalize(text);
		string text3 = Normalize(PublisherCore(app2.Publisher));
		if (text2.Length < 3)
		{
			text2 = Normalize(app2.Name);
		}
		List<string> list = (from t in Regex.Split(text.ToLowerInvariant(), "[^a-z0-9]+")
			where t.Length >= 4 && !GenericWords.Contains(t)
			select t).ToList();
		string text4 = app2.InstallLocation;
		if (text4 != "" && !Directory.Exists(text4))
		{
			text4 = "";
		}
		progress?.Invoke("Cartella di installazione...");
		if (app2.InstallLocation != "" && Directory.Exists(app2.InstallLocation) && !IsProtectedPath(app2.InstallLocation))
		{
			Add(new Leftover
			{
				Type = Leftover.Kind.Cartella,
				Path = Path.GetFullPath(app2.InstallLocation),
				Safe = true,
				Reason = "cartella di installazione indicata dal programma"
			});
		}
		if (app2.IsStore && app2.PackageFamilyName != "")
		{
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Packages", app2.PackageFamilyName);
			if (Directory.Exists(path))
			{
				Add(new Leftover
				{
					Type = Leftover.Kind.Cartella,
					Path = path,
					Safe = true,
					Reason = "dati dell'app dello Store (nome del pacchetto)"
				});
			}
		}
		progress?.Invoke("Cartelle in Program Files, ProgramData e AppData...");
		List<string> list2 = new List<string>
		{
			Pf,
			Pf86,
			PData,
			Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
			Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
			Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs"),
			Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "AppData", "LocalLow"),
			Environment.GetFolderPath(Environment.SpecialFolder.CommonProgramFiles),
			Environment.GetFolderPath(Environment.SpecialFolder.CommonProgramFilesX86)
		};
		if (allProfiles)
		{
			string directoryName = Path.GetDirectoryName(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));
			if (directoryName != null && Directory.Exists(directoryName))
			{
				foreach (string item in SafeDirs(directoryName))
				{
					if (!item.Equals(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), StringComparison.OrdinalIgnoreCase))
					{
						list2.Add(Path.Combine(item, "AppData", "Roaming"));
						list2.Add(Path.Combine(item, "AppData", "Local"));
						list2.Add(Path.Combine(item, "AppData", "LocalLow"));
					}
				}
			}
		}
		foreach (string item2 in list2.Where((string r) => !string.IsNullOrEmpty(r) && Directory.Exists(r)).Distinct<string>(StringComparer.OrdinalIgnoreCase))
		{
			foreach (string item3 in SafeDirs(item2))
			{
				string k = Normalize(Path.GetFileName(item3));
				if (k == "")
				{
					continue;
				}
				if (k == text2)
				{
					if (!IsProtectedPath(item3))
					{
						Add(new Leftover
						{
							Type = Leftover.Kind.Cartella,
							Path = item3,
							Safe = true,
							Reason = "nome della cartella = nome del programma"
						});
					}
				}
				else if (text3.Length >= 3 && k == text3)
				{
					foreach (string item4 in SafeDirs(item3))
					{
						if (Normalize(Path.GetFileName(item4)) == text2 && !IsProtectedPath(item4))
						{
							Add(new Leftover
							{
								Type = Leftover.Kind.Cartella,
								Path = item4,
								Safe = true,
								Reason = "cartella del produttore\\nome del programma"
							});
						}
					}
					if (!IsProtectedPath(item3))
					{
						Add(new Leftover
						{
							Type = Leftover.Kind.Cartella,
							Path = item3,
							Safe = false,
							Reason = "cartella del produttore: può contenere altri suoi programmi"
						});
					}
				}
				else if (list.Count > 0 && list.Any((string t) => k.Contains(t)) && !IsProtectedPath(item3))
				{
					Add(new Leftover
					{
						Type = Leftover.Kind.Cartella,
						Path = item3,
						Safe = false,
						Reason = "nome simile (" + string.Join(", ", list.Where((string t) => k.Contains(t))) + ")"
					});
				}
			}
		}
		progress?.Invoke("Registro...");
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
		{
			"Microsoft", "Classes", "Policies", "Wow6432Node", "Clients", "RegisteredApplications", "Windows", "Intel", "Khronos", "ODBC",
			"Setup", "WOW6432Node", "Mozilla", "Google", "Wow"
		};
		(RegistryHive, RegistryView)[] array = new(RegistryHive, RegistryView)[3]
		{
			(RegistryHive.LocalMachine, RegistryView.Registry64),
			(RegistryHive.LocalMachine, RegistryView.Registry32),
			(RegistryHive.CurrentUser, RegistryView.Default)
		};
		for (int m = 0; m < array.Length; m++)
		{
			var (registryHive, registryView) = array[m];
			if (registryView == RegistryView.Registry64 && !Environment.Is64BitOperatingSystem)
			{
				continue;
			}
			try
			{
				using RegistryKey registryKey = RegistryKey.OpenBaseKey(registryHive, registryView);
				using RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE");
				if (registryKey2 == null)
				{
					continue;
				}
				string text5 = ((registryHive == RegistryHive.LocalMachine) ? "HKLM" : "HKCU");
				string text6 = ((registryHive == RegistryHive.LocalMachine && registryView == RegistryView.Registry32) ? "\\WOW6432Node" : "");
				string[] subKeyNames = registryKey2.GetSubKeyNames();
				foreach (string text7 in subKeyNames)
				{
					if (hashSet.Contains(text7))
					{
						continue;
					}
					string j = Normalize(text7);
					if (j == text2)
					{
						Add(new Leftover
						{
							Type = Leftover.Kind.Registro,
							Hive = registryHive,
							View = registryView,
							SubKey = "SOFTWARE\\" + text7,
							Path = text5 + "\\SOFTWARE" + text6 + "\\" + text7,
							Safe = true,
							Reason = "chiave con il nome del programma"
						});
					}
					else if (text3.Length >= 3 && j == text3)
					{
						using RegistryKey registryKey3 = registryKey2.OpenSubKey(text7);
						string[] array2 = registryKey3?.GetSubKeyNames() ?? new string[0];
						string[] array3 = array2;
						foreach (string text8 in array3)
						{
							if (Normalize(text8) == text2)
							{
								Add(new Leftover
								{
									Type = Leftover.Kind.Registro,
									Hive = registryHive,
									View = registryView,
									SubKey = "SOFTWARE\\" + text7 + "\\" + text8,
									Path = text5 + "\\SOFTWARE" + text6 + "\\" + text7 + "\\" + text8,
									Safe = true,
									Reason = "produttore\\nome del programma"
								});
							}
						}
						Add(new Leftover
						{
							Type = Leftover.Kind.Registro,
							Hive = registryHive,
							View = registryView,
							SubKey = "SOFTWARE\\" + text7,
							Path = text5 + "\\SOFTWARE" + text6 + "\\" + text7,
							Safe = false,
							Reason = $"chiave del produttore ({array2.Length} sottochiavi): può riguardare altri suoi programmi"
						});
					}
					else if (list.Count > 0 && list.Any((string t) => j.Contains(t)))
					{
						Add(new Leftover
						{
							Type = Leftover.Kind.Registro,
							Hive = registryHive,
							View = registryView,
							SubKey = "SOFTWARE\\" + text7,
							Path = text5 + "\\SOFTWARE" + text6 + "\\" + text7,
							Safe = false,
							Reason = "nome simile"
						});
					}
				}
			}
			catch
			{
			}
		}
		if (!app2.IsStore && app2.SubKey != "")
		{
			try
			{
				using RegistryKey registryKey4 = RegistryKey.OpenBaseKey(app2.Hive, app2.View);
				using RegistryKey registryKey5 = registryKey4.OpenSubKey(app2.SubKey);
				if (registryKey5 != null)
				{
					Add(new Leftover
					{
						Type = Leftover.Kind.Registro,
						Hive = app2.Hive,
						View = app2.View,
						SubKey = app2.SubKey,
						Path = app2.KeyPath,
						Safe = false,
						Reason = "voce di disinstallazione ancora presente: il disinstallatore potrebbe non essere terminato"
					});
				}
			}
			catch
			{
			}
		}
		progress?.Invoke("Servizi...");
		try
		{
			using RegistryKey registryKey6 = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Default);
			using RegistryKey registryKey7 = registryKey6.OpenSubKey("SYSTEM\\CurrentControlSet\\Services");
			if (registryKey7 != null)
			{
				string[] subKeyNames = registryKey7.GetSubKeyNames();
				foreach (string text9 in subKeyNames)
				{
					using RegistryKey registryKey8 = registryKey7.OpenSubKey(text9);
					string text10 = (registryKey8?.GetValue("ImagePath") as string) ?? "";
					if (!(text10 == ""))
					{
						int num2;
						try
						{
							num2 = Convert.ToInt32(registryKey8?.GetValue("Type") ?? ((object)0));
						}
						catch
						{
							num2 = 0;
						}
						bool flag = num2 == 1 || num2 == 2;
						string text11 = (registryKey8?.GetValue("DisplayName") as string) ?? text9;
						bool flag2 = text4 != "" && text10.IndexOf(text4.TrimEnd(new char[1] { '\\' }), StringComparison.OrdinalIgnoreCase) >= 0;
						bool flag3 = text2.Length >= 4 && (Normalize(text9) == text2 || Normalize(text11) == text2);
						bool flag4 = text10.IndexOf("\\Windows\\", StringComparison.OrdinalIgnoreCase) >= 0 || text10.StartsWith("\\SystemRoot", StringComparison.OrdinalIgnoreCase) || text10.IndexOf("system32", StringComparison.OrdinalIgnoreCase) >= 0;
						if (flag && (flag2 || flag3))
						{
							Add(new Leftover
							{
								Type = Leftover.Kind.Driver,
								Path = text9,
								Detail = text10,
								Hive = RegistryHive.LocalMachine,
								View = RegistryView.Default,
								SubKey = "SYSTEM\\CurrentControlSet\\Services\\" + text9,
								Safe = false,
								Reason = "driver «" + text11 + "»: si elimina solo la registrazione, il file resta; verificare che nessun altro programma lo usi"
							});
						}
						else if (!flag && !flag4 && (flag2 || flag3))
						{
							Add(new Leftover
							{
								Type = Leftover.Kind.Servizio,
								Path = text9,
								Detail = text10,
								Hive = RegistryHive.LocalMachine,
								View = RegistryView.Default,
								SubKey = "SYSTEM\\CurrentControlSet\\Services\\" + text9,
								Safe = flag2,
								Reason = (flag2 ? ("servizio «" + text11 + "» con l'eseguibile nella cartella del programma") : ("servizio «" + text11 + "» con il nome del programma (eseguibile altrove)"))
							});
						}
					}
				}
			}
		}
		catch
		{
		}
		progress?.Invoke("Attività pianificate...");
		string text12 = Path.Combine(Environment.SystemDirectory, "Tasks");
		try
		{
			foreach (string item5 in Directory.EnumerateFiles(text12, "*", SearchOption.AllDirectories))
			{
				string text13 = item5.Substring(text12.Length).Replace('/', '\\');
				if (text13.StartsWith("\\Microsoft\\", StringComparison.OrdinalIgnoreCase) || text13.StartsWith("\\iSINAPSi\\", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				string text14 = "";
				try
				{
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(item5);
					foreach (XmlNode item6 in xmlDocument.GetElementsByTagName("Command"))
					{
						text14 = text14 + item6.InnerText + " ";
					}
				}
				catch
				{
					continue;
				}
				string text15 = Normalize(Path.GetFileName(item5));
				if ((text4 != "" && text14.IndexOf(text4.TrimEnd(new char[1] { '\\' }), StringComparison.OrdinalIgnoreCase) >= 0) || (text2.Length >= 4 && text15.Contains(text2)))
				{
					Add(new Leftover
					{
						Type = Leftover.Kind.Attivita,
						Path = text13,
						Detail = item5 + " | " + text14.Trim(),
						Safe = false,
						Reason = "attività pianificata che avvia: " + text14.Trim()
					});
				}
			}
		}
		catch
		{
		}
		progress?.Invoke("Collegamenti...");
		List<string> list3 = new List<string>
		{
			Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms),
			Environment.GetFolderPath(Environment.SpecialFolder.Programs),
			Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory),
			Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)
		};
		if (allProfiles)
		{
			string directoryName2 = Path.GetDirectoryName(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));
			if (directoryName2 != null && Directory.Exists(directoryName2))
			{
				foreach (string item7 in SafeDirs(directoryName2))
				{
					list3.Add(Path.Combine(item7, "Desktop"));
					list3.Add(Path.Combine(item7, "AppData", "Roaming", "Microsoft", "Windows", "Start Menu", "Programs"));
				}
			}
		}
		foreach (string item8 in list3.Where((string x) => !string.IsNullOrEmpty(x)).Distinct<string>(StringComparer.OrdinalIgnoreCase))
		{
			if (string.IsNullOrEmpty(item8) || !Directory.Exists(item8))
			{
				continue;
			}
			IEnumerable<string> enumerable;
			try
			{
				enumerable = Directory.EnumerateFiles(item8, "*.lnk", SearchOption.AllDirectories).ToList();
			}
			catch
			{
				continue;
			}
			foreach (string item9 in enumerable)
			{
				string i = Normalize(Path.GetFileNameWithoutExtension(item9));
				if (i == text2 || i == Normalize(app2.Name))
				{
					Add(new Leftover
					{
						Type = Leftover.Kind.Collegamento,
						Path = item9,
						Safe = true,
						Reason = "collegamento con il nome del programma"
					});
				}
				else if (list.Count > 0 && list.All((string t) => i.Contains(t)))
				{
					Add(new Leftover
					{
						Type = Leftover.Kind.Collegamento,
						Path = item9,
						Safe = false,
						Reason = "collegamento con nome simile"
					});
				}
			}
			foreach (string item10 in SafeDirs(item8))
			{
				if (Normalize(Path.GetFileName(item10)) == text2 && !IsProtectedPath(item10))
				{
					Add(new Leftover
					{
						Type = Leftover.Kind.Cartella,
						Path = item10,
						Safe = true,
						Reason = "cartella del menu Start con il nome del programma"
					});
				}
			}
		}
		progress?.Invoke("Avvio automatico...");
		array = new(RegistryHive, RegistryView)[3]
		{
			(RegistryHive.LocalMachine, RegistryView.Registry64),
			(RegistryHive.LocalMachine, RegistryView.Registry32),
			(RegistryHive.CurrentUser, RegistryView.Default)
		};
		for (int m = 0; m < array.Length; m++)
		{
			var (registryHive2, registryView2) = array[m];
			if (registryView2 == RegistryView.Registry64 && !Environment.Is64BitOperatingSystem)
			{
				continue;
			}
			string[] subKeyNames = new string[2] { "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\RunOnce" };
			foreach (string text16 in subKeyNames)
			{
				try
				{
					using RegistryKey registryKey9 = RegistryKey.OpenBaseKey(registryHive2, registryView2);
					using RegistryKey registryKey10 = registryKey9.OpenSubKey(text16);
					if (registryKey10 == null)
					{
						continue;
					}
					string text17 = ((registryHive2 == RegistryHive.LocalMachine) ? "HKLM" : "HKCU") + "\\" + ((registryHive2 == RegistryHive.LocalMachine && registryView2 == RegistryView.Registry32) ? text16.Replace("SOFTWARE\\", "SOFTWARE\\WOW6432Node\\") : text16);
					string[] array3 = registryKey10.GetValueNames();
					foreach (string text18 in array3)
					{
						string text19 = (registryKey10.GetValue(text18) as string) ?? "";
						bool flag5 = RemovalPolicy.CommandInFolder(text19, text4, Environment.ExpandEnvironmentVariables);
						string text20 = Normalize(text18);
						string text21 = Normalize(Path.GetFileNameWithoutExtension(RemovalPolicy.CommandPath(text19)));
						bool flag6 = text2.Length >= 4 && (text20 == text2 || text21 == text2);
						if (flag5 || flag6)
						{
							string text22 = Environment.ExpandEnvironmentVariables(RemovalPolicy.CommandPath(text19));
							bool flag7 = text22 != "" && !File.Exists(text22);
							Add(new Leftover
							{
								Type = Leftover.Kind.Avvio,
								Path = text17 + " › " + text18,
								ValueName = text18,
								Detail = text19,
								Hive = registryHive2,
								View = registryView2,
								SubKey = text16,
								Safe = (flag5 || (flag6 && flag7)),
								Reason = (flag5 ? "avvia un file della cartella del programma" : (flag7 ? "nome del programma, il file avviato non esiste più" : ("nome del programma, ma avvia un file in un'altra cartella: " + text19)))
							});
						}
					}
				}
				catch
				{
				}
			}
		}
		progress?.Invoke("Regole del firewall...");
		if (text4 != "")
		{
			try
			{
				using RegistryKey registryKey11 = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Default);
				using RegistryKey registryKey12 = registryKey11.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\SharedAccess\\Parameters\\FirewallPolicy\\FirewallRules");
				if (registryKey12 != null)
				{
					string[] subKeyNames = registryKey12.GetValueNames();
					foreach (string text23 in subKeyNames)
					{
						string rule = (registryKey12.GetValue(text23) as string) ?? "";
						string text24 = RemovalPolicy.RuleField(rule, "App");
						if (!(text24 == "") && RemovalPolicy.IsUnder(Environment.ExpandEnvironmentVariables(text24), text4))
						{
							string text25 = RemovalPolicy.RuleField(rule, "Name");
							bool flag8 = text25.StartsWith("@");
							Add(new Leftover
							{
								Type = Leftover.Kind.Firewall,
								Path = ((text25 == "") ? text23 : text25) + " (" + RemovalPolicy.RuleField(rule, "Dir") + ", " + RemovalPolicy.RuleField(rule, "Action") + ")",
								ValueName = text23,
								Detail = text25 + "|" + text24,
								Hive = RegistryHive.LocalMachine,
								View = RegistryView.Default,
								SubKey = "SYSTEM\\CurrentControlSet\\Services\\SharedAccess\\Parameters\\FirewallPolicy\\FirewallRules",
								Safe = !flag8,
								Reason = (flag8 ? "regola con nome localizzato: rimuoverla da Windows Defender Firewall" : ("regola per " + text24))
							});
						}
					}
				}
			}
			catch
			{
			}
		}
		Dictionary<string, int> sharedDlls = ReadSharedDlls();
		List<(string, string)> otherApps = (from o in others ?? Enumerable.Empty<InstalledApp>()
			where o != app2 && o.InstallLocation != "" && (!(o.Name == app2.Name) || !(o.Version == app2.Version))
			select (Name: o.Name, InstallLocation: o.InstallLocation)).ToList();
		RemovalPolicy.Env currentEnv = CurrentEnv;
		foreach (Leftover item11 in res)
		{
			RemovalPolicy.Reclassify(item11, currentEnv, sharedDlls, otherApps);
		}
		return (from r in res
			orderby (!r.Safe) ? 1 : 0, r.Type, r.Path
			select r).ToList();
		void Add(Leftover l)
		{
			if (seen.Add(l.Type.ToString() + "|" + l.Path))
			{
				res.Add(l);
			}
		}
	}

	public static Dictionary<string, int> ReadSharedDlls()
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		RegistryView[] array = new RegistryView[2]
		{
			RegistryView.Registry64,
			RegistryView.Registry32
		};
		foreach (RegistryView view in array)
		{
			try
			{
				using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view);
				using RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\SharedDLLs");
				if (registryKey2 == null)
				{
					continue;
				}
				string[] valueNames = registryKey2.GetValueNames();
				foreach (string text in valueNames)
				{
					int num;
					try
					{
						num = Convert.ToInt32(registryKey2.GetValue(text) ?? ((object)0));
					}
					catch
					{
						num = 0;
					}
					if (!dictionary.TryGetValue(text, out var value) || num > value)
					{
						dictionary[text] = num;
					}
				}
			}
			catch
			{
			}
		}
		return dictionary;
	}

	[IteratorStateMachine(typeof(_003CSafeDirs_003Ed__23))]
	private static IEnumerable<string> SafeDirs(string root)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CSafeDirs_003Ed__23(-2)
		{
			_003C_003E3__root = root
		};
	}

	public static string NewSession(string appName)
	{
		string text = Regex.Replace(NameCore(appName), "[^A-Za-z0-9_\\- ]", "").Trim();
		if (text.Length > 40)
		{
			text = text.Substring(0, 40);
		}
		string text2 = Path.Combine(AppPaths.EnsureSecureDataSubDir("Quarantena"), DateTime.Now.ToString("yyyyMMdd_HHmmss") + "_" + ((text == "") ? "programma" : text.Replace(' ', '_')));
		Directory.CreateDirectory(text2);
		File.WriteAllText(Path.Combine(text2, "manifest.txt"), "# iSINAPSi PCXX1 Pro - quarantena di: " + appName + "\r\n# tipo<TAB>origine<TAB>copia\r\n", new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
		return text2;
	}

	internal static void ManifestLine(string session, string kind, string original, string copy)
	{
		Manifest(session, kind, original, copy);
	}

	private static void Manifest(string session, string kind, string original, string copy)
	{
		File.AppendAllText(Path.Combine(session, "manifest.txt"), kind + "\t" + original + "\t" + copy + "\r\n", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
	}

	public static string ExportKey(string session, Leftover l, int n, Func<string, string, int> run)
	{
		string text = ((l.Hive == RegistryHive.LocalMachine) ? "HKLM" : "HKCU");
		string text2 = Path.Combine(session, $"reg_{n:000}.reg");
		string text3 = ((l.Hive != RegistryHive.LocalMachine) ? "" : ((l.View == RegistryView.Registry32) ? " /reg:32" : " /reg:64"));
		int num = run(ProcessRunner.Sys32("reg.exe"), "export \"" + text + "\\" + l.SubKey + "\" \"" + text2 + "\" /y" + text3);
		if (num != 0 || !File.Exists(text2))
		{
			throw new IOException("backup .reg non riuscito (reg export codice " + num + "): la chiave non viene eliminata");
		}
		return text2;
	}

	public static void DeleteKey(Leftover l)
	{
		using RegistryKey registryKey = RegistryKey.OpenBaseKey(l.Hive, l.View);
		registryKey.DeleteSubKeyTree(l.SubKey, throwOnMissingSubKey: false);
	}

	public static void RecordKey(string session, Leftover l, string regFile)
	{
		Manifest(session, "REG", ((l.Hive == RegistryHive.LocalMachine) ? "HKLM\\" : "HKCU\\") + l.SubKey + ((l.View == RegistryView.Registry32) ? "|32" : ""), regFile);
	}

	public static void MoveToQuarantine(string session, Leftover l, int n)
	{
		string path = l.Path;
		string text = Path.Combine(session, $"f{n:000}_" + Path.GetFileName(path.TrimEnd(new char[1] { '\\' })));
		if (Directory.Exists(path))
		{
			if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
			{
				throw new IOException("collegamento (reparse point): non toccato");
			}
			if (string.Equals(Path.GetPathRoot(path), Path.GetPathRoot(session), StringComparison.OrdinalIgnoreCase))
			{
				Directory.Move(path, text);
			}
			else
			{
				CopyDir(path, text);
				Directory.Delete(path, recursive: true);
			}
			Manifest(session, "DIR", path, text);
		}
		else if (File.Exists(path))
		{
			if (string.Equals(Path.GetPathRoot(path), Path.GetPathRoot(session), StringComparison.OrdinalIgnoreCase))
			{
				File.Move(path, text);
			}
			else
			{
				File.Copy(path, text);
				File.Delete(path);
			}
			Manifest(session, "FILE", path, text);
		}
	}

	private static void CopyDir(string src, string dst)
	{
		Directory.CreateDirectory(dst);
		string[] files = Directory.GetFiles(src);
		foreach (string text in files)
		{
			File.Copy(text, Path.Combine(dst, Path.GetFileName(text)));
		}
		files = Directory.GetDirectories(src);
		foreach (string text2 in files)
		{
			if ((File.GetAttributes(text2) & FileAttributes.ReparsePoint) == 0)
			{
				CopyDir(text2, Path.Combine(dst, Path.GetFileName(text2)));
			}
		}
	}

	public static string BackupTask(string session, Leftover l, int n)
	{
		string sourceFileName = l.Detail.Split(new char[1] { '|' })[0].Trim();
		string text = Path.Combine(session, $"task_{n:000}.xml");
		File.Copy(sourceFileName, text, overwrite: true);
		Manifest(session, "TASK", l.Path, text);
		return text;
	}

	public static void RecordService(string session, Leftover l, string regFile)
	{
		Manifest(session, "SERVICE", l.Path, regFile);
	}

	public static List<Session> Sessions()
	{
		List<Session> list = new List<Session>();
		if (!Directory.Exists(QuarantineRoot))
		{
			return list;
		}
		foreach (string item in from x in Directory.GetDirectories(QuarantineRoot)
			orderby x descending
			select x)
		{
			Session session = new Session
			{
				Dir = item
			};
			try
			{
				string[] source = File.ReadAllLines(Path.Combine(item, "manifest.txt"));
				session.Title = source.FirstOrDefault() ?? "";
				session.Restored = source.Any((string x) => x.StartsWith("# ripristinata"));
				session.Items = source.Count((string x) => !x.StartsWith("#") && x.Contains("\t"));
				session.Bytes = Directory.EnumerateFiles(item, "*", SearchOption.AllDirectories).Sum((string f) => new FileInfo(f).Length);
			}
			catch
			{
			}
			list.Add(session);
		}
		return list;
	}

	public static List<string> Restore(Session s, Func<string, string, int> run)
	{
		List<string> list = new List<string>();
		foreach (string item in (from x in File.ReadAllLines(Path.Combine(s.Dir, "manifest.txt"))
			where !x.StartsWith("#") && x.Contains("\t")
			select x).Reverse())
		{
			string[] array = item.Split(new char[1] { '\t' });
			if (array.Length < 3)
			{
				continue;
			}
			try
			{
				string text = array[0];
				if (text == null)
				{
					continue;
				}
				switch (text.Length)
				{
				default:
					goto end_IL_0070;
				case 3:
					switch (text[0])
					{
					default:
						goto end_IL_0070;
					case 'D':
						if (!(text == "DIR"))
						{
							continue;
						}
						if (Directory.Exists(array[1]) || File.Exists(array[1]))
						{
							list.Add("Esiste già, non sovrascritto: " + array[1]);
							continue;
						}
						if (string.Equals(Path.GetPathRoot(array[1]), Path.GetPathRoot(array[2]), StringComparison.OrdinalIgnoreCase))
						{
							Directory.Move(array[2], array[1]);
						}
						else
						{
							CopyDir(array[2], array[1]);
							Directory.Delete(array[2], recursive: true);
						}
						list.Add("Ripristinata cartella: " + array[1]);
						goto end_IL_0070;
					case 'R':
						if (text == "REG")
						{
							break;
						}
						goto end_IL_0070;
					}
					break;
				case 4:
					switch (text[0])
					{
					case 'F':
						if (text == "FILE")
						{
							if (File.Exists(array[1]))
							{
								list.Add("Esiste già, non sovrascritto: " + array[1]);
								break;
							}
							File.Move(array[2], array[1]);
							list.Add("Ripristinato file: " + array[1]);
						}
						break;
					case 'T':
						if (text == "TASK")
						{
							int num2 = run(ProcessRunner.Sys32("schtasks.exe"), "/create /xml \"" + array[2] + "\" /tn \"" + array[1] + "\" /f");
							list.Add(((num2 == 0) ? "Attività ripristinata: " : $"schtasks /create non riuscito (codice {num2}): ") + array[1]);
						}
						break;
					}
					goto end_IL_0070;
				case 6:
					switch (text[2])
					{
					default:
						goto end_IL_0070;
					case 'B':
						if (text == "REBOOT")
						{
							list.Add("Era pianificato per l'eliminazione al riavvio: " + array[1] + " (ripristinare dopo il riavvio)");
						}
						goto end_IL_0070;
					case 'R':
						if (text == "FWRULE")
						{
							int num = run(ProcessRunner.Sys32("reg.exe"), "import \"" + array[2] + "\" /reg:64");
							list.Add(((num == 0) ? "Regole del firewall reimportate (attive dopo il riavvio): " : $"reg import non riuscito (codice {num}): ") + array[1]);
						}
						goto end_IL_0070;
					case 'G':
						if (text == "REGVAL")
						{
							break;
						}
						goto end_IL_0070;
					}
					break;
				case 7:
					if (text == "SERVICE")
					{
						break;
					}
					goto end_IL_0070;
				case 5:
					goto end_IL_0070;
				}
				bool flag = array[1].EndsWith("|32");
				int num3 = run(ProcessRunner.Sys32("reg.exe"), "import \"" + array[2] + "\"" + (((!(array[0] == "REG") && !(array[0] == "REGVAL")) || !array[1].StartsWith("HKLM")) ? "" : (flag ? " /reg:32" : " /reg:64")));
				list.Add(((num3 == 0) ? "Importato: " : $"reg import non riuscito (codice {num3}): ") + array[1].Replace("|32", " (32 bit)") + ((array[0] == "SERVICE") ? " (servizio: riavviare il PC)" : ""));
				end_IL_0070:;
			}
			catch (Exception ex)
			{
				list.Add("Errore su " + array[1] + ": " + ex.Message);
			}
		}
		try
		{
			File.AppendAllText(Path.Combine(s.Dir, "manifest.txt"), "# ripristinata il " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") + "\r\n", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch
		{
		}
		return list;
	}
}
