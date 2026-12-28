using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;

namespace ISinapsiPCXX1;

internal static class QuickClean
{
	public sealed class Result
	{
		public int Files;

		public int Skipped;

		public long Bytes;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	private struct SHQUERYRBINFO
	{
		public int cbSize;

		public long i64Size;

		public long i64NumItems;
	}

	private const uint SHERB_NOCONFIRMATION = 1u;

	private const uint SHERB_NOPROGRESSUI = 2u;

	private const uint SHERB_NOSOUND = 4u;

	public static void DeleteContents(string dir, Result r, CancellationToken ct, Action<string>? progress = null, TimeSpan? minAge = null)
	{
		if (!Directory.Exists(dir) || (File.GetAttributes(dir) & FileAttributes.ReparsePoint) != 0)
		{
			return;
		}
		IEnumerable<string> enumerable;
		IEnumerable<string> enumerable2;
		try
		{
			enumerable = Directory.EnumerateFiles(dir).ToList();
			enumerable2 = Directory.EnumerateDirectories(dir).ToList();
		}
		catch
		{
			r.Skipped++;
			return;
		}
		foreach (string item in enumerable)
		{
			ct.ThrowIfCancellationRequested();
			try
			{
				FileInfo fileInfo = new FileInfo(item);
				if ((fileInfo.Attributes & FileAttributes.ReparsePoint) != 0)
				{
					continue;
				}
				if (minAge.HasValue && DateTime.Now - fileInfo.LastWriteTime < minAge.Value)
				{
					r.Skipped++;
					continue;
				}
				long length = fileInfo.Length;
				if ((fileInfo.Attributes & FileAttributes.ReadOnly) != 0)
				{
					fileInfo.Attributes &= ~FileAttributes.ReadOnly;
				}
				fileInfo.Delete();
				r.Files++;
				r.Bytes += length;
				if (progress != null && r.Files % 200 == 0)
				{
					progress($"{r.Files} file eliminati");
				}
			}
			catch
			{
				r.Skipped++;
			}
		}
		foreach (string item2 in enumerable2)
		{
			ct.ThrowIfCancellationRequested();
			try
			{
				if ((File.GetAttributes(item2) & FileAttributes.ReparsePoint) == 0)
				{
					DeleteContents(item2, r, ct, progress, minAge);
					if (!Directory.EnumerateFileSystemEntries(item2).Any())
					{
						Directory.Delete(item2, recursive: false);
					}
				}
			}
			catch
			{
				r.Skipped++;
			}
		}
	}

	public static void DeleteFile(string f, Result r)
	{
		try
		{
			if (File.Exists(f))
			{
				FileInfo fileInfo = new FileInfo(f);
				if ((fileInfo.Attributes & FileAttributes.ReparsePoint) == 0)
				{
					long length = fileInfo.Length;
					fileInfo.Delete();
					r.Files++;
					r.Bytes += length;
				}
			}
		}
		catch
		{
			r.Skipped++;
		}
	}

	public static Result CleanUserTemp(CancellationToken ct, Action<string>? progress)
	{
		Result result = new Result();
		DeleteContents(Path.GetTempPath(), result, ct, progress, TimeSpan.FromHours(24.0));
		return result;
	}

	[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
	private static extern int SHQueryRecycleBin(string? pszRootPath, ref SHQUERYRBINFO pSHQueryRBInfo);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
	private static extern int SHEmptyRecycleBin(IntPtr hwnd, string? pszRootPath, uint dwFlags);

	public static (long items, long bytes)? RecycleBinInfo()
	{
		try
		{
			SHQUERYRBINFO sHQUERYRBINFO = default(SHQUERYRBINFO);
			sHQUERYRBINFO.cbSize = Marshal.SizeOf(typeof(SHQUERYRBINFO));
			SHQUERYRBINFO pSHQueryRBInfo = sHQUERYRBINFO;
			if (SHQueryRecycleBin(null, ref pSHQueryRBInfo) != 0)
			{
				return null;
			}
			return (pSHQueryRBInfo.i64NumItems, pSHQueryRBInfo.i64Size);
		}
		catch
		{
			return null;
		}
	}

	public static int EmptyRecycleBin()
	{
		return SHEmptyRecycleBin(IntPtr.Zero, null, 7u);
	}
}
