using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;

namespace ISinapsiPCXX1;

internal static class Duplicates
{
	public sealed class DupFile
	{
		public string Path = "";

		public long Size;

		public DateTime Modified;

		public bool Selected;
	}

	public sealed class Group
	{
		public long Size;

		public string Hash = "";

		public List<DupFile> Files = new List<DupFile>();

		public long Recoverable => Size * Math.Max(0, Files.Count - 1);

		public long SelectedBytes => Size * Files.Count((DupFile f) => f.Selected);
	}

	public enum Keep
	{
		PiuRecente,
		PiuVecchio,
		PercorsoPreferito
	}

	public sealed class Stats
	{
		public int Candidates;

		public int AfterPartial;

		public int Unreadable;

		public long BytesHashed;

		public bool Cancelled;
	}

	public const int PartialBlock = 65536;

	public static List<Group> Find(IEnumerable<DupFile> files, long minSize, CancellationToken ct, Action<string, int>? progress, out Stats stats, Func<string, bool, byte[]>? hasher = null)
	{
		Stats stats2 = new Stats();
		if (hasher == null)
		{
			hasher = Hash;
		}
		List<IGrouping<long, DupFile>> list = (from f in files
			where f.Size >= Math.Max(1L, minSize)
			group f by f.Size into g
			where g.Count() > 1
			select g).ToList();
		stats2.Candidates = list.Sum((IGrouping<long, DupFile> g) => g.Count());
		int num = Math.Max(1, stats2.Candidates);
		int num2 = 0;
		List<Group> list2 = new List<Group>();
		foreach (IGrouping<long, DupFile> item2 in list)
		{
			if (ct.IsCancellationRequested)
			{
				break;
			}
			List<(DupFile, string)> list3 = new List<(DupFile, string)>();
			foreach (DupFile item3 in item2)
			{
				if (ct.IsCancellationRequested)
				{
					break;
				}
				progress?.Invoke(item3.Path, (int)((long)num2++ * 100L / num));
				try
				{
					list3.Add((item3, Hex(hasher(item3.Path, arg2: true))));
					stats2.BytesHashed += Math.Min(item3.Size, 131072L);
				}
				catch
				{
					stats2.Unreadable++;
				}
			}
			foreach (IGrouping<string, (DupFile, string)> item4 in from x in list3
				group x by x.Item2 into g
				where g.Count() > 1
				select g)
			{
				stats2.AfterPartial += item4.Count();
				List<(DupFile, string)> list4 = new List<(DupFile, string)>();
				if (item2.Key <= 131072)
				{
					list4.AddRange(item4);
				}
				else
				{
					foreach (var item5 in item4)
					{
						DupFile item = item5.Item1;
						if (ct.IsCancellationRequested)
						{
							break;
						}
						try
						{
							list4.Add((item, Hex(hasher(item.Path, arg2: false))));
							stats2.BytesHashed += item.Size;
						}
						catch
						{
							stats2.Unreadable++;
						}
					}
				}
				foreach (IGrouping<string, (DupFile, string)> item6 in from x in list4
					group x by x.Item2 into g
					where g.Count() > 1
					select g)
				{
					list2.Add(new Group
					{
						Size = item2.Key,
						Hash = item6.Key,
						Files = item6.Select<(DupFile, string), DupFile>(((DupFile f, string h) x) => x.f).OrderBy<DupFile, string>((DupFile x) => x.Path, StringComparer.OrdinalIgnoreCase).ToList()
					});
				}
			}
		}
		stats2.Cancelled = ct.IsCancellationRequested;
		stats = stats2;
		return list2.OrderByDescending((Group g) => g.Recoverable).ToList();
	}

	public static byte[] Hash(string path, bool partial)
	{
		using SHA256 sHA = SHA256.Create();
		using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete, 65536, FileOptions.SequentialScan);
		if (!partial || fileStream.Length <= 131072)
		{
			return sHA.ComputeHash(fileStream);
		}
		byte[] array = new byte[65536];
		int inputCount = Read(fileStream, array);
		sHA.TransformBlock(array, 0, inputCount, null, 0);
		fileStream.Seek(-65536L, SeekOrigin.End);
		inputCount = Read(fileStream, array);
		sHA.TransformBlock(array, 0, inputCount, null, 0);
		byte[] bytes = BitConverter.GetBytes(fileStream.Length);
		sHA.TransformFinalBlock(bytes, 0, bytes.Length);
		return sHA.Hash;
	}

	private static int Read(Stream s, byte[] b)
	{
		int i;
		int num;
		for (i = 0; i < b.Length; i += num)
		{
			if ((num = s.Read(b, i, b.Length - i)) <= 0)
			{
				break;
			}
		}
		return i;
	}

	private static string Hex(byte[] h)
	{
		return BitConverter.ToString(h).Replace("-", "").ToLowerInvariant();
	}

	public static void AutoSelect(IEnumerable<Group> groups, Keep rule, string preferred = "")
	{
		foreach (Group group in groups)
		{
			DupFile dupFile = KeepOf(group, rule, preferred);
			foreach (DupFile file in group.Files)
			{
				file.Selected = file != dupFile;
			}
		}
	}

	public static DupFile KeepOf(Group g, Keep rule, string preferred)
	{
		DupFile result = g.Files.OrderByDescending((DupFile f) => f.Modified).ThenBy<DupFile, string>((DupFile f) => f.Path, StringComparer.OrdinalIgnoreCase).First();
		switch (rule)
		{
		case Keep.PiuVecchio:
			return g.Files.OrderBy((DupFile f) => f.Modified).ThenBy<DupFile, string>((DupFile f) => f.Path, StringComparer.OrdinalIgnoreCase).First();
		case Keep.PercorsoPreferito:
		{
			string p = (preferred ?? "").Trim().TrimEnd('\\', '/');
			if (p != "")
			{
				DupFile dupFile = (from f in g.Files
					where f.Path.StartsWith(p + "\\", StringComparison.OrdinalIgnoreCase) || f.Path.StartsWith(p + "/", StringComparison.OrdinalIgnoreCase)
					orderby f.Modified descending
					select f).FirstOrDefault();
				if (dupFile != null)
				{
					return dupFile;
				}
			}
			return result;
		}
		default:
			return result;
		}
	}

	public static int EnforceKeepOne(IEnumerable<Group> groups, Keep rule = Keep.PiuRecente, string preferred = "")
	{
		int num = 0;
		foreach (Group group in groups)
		{
			if (group.Files.Count > 0 && group.Files.All((DupFile f) => f.Selected))
			{
				KeepOf(group, rule, preferred).Selected = false;
				num++;
			}
		}
		return num;
	}

	public static bool CanSelect(Group g, DupFile f)
	{
		if (!f.Selected)
		{
			return g.Files.Count((DupFile x) => !x.Selected) > 1;
		}
		return true;
	}
}
