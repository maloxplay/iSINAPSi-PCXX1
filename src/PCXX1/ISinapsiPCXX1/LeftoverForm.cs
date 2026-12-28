using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class LeftoverForm : Form
{
	private readonly DataGridView _g = new DataGridView();

	private readonly List<Leftover> _items;

	public List<Leftover> Chosen { get; } = new List<Leftover>();


	internal static void StyleGrid(DataGridView g)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		//IL_00a1: Expected O, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected O, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected O, but got Unknown
		((Control)g).Dock = (DockStyle)5;
		g.AllowUserToAddRows = false;
		g.AllowUserToDeleteRows = false;
		g.AllowUserToResizeRows = false;
		g.RowHeadersVisible = false;
		g.SelectionMode = (DataGridViewSelectionMode)1;
		g.MultiSelect = false;
		g.BackgroundColor = Theme.BgApp;
		g.GridColor = Theme.BorderDim;
		g.BorderStyle = (BorderStyle)0;
		g.EnableHeadersVisualStyles = false;
		g.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
		{
			BackColor = Theme.BgPanel,
			ForeColor = Theme.Accent,
			SelectionBackColor = Theme.BgPanel,
			SelectionForeColor = Theme.Accent,
			Font = new Font("Segoe UI Semibold", 9.5f)
		};
		g.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)1;
		g.ColumnHeadersHeight = 30;
		g.DefaultCellStyle = new DataGridViewCellStyle
		{
			Font = new Font("Segoe UI", 9.5f),
			BackColor = Theme.BgInput,
			ForeColor = Theme.Text,
			SelectionBackColor = Theme.BgButtonDown,
			SelectionForeColor = Color.White
		};
		g.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
		{
			BackColor = Theme.BgPanel
		};
		g.RowTemplate.Height = 24;
	}

	public LeftoverForm(string appName, List<Leftover> items, bool forced = false)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected O, but got Unknown
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Expected O, but got Unknown
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Expected O, but got Unknown
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Expected O, but got Unknown
		_items = items;
		((Control)this).Text = (forced ? "Rimozione forzata di " : "Residui di ") + appName + " - controlla prima di eliminare";
		((Form)this).StartPosition = (FormStartPosition)4;
		((Form)this).Size = new Size(1100, 640);
		((Control)this).MinimumSize = new Size(800, 420);
		((Control)this).BackColor = Theme.BgApp;
		((Control)this).ForeColor = Theme.Text;
		((Control)this).Font = new Font("Segoe UI", 9.5f);
		StyleGrid(_g);
		_g.ReadOnly = false;
		_g.Columns.Add((DataGridViewColumn)new DataGridViewCheckBoxColumn
		{
			HeaderText = "",
			Width = 34
		});
		(string, int)[] array = new(string, int)[4]
		{
			("Valutazione", 160),
			("Tipo", 140),
			("Percorso", 470),
			("Motivo", 300)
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
		_g.Columns[4].AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		foreach (Leftover item in items)
		{
			int num = _g.Rows.Add(new object[5]
			{
				item.Safe,
				item.Safe ? "√ sicuro" : "▲ condiviso o incerto",
				item.TypeText,
				item.Path,
				item.Reason
			});
			((DataGridViewBand)_g.Rows[num]).Tag = item;
			if (!item.Safe)
			{
				((DataGridViewBand)_g.Rows[num]).DefaultCellStyle.ForeColor = Theme.Warn;
			}
		}
		FlowLayoutPanel val = new FlowLayoutPanel
		{
			Dock = (DockStyle)2,
			Height = 52,
			FlowDirection = (FlowDirection)2,
			Padding = new Padding(10, 9, 10, 0)
		};
		Button val2 = Theme.Button("Rimuovi selezionati", 170, 34, danger: true);
		((Control)val2).Click += delegate
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Invalid comparison between Unknown and I4
			_g.EndEdit();
			Chosen.Clear();
			bool flag = default(bool);
			foreach (DataGridViewRow item2 in (IEnumerable)_g.Rows)
			{
				DataGridViewRow val4 = item2;
				object value = val4.Cells[0].Value;
				int num2;
				if (value is bool)
				{
					flag = (bool)value;
					num2 = 1;
				}
				else
				{
					num2 = 0;
				}
				if (((uint)num2 & (flag ? 1u : 0u)) != 0)
				{
					Chosen.Add((Leftover)((DataGridViewBand)val4).Tag);
				}
			}
			int num3 = Chosen.Count((Leftover c) => !c.Safe);
			if (num3 <= 0 || (int)MessageBox.Show((IWin32Window)(object)this, $"Hai selezionato {num3} elementi «condivisi o incerti»: potrebbero servire ad altri programmi o a Windows.\n\n" + string.Join("\n", from c in Chosen.Where((Leftover c) => !c.Safe).Take(8)
				select "• " + c.Path + " - " + c.Reason) + ((num3 > 8) ? "\n• ..." : "") + "\n\nVengono comunque salvati (backup .reg, quarantena) e si possono ripristinare. Confermi di volerli rimuovere?", ((Control)this).Text, (MessageBoxButtons)4, (MessageBoxIcon)48, (MessageBoxDefaultButton)256) == 6)
			{
				((Form)this).DialogResult = (DialogResult)1;
				((Form)this).Close();
			}
		};
		Button val3 = Theme.Button("Annulla", 110);
		((Control)val3).Click += delegate
		{
			((Form)this).DialogResult = (DialogResult)2;
			((Form)this).Close();
		};
		((Control)val).Controls.Add((Control)(object)ExportService.Button((Form)(object)this, () => ExportService.FromGrid(_g, "Residui della disinstallazione", ""), "Residui"));
		((Control)val).Controls.AddRange((Control[])(object)new Control[3]
		{
			(Control)val2,
			(Control)val3,
			(Control)new Label
			{
				AutoSize = true,
				ForeColor = Theme.TextDim,
				Margin = new Padding(0, 9, 12, 0),
				Text = "√ sicuro = preselezionato. ▲ condiviso o incerto = mai preselezionato, motivo nella colonna Motivo. Backup .reg e quarantena prima di ogni rimozione."
			}
		});
		((Control)this).Controls.Add((Control)(object)_g);
		((Control)this).Controls.Add((Control)(object)val);
		((Form)this).CancelButton = (IButtonControl)(object)val3;
	}
}
