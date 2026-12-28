using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;

namespace ISinapsiPCXX1;

internal static class AppxPackages
{
	internal const string PmType = "Windows.Management.Deployment.PackageManager, Windows.Management.Deployment, ContentType=WindowsRuntime";

	internal const string AsyncInfoType = "Windows.Foundation.IAsyncInfo, Windows.Foundation, ContentType=WindowsRuntime";

	internal static readonly string[] Essential = new string[29]
	{
		"Microsoft.WindowsStore", "Microsoft.DesktopAppInstaller", "Microsoft.StorePurchaseApp", "Microsoft.SecHealthUI", "Microsoft.Windows.ShellExperienceHost", "Microsoft.Windows.StartMenuExperienceHost", "Microsoft.Windows.Search", "MicrosoftWindows.Client.CBS", "Microsoft.WindowsAppRuntime", "Microsoft.UI.Xaml",
		"Microsoft.VCLibs", "Microsoft.NET.Native", "Microsoft.Services.Store.Engagement", "Microsoft.AAD.BrokerPlugin", "Microsoft.AccountsControl", "Microsoft.Windows.CloudExperienceHost", "Microsoft.LockApp", "Microsoft.Win32WebViewHost", "Microsoft.WebExperience", "Microsoft.Windows.Photos.Codecs",
		"Microsoft.HEIFImageExtension", "Microsoft.VP9VideoExtensions", "Microsoft.WebpImageExtension", "Microsoft.HEVCVideoExtension", "Microsoft.AV1VideoExtension", "windows.immersivecontrolpanel", "Microsoft.Windows.OOBENetworkConnectionFlow", "Microsoft.XboxGameCallableUI", "Microsoft.Windows.ParentalControls"
	};

	public static bool Available => Type.GetType("Windows.Management.Deployment.PackageManager, Windows.Management.Deployment, ContentType=WindowsRuntime", throwOnError: false) != null;

	internal static (bool prot, string reason) Classify(string name, int signatureKind, bool isFramework, bool isResource, bool nonRemovable)
	{
		string name2 = name;
		if (nonRemovable)
		{
			return (prot: true, reason: "app di sistema non rimovibile");
		}
		if (signatureKind == 4)
		{
			return (prot: true, reason: "app di sistema (firmata come parte di Windows)");
		}
		if (isFramework)
		{
			return (prot: true, reason: "framework usato da altre app");
		}
		if (isResource)
		{
			return (prot: true, reason: "pacchetto di risorse");
		}
		if (Essential.Any((string e) => name2.StartsWith(e, StringComparison.OrdinalIgnoreCase)))
		{
			return (prot: true, reason: "componente essenziale di Windows o dello Store");
		}
		return (prot: false, reason: "");
	}

	internal static string SignatureText(int k)
	{
		return k switch
		{
			0 => "nessuna", 
			1 => "sviluppatore", 
			2 => "azienda", 
			3 => "Microsoft Store", 
			4 => "sistema", 
			_ => "?", 
		};
	}

	internal static string FriendlyName(string displayName, string packageName)
	{
		string text = (displayName ?? "").Trim();
		if (text.Length > 0 && !text.StartsWith("ms-resource:", StringComparison.OrdinalIgnoreCase))
		{
			return text;
		}
		string text2 = packageName ?? "";
		int num = text2.IndexOf('.');
		if (num <= 0 || num >= text2.Length - 1)
		{
			return text2;
		}
		return text2.Substring(num + 1);
	}

	internal static string PublisherName(string publisher)
	{
		Match match = Regex.Match(publisher ?? "", "CN=([^,]+)");
		if (!match.Success)
		{
			return (publisher ?? "").Trim();
		}
		return match.Groups[1].Value.Trim().Trim(new char[1] { '"' });
	}

	private static object? P(object? o, string name)
	{
		if (o == null)
		{
			return null;
		}
		try
		{
			return o.GetType().GetProperty(name)?.GetValue(o);
		}
		catch
		{
			return null;
		}
	}

	private static string S(object? o, string name)
	{
		return Convert.ToString(P(o, name), CultureInfo.InvariantCulture) ?? "";
	}

	private static bool B(object? o, string name)
	{
		try
		{
			object obj = P(o, name);
			bool flag = default(bool);
			int num;
			if (obj is bool)
			{
				flag = (bool)obj;
				num = 1;
			}
			else
			{
				num = 0;
			}
			return (byte)((uint)num & (flag ? 1u : 0u)) != 0;
		}
		catch
		{
			return false;
		}
	}

