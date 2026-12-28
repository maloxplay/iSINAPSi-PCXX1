using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class FixedTasksForm : Form
{
	private readonly MainForm _owner;

	private readonly DataGridView _g = new DataGridView();

	private readonly Label _status = new Label
	{
		AutoSize = true,
		ForeColor = Theme.TextDim,
		Margin = new Padding(0, 9, 12, 0)
	};

	public FixedTasksForm(MainForm owner, List<FixedTask> list)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected O, but got Unknown
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Expected O, but got Unknown
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected O, but got Unknown
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Expected O, but got Unknown
		_owner = owner;
		((Control)this).Text = "Attività schedulate - \\iSINAPSi\\PCXX1\\ - iSINAPSi PCXX1 Pro";
		((Form)this).StartPosition = (FormStartPosition)4;
		((Form)this).Size = new Size(1180, 560);
		((Control)this).MinimumSize = new Size(900, 380);
		((Control)this).BackColor = Theme.BgApp;
		((Control)this).ForeColor = Theme.Text;
		((Control)this).Font = new Font("Segoe UI", 9.5f);
		LeftoverForm.StyleGrid(_g);
		_g.MultiSelect = false;
		(string, int)[] array = new(string, int)[7]
		{
			("Nome", 170),
			("Pianificazione", 230),
			("Stato", 90),
			("Ultima esecuzione", 125),
			("Esito", 150),
			("Prossima", 125),
			("Eseguibile", 260)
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
		_g.Columns[6].AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		_g.CellDoubleClick += (DataGridViewCellEventHandler)async delegate(object s, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				await DoEdit();
			}
		};
		FlowLayoutPanel val = new FlowLayoutPanel
		{
			Dock = (DockStyle)2,
			Height = 52,
			FlowDirection = (FlowDirection)0,
			Padding = new Padding(10, 9, 10, 0)
		};
		((Control)val).Controls.AddRange((Control[])(object)new Control[9]
		{
			(Control)B("Nuova...", 90, async delegate
			{
				if (await _owner.EditFixedTask(null))
				{
					await Reload();
				}
			}),
			(Control)B("Modifica...", 100, DoEdit),
			(Control)B("Attiva/Disattiva", 130, async delegate
			{
				FixedTask t4 = Sel();
				if (t4 != null)
				{
					await Task.Run(delegate
					{
						TaskSchedulerCom.SetEnabled(t4.Name, !t4.Enabled);
					});
					ScheduleManager.Note(t4.Enabled ? "disattivata" : "attivata", t4.Name, "");
					await Reload();
				}
			}),
			(Control)B("Esegui ora", 100, async delegate
			{
				FixedTask t3 = Sel();
				if (t3 != null)
				{
					if (t3.ExeMissing)
					{
						MessageBox.Show((IWin32Window)(object)this, "Eseguibile mancante: " + t3.Job.Exe, ((Control)this).Text);
					}
					else
					{
						await Task.Run(delegate
						{
							TaskSchedulerCom.RunNow(t3.Name);
						});
						ScheduleManager.Note("eseguita a mano", t3.Name, "");
						await Task.Delay(800);
						await Reload();
					}
				}
			}),
			(Control)B("Rimuovi", 90, async delegate
			{
				FixedTask t2 = Sel();
				if (t2 != null && (int)MessageBox.Show((IWin32Window)(object)this, "Rimuovere l'attività «" + t2.Name + "»?", ((Control)this).Text, (MessageBoxButtons)4, (MessageBoxIcon)32, (MessageBoxDefaultButton)256) == 6)
				{
					await Task.Run(delegate
					{
						ScheduleManager.Remove(t2.Name);
					});
					await Task.Run(() => ScheduleManager.CleanupStableDir());
					await Reload();
				}
			}, danger: true),
			(Control)B("Ripulisci orfane", 130, async delegate
			{
				MessageBox.Show((IWin32Window)(object)this, string.Join("\n", await Task.Run(() => ScheduleManager.RemoveOrphans())), ((Control)this).Text);
				await Reload();
			}),
			(Control)B("Rimuovi tutto", 120, async delegate
			{
				if ((int)MessageBox.Show((IWin32Window)(object)this, "Rimuovere tutte le attività di PCXX1? La cartella " + ScheduleManager.StableDir + " viene eliminata se non serve più.", ((Control)this).Text, (MessageBoxButtons)4, (MessageBoxIcon)48, (MessageBoxDefaultButton)256) == 6)
				{
					MessageBox.Show((IWin32Window)(object)this, string.Join("\n", await Task.Run(() => ScheduleManager.RemoveAll())), ((Control)this).Text);
					await Reload();
				}
			}, danger: true),
			(Control)B("Aggiorna", 90, Reload),
			(Control)_status
		});
		((Control)val).Controls.Add((Control)(object)ExportService.Button((Form)(object)this, () => ExportService.FromGrid(_g, "Attività pianificate", ""), "AttivitaPianificate"));
		((Control)this).Controls.Add((Control)(object)_g);
		((Control)this).Controls.Add((Control)(object)val);
		Fill(list);
		Button B(string t, int w, Func<Task> a, bool danger = false)
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			Func<Task> a2 = a;
			Button obj = Theme.Button(t, w, 34, danger);
			((Control)obj).Margin = new Padding(0, 0, 6, 0);
			((Control)obj).Click += async delegate
			{
				((Control)this).Enabled = false;
				try
				{
					await a2();
				}
				catch (Exception ex)
				{
					MessageBox.Show((IWin32Window)(object)this, ex.Message, ((Control)this).Text, (MessageBoxButtons)0, (MessageBoxIcon)48);
				}
				finally
				{
					((Control)this).Enabled = true;
				}
			};
			return obj;
		}
	}

	private FixedTask? Sel()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		DataGridViewRow currentRow = _g.CurrentRow;
		if (((currentRow != null) ? ((DataGridViewBand)currentRow).Tag : null) is FixedTask fixedTask)
		{
			if (!fixedTask.Managed)
			{
				MessageBox.Show((IWin32Window)(object)this, "«" + fixedTask.Name + "» non porta il marcatore di PCXX1: si gestisce dall'Utilità di pianificazione di Windows.", ((Control)this).Text);
				return null;
			}
			return fixedTask;
		}
		return null;
	}

	private async Task DoEdit()
	{
		FixedTask fixedTask = Sel();
		if (fixedTask != null && await _owner.EditFixedTask(fixedTask.Job))
		{
			await Reload();
		}
	}

	private async Task Reload()
	{
		Fill(await Task.Run(() => TaskSchedulerCom.List()));
	}

	private void Fill(List<FixedTask> list)
	{
		_g.Rows.Clear();
		foreach (FixedTask item in list)
		{
			string text = (item.ExeMissing ? ("▲ eseguibile mancante: " + item.Job.Exe) : item.Job.Exe);
			int num = _g.Rows.Add(new object[7]
			{
				item.Name,
				item.TriggerText,
				(item.Enabled ? "√ " : "○ ") + item.StateText,
				D(item.LastRun),
				item.ResultText,
				D(item.NextRun),
				text
			});
			((DataGridViewBand)_g.Rows[num]).Tag = item;
			if (item.ExeMissing)
			{
				((DataGridViewBand)_g.Rows[num]).DefaultCellStyle.ForeColor = Theme.Warn;
			}
			else if (!item.Managed)
			{
				((DataGridViewBand)_g.Rows[num]).DefaultCellStyle.ForeColor = Theme.TextDim;
			}
		}
		((Control)_status).Text = $"{list.Count((FixedTask t) => t.Managed)} attività di PCXX1" + (list.Any((FixedTask t) => t.ExeMissing) ? $", {list.Count((FixedTask t) => t.ExeMissing)} orfane" : "") + (list.Any((FixedTask t) => !t.Managed) ? $", {list.Count((FixedTask t) => !t.Managed)} non di PCXX1" : "");
		static string D(DateTime d)
		{
			if (d.Year >= 2000)
			{
				return d.ToString("dd/MM/yyyy HH:mm");
			}
			return "-";
		}
	}
}
