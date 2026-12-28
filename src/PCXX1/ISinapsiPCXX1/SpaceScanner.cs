using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security;
using System.Text.RegularExpressions;
using System.Threading;

namespace ISinapsiPCXX1;

internal static class SpaceScanner
{
	public static SpaceNode Scan(string root, SpaceOptions o, CancellationToken ct, Action<string, long, long>? progress, out SpaceStats stats, SpaceStats? live = null)
	{
		Action<string, long, long> progress2 = progress;
		SpaceStats st = live ?? new SpaceStats();
		Stopwatch stopwatch = Stopwatch.StartNew();
		DirectoryInfo directoryInfo = new DirectoryInfo(root);
		if (!directoryInfo.Exists)
		{
			throw new DirectoryNotFoundException("Percorso non trovato: " + root);
		}
		List<Regex> rx = o.Exclude.Where((string e) => e.Trim() != "" && !IsPathRule(e)).Select(Glob).ToList();
		List<string> paths = (from e in o.Exclude
			where e.Trim() != "" && IsPathRule(e)
			select Full(e.Trim())).ToList();
		SpaceNode spaceNode = new SpaceNode
		{
			Name = directoryInfo.FullName,
			Path = directoryInfo.FullName,
			IsDir = true,
			Modified = SafeTime(directoryInfo)
		};
		int lastTick = Environment.TickCount;
		Walk(directoryInfo, spaceNode, o, rx, paths, st, ct, delegate(string p)
		{
			if (progress2 != null)
			{
				int tickCount = Environment.TickCount;
				if (tickCount - lastTick >= 250)
				{
					lastTick = tickCount;
					progress2(p, st.Files, st.Bytes);
				}
			}
		}, 0);
		Aggregate(spaceNode);
		st.Cancelled = ct.IsCancellationRequested;
		st.Elapsed = stopwatch.Elapsed;
		stats = st;
		return spaceNode;
	}

	private static bool IsPathRule(string e)
	{
		if (!Enumerable.Contains(e, '\\'))
		{
			return Enumerable.Contains(e, '/');
		}
		return true;
	}

	private static string Full(string p)
	{
		try
		{
			return Path.GetFullPath(p).TrimEnd('\\', '/');
		}
		catch
		{
			return p.TrimEnd('\\', '/');
		}
	}

	public static Regex Glob(string pattern)
	{
		return new Regex("^" + Regex.Escape(pattern.Trim()).Replace("\\*", ".*").Replace("\\?", ".") + "$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
	}

	public static bool IsExcluded(string name, string fullPath, IList<Regex> names, IList<string> paths)
	{
		foreach (Regex name2 in names)
		{
			if (name2.IsMatch(name))
			{
				return true;
			}
		}
		foreach (string path in paths)
		{
			if (!string.Equals(fullPath.TrimEnd('\\', '/'), path, StringComparison.OrdinalIgnoreCase))
			{
				char directorySeparatorChar = Path.DirectorySeparatorChar;
				if (!fullPath.StartsWith(path + directorySeparatorChar, StringComparison.OrdinalIgnoreCase) && !fullPath.StartsWith(path + "\\", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
			}
			return true;
		}
		return false;
	}

	private static DateTime SafeTime(FileSystemInfo f)
	{
		try
		{
			return f.LastWriteTime;
		}
		catch
		{
			return DateTime.MinValue;
		}
	}

	private static void Walk(DirectoryInfo dir, SpaceNode node, SpaceOptions o, IList<Regex> rx, IList<string> paths, SpaceStats st, CancellationToken ct, Action<string> tick, int depth)
	{
		if (ct.IsCancellationRequested)
		{
			return;
		}
		st.Dirs++;
		st.Current = dir.FullName;
		tick(dir.FullName);
		IEnumerable<FileSystemInfo> enumerable;
		try
		{
			enumerable = dir.EnumerateFileSystemInfos().ToList();
		}
		catch (UnauthorizedAccessException)
		{
			Deny(node, st);
			return;
		}
		catch (SecurityException)
		{
			Deny(node, st);
			return;
		}
		catch (IOException)
		{
			st.Errors++;
			Deny(node, st);
			return;
		}
		foreach (FileSystemInfo item in enumerable)
		{
			if (ct.IsCancellationRequested)
			{
				break;
			}
			FileAttributes attributes;
			try
			{
				attributes = item.Attributes;
			}
			catch
			{
				st.Errors++;
				continue;
			}
			if ((!o.Hidden && (attributes & FileAttributes.Hidden) != 0) || (!o.SystemFiles && (attributes & FileAttributes.System) != 0))
			{
				continue;
			}
			if (IsExcluded(item.Name, item.FullName, rx, paths))
			{
				st.Excluded++;
			}
			else if (item is DirectoryInfo directoryInfo)
			{
				SpaceNode spaceNode = new SpaceNode
				{
					Name = directoryInfo.Name,
					Path = directoryInfo.FullName,
					IsDir = true,
					Modified = SafeTime(directoryInfo),
					Parent = node
				};
				node.Children.Add(spaceNode);
				if ((attributes & FileAttributes.ReparsePoint) != 0)
				{
					spaceNode.Link = true;
					st.Links++;
				}
				else if (!o.Recurse)
				{
					spaceNode.NotScanned = true;
				}
				else if (depth > 400)
				{
					spaceNode.NotScanned = true;
				}
				else
				{
					Walk(directoryInfo, spaceNode, o, rx, paths, st, ct, tick, depth + 1);
				}
			}
			else if (item is FileInfo fileInfo)
			{
				long num = 0L;
				try
				{
					num = fileInfo.Length;
				}
				catch
				{
					st.Errors++;
				}
				SpaceNode spaceNode2 = new SpaceNode
				{
					Name = fileInfo.Name,
					Path = fileInfo.FullName,
					Size = num,
					Files = 1L,
					Ext = ExtOf(fileInfo.Name),
					Modified = SafeTime(fileInfo),
					Parent = node
				};
				if ((attributes & FileAttributes.ReparsePoint) != 0)
				{
					spaceNode2.Link = true;
				}
				node.Children.Add(spaceNode2);
				st.Files++;
				st.Bytes += num;
			}
		}
	}

	private static void Deny(SpaceNode node, SpaceStats st)
	{
		node.Denied = true;
		st.Denied++;
		if (st.DeniedPaths.Count < 200)
		{
			st.DeniedPaths.Add(node.Path);
		}
	}

	public static string ExtOf(string name)
	{
		int num = name.LastIndexOf('.');
		if (num <= 0 || num == name.Length - 1)
		{
			return "";
		}
		string text = name.Substring(num).ToLowerInvariant();
		if (text.Length <= 12)
		{
			return text;
		}
		return "";
	}

	public static void Aggregate(SpaceNode n)
	{
		if (!n.IsDir)
		{
			return;
		}
		long num = 0L;
		long num2 = 0L;
		foreach (SpaceNode child in n.Children)
		{
			Aggregate(child);
			num += child.Size;
			num2 += child.Files;
		}
		n.Size = num;
		n.Files = num2;
		n.Children.Sort((SpaceNode x, SpaceNode y) => y.Size.CompareTo(x.Size));
	}

	public static string Human(long b)
	{
		string[] array = new string[5] { "byte", "KB", "MB", "GB", "TB" };
		double num = b;
		int num2 = 0;
		while (num >= 1024.0 && num2 < array.Length - 1)
		{
			num /= 1024.0;
			num2++;
		}
		if (num2 != 0)
		{
			return $"{num:0.##} {array[num2]}";
		}
		return $"{b} byte";
	}
}
