using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class PickProgramForm : Form
{
	private readonly DataGridView _g = new DataGridView();

	private readonly TextBox _filter = Theme.Input(320);

	private readonly List<InstalledApp> _programs;

	private readonly List<InstalledApp> _apps;

	private readonly Button _tabPrograms;

	private readonly Button _tabApps;

	private readonly Label _hint = new Label
	{
		AutoSize = true,
		ForeColor = Theme.TextDim,
		Margin = new Padding(0, 9, 12, 0)
	};

	private readonly string _appsError;

	private bool _showApps;

	private int _sortCol = -1;

	private bool _sortDesc;

	private readonly CancellationTokenSource _cts = new CancellationTokenSource();

	private Dictionary<string, AppSizes.Entry> _cache = new Dictionary<string, AppSizes.Entry>();

	internal readonly ProgressPanel Prog;

	internal static readonly string[] Headers = new string[6] { "Nome", "Produttore", "Versione", "Spazio occupato", "Dato", "Note" };

	internal const int SizeColumn = 3;

	public InstalledApp? Selected { get; private set; }

	public PickProgramForm(List<InstalledApp> programs, List<InstalledApp>? apps = null, string appsError = "", bool measure = true)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected O, but got Unknown
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Expected O, but got Unknown
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Expected O, but got Unknown
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Expected O, but got Unknown
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Expected O, but got Unknown
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Expected O, but got Unknown
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Expected O, but got Unknown
		//IL_0559: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Expected O, but got Unknown
		ProgressPanel progressPanel = new ProgressPanel();
		((Control)progressPanel).Dock = (DockStyle)2;
		((Control)progressPanel).Height = 58;
		Prog = progressPanel;
		_programs = programs.Where((InstalledApp a) => !a.IsStore).ToList();
		_apps = (apps ?? new List<InstalledApp>()).Concat(programs.Where((InstalledApp a) => a.IsStore)).ToList();
		_appsError = appsError;
		((Control)this).Text = "Disinstallazione completa - scegli il programma o l'app";
		((Form)this).StartPosition = (FormStartPosition)4;
		((Form)this).Size = new Size(1120, 660);
		((Control)this).MinimumSize = new Size(860, 420);
		((Control)this).BackColor = Theme.BgApp;
		((Control)this).ForeColor = Theme.Text;
		((Control)this).Font = new Font("Segoe UI", 9.5f);
		foreach (InstalledApp item in from x in _programs.Concat(_apps)
			where x.SizeFrom == SizeSource.None
			select x)
		{
			AppSizes.Init(item, measure ? new Func<string, bool>(AppSizes.Measurable) : ((Func<string, bool>)((string _) => false)));
		}
		LeftoverForm.StyleGrid(_g);
		int[] array = new int[6] { 330, 200, 110, 120, 130, 220 };
		for (int i = 0; i < Headers.Length; i++)
		{
			_g.Columns.Add((DataGridViewColumn)new DataGridViewTextBoxColumn
			{
				HeaderText = Headers[i],
				Width = array[i],
				SortMode = (DataGridViewColumnSortMode)2
			});
		}
		((DataGridViewBand)_g.Columns[3]).DefaultCellStyle.Alignment = (DataGridViewContentAlignment)64;
		_g.Columns[5].AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		_g.ColumnHeaderMouseClick += (DataGridViewCellMouseEventHandler)delegate(object s, DataGridViewCellMouseEventArgs e)
		{
			_sortDesc = ((_sortCol == e.ColumnIndex) ? (!_sortDesc) : (e.ColumnIndex == 3));
			_sortCol = e.ColumnIndex;
			Fill();
		};
		_g.CellDoubleClick += (DataGridViewCellEventHandler)delegate(object s, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				Choose();
			}
		};
		FlowLayoutPanel val = new FlowLayoutPanel
		{
			Dock = (DockStyle)1,
			Height = 46,
			Padding = new Padding(10, 8, 10, 0),
			WrapContents = false
		};
		_tabPrograms = Theme.Button("", 210, 32);
		_tabApps = Theme.Button("", 230, 32);
		((Control)_tabPrograms).Margin = new Padding(0, 0, 6, 0);
		((Control)_tabApps).Margin = new Padding(0, 0, 18, 0);
		((Control)_tabPrograms).Click += delegate
		{
			ShowTab(apps: false);
		};
		((Control)_tabApps).Click += delegate
		{
			ShowTab(apps: true);
		};
		((Control)val).Controls.Add((Control)(object)_tabPrograms);
		((Control)val).Controls.Add((Control)(object)_tabApps);
		((Control)val).Controls.Add((Control)new Label
		{
			Text = "Cerca",
			AutoSize = true,
			Margin = new Padding(0, 7, 8, 0)
		});
		((Control)_filter).Margin = new Padding(0, 4, 0, 0);
		((Control)val).Controls.Add((Control)(object)_filter);
		((Control)_filter).TextChanged += delegate
		{
			Fill();
		};
		FlowLayoutPanel val2 = new FlowLayoutPanel
		{
			Dock = (DockStyle)2,
			Height = 52,
			FlowDirection = (FlowDirection)2,
			Padding = new Padding(10, 9, 10, 0)
		};
		Button val3 = Theme.Button("Avanti", 120);
		((Control)val3).Click += delegate
		{
			Choose();
		};
		Button val4 = Theme.Button("Annulla", 110);
		((Control)val4).Click += delegate
		{
			((Form)this).Close();
		};
		((Control)val2).Controls.AddRange((Control[])(object)new Control[4]
		{
			(Control)val3,
			(Control)val4,
			(Control)ExportService.Button((Form)(object)this, () => ExportService.FromGrid(_g, _showApps ? "App di Windows" : "Programmi installati", Prog.Tracker.FinalText ?? "", ((Control)_hint).Text), "Programmi"),
			(Control)_hint
		});
		((Control)Prog.Step).Text = "Spazio occupato: valori del registro (≈) e cartelle da misurare.";
		((Control)Prog.Time).Text = "";
		((Control)this).Controls.Add((Control)(object)_g);
		((Control)this).Controls.Add((Control)(object)val);
		((Control)this).Controls.Add((Control)(object)Prog);
		((Control)this).Controls.Add((Control)(object)val2);
		((Form)this).CancelButton = (IButtonControl)(object)val4;
		ShowTab(apps: false);
		if (measure)
		{
			((Form)this).Shown += async delegate
			{
				await MeasureAll();
			};
		}
		((Form)this).FormClosed += (FormClosedEventHandler)delegate
		{
			_cts.Cancel();
		};
	}

	internal void ShowTab(bool apps)
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected O, but got Unknown
		_showApps = apps;
		((Control)_tabPrograms).Text = $"PROGRAMMI ({_programs.Count})";
		((Control)_tabApps).Text = $"APP DI WINDOWS ({_apps.Count})";
		(Button, bool)[] array = new(Button, bool)[2]
		{
			(_tabPrograms, !apps),
			(_tabApps, apps)
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (val, flag) = array[i];
			((Control)val).BackColor = (flag ? Theme.NavActive : Theme.BgPanel);
			((Control)val).ForeColor = (flag ? Theme.NavActiveText : Theme.Text);
			((Control)val).Font = new Font("Segoe UI", 9.5f, (FontStyle)(flag ? 1 : 0));
		}
		((Control)_hint).Text = ((!apps) ? "Programmi Win32 (registro). «≈» = dichiarato dal programma (stimato), senza «≈» = cartella misurata." : ((_appsError != "") ? ("App di Windows non leggibili: " + _appsError) : "Pacchetti Appx/MSIX dell'utente (PackageManager). Le app di sistema sono elencate ma protette: non si possono rimuovere."));
		Fill();
	}

	internal IEnumerable<InstalledApp> Sorted(IEnumerable<InstalledApp> list)
	{
		switch (_sortCol)
		{
		case 0:
			if (!_sortDesc)
			{
				return list.OrderBy<InstalledApp, string>((InstalledApp a) => a.Name, StringComparer.CurrentCultureIgnoreCase);
			}
			return list.OrderByDescending<InstalledApp, string>((InstalledApp a) => a.Name, StringComparer.CurrentCultureIgnoreCase);
		case 1:
			if (!_sortDesc)
			{
				return list.OrderBy<InstalledApp, string>((InstalledApp a) => a.Publisher, StringComparer.CurrentCultureIgnoreCase);
			}
			return list.OrderByDescending<InstalledApp, string>((InstalledApp a) => a.Publisher, StringComparer.CurrentCultureIgnoreCase);
		case 2:
			if (!_sortDesc)
			{
				return list.OrderBy((InstalledApp a) => a.Version);
			}
			return list.OrderByDescending((InstalledApp a) => a.Version);
		case 3:
			if (!_sortDesc)
			{
				return from a in list
					orderby AppSizes.SortKey(a, @descending: false), a.Name
					select a;
			}
			return from a in list
				orderby AppSizes.SortKey(a, @descending: true) descending, a.Name
				select a;
		case 4:
			if (!_sortDesc)
			{
				return list.OrderBy((InstalledApp a) => a.SizeFrom);
			}
			return list.OrderByDescending((InstalledApp a) => a.SizeFrom);
		case 5:
			if (!_sortDesc)
			{
				return list.OrderBy((InstalledApp a) => a.Protected);
			}
			return list.OrderByDescending((InstalledApp a) => a.Protected);
		default:
			return list;
		}
	}

	internal void Fill()
	{
		string q = ((Control)_filter).Text.Trim();
		List<InstalledApp> source = (_showApps ? _apps : _programs);
		_g.Rows.Clear();
		foreach (InstalledApp item in Sorted(source.Where((InstalledApp a) => q == "" || a.Name.IndexOf(q, StringComparison.CurrentCultureIgnoreCase) >= 0 || a.Publisher.IndexOf(q, StringComparison.CurrentCultureIgnoreCase) >= 0)))
		{
			int num = _g.Rows.Add(new object[6]
			{
				item.Name,
				item.Publisher,
				item.Version,
				"",
				"",
				Note(item)
			});
			((DataGridViewBand)_g.Rows[num]).Tag = item;
			Paint(_g.Rows[num], item);
		}
		for (int i = 0; i < ((BaseCollection)_g.Columns).Count; i++)
		{
			_g.Columns[i].HeaderCell.SortGlyphDirection = (SortOrder)((i == _sortCol) ? ((!_sortDesc) ? 1 : 2) : 0);
		}
	}

	private static string Note(InstalledApp a)
	{
		if (!a.NonRemovable)
		{
			if (!a.Protected)
			{
				if (!a.IsStore || !(a.Signature != ""))
				{
					return "";
				}
				return "firma: " + a.Signature;
			}
			return "protetto: " + a.ProtectedReason;
		}
		return "PROTETTA: " + a.ProtectedReason;
	}

	private void Paint(DataGridViewRow row, InstalledApp a)
	{
		var (value, value2) = AppSizes.Display(a);
		row.Cells[3].Value = value;
		row.Cells[4].Value = value2;
		row.Cells[4].Style.ForeColor = ((a.SizeFrom == SizeSource.Measured) ? Theme.Ok : Theme.TextDim);
		if (a.NonRemovable)
		{
			((DataGridViewBand)row).DefaultCellStyle.ForeColor = Theme.TextDim;
		}
		else if (a.Protected)
		{
			((DataGridViewBand)row).DefaultCellStyle.ForeColor = Theme.Warn;
		}
	}

	private async Task MeasureAll()
	{
		_cache = await Task.Run(() => AppSizes.LoadCache());
		CancellationToken token = _cts.Token;
		List<InstalledApp> todo = (from a in _programs.Concat(_apps)
			where a.SizeFrom == SizeSource.Pending
			select a).ToList();
		int last = Environment.TickCount;
		if (todo.Count > 0)
		{
			Prog.Begin($"Misura dello spazio occupato: {todo.Count} cartelle (in background, con cache)...");
		}
		int i = 0;
		foreach (InstalledApp a2 in todo)
		{
			if (token.IsCancellationRequested)
			{
				break;
			}
			Prog.Report(i++ * 100 / todo.Count, $"Misura dello spazio occupato · {i} di {todo.Count} · {a2.Name}");
			string loc = a2.InstallLocation;
			long num = await Task.Run(delegate
			{
				try
				{
					return AppSizes.Get(loc, _cache, token);
				}
				catch
				{
					return -1L;
				}
			});
			if (((Control)this).IsDisposed || token.IsCancellationRequested)
			{
				break;
			}
			if (num >= 0)
			{
				a2.SizeBytes = num;
				a2.SizeFrom = SizeSource.Measured;
			}
			else
			{
				a2.SizeFrom = SizeSource.Unavailable;
			}
			foreach (DataGridViewRow item in (IEnumerable)_g.Rows)
			{
				DataGridViewRow val = item;
				if (((DataGridViewBand)val).Tag == a2)
				{
					Paint(val, a2);
					break;
				}
			}
			if (_sortCol == 3 && Environment.TickCount - last > 1500)
			{
				last = Environment.TickCount;
				Fill();
			}
		}
		if (!((Control)this).IsDisposed && _sortCol == 3)
		{
			Fill();
		}
		if (!((Control)this).IsDisposed && todo.Count > 0)
		{
			Prog.Finish(token.IsCancellationRequested ? ProgressOutcome.Cancelled : ProgressOutcome.Completed, $"Spazio occupato: {i} cartelle misurate");
		}
		await Task.Run(delegate
		{
			AppSizes.SaveCache(_cache);
		});
	}

	private void Choose()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		DataGridViewRow currentRow = _g.CurrentRow;
		if (((currentRow != null) ? ((DataGridViewBand)currentRow).Tag : null) is InstalledApp installedApp)
		{
			if (installedApp.NonRemovable)
			{
				MessageBox.Show((IWin32Window)(object)this, "«" + installedApp.Name + "» è un'app protetta (" + installedApp.ProtectedReason + ").\n\nWindows o altre app ne hanno bisogno: iSINAPSi PCXX1 non la rimuove.", ((Control)this).Text, (MessageBoxButtons)0, (MessageBoxIcon)64);
			}
			else
			{
				Selected = installedApp;
				((Form)this).DialogResult = (DialogResult)1;
				((Form)this).Close();
			}
		}
	}
}
