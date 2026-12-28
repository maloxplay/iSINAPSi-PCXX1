using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace ISinapsiPCXX1;

internal static class ManuHelp
{
	public const string DownloadUrl = "https://github.com/rustdesk/rustdesk/releases/latest";

	public static void OpenDownloadPage()
	{
		Process.Start(new ProcessStartInfo("https://github.com/rustdesk/rustdesk/releases/latest")
		{
			UseShellExecute = true
		});
	}

	public static string[] RemoveLegacyLeftovers()
	{
		List<string> removed = new List<string>();
		try
		{
			string text = Path.Combine(AppPaths.BinDir, "ManuHelp");
			if (Directory.Exists(text) && (File.GetAttributes(text) & FileAttributes.ReparsePoint) == 0)
			{
				string[] files = Directory.GetFiles(text);
				for (int i = 0; i < files.Length; i++)
				{
					Del(files[i]);
				}
				try
				{
					Directory.Delete(text, recursive: false);
					removed.Add(text);
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		Del(Path.Combine(AppPaths.DataDir, "ManuHelp.ini"));
		return removed.ToArray();
		void Del(string f)
		{
			try
			{
				if (File.Exists(f))
				{
					File.Delete(f);
					removed.Add(f);
				}
			}
			catch
			{
			}
		}
	}
}
