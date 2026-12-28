using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class HardwareForm : Form
{
	private readonly DataGridView _grid = new DataGridView();

	private readonly CheckBox _auto = new CheckBox
	{
		Text = "Aggiorna ogni 5 s",
		AutoSize = true,
		ForeColor = Theme.Text,
		Margin = new Padding(6, 8, 12, 0)
	};

	private readonly Label _status = SpaceUi.Lbl("");

	private readonly Timer _timer = new Timer
	{
		Interval = 5000
	};

	private readonly Action<string, Color> _log;

	private List<HardwareInfo.Sensor> _items = new List<HardwareInfo.Sensor>();

	private bool _busy;

	private readonly Image? _logo;

	private readonly ProgressPanel _prog;

	public HardwareForm(Action<string, Color> log, Image? logo = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected O, but got Unknown
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Expected O, but got Unknown
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Expected O, but got Unknown
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Expected O, but got Unknown
		ProgressPanel progressPanel = new ProgressPanel();
		((Control)progressPanel).Dock = (DockStyle)1;
		((Control)progressPanel).Height = 58;
		_prog = progressPanel;
		_log = log;
		_logo = logo;
		((Control)this).Text = "Stato hardware (sensori senza driver) - iSINAPSi PCXX1 Pro";
		((Form)this).Size = new Size(980, 640);
		((Control)this).MinimumSize = new Size(760, 420);
		((Form)this).StartPosition = (FormStartPosition)4;
		((Control)this).BackColor = Theme.BgApp;
		((Control)this).ForeColor = Theme.Text;
		((Control)this).Font = new Font("Segoe UI", 9.5f);
		SpaceUi.StyleGrid(_grid);
		_grid.ReadOnly = true;
		_grid.Columns.Add("st", "");
		_grid.Columns.Add("cat", "Categoria");
		_grid.Columns.Add("name", "Sensore");
		_grid.Columns.Add("val", "Valore");
		_grid.Columns.Add("note", "Nota");
		_grid.Columns[0].Width = 34;
		_grid.Columns[1].Width = 110;
		_grid.Columns[2].Width = 330;
		_grid.Columns[3].Width = 280;
		_grid.Columns[4].AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		FlowLayoutPanel val = new FlowLayoutPanel
		{
			Dock = (DockStyle)2,
			Height = 46,
			Padding = new Padding(8, 7, 8, 0),
			BackColor = Theme.BgPanel
		};
		((Control)val).Controls.Add((Control)(object)SpaceUi.Btn((Form)(object)this, "Aggiorna", 100, Refresh_));
		((Control)val).Controls.Add((Control)(object)_auto);
		((Control)val).Controls.Add((Control)(object)SpaceUi.Btn((Form)(object)this, "Esporta PDF", 120, ExportPdf));
		((Control)val).Controls.Add((Control)(object)SpaceUi.Btn((Form)(object)this, "Esporta CSV", 120, ExportCsv));
		((Control)val).Controls.Add((Control)(object)SpaceUi.Btn((Form)(object)this, "Esporta HTML", 120, ExportHtml));
		((Control)val).Controls.Add((Control)(object)SpaceUi.Btn((Form)(object)this, "Chiudi", 90, delegate
		{
			((Form)this).Close();
			return Task.CompletedTask;
		}));
		((Control)val).Controls.Add((Control)(object)_status);
		Label val2 = new Label
		{
			Dock = (DockStyle)1,
			Height = 28,
			ForeColor = Theme.TextDim,
			Padding = new Padding(8, 7, 0, 0),
			Text = "● ok   ▲ avviso   × critico   ○ non disponibile   ·  Solo WMI e API di Windows, nessun driver: ventole e tensioni non sono incluse."
		};
		((Control)this).Controls.Add((Control)(object)_grid);
		((Control)this).Controls.Add((Control)(object)val2);
		((Control)this).Controls.Add((Control)(object)_prog);
		((Control)this).Controls.Add((Control)(object)val);
		_auto.CheckedChanged += delegate
		{
			_timer.Enabled = _auto.Checked;
		};
		_timer.Tick += async delegate
		{
			await Refresh_();
		};
		((Form)this).Shown += async delegate
		{
			await Refresh_();
		};
		((Form)this).FormClosed += (FormClosedEventHandler)delegate
		{
			_timer.Stop();
			((Component)(object)_timer).Dispose();
		};
	}

	private async Task Refresh_()
	{
		if (_busy)
		{
			return;
		}
		_busy = true;
		((Control)_status).Text = "Lettura dei sensori...";
		_prog.Begin("Lettura dei sensori (WMI e API di Windows)...");
		_prog.Report(-1);
		try
		{
			List<HardwareInfo.Sensor> list = await Task.Run(() => HardwareInfo.Read());
			if (!((Control)this).IsDisposed)
			{
				SetItems(list);
				((Control)_status).Text = $"{list.Count} valori, letti alle {DateTime.Now:HH:mm:ss}";
				_prog.Finish(ProgressOutcome.Completed, $"Lettura dei sensori: {list.Count} valori");
			}
		}
		catch (Exception ex)
		{
			((Control)_status).Text = "Errore: " + ex.Message;
			if (!((Control)this).IsDisposed)
			{
				_prog.Finish(ProgressOutcome.Error, "Lettura dei sensori non riuscita");
			}
		}
		finally
		{
			_busy = false;
		}
	}

	internal void SetItems(List<HardwareInfo.Sensor> items)
	{
		_items = items;
		((Control)_grid).SuspendLayout();
		_grid.Rows.Clear();
		foreach (HardwareInfo.Sensor item in items)
		{
			int num = _grid.Rows.Add(new object[5]
			{
				HardwareInfo.Symbol(item.Level),
				item.Category,
				item.Name,
				item.Value,
				item.Note
			});
			Color color = item.Level switch
			{
				1 => Theme.Ok, 
				2 => Theme.Warn, 
				3 => Theme.Err, 
				-1 => Theme.TextDim, 
				_ => Theme.Text, 
			};
			_grid.Rows[num].Cells[0].Style.ForeColor = color;
			_grid.Rows[num].Cells[3].Style.ForeColor = ((item.Level >= 2) ? color : Theme.Text);
		}
		((Control)_grid).ResumeLayout();
	}

	private string NewFile(string ext)
	{
		return Path.Combine(AppPaths.ReportDir, string.Format("{0}_Hardware_{1}_{2:yyyyMMdd_HHmmss}.{3}", "PCXX1", InterventionLog.SafeFileName(Environment.MachineName), DateTime.Now, ext));
	}

	private Task ExportPdf()
	{
		string text = NewFile("pdf");
		PdfReport pdfReport = new PdfReport();
		pdfReport.Title = "Stato hardware (sensori senza driver)";
		pdfReport.PcName = ExportService.PcName();
		pdfReport.Logo = _logo;
		pdfReport.AddRange(HardwareInfo.Lines(_items));
		pdfReport.Save(text);
		GeneratedFiles.Register(text);
		_log("PDF stato hardware salvato: " + text, Theme.Ok);
		((Control)_status).Text = "PDF salvato: " + Path.GetFileName(text);
		ExportNotice.Show((IWin32Window?)(object)this, text, "PDF stato hardware salvato");
		return Task.CompletedTask;
	}

	internal ExportData Data()
	{
		ExportData exportData = new ExportData();
		exportData.Title = "Stato hardware (sensori senza driver)";
		exportData.Outcome = _prog.Tracker.FinalText ?? "";
		exportData.Columns = new string[5] { "Stato", "Categoria", "Sensore", "Valore", "Nota" };
		exportData.Rows = _items.Select(delegate(HardwareInfo.Sensor s)
		{
			string text = s.Level switch
			{
				1 => "ok", 
				2 => "avviso", 
				3 => "critico", 
				-1 => "n/d", 
				_ => "info", 
			};
			return new string[5] { text, s.Category, s.Name, s.Value, s.Note };
		}).ToList();
		return exportData;
	}

	private Task ExportHtml()
	{
		string text = NewFile("html");
		ExportService.Write(text, 2, Data(), ExportService.PcName(), _logo);
		GeneratedFiles.Register(text);
		_log("HTML stato hardware salvato: " + text, Theme.Ok);
		((Control)_status).Text = "HTML salvato: " + Path.GetFileName(text);
		ExportNotice.Show((IWin32Window?)(object)this, text, "HTML stato hardware salvato");
		return Task.CompletedTask;
	}

	private Task ExportCsv()
	{
		string text = NewFile("csv");
		CsvText.SaveCsv(text, CsvText.Csv(new string[5] { "Stato", "Categoria", "Sensore", "Valore", "Nota" }, ((IEnumerable<HardwareInfo.Sensor>)_items).Select((Func<HardwareInfo.Sensor, IEnumerable<string>>)delegate(HardwareInfo.Sensor s)
		{
			string text2 = s.Level switch
			{
				1 => "ok", 
				2 => "avviso", 
				3 => "critico", 
				-1 => "n/d", 
				_ => "info", 
			};
			return new string[5] { text2, s.Category, s.Name, s.Value, s.Note };
		})));
		GeneratedFiles.Register(text);
		_log("CSV stato hardware salvato: " + text, Theme.Ok);
		((Control)_status).Text = "CSV salvato: " + Path.GetFileName(text);
		ExportNotice.Show((IWin32Window?)(object)this, text, "CSV stato hardware salvato");
		return Task.CompletedTask;
	}
}
