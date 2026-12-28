using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class DownloadsForm : Form
{
	private readonly DataGridView _g = new DataGridView();

	private readonly NumericUpDown _days = new NumericUpDown
	{
		Minimum = 0m,
		Maximum = 3650m,
		Value = 30m,
		Width = 70,
		Margin = new Padding(0, 5, 6, 0)
	};

	private readonly CheckBox _others;

	private readonly Label _sum;

	private readonly Action<string, Color?> _log;

	private List<DownloadsCleanup.Item> _items;

	private List<string> _folders;

	private bool _filling;

	private readonly ProgressPanel _prog;

	public DownloadsForm(Action<string, Color?> log)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected O, but got Unknown
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected O, but got Unknown
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Expected O, but got Unknown
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Expected O, but got Unknown
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Expected O, but got Unknown
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Expected O, but got Unknown
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Expected O, but got Unknown
		ThemedCheckBox themedCheckBox = new ThemedCheckBox();
		((Control)themedCheckBox).Text = "Anche gli altri profili utente";
		((Control)themedCheckBox).AutoSize = true;
		((Control)themedCheckBox).Margin = new Padding(8, 8, 12, 0);
		_others = (CheckBox)(object)themedCheckBox;
		_sum = SpaceUi.Lbl("", Theme.Text);
		_items = new List<DownloadsCleanup.Item>();
		_folders = new List<string>();
		ProgressPanel progressPanel = new ProgressPanel();
		((Control)progressPanel).Dock = (DockStyle)1;
		((Control)progressPanel).Height = 58;
		_prog = progressPanel;
		_log = log;
		((Control)this).Text = "Cartella Download - iSINAPSi PCXX1 Pro";
		((Form)this).StartPosition = (FormStartPosition)4;
		((Form)this).Size = new Size(1120, 680);
		((Control)this).MinimumSize = new Size(820, 420);
		((Control)this).BackColor = Theme.BgApp;
		((Control)this).ForeColor = Theme.Text;
		((Control)this).Font = new Font("Segoe UI", 9.5f);
		((Control)_days).BackColor = Theme.BgInput;
		((Control)_days).ForeColor = Theme.Text;
		((Control)_others).Visible = SpaceAnalysisForm.Pro;
		FlowLayoutPanel val = new FlowLayoutPanel
		{
			Dock = (DockStyle)1,
			Height = 44,
			Padding = new Padding(10, 6, 10, 0),
			WrapContents = false
		};
		((Control)val).Controls.AddRange((Control[])(object)new Control[7]
		{
			(Control)SpaceUi.Lbl("Mostra gli elementi più vecchi di", Theme.Text),
			(Control)_days,
			(Control)SpaceUi.Lbl("giorni (0 = tutti)", Theme.Text),
			(Control)_others,
			(Control)SpaceUi.Btn((Form)(object)this, "Aggiorna", 90, Reload),
			(Control)SpaceUi.Btn((Form)(object)this, "Seleziona tutti quelli mostrati", 210, delegate
			{
				SetAll(v: true);
				return Task.CompletedTask;
			}),
			(Control)SpaceUi.Btn((Form)(object)this, "Deseleziona", 100, delegate
			{
				SetAll(v: false);
				return Task.CompletedTask;
			})
		});
		FlowLayoutPanel val2 = new FlowLayoutPanel
		{
			Dock = (DockStyle)1,
			Height = 28,
			Padding = new Padding(10, 0, 10, 0)
		};
		((Control)val2).Controls.Add((Control)(object)SpaceUi.Lbl("Nessun file è preselezionato. Controlla l'elenco: la cartella Download può contenere documenti importanti. Predefinito: Cestino (recuperabile)."));
		SpaceUi.StyleGrid(_g);
		_g.ReadOnly = false;
		_g.Columns.Add((DataGridViewColumn)new DataGridViewCheckBoxColumn
		{
			HeaderText = "",
			Width = 34
		});
		(string, int)[] array = new(string, int)[6]
		{
			("Profilo", 110),
			("Nome", 420),
			("Tipo", 150),
			("Dimensione", 100),
			("Modificato", 130),
			("Giorni", 70)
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
		_g.CellValueChanged += (DataGridViewCellEventHandler)delegate(object s, DataGridViewCellEventArgs e)
		{
			if (!_filling && e.RowIndex >= 0 && e.ColumnIndex == 0 && ((DataGridViewBand)_g.Rows[e.RowIndex]).Tag is DownloadsCleanup.Item item2)
			{
				item2.Selected = Convert.ToBoolean(_g.Rows[e.RowIndex].Cells[0].Value);
				Sum();
			}
		};
		_days.ValueChanged += delegate
		{
			Fill();
		};
		FlowLayoutPanel val3 = new FlowLayoutPanel
		{
			Dock = (DockStyle)2,
			Height = 50,
			Padding = new Padding(10, 9, 10, 0),
			WrapContents = false
		};
		((Control)val3).Controls.AddRange((Control[])(object)new Control[5]
		{
			(Control)SpaceUi.Btn((Form)(object)this, "Mostra in Esplora risorse", 180, delegate
			{
				DataGridViewRow currentRow = _g.CurrentRow;
				if (((currentRow != null) ? ((DataGridViewBand)currentRow).Tag : null) is DownloadsCleanup.Item item)
				{
					SpaceUi.ShowInExplorer(item.Path);
				}
				return Task.CompletedTask;
			}),
			(Control)SpaceUi.Btn((Form)(object)this, "Sposta nel Cestino", 150, () => Delete(recycle: true), danger: true),
			(Control)SpaceUi.Btn((Form)(object)this, "Elimina definitivamente", 175, () => Delete(recycle: false), danger: true),
			(Control)ExportService.Button((Form)(object)this, () => ExportService.FromGrid(_g, "Cartella Download", _prog.Tracker.FinalText ?? "", ((Control)_sum).Text), "Download"),
			(Control)_sum
		});
		((Control)this).Controls.Add((Control)(object)_g);
		((Control)this).Controls.Add((Control)(object)val3);
		((Control)this).Controls.Add((Control)(object)val2);
		((Control)this).Controls.Add((Control)(object)_prog);
		((Control)this).Controls.Add((Control)(object)val);
		((Form)this).Shown += async delegate
		{
			await Reload();
		};
	}

	private async Task Reload()
	{
		bool others = _others.Checked;
		_prog.Begin("Lettura della cartella Download...");
		_prog.Report(-1);
		(List<(string, string)>, List<DownloadsCleanup.Item>) tuple = await Task.Run(delegate
		{
			string text = DownloadsCleanup.CurrentUserFolder();
			List<(string, string)> list = new List<(string, string)> { (Environment.UserName, text) };
			if (others)
			{
				list.AddRange(DownloadsCleanup.OtherProfiles(Path.GetDirectoryName(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)) ?? "", text));
			}
			return ((List<(string profile, string folder)> folders, List<DownloadsCleanup.Item> items))(folders: list, items: list.SelectMany<(string, string), DownloadsCleanup.Item>(((string profile, string folder) f) => DownloadsCleanup.List(f.folder, f.profile)).ToList());
		});
		SetItems(tuple.Item2, tuple.Item1.Select<(string, string), string>(((string profile, string folder) f) => f.folder).ToList());
		_prog.Finish(ProgressOutcome.Completed, $"Cartella Download: {tuple.Item2.Count} elementi letti");
	}

	internal void SetItems(List<DownloadsCleanup.Item> items, List<string> folders)
	{
		_items = items;
		_folders = folders;
		Fill();
	}

	private void Fill()
	{
		_filling = true;
		_g.Rows.Clear();
		DateTime now = DateTime.Now;
		foreach (DownloadsCleanup.Item item in DownloadsCleanup.OlderThan(_items, (int)_days.Value, now))
		{
			string text = (item.IsDir ? "" : SpaceScanner.ExtOf(item.Path));
			int num = _g.Rows.Add(new object[7]
			{
				item.Selected,
				item.Profile,
				(item.IsDir ? "▸ " : "") + Path.GetFileName(item.Path),
				item.IsDir ? "cartella" : (FileTypes.CategoryOf(text) + ((text != "") ? (" (" + text + ")") : "")),
				SpaceScanner.Human(item.Size),
				item.Modified.ToString("dd/MM/yyyy HH:mm"),
				((int)(now - item.Modified).TotalDays).ToString()
			});
			((DataGridViewBand)_g.Rows[num]).Tag = item;
		}
		_filling = false;
		Sum();
	}

	private IEnumerable<DownloadsCleanup.Item> Shown2()
	{
		return (from DataGridViewRow r in (IEnumerable)_g.Rows
			select ((DataGridViewBand)r).Tag).OfType<DownloadsCleanup.Item>();
	}

	private void SetAll(bool v)
	{
		foreach (DownloadsCleanup.Item item in _items)
		{
			item.Selected = false;
		}
		if (v)
		{
			foreach (DownloadsCleanup.Item item2 in Shown2())
			{
				item2.Selected = true;
			}
		}
		Fill();
	}

	private void Sum()
	{
		List<DownloadsCleanup.Item> list = Shown2().ToList();
		List<DownloadsCleanup.Item> list2 = _items.Where((DownloadsCleanup.Item i) => i.Selected).ToList();
		((Control)_sum).Text = $"Mostrati {list.Count} ({SpaceScanner.Human(list.Sum((DownloadsCleanup.Item i) => i.Size))}) · selezionati {list2.Count} ({SpaceScanner.Human(list2.Sum((DownloadsCleanup.Item i) => i.Size))})";
	}

	private async Task Delete(bool recycle)
	{
		List<DownloadsCleanup.Item> list = _items.Where((DownloadsCleanup.Item i) => i.Selected).ToList();
		if (list.Count == 0)
		{
			MessageBox.Show((IWin32Window)(object)this, "Nessun elemento selezionato.", ((Control)this).Text);
			return;
		}
		string msg = (recycle ? "Spostare nel Cestino" : "ELIMINARE DEFINITIVAMENTE") + $" {list.Count} elementi della cartella Download ({SpaceScanner.Human(list.Sum((DownloadsCleanup.Item i) => i.Size))})?\n\n" + string.Join("\n", from i in list.Take(12)
			select "• " + Path.GetFileName(i.Path)) + ((list.Count > 12) ? $"\n… e altri {list.Count - 12}" : "");
		if (!SpaceUi.Confirm((IWin32Window)(object)this, msg, ((Control)this).Text) || (!recycle && !SpaceUi.Confirm((IWin32Window)(object)this, "Conferma di nuovo: eliminazione definitiva, senza Cestino.", ((Control)this).Text)))
		{
			return;
		}
		int total = list.Count;
		int doneN = 0;
		_prog.Begin((recycle ? "Spostamento nel Cestino" : "Eliminazione definitiva") + $" di {total} elementi...");
		(int, int, long, List<string>) tuple = await Task.Run(() => DownloadsCleanup.Delete(_items, _folders, delegate(string p, bool dir)
		{
			int num = Interlocked.Increment(ref doneN);
			_prog.Report((total > 0) ? ((num - 1) * 100 / total) : (-1), $"{num} di {total} · {Path.GetFileName(p)}");
			if (recycle)
			{
				DownloadsCleanup.ToRecycleBin(p, dir);
			}
			else if (dir)
			{
				Directory.Delete(p, recursive: true);
			}
			else
			{
				File.SetAttributes(p, FileAttributes.Normal);
				File.Delete(p);
			}
		}));
		FileOpLog.Note(recycle ? "Cartella Download nel Cestino" : "Cartella Download eliminazione definitiva", $"elementi più vecchi di {_days.Value} giorni, selezionati a mano", tuple.Item1, tuple.Item3, tuple.Item2);
		_log($"Cartella Download: {tuple.Item1} elementi ({SpaceScanner.Human(tuple.Item3)}) " + (recycle ? "nel Cestino" : "eliminati") + ((tuple.Item2 > 0) ? $", {tuple.Item2} non riusciti" : "") + ".", (tuple.Item2 > 0) ? Theme.Warn : Theme.Ok);
		foreach (string item in tuple.Item4.Take(20))
		{
			_log("  " + item, Theme.TextDim);
		}
		_prog.Finish((tuple.Item2 > 0 && tuple.Item1 == 0) ? ProgressOutcome.Error : ProgressOutcome.Completed, $"{tuple.Item1} elementi " + (recycle ? "nel Cestino" : "eliminati") + ((tuple.Item2 > 0) ? $", {tuple.Item2} non riusciti" : ""));
		_items.RemoveAll((DownloadsCleanup.Item i) => !File.Exists(i.Path) && !Directory.Exists(i.Path));
		Fill();
	}
}
