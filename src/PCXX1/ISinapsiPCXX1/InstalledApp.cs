using Microsoft.Win32;

namespace ISinapsiPCXX1;

internal sealed class InstalledApp
{
	public string Name = "";

	public string Publisher = "";

	public string Version = "";

	public string InstallLocation = "";

	public string UninstallString = "";

	public string QuietUninstallString = "";

	public RegistryHive Hive;

	public RegistryView View;

	public string SubKey = "";

	public long SizeKb;

	public bool IsStore;

	public string PackageFullName = "";

	public string PackageFamilyName = "";

	public bool Protected;

	public string ProtectedReason = "";

	public bool NonRemovable;

	public string Signature = "";

	public long SizeBytes = -1L;

	public SizeSource SizeFrom;

	public string KeyPath => ((Hive == RegistryHive.LocalMachine) ? "HKLM" : "HKCU") + "\\" + SubKey + ((View == RegistryView.Registry32 && Hive == RegistryHive.LocalMachine) ? " (32 bit)" : "");

	public override string ToString()
	{
		return Name;
	}
}
