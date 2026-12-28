using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using Microsoft.Win32;

namespace ISinapsiPCXX1;

internal static class ServiceManager
{
	public static readonly HashSet<string> CriticalNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"RpcSs", "RpcEptMapper", "DcomLaunch", "LSM", "SamSs", "EventLog", "PlugPlay", "Power", "ProfSvc", "Schedule",
		"Winmgmt", "CryptSvc", "Dhcp", "Dnscache", "nsi", "BFE", "mpssvc", "WinDefend", "WdNisSvc", "SecurityHealthService",
		"wscsvc", "Sense", "BrokerInfrastructure", "SystemEventsBroker", "CoreMessagingRegistrar", "StateRepository", "UserManager", "gpsvc", "TrustedInstaller", "msiserver",
		"AppIDSvc", "Appinfo", "AudioEndpointBuilder", "Audiosrv", "LanmanWorkstation", "netprofm", "NlaSvc", "WlanSvc", "Wcmsvc", "EventSystem",
		"SENS", "ShellHWDetection", "Themes", "TimeBrokerSvc", "TokenBroker", "VaultSvc", "KeyIso", "Netlogon", "W32Time", "WinHttpAutoProxySvc",
		"wuauserv", "UsoSvc", "BITS", "DeviceInstall", "DispBrokerDesktopSvc", "FontCache", "LicenseManager", "camsvc", "TabletInputService", "TextInputManagementService",
		"sppsvc", "ClipSVC", "AppXSvc", "DsmSvc", "SgrmBroker", "WaaSMedicSvc", "MpsSvc"
	};

	public static readonly string[] StartValues = new string[4] { "auto", "delayed-auto", "demand", "disabled" };

	public static string BackupFolder => Path.Combine(AppPaths.BackupDir, "Servizi");

	public static List<ServiceInfo> List()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		List<ServiceInfo> list = new List<ServiceInfo>();
		ServiceController[] services = ServiceController.GetServices();
		foreach (ServiceController val in services)
		{
			ServiceController val2 = val;
			try
			{
				ServiceInfo serviceInfo = new ServiceInfo
				{
					Name = val.ServiceName,
					Display = val.DisplayName
				};
				try
				{
					ServiceControllerStatus status = val.Status;
					serviceInfo.Status = status.ToString();
				}
				catch
				{
					serviceInfo.Status = "?";
				}
				try
				{
					ServiceStartMode startType = val.StartType;
					serviceInfo.StartMode = startType.ToString();
				}
				catch
				{
					serviceInfo.StartMode = "?";
				}
				try
				{
					using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + val.ServiceName);
					serviceInfo.Delayed = Convert.ToInt32(registryKey?.GetValue("DelayedAutostart", 0) ?? ((object)0)) == 1;
					serviceInfo.ImagePath = Convert.ToString(registryKey?.GetValue("ImagePath", "", RegistryValueOptions.DoNotExpandEnvironmentNames)) ?? "";
				}
				catch
				{
				}
				Classify(serviceInfo);
				list.Add(serviceInfo);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		return list.OrderBy<ServiceInfo, string>((ServiceInfo x) => x.Display, StringComparer.CurrentCultureIgnoreCase).ToList();
	}

	public static void Classify(ServiceInfo s)
	{
		string item = (s.Name.Contains("_") ? s.Name.Substring(0, s.Name.LastIndexOf('_')) : s.Name);
		s.Critical = CriticalNames.Contains(s.Name) || CriticalNames.Contains(item);
		string text = s.ImagePath.ToLowerInvariant();
		s.Windows = s.Critical || text.Contains("\\windows\\system32\\") || text.Contains("%systemroot%\\system32\\") || text.Contains("%windir%\\system32\\") || text.StartsWith("system32\\");
	}

	public static string Backup(IEnumerable<ServiceInfo> all)
	{
		Directory.CreateDirectory(BackupFolder);
		string text = Path.Combine(BackupFolder, $"servizi_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("# iSINAPSi PCXX1 - tipo di avvio originale dei servizi (nome|valore per sc config start=|stato)");
		foreach (ServiceInfo item in all.Where((ServiceInfo x) => x.ScStart != ""))
		{
			stringBuilder.AppendLine(item.Name + "|" + item.ScStart + "|" + item.Status);
		}
		File.WriteAllText(text, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
		return text;
	}

	public static bool IsValidName(string n)
	{
		if (n.Length > 0 && n.Length <= 256)
		{
			return n.All((char c) => char.IsLetterOrDigit(c) || "._-$@{}".IndexOf(c) >= 0);
		}
		return false;
	}

	public static string? Start(string name)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		try
		{
			ServiceController val = new ServiceController(name);
			try
			{
				val.Start();
				val.WaitForStatus((ServiceControllerStatus)4, TimeSpan.FromSeconds(30.0));
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			return null;
		}
		catch (Exception ex)
		{
			return ex.InnerException?.Message ?? ex.Message;
		}
	}

	public static string? Stop(string name)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		try
		{
			ServiceController val = new ServiceController(name);
			try
			{
				if (!val.CanStop)
				{
					return "il servizio non accetta l'arresto";
				}
				val.Stop();
				val.WaitForStatus((ServiceControllerStatus)1, TimeSpan.FromSeconds(30.0));
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			return null;
		}
		catch (Exception ex)
		{
			return ex.InnerException?.Message ?? ex.Message;
		}
	}
}
