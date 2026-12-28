using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class ScanResultsForm : Form
{
	private readonly DataGridView _grid = new DataGridView();

	public ScanResultsForm(MainForm owner, List<ScanHost> hosts, string range)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Expected O, but got Unknown
		//IL_01af: Expected O, but got Unknown
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Expected O, but got Unknown
		//IL_0225: Expected O, but got Unknown
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Expected O, but got Unknown
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Expected O, but got Unknown
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Expected O, but got Unknown
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Expected O, but got Unknown
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Expected O, but got Unknown
		string range2 = range;
		MainForm owner2 = owner;
		List<ScanHost> hosts2 = hosts;
		ScanResultsForm scanResultsForm = this;
		((Control)this).Text = $"Scanner di rete - {range2} - {hosts2.Count} dispositivi";
		((Form)this).Icon = ((Form)owner2).Icon;
		((Form)this).StartPosition = (FormStartPosition)4;
		((Form)this).Size = new Size(1080, 620);
		((Control)this).MinimumSize = new Size(760, 400);
		((Control)this).BackColor = Theme.BgApp;
		((Control)this).ForeColor = Theme.Text;
		((Control)this).Font = new Font("Segoe UI", 9.5f);
		((Control)_grid).Dock = (DockStyle)5;
		_grid.ReadOnly = true;
		_grid.AllowUserToAddRows = false;
		_grid.AllowUserToDeleteRows = false;
		_grid.AllowUserToResizeRows = false;
		_grid.RowHeadersVisible = false;
		_grid.SelectionMode = (DataGridViewSelectionMode)1;
		_grid.MultiSelect = true;
		_grid.BackgroundColor = Theme.BgApp;
		_grid.GridColor = Theme.BorderDim;
		_grid.BorderStyle = (BorderStyle)0;
		_grid.EnableHeadersVisualStyles = false;
		_grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
		{
			BackColor = Theme.BgPanel,
			ForeColor = Theme.Cyan,
			SelectionBackColor = Theme.BgPanel,
			SelectionForeColor = Theme.Cyan,
			Font = new Font("Segoe UI Semibold", 9.5f)
		};
		_grid.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)1;
		_grid.ColumnHeadersHeight = 30;
		_grid.ColumnHeadersBorderStyle = (DataGridViewHeaderBorderStyle)1;
		_grid.DefaultCellStyle = new DataGridViewCellStyle
		{
			BackColor = Theme.BgInput,
			ForeColor = Theme.Text,
			SelectionBackColor = Theme.BgButtonDown,
			SelectionForeColor = Color.White,
			Font = new Font("Consolas", 9.5f)
		};
		_grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
		{
			BackColor = Theme.BgPanel
		};
		_grid.RowTemplate.Height = 24;
		int[] array = new int[7] { 120, 150, 250, 220, 80, 100, 140 };
		for (int i = 0; i < NetScanner.Columns.Length; i++)
		{
			_grid.Columns.Add((DataGridViewColumn)new DataGridViewTextBoxColumn
			{
				HeaderText = NetScanner.Columns[i],
				Width = array[i],
				SortMode = (DataGridViewColumnSortMode)1,
				Tag = i
			});
		}
		_grid.Columns[6].AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		foreach (ScanHost item in hosts2)
		{
			DataGridViewRowCollection rows = _grid.Rows;
			object[] array2 = NetScanner.Row(item);
			int num = rows.Add(array2);
			((DataGridViewBand)_grid.Rows[num]).Tag = item;
			if (item.Note.StartsWith("Questo PC"))
			{
				((DataGridViewBand)_grid.Rows[num]).DefaultCellStyle.ForeColor = Theme.Green;
			}
			else if (item.Note.Contains("Gateway") || item.Note.Contains("gateway"))
			{
				((DataGridViewBand)_grid.Rows[num]).DefaultCellStyle.ForeColor = Theme.Cyan;
			}
		}
		_grid.SortCompare += (DataGridViewSortCompareEventHandler)delegate(object s, DataGridViewSortCompareEventArgs e)
		{
			ScanHost scanHost = (ScanHost)((DataGridViewBand)scanResultsForm._grid.Rows[e.RowIndex1]).Tag;
			ScanHost scanHost2 = (ScanHost)((DataGridViewBand)scanResultsForm._grid.Rows[e.RowIndex2]).Tag;
			if (((DataGridViewBand)e.Column).Index == 0)
			{
				e.SortResult = scanHost.Ip.CompareTo(scanHost2.Ip);
			}
			else if (((DataGridViewBand)e.Column).Index == 4)
			{
				e.SortResult = scanHost.Rtt.GetValueOrDefault(long.MaxValue).CompareTo(scanHost2.Rtt.GetValueOrDefault(long.MaxValue));
			}
			else
			{
				e.SortResult = string.Compare(e.CellValue1 as string, e.CellValue2 as string, StringComparison.CurrentCultureIgnoreCase);
			}
			if (e.SortResult == 0)
			{
				e.SortResult = scanHost.Ip.CompareTo(scanHost2.Ip);
			}
			((HandledEventArgs)(object)e).Handled = true;
		};
		FlowLayoutPanel val = new FlowLayoutPanel
		{
			Dock = (DockStyle)2,
			Height = 52,
			FlowDirection = (FlowDirection)2,
			Padding = new Padding(10, 9, 10, 0),
			BackColor = Theme.BgApp
		};
		Button val2 = Theme.Button("Chiudi", 110);
		((Control)val2).Click += delegate
		{
			((Form)scanResultsForm).Close();
		};
		((Control)val2).Margin = new Padding(8, 0, 0, 0);
		Button val3 = ExportService.Button((Form)(object)this, () => ExportService.FromGrid(scanResultsForm._grid, "Scanner IP/MAC - " + range2, ""), "ScannerRete");
		((Control)val3).Margin = new Padding(8, 0, 0, 0);
		Button val4 = Theme.Button("Salva PDF", 130);
		((Control)val4).Click += delegate
		{
			owner2.ExportScan((IWin32Window)(object)scanResultsForm, scanResultsForm.Current(hosts2), range2, pdf: true);
		};
		((Control)val4).Margin = new Padding(8, 0, 0, 0);
		Button val5 = Theme.Button("Esporta CSV", 130);
		((Control)val5).Click += delegate
		{
			owner2.ExportScan((IWin32Window)(object)scanResultsForm, scanResultsForm.Current(hosts2), range2, pdf: false);
		};
		((Control)val5).Margin = new Padding(8, 0, 0, 0);
		Label val6 = new Label
		{
			AutoSize = true,
			ForeColor = Theme.TextDim,
			Margin = new Padding(0, 9, 12, 0),
			Text = "Verde = questo PC   Ciano = gateway   Clic sulle intestazioni per ordinare"
		};
		((Control)val).Controls.AddRange((Control[])(object)new Control[5]
		{
			(Control)val2,
			(Control)val4,
			(Control)val5,
			(Control)val3,
			(Control)val6
		});
		((Control)this).Controls.Add((Control)(object)_grid);
		((Control)this).Controls.Add((Control)(object)val);
		((Form)this).CancelButton = (IButtonControl)(object)val2;
		((Form)this).Shown += delegate
		{
			scanResultsForm._grid.ClearSelection();
		};
	}

	private List<ScanHost> Current(List<ScanHost> all)
	{
		return (from DataGridViewRow r in (IEnumerable)_grid.Rows
			select (ScanHost)((DataGridViewBand)r).Tag).ToList();
	}
}
