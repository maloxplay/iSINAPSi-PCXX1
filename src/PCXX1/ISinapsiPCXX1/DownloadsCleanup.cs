using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.FileIO;

namespace ISinapsiPCXX1;

internal static class DownloadsCleanup
{
	public sealed class Item
	{
		public string Path = "";

		public string Profile = "";

		public long Size;

		public DateTime Modified;

		public bool IsDir;

		public bool Selected;
	}

	private static readonly Guid FolderDownloads = new Guid("374DE290-123F-4565-9164-39C4925E467B");

	[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
	private static extern int SHGetKnownFolderPath([MarshalAs(UnmanagedType.LPStruct)] Guid rfid, uint flags, IntPtr token, out IntPtr path);

	public static string CurrentUserFolder()
	{
		if (Path.DirectorySeparatorChar == '\\')
		{
			try
			{
				if (SHGetKnownFolderPath(FolderDownloads, 0u, IntPtr.Zero, out var path) == 0)
				{
					string text = Marshal.PtrToStringUni(path);
					Marshal.FreeCoTaskMem(path);
					if (!string.IsNullOrEmpty(text))
					{
						return text;
					}
				}
			}
			catch
			{
			}
		}
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
	}

	public static List<(string profile, string folder)> OtherProfiles(string usersDir, string current)
	{
		List<(string, string)> list = new List<(string, string)>();
		try
		{
			foreach (DirectoryInfo item in new DirectoryInfo(usersDir).EnumerateDirectories())
			{
				if ((item.Attributes & FileAttributes.ReparsePoint) == 0 && !new string[5] { "public", "default", "default user", "all users", "defaultapppool" }.Contains(item.Name.ToLowerInvariant()))
				{
					string text = Path.Combine(item.FullName, "Downloads");
					if (Directory.Exists(text) && !string.Equals(Path.GetFullPath(text).TrimEnd(new char[1] { '\\' }), Path.GetFullPath(current).TrimEnd(new char[1] { '\\' }), StringComparison.OrdinalIgnoreCase))
					{
						list.Add((item.Name, text));
					}
				}
			}
		}
		catch
		{
		}
		return list;
	}

	public static List<Item> List(string folder, string profile)
	{
		List<Item> list = new List<Item>();
		DirectoryInfo directoryInfo = new DirectoryInfo(folder);
		if (!directoryInfo.Exists)
		{
			return list;
		}
		foreach (FileSystemInfo item in directoryInfo.EnumerateFileSystemInfos())
		{
			try
			{
				if ((item.Attributes & FileAttributes.ReparsePoint) == 0 && !item.Name.Equals("desktop.ini", StringComparison.OrdinalIgnoreCase))
				{
					if (item is FileInfo fileInfo)
					{
						list.Add(new Item
						{
							Path = fileInfo.FullName,
							Profile = profile,
							Size = fileInfo.Length,
							Modified = fileInfo.LastWriteTime
						});
					}
					else if (item is DirectoryInfo directoryInfo2)
					{
						list.Add(new Item
						{
							Path = directoryInfo2.FullName,
							Profile = profile,
							IsDir = true,
							Size = SizeOf(directoryInfo2),
							Modified = directoryInfo2.LastWriteTime
						});
					}
				}
			}
			catch
			{
			}
		}
		return list.OrderBy((Item x) => x.Modified).ToList();
	}

	private static long SizeOf(DirectoryInfo d)
	{
		long num = 0L;
		try
		{
			foreach (FileInfo item in d.EnumerateFiles())
			{
				try
				{
					num += item.Length;
				}
				catch
				{
				}
			}
			foreach (DirectoryInfo item2 in d.EnumerateDirectories())
			{
				if ((item2.Attributes & FileAttributes.ReparsePoint) == 0)
				{
					num += SizeOf(item2);
				}
			}
		}
		catch
		{
		}
		return num;
	}

	public static IEnumerable<Item> OlderThan(IEnumerable<Item> items, int days, DateTime now)
	{
		if (days > 0)
		{
			return items.Where((Item i) => i.Modified <= now.AddDays(-days));
		}
		return items;
	}

	public static (int done, int failed, long bytes, List<string> errors) Delete(IEnumerable<Item> items, IEnumerable<string> allowedFolders, Action<string, bool> delete)
	{
		int num = 0;
		int num2 = 0;
		long num3 = 0L;
		List<string> list = new List<string>();
		List<string> source = allowedFolders.Select((string a) => Path.GetFullPath(a).TrimEnd('\\', '/')).ToList();
		foreach (Item item in items.Where((Item x) => x.Selected))
		{
			string fullPath = Path.GetFullPath(item.Path);
			string parent = Path.GetDirectoryName(fullPath)?.TrimEnd('\\', '/') ?? "";
			if (!source.Any((string a) => string.Equals(a, parent, StringComparison.OrdinalIgnoreCase)))
			{
				num2++;
				list.Add("Fuori dalla cartella Download, non toccato: " + fullPath);
				continue;
			}
			try
			{
				delete(fullPath, item.IsDir);
				num++;
				num3 += item.Size;
			}
			catch (Exception ex)
			{
				num2++;
				list.Add(fullPath + ": " + ex.Message);
			}
		}
		return (done: num, failed: num2, bytes: num3, errors: list);
	}

	public static void ToRecycleBin(string path, bool isDir)
	{
		if (isDir)
		{
			FileSystem.DeleteDirectory(path, (UIOption)2, (RecycleOption)3);
		}
		else
		{
			FileSystem.DeleteFile(path, (UIOption)2, (RecycleOption)3);
		}
	}
}
