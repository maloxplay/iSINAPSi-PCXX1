using System;
using System.IO;
using Microsoft.Win32;

namespace ISinapsiPCXX1;

internal static class WinPeDetect
{
	public static Func<string, string?> Env = Environment.GetEnvironmentVariable;

	public static Func<bool> MiniNtPresent = DefaultMiniNt;

	public static bool IsWinPe()
	{
		return IsWinPe(Env, MiniNtPresent);
	}

	public static bool IsWinPe(Func<string, string?> env, Func<bool> miniNtPresent)
	{
		if (miniNtPresent())
		{
			return true;
		}
		string? minint = env("MININT");
		if (!string.IsNullOrEmpty(minint))
		{
			return true;
		}
		string? systemDrive = env("SystemDrive") ?? env("SYSTEMDRIVE");
		if (string.Equals(systemDrive, "X:", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		string? windir = env("windir") ?? env("WINDIR") ?? env("SystemRoot");
		if (!string.IsNullOrEmpty(windir) && windir!.StartsWith("X:\\", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	public static string ModeLabel()
	{
		return IsWinPe() ? "PRONTO SOCCORSO LIVE (Windows PE / WinRE)" : "Windows in esecuzione";
	}

	private static bool DefaultMiniNt()
	{
		try
		{
			using RegistryKey? key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\MiniNT");
			return key != null;
		}
		catch
		{
			return false;
		}
	}
}
