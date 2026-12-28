using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;

namespace ISinapsiPCXX1;

internal static class BrowserCleaner
{
	public sealed class Browser
	{
		public string Name = "";

		public string[] Processes = new string[0];

		public Func<IEnumerable<string>> Profiles = () => new string[0];

		public Func<string, IEnumerable<string>> CacheDirs = (string p) => new string[0];

		public Func<string, IEnumerable<string>> HistoryFiles = (string p) => new string[0];

		public Func<string, IEnumerable<string>> CookieFiles = (string p) => new string[0];

		public string HistoryNote = "";
	}

	[CompilerGenerated]
	private sealed class _003CChromiumProfiles_003Ed__5 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private string userData;

		public string _003C_003E3__userData;

		private IEnumerator<string> _003C_003E7__wrap1;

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
		public _003CChromiumProfiles_003Ed__5(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 1)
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
					if (!Directory.Exists(userData))
					{
						return false;
					}
					_003C_003E7__wrap1 = Directory.EnumerateDirectories(userData).GetEnumerator();
					_003C_003E1__state = -3;
					break;
				case 1:
					_003C_003E1__state = -3;
					break;
				}
				while (_003C_003E7__wrap1.MoveNext())
				{
					string current = _003C_003E7__wrap1.Current;
					string fileName = Path.GetFileName(current);
					if (fileName == "Default" || fileName.StartsWith("Profile ", StringComparison.Ordinal) || fileName == "Guest Profile")
					{
						_003C_003E2__current = current;
						_003C_003E1__state = 1;
						return true;
					}
				}
				_003C_003Em__Finally1();
				_003C_003E7__wrap1 = null;
				return false;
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
			if (_003C_003E7__wrap1 != null)
			{
				_003C_003E7__wrap1.Dispose();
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
			_003CChromiumProfiles_003Ed__5 _003CChromiumProfiles_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CChromiumProfiles_003Ed__ = this;
			}
			else
			{
				_003CChromiumProfiles_003Ed__ = new _003CChromiumProfiles_003Ed__5(0);
			}
			_003CChromiumProfiles_003Ed__.userData = _003C_003E3__userData;
			return _003CChromiumProfiles_003Ed__;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<string>)this).GetEnumerator();
		}
	}

	private static string Local => Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

	private static string Roaming => Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

	[IteratorStateMachine(typeof(_003CChromiumProfiles_003Ed__5))]
	private static IEnumerable<string> ChromiumProfiles(string userData)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CChromiumProfiles_003Ed__5(-2)
		{
			_003C_003E3__userData = userData
		};
	}

	private static IEnumerable<string> ChromiumCache(string p, string? localProfile = null)
	{
		string path = localProfile ?? p;
		return new string[4]
		{
			Path.Combine(path, "Cache"),
			Path.Combine(path, "Code Cache"),
			Path.Combine(path, "GPUCache"),
			Path.Combine(p, "Service Worker", "CacheStorage")
		};
	}

	private static IEnumerable<string> ChromiumHistory(string p)
	{
		string p2 = p;
		return new string[3] { "History", "History-journal", "Visited Links" }.Select((string f) => Path.Combine(p2, f));
	}

	private static IEnumerable<string> ChromiumCookies(string p)
	{
		return new string[4]
		{
			Path.Combine(p, "Network", "Cookies"),
			Path.Combine(p, "Network", "Cookies-journal"),
			Path.Combine(p, "Cookies"),
			Path.Combine(p, "Cookies-journal")
		};
	}

	public static List<Browser> All()
	{
		List<Browser> list = new List<Browser>
		{
			Chromium("Google Chrome", "chrome", Path.Combine(Local, "Google", "Chrome", "User Data")),
			Chromium("Microsoft Edge", "msedge", Path.Combine(Local, "Microsoft", "Edge", "User Data")),
			Chromium("Brave", "brave", Path.Combine(Local, "BraveSoftware", "Brave-Browser", "User Data"))
		};
		string[] array = new string[2] { "Opera Stable", "Opera GX Stable" };
		foreach (string text in array)
		{
			string roam = Path.Combine(Roaming, "Opera Software", text);
			string loc = Path.Combine(Local, "Opera Software", text);
			list.Add(new Browser
			{
				Name = (text.StartsWith("Opera GX") ? "Opera GX" : "Opera"),
				Processes = new string[1] { "opera" },
				Profiles = () => Directory.Exists(roam) ? new string[1] { roam } : new string[0],
				CacheDirs = (string p) => ChromiumCache(p, loc),
				HistoryFiles = ChromiumHistory,
				CookieFiles = ChromiumCookies
			});
		}
		string ffRoam = Path.Combine(Roaming, "Mozilla", "Firefox", "Profiles");
		string ffLocal = Path.Combine(Local, "Mozilla", "Firefox", "Profiles");
		list.Add(new Browser
		{
			Name = "Mozilla Firefox",
			Processes = new string[1] { "firefox" },
			Profiles = () => (!Directory.Exists(ffRoam)) ? new string[0] : Directory.EnumerateDirectories(ffRoam),
			CacheDirs = (string p) => new string[2]
			{
				Path.Combine(ffLocal, Path.GetFileName(p), "cache2"),
				Path.Combine(ffLocal, Path.GetFileName(p), "startupCache")
			},
			HistoryFiles = (string p) => new string[0],
			CookieFiles = delegate(string p)
			{
				string p2 = p;
				return new string[3] { "cookies.sqlite", "cookies.sqlite-wal", "cookies.sqlite-shm" }.Select((string f) => Path.Combine(p2, f));
			},
			HistoryNote = "Firefox: la cronologia è nello stesso database dei preferiti (places.sqlite) e non viene eliminata per non perdere i preferiti: usare Ctrl+Maiusc+Canc in Firefox."
		});
		return list;
		static Browser Chromium(string name, string proc, string userData)
		{
			string userData2 = userData;
			return new Browser
			{
				Name = name,
				Processes = new string[1] { proc },
				Profiles = () => ChromiumProfiles(userData2),
				CacheDirs = (string p) => ChromiumCache(p),
				HistoryFiles = ChromiumHistory,
				CookieFiles = ChromiumCookies
			};
		}
	}

	public static bool IsInstalled(Browser b)
	{
		return b.Profiles().Any();
	}

	public static bool IsRunning(Browser b)
	{
		string[] processes = b.Processes;
		for (int i = 0; i < processes.Length; i++)
		{
			Process[] processesByName = Process.GetProcessesByName(processes[i]);
			bool flag = processesByName.Length != 0;
			Process[] array = processesByName;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].Dispose();
			}
			if (flag)
			{
				return true;
			}
		}
		return false;
	}

	public static QuickClean.Result Clean(Browser b, bool history, bool cache, bool cookies, CancellationToken ct)
	{
		QuickClean.Result result = new QuickClean.Result();
		foreach (string item in b.Profiles().ToList())
		{
			if ((File.GetAttributes(item) & FileAttributes.ReparsePoint) != 0)
			{
				continue;
			}
			if (cache)
			{
				foreach (string item2 in b.CacheDirs(item))
				{
					QuickClean.DeleteContents(item2, result, ct);
				}
			}
			if (history)
			{
				foreach (string item3 in b.HistoryFiles(item))
				{
					QuickClean.DeleteFile(item3, result);
				}
			}
			if (!cookies)
			{
				continue;
			}
			foreach (string item4 in b.CookieFiles(item))
			{
				QuickClean.DeleteFile(item4, result);
			}
		}
		return result;
	}
}
