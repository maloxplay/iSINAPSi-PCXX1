using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class SpaceAnalysisForm : Form
{
	private readonly ComboBox _target = new ComboBox
	{
		Width = 430,
		DropDownStyle = (ComboBoxStyle)1
	};

	private readonly CheckBox _recurse;

	private readonly CheckBox _hidden;

	private readonly CheckBox _system;

	private readonly TextBox _exclude;

	private readonly Label _status;

	private readonly Label _selInfo;

	private readonly TextBox _explain;

	private readonly ProgressPanel _prog;

	private readonly Timer _uiTimer;

	private readonly Stopwatch _sw;

	private ScanProgress? _progress;

	private SpaceStats? _live;

	private readonly TreeView _tree;

	private readonly TreemapView _map;

	private readonly DataGridView _legend;

	private readonly Button _scan;

	private readonly Button _stop;

	private readonly Action<string, Color?> _log;

	private readonly Dictionary<SpaceNode, TreeNode> _tn;

	private CancellationTokenSource? _cts;

	private SpaceNode? _root;

	private SpaceStats? _stats;

	private bool _syncing;

	internal static readonly bool Pro = !AppPaths.IsLite;

	internal Image? Logo;

	internal string? PcName;

	private NeonProgress _bar => _prog.Bar;

	private Label _pct => _prog.Step;

	private Label _clock => _prog.Time;

	public SpaceAnalysisForm(Action<string, Color?> log, string? initial = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected O, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Expected O, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected O, but got Unknown
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Expected O, but got Unknown
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Expected O, but got Unknown
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Expected O, but got Unknown
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Expected O, but got Unknown
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_052a: Expected O, but got Unknown
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_0541: Expected O, but got Unknown
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Expected O, but got Unknown
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_056f: Expected O, but got Unknown
		//IL_059c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b9: Expected O, but got Unknown
		//IL_064c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0651: Unknown result type (might be due to invalid IL or missing references)
		//IL_0659: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_066d: Expected O, but got Unknown
		//IL_0695: Unknown result type (might be due to invalid IL or missing references)
		//IL_069a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bf: Expected O, but got Unknown
		//IL_06f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0702: Unknown result type (might be due to invalid IL or missing references)
		//IL_070d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0719: Expected O, but got Unknown
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0754: Unknown result type (might be due to invalid IL or missing references)
		//IL_075b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0763: Unknown result type (might be due to invalid IL or missing references)
		//IL_076b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0775: Unknown result type (might be due to invalid IL or missing references)
		//IL_077e: Expected O, but got Unknown
		//IL_0914: Unknown result type (might be due to invalid IL or missing references)
		//IL_091e: Expected O, but got Unknown
		//IL_093d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0947: Expected O, but got Unknown
		ThemedCheckBox themedCheckBox = new ThemedCheckBox();
		((Control)themedCheckBox).Text = "Sottocartelle";
		((CheckBox)themedCheckBox).Checked = true;
		((Control)themedCheckBox).AutoSize = true;
		((Control)themedCheckBox).Margin = new Padding(0, 8, 12, 0);
		_recurse = (CheckBox)(object)themedCheckBox;
		ThemedCheckBox themedCheckBox2 = new ThemedCheckBox();
		((Control)themedCheckBox2).Text = "File nascosti";
		((CheckBox)themedCheckBox2).Checked = true;
		((Control)themedCheckBox2).AutoSize = true;
		((Control)themedCheckBox2).Margin = new Padding(0, 8, 12, 0);
		_hidden = (CheckBox)(object)themedCheckBox2;
		ThemedCheckBox themedCheckBox3 = new ThemedCheckBox();
		((Control)themedCheckBox3).Text = "File di sistema";
		((Control)themedCheckBox3).AutoSize = true;
		((Control)themedCheckBox3).Margin = new Padding(0, 8, 12, 0);
		_system = (CheckBox)(object)themedCheckBox3;
		_exclude = Theme.Input(330);
		_status = SpaceUi.Lbl("Pronto.");
		_selInfo = SpaceUi.Lbl("Nessun elemento selezionato.", Theme.Text);
		_explain = new TextBox
		{
			Multiline = true,
			ReadOnly = true,
			ScrollBars = ScrollBars.Vertical,
			Dock = DockStyle.Bottom,
			Height = 110,
			BackColor = Theme.MatrixBg,
			ForeColor = Theme.Matrix,
			Font = new Font("Consolas", 9f),
			Text = "A cosa serve: selezionare un file o una cartella."
		};
		ProgressPanel progressPanel = new ProgressPanel();
		((Control)progressPanel).Dock = (DockStyle)1;
		((Control)progressPanel).Height = 58;
		_prog = progressPanel;
		_uiTimer = new Timer
		{
			Interval = 100
		};
		_sw = new Stopwatch();
		_tree = new TreeView
		{
			Dock = (DockStyle)5,
			CheckBoxes = true,
			BorderStyle = (BorderStyle)0,
			FullRowSelect = true,
			HideSelection = false
		};
		TreemapView treemapView = new TreemapView();
		((Control)treemapView).Dock = (DockStyle)5;
		_map = treemapView;
		_legend = new DataGridView();
		_tn = new Dictionary<SpaceNode, TreeNode>();
		PcName = Environment.MachineName;
		_log = log;
		((Control)this).Text = "Analisi spazio - iSINAPSi PCXX1 Pro";
		((Form)this).StartPosition = (FormStartPosition)4;
		((Form)this).Size = new Size(1320, 820);
		((Control)this).MinimumSize = new Size(1000, 600);
		((Control)this).BackColor = Theme.BgApp;
		((Control)this).ForeColor = Theme.Text;
		((Control)this).Font = new Font("Segoe UI", 9.5f);
		((Control)_target).BackColor = Theme.BgInput;
		((Control)_target).ForeColor = Theme.Text;
		_target.FlatStyle = (FlatStyle)0;
		((Control)_target).Margin = new Padding(0, 4, 6, 0);
		foreach (string item2 in SpaceUi.Drives())
		{
			_target.Items.Add((object)item2);
		}
		((Control)_target).Text = initial ?? ((_target.Items.Count > 0) ? ((string)_target.Items[0]) : "C:\\");
		((Control)_exclude).Margin = new Padding(0, 4, 6, 0);
		new ToolTip().SetToolTip((Control)(object)_exclude, "Separate da ; - nomi con * e ? (es. node_modules; *.tmp) o percorsi completi (es. D:\\Backup)");
		((Control)_exclude).Text = "";
		_scan = SpaceUi.Btn((Form)(object)this, "Analizza", 100, Scan);
		_stop = SpaceUi.Btn((Form)(object)this, "Interrompi", 100, delegate
		{
			_cts?.Cancel();
			return Task.CompletedTask;
		});
		((Control)_stop).Enabled = false;
		FlowLayoutPanel val = new FlowLayoutPanel
		{
			Dock = (DockStyle)1,
			Height = 44,
			Padding = new Padding(10, 6, 10, 0),
			WrapContents = false
		};
		((Control)val).Controls.AddRange((Control[])(object)new Control[5]
		{
			(Control)SpaceUi.Lbl("Unità, cartella o \\\\server\\condivisione:", Theme.Text),
			(Control)_target,
			(Control)SpaceUi.Btn((Form)(object)this, "Sfoglia...", 90, Browse),
			(Control)_scan,
			(Control)_stop
		});
		FlowLayoutPanel val2 = new FlowLayoutPanel
		{
			Dock = (DockStyle)1,
			Height = 38,
			Padding = new Padding(10, 0, 10, 0),
			WrapContents = false
		};
		((Control)val2).Controls.AddRange((Control[])(object)new Control[6]
		{
			(Control)_recurse,
			(Control)_hidden,
			(Control)_system,
			(Control)SpaceUi.Lbl("Esclusioni:", Theme.Text),
			(Control)_exclude,
			(Control)SpaceUi.Lbl("Giunzioni e collegamenti simbolici non vengono seguiti; le cartelle senza accesso sono segnalate.")
		});
		FlowLayoutPanel val3 = new FlowLayoutPanel
		{
			Dock = (DockStyle)1,
			Height = 28,
			Padding = new Padding(10, 0, 10, 0),
			WrapContents = false
		};
		((Control)_status).Margin = new Padding(0, 4, 0, 0);
		((Control)_status).ForeColor = Theme.Text;
		((Control)val3).Controls.Add((Control)(object)_status);
		((Control)_pct).Text = "Nessuna analisi in corso.";
		((Control)_clock).Text = "";
		((Control)_tree).BackColor = Theme.BgInput;
		((Control)_tree).ForeColor = Theme.Text;
		((Control)_tree).Font = new Font("Consolas", 9.5f);
		_tree.BeforeExpand += (TreeViewCancelEventHandler)delegate(object s, TreeViewCancelEventArgs e)
		{
			Expand(e.Node);
		};
		_tree.AfterCheck += (TreeViewEventHandler)delegate(object s, TreeViewEventArgs e)
		{
			if (!_syncing && e.Node.Tag is SpaceNode item)
			{
				if (e.Node.Checked)
				{
					_map.Selected.Add(item);
				}
				else
				{
					_map.Selected.Remove(item);
				}
				SelChanged();
			}
		};
		_tree.AfterSelect += (TreeViewEventHandler)delegate(object s, TreeViewEventArgs e)
		{
			TreeNode node = e.Node;
			if (((node != null) ? node.Tag : null) is SpaceNode focused)
			{
				_map.Focused = focused;
				((Control)_map).Invalidate();
			}
		};
		_map.NodeClicked += OnMapClick;
		SpaceUi.StyleGrid(_legend);
		_legend.Columns.Add((DataGridViewColumn)new DataGridViewTextBoxColumn
		{
			HeaderText = "",
			Width = 26
		});
		(string, int)[] array = new(string, int)[5]
		{
			("Estensione", 90),
			("Tipo", 150),
			("File", 70),
			("Dimensione", 95),
			("%", 55)
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (headerText, width) = array[i];
			_legend.Columns.Add((DataGridViewColumn)new DataGridViewTextBoxColumn
			{
				HeaderText = headerText,
				Width = width,
				ReadOnly = true
			});
		}
		_legend.Columns[2].AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		SplitContainer right = new SplitContainer
		{
			Dock = (DockStyle)5,
			Orientation = (Orientation)0,
			BackColor = Theme.BgApp,
			SplitterWidth = 6
		};
		((Control)right.Panel1).Controls.Add((Control)(object)_map);
		((Control)right.Panel2).Controls.Add((Control)(object)_legend);
		((Control)right.Panel2).Controls.Add(_explain);
		SplitContainer main = new SplitContainer
		{
			Dock = (DockStyle)5,
			BackColor = Theme.BgApp,
			SplitterWidth = 6
		};
		((Control)main.Panel1).Controls.Add((Control)(object)_tree);
		((Control)main.Panel2).Controls.Add((Control)(object)right);
		FlowLayoutPanel val4 = new FlowLayoutPanel
		{
			Dock = (DockStyle)2,
			Height = 50,
			Padding = new Padding(10, 9, 10, 0),
			WrapContents = false
		};
		((Control)val4).Controls.Add((Control)(object)SpaceUi.Btn((Form)(object)this, "Mostra in Esplora risorse", 180, delegate
		{
			SpaceNode spaceNode = _map.Focused ?? _map.Selected.FirstOrDefault();
			if (spaceNode != null)
			{
				SpaceUi.ShowInExplorer(spaceNode.Path);
			}
			return Task.CompletedTask;
		}));
		((Control)val4).Controls.Add((Control)(object)SpaceUi.Btn((Form)(object)this, "Esporta (PDF, HTML, PNG, CSV)...", 230, Export));
		((Control)val4).Controls.Add((Control)(object)SpaceUi.Btn((Form)(object)this, "Copia in...", 100, () => Transfer(move: false)));
		((Control)val4).Controls.Add((Control)(object)SpaceUi.Btn((Form)(object)this, "Sposta in...", 100, () => Transfer(move: true), danger: true));
		((Control)val4).Controls.Add((Control)(object)SpaceUi.Btn((Form)(object)this, "Nel Cestino", 110, () => Delete(recycle: true), danger: true));
		((Control)val4).Controls.Add((Control)(object)SpaceUi.Btn((Form)(object)this, "In Quarantena", 120, QuarantineSelection, danger: true));
		((Control)val4).Controls.Add((Control)(object)SpaceUi.Btn((Form)(object)this, "Ripristina da Quarantena", 180, OpenQuarantine));
		((Control)val4).Controls.Add((Control)(object)SpaceUi.Btn((Form)(object)this, "Elimina definitivamente", 175, () => Delete(recycle: false), danger: true));
		val4.WrapContents = true;
		val4.Height = 84;
		((Control)val4).Controls.Add((Control)(object)SpaceUi.Btn((Form)(object)this, "Trova duplicati qui...", 160, FindDuplicates));
		((Control)val4).Controls.Add((Control)(object)_selInfo);
		((Control)this).Controls.Add((Control)(object)main);
		((Control)this).Controls.Add((Control)(object)val4);
		((Control)this).Controls.Add((Control)(object)val3);
		((Control)this).Controls.Add((Control)(object)_prog);
		((Control)this).Controls.Add((Control)(object)val2);
		((Control)this).Controls.Add((Control)(object)val);
		((Form)this).Shown += delegate
		{
			main.SplitterDistance = 430;
			right.SplitterDistance = Math.Max(200, ((Control)right).Height - 210);
		};
		((Form)this).FormClosing += (FormClosingEventHandler)delegate
		{
			_cts?.Cancel();
		};
		_uiTimer.Tick += delegate
		{
			RenderProgress();
		};
		((Form)this).FormClosed += (FormClosedEventHandler)delegate
		{
			_uiTimer.Stop();
			((Component)(object)_uiTimer).Dispose();
		};
	}

	private void RenderProgress()
	{
		SpaceStats live = _live;
		ScanProgress progress = _progress;
		if (live != null)
		{
			ShowProgress(progress, live.Files, live.Dirs, live.Bytes, _sw.Elapsed, live.Current, null);
		}
	}

	internal void ShowProgress(ScanProgress? pr, long files, long dirs, long bytes, TimeSpan elapsed, string current, string? final)
	{
		int num = ((pr == null) ? (-1) : ((final != null && final.StartsWith("Completato", StringComparison.Ordinal)) ? pr.Complete() : ((final == null) ? pr.Percent(bytes) : (pr.Determinate ? pr.Last : (-1)))));
		if (final == null && num < 0)
		{
			_bar.Indeterminate = true;
		}
		else
		{
			_bar.Indeterminate = false;
			int num2 = Math.Max(0, num);
			if (num2 > _bar.Value || final != null)
			{
				_bar.Value = Math.Min(100, num2);
			}
		}
		((Control)_pct).Text = ((final != null) ? ("Analisi spazio" + ((num >= 0) ? (" · " + num + " %") : "")) : ((num >= 0) ? ("Analisi in corso · " + num + " %") : "Analisi in corso · totale non stimabile"));
		((Control)_pct).ForeColor = Theme.Text;
		((Control)_clock).Text = final ?? ("Tempo trascorso " + ScanProgress.Clock(elapsed));
		((Control)_clock).ForeColor = ((final == null) ? Theme.TextDim : (final.StartsWith("Completato", StringComparison.Ordinal) ? Theme.Ok : Theme.Warn));
		if (final == null)
		{
			((Control)_status).Text = $"{files:N0} file · {dirs:N0} cartelle · {SpaceScanner.Human(bytes)}" + ((pr != null && pr.Determinate) ? (" di circa " + SpaceScanner.Human(pr.Total)) : "") + " · " + (pr?.BasisText ?? "preparazione...") + " · " + Short(current);
		}
	}

	private Task Browse()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		FolderBrowserDialog val = new FolderBrowserDialog
		{
			Description = "Cartella da analizzare",
			ShowNewFolderButton = false
		};
		try
		{
			if ((int)((CommonDialog)val).ShowDialog((IWin32Window)(object)this) == 1)
			{
				((Control)_target).Text = val.SelectedPath;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return Task.CompletedTask;
	}

	private async Task Scan()
	{
		string path = SpaceUi.PathOf(((Control)_target).Text);
		if (path == "")
		{
			return;
		}
		SpaceOptions o = new SpaceOptions
		{
			Recurse = _recurse.Checked,
			Hidden = _hidden.Checked,
			SystemFiles = _system.Checked,
			Exclude = (from x in ((Control)_exclude).Text.Split(new char[1] { ';' })
				select x.Trim() into x
				where x != ""
				select x).ToList()
		};
		_cts = new CancellationTokenSource();
		CancellationToken token = _cts.Token;
		((Control)_scan).Enabled = false;
		((Control)_stop).Enabled = true;
		_bar.Indeterminate = false;
		_bar.Value = 0;
		_live = new SpaceStats();
		_progress = null;
		_sw.Restart();
		_uiTimer.Start();
		_log("Analisi spazio: " + path, null);
		try
		{
			_progress = await Task.Run(() => ScanProgress.For(path, o, TimeSpan.FromSeconds(2.0), token));
			SpaceStats live = _live;
			SpaceStats st = null;
			SpaceNode root = await Task.Run(() => SpaceScanner.Scan(path, o, token, null, out st, live));
			_uiTimer.Stop();
			_sw.Stop();
			string text = ScanProgress.Final(st.Cancelled, error: false, _sw.Elapsed);
			ShowProgress(_progress, st.Files, st.Dirs, st.Bytes, _sw.Elapsed, "", text);
			ShowResult(root, st);
			((Control)_status).Text = text + " · " + ((Control)_status).Text;
		}
		catch (Exception ex)
		{
			_uiTimer.Stop();
			_sw.Stop();
			string text = ScanProgress.Final(cancelled: false, error: true, _sw.Elapsed);
			ShowProgress(_progress, _live?.Files ?? 0, _live?.Dirs ?? 0, _live?.Bytes ?? 0, _sw.Elapsed, "", text);
			((Control)_status).Text = text + " · Errore: " + ex.Message;
			_log("Analisi spazio non riuscita: " + ex.Message, Theme.Err);
		}
		finally
		{
			_uiTimer.Stop();
			((Control)_scan).Enabled = true;
			((Control)_stop).Enabled = false;
			_live = null;
		}
	}

	private static string Short(string p)
	{
		if (p.Length <= 70)
		{
			return p;
		}
		return "…" + p.Substring(p.Length - 69);
	}

	internal void ShowResult(SpaceNode root, SpaceStats st)
	{
		_root = root;
		_stats = st;
		_map.Selected.Clear();
		_map.Focused = null;
		_tn.Clear();
		List<FileTypes.TypeStat> list = FileTypes.ByExtension(root);
		_map.SetData(root, list.Where((FileTypes.TypeStat x) => x.Color != FileTypes.Other).ToDictionary((FileTypes.TypeStat x) => x.Ext, (FileTypes.TypeStat x) => x.Color));
		_legend.Rows.Clear();
		foreach (FileTypes.TypeStat item in list.Take(40))
		{
			int num = _legend.Rows.Add(new object[6]
			{
				"",
				(item.Ext == "") ? "(nessuna)" : item.Ext,
				item.Category,
				item.Files.ToString("N0"),
				SpaceScanner.Human(item.Bytes),
				(root.Size > 0) ? (100.0 * (double)item.Bytes / (double)root.Size).ToString("0.0") : "0"
			});
			_legend.Rows[num].Cells[0].Style.BackColor = item.Color;
			_legend.Rows[num].Cells[0].Style.SelectionBackColor = item.Color;
		}
		List<(string, long, long)> source = FileTypes.ByCategory(list);
		_tree.BeginUpdate();
		_tree.Nodes.Clear();
		TreeNode val = NodeFor(root);
		_tree.Nodes.Add(val);
		val.Expand();
		_tree.EndUpdate();
		((Control)_status).Text = $"{root.Files:N0} file in {st.Dirs:N0} cartelle · {SpaceScanner.Human(root.Size)}" + ((st.Denied > 0) ? $" · ▲ {st.Denied} senza accesso" : "") + ((st.Links > 0) ? $" · {st.Links} collegamenti non seguiti" : "") + (st.Cancelled ? " · INTERROTTA" : "");
		_log(string.Format("Analisi spazio {0} {1}: {2:N0} file, {3}. Per tipo: ", st.Cancelled ? "annullata dopo" : "completata in", ScanProgress.Clock(st.Elapsed), root.Files, SpaceScanner.Human(root.Size)) + string.Join(", ", from c in source.Take(5)
			select c.Item1 + " " + SpaceScanner.Human(c.Item3)), Theme.Ok);
		if (st.Denied > 0)
		{
			_log(string.Format("  ▲ {0} cartelle senza accesso (non conteggiate), es. {1}", st.Denied, string.Join("; ", st.DeniedPaths.Take(3))), Theme.Warn);
		}
		SelChanged();
	}

	private TreeNode NodeFor(SpaceNode n)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected O, but got Unknown
		double num = ((n.Parent != null && n.Parent.Size > 0) ? (100.0 * (double)n.Size / (double)n.Parent.Size) : 100.0);
		string text = (n.Denied ? "  ▲ accesso negato" : (n.Link ? "  ↪ collegamento non seguito" : (n.NotScanned ? "  (non analizzata)" : "")));
		TreeNode val = new TreeNode(string.Format("{0,10}  {1,5:0.0}%  {2}{3}{4}", SpaceScanner.Human(n.Size), num, n.IsDir ? "▸ " : "", n.Name, text))
		{
			Tag = n
		};
		if (n.Denied || n.Link)
		{
			val.ForeColor = Theme.Warn;
		}
		else if (!n.IsDir)
		{
			val.ForeColor = ((_map.ColorOf(n) == FileTypes.Other) ? Theme.TextDim : ControlPaint.Light(_map.ColorOf(n), 0.6f));
		}
		if (n.IsDir && n.Children.Count > 0)
		{
			val.Nodes.Add(new TreeNode("…"));
		}
		_tn[n] = val;
		return val;
	}

	private void Expand(TreeNode t)
	{
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Expected O, but got Unknown
		if (!(t.Tag is SpaceNode spaceNode) || t.Nodes.Count != 1 || t.Nodes[0].Tag != null)
		{
			return;
		}
		_tree.BeginUpdate();
		t.Nodes.Clear();
		foreach (SpaceNode item in spaceNode.Children.Take(500))
		{
			TreeNode val = NodeFor(item);
			if (_map.Selected.Contains(item))
			{
				_syncing = true;
				val.Checked = true;
				_syncing = false;
			}
			t.Nodes.Add(val);
		}
		if (spaceNode.Children.Count > 500)
		{
			t.Nodes.Add(new TreeNode($"… altri {spaceNode.Children.Count - 500} elementi ({SpaceScanner.Human(spaceNode.Children.Skip(500).Sum((SpaceNode x) => x.Size))})")
			{
				ForeColor = Theme.TextDim,
				Tag = null
			});
		}
		_tree.EndUpdate();
	}

	private void OnMapClick(SpaceNode n, bool ctrl)
	{
		_map.Focused = n;
		if (ctrl && !_map.Selected.Remove(n))
		{
			_map.Selected.Add(n);
		}
		Stack<SpaceNode> stack = new Stack<SpaceNode>();
		for (SpaceNode spaceNode = n; spaceNode != null; spaceNode = spaceNode.Parent)
		{
			stack.Push(spaceNode);
		}
		foreach (SpaceNode item in stack)
		{
			if (_tn.TryGetValue(item, out TreeNode value) && item != n)
			{
				value.Expand();
			}
		}
		if (_tn.TryGetValue(n, out TreeNode value2))
		{
			_syncing = true;
			value2.Checked = _map.Selected.Contains(n);
			_syncing = false;
			_tree.SelectedNode = value2;
			value2.EnsureVisible();
		}
		((Control)_map).Invalidate();
		SelChanged();
	}

	private List<SpaceNode> Selection()
	{
		List<SpaceNode> sel = _map.Selected.ToList();
		return sel.Where((SpaceNode n) => !sel.Any((SpaceNode o) => o != n && IsAncestor(o, n))).ToList();
	}

	private static bool IsAncestor(SpaceNode a, SpaceNode n)
	{
		for (SpaceNode parent = n.Parent; parent != null; parent = parent.Parent)
		{
			if (parent == a)
			{
				return true;
			}
		}
		return false;
	}

	private void SelChanged()
	{
		List<SpaceNode> list = Selection();
		((Control)_selInfo).Text = ((list.Count == 0) ? "Nessun elemento selezionato (casella nell'albero o Ctrl+clic nella treemap)." : $"Selezionati: {list.Count} elementi · {SpaceScanner.Human(list.Sum((SpaceNode x) => x.Size))}");
		if (list.Count == 1)
		{
			FileExplanation ex = FileExplain.Explain(list[0].Path);
			_explain.Text = "A cosa serve: " + ex.Title + Environment.NewLine +
				"Rischio: " + FileExplain.RiskLabel(ex.Risk) + Environment.NewLine +
				ex.What + Environment.NewLine +
				"Azione consigliata: " + ex.Action + Environment.NewLine +
				ex.Metadata;
		}
		else
		{
			_explain.Text = "A cosa serve: selezionare un solo file o una cartella per la spiegazione offline.";
		}
	}

	private Task OpenQuarantine()
	{
		using QuarantineForm form = new QuarantineForm();
		form.ShowDialog(this);
		return Task.CompletedTask;
	}

	private async Task QuarantineSelection()
	{
		List<SpaceNode> sel = Selection();
		if (sel.Count == 0)
		{
			return;
		}
		string? dest = QuarantineStore.DefaultRoot();
		using (FolderBrowserDialog dlg = new FolderBrowserDialog { Description = "Cartella di Quarantena PCXX1 (disco locale o USB, così si libera spazio su C:)" })
		{
			dlg.SelectedPath = dest;
			if (dlg.ShowDialog(this) != DialogResult.OK)
			{
				return;
			}
			dest = dlg.SelectedPath;
		}
		if (!SpaceUi.Confirm(this, "Spostare in Quarantena PCXX1 " + sel.Count + " elementi?\n\nDestinazione: " + dest + "\nI file restano ripristinabili con verifica SHA-256.", Text))
		{
			return;
		}
		_prog.Begin("Quarantena");
		QuarantineManifest man = await Task.Run(() => QuarantineStore.MoveToQuarantine(sel.Select(x => x.Path), dest!, (i, tot) => _prog.Report(tot == 0 ? 100 : i * 100 / tot)));
		_prog.Finish(ProgressOutcome.Completed, "Quarantena " + man.Session);
		_log("Quarantena " + man.Session + ": " + man.Items.Count + " elementi in " + dest, Theme.Ok);
		foreach (SpaceNode item in sel.Where(n => !File.Exists(n.Path) && !Directory.Exists(n.Path)))
		{
			RemoveFromModel(item);
		}
		Refresh2();
	}

	private Task Export()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Invalid comparison between Unknown and I4
		if (_root == null)
		{
			((Control)_status).Text = "Prima esegui un'analisi.";
			return Task.CompletedTask;
		}
		SaveFileDialog val = new SaveFileDialog
		{
			Filter = "PDF con treemap ed elenco (*.pdf)|*.pdf|Immagine della treemap (*.png)|*.png|CSV degli spazi rappresentati (*.csv)|*.csv|CSV di dettaglio (cartelle e file) (*.csv)|*.csv|Pagina HTML degli spazi rappresentati (*.html)|*.html",
			FileName = "PCXX1_AnalisiSpazio_" + DateTime.Now.ToString("yyyyMMdd_HHmm"),
			AddExtension = true,
			OverwritePrompt = true
		};
		try
		{
			if ((int)((CommonDialog)val).ShowDialog((IWin32Window)(object)this) != 1)
			{
				return Task.CompletedTask;
			}
			int filterIndex = ((FileDialog)val).FilterIndex;
			string text = Path.ChangeExtension(((FileDialog)val).FileName, filterIndex switch
			{
				5 => ".html", 
				2 => ".png", 
				1 => ".pdf", 
				_ => ".csv", 
			});
			if (filterIndex == 4)
			{
				ExportDetailCsv(text);
				return Task.CompletedTask;
			}
			List<FileTypes.TypeStat> list = FileTypes.ByExtension(_root);
			Dictionary<string, Color> colors = list.Where((FileTypes.TypeStat x) => x.Color != FileTypes.Other).ToDictionary((FileTypes.TypeStat x) => x.Ext, (FileTypes.TypeStat x) => x.Color);
			List<SpaceExport.Row> list2 = SpaceExport.Represented(_root, ColorOfExt);
			switch (filterIndex)
			{
			case 3:
				CsvText.SaveCsv(text, SpaceExport.Csv(list2));
				break;
			case 5:
				ExportService.Write(text, 2, SpaceExport.Data(_root, _stats, list2), PcName, Logo);
				break;
			default:
			{
				Bitmap val2 = SpaceExport.Render(_root, (SpaceNode n) => (!n.IsDir) ? ColorOfExt(n.Ext) : FileTypes.Folder, list2);
				try
				{
					if (filterIndex == 2)
					{
						SpaceExport.SavePng(val2, text);
					}
					else
					{
						SpaceExport.BuildPdf(_root, _stats, (Image)(object)val2, list, list2, PcName, Logo).Save(text);
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
				break;
			}
			}
			FileOpLog.Note("Esportazione " + filterIndex switch
			{
				5 => "HTML", 
				2 => "PNG", 
				1 => "PDF", 
				_ => "CSV", 
			} + " (Analisi spazio)", text, list2.Count, 0L, 0);
			_log(filterIndex switch
			{
				5 => "HTML", 
				2 => "Immagine", 
				1 => "PDF", 
				_ => "CSV", 
			} + " dell'analisi spazio salvato: " + text, Theme.Ok);
			((Control)_status).Text = "Salvato: " + text;
			ExportNotice.Show((IWin32Window?)(object)this, text, "Analisi spazio esportata");
			Color ColorOfExt(string e)
			{
				if (!(e == ""))
				{
					if (!colors.TryGetValue(e, out var value))
					{
						return FileTypes.Other;
					}
					return value;
				}
				return FileTypes.Folder;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return Task.CompletedTask;
	}

	private void ExportDetailCsv(string file)
	{
		if (_root == null)
		{
			return;
		}
		List<SpaceNode> list = Selection();
		List<SpaceNode> list2 = ((list.Count > 0) ? list : _root.Children);
		var anon = new
		{
			FileName = file
		};
		IEnumerable<string[]> rows = from n in list2.SelectMany((SpaceNode n) => (!n.IsDir) ? new SpaceNode[1] { n } : new SpaceNode[1] { n }.Concat((from f in n.AllFiles()
				orderby f.Size descending
				select f).Take(20000)))
			select new string[8]
			{
				n.Path,
				n.IsDir ? "cartella" : "file",
				n.Size.ToString(),
				SpaceScanner.Human(n.Size),
				n.Files.ToString(),
				n.Ext,
				FileTypes.CategoryOf(n.Ext),
				(n.Modified.Year > 1900) ? n.Modified.ToString("yyyy-MM-dd HH:mm") : ""
			};
		CsvText.SaveCsv(anon.FileName, CsvText.Csv(new string[8] { "Percorso", "Tipo", "Byte", "Dimensione", "File", "Estensione", "Categoria", "Modificato" }, rows));
		FileOpLog.Note("Esportazione CSV (Analisi spazio)", anon.FileName, list2.Count, 0L, 0);
		_log("Elenco esportato: " + anon.FileName, Theme.Ok);
		ExportNotice.Show((IWin32Window?)(object)this, anon.FileName, "CSV di dettaglio salvato");
	}

	private void RemoveFromModel(SpaceNode n)
	{
		if (n.Parent != null)
		{
			n.Parent.Children.Remove(n);
			for (SpaceNode parent = n.Parent; parent != null; parent = parent.Parent)
			{
				parent.Size -= n.Size;
				parent.Files -= n.Files;
			}
			_map.Selected.Remove(n);
		}
	}

	private void Refresh2()
	{
		if (_root != null && _stats != null)
		{
			ShowResult(_root, _stats);
		}
	}

	private async Task Transfer(bool move)
	{
		List<SpaceNode> sel = Selection();
		if (sel.Count == 0)
		{
			return;
		}
		FolderBrowserDialog val = new FolderBrowserDialog
		{
			Description = (move ? "Sposta in..." : "Copia in..."),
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
		FileActions.Conflict? mode = AskConflict();
		if (!mode.HasValue || (move && !SpaceUi.Confirm((IWin32Window)(object)this, $"Spostare {sel.Count} elementi ({SpaceScanner.Human(sel.Sum((SpaceNode x) => x.Size))}) in {dest}?\n\nPrima viene completata la copia, poi eliminata l'origine.", ((Control)this).Text)))
		{
			return;
		}
		FileActions.Result r = await Task.Run(() => FileActions.Transfer(sel.Select((SpaceNode x) => x.Path).ToList(), dest, move, mode.Value, Uninstaller.CurrentEnv, CancellationToken.None));
		FileActions.Note(move ? "Spostamento" : "Copia", $"{sel.Count} elementi in {dest}", r);
		Report(move ? "Spostati" : "Copiati", r);
		if (!move)
		{
			return;
		}
		foreach (SpaceNode item in sel.Where((SpaceNode n) => !File.Exists(n.Path) && !Directory.Exists(n.Path)))
		{
			RemoveFromModel(item);
		}
		Refresh2();
	}

	private FileActions.Conflict? AskConflict()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		DialogResult val = MessageBox.Show((IWin32Window)(object)this, "Se nella destinazione esiste già un elemento con lo stesso nome:\n\nSì = rinomina la copia (nome (2).ext)\nNo = salta\nAnnulla = interrompi", ((Control)this).Text, (MessageBoxButtons)3, (MessageBoxIcon)32);
		if ((int)val != 6)
		{
			if ((int)val != 7)
			{
				return null;
			}
			return FileActions.Conflict.Salta;
		}
		return FileActions.Conflict.Rinomina;
	}

	private async Task Delete(bool recycle)
	{
		List<SpaceNode> sel = Selection();
		if (sel.Count == 0)
		{
			return;
		}
		string arg = SpaceScanner.Human(sel.Sum((SpaceNode x) => x.Size));
		string text = (recycle ? $"Spostare nel Cestino {sel.Count} elementi ({arg})?" : $"ELIMINARE DEFINITIVAMENTE {sel.Count} elementi ({arg})?\n\nNon passano dal Cestino e non si possono recuperare.");
		text = text + "\n\n" + string.Join("\n", from x in sel.Take(12)
			select "• " + x.Path) + ((sel.Count > 12) ? $"\n… e altri {sel.Count - 12}" : "");
		if (!SpaceUi.Confirm((IWin32Window)(object)this, text, ((Control)this).Text) || (!recycle && !SpaceUi.Confirm((IWin32Window)(object)this, "Conferma di nuovo: eliminazione definitiva, senza Cestino.", ((Control)this).Text)))
		{
			return;
		}
		FileActions.Result r = await Task.Run(() => FileActions.Delete(sel.Select((SpaceNode x) => x.Path).ToList(), recycle, Uninstaller.CurrentEnv, CancellationToken.None));
		FileActions.Note(recycle ? "Eliminazione nel Cestino" : "Eliminazione definitiva", $"{sel.Count} elementi selezionati in Analisi spazio", r);
		Report(recycle ? "Nel Cestino" : "Eliminati", r);
		foreach (SpaceNode item in sel.Where((SpaceNode n) => !File.Exists(n.Path) && !Directory.Exists(n.Path)))
		{
			RemoveFromModel(item);
		}
		Refresh2();
	}

	private void Report(string what, FileActions.Result r)
	{
		_log($"{what}: {r.Done} elementi ({SpaceScanner.Human(r.Bytes)}), saltati {r.Skipped}, non riusciti {r.Failed}.", (r.Failed > 0) ? Theme.Warn : Theme.Ok);
		foreach (string item in r.Messages.Take(30))
		{
			_log("  " + item, Theme.TextDim);
		}
	}

	private Task FindDuplicates()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		SpaceNode spaceNode = ((_map.Focused != null && _map.Focused.IsDir) ? _map.Focused : _root);
		if (spaceNode == null)
		{
			return Task.CompletedTask;
		}
		DuplicatesForm duplicatesForm = new DuplicatesForm(_log, spaceNode);
		try
		{
			((Form)duplicatesForm).ShowDialog((IWin32Window)(object)this);
		}
		finally
		{
			((IDisposable)(object)duplicatesForm)?.Dispose();
		}
		return Task.CompletedTask;
	}
}
