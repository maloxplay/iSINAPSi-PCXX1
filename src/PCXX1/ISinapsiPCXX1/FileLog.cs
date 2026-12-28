using System;
using System.IO;
using System.Text;

namespace ISinapsiPCXX1;

internal static class FileLog
{
	private static readonly object Lock = new object();

	public static volatile bool Suspended;

	public static string CurrentFile => Path.Combine(AppPaths.LogDir, string.Format("{0}_{1}_{2:yyyyMMdd}.log", "PCXX1", Environment.MachineName, DateTime.Now));

	public static void Write(string line)
	{
		if (Suspended)
		{
			return;
		}
		try
		{
			lock (Lock)
			{
				File.AppendAllText(CurrentFile, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}  {line}{Environment.NewLine}", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			}
		}
		catch
		{
		}
	}
}
