using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class DuplicatesForm : Form
{
	private readonly DataGridView _g = new DataGridView();

	private readonly ComboBox _rule = new ComboBox
	{
		DropDownStyle = (ComboBoxStyle)2,
		Width = 190,
		Margin = new Padding(0, 4, 6, 0)
	};

	private readonly TextBox _pref = Theme.Input(200);

	private readonly NumericUpDown _min = new NumericUpDown
	{
		Minimum = 0m,
		Maximum = 10000000m,
		Value = 100m,
		Width = 80,
		Margin = new Padding(0, 5, 6, 0)
	};

	private readonly Label _status = SpaceUi.Lbl("Pronto.");

	private readonly Label _sum = SpaceUi.Lbl("", Theme.Text);

	private readonly Action<string, Color?> _log;

	private readonly SpaceNode? _basis;

	private List<Duplicates.Group> _groups = new List<Duplicates.Group>();

	private CancellationTokenSource? _cts;

	private bool _filling;

	private readonly ProgressPanel _prog;

	private Duplicates.Keep Rule => (Duplicates.Keep)Math.Max(0, ((ListControl)_rule).SelectedIndex);

	public DuplicatesForm(Action<string, Color?> log, SpaceNode? basis)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Expected O, but got Unknown
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Expected O, but got Unknown
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Expected O, but got Unknown
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Expected O, but got Unknown
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Expected O, but got Unknown
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Expected O, but got Unknown
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Expected O, but got Unknown
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Expected O, but got Unknown
		//IL_060c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0616: Expected O, but got Unknown
		ProgressPanel progressPanel = new ProgressPanel();
		((Control)progressPanel).Dock = (DockStyle)1;
		((Control)progressPanel).Height = 58;
		_prog = progressPanel;
		_log = log;
		_basis = basis;
		((Control)this).Text = "Duplicati" + ((basis != null) ? (" in " + basis.Path) : "") + " - iSINAPSi PCXX1 Pro";
		((Form)this).StartPosition = (FormStartPosition)4;
		((Form)this).Size = new Size(1240, 760);
		((Control)this).MinimumSize = new Size(900, 480);
		((Control)this).BackColor = Theme.BgApp;
		((Control)this).ForeColor = Theme.Text;
		((Control)this).Font = new Font("Segoe UI", 9.5f);
		((Control)_rule).BackColor = Theme.BgInput;
		((Control)_rule).ForeColor = Theme.Text;
		_rule.FlatStyle = (FlatStyle)0;
		_rule.Items.AddRange(new object[3] { "Mantieni il più recente", "Mantieni il più vecchio", "Mantieni quello nel percorso preferito" });
		((ListControl)_rule).SelectedIndex = 0;
		((Control)_pref).Margin = new Padding(0, 4, 6, 0);
		((Control)_min).BackColor = Theme.BgInput;
		((Control)_min).ForeColor = Theme.Text;
		FlowLayoutPanel val = new FlowLayoutPanel
		{
			Dock = (DockStyle)1,
			Height = 44,
			Padding = new Padding(10, 6, 10, 0),
			WrapContents = false
		};
		((Control)val).Controls.AddRange((Control[])(object)new Control[9]
		{
			(Control)SpaceUi.Lbl("Min. KB:", Theme.Text),
			(Control)_min,
			(Control)SpaceUi.Btn((Form)(object)this, "Cerca duplicati", 130, Search),
			(Control)SpaceUi.Btn((Form)(object)this, "Interrompi", 100, delegate
			{
				_cts?.Cancel();
				return Task.CompletedTask;
			}),
			(Control)SpaceUi.Lbl("Selezione:", Theme.Text),
			(Control)_rule,
			(Control)SpaceUi.Lbl("Preferito:", Theme.Text),
			(Control)_pref,
			(Control)SpaceUi.Btn((Form)(object)this, "Applica", 80, Auto)
		});
		FlowLayoutPanel val2 = new FlowLayoutPanel
		{
			Dock = (DockStyle)1,
			Height = 30,
			Padding = new Padding(10, 0, 10, 0)
		};
		((Control)val2).Controls.AddRange((Control[])(object)new Control[2]
		{
			(Control)_status,
			(Control)SpaceUi.Lbl("Confronto: stessa dimensione › hash parziale › SHA-256 completo. In ogni gruppo almeno una copia resta sempre non selezionata.")
		});
		SpaceUi.StyleGrid(_g);
		_g.ReadOnly = false;
		_g.Columns.Add((DataGridViewColumn)new DataGridViewCheckBoxColumn
		{
			HeaderText = "",
			Width = 34
		});
		(string, int)[] array = new(string, int)[4]
		{
			("Stato", 120),
			("Percorso", 600),
			("Dimensione", 100),
			("Modificato", 140)
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (headerText, width) = array[i];
			_g.Columns.Add((DataGridViewColumn)new DataGridViewTextBoxColumn
			{
				HeaderText = headerText,
				Width = width,
				ReadOnly = true
			});
		}
		_g.Columns[2].AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		_g.CurrentCellDirtyStateChanged += delegate
		{
			if (_g.IsCurrentCellDirty)
			{
				_g.CommitEdit((DataGridViewDataErrorContexts)512);
			}
		};
		_g.CellValueChanged += new DataGridViewCellEventHandler(OnCheck);
		_g.CellPainting += (DataGridViewCellPaintingEventHandler)delegate(object s, DataGridViewCellPaintingEventArgs e)
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			if (e.RowIndex >= 0 && e.ColumnIndex == 0 && ((DataGridViewBand)_g.Rows[e.RowIndex]).Tag is Duplicates.Group)
			{
				SolidBrush val4 = new SolidBrush(Theme.BgPanel);
				try
				{
					e.Graphics.FillRectangle((Brush)(object)val4, e.CellBounds);
				}
				finally
				{
					((IDisposable)val4)?.Dispose();
				}
				((HandledEventArgs)(object)e).Handled = true;
			}
		};
		FlowLayoutPanel val3 = new FlowLayoutPanel
		{
			Dock = (DockStyle)2,
			Height = 50,
			Padding = new Padding(10, 9, 10, 0),
			WrapContents = false
		};
		((Control)val3).Controls.AddRange((Control[])(object)new Control[7]
		{
			(Control)SpaceUi.Btn((Form)(object)this, "Nel Cestino", 110, () => Delete(recycle: true), danger: true),
			(Control)SpaceUi.Btn((Form)(object)this, "Elimina definitivamente", 175, () => Delete(recycle: false), danger: true),
			(Control)SpaceUi.Btn((Form)(object)this, "Sposta in...", 100, Move, danger: true),
			(Control)SpaceUi.Btn((Form)(object)this, "Esporta CSV...", 120, ExportCsv),
			(Control)ExportService.Button((Form)(object)this, () => (_groups.Count != 0) ? ExportService.FromGrid(_g, ((Control)this).Text, _prog.Tracker.FinalText ?? "", ((Control)_status).Text) : null, "Duplicati"),
			(Control)SpaceUi.Btn((Form)(object)this, "Mostra in Esplora risorse", 180, delegate
			{
				DataGridViewRow currentRow = _g.CurrentRow;
				if (((currentRow != null) ? ((DataGridViewBand)currentRow).Tag : null) is Duplicates.DupFile dupFile)
				{
					SpaceUi.ShowInExplorer(dupFile.Path);
				}
				return Task.CompletedTask;
			}),
			(Control)_sum
		});
		((Control)this).Controls.Add((Control)(object)_g);
		((Control)this).Controls.Add((Control)(object)val3);
		((Control)this).Controls.Add((Control)(object)val2);
		((Control)this).Controls.Add((Control)(object)_prog);
		((Control)this).Controls.Add((Control)(object)val);
		((Form)this).FormClosing += (FormClosingEventHandler)delegate
		{
			_cts?.Cancel();
		};
	}

	private async Task Search()
	{
		if (_basis == null)
		{
			return;
		}
		_cts = new CancellationTokenSource();
		List<Duplicates.DupFile> files = (from f in _basis.AllFiles()
			where !f.Link
			select new Duplicates.DupFile
			{
				Path = f.Path,
				Size = f.Size,
				Modified = f.Modified
			}).ToList();
		long min = (long)_min.Value * 1024;
		Duplicates.Stats st = null;
		_prog.Begin($"Ricerca duplicati su {files.Count:N0} file...");
		List<Duplicates.Group> list;
		try
		{
			list = await Task.Run(() => Duplicates.Find(files, min, _cts.Token, delegate(string p, int pct)
			{
				string p2 = p;
				((Control)this).BeginInvoke((Delegate)(Action)delegate
				{
					((Control)_status).Text = $"{pct}% · {p2}";
					_prog.Report(pct, "Ricerca duplicati · " + pct + " %");
				});
			}, out st));
		}
		catch (Exception ex)
		{
			_prog.Finish(ProgressOutcome.Error, "Ricerca duplicati non riuscita: " + ex.Message);
			return;
		}
		Duplicates.AutoSelect(list, Rule, ((Control)_pref).Text);
		ShowGroups(list, st);
		_prog.Finish(st.Cancelled ? ProgressOutcome.Cancelled : ProgressOutcome.Completed, $"Ricerca duplicati: {list.Count} gruppi");
	}

	internal void ShowGroups(List<Duplicates.Group> groups, Duplicates.Stats st)
	{
		_groups = groups;
		Fill();
		((Control)_status).Text = $"{groups.Count} gruppi · {groups.Sum((Duplicates.Group g) => g.Files.Count)} file · recuperabili {SpaceScanner.Human(groups.Sum((Duplicates.Group g) => g.Recoverable))}" + ((st.Unreadable > 0) ? $" · ▲ {st.Unreadable} non leggibili" : "") + (st.Cancelled ? " · INTERROTTA" : "");
		_log($"Duplicati: {groups.Count} gruppi, spazio recuperabile {SpaceScanner.Human(groups.Sum((Duplicates.Group g) => g.Recoverable))}.", Theme.Ok);
	}

	private Task Auto()
	{
		Duplicates.AutoSelect(_groups, Rule, ((Control)_pref).Text);
		Fill();
		return Task.CompletedTask;
	}

	private void Fill()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		_filling = true;
		_g.Rows.Clear();
		Font font = new Font("Segoe UI Semibold", 9.5f);
		int num = 0;
		foreach (Duplicates.Group item in _groups.Take(2000))
		{
			num++;
			int num2 = _g.Rows.Add(new object[5]
			{
				false,
				$"Gruppo {num}",
				$"{item.Files.Count} copie identiche · {SpaceScanner.Human(item.Size)} ciascuna · recuperabili {SpaceScanner.Human(item.Recoverable)}",
				"",
				""
			});
			DataGridViewRow obj = _g.Rows[num2];
			((DataGridViewBand)obj).ReadOnly = true;
			((DataGridViewBand)obj).Tag = item;
			((DataGridViewBand)obj).DefaultCellStyle.Font = font;
			((DataGridViewBand)obj).DefaultCellStyle.ForeColor = Theme.Accent;
			((DataGridViewBand)obj).DefaultCellStyle.BackColor = Theme.BgPanel;
			foreach (Duplicates.DupFile file in item.Files)
			{
				int num3 = _g.Rows.Add(new object[5]
				{
					file.Selected,
					State(file),
					file.Path,
					SpaceScanner.Human(file.Size),
					file.Modified.ToString("dd/MM/yyyy HH:mm")
				});
				((DataGridViewBand)_g.Rows[num3]).Tag = file;
				_g.Rows[num3].Cells[0].Tag = item;
				Paint(_g.Rows[num3], file);
			}
		}
		_filling = false;
		Sum();
	}

	private static string State(Duplicates.DupFile f)
	{
		if (!f.Selected)
		{
			return "√ mantieni";
		}
		return "× selezionato";
	}

	private static void Paint(DataGridViewRow r, Duplicates.DupFile f)
	{
		r.Cells[1].Style.ForeColor = (f.Selected ? Theme.Warn : Theme.Ok);
	}

	private void OnCheck(object? s, DataGridViewCellEventArgs e)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		if (_filling || e.RowIndex < 0 || e.ColumnIndex != 0)
		{
			return;
		}
		DataGridViewRow val = _g.Rows[e.RowIndex];
		if (((DataGridViewBand)val).Tag is Duplicates.DupFile dupFile && val.Cells[0].Tag is Duplicates.Group g)
		{
			bool flag = Convert.ToBoolean(val.Cells[0].Value);
			if (flag && !Duplicates.CanSelect(g, dupFile))
			{
				_filling = true;
				val.Cells[0].Value = false;
				_filling = false;
				MessageBox.Show((IWin32Window)(object)this, "Almeno una copia di ogni gruppo resta sempre: non si possono selezionare tutte.", ((Control)this).Text, (MessageBoxButtons)0, (MessageBoxIcon)64);
			}
			else
			{
				dupFile.Selected = flag;
				val.Cells[1].Value = State(dupFile);
				Paint(val, dupFile);
				Sum();
			}
		}
	}

	private void Sum()
	{
		List<Duplicates.DupFile> list = _groups.SelectMany((Duplicates.Group g) => g.Files.Where((Duplicates.DupFile f) => f.Selected)).ToList();
		((Control)_sum).Text = $"Selezionati: {list.Count} file · {SpaceScanner.Human(list.Sum((Duplicates.DupFile f) => f.Size))} · recuperabile in totale {SpaceScanner.Human(_groups.Sum((Duplicates.Group g) => g.Recoverable))}";
	}

	private List<Duplicates.DupFile> Selected()
	{
		Duplicates.EnforceKeepOne(_groups, Rule, ((Control)_pref).Text);
		return _groups.SelectMany((Duplicates.Group g) => g.Files.Where((Duplicates.DupFile f) => f.Selected)).ToList();
	}

	private async Task Delete(bool recycle)
	{
		List<Duplicates.DupFile> sel = Selected();
		if (sel.Count == 0)
		{
			return;
		}
		string msg = (recycle ? "Spostare nel Cestino" : "ELIMINARE DEFINITIVAMENTE") + $" {sel.Count} copie duplicate ({SpaceScanner.Human(sel.Sum((Duplicates.DupFile f) => f.Size))})?\nIn ogni gruppo resta la copia segnata «mantieni».";
		if (!SpaceUi.Confirm((IWin32Window)(object)this, msg, ((Control)this).Text) || (!recycle && !SpaceUi.Confirm((IWin32Window)(object)this, "Conferma di nuovo: eliminazione definitiva, senza Cestino.", ((Control)this).Text)))
		{
			return;
		}
		FileActions.Result r = await Task.Run(() => FileActions.Delete(sel.Select((Duplicates.DupFile f) => f.Path).ToList(), recycle, Uninstaller.CurrentEnv, CancellationToken.None));
		FileActions.Note(recycle ? "Duplicati nel Cestino" : "Duplicati eliminati", $"{sel.Count} copie in {_groups.Count} gruppi", r);
		After(r);
	}

	private async Task Move()
	{
		List<Duplicates.DupFile> sel = Selected();
		if (sel.Count == 0)
		{
			return;
		}
		FolderBrowserDialog val = new FolderBrowserDialog
		{
			Description = "Sposta le copie selezionate in...",
			ShowNewFolderButton = true
		};
		string dest;
		try
		{
			if ((int)((CommonDialog)val).ShowDialog((IWin32Window)(object)this) != 1)
			{
				return;
			}
			dest = val.SelectedPath;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (!SpaceUi.Confirm((IWin32Window)(object)this, $"Spostare {sel.Count} copie in {dest}? I nomi in conflitto vengono rinominati (nome (2).ext).", ((Control)this).Text))
		{
			return;
		}
		FileActions.Result r = await Task.Run(() => FileActions.Transfer(sel.Select((Duplicates.DupFile f) => f.Path).ToList(), dest, move: true, FileActions.Conflict.Rinomina, Uninstaller.CurrentEnv, CancellationToken.None));
		FileActions.Note("Duplicati spostati", $"{sel.Count} copie in {dest}", r);
		After(r);
	}

	private void After(FileActions.Result r)
	{
		_log($"Duplicati: {r.Done} file ({SpaceScanner.Human(r.Bytes)}), saltati {r.Skipped}, non riusciti {r.Failed}.", (r.Failed > 0) ? Theme.Warn : Theme.Ok);
		foreach (string item in r.Messages.Take(20))
		{
			_log("  " + item, Theme.TextDim);
		}
		foreach (Duplicates.Group group in _groups)
		{
			group.Files.RemoveAll((Duplicates.DupFile f) => !File.Exists(f.Path));
		}
		_groups.RemoveAll((Duplicates.Group g) => g.Files.Count < 2);
		Fill();
	}

	private Task ExportCsv()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		SaveFileDialog val = new SaveFileDialog
		{
			Filter = "CSV (*.csv)|*.csv",
			FileName = "PCXX1_Duplicati_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv"
		};
		try
		{
			if ((int)((CommonDialog)val).ShowDialog((IWin32Window)(object)this) != 1)
			{
				return Task.CompletedTask;
			}
			int i = 0;
			IEnumerable<string[]> rows = _groups.SelectMany(delegate(Duplicates.Group g)
			{
				i++;
				int gi = i;
				return g.Files.Select((Duplicates.DupFile f) => new string[6]
				{
					gi.ToString(),
					g.Hash,
					f.Path,
					f.Size.ToString(),
					f.Modified.ToString("yyyy-MM-dd HH:mm"),
					f.Selected ? "selezionato" : "mantieni"
				});
			});
			CsvText.SaveCsv(((FileDialog)val).FileName, CsvText.Csv(new string[6] { "Gruppo", "SHA-256", "Percorso", "Byte", "Modificato", "Stato" }, rows));
			FileOpLog.Note("Esportazione CSV (Duplicati)", ((FileDialog)val).FileName, _groups.Sum((Duplicates.Group g) => g.Files.Count), 0L, 0);
			_log("Elenco dei duplicati esportato: " + ((FileDialog)val).FileName, Theme.Ok);
			ExportNotice.Show((IWin32Window?)(object)this, ((FileDialog)val).FileName, "Elenco dei duplicati salvato");
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return Task.CompletedTask;
	}
}
