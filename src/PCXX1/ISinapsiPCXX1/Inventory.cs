using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ISinapsiPCXX1;

internal sealed class Inventory
{
	public sealed class Software
	{
		public string Name = "";

		public string Version = "";

		public string Publisher = "";

		public string InstallDate = "";

		public string Scope = "";
	}

	public sealed class HotFix
	{
		public string Id = "";

		public string Description = "";

		public string InstalledOn = "";
	}

	public sealed class Driver
	{
		public string Device = "";

		public string Version = "";

		public string Provider = "";

		public string Date = "";

		public string Signed = "";
	}

	public sealed class License
	{
		public string Name = "";

		public string Status = "";

		public string PartialKey = "";
	}

	[CompilerGenerated]
	private sealed class _003CFullText_003Ed__22 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public Inventory _003C_003E4__this;

		private IEnumerator<string> _003C_003E7__wrap1;

		private List<Software>.Enumerator _003C_003E7__wrap2;

		private List<HotFix>.Enumerator _003C_003E7__wrap3;

		private List<Driver>.Enumerator _003C_003E7__wrap4;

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
		public _003CFullText_003Ed__22(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			switch (_003C_003E1__state)
			{
			case -3:
			case 2:
				try
				{
				}
				finally
				{
					_003C_003Em__Finally1();
				}
				break;
			case -4:
			case 5:
				try
				{
				}
				finally
				{
					_003C_003Em__Finally2();
				}
				break;
			case -5:
			case 8:
				try
				{
				}
				finally
				{
					_003C_003Em__Finally3();
				}
				break;
			case -6:
			case 11:
				try
				{
				}
				finally
				{
					_003C_003Em__Finally4();
				}
				break;
			}
			_003C_003E7__wrap1 = null;
			_003C_003E7__wrap2 = default(List<Software>.Enumerator);
			_003C_003E7__wrap3 = default(List<HotFix>.Enumerator);
			_003C_003E7__wrap4 = default(List<Driver>.Enumerator);
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				Inventory inventory = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E2__current = $"INVENTARIO - {inventory.Collected:dd/MM/yyyy HH:mm}";
					_003C_003E1__state = 1;
					return true;
				case 1:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = inventory.SummaryLines().GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_00c6;
				case 2:
					_003C_003E1__state = -3;
					goto IL_00c6;
				case 3:
					_003C_003E1__state = -1;
					_003C_003E2__current = $"PROGRAMMI INSTALLATI ({inventory.Programs.Count})";
					_003C_003E1__state = 4;
					return true;
				case 4:
					_003C_003E1__state = -1;
					_003C_003E7__wrap2 = inventory.Programs.GetEnumerator();
					_003C_003E1__state = -4;
					goto IL_01da;
				case 5:
					_003C_003E1__state = -4;
					goto IL_01da;
				case 6:
					_003C_003E1__state = -1;
					_003C_003E2__current = $"AGGIORNAMENTI INSTALLATI ({inventory.HotFixes.Count})";
					_003C_003E1__state = 7;
					return true;
				case 7:
					_003C_003E1__state = -1;
					_003C_003E7__wrap3 = inventory.HotFixes.GetEnumerator();
					_003C_003E1__state = -5;
					goto IL_02ce;
				case 8:
					_003C_003E1__state = -5;
					goto IL_02ce;
				case 9:
					_003C_003E1__state = -1;
					_003C_003E2__current = $"DRIVER ({inventory.Drivers.Count})";
					_003C_003E1__state = 10;
					return true;
				case 10:
					_003C_003E1__state = -1;
					_003C_003E7__wrap4 = inventory.Drivers.GetEnumerator();
					_003C_003E1__state = -6;
					break;
				case 11:
					{
						_003C_003E1__state = -6;
						break;
					}
					IL_02ce:
					if (_003C_003E7__wrap3.MoveNext())
					{
						HotFix current = _003C_003E7__wrap3.Current;
						_003C_003E2__current = current.Id + " | " + current.Description + " | " + current.InstalledOn;
						_003C_003E1__state = 8;
						return true;
					}
					_003C_003Em__Finally3();
					_003C_003E7__wrap3 = default(List<HotFix>.Enumerator);
					_003C_003E2__current = "";
					_003C_003E1__state = 9;
					return true;
					IL_00c6:
					if (_003C_003E7__wrap1.MoveNext())
					{
						string current2 = _003C_003E7__wrap1.Current;
						_003C_003E2__current = current2;
						_003C_003E1__state = 2;
						return true;
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap1 = null;
					_003C_003E2__current = "";
					_003C_003E1__state = 3;
					return true;
					IL_01da:
					if (_003C_003E7__wrap2.MoveNext())
					{
						Software current3 = _003C_003E7__wrap2.Current;
						_003C_003E2__current = current3.Name + " | " + current3.Version + " | " + current3.Publisher + " | " + current3.InstallDate + " | " + current3.Scope;
						_003C_003E1__state = 5;
						return true;
					}
					_003C_003Em__Finally2();
					_003C_003E7__wrap2 = default(List<Software>.Enumerator);
					_003C_003E2__current = "";
					_003C_003E1__state = 6;
					return true;
				}
				if (_003C_003E7__wrap4.MoveNext())
				{
					Driver current4 = _003C_003E7__wrap4.Current;
					_003C_003E2__current = current4.Device + " | " + current4.Version + " | " + current4.Provider + " | " + current4.Date + " | firmato: " + current4.Signed;
					_003C_003E1__state = 11;
					return true;
				}
				_003C_003Em__Finally4();
				_003C_003E7__wrap4 = default(List<Driver>.Enumerator);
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

		private void _003C_003Em__Finally2()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap2).Dispose();
		}

		private void _003C_003Em__Finally3()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap3).Dispose();
		}

		private void _003C_003Em__Finally4()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap4).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			_003CFullText_003Ed__22 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003CFullText_003Ed__22(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			return result;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<string>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class _003CSummaryLines_003Ed__21 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public Inventory _003C_003E4__this;

		private List<KeyValuePair<string, string>>.Enumerator _003C_003E7__wrap1;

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
		public _003CSummaryLines_003Ed__21(int _003C_003E1__state)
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
			_003C_003E7__wrap1 = default(List<KeyValuePair<string, string>>.Enumerator);
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				Inventory inventory = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = inventory.Hardware.GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_0096;
				case 1:
					_003C_003E1__state = -3;
					goto IL_0096;
				case 2:
					_003C_003E1__state = -1;
					_003C_003E2__current = "Chiave OEM nel firmware: " + ((!inventory.OemKeyPresent) ? "assente" : ((inventory.OemKeyMasked.Length > 0) ? ("presente (" + inventory.OemKeyMasked + ")") : "presente (si mostra solo su richiesta)"));
					_003C_003E1__state = 3;
					return true;
				case 3:
					_003C_003E1__state = -1;
					_003C_003E2__current = $"Programmi installati: {inventory.Programs.Count}   Hotfix: {inventory.HotFixes.Count}   Driver: {inventory.Drivers.Count}" + ((inventory.Drivers.Count > 0) ? string.Format(" (non firmati: {0})", inventory.Drivers.Count((Driver d) => d.Signed == "no")) : "");
					_003C_003E1__state = 4;
					return true;
				case 4:
				{
					_003C_003E1__state = -1;
					HotFix hotFix = (from h in inventory.HotFixes
						where h.InstalledOn.Length > 0
						orderby h.InstalledOn descending
						select h).FirstOrDefault();
					if (hotFix != null)
					{
						_003C_003E2__current = "Ultimo aggiornamento installato: " + hotFix.Id + " del " + hotFix.InstalledOn;
						_003C_003E1__state = 5;
						return true;
					}
					break;
				}
				case 5:
					{
						_003C_003E1__state = -1;
						break;
					}
					IL_0096:
					if (_003C_003E7__wrap1.MoveNext())
					{
						KeyValuePair<string, string> current = _003C_003E7__wrap1.Current;
						_003C_003E2__current = current.Key + ": " + current.Value;
						_003C_003E1__state = 1;
						return true;
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap1 = default(List<KeyValuePair<string, string>>.Enumerator);
					_003C_003E2__current = "Licenza di Windows: " + inventory.LicenseSummary;
					_003C_003E1__state = 2;
					return true;
				}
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
			((IDisposable)_003C_003E7__wrap1).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			_003CSummaryLines_003Ed__21 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003CSummaryLines_003Ed__21(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			return result;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<string>)this).GetEnumerator();
		}
	}

	public readonly List<KeyValuePair<string, string>> Hardware = new List<KeyValuePair<string, string>>();

	public readonly List<Software> Programs = new List<Software>();

	public readonly List<HotFix> HotFixes = new List<HotFix>();

	public readonly List<Driver> Drivers = new List<Driver>();

	public readonly List<License> Licenses = new List<License>();

	public bool OemKeyPresent;

	public string OemKeyMasked = "";

	public DateTime Collected = DateTime.Now;

	private static readonly Regex KeyRegex = new Regex("^[A-Z0-9]{5}(-[A-Z0-9]{5}){4}$", RegexOptions.IgnoreCase);

	public string LicenseSummary
	{
		get
		{
			if (Licenses.Count != 0)
			{
				return string.Join("; ", Licenses.Select((License x) => x.Status + " (" + x.Name + ", chiave …" + x.PartialKey + ")"));
			}
			return "non disponibile";
		}
	}

	public static string MaskKey(string? key)
	{
		string text = (key ?? "").Trim();
		if (text.Length < 5)
		{
			return "";
		}
		return "XXXXX-XXXXX-XXXXX-XXXXX-" + text.Substring(text.Length - 5).ToUpperInvariant();
	}

	public static bool IsFullKeyLine(string line)
	{
		return line.StartsWith("OEMFULL|", StringComparison.Ordinal);
	}

	public static Inventory Parse(IEnumerable<string> lines, out string? fullKey)
	{
		Inventory inventory = new Inventory();
		fullKey = null;
		foreach (string line in lines)
		{
			string[] array = line.TrimEnd(Array.Empty<char>()).Split(new char[1] { '|' });
			switch (array[0])
			{
			case "HW":
				if (array.Length >= 3)
				{
					inventory.Hardware.Add(new KeyValuePair<string, string>(array[1], string.Join("|", array.Skip(2))));
				}
				break;
			case "SW":
				if (array.Length >= 6)
				{
					inventory.Programs.Add(new Software
					{
						Name = array[1],
						Version = array[2],
						Publisher = array[3],
						InstallDate = array[4],
						Scope = array[5]
					});
				}
				break;
			case "HF":
				if (array.Length >= 4)
				{
					inventory.HotFixes.Add(new HotFix
					{
						Id = array[1],
						Description = array[2],
						InstalledOn = array[3]
					});
				}
				break;
			case "DRV":
				if (array.Length >= 6)
				{
					inventory.Drivers.Add(new Driver
					{
						Device = array[1],
						Version = array[2],
						Provider = array[3],
						Date = array[4],
						Signed = array[5]
					});
				}
				break;
			case "LIC":
				if (array.Length >= 4)
				{
					inventory.Licenses.Add(new License
					{
						Name = array[1],
						Status = array[2],
						PartialKey = array[3]
					});
				}
				break;
			case "OEM":
				if (array.Length >= 2)
				{
					inventory.OemKeyPresent = array[1] == "sì" || array[1] == "si";
					inventory.OemKeyMasked = ((array.Length >= 3 && array[2].Length > 0) ? MaskKey(array[2]) : "");
				}
				break;
			case "OEMFULL":
				if (array.Length >= 2 && KeyRegex.IsMatch(array[1].Trim()))
				{
					fullKey = array[1].Trim().ToUpperInvariant();
				}
				break;
			}
		}
		inventory.Programs.Sort((Software a, Software b) => string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase));
		return inventory;
	}

	public static async Task<(Inventory inv, int code, string? fullKey)> CollectAsync(ProcessRunner runner, bool drivers, bool showKey, Action<string>? onLine)
	{
		Action<string> onLine2 = onLine;
		(int, List<string>) obj = await runner.CaptureScriptAsync("Inventario.ps1", $"-Driver {(drivers ? 1 : 0)} -MostraChiave {(showKey ? 1 : 0)}", delegate(string l)
		{
			if (l.StartsWith("##PROGRESS|", StringComparison.Ordinal) || !IsDataLine(l))
			{
				onLine2?.Invoke(l);
			}
		}, IsFullKeyLine).ConfigureAwait(continueOnCapturedContext: false);
		int item = obj.Item1;
		List<string> item2 = obj.Item2;
		string fullKey;
		Inventory item3 = Parse(item2, out fullKey);
		item2.Clear();
		return (inv: item3, code: item, fullKey: showKey ? fullKey : null);
	}

	private static bool IsDataLine(string l)
	{
		if (!l.StartsWith("HW|") && !l.StartsWith("SW|") && !l.StartsWith("HF|") && !l.StartsWith("DRV|") && !l.StartsWith("LIC|") && !l.StartsWith("OEM|"))
		{
			return IsFullKeyLine(l);
		}
		return true;
	}

	public string HardwareValue(string key)
	{
		string key2 = key;
		return Hardware.FirstOrDefault<KeyValuePair<string, string>>((KeyValuePair<string, string> kv) => kv.Key == key2).Value ?? "";
	}

	[IteratorStateMachine(typeof(_003CSummaryLines_003Ed__21))]
	public IEnumerable<string> SummaryLines()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CSummaryLines_003Ed__21(-2)
		{
			_003C_003E4__this = this
		};
	}

	[IteratorStateMachine(typeof(_003CFullText_003Ed__22))]
	public IEnumerable<string> FullText()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CFullText_003Ed__22(-2)
		{
			_003C_003E4__this = this
		};
	}

	public string ProgramsCsv()
	{
		StringBuilder stringBuilder = new StringBuilder("Nome;Versione;Produttore;Data installazione;Ambito\r\n");
		foreach (Software program in Programs)
		{
			stringBuilder.Append(string.Join(";", new string[5] { program.Name, program.Version, program.Publisher, program.InstallDate, program.Scope }.Select(Csv))).Append("\r\n");
		}
		return stringBuilder.ToString();
	}

	private static string Csv(string s)
	{
		if (s.IndexOfAny(new char[3] { ';', '"', '\n' }) < 0)
		{
			return s;
		}
		return "\"" + s.Replace("\"", "\"\"") + "\"";
	}

	public Dictionary<string, object?> ToJson()
	{
		return new Dictionary<string, object>
		{
			["raccolto"] = Collected,
			["hardware"] = Hardware.ToDictionary<KeyValuePair<string, string>, string, object>((KeyValuePair<string, string> kv) => kv.Key, (KeyValuePair<string, string> kv) => kv.Value),
			["licenza"] = ((IEnumerable<License>)Licenses).Select((Func<License, object>)((License l) => new Dictionary<string, object>
			{
				["nome"] = l.Name,
				["stato"] = l.Status,
				["ultime5"] = l.PartialKey
			})).ToList(),
			["chiaveOem"] = new Dictionary<string, object>
			{
				["presente"] = OemKeyPresent,
				["mascherata"] = OemKeyMasked
			},
			["programmi"] = ((IEnumerable<Software>)Programs).Select((Func<Software, object>)((Software p) => new Dictionary<string, object>
			{
				["nome"] = p.Name,
				["versione"] = p.Version,
				["produttore"] = p.Publisher,
				["data"] = p.InstallDate,
				["ambito"] = p.Scope
			})).ToList(),
			["hotfix"] = ((IEnumerable<HotFix>)HotFixes).Select((Func<HotFix, object>)((HotFix h) => new Dictionary<string, object>
			{
				["id"] = h.Id,
				["descrizione"] = h.Description,
				["installato"] = h.InstalledOn
			})).ToList(),
			["driver"] = ((IEnumerable<Driver>)Drivers).Select((Func<Driver, object>)((Driver d) => new Dictionary<string, object>
			{
				["dispositivo"] = d.Device,
				["versione"] = d.Version,
				["produttore"] = d.Provider,
				["data"] = d.Date,
				["firmato"] = d.Signed == "sì"
			})).ToList()
		};
	}
}
