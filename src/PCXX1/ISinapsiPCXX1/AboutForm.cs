using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class AboutForm : Form
{
	private readonly Konami _konami = new Konami();

	private readonly TextBox _nick = new TextBox();

	private readonly TextBox _group = new TextBox();

	private readonly CheckBox _enabled = new CheckBox();

	private readonly Label _badge = new Label();

	private readonly Label _preview = new Label();

	internal readonly TextBox Company = new TextBox();

	internal readonly TextBox Technician = new TextBox();

	internal readonly TextBox Client = new TextBox();

	internal readonly CheckBox RememberClient = new CheckBox();

	internal readonly Button NewClient;

	internal readonly Button SaveHeader;

	private readonly Label _hdrPreview = new Label();

	private readonly Settings _cfg;

	public bool OpenLicense { get; private set; }

	public AboutForm(string title, string text, Settings? cfg = null)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected O, but got Unknown
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected O, but got Unknown
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected O, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Expected O, but got Unknown
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Expected O, but got Unknown
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Expected O, but got Unknown
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Expected O, but got Unknown
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Expected O, but got Unknown
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Expected O, but got Unknown
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Expected O, but got Unknown
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Expected O, but got Unknown
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Expected O, but got Unknown
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0608: Unknown result type (might be due to invalid IL or missing references)
		//IL_060f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0619: Unknown result type (might be due to invalid IL or missing references)
		//IL_0629: Expected O, but got Unknown
		//IL_0629: Unknown result type (might be due to invalid IL or missing references)
		//IL_062e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0639: Unknown result type (might be due to invalid IL or missing references)
		//IL_0640: Unknown result type (might be due to invalid IL or missing references)
		//IL_064b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0656: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Expected O, but got Unknown
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		//IL_0670: Expected O, but got Unknown
		//IL_0869: Unknown result type (might be due to invalid IL or missing references)
		//IL_0873: Expected O, but got Unknown
		//IL_098f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0994: Unknown result type (might be due to invalid IL or missing references)
		//IL_099b: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c8: Expected O, but got Unknown
		_cfg = cfg ?? Settings.Load();
		((Control)this).Text = "Informazioni - " + title;
		((Control)this).BackColor = Theme.BgApp;
		((Control)this).ForeColor = Theme.Text;
		((Control)this).Font = new Font("Segoe UI", 9.5f);
		((ContainerControl)this).AutoScaleDimensions = new SizeF(96f, 96f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)2;
		((Form)this).ClientSize = new Size(760, 800);
		((Control)this).MinimumSize = new Size(640, 680);
		((Form)this).StartPosition = (FormStartPosition)4;
		((Form)this).KeyPreview = true;
		((Form)this).ShowInTaskbar = false;
		((Form)this).MinimizeBox = false;
		TechStamp current = TechStamp.Current;
		TextBox val = new TextBox
		{
			Multiline = true,
			ReadOnly = true,
			ScrollBars = (ScrollBars)2,
			Text = text.Replace("\n", "\r\n"),
			BackColor = Theme.BgInput,
			ForeColor = Theme.Text,
			BorderStyle = (BorderStyle)0,
			Dock = (DockStyle)5,
			Font = new Font("Segoe UI", 9.5f),
			TabStop = false
		};
		Panel val2 = new Panel
		{
			Dock = (DockStyle)5,
			Padding = new Padding(14, 12, 14, 6)
		};
		((Control)val2).Controls.Add((Control)(object)val);
		Panel stamp = new Panel
		{
			Dock = (DockStyle)2,
			Height = 172,
			Padding = new Padding(14, 4, 14, 8),
			BackColor = Theme.BgPanel
		};
		Label val3 = new Label
		{
			Text = "TIMBRO DEL TECNICO (su PDF e report, accanto alla firma «iSINAPSi · powered by Manuele overnext»)",
			AutoSize = true,
			ForeColor = Theme.Accent,
			Font = new Font("Segoe UI Semibold", 8.5f),
			Location = new Point(14, 8)
		};
		Label val4 = new Label
		{
			Text = "Nome o nickname",
			AutoSize = true,
			ForeColor = Theme.TextDim,
			Location = new Point(14, 38)
		};
		((Control)_nick).SetBounds(150, 34, 220, 26);
		((Control)_nick).Text = current.Nick;
		((TextBoxBase)_nick).MaxLength = 40;
		Label val5 = new Label
		{
			Text = "Gruppo",
			AutoSize = true,
			ForeColor = Theme.TextDim,
			Location = new Point(390, 38)
		};
		((Control)_group).SetBounds(450, 34, 180, 26);
		((Control)_group).Text = current.Group;
		((TextBoxBase)_group).MaxLength = 40;
		TextBox[] array = (TextBox[])(object)new TextBox[2] { _nick, _group };
		foreach (TextBox obj in array)
		{
			((Control)obj).BackColor = Theme.BgInput;
			((Control)obj).ForeColor = Theme.Text;
			((TextBoxBase)obj).BorderStyle = (BorderStyle)1;
			((Control)obj).TextChanged += delegate
			{
				UpdatePreview();
			};
		}
		((Control)_enabled).Text = "Mostra il timbro su PDF e report";
		((Control)_enabled).AutoSize = true;
		_enabled.Checked = current.Enabled;
		((Control)_enabled).ForeColor = Theme.Text;
		((Control)_enabled).Location = new Point(150, 66);
		_enabled.CheckedChanged += delegate
		{
			UpdatePreview();
		};
		((Control)_preview).AutoSize = true;
		((Control)_preview).ForeColor = Theme.MagentaText;
		((Control)_preview).Font = new Font("Consolas", 10f);
		((Control)_preview).Location = new Point(14, 96);
		((Control)_badge).AutoSize = false;
		((Control)_badge).Size = new Size(190, 30);
		((Control)_badge).Location = new Point(14, 126);
		_badge.TextAlign = (ContentAlignment)32;
		((Control)_badge).Font = new Font("Consolas", 11f, (FontStyle)1);
		((Control)_badge).BackColor = Theme.IconPurple;
		((Control)_badge).ForeColor = Theme.LogoGreen;
		((Control)_badge).Text = "◆ overnext ◆";
		Label val6 = new Label
		{
			AutoSize = true,
			ForeColor = Theme.TextDim,
			Location = new Point(214, 133),
			Text = "badge del gruppo sbloccato: «overnext» compare nel timbro"
		};
		((Control)_badge).Visible = current.OvernextUnlocked;
		((Control)val6).Visible = current.OvernextUnlocked;
		((Control)_badge).Tag = val6;
		Button save = Theme.Button("Salva timbro", 130, 32);
		((Control)save).Top = 120;
		((Control)stamp).Resize += delegate
		{
			((Control)save).Left = Math.Max(420, ((Control)stamp).ClientSize.Width - ((Control)save).Width - 14);
		};
		((Control)save).Click += delegate
		{
			SaveStamp();
		};
		((Control)stamp).Controls.AddRange((Control[])(object)new Control[10]
		{
			(Control)val3,
			(Control)val4,
			(Control)_nick,
			(Control)val5,
			(Control)_group,
			(Control)_enabled,
			(Control)_preview,
			(Control)_badge,
			(Control)val6,
			(Control)save
		});
		Panel pers = new Panel
		{
			Dock = (DockStyle)2,
			Height = 162,
			Padding = new Padding(14, 4, 14, 8),
			BackColor = Theme.BgPanel
		};
		Label val7 = new Label
		{
			Text = "PERSONALIZZAZIONE DELLE INTESTAZIONI (CSV, HTML, PDF e modulo di autorizzazione) - campi facoltativi",
			AutoSize = true,
			ForeColor = Theme.Accent,
			Font = new Font("Segoe UI Semibold", 8.5f),
			Location = new Point(14, 8)
		};
		((Control)Company).SetBounds(90, 32, 250, 26);
		((TextBoxBase)Company).MaxLength = 120;
		((Control)Company).Text = _cfg.Azienda;
		((Control)Technician).SetBounds(440, 32, 190, 26);
		((TextBoxBase)Technician).MaxLength = 80;
		((Control)Technician).Text = _cfg.Tecnico;
		((Control)Client).SetBounds(90, 64, 250, 26);
		((TextBoxBase)Client).MaxLength = 120;
		((Control)Client).Text = _cfg.Cliente;
		array = (TextBox[])(object)new TextBox[3] { Company, Technician, Client };
		foreach (TextBox obj2 in array)
		{
			((Control)obj2).BackColor = Theme.BgInput;
			((Control)obj2).ForeColor = Theme.Text;
			((TextBoxBase)obj2).BorderStyle = (BorderStyle)1;
			((Control)obj2).TextChanged += delegate
			{
				UpdateHeaderPreview();
			};
		}
		NewClient = Theme.Button("Nuovo cliente", 130, 28);
		((Control)NewClient).Location = new Point(350, 63);
		((Control)NewClient).Click += delegate
		{
			ClearClient();
		};
		((Control)RememberClient).Text = "Ricorda il cliente al prossimo avvio";
		((Control)RememberClient).AutoSize = true;
		((Control)RememberClient).ForeColor = Theme.Text;
		RememberClient.Checked = _cfg.RicordaCliente;
		((Control)RememberClient).Location = new Point(490, 68);
		((Control)_hdrPreview).AutoSize = false;
		((Control)_hdrPreview).Size = new Size(600, 20);
		((Control)_hdrPreview).ForeColor = Theme.MagentaText;
		((Control)_hdrPreview).Font = new Font("Consolas", 9.5f);
		((Control)_hdrPreview).Location = new Point(14, 98);
		_hdrPreview.AutoEllipsis = true;
		Label val8 = L("Vuoti: nessuna riga né segnaposto negli export. Il cliente vale per il singolo intervento.", 14, 124);
		SaveHeader = Theme.Button("Salva intestazioni", 150, 32);
		((Control)SaveHeader).Top = 118;
		((Control)pers).Resize += delegate
		{
			((Control)SaveHeader).Left = Math.Max(420, ((Control)pers).ClientSize.Width - ((Control)SaveHeader).Width - 14);
		};
		((Control)SaveHeader).Click += delegate
		{
			SaveHeaderFields();
		};
		((Control)pers).Controls.AddRange((Control[])(object)new Control[12]
		{
			(Control)val7,
			(Control)L("Azienda", 14, 36),
			(Control)Company,
			(Control)L("Tecnico", 370, 36),
			(Control)Technician,
			(Control)L("Cliente", 14, 68),
			(Control)Client,
			(Control)NewClient,
			(Control)RememberClient,
			(Control)_hdrPreview,
			(Control)val8,
			(Control)SaveHeader
		});
		FlowLayoutPanel val9 = new FlowLayoutPanel
		{
			Dock = (DockStyle)2,
			Height = 50,
			FlowDirection = (FlowDirection)2,
			Padding = new Padding(10, 8, 10, 8),
			BackColor = Theme.BgApp
		};
		Button close = Theme.Button("Chiudi", 110, 32);
		((Control)close).Click += delegate
		{
			((Form)this).Close();
		};
		Button val10 = Theme.Button("Apri la licenza", 140, 32);
		((Control)val10).Click += delegate
		{
			OpenLicense = true;
			((Form)this).Close();
		};
		((Control)val9).Controls.AddRange((Control[])(object)new Control[2]
		{
			(Control)close,
			(Control)val10
		});
		((Control)this).Controls.Add((Control)(object)val2);
		((Control)this).Controls.Add((Control)(object)pers);
		((Control)this).Controls.Add((Control)(object)stamp);
		((Control)this).Controls.Add((Control)(object)val9);
		((Form)this).CancelButton = (IButtonControl)(object)close;
		((Form)this).Shown += delegate
		{
			((Control)close).Focus();
		};
		UpdatePreview();
		UpdateHeaderPreview();
		static Label L(string t, int x, int y)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Expected O, but got Unknown
			return new Label
			{
				Text = t,
				AutoSize = true,
				ForeColor = Theme.TextDim,
				Location = new Point(x, y)
			};
		}
	}

	private void UpdateHeaderPreview()
	{
		string text = string.Join(" · ", from p in Personalization.Pairs(((Control)Company).Text, ((Control)Technician).Text, ((Control)Client).Text)
			select p.Label + ": " + p.Value);
		((Control)_hdrPreview).Text = ((text.Length > 0) ? ("Intestazione:  " + text) : "Intestazione:  (nessun campo: resta l'intestazione attuale)");
	}

	internal void ClearClient()
	{
		((Control)Client).Text = "";
		SaveHeaderFields();
		((Control)Client).Focus();
	}

	internal void SaveHeaderFields()
	{
		_cfg.Azienda = Settings.Clean(((Control)Company).Text, 120);
		_cfg.Tecnico = Settings.Clean(((Control)Technician).Text, 80);
		_cfg.Cliente = Settings.Clean(((Control)Client).Text, 120);
		_cfg.RicordaCliente = RememberClient.Checked;
		_cfg.Save();
		Personalization.From(_cfg);
		FileLog.Write("Intestazioni degli export aggiornate.");
		UpdateHeaderPreview();
	}

	private TechStamp Draft()
	{
		return new TechStamp
		{
			Nick = Settings.Clean(((Control)_nick).Text, 40),
			Group = Settings.Clean(((Control)_group).Text, 40),
			Enabled = _enabled.Checked,
			OvernextUnlocked = TechStamp.Current.OvernextUnlocked
		};
	}

	private void UpdatePreview()
	{
		string text = Draft().Text();
		((Control)_preview).Text = ((text.Length > 0) ? ("Anteprima:  " + text) : "Anteprima:  (nessun timbro: inserisci un nome o nickname)");
	}

	private void SaveStamp()
	{
		Draft().Save();
		FileLog.Write("Timbro del tecnico aggiornato.");
		UpdatePreview();
	}

	protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		Keys val = (Keys)((int)keyData & 0xFFFF);
		Control activeControl = ((ContainerControl)this).ActiveControl;
		TextBox val2 = (TextBox)(object)((activeControl is TextBox) ? activeControl : null);
		bool flag = val2 != null && !((TextBoxBase)val2).ReadOnly;
		if (((int)val == 38 || (int)val == 40 || (int)val == 37 || (int)val == 39 || (((int)val == 65 || (int)val == 66) && !flag)) && msg.Msg == 256 && _konami.Feed(keyData))
		{
			Unlock();
			return true;
		}
		return base.ProcessCmdKey(ref msg, keyData);
	}

	private void Unlock()
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		TechStamp current = TechStamp.Current;
		current.OvernextUnlocked = true;
		if (((Control)_group).Text.Trim().Length == 0)
		{
			((Control)_group).Text = "overnext";
		}
		current.Group = Settings.Clean(((Control)_group).Text, 40);
		current.Nick = Settings.Clean(((Control)_nick).Text, 40);
		current.Enabled = _enabled.Checked;
		current.Save();
		((Control)_badge).Visible = true;
		object tag = ((Control)_badge).Tag;
		Control val = (Control)((tag is Control) ? tag : null);
		if (val != null)
		{
			val.Visible = true;
		}
		UpdatePreview();
		FileLog.Write("Easter egg: badge del gruppo overnext sbloccato.");
		MessageBox.Show((IWin32Window)(object)this, "↑ ↑ ↓ ↓ ← → ← → B A\n\nBenvenuto nel gruppo «overnext».\nIl badge compare nel timbro del tecnico su PDF e report (gruppo: overnext).\n\nHacking etico: solo su sistemi tuoi o con autorizzazione.", "overnext", (MessageBoxButtons)0, (MessageBoxIcon)64);
	}
}
