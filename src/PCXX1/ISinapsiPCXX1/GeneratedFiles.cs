using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;

namespace ISinapsiPCXX1;

internal static class GeneratedFiles
{
	internal sealed class Item
	{
		public string Path = "";

		public string Category = "";

		public long Size;
	}

	private sealed class Entry
	{
		public string Path = "";

		public long Size;

		public long WriteTicks;
	}

	[CompilerGenerated]
	private sealed class _003CFilesIn_003Ed__14 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private string dir;

		public string _003C_003E3__dir;

		private Regex name;

		public Regex _003C_003E3__name;

		private string[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		string IEnumerator<string>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CFilesIn_003Ed__14(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003C_003E7__wrap1 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				goto IL_00a0;
			}
			_003C_003E1__state = -1;
			if (!Directory.Exists(dir) || IsReparse(dir))
			{
				return false;
			}
			string[] files;
			try
			{
				files = Directory.GetFiles(dir, "*", SearchOption.TopDirectoryOnly);
			}
			catch
			{
				return false;
			}
			_003C_003E7__wrap1 = files;
			_003C_003E7__wrap2 = 0;
			goto IL_00ae;
			IL_00ae:
			if (_003C_003E7__wrap2 < _003C_003E7__wrap1.Length)
			{
				string path = _003C_003E7__wrap1[_003C_003E7__wrap2];
				if (name.IsMatch(Path.GetFileName(path)) && !IsReparse(path))
				{
					_003C_003E2__current = path;
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_00a0;
			}
			_003C_003E7__wrap1 = null;
			return false;
			IL_00a0:
			_003C_003E7__wrap2++;
			goto IL_00ae;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			_003CFilesIn_003Ed__14 _003CFilesIn_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CFilesIn_003Ed__ = this;
			}
			else
			{
				_003CFilesIn_003Ed__ = new _003CFilesIn_003Ed__14(0);
			}
			_003CFilesIn_003Ed__.dir = _003C_003E3__dir;
			_003CFilesIn_003Ed__.name = _003C_003E3__name;
			return _003CFilesIn_003Ed__;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<string>)this).GetEnumerator();
		}
	}

	private static readonly object Lock = new object();

	private static readonly Regex ReportName = new Regex("^((?:PCXX1|PCTOOLS)_Report_.+\\.(txt|pdf)|battery-report_.+\\.html|(?:PCXX1|PCTOOLS)_Log_.+\\.(txt|pdf)|(?:PCXX1|PCTOOLS)_Scansione_.+\\.(csv|pdf))$", RegexOptions.IgnoreCase);

	private static readonly Regex LogName = new Regex("^(?:PCXX1|PCTOOLS)_.+\\.log$", RegexOptions.IgnoreCase);

	private static readonly Regex BackupName = new Regex("^hosts_\\d{8}_\\d{6}\\.bak$", RegexOptions.IgnoreCase);

	private static readonly Regex CrashName = new Regex("^(?:PCXX1|PCTOOLS)_(Crash|Errore)_.+\\.txt$", RegexOptions.IgnoreCase);

	private static readonly Regex ExtraName = new Regex("^((?:PCXX1|PCTOOLS)_Report_.+\\.(txt|pdf)|battery-report_.+\\.html|(?:PCXX1|PCTOOLS)_Log_.+\\.(txt|pdf)|(?:PCXX1|PCTOOLS)_Scansione_.+\\.(csv|pdf)|LICENZA\\.txt)$", RegexOptions.IgnoreCase);

	public static string ManifestPath => Path.Combine(AppPaths.DataDir, "file-generati.txt");

	public static string CrashDir => Path.Combine(string.IsNullOrEmpty(AppPaths.DataDir) ? AppPaths.ProgramDataRoot : AppPaths.DataDir, "Crash");

	public static void Register(string path)
	{
		try
		{
			FileInfo fileInfo = new FileInfo(path);
			if (!fileInfo.Exists)
			{
				return;
			}
			lock (Lock)
			{
				Directory.CreateDirectory(AppPaths.DataDir);
				File.AppendAllText(ManifestPath, $"{fileInfo.FullName}\t{fileInfo.Length}\t{fileInfo.LastWriteTimeUtc.Ticks}{Environment.NewLine}", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			}
		}
		catch
		{
		}
	}

	private static List<Entry> ReadManifest()
	{
		List<Entry> list = new List<Entry>();
		try
		{
			if (!File.Exists(ManifestPath))
			{
				return list;
			}
			string[] array = File.ReadAllLines(ManifestPath, Encoding.UTF8);
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(new char[1] { '\t' });
				if (array2.Length == 3 && long.TryParse(array2[1], out var result) && long.TryParse(array2[2], out var result2))
				{
					list.Add(new Entry
					{
						Path = array2[0],
						Size = result,
						WriteTicks = result2
					});
				}
			}
		}
		catch
		{
		}
		return list;
	}

	[IteratorStateMachine(typeof(_003CFilesIn_003Ed__14))]
	private static IEnumerable<string> FilesIn(string dir, Regex name)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CFilesIn_003Ed__14(-2)
		{
			_003C_003E3__dir = dir,
			_003C_003E3__name = name
		};
	}

	private static bool IsReparse(string path)
	{
		try
		{
			return (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0;
		}
		catch
		{
			return true;
		}
	}

	private static bool IsUnder(string path, string dir)
	{
		string text = Path.GetFullPath(path).TrimEnd(new char[1] { '\\' }) + "\\";
		string value = Path.GetFullPath(dir).TrimEnd(new char[1] { '\\' }) + "\\";
		return text.StartsWith(value, StringComparison.OrdinalIgnoreCase);
	}

	public static List<Item> Collect(out List<string> untracked)
	{
		List<Item> items = new List<Item>();
		HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		bool flag = IsUnder(AppPaths.ReportDir, AppPaths.DataDir);
		if (flag)
		{
			foreach (string item in FilesIn(AppPaths.ReportDir, ReportName))
			{
				Add(item, "Report");
			}
		}
		foreach (string item2 in FilesIn(AppPaths.LogDir, LogName))
		{
			Add(item2, "Log");
		}
		foreach (string item3 in FilesIn(AppPaths.BackupDir, BackupName))
		{
			Add(item3, "Backup");
		}
		foreach (string item4 in FilesIn(CrashDir, CrashName))
		{
			Add(item4, "Rapporti di errore");
		}
		foreach (Entry item5 in ReadManifest())
		{
			try
			{
				FileInfo fileInfo = new FileInfo(item5.Path);
				if (fileInfo.Exists && !IsReparse(fileInfo.FullName) && ExtraName.IsMatch(fileInfo.Name) && fileInfo.Length == item5.Size && fileInfo.LastWriteTimeUtc.Ticks == item5.WriteTicks)
				{
					Add(fileInfo.FullName, fileInfo.Name.Equals("LICENZA.txt", StringComparison.OrdinalIgnoreCase) ? "Altro" : "Report");
				}
			}
			catch
			{
			}
		}
		untracked = new List<string>();
		if (!flag)
		{
			foreach (string item6 in FilesIn(AppPaths.ReportDir, ReportName))
			{
				if (!seen.Contains(Path.GetFullPath(item6)))
				{
					untracked.Add(item6);
				}
			}
		}
		return items;
		void Add(string path, string cat)
		{
			if (seen.Add(Path.GetFullPath(path)))
			{
				long size = 0L;
				try
				{
					size = new FileInfo(path).Length;
				}
				catch
				{
				}
				items.Add(new Item
				{
					Path = path,
					Category = cat,
					Size = size
				});
			}
		}
	}

	public static (int files, long bytes, List<string> errors) Delete(IEnumerable<Item> items)
	{
		int num = 0;
		long num2 = 0L;
		List<string> list = new List<string>();
		foreach (Item item in items)
		{
			try
			{
				if (IsReparse(item.Path))
				{
					list.Add(item.Path + ": collegamento, non eliminato");
					continue;
				}
				File.Delete(item.Path);
				num++;
				num2 += item.Size;
			}
			catch (Exception ex)
			{
				list.Add(item.Path + ": " + ex.Message);
			}
		}
		lock (Lock)
		{
			try
			{
				List<string> list2 = (from e in ReadManifest()
					where File.Exists(e.Path)
					select $"{e.Path}\t{e.Size}\t{e.WriteTicks}").ToList();
				if (list2.Count == 0)
				{
					if (File.Exists(ManifestPath))
					{
						File.Delete(ManifestPath);
					}
				}
				else
				{
					File.WriteAllLines(ManifestPath, list2, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
				}
			}
			catch
			{
			}
		}
		return (files: num, bytes: num2, errors: list);
	}
}