	public static List<InstalledApp> List()
	{
		Type? type = Type.GetType("Windows.Management.Deployment.PackageManager, Windows.Management.Deployment, ContentType=WindowsRuntime", throwOnError: true);
		object obj = Activator.CreateInstance(type);
		MethodInfo methodInfo = type.GetMethods().First((MethodInfo m) => m.Name == "FindPackagesForUser" && m.GetParameters().Length == 1 && m.GetParameters()[0].ParameterType == typeof(string));
		List<InstalledApp> list = new List<InstalledApp>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (object item3 in (IEnumerable)methodInfo.Invoke(obj, new object[1] { "" }))
		{
			try
			{
				object o = P(item3, "Id");
				string text = S(o, "Name");
				string text2 = S(o, "FullName");
				if (text2 == "" || !hashSet.Add(text2))
				{
					continue;
				}
				object obj2 = P(o, "Version");
				string version = ((obj2 == null) ? "" : (S(obj2, "Major") + "." + S(obj2, "Minor") + "." + S(obj2, "Build") + "." + S(obj2, "Revision")));
				int num = 0;
				try
				{
					num = Convert.ToInt32(P(item3, "SignatureKind"), CultureInfo.InvariantCulture);
				}
				catch
				{
				}
				bool isFramework = B(item3, "IsFramework");
				bool flag = B(item3, "IsResourcePackage");
				bool nonRemovable = B(item3, "IsNonRemovable") || B(item3, "NonRemovable");
				if (!flag)
				{
					string text3 = S(item3, "InstalledPath");
					if (text3 == "")
					{
						text3 = S(P(item3, "InstalledLocation"), "Path");
					}
					(bool prot, string reason) tuple = Classify(text, num, isFramework, flag, nonRemovable);
					bool item = tuple.prot;
					string item2 = tuple.reason;
					string text4 = S(item3, "PublisherDisplayName");
					if (text4 == "" || text4.StartsWith("ms-resource:", StringComparison.OrdinalIgnoreCase))
					{
						text4 = PublisherName(S(o, "Publisher"));
					}
					list.Add(new InstalledApp
					{
						IsStore = true,
						Name = FriendlyName(S(item3, "DisplayName"), text),
						PackageFullName = text2,
						PackageFamilyName = S(o, "FamilyName"),
						Publisher = text4,
						Version = version,
						InstallLocation = text3,
						Protected = item,
						ProtectedReason = item2,
						NonRemovable = item,
						Signature = SignatureText(num)
					});
				}
			}
			catch
			{
			}
		}
		return list.OrderBy((InstalledApp a) => a.Protected).ThenBy<InstalledApp, string>((InstalledApp a) => a.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
	}

	public static string Remove(string packageFullName, CancellationToken ct, TimeSpan timeout)
	{
		Type? type = Type.GetType("Windows.Management.Deployment.PackageManager, Windows.Management.Deployment, ContentType=WindowsRuntime", throwOnError: true);
		object obj = Activator.CreateInstance(type);
		object obj2 = type.GetMethods().First((MethodInfo m) => m.Name == "RemovePackageAsync" && m.GetParameters().Length == 1).Invoke(obj, new object[1] { packageFullName });
		Type type2 = Type.GetType("Windows.Foundation.IAsyncInfo, Windows.Foundation, ContentType=WindowsRuntime", throwOnError: true);
		PropertyInfo property = type2.GetProperty("Status");
		DateTime utcNow = DateTime.UtcNow;
		while (true)
		{
			switch (Convert.ToInt32(property.GetValue(obj2), CultureInfo.InvariantCulture))
			{
			case 1:
				return "";
			case 2:
				return "operazione annullata";
			case 3:
			{
				Exception ex = type2.GetProperty("ErrorCode").GetValue(obj2) as Exception;
				return "errore 0x" + (ex?.HResult ?? 0).ToString("X8") + ((ex != null) ? (" " + ex.Message) : "");
			}
			}
			if (ct.IsCancellationRequested)
			{
				try
				{
					type2.GetMethod("Cancel").Invoke(obj2, null);
				}
				catch
				{
				}
				return "interrotta";
			}
			if (DateTime.UtcNow - utcNow > timeout)
			{
				return "tempo scaduto";
			}
			Thread.Sleep(250);
		}
	}
}
