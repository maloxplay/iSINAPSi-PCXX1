using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace ISinapsiPCXX1;

internal static class ForcedRemoval
{
	[CompilerGenerated]
	private sealed class _003CSafeDirsDeep_003Ed__9 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private string root;

		public string _003C_003E3__root;

		private string[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		private string _003Cd_003E5__4;

		private IEnumerator<string> _003C_003E7__wrap4;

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
		public _003CSafeDirsDeep_003Ed__9(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 2)
			{
				try
				{
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			}
			_003C_003E7__wrap1 = null;
			_003Cd_003E5__4 = null;
			_003C_003E7__wrap4 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			try
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = Directory.GetDirectories(root);
					_003C_003E7__wrap2 = 0;
					goto IL_0103;
				case 1:
					_003C_003E1__state = -1;
					_003C_003E7__wrap4 = SafeDirsDeep(_003Cd_003E5__4).GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_00d4;
				case 2:
					{
						_003C_003E1__state = -3;
						goto IL_00d4;
					}
					IL_00d4:
					if (_003C_003E7__wrap4.MoveNext())
					{
						string current = _003C_003E7__wrap4.Current;
						_003C_003E2__current = current;
						_003C_003E1__state = 2;
						return true;
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap4 = null;
					_003Cd_003E5__4 = null;
					goto IL_00f5;
					IL_00f5:
					_003C_003E7__wrap2++;
					goto IL_0103;
					IL_0103:
					if (_003C_003E7__wrap2 < _003C_003E7__wrap1.Length)
					{
						_003Cd_003E5__4 = _003C_003E7__wrap1[_003C_003E7__wrap2];
						if ((File.GetAttributes(_003Cd_003E5__4) & FileAttributes.ReparsePoint) == 0)
						{
							_003C_003E2__current = _003Cd_003E5__4;
							_003C_003E1__state = 1;
							return true;
						}
						goto IL_00f5;
					}
					_003C_003E7__wrap1 = null;
					return false;
				}
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap4 != null)
			{
				_003C_003E7__wrap4.Dispose();
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			_003CSafeDirsDeep_003Ed__9 _003CSafeDirsDeep_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CSafeDirsDeep_003Ed__ = this;
			}
			else
			{
				_003CSafeDirsDeep_003Ed__ = new _003CSafeDirsDeep_003Ed__9(0);
			}
			_003CSafeDirsDeep_003Ed__.root = _003C_003E3__root;
			return _003CSafeDirsDeep_003Ed__;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<string>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class _003CSafeFiles_003Ed__10 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private string root;

		public string _003C_003E3__root;

		private string[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		private IEnumerator<string> _003C_003E7__wrap3;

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
		public _003CSafeFiles_003Ed__10(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 2)
			{
				try
				{
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			}
			_003C_003E7__wrap1 = null;
			_003C_003E7__wrap3 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			try
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = Directory.GetFiles(root);
					_003C_003E7__wrap2 = 0;
					goto IL_0079;
				case 1:
					_003C_003E1__state = -1;
					_003C_003E7__wrap2++;
					goto IL_0079;
				case 2:
					{
						_003C_003E1__state = -3;
						_003C_003E7__wrap2++;
						goto IL_0109;
					}
					IL_0079:
					if (_003C_003E7__wrap2 < _003C_003E7__wrap1.Length)
					{
						string text = _003C_003E7__wrap1[_003C_003E7__wrap2];
						_003C_003E2__current = text;
						_003C_003E1__state = 1;
						return true;
					}
					_003C_003E7__wrap1 = null;
					_003C_003E7__wrap3 = SafeDirsDeep(root).GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_0120;
					IL_0120:
					if (_003C_003E7__wrap3.MoveNext())
					{
						string current = _003C_003E7__wrap3.Current;
						_003C_003E7__wrap1 = Directory.GetFiles(current);
						_003C_003E7__wrap2 = 0;
						goto IL_0109;
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap3 = null;
					return false;
					IL_0109:
					if (_003C_003E7__wrap2 < _003C_003E7__wrap1.Length)
					{
						string text2 = _003C_003E7__wrap1[_003C_003E7__wrap2];
						_003C_003E2__current = text2;
						_003C_003E1__state = 2;
						return true;
					}
					_003C_003E7__wrap1 = null;
					goto IL_0120;
				}
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap3 != null)
			{
				_003C_003E7__wrap3.Dispose();
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			_003CSafeFiles_003Ed__10 _003CSafeFiles_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CSafeFiles_003Ed__ = this;
			}
			else
			{
				_003CSafeFiles_003Ed__ = new _003CSafeFiles_003Ed__10(0);
			}
			_003CSafeFiles_003Ed__.root = _003C_003E3__root;
			return _003CSafeFiles_003Ed__;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<string>)this).GetEnumerator();
		}
	}

	private const int MOVEFILE_DELAY_UNTIL_REBOOT = 4;

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool MoveFileEx(string lpExistingFileName, string? lpNewFileName, int dwFlags);

	public static bool DeleteAtReboot(string path)
	{
		try
		{
			return MoveFileEx(path, null, 4);
		}
		catch
		{
			return false;
		}
	}

	public static List<(int pid, string name, string path)> ProcessesUsing(IEnumerable<string> paths)
	{
		List<string> source = paths.Where((string p) => p != "").ToList();
		List<(int, string, string)> list = new List<(int, string, string)>();
		int id = Process.GetCurrentProcess().Id;
		Process[] processes = Process.GetProcesses();
		foreach (Process process in processes)
		{
			try
			{
				if (process.Id != id && process.Id > 4)
				{
					string file = process.MainModule?.FileName ?? "";
					if (file != "" && source.Any((string t) => RemovalPolicy.IsUnder(file, t)))
					{
						list.Add((process.Id, process.ProcessName, file));
					}
				}
			}
			catch
			{
			}
			finally
			{
				process.Dispose();
			}
		}
		return list;
	}

	public static bool Kill(int pid)
	{
		try
		{
			using Process process = Process.GetProcessById(pid);
			process.Kill();
			process.WaitForExit(5000);
			return process.HasExited;
		}
		catch
		{
			return false;
		}
	}

	public static bool TakeOwnership(string path, Func<string, string, int> run)
	{
		string arg = ProcessRunner.Sys32("icacls.exe");
		bool flag = Directory.Exists(path);
		int num = run(arg, "\"" + path + "\" /setowner *S-1-5-32-544" + (flag ? " /t" : "") + " /c /q");
		int num2 = run(arg, "\"" + path + "\" /grant *S-1-5-32-544:F" + (flag ? " /t" : "") + " /c /q");
		if (num == 0)
		{
			return num2 == 0;
		}
		return false;
	}

	public static int ForceQuarantine(string session, Leftover l, int n, Func<string, string, int> run)
	{
		string path = l.Path;
		if (Uninstaller.IsProtectedPath(path))
		{
			throw new IOException("percorso protetto: non toccato");
		}
		string text = Path.Combine(session, $"f{n:000}_" + Path.GetFileName(path.TrimEnd(new char[1] { '\\' })));
		bool flag = Directory.Exists(path);
		if (!flag && !File.Exists(path))
		{
			return 0;
		}
		if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
		{
			throw new IOException("collegamento (reparse point): non toccato");
		}
		try
		{
			CopyShared(path, text, flag);
		}
		catch (UnauthorizedAccessException)
		{
			TakeOwnership(path, run);
			CopyShared(path, text, flag);
		}
		Uninstaller.ManifestLine(session, flag ? "DIR" : "FILE", path, text);
		int num = 0;
		foreach (string item in flag ? SafeFiles(path).ToList() : new List<string> { path })
		{
			try
			{
				File.SetAttributes(item, FileAttributes.Normal);
				File.Delete(item);
			}
			catch
			{
				if (DeleteAtReboot(item))
				{
					num++;
					Uninstaller.ManifestLine(session, "REBOOT", item, "-");
					continue;
				}
				throw new IOException("impossibile eliminare o pianificare al riavvio: " + item);
			}
		}
		if (flag)
		{
			foreach (string item2 in (from x in SafeDirsDeep(path)
				orderby x.Length descending
				select x).Concat(new string[1] { path }))
			{
				try
				{
					Directory.Delete(item2, recursive: false);
				}
				catch
				{
					if (DeleteAtReboot(item2))
					{
						num++;
						Uninstaller.ManifestLine(session, "REBOOT", item2, "-");
					}
				}
			}
		}
		return num;
	}

	private static void CopyShared(string src, string dst, bool isDir)
	{
		if (!isDir)
		{
			CopyFileShared(src, dst);
			return;
		}
		Directory.CreateDirectory(dst);
		string[] files = Directory.GetFiles(src);
		foreach (string text in files)
		{
			CopyFileShared(text, Path.Combine(dst, Path.GetFileName(text)));
		}
		files = Directory.GetDirectories(src);
		foreach (string text2 in files)
		{
			if ((File.GetAttributes(text2) & FileAttributes.ReparsePoint) == 0)
			{
				CopyShared(text2, Path.Combine(dst, Path.GetFileName(text2)), isDir: true);
			}
		}
	}

	private static void CopyFileShared(string src, string dst)
	{
		using (FileStream fileStream = new FileStream(src, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
		{
			using FileStream destination = new FileStream(dst, FileMode.CreateNew, FileAccess.Write);
			fileStream.CopyTo(destination);
		}
		try
		{
			File.SetLastWriteTimeUtc(dst, File.GetLastWriteTimeUtc(src));
		}
		catch
		{
		}
	}

	[IteratorStateMachine(typeof(_003CSafeDirsDeep_003Ed__9))]
	private static IEnumerable<string> SafeDirsDeep(string root)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CSafeDirsDeep_003Ed__9(-2)
		{
			_003C_003E3__root = root
		};
	}

	[IteratorStateMachine(typeof(_003CSafeFiles_003Ed__10))]
	private static IEnumerable<string> SafeFiles(string root)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CSafeFiles_003Ed__10(-2)
		{
			_003C_003E3__root = root
		};
	}

	public static string RemoveValue(string session, Leftover l, int n, Func<string, string, int> run)
	{
		string text = Uninstaller.ExportKey(session, l, n, run);
		using (RegistryKey registryKey = RegistryKey.OpenBaseKey(l.Hive, l.View))
		{
			using RegistryKey registryKey2 = registryKey.OpenSubKey(l.SubKey, writable: true);
			registryKey2?.DeleteValue(l.ValueName, throwOnMissingValue: false);
		}
		Uninstaller.ManifestLine(session, "REGVAL", ((l.Hive == RegistryHive.LocalMachine) ? "HKLM\\" : "HKCU\\") + l.SubKey + " › " + l.ValueName + ((l.View == RegistryView.Registry32) ? "|32" : ""), text);
		return text;
	}

	private static int RemoveFirewallRuleCom(string name, string app)
	{
		dynamic val = Activator.CreateInstance(Type.GetTypeFromProgID("HNetCfg.FwPolicy2") ?? throw new IOException("Windows Firewall non disponibile"));
		List<object> list = new List<object>();
		foreach (dynamic item in val.Rules)
		{
			string a = item.Name ?? "";
			string name2 = item.ApplicationName ?? "";
			if (string.Equals(a, name, StringComparison.OrdinalIgnoreCase) && (!(app != "") || string.Equals(Environment.ExpandEnvironmentVariables(name2), app, StringComparison.OrdinalIgnoreCase)))
			{
				list.Add(item);
			}
		}
		int num = 0;
		foreach (dynamic item2 in list)
		{
			string text = "iSINAPSi-PCXX1-rimozione-" + Guid.NewGuid().ToString("N");
			item2.Name = text;
			val.Rules.Remove(text);
			num++;
		}
		return num;
	}

	public static string RemoveFirewallRule(string session, Leftover l, int n, Func<string, string, int> run)
	{
		string[] array = l.Detail.Split(new char[1] { '|' });
		string text = array[0];
		string text2 = ((array.Length > 1) ? array[1] : "");
		if (text == "" || text.StartsWith("@"))
		{
			throw new IOException("regola senza nome o con nome localizzato: rimuoverla da Windows Defender Firewall");
		}
		string text3 = Uninstaller.ExportKey(session, l, n, run);
		if (RemoveFirewallRuleCom(text, (text2 == "") ? "" : Environment.ExpandEnvironmentVariables(text2)) == 0)
		{
			throw new IOException("regola non trovata o non rimossa");
		}
		Uninstaller.ManifestLine(session, "FWRULE", text, text3);
		return text3;
	}
}
