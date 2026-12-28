using System.Collections.Generic;
using System.IO;
using System.Net.NetworkInformation;
using System.Security.Principal;
using System.Windows.Forms;
using Microsoft.Win32;

namespace ISinapsiPCXX1.Automation;

internal class Probe
{
	public virtual bool IsAdmin()
	{
		try
		{
			using WindowsIdentity ntIdentity = WindowsIdentity.GetCurrent();
			return new WindowsPrincipal(ntIdentity).IsInRole(WindowsBuiltInRole.Administrator);
		}
		catch
		{
			return false;
		}
	}

	public virtual bool HasWinget()
	{
		return Winget.IsAvailable;
	}

	public virtual double SystemFreeGB()
	{
		DriveInfo driveInfo = DiskSpace.SystemDrive();
		if (driveInfo != null)
		{
			return (double)driveInfo.AvailableFreeSpace / 1073741824.0;
		}
		return double.MaxValue;
	}

	public virtual bool InDomain()
	{
		try
		{
			return IPGlobalProperties.GetIPGlobalProperties().DomainName.Length > 0;
		}
		catch
		{
			return false;
		}
	}

	public virtual bool HasBattery()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		try
		{
			return ((int)SystemInformation.PowerStatus.BatteryChargeStatus & 0x80) == 0 && (int)SystemInformation.PowerStatus.BatteryChargeStatus != 255;
		}
		catch
		{
			return false;
		}
	}

	public virtual int WindowsBuild()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion");
			int result;
			return int.TryParse(registryKey?.GetValue("CurrentBuild") as string, out result) ? result : 0;
		}
		catch
		{
			return 0;
		}
	}

	public virtual Dictionary<string, long> SpaceSnapshot()
	{
		return DiskSpace.Snapshot();
	}
}
