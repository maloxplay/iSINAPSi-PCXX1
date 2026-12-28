using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

namespace ISinapsiPCXX1;

internal static class AppSizes
{
	internal sealed class Entry
	{
		public long Bytes;

		public long MeasuredUtc;

		public long DirWriteUtc;
	}

	public static readonly TimeSpan CacheMaxAge = TimeSpan.FromDays(7.0);

	public static string CachePath => Path.Combine(AppPaths.DataDir, "CacheSpazioProgrammi.json");

	internal static void Init(InstalledApp a, Func<string, bool> measurable)
	{
		if (!a.IsStore && a.SizeKb > 0)
		{
			a.SizeBytes = a.SizeKb * 1024;
			a.SizeFrom = SizeSource.Registry;
		}
		else if (measurable(a.InstallLocation))
		{
			a.SizeBytes = -1L;
			a.SizeFrom = SizeSource.Pending;
		}
		else
		{
			a.SizeBytes = -1L;
			a.SizeFrom = SizeSource.Unavailable;
		}
	}

	public static bool Measurable(string loc)
	{
		if (string.IsNullOrWhiteSpace(loc))
		{
			return false;
		}
		try
		{
			return Path.IsPathRooted(loc) && Directory.Exists(loc) && !Uninstaller.IsProtectedPath(loc);
		}
		catch
		{
			return false;
		}
	}

	internal static (string text, string source) Display(InstalledApp a)
	{
		return a.SizeFrom switch
		{
			SizeSource.Registry => (text: "≈ " + SpaceScanner.Human(a.SizeBytes), source: "stimato (registro)"), 
			SizeSource.Measured => (text: SpaceScanner.Human(a.SizeBytes), source: "misurato (cartella)"), 
			SizeSource.Pending => (text: "…", source: "in calcolo"), 
			_ => (text: "n/d", source: (a.InstallLocation == "") ? "cartella non indicata" : "cartella non misurabile"), 
		};
	}

	internal static long SortKey(InstalledApp a, bool descending)
	{
		if (a.SizeBytes < 0)
		{
			if (!descending)
			{
				return long.MaxValue;
			}
			return long.MinValue;
		}
		return a.SizeBytes;
	}

	internal static bool IsValid(Entry e, long dirWriteUtc, DateTime nowUtc)
	{
		if (e.DirWriteUtc == dirWriteUtc && e.Bytes >= 0 && nowUtc.Ticks - e.MeasuredUtc >= 0)
		{
			long num = nowUtc.Ticks - e.MeasuredUtc;
			TimeSpan cacheMaxAge = CacheMaxAge;
			return num < cacheMaxAge.Ticks;
		}
		return false;
	}

	public static long Measure(string root, CancellationToken ct)
	{
		long num = 0L;
		Stack<DirectoryInfo> stack = new Stack<DirectoryInfo>();
		stack.Push(new DirectoryInfo(root));
		while (stack.Count > 0)
		{
			if (ct.IsCancellationRequested)
			{
				return -1L;
			}
			DirectoryInfo directoryInfo = stack.Pop();
			IEnumerable<FileSystemInfo> enumerable;
			try
			{
				enumerable = directoryInfo.EnumerateFileSystemInfos().ToList();
			}
			catch
			{
				continue;
			}
			foreach (FileSystemInfo item2 in enumerable)
			{
				FileAttributes attributes;
				try
				{
					attributes = item2.Attributes;
				}
				catch
				{
					continue;
				}
				if (item2 is DirectoryInfo item)
				{
					if ((attributes & FileAttributes.ReparsePoint) == 0)
					{
						stack.Push(item);
					}
				}
				else if (item2 is FileInfo fileInfo)
				{
					try
					{
						num += fileInfo.Length;
					}
					catch
					{
					}
				}
			}
		}
		return num;
	}

	public static Dictionary<string, Entry> LoadCache(string? path = null)
	{
		Dictionary<string, Entry> dictionary = new Dictionary<string, Entry>(StringComparer.OrdinalIgnoreCase);
		try
		{
			string path2 = path ?? CachePath;
			if (!File.Exists(path2))
			{
				return dictionary;
			}
			Dictionary<string, object> dictionary2 = Json.Obj(Json.Parse(File.ReadAllText(path2, Encoding.UTF8)));
			if (dictionary2 == null)
			{
				return dictionary;
			}
			foreach (KeyValuePair<string, object> item in dictionary2)
			{
				Dictionary<string, object> dictionary3 = Json.Obj(item.Value);
				if (dictionary3 != null)
				{
					dictionary[item.Key] = new Entry
					{
						Bytes = L(dictionary3, "b"),
						MeasuredUtc = L(dictionary3, "t"),
						DirWriteUtc = L(dictionary3, "w")
					};
				}
			}
		}
		catch
		{
		}
		return dictionary;
	}

	private static long L(Dictionary<string, object?> d, string k)
	{
		if (!d.TryGetValue(k, out object value) || !(value is string s) || !long.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return -1L;
		}
		return result;
	}

	private static string T(long v)
	{
		return v.ToString(CultureInfo.InvariantCulture);
	}

	public static void SaveCache(Dictionary<string, Entry> cache, string? path = null)
	{
		try
		{
			string path2 = path ?? CachePath;
			Directory.CreateDirectory(Path.GetDirectoryName(path2));
			long nowTicks = DateTime.UtcNow.Ticks;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (KeyValuePair<string, Entry> item in cache.Where<KeyValuePair<string, Entry>>(delegate(KeyValuePair<string, Entry> kv)
			{
				long num = nowTicks - kv.Value.MeasuredUtc;
				TimeSpan cacheMaxAge = CacheMaxAge;
				return num < cacheMaxAge.Ticks;
			}).Take(5000))
			{
				dictionary[item.Key] = new Dictionary<string, object>
				{
					["b"] = T(item.Value.Bytes),
					["t"] = T(item.Value.MeasuredUtc),
					["w"] = T(item.Value.DirWriteUtc)
				};
			}
			File.WriteAllText(path2, Json.Serialize(dictionary) + "\n", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch (Exception ex)
		{
			FileLog.Write("Cache dello spazio dei programmi non salvata: " + ex.Message);
		}
	}

	public static long Get(string loc, Dictionary<string, Entry> cache, CancellationToken ct)
	{
		long dirWriteUtc;
		try
		{
			dirWriteUtc = Directory.GetLastWriteTimeUtc(loc).Ticks;
		}
		catch
		{
			dirWriteUtc = 0L;
		}
		string key = loc.TrimEnd('\\', '/');
		lock (cache)
		{
			if (cache.TryGetValue(key, out Entry value) && IsValid(value, dirWriteUtc, DateTime.UtcNow))
			{
				return value.Bytes;
			}
		}
		long num = Measure(loc, ct);
		if (num >= 0)
		{
			lock (cache)
			{
				cache[key] = new Entry
				{
					Bytes = num,
					MeasuredUtc = DateTime.UtcNow.Ticks,
					DirWriteUtc = dirWriteUtc
				};
			}
		}
		return num;
	}
}
