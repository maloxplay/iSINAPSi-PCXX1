using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ISinapsiPCXX1.Automation;

namespace ISinapsiPCXX1;

internal sealed class ScheduleEditForm : Form
{
	private readonly TextBox _name = Theme.Input(300);

	private readonly TextBox _profile = Theme.Input(240);

	private readonly TextBox _extra = Theme.Input(300);

	private readonly TextBox _client = Theme.Input(300);

	private readonly TextBox _user = Theme.Input(300);

	private readonly TextBox _pwd = Theme.Input(300);

	private readonly ComboBox _action = new ComboBox
	{
		DropDownStyle = (ComboBoxStyle)2,
		Width = 300
	};

	private readonly ComboBox _trigger = new ComboBox
	{
		DropDownStyle = (ComboBoxStyle)2,
		Width = 300
	};

	private readonly DateTimePicker _date = new DateTimePicker
	{
		Format = (DateTimePickerFormat)2,
		Width = 140
	};

	private readonly DateTimePicker _time = new DateTimePicker
	{
		Format = (DateTimePickerFormat)8,
		CustomFormat = "HH:mm",
		ShowUpDown = true,
		Width = 90
	};

	private readonly NumericUpDown _dom = new NumericUpDown
	{
		Minimum = 1m,
		Maximum = 31m,
		Width = 60
	};

	private readonly NumericUpDown _delay = new NumericUpDown
	{
		Minimum = 0m,
		Maximum = 120m,
		Width = 60
	};

	private readonly CheckBox[] _days = Enumerable.Range(0, 7).Select(delegate(int i)
	{
		ThemedCheckBox themedCheckBox2 = new ThemedCheckBox();
		((Control)themedCheckBox2).Text = (new string[7] { "lun", "mar", "mer", "gio", "ven", "sab", "dom" })[i];
		((Control)themedCheckBox2).AutoSize = true;
		((Control)themedCheckBox2).ForeColor = Theme.Text;
		return (CheckBox)(object)themedCheckBox2;
	}).ToArray();

	private readonly RadioButton _sys = new RadioButton
	{
		Text = "SYSTEM (consigliato)",
		AutoSize = true,
		Checked = true,
		ForeColor = Theme.Text
	};

	private readonly RadioButton _acc = new RadioButton
	{
		Text = "Account scelto (esegui anche se l'utente non è connesso)",
		AutoSize = true,
		ForeColor = Theme.Text
	};

	private readonly CheckBox _enabled;

	private readonly bool _isNew;

	public Pianificazione.Job? Result { get; private set; }

	public string? Password { get; private set; }

