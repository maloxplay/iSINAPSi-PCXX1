using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace ISinapsiPCXX1;

internal sealed class ScanProgress
{
	public enum Basis
	{
		Volume,
		PreCount,
		None
	}

	public Basis Mode = Basis.None;

	public long Total;

	private int _pct;

	private int _lastUi = int.MinValue;

	public const int UiIntervalMs = 100;

	public bool Determinate
	{
		get
		{
			if (Mode != Basis.None)
			{
				return Total > 0;
			}
			return false;
		}
	}

	public int Last => _pct;

	public string BasisText => Mode switch
	{
		Basis.Volume => "stima: spazio occupato del volume", 
		Basis.PreCount => "stima: pre-conteggio", 
		_ => "avanzamento non stimabile in anticipo (percorso di rete o cartella grande)", 
	};

	public int Percent(long bytes)
	{
		if (!Determinate)
		{
			return -1;
		}
		int num = ((bytes > 0) ? ((int)Math.Min(99.0, (double)bytes * 100.0 / (double)Total)) : 0);
		if (num > _pct)
		{
			_pct = num;
		}
		return _pct;
	}

	public int Complete()
	{
		_pct = 100;
		return 100;
	}

	public bool ShouldUpdate(int nowMs)
	{
		if (_lastUi != int.MinValue && nowMs - _lastUi < 100)
		{
			return false;
		}
		_lastUi = nowMs;
		return true;
	}

	public static string Clock(TimeSpan t)
	{
		if (t < TimeSpan.Zero)
		{
			t = TimeSpan.Zero;
		}
		if (!(t.TotalHours >= 1.0))
		{
			return $"{(int)t.TotalMinutes:00}:{t.Seconds:00}";
		}
		return $"{(int)t.TotalHours}:{t.Minutes:00}:{t.Seconds:00}";
	}

	public static string Final(bool cancelled, bool error, TimeSpan t)
	{
		if (!error)
		{
			if (!cancelled)
			{
				return "Completato in " + Clock(t);
			}
			return "Annullato dopo " + Clock(t);
		}
		return "Interrotto per errore dopo " + Clock(t);
	}

	public static bool IsVolumeRoot(string path)
	{
		try
		{
			if (path.StartsWith("\\\\", StringComparison.Ordinal))
			{
				return false;
			}
			string fullPath = Path.GetFullPath(path);
			string pathRoot = Path.GetPathRoot(fullPath);
			return pathRoot != null && string.Equals(fullPath.TrimEnd('\\', '/'), pathRoot.TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase);
		}
		catch
		{
			return false;
		}
	}

	public static long VolumeUsed(string root)
	{
		try
		{
			DriveInfo driveInfo = new DriveInfo(root);
			return driveInfo.IsReady ? Math.Max(0L, driveInfo.TotalSize - driveInfo.TotalFreeSpace) : 0;
		}
		catch
		{
			return 0L;
		}
	}

	public static long? PreCount(string root, SpaceOptions o, TimeSpan budget, CancellationToken ct)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		long num = 0L;
		Stack<DirectoryInfo> stack = new Stack<DirectoryInfo>();
		stack.Push(new DirectoryInfo(root));
		while (stack.Count > 0)
		{
			if (ct.IsCancellationRequested || stopwatch.Elapsed > budget)
			{
				return null;
			}
			DirectoryInfo directoryInfo = stack.Pop();
			IEnumerable<FileSystemInfo> enumerable;
			try
			{
				enumerable = directoryInfo.EnumerateFileSystemInfos();
			}
			catch
			{
				continue;
			}
			try
			{
				foreach (FileSystemInfo item2 in enumerable)
				{
					if (stopwatch.Elapsed > budget)
					{
						return null;
					}
					FileAttributes attributes;
					try
					{
						attributes = item2.Attributes;
					}
					catch
					{
						continue;
					}
					if ((!o.Hidden && (attributes & FileAttributes.Hidden) != 0) || (!o.SystemFiles && (attributes & FileAttributes.System) != 0))
					{
						continue;
					}
					if (item2 is DirectoryInfo item)
					{
						if ((attributes & FileAttributes.ReparsePoint) == 0 && o.Recurse)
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
			catch
			{
			}
		}
		return num;
	}

	public static ScanProgress For(string root, SpaceOptions o, TimeSpan budget, CancellationToken ct)
	{
		ScanProgress scanProgress = new ScanProgress();
		if (IsVolumeRoot(root))
		{
			long num = VolumeUsed(root);
			if (num > 0)
			{
				scanProgress.Mode = Basis.Volume;
				scanProgress.Total = num;
				return scanProgress;
			}
		}
		long? num2 = PreCount(root, o, budget, ct);
		if (num2.HasValue && num2.Value > 0)
		{
			scanProgress.Mode = Basis.PreCount;
			scanProgress.Total = num2.Value;
		}
		return scanProgress;
	}
}
