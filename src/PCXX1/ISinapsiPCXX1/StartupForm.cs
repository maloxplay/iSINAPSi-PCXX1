using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class StartupForm : Form
{
	private readonly DataGridView _g = new DataGridView();

	public List<(StartupEntry e, bool enable)> Changes { get; } = new List<(StartupEntry, bool)>();


	public StartupForm(List<StartupEntry> items)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected O, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected O, but got Unknown
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Expected O, but got Unknown
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Expected O, but got Unknown
		((Control)this).Text = "Programmi all'avvio - spunta = attivo";
		((Form)this).StartPosition = (FormStartPosition)4;
		((Form)this).Size = new Size(1150, 640);
		((Control)this).MinimumSize = new Size(820, 420);
		((Control)this).BackColor = Theme.BgApp;
		((Control)this).ForeColor = Theme.Text;
		((Control)this).Font = new Font("Segoe UI", 9.5f);
		LeftoverForm.StyleGrid(_g);
		_g.ReadOnly = false;
		_g.Columns.Add((DataGridViewColumn)new DataGridViewCheckBoxColumn
		{
			HeaderText = "Attivo",
			Width = 56
		});
		(string, int)[] array = new(string, int)[4]
		{
			("Nome", 220),
			("Posizione", 300),
			("Comando", 420),
			("Note", 140)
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
		_g.Columns[3].AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		foreach (StartupEntry item in (from x in items
			orderby x.Type, x.IsMicrosoftTask
			select x).ThenBy<StartupEntry, string>((StartupEntry x) => x.Name, StringComparer.CurrentCultureIgnoreCase))
		{
			int num = _g.Rows.Add(new object[5] { item.Enabled, item.Name, item.Location, item.Command, item.Note });
			((DataGridViewBand)_g.Rows[num]).Tag = item;
			if (!item.Enabled)
			{
				((DataGridViewBand)_g.Rows[num]).DefaultCellStyle.ForeColor = Theme.TextDim;
			}
			if (item.IsMicrosoftTask)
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
		Button val2 = Theme.Button("Applica le modifiche", 170);
		((Control)val2).Click += delegate
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Invalid comparison between Unknown and I4
			_g.EndEdit();
			Changes.Clear();
			bool flag = default(bool);
			foreach (DataGridViewRow item2 in (IEnumerable)_g.Rows)
			{
				StartupEntry startupEntry = (StartupEntry)((DataGridViewBand)item2).Tag;
				object value = item2.Cells[0].Value;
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
				bool flag2 = (byte)((uint)num2 & (flag ? 1u : 0u)) != 0;
				if (flag2 != startupEntry.Enabled)
				{
					Changes.Add((startupEntry, flag2));
				}
			}
			int num3 = Changes.Count<(StartupEntry, bool)>(((StartupEntry e, bool enable) c) => !c.Item2 && c.Item1.IsMicrosoftTask);
			if (num3 <= 0 || (int)MessageBox.Show((IWin32Window)(object)this, $"Stai disattivando {num3} attività di Windows (arancione): possono servire al sistema. Continuare?", ((Control)this).Text, (MessageBoxButtons)4, (MessageBoxIcon)48, (MessageBoxDefaultButton)256) == 6)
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
		((Control)val).Controls.Add((Control)(object)ExportService.Button((Form)(object)this, () => ExportService.FromGrid(_g, "Programmi all'avvio", ""), "Avvio"));
		((Control)val).Controls.AddRange((Control[])(object)new Control[3]
		{
			(Control)val2,
			(Control)val3,
			(Control)new Label
			{
				AutoSize = true,
				ForeColor = Theme.TextDim,
				Margin = new Padding(0, 9, 12, 0),
				Text = "Togli la spunta per disattivare. Arancione = attività di Windows. Nulla viene cancellato: si può sempre riattivare."
			}
		});
		((Control)this).Controls.Add((Control)(object)_g);
		((Control)this).Controls.Add((Control)(object)val);
		((Form)this).CancelButton = (IButtonControl)(object)val3;
		((Form)this).Shown += delegate
		{
			_g.ClearSelection();
		};
	}
}