	public ScheduleEditForm(Pianificazione.Job? j, string client)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected O, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected O, but got Unknown
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected O, but got Unknown
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected O, but got Unknown
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Expected O, but got Unknown
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Expected O, but got Unknown
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Expected O, but got Unknown
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0942: Unknown result type (might be due to invalid IL or missing references)
		//IL_0947: Unknown result type (might be due to invalid IL or missing references)
		//IL_094e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0956: Unknown result type (might be due to invalid IL or missing references)
		//IL_095d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0964: Unknown result type (might be due to invalid IL or missing references)
		//IL_096f: Expected O, but got Unknown
		ThemedCheckBox themedCheckBox = new ThemedCheckBox();
		((Control)themedCheckBox).Text = "Attiva";
		((Control)themedCheckBox).AutoSize = true;
		((CheckBox)themedCheckBox).Checked = true;
		((Control)themedCheckBox).ForeColor = Theme.Text;
		_enabled = (CheckBox)(object)themedCheckBox;
		Pianificazione.Job k = j;
		ScheduleEditForm scheduleEditForm = this;
		_isNew = k == null;
		if (k == null)
		{
			k = new Pianificazione.Job
			{
				Client = client
			};
		}
		((Control)this).Text = (_isNew ? "Nuova attività schedulata" : ("Modifica attività «" + k.Name + "»")) + " - iSINAPSi PCXX1 Pro";
		((Form)this).FormBorderStyle = (FormBorderStyle)3;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Form)this).StartPosition = (FormStartPosition)4;
		((Control)this).BackColor = Theme.BgApp;
		((Control)this).ForeColor = Theme.Text;
		((Control)this).Font = new Font("Segoe UI", 9.5f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)2;
		((Form)this).ClientSize = new Size(560, 640);
		FlowLayoutPanel val = new FlowLayoutPanel
		{
			Dock = (DockStyle)5,
			FlowDirection = (FlowDirection)1,
			WrapContents = false,
			AutoScroll = true,
			Padding = new Padding(20, 10, 20, 10)
		};
		((Control)val).Controls.Add((Control)(object)L("Nome (cartella \\iSINAPSi\\PCXX1\\)", Theme.Accent));
		((Control)val).Controls.Add((Control)(object)_name);
		((Control)_name).Text = k.Name;
		((TextBoxBase)_name).ReadOnly = !_isNew;
		((Control)val).Controls.Add((Control)(object)L("Azione", Theme.Accent));
		(string, string)[] actionList = Pianificazione.ActionList;
		for (int l = 0; l < actionList.Length; l++)
		{
			(string, string) tuple = actionList[l];
			_action.Items.Add((object)tuple.Item2);
		}
		((ListControl)_action).SelectedIndex = Math.Max(0, Array.FindIndex(Pianificazione.ActionList, ((string id, string label) a) => a.id == k.Action));
		((Control)val).Controls.Add((Control)(object)_action);
		Button browse = Theme.Button("Sfoglia...", 90, 28);
		((Control)browse).Margin = new Padding(6, 0, 0, 0);
		((Control)browse).Click += delegate
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Invalid comparison between Unknown and I4
			OpenFileDialog val6 = new OpenFileDialog
			{
				Filter = "Profilo PCXX1 (*.json)|*.json"
			};
			try
			{
				if ((int)((CommonDialog)val6).ShowDialog((IWin32Window)(object)scheduleEditForm) == 1)
				{
					((Control)scheduleEditForm._profile).Text = ((FileDialog)val6).FileName;
				}
			}
			finally
			{
				((IDisposable)val6)?.Dispose();
			}
		};
		((Control)val).Controls.Add((Control)(object)L("Profilo: ricetta (" + string.Join(", ", Profile.Recipes) + ") o file .json, copiato in " + ScheduleManager.StableDir + "\\profili"));
		((Control)val).Controls.Add((Control)(object)Row((Control[])(object)new Control[2]
		{
			(Control)_profile,
			(Control)browse
		}));
		((Control)_profile).Text = k.Profile;
		((Control)val).Controls.Add((Control)(object)L("Cliente (report)"));
		((Control)val).Controls.Add((Control)(object)_client);
		((Control)_client).Text = k.Client;
		((Control)val).Controls.Add((Control)(object)L("Parametri aggiuntivi (facoltativi): " + string.Join(" ", Pianificazione.AllowedExtraOptions)));
		((Control)val).Controls.Add((Control)(object)_extra);
		((Control)_extra).Text = k.Extra;
		((Control)val).Controls.Add((Control)(object)L("Quando", Theme.Accent));
		string[] array = new string[6] { "Ogni giorno", "Ogni settimana", "Ogni mese", "Una volta", "All'avvio del PC", "All'accesso di un utente" };
		foreach (string text in array)
		{
			_trigger.Items.Add((object)text);
		}
		((ListControl)_trigger).SelectedIndex = (int)k.Trigger;
		((Control)val).Controls.Add((Control)(object)_trigger);
		_date.Value = ((k.Start.Date < DateTimePicker.MinimumDateTime) ? DateTime.Today : k.Start.Date);
		_time.Value = DateTime.Today.Add(k.Start.TimeOfDay);
		((Control)val).Controls.Add((Control)(object)Row((Control[])(object)new Control[4]
		{
			(Control)L("Dal"),
			(Control)_date,
			(Control)L("  alle"),
			(Control)_time
		}));
		Control[] days = (Control[])(object)_days;
		FlowLayoutPanel dayRow = Row(days);
		for (int m = 0; m < 7; m++)
		{
			_days[m].Checked = k.Days.Contains((DayOfWeek)((m + 1) % 7));
		}
		((Control)val).Controls.Add((Control)(object)dayRow);
		_dom.Value = Math.Max(1, Math.Min(31, k.DayOfMonth));
		_delay.Value = Math.Min(120, k.DelayMinutes);
		((Control)val).Controls.Add((Control)(object)Row((Control[])(object)new Control[4]
		{
			(Control)L("Giorno del mese"),
			(Control)_dom,
			(Control)L("   Ritardo (min, avvio/accesso)"),
			(Control)_delay
		}));
		((Control)val).Controls.Add((Control)(object)L("Esegui come", Theme.Accent));
		((Control)val).Controls.Add((Control)(object)_sys);
		((Control)val).Controls.Add((Control)(object)_acc);
		((Control)val).Controls.Add((Control)(object)L("Utente (DOMINIO\\utente o NOMEPC\\utente)"));
		((Control)val).Controls.Add((Control)(object)_user);
		((Control)val).Controls.Add((Control)(object)L("Password: passata solo a Windows, che la conserva per l'attività; PCXX1 non la salva. Richiesta a ogni modifica."));
		((Control)val).Controls.Add((Control)(object)_pwd);
		_pwd.UseSystemPasswordChar = true;
		if (!k.IsSystem)
		{
			_acc.Checked = true;
			((Control)_user).Text = k.Account;
		}
		((Control)val).Controls.Add((Control)(object)_enabled);
		_enabled.Checked = k.Enabled;
		FlowLayoutPanel val2 = new FlowLayoutPanel
		{
			Dock = (DockStyle)2,
			Height = 50,
			FlowDirection = (FlowDirection)2,
			Padding = new Padding(10, 8, 10, 0)
		};
		Button val3 = Theme.Button("Salva", 110, 32);
		Button val4 = Theme.Button("Annulla", 100, 32);
		((Control)val3).Click += delegate
		{
			scheduleEditForm.Save(k);
		};
		val4.DialogResult = (DialogResult)2;
		((Control)val2).Controls.AddRange((Control[])(object)new Control[2]
		{
			(Control)val3,
			(Control)val4
		});
		((Control)this).Controls.Add((Control)(object)val);
		((Control)this).Controls.Add((Control)(object)val2);
		((Form)this).CancelButton = (IButtonControl)(object)val4;
		_trigger.SelectedIndexChanged += delegate
		{
			Upd();
		};
		_action.SelectedIndexChanged += delegate
		{
			Upd();
		};
		_acc.CheckedChanged += delegate
		{
			Upd();
		};
		Upd();
		static Label L(string t, Color? c = null)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Expected O, but got Unknown
			return new Label
			{
				Text = t,
				AutoSize = true,
				MaximumSize = new Size(510, 0),
				ForeColor = (c ?? Theme.TextDim),
				Margin = new Padding(0, 8, 0, 2)
			};
		}
		static FlowLayoutPanel Row(params Control[] cs)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Expected O, but got Unknown
			FlowLayoutPanel val5 = new FlowLayoutPanel
			{
				AutoSize = true,
				WrapContents = false,
				Margin = new Padding(0)
			};
			((Control)val5).Controls.AddRange(cs);
			return val5;
		}
		void Upd()
		{
			Pianificazione.TriggerKind selectedIndex = (Pianificazione.TriggerKind)((ListControl)scheduleEditForm._trigger).SelectedIndex;
			((Control)dayRow).Enabled = selectedIndex == Pianificazione.TriggerKind.Settimanale;
			((Control)scheduleEditForm._dom).Enabled = selectedIndex == Pianificazione.TriggerKind.Mensile;
			((Control)scheduleEditForm._delay).Enabled = selectedIndex == Pianificazione.TriggerKind.AllAvvio || selectedIndex == Pianificazione.TriggerKind.AllAccesso;
			DateTimePicker date = scheduleEditForm._date;
			bool enabled = (((Control)scheduleEditForm._time).Enabled = !((Control)scheduleEditForm._delay).Enabled);
			((Control)date).Enabled = enabled;
			bool flag2 = Pianificazione.ActionList[((ListControl)scheduleEditForm._action).SelectedIndex].id == "profilo";
			TextBox profile = scheduleEditForm._profile;
			enabled = (((Control)browse).Enabled = flag2);
			((Control)profile).Enabled = enabled;
			TextBox user = scheduleEditForm._user;
			enabled = (((Control)scheduleEditForm._pwd).Enabled = scheduleEditForm._acc.Checked);
			((Control)user).Enabled = enabled;
		}
	}

	private void Save(Pianificazione.Job old)
	{
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		Pianificazione.Job job = new Pianificazione.Job
		{
			Name = ((Control)_name).Text.Trim(),
			Enabled = _enabled.Checked,
			Trigger = (Pianificazione.TriggerKind)((ListControl)_trigger).SelectedIndex,
			Start = _date.Value.Date.Add(_time.Value.TimeOfDay),
			DayOfMonth = (int)_dom.Value,
			DelayMinutes = (int)_delay.Value,
			Days = (from i in Enumerable.Range(0, 7)
				where _days[i].Checked
				select (DayOfWeek)((i + 1) % 7)).ToArray(),
			WeeksInterval = Math.Max(1, old.WeeksInterval),
			Action = Pianificazione.ActionList[((ListControl)_action).SelectedIndex].id,
			Profile = ((Control)_profile).Text.Trim(),
			Extra = ((Control)_extra).Text.Trim(),
			Client = ((Control)_client).Text.Trim(),
			ReportDir = old.ReportDir,
			Account = (_acc.Checked ? ((Control)_user).Text.Trim() : "S-1-5-18")
		};
		string text = Pianificazione.ValidateName(job.Name) ?? Pianificazione.ValidateExtra(job.Extra);
		if (text == null && job.Action == "profilo" && job.Profile == "")
		{
			text = "indicare la ricetta o il file del profilo";
		}
		if (text == null && job.Action == "profilo" && job.Profile.EndsWith(".json", StringComparison.OrdinalIgnoreCase) && !File.Exists(job.Profile))
		{
			text = "file del profilo non trovato: " + job.Profile;
		}
		if (text == null && job.Action == "profilo" && !job.Profile.EndsWith(".json", StringComparison.OrdinalIgnoreCase) && !Profile.Recipes.Contains(job.Profile))
		{
			text = "ricetta sconosciuta: " + job.Profile;
		}
		if (text == null && job.Trigger == Pianificazione.TriggerKind.Settimanale && job.Days.Length == 0)
		{
			text = "scegliere almeno un giorno";
		}
		if (text == null && job.Trigger == Pianificazione.TriggerKind.UnaVolta && job.Start <= DateTime.Now)
		{
			text = "la data e l'ora devono essere future";
		}
		if (text == null && !job.IsSystem && (job.Account == "" || ((Control)_pwd).Text == ""))
		{
			text = "per un account scelto servono utente e password";
		}
		if (text != null)
		{
			MessageBox.Show((IWin32Window)(object)this, text, ((Control)this).Text, (MessageBoxButtons)0, (MessageBoxIcon)48);
			return;
		}
		Result = job;
		Password = (job.IsSystem ? null : ((Control)_pwd).Text);
		((Control)_pwd).Text = "";
		((Form)this).DialogResult = (DialogResult)1;
		((Form)this).Close();
	}
}
