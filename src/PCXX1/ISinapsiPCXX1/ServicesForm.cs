using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class ServicesForm : Form
{
	private readonly DataGridView _g = new DataGridView();

	private readonly List<ServiceInfo> _all;

	private readonly MainForm? _owner;

	private readonly TextBox _filter = new TextBox();

	private readonly CheckBox _onlyOther = (CheckBox)(object)new ThemedCheckBox();

	private readonly ComboBox _start = new ComboBox();

	public ServicesForm(List<ServiceInfo> items, MainForm? owner)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Expected O, but got Unknown
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Expected O, but got Unknown
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Expected O, but got Unknown
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Expected O, but got Unknown
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		_all = items;
		_owner = owner;
		((Control)this).Text = "Servizi - i servizi essenziali di Windows sono protetti";
		((Form)this).StartPosition = (FormStartPosition)4;
		((Form)this).Size = new Size(1150, 680);
		((Control)this).MinimumSize = new Size(860, 440);
		((Control)this).BackColor = Theme.BgApp;
		((Control)this).ForeColor = Theme.Text;
		((Control)this).Font = new Font("Segoe UI", 9.5f);
		LeftoverForm.StyleGrid(_g);
		_g.ReadOnly = true;
		(string, int)[] array = new(string, int)[5]
		{
			("Nome visualizzato", 330),
			("Nome", 180),
			("Stato", 120),
			("Tipo di avvio", 170),
			("Note", 200)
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
		FlowLayoutPanel val = new FlowLayoutPanel
		{
			Dock = (DockStyle)1,
			Height = 44,
			Padding = new Padding(10, 9, 10, 0)
		};
		((Control)_filter).Width = 260;
		((Control)_filter).BackColor = Theme.BgInput;
		((Control)_filter).ForeColor = Theme.Text;
		((TextBoxBase)_filter).BorderStyle = (BorderStyle)1;
		((Control)_filter).TextChanged += delegate
		{
			Fill();
		};
		((Control)_onlyOther).Text = "Solo servizi non di Windows";
		((Control)_onlyOther).AutoSize = true;
		((Control)_onlyOther).Margin = new Padding(14, 4, 0, 0);
		_onlyOther.CheckedChanged += delegate
		{
			Fill();
		};
		((Control)val).Controls.AddRange((Control[])(object)new Control[3]
		{
			(Control)new Label
			{
				Text = "Cerca:",
				AutoSize = true,
				Margin = new Padding(0, 4, 6, 0)
			},
			(Control)_filter,
			(Control)_onlyOther
		});
		FlowLayoutPanel val2 = new FlowLayoutPanel
		{
			Dock = (DockStyle)2,
			Height = 52,
			Padding = new Padding(10, 9, 10, 0)
		};
		Button val3 = Theme.Button("Avvia", 90);
		((Control)val3).Click += async delegate
		{
			await Act("start");
		};
		Button val4 = Theme.Button("Arresta", 90, 34, danger: true);
		((Control)val4).Click += async delegate
		{
			await Act("stop");
		};
		_start.DropDownStyle = (ComboBoxStyle)2;
		((Control)_start).Width = 190;
		((Control)_start).Margin = new Padding(18, 6, 4, 0);
		_start.Items.AddRange(new object[4] { "Automatico", "Automatico (ritardato)", "Manuale", "Disabilitato" });
		((ListControl)_start).SelectedIndex = 2;
		Button val5 = Theme.Button("Imposta tipo di avvio", 170);
		((Control)val5).Click += async delegate
		{
			await Act(ServiceManager.StartValues[((ListControl)_start).SelectedIndex]);
		};
		Button val6 = Theme.Button("Chiudi", 100);
		((Control)val6).Click += delegate
		{
			((Form)this).Close();
		};
		((Control)val2).Controls.Add((Control)(object)ExportService.Button((Form)(object)this, () => ExportService.FromGrid(_g, "Servizi di Windows", ""), "Servizi"));
		((Control)val2).Controls.AddRange((Control[])(object)new Control[5]
		{
			(Control)val3,
			(Control)val4,
			(Control)_start,
			(Control)val5,
			(Control)val6
		});
		((Control)this).Controls.Add((Control)(object)_g);
		((Control)this).Controls.Add((Control)(object)val);
		((Control)this).Controls.Add((Control)(object)val2);
		((Form)this).CancelButton = (IButtonControl)(object)val6;
		Fill();
		((Form)this).Shown += delegate
		{
			_g.ClearSelection();
		};
	}

	private void Fill()
	{
		string text = ((Control)_filter).Text.Trim();
		_g.Rows.Clear();
		foreach (ServiceInfo item in _all)
		{
			if ((!_onlyOther.Checked || !item.Windows) && (!(text != "") || item.Display.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0 || item.Name.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0))
			{
				int num = _g.Rows.Add(new object[5]
				{
					item.Display,
					item.Name,
					item.StatusText,
					item.StartText,
					item.Critical ? "protetto (essenziale)" : (item.Windows ? "Windows" : "")
				});
				((DataGridViewBand)_g.Rows[num]).Tag = item;
				if (item.Critical)
				{
					((DataGridViewBand)_g.Rows[num]).DefaultCellStyle.ForeColor = Theme.TextDim;
				}
				else if (item.Status == "Running")
				{
					_g.Rows[num].Cells[2].Style.ForeColor = Theme.Ok;
				}
			}
		}
		_g.ClearSelection();
	}

	private async Task Act(string action)
	{
		if (_owner == null)
		{
			return;
		}
		DataGridViewRow currentRow = _g.CurrentRow;
		if (!(((currentRow != null) ? ((DataGridViewBand)currentRow).Tag : null) is ServiceInfo s))
		{
			return;
		}
		((Control)this).Enabled = false;
		((Control)this).UseWaitCursor = true;
		try
		{
			if (await _owner.ServiceAction(s, action, _all))
			{
				List<ServiceInfo> collection = await Task.Run(() => ServiceManager.List());
				_all.Clear();
				_all.AddRange(collection);
				Fill();
			}
		}
		finally
		{
			((Control)this).Enabled = true;
			((Control)this).UseWaitCursor = false;
		}
	}
}
