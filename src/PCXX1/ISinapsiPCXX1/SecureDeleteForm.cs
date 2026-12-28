using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class SecureDeleteForm : Form
{
	private readonly DataGridView _g = new DataGridView();

	private readonly ComboBox _level = new ComboBox
	{
		DropDownStyle = (ComboBoxStyle)2,
		Width = 520,
		Margin = new Padding(0, 4, 8, 0)
	};

	private readonly CheckBox _free;

	private readonly Label _disk;

	internal readonly ProgressPanel Prog;

	private readonly ListBox _log;

	private readonly List<(string Text, string Level)> _lines;

	private readonly Action<string, Color?> _mainLog;

	private readonly Button _go;

	private readonly Button _cancel;

	private CancellationTokenSource? _cts;

	private bool _running;

	internal SecureDelete.DiskKind Disk;

	internal SecureDelete.Level Level => (SecureDelete.Level)Math.Max(0, ((ListControl)_level).SelectedIndex);

	internal IEnumerable<string> Targets => from DataGridViewRow r in (IEnumerable)_g.Rows
		select (string)r.Cells[0].Value;

	public SecureDeleteForm(Action<string, Color?> mainLog)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Expected O, but got Unknown
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Expected O, but got Unknown
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Expected O, but got Unknown
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Expected O, but got Unknown
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Expected O, but got Unknown
		//IL_0454: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Expected O, but got Unknown
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04da: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Expected O, but got Unknown
		//IL_0504: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_058b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		//IL_066a: Expected O, but got Unknown
		ThemedCheckBox themedCheckBox = new ThemedCheckBox();
		((Control)themedCheckBox).Text = "Sovrascrivi anche lo spazio libero del volume (solo Estremo, lento)";
		((Control)themedCheckBox).AutoSize = true;
		((Control)themedCheckBox).Margin = new Padding(0, 8, 0, 0);
		((Control)themedCheckBox).Enabled = false;
		_free = (CheckBox)(object)themedCheckBox;
		_disk = new Label
		{
			AutoSize = false,
			Dock = (DockStyle)1,
			Height = 64,
			Padding = new Padding(10, 4, 10, 0),
			ForeColor = Theme.TextDim,
			Text = "Aggiungi file o cartelle: il tipo di disco viene rilevato automaticamente."
		};
		ProgressPanel progressPanel = new ProgressPanel();
		((Control)progressPanel).Dock = (DockStyle)1;
		((Control)progressPanel).Height = 58;
		Prog = progressPanel;
		_log = new ListBox
		{
			Dock = (DockStyle)5,
			BorderStyle = (BorderStyle)0,
			IntegralHeight = false
		};
		_lines = new List<(string, string)>();
		_mainLog = mainLog;
		((Control)this).Text = "Eliminazione sicura - iSINAPSi PCXX1 Pro";
		((Form)this).StartPosition = (FormStartPosition)4;
		((Form)this).Size = new Size(1120, 760);
		((Control)this).MinimumSize = new Size(900, 560);
		((Control)this).BackColor = Theme.BgApp;
		((Control)this).ForeColor = Theme.Text;
		((Control)this).Font = new Font("Segoe UI", 9.5f);
		((Control)_level).BackColor = Theme.BgInput;
		((Control)_level).ForeColor = Theme.Text;
		_level.FlatStyle = (FlatStyle)0;
		foreach (SecureDelete.Level value in Enum.GetValues(typeof(SecureDelete.Level)))
		{
			_level.Items.Add((object)SecureDelete.Describe(value));
		}
		((ListControl)_level).SelectedIndex = 1;
		_level.SelectedIndexChanged += delegate
		{
			((Control)_free).Enabled = Level == SecureDelete.Level.Estremo;
			if (!((Control)_free).Enabled)
			{
				_free.Checked = false;
			}
		};
		FlowLayoutPanel val = new FlowLayoutPanel
		{
			Dock = (DockStyle)1,
			Height = 46,
			Padding = new Padding(10, 6, 10, 0),
			WrapContents = false
		};
		((Control)val).Controls.AddRange((Control[])(object)new Control[5]
		{
			(Control)SpaceUi.Btn((Form)(object)this, "Aggiungi file...", 130, AddFiles),
			(Control)SpaceUi.Btn((Form)(object)this, "Aggiungi cartella...", 150, AddFolder),
			(Control)SpaceUi.Btn((Form)(object)this, "Togli dalla lista", 130, delegate
			{
				//IL_0019: Unknown result type (might be due to invalid IL or missing references)
				//IL_001f: Expected O, but got Unknown
				foreach (DataGridViewRow item in (BaseCollection)_g.SelectedRows)
				{
					DataGridViewRow val5 = item;
					if (!_running)
					{
						_g.Rows.Remove(val5);
					}
				}
				UpdateDisk();
				return Task.CompletedTask;
			}),
			(Control)SpaceUi.Lbl("Livello:", Theme.Text),
			(Control)_level
		});
		FlowLayoutPanel val2 = new FlowLayoutPanel
		{
			Dock = (DockStyle)1,
			Height = 34,
			Padding = new Padding(10, 0, 10, 0),
			WrapContents = false
		};
		((Control)val2).Controls.AddRange((Control[])(object)new Control[2]
		{
			(Control)_free,
			(Control)SpaceUi.Lbl("   Collegamenti e giunzioni non vengono mai seguiti. Cartelle di sistema, profilo, radici, Program Files e Windows sono bloccati.")
		});
		SpaceUi.StyleGrid(_g);
		_g.ReadOnly = true;
		_g.MultiSelect = true;
		_g.SelectionMode = (DataGridViewSelectionMode)1;
		(string, int)[] array = new(string, int)[3]
		{
			("Percorso", 620),
			("Tipo", 110),
			("Stato", 300)
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (headerText, width) = array[i];
			_g.Columns.Add((DataGridViewColumn)new DataGridViewTextBoxColumn
			{
				HeaderText = headerText,
				Width = width
			});
		}
		_g.Columns[0].AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((Control)_log).BackColor = Theme.BgInput;
		((Control)_log).ForeColor = Theme.Text;
		((Control)_log).Font = new Font("Consolas", 9f);
		SplitContainer split = new SplitContainer
		{
			Dock = (DockStyle)5,
			Orientation = (Orientation)0,
			BackColor = Theme.BgApp,
			SplitterWidth = 6
		};
		((Control)split.Panel1).Controls.Add((Control)(object)_g);
		((Control)split.Panel2).Controls.Add((Control)(object)_log);
		FlowLayoutPanel val3 = new FlowLayoutPanel
		{
			Dock = (DockStyle)2,
			Height = 52,
			Padding = new Padding(10, 9, 10, 0),
			WrapContents = false
		};
		_go = Theme.Button("Elimina in modo sicuro...", 210, 34, danger: true);
		((Control)_go).Margin = new Padding(0, 0, 6, 0);
		((Control)_go).Click += async delegate
		{
			await Go();
		};
		_cancel = Theme.Button("Annulla operazione", 160);
		((Control)_cancel).Margin = new Padding(0, 0, 6, 0);
		((Control)_cancel).Enabled = false;
		((Control)_cancel).Click += delegate
		{
			_cts?.Cancel();
			((Control)_cancel).Enabled = false;
			Log("Annullamento richiesto: si ferma al prossimo blocco.", Theme.Warn);
		};
		Button val4 = Theme.Button("Chiudi", 100);
		((Control)val4).Margin = new Padding(0, 0, 6, 0);
		((Control)val4).Click += delegate
		{
			((Form)this).Close();
		};
		((Control)val3).Controls.AddRange((Control[])(object)new Control[4]
		{
			(Control)_go,
			(Control)_cancel,
			(Control)ExportService.Button((Form)(object)this, Data, "EliminazioneSicura"),
			(Control)val4
		});
		((Control)this).Controls.Add((Control)(object)split);
		((Control)this).Controls.Add((Control)(object)Prog);
		((Control)this).Controls.Add((Control)(object)_disk);
		((Control)this).Controls.Add((Control)(object)val2);
		((Control)this).Controls.Add((Control)(object)val);
		((Control)this).Controls.Add((Control)(object)val3);
		((Form)this).Shown += delegate
		{
			split.SplitterDistance = Math.Max(140, ((Control)split).Height - 190);
		};
		((Form)this).FormClosing += (FormClosingEventHandler)delegate(object s, FormClosingEventArgs e)
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			if (_running)
			{
				((CancelEventArgs)(object)e).Cancel = true;
				MessageBox.Show((IWin32Window)(object)this, "Operazione in corso: usa «Annulla operazione» e attendi la fine del blocco corrente.", ((Control)this).Text);
			}
		};
		((Control)Prog.Step).Text = "Nessuna operazione in corso.";
		((Control)Prog.Time).Text = "";
	}

	internal void AddTarget(string path)
	{
		string path2 = path;
		if (!Targets.Any((string t) => string.Equals(t, path2, StringComparison.OrdinalIgnoreCase)))
		{
			string text = SecureDelete.BlockReason(path2);
			bool flag = false;
			try
			{
				flag = (File.GetAttributes(path2) & FileAttributes.ReparsePoint) != 0;
			}
			catch
			{
			}
			int num = _g.Rows.Add(new object[3]
			{
				path2,
				(!Directory.Exists(path2)) ? (flag ? "collegamento" : "file") : (flag ? "giunzione" : "cartella"),
				(text != "") ? ("BLOCCATO: " + text) : (flag ? "solo il collegamento verrà rimosso" : "da eliminare")
			});
			if (text != "")
			{
				((DataGridViewBand)_g.Rows[num]).DefaultCellStyle.ForeColor = Theme.Err;
			}
			UpdateDisk();
		}
	}

	private Task AddFiles()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		OpenFileDialog val = new OpenFileDialog
		{
			Multiselect = true,
			Title = "File da eliminare in modo sicuro",
			DereferenceLinks = false
		};
		try
		{
			if ((int)((CommonDialog)val).ShowDialog((IWin32Window)(object)this) == 1)
			{
				string[] fileNames = ((FileDialog)val).FileNames;
				foreach (string path in fileNames)
				{
					AddTarget(path);
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return Task.CompletedTask;
	}

	private Task AddFolder()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		FolderBrowserDialog val = new FolderBrowserDialog
		{
			Description = "Cartella da eliminare in modo sicuro (con sottocartelle)",
			ShowNewFolderButton = false
		};
		try
		{
			if ((int)((CommonDialog)val).ShowDialog((IWin32Window)(object)this) == 1)
			{
				AddTarget(val.SelectedPath);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return Task.CompletedTask;
	}

	internal void SetDisk(SecureDelete.DiskKind k)
	{
		Disk = k;
		((Control)_disk).Text = "Disco rilevato: " + SecureDelete.KindText(k) + ".  " + SecureDelete.Warning(k);
		((Control)_disk).ForeColor = ((k == SecureDelete.DiskKind.Hdd) ? Theme.TextDim : Theme.Warn);
	}

	private async void UpdateDisk()
	{
		string first = Targets.FirstOrDefault((string t) => SecureDelete.BlockReason(t) == "");
		if (first != null)
		{
			SecureDelete.DiskKind disk = await Task.Run(() => SecureDelete.Kind(first));
			if (!((Control)this).IsDisposed)
			{
				SetDisk(disk);
			}
		}
	}

	internal void Log(string text, Color? c = null)
	{
		string text2 = text;
		if (((Control)this).InvokeRequired)
		{
			((Control)this).BeginInvoke((Delegate)(Action)delegate
			{
				Log(text2, c);
			});
			return;
		}
		string text3 = $"{DateTime.Now:HH:mm:ss}  {text2}";
		_lines.Add((text3, ExportService.Level(c ?? Theme.Text)));
		_log.Items.Add((object)text3);
		_log.TopIndex = Math.Max(0, _log.Items.Count - 1);
		FileLog.Write("Eliminazione sicura: " + text2);
	}

	internal ExportData? Data()
	{
		if (_lines.Count != 0)
		{
			return new ExportData
			{
				Title = "Eliminazione sicura",
				Outcome = (Prog.Tracker.FinalText ?? ""),
				Summary = 
				{
					"Livello: " + SecureDelete.Describe(Level),
					"Disco: " + SecureDelete.KindText(Disk),
					SecureDelete.Warning(Disk)
				},
				Lines = _lines.ToList()
			};
		}
		return null;
	}

	private async Task Go()
	{
		if (_running)
		{
			return;
		}
		List<string> targets = Targets.ToList();
		if (targets.Count == 0)
		{
			MessageBox.Show((IWin32Window)(object)this, "Aggiungi almeno un file o una cartella.", ((Control)this).Text);
			return;
		}
		SecureDelete.Level level = Level;
		bool free = _free.Checked && level == SecureDelete.Level.Estremo;
		_running = true;
		((Control)_go).Enabled = false;
		_cts = new CancellationTokenSource();
		CancellationToken ct = _cts.Token;
		try
		{
			Prog.Begin("Preparazione: elenco dei file (collegamenti e giunzioni non seguiti)...");
			Prog.Report(-1);
			SecureDelete.Plan plan;
			try
			{
				plan = await Task.Run(() => SecureDelete.Build(targets, ct));
			}
			catch (OperationCanceledException)
			{
				Prog.Finish(ProgressOutcome.Cancelled, "Preparazione annullata");
				return;
			}
			SecureDelete.DiskKind diskKind = await Task.Run(() => SecureDelete.Kind(plan.Files.FirstOrDefault() ?? targets[0]));
			SetDisk(diskKind);
			foreach (string item in plan.Blocked)
			{
				Log("BLOCCATO: " + item, Theme.Err);
			}
			foreach (string item2 in plan.Skipped)
			{
				Log("Non leggibile, saltato: " + item2, Theme.Warn);
			}
			if (plan.Files.Count == 0 && plan.Links.Count == 0 && plan.Dirs.Count == 0)
			{
				Prog.Finish(ProgressOutcome.Error, "Niente da eliminare (percorsi bloccati o vuoti)");
				return;
			}
			string text = SecureDelete.Summary(plan, level, diskKind);
			Prog.Report(-1, "In attesa di conferma...");
			if ((int)MessageBox.Show((IWin32Window)(object)this, text + "\n\n" + SecureDelete.Warning(diskKind) + "\n\nI dati verranno sovrascritti ed eliminati: NON finiscono nel Cestino e non si possono ripristinare. Continuare?", "Eliminazione sicura - conferma 1 di 2", (MessageBoxButtons)4, (MessageBoxIcon)48, (MessageBoxDefaultButton)256) != 6)
			{
				Prog.Finish(ProgressOutcome.Cancelled, "Annullato dall'utente");
				Log("Annullato dall'utente (conferma 1).", Theme.Warn);
				return;
			}
			if (!((level != SecureDelete.Level.Estremo) ? ((int)MessageBox.Show((IWin32Window)(object)this, $"Conferma di nuovo: {plan.Files.Count:N0} file ({SpaceScanner.Human(plan.Bytes)}) verranno distrutti in modo irreversibile.", "Eliminazione sicura - conferma 2 di 2", (MessageBoxButtons)4, (MessageBoxIcon)48, (MessageBoxDefaultButton)256) == 6) : SecureDelete.TypedOk(AskTyped(text))))
			{
				Prog.Finish(ProgressOutcome.Cancelled, "Annullato dall'utente");
				Log("Annullato dall'utente (conferma 2).", Theme.Warn);
				return;
			}
			FileLog.Write("CONFERMATO: eliminazione sicura - " + text.Replace("\n", " · "));
			Log($"Avvio: {SecureDelete.Describe(level)} · {plan.Files.Count:N0} file · {SpaceScanner.Human(plan.Bytes)} · disco: {SecureDelete.KindText(diskKind)}", Theme.Accent);
			((Control)_cancel).Enabled = true;
			long work = SecureDelete.Work(plan, level);
			int last = Environment.TickCount;
			SecureDelete.Result res = await Task.Run(() => SecureDelete.Run(plan, level, ct, delegate(long done, string file)
			{
				if (Environment.TickCount - last >= 100)
				{
					last = Environment.TickCount;
					Prog.Report((int)(done * 100 / work), SecureDelete.Describe(level).Split(new char[1] { '-' })[0].Trim() + " · " + Path.GetFileName(file));
				}
			}, delegate(string m)
			{
				Log(m, Theme.Text);
			}));
			foreach (string item3 in res.Errors.Take(200))
			{
				Log("  " + item3, Theme.Warn);
			}
			if (free && !res.Cancelled && !ct.IsCancellationRequested)
			{
				string folder = Path.GetDirectoryName(Path.GetFullPath(targets[0].TrimEnd(new char[1] { '\\' }))) ?? targets[0];
				Log("Sovrascrittura dello spazio libero in " + folder + "...", Theme.Accent);
				try
				{
					SecureDelete.Result result = res;
					result.FreeSpaceWiped = await Task.Run(() => SecureDelete.WipeFreeSpace(folder, ct, delegate(long w, long t)
					{
						Prog.Report((int)((t > 0) ? (w * 100 / t) : (-1)), "Spazio libero · " + SpaceScanner.Human(w) + " di " + SpaceScanner.Human(t));
					}));
					Log("Spazio libero sovrascritto: " + SpaceScanner.Human(res.FreeSpaceWiped) + " (file temporaneo eliminato).", Theme.Ok);
				}
				catch (Exception ex2)
				{
					Log("Spazio libero non sovrascritto: " + ex2.Message, Theme.Warn);
				}
			}
			bool flag = res.Cancelled || ct.IsCancellationRequested;
			ProgressOutcome progressOutcome = (flag ? ProgressOutcome.Cancelled : ((res.Failed > 0 && res.Wiped == 0) ? ProgressOutcome.Error : ProgressOutcome.Completed));
			string text2 = $"{res.Wiped:N0} file eliminati in modo sicuro" + ((res.Failed > 0) ? $", {res.Failed} non riusciti" : "") + (flag ? " (annullato)" : "");
			Prog.Finish(progressOutcome, text2);
			Log(text2 + " · " + Prog.Tracker.FinalText, (progressOutcome == ProgressOutcome.Completed) ? Theme.Ok : Theme.Warn);
			FileOpLog.Note("Eliminazione sicura (" + level.ToString() + ")", string.Join("; ", targets.Take(5)), res.Wiped, plan.Bytes, res.Failed);
			_mainLog($"Eliminazione sicura ({level}): {text2}. {Prog.Tracker.FinalText}.", (progressOutcome == ProgressOutcome.Completed) ? Theme.Ok : Theme.Warn);
			foreach (DataGridViewRow item4 in (IEnumerable)_g.Rows)
			{
				string path = (string)item4.Cells[0].Value;
				item4.Cells[2].Value = ((File.Exists(path) || Directory.Exists(path)) ? "ancora presente (vedi registro)" : "eliminato");
			}
		}
		catch (Exception ex3)
		{
			Prog.Finish(ProgressOutcome.Error, "Errore: " + ex3.Message);
			Log("Errore: " + ex3.Message, Theme.Err);
		}
		finally
		{
			_running = false;
			((Control)_go).Enabled = true;
			((Control)_cancel).Enabled = false;
		}
	}

	private string? AskTyped(string summary)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Invalid comparison between Unknown and I4
		Form val = new Form
		{
			Text = "Eliminazione sicura - conferma 2 di 2",
			FormBorderStyle = (FormBorderStyle)3,
			StartPosition = (FormStartPosition)4,
			ClientSize = new Size(560, 250),
			MaximizeBox = false,
			MinimizeBox = false,
			BackColor = Theme.BgApp,
			ForeColor = Theme.Text,
			Font = ((Control)this).Font
		};
		try
		{
			Label val2 = new Label
			{
				Dock = (DockStyle)1,
				Height = 150,
				Padding = new Padding(12, 10, 12, 0),
				Text = summary + "\n\nLivello ESTREMO: per confermare digita ELIMINA (in maiuscolo)."
			};
			TextBox val3 = Theme.Input(200);
			((Control)val3).Location = new Point(12, 160);
			Button val4 = Theme.Button("Conferma", 110, 32);
			((Control)val4).Location = new Point(320, 200);
			val4.DialogResult = (DialogResult)1;
			Button val5 = Theme.Button("Annulla", 110, 32);
			((Control)val5).Location = new Point(436, 200);
			val5.DialogResult = (DialogResult)2;
			((Control)val).Controls.AddRange((Control[])(object)new Control[4]
			{
				(Control)val3,
				(Control)val4,
				(Control)val5,
				(Control)val2
			});
			val.AcceptButton = (IButtonControl)(object)val4;
			val.CancelButton = (IButtonControl)(object)val5;
			return ((int)val.ShowDialog((IWin32Window)(object)this) == 1) ? ((Control)val3).Text : null;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
