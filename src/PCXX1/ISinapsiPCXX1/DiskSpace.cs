using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ISinapsiPCXX1;

internal static class DiskSpace
{
	public static string SystemRoot
	{
		get
		{
			string pathRoot = Path.GetPathRoot(Environment.SystemDirectory);
			if (!string.IsNullOrEmpty(pathRoot))
			{
				return pathRoot;
			}
			return "C:\\";
		}
	}

	public static DriveInfo? SystemDrive()
	{
		try
		{
			DriveInfo driveInfo = new DriveInfo(SystemRoot);
			if (driveInfo.IsReady)
			{
				return driveInfo;
			}
		}
		catch
		{
		}
		return FixedDrives().FirstOrDefault();
	}

	public static List<DriveInfo> FixedDrives()
	{
		List<DriveInfo> list = new List<DriveInfo>();
		try
		{
			DriveInfo[] drives = DriveInfo.GetDrives();
			foreach (DriveInfo driveInfo in drives)
			{
				try
				{
					if (driveInfo.DriveType == DriveType.Fixed && driveInfo.IsReady && driveInfo.TotalSize > 0)
					{
						list.Add(driveInfo);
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

	public static Dictionary<string, long> Snapshot()
	{
		Dictionary<string, long> dictionary = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
		foreach (DriveInfo item in FixedDrives())
		{
			try
			{
				dictionary[item.Name] = item.AvailableFreeSpace;
			}
			catch
			{
			}
		}
		return dictionary;
	}

	public static string Fmt(long bytes)
	{
		double num = Math.Abs((double)bytes);
		string arg = ((bytes < 0) ? "-" : "");
		if (num >= 1073741824.0)
		{
			return $"{arg}{num / 1073741824.0:N2} GB";
		}
		return $"{arg}{num / 1048576.0:N1} MB";
	}
}
