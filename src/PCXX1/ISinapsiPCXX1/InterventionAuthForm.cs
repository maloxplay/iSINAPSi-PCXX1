using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class InterventionAuthForm : Form
{
	internal readonly InterventionAuth Auth;

	internal readonly TextBox Company;

	internal readonly TextBox Technician;

	internal readonly TextBox CompanyContact;

	internal readonly TextBox Client;

	internal readonly TextBox TaxId;

	internal readonly TextBox Address;

	internal readonly TextBox Contact;

	internal readonly TextBox Role;

	internal readonly TextBox ContactInfo;

	internal readonly TextBox Manufacturer;

	internal readonly TextBox Model;

	internal readonly TextBox Serial;

	internal readonly TextBox Os;

	internal readonly TextBox PcName;

	internal readonly TextBox Other;

	internal readonly TextBox Policies;

	internal readonly TextBox Place;

	internal readonly TextBox Retention;

	internal readonly CheckBox Business;

	internal readonly CheckBox Art28;

	internal readonly CheckBox Nis2;

	internal readonly CheckBox AttachLog;

	internal readonly CheckedListBox Ops;

	internal readonly RadioButton BackupDone;

	internal readonly RadioButton BackupWaived;

	internal readonly RadioButton BackupUnset;

	internal readonly RadioButton NisEss;

	internal readonly RadioButton NisImp;

	internal readonly Button Export;

	internal readonly Button ReadPc;

	internal readonly Button PickReport;

	internal readonly Button CloseBtn;

	private readonly Label _reportLbl;

	private readonly IReadOnlyList<string> _sessionLog;

	private readonly Func<Image?> _logo;

	private readonly Func<string?> _pcName;

	public InterventionAuthForm(InterventionAuth auth, IReadOnlyList<string> sessionLog, Func<Image?> logo, Func<string?> pcName)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected O, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected O, but got Unknown
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Expected O, but got Unknown
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Expected O, but got Unknown
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Expected O, but got Unknown
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Expected O, but got Unknown
		//IL_052b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Expected O, but got Unknown
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		//IL_054d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		//IL_055f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Expected O, but got Unknown
		//IL_0574: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_058b: Unknown result type (might be due to invalid IL or missing references)
		//IL_059f: Expected O, but got Unknown
		//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cb: Expected O, but got Unknown
		//IL_0617: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0627: Unknown result type (might be due to invalid IL or missing references)
		//IL_062e: Unknown result type (might be due to invalid IL or missing references)
		//IL_063f: Expected O, but got Unknown
		//IL_0640: Unknown result type (might be due to invalid IL or missing references)
		//IL_0645: Unknown result type (might be due to invalid IL or missing references)
		//IL_064c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Unknown result type (might be due to invalid IL or missing references)
		//IL_0659: Unknown result type (might be due to invalid IL or missing references)
		//IL_0668: Expected O, but got Unknown
		//IL_0669: Unknown result type (might be due to invalid IL or missing references)
		//IL_066e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0679: Unknown result type (might be due to invalid IL or missing references)
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_0694: Expected O, but got Unknown
		//IL_0695: Unknown result type (might be due to invalid IL or missing references)
		//IL_069a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c0: Expected O, but got Unknown
		//IL_06c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e8: Expected O, but got Unknown
		//IL_07d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0808: Unknown result type (might be due to invalid IL or missing references)
		//IL_081c: Expected O, but got Unknown
		//IL_0832: Unknown result type (might be due to invalid IL or missing references)
		//IL_0837: Unknown result type (might be due to invalid IL or missing references)
		//IL_083e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0847: Expected O, but got Unknown
		//IL_0860: Unknown result type (might be due to invalid IL or missing references)
		//IL_0865: Unknown result type (might be due to invalid IL or missing references)
		//IL_086c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0877: Unknown result type (might be due to invalid IL or missing references)
		//IL_087c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0886: Unknown result type (might be due to invalid IL or missing references)
		//IL_0896: Expected O, but got Unknown
		//IL_08e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0905: Unknown result type (might be due to invalid IL or missing references)
		//IL_090f: Unknown result type (might be due to invalid IL or missing references)
		//IL_091c: Expected O, but got Unknown
		//IL_096c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0971: Unknown result type (might be due to invalid IL or missing references)
		//IL_0978: Unknown result type (might be due to invalid IL or missing references)
		//IL_0983: Unknown result type (might be due to invalid IL or missing references)
		//IL_098a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0994: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a1: Expected O, but got Unknown
		Auth = auth;
		_sessionLog = sessionLog;
		_logo = logo;
		_pcName = pcName;
		((Control)this).Text = "Modulo di autorizzazione all'intervento tecnico - iSINAPSi PCXX1 Pro";
		((Control)this).BackColor = Theme.BgApp;
		((Control)this).ForeColor = Theme.Text;
		((Control)this).Font = new Font("Segoe UI", 9.5f);
		((ContainerControl)this).AutoScaleDimensions = new SizeF(96f, 96f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)2;
		((Form)this).ClientSize = new Size(1000, 760);
		((Control)this).MinimumSize = new Size(900, 600);
		((Form)this).StartPosition = (FormStartPosition)4;
		((Form)this).ShowInTaskbar = false;
		((Form)this).MinimizeBox = false;
		Panel val = new Panel
		{
			Dock = (DockStyle)5,
			AutoScroll = true,
			Padding = new Padding(16, 10, 16, 10)
		};
		FlowLayoutPanel col = new FlowLayoutPanel
		{
			FlowDirection = (FlowDirection)1,
			WrapContents = false,
			AutoSize = true,
			Location = new Point(16, 10)
		};
		((Control)val).Controls.Add((Control)(object)col);
		Label val2 = new Label
		{
			AutoSize = false,
			Size = new Size(940, 36),
			ForeColor = Theme.TextDim,
			Text = "Compila i campi e scegli le operazioni autorizzate. I campi vuoti vengono stampati come righe da compilare a mano. Il documento è un modello da far rivedere a un legale prima dell'uso."
		};
		((Control)col).Controls.Add((Control)(object)val2);
		Sec("1. PARTI");
		TableLayoutPanel g2 = Grid();
		Company = F(g2, "Fornitore (azienda)", auth.Company);
		Technician = F(g2, "Tecnico", auth.Technician);
		CompanyContact = F(g2, "Contatti del fornitore", auth.CompanyContact);
		Client = F(g2, "Cliente / ragione sociale", auth.Client);
		TaxId = F(g2, "Cod. fiscale / P. IVA", auth.ClientTaxId);
		Address = F(g2, "Indirizzo", auth.ClientAddress);
		Contact = F(g2, "Referente", auth.Contact);
		Role = F(g2, "Ruolo del referente", auth.ContactRole);
		ContactInfo = F(g2, "Telefono / e-mail", auth.ContactInfo);
		Business = new CheckBox
		{
			Text = "Cliente organizzazione (azienda, ente, studio)",
			AutoSize = true,
			Checked = auth.BusinessClient,
			Margin = new Padding(0, 6, 0, 0)
		};
		Art28 = new CheckBox
		{
			Text = "Allega la nomina a responsabile del trattamento (art. 28 GDPR, Allegato B)",
			AutoSize = true,
			Checked = auth.Art28Annex,
			Margin = new Padding(0, 2, 0, 0)
		};
		Business.CheckedChanged += delegate
		{
			((Control)Art28).Enabled = Business.Checked;
			if (!Business.Checked)
			{
				Art28.Checked = false;
			}
		};
		((Control)Art28).Enabled = Business.Checked;
		((Control)col).Controls.Add((Control)(object)Business);
		((Control)col).Controls.Add((Control)(object)Art28);
		Sec("2. DISPOSITIVO (letto dal PC, modificabile)");
		TableLayoutPanel g3 = Grid();
		Manufacturer = F(g3, "Produttore", auth.Manufacturer);
		Model = F(g3, "Modello", auth.Model);
		Serial = F(g3, "Numero di serie", auth.Serial);
		Os = F(g3, "Sistema operativo", auth.Os);
		PcName = F(g3, "Nome del computer", auth.PcName);
		ReadPc = Theme.Button("Rileggi dal PC", 140, 30);
		((Control)ReadPc).Margin = new Padding(0, 4, 0, 0);
		((Control)ReadPc).Click += async delegate
		{
			await ReadFromPc();
		};
		((Control)col).Controls.Add((Control)(object)ReadPc);
		Sec("3. OPERAZIONI AUTORIZZATE (solo quelle spuntate)");
		Ops = new CheckedListBox
		{
			CheckOnClick = true,
			Size = new Size(920, 210),
			BackColor = Theme.BgInput,
			ForeColor = Theme.Text,
			BorderStyle = (BorderStyle)1
		};
		foreach (InterventionAuth.Operation operation in auth.Operations)
		{
			Ops.Items.Add((object)operation.Label, operation.Checked);
		}
		((Control)col).Controls.Add((Control)(object)Ops);
		TableLayoutPanel g4 = Grid();
		Other = F(g4, "Altro (descrizione)", auth.OtherOperations);
		Sec("4. BACKUP DEI DATI");
		FlowLayoutPanel val3 = new FlowLayoutPanel
		{
			AutoSize = true,
			FlowDirection = (FlowDirection)1,
			WrapContents = false
		};
		BackupDone = new RadioButton
		{
			Text = "Il cliente ha eseguito un backup completo e verificato",
			AutoSize = true,
			Checked = (auth.Backup == InterventionAuth.BackupChoice.Effettuato)
		};
		BackupWaived = new RadioButton
		{
			Text = "Il cliente rinuncia espressamente al backup (consapevole del rischio di perdita dei dati)",
			AutoSize = true,
			Checked = (auth.Backup == InterventionAuth.BackupChoice.Rinuncia)
		};
		BackupUnset = new RadioButton
		{
			Text = "Da indicare a mano sul modulo stampato",
			AutoSize = true,
			Checked = (auth.Backup == InterventionAuth.BackupChoice.DaIndicare)
		};
		((Control)val3).Controls.AddRange((Control[])(object)new Control[3]
		{
			(Control)BackupDone,
			(Control)BackupWaived,
			(Control)BackupUnset
		});
		((Control)col).Controls.Add((Control)(object)val3);
		Sec("5. SEZIONE NIS2 (facoltativa: clienti soggetti al D.Lgs. 138/2024)");
		Nis2 = new CheckBox
		{
			Text = "Includi la sezione NIS2",
			AutoSize = true,
			Checked = auth.Nis2
		};
		FlowLayoutPanel nis = new FlowLayoutPanel
		{
			AutoSize = true,
			WrapContents = false,
			Margin = new Padding(20, 0, 0, 0)
		};
		NisEss = new RadioButton
		{
			Text = "Soggetto essenziale",
			AutoSize = true,
			Checked = (auth.Category == InterventionAuth.NisCategory.Essenziale)
		};
		NisImp = new RadioButton
		{
			Text = "Soggetto importante",
			AutoSize = true,
			Checked = (auth.Category == InterventionAuth.NisCategory.Importante)
		};
		RadioButton val4 = new RadioButton
		{
			Text = "Da indicare a mano",
			AutoSize = true,
			Checked = (auth.Category == InterventionAuth.NisCategory.DaIndicare)
		};
		((Control)nis).Controls.AddRange((Control[])(object)new Control[3]
		{
			(Control)NisEss,
			(Control)NisImp,
			(Control)val4
		});
		((Control)col).Controls.Add((Control)(object)Nis2);
		((Control)col).Controls.Add((Control)(object)nis);
		TableLayoutPanel g5 = Grid();
		Policies = F(g5, "Politiche del cliente", auth.ClientPolicies);
		Nis2.CheckedChanged += delegate
		{
			NisEnable();
		};
		NisEnable();
		Sec("6. FIRME, CONSERVAZIONE E ALLEGATI");
		TableLayoutPanel g6 = Grid();
		Place = F(g6, "Luogo", auth.Place);
		Retention = F(g6, "Conservazione dei dati", auth.Retention);
		AttachLog = new CheckBox
		{
			Text = $"Allega il registro delle operazioni di questa sessione (Allegato A, {sessionLog.Count} righe, con SHA-256)",
			AutoSize = true,
			Checked = (auth.AttachedLog != null),
			Enabled = (sessionLog.Count > 0)
		};
		((Control)col).Controls.Add((Control)(object)AttachLog);
		FlowLayoutPanel val5 = new FlowLayoutPanel
		{
			AutoSize = true,
			WrapContents = false
		};
		PickReport = Theme.Button("Allega un report…", 160, 30);
		_reportLbl = new Label
		{
			AutoSize = true,
			ForeColor = Theme.TextDim,
			Margin = new Padding(8, 8, 0, 0),
			Text = "Nessun report allegato (riferimento con nome e impronta SHA-256)"
		};
		((Control)PickReport).Click += delegate
		{
			PickReportFile();
		};
		((Control)val5).Controls.AddRange((Control[])(object)new Control[2]
		{
			(Control)PickReport,
			(Control)_reportLbl
		});
		((Control)col).Controls.Add((Control)(object)val5);
		FlowLayoutPanel val6 = new FlowLayoutPanel
		{
			Dock = (DockStyle)2,
			Height = 52,
			FlowDirection = (FlowDirection)2,
			Padding = new Padding(10, 8, 10, 8),
			BackColor = Theme.BgPanel
		};
		CloseBtn = Theme.Button("Chiudi", 110);
		CloseBtn.DialogResult = (DialogResult)2;
		Export = Theme.Button("Esporta (PDF, HTML, CSV)…", 220);
		((Control)Export).Click += delegate
		{
			DoExport();
		};
		Label val7 = new Label
		{
			AutoSize = true,
			ForeColor = Theme.TextDim,
			Margin = new Padding(0, 9, 16, 0),
			Text = "Il file non viene aperto automaticamente."
		};
		((Control)val6).Controls.AddRange((Control[])(object)new Control[3]
		{
			(Control)CloseBtn,
			(Control)Export,
			(Control)val7
		});
		((Control)this).Controls.Add((Control)(object)val);
		((Control)this).Controls.Add((Control)(object)val6);
		((ContainerControl)this).ActiveControl = (Control)(object)Export;
		((Form)this).CancelButton = (IButtonControl)(object)CloseBtn;
		static TextBox F(TableLayoutPanel g, string label, string value, int w = 270)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			g.Controls.Add((Control)new Label
			{
				Text = label,
				AutoSize = true,
				ForeColor = Theme.TextDim,
				Margin = new Padding(0, 6, 6, 0)
			});
			TextBox val8 = Theme.Input(w);
			((Control)val8).Margin = new Padding(0, 2, 10, 2);
			((Control)val8).Text = value;
			((TextBoxBase)val8).MaxLength = 200;
			g.Controls.Add((Control)(object)val8);
			return val8;
		}
		TableLayoutPanel Grid()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Expected O, but got Unknown
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Expected O, but got Unknown
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Expected O, but got Unknown
			TableLayoutPanel val9 = new TableLayoutPanel
			{
				ColumnCount = 4,
				AutoSize = true,
				Margin = new Padding(0)
			};
			val9.ColumnStyles.Add(new ColumnStyle((SizeType)1, 170f));
			val9.ColumnStyles.Add(new ColumnStyle((SizeType)1, 280f));
			val9.ColumnStyles.Add(new ColumnStyle((SizeType)1, 150f));
			val9.ColumnStyles.Add(new ColumnStyle((SizeType)1, 300f));
			((Control)col).Controls.Add((Control)(object)val9);
			return val9;
		}
		void NisEnable()
		{
			((Control)nis).Enabled = Nis2.Checked;
			((Control)Policies).Enabled = Nis2.Checked;
		}
		Label Sec(string t)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Expected O, but got Unknown
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Expected O, but got Unknown
			Label val10 = new Label
			{
				Text = t,
				AutoSize = true,
				ForeColor = Theme.Accent,
				Font = new Font("Segoe UI Semibold", 9.5f),
				Margin = new Padding(0, 12, 0, 4)
			};
			((Control)col).Controls.Add((Control)(object)val10);
			return val10;
		}
	}

	private async Task ReadFromPc()
	{
		((Control)ReadPc).Enabled = false;
		((Control)ReadPc).Text = "Lettura…";
		InterventionAuth a = new InterventionAuth();
		await Task.Run(delegate
		{
			a.ReadDevice();
		});
		if (a.Manufacturer.Length > 0)
		{
			((Control)Manufacturer).Text = a.Manufacturer;
		}
		if (a.Model.Length > 0)
		{
			((Control)Model).Text = a.Model;
		}
		if (a.Serial.Length > 0)
		{
			((Control)Serial).Text = a.Serial;
		}
		if (a.Os.Length > 0)
		{
			((Control)Os).Text = a.Os;
		}
		((Control)PcName).Text = a.PcName;
		Auth.When = a.When;
		((Control)ReadPc).Text = "Rileggi dal PC";
		((Control)ReadPc).Enabled = true;
	}

	private void PickReportFile()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		OpenFileDialog val = new OpenFileDialog
		{
			Filter = "Report (*.pdf;*.html;*.csv;*.txt;*.json)|*.pdf;*.html;*.csv;*.txt;*.json|Tutti i file (*.*)|*.*",
			InitialDirectory = (Directory.Exists(AppPaths.ReportDir) ? AppPaths.ReportDir : "")
		};
		try
		{
			if ((int)((CommonDialog)val).ShowDialog((IWin32Window)(object)this) != 1)
			{
				return;
			}
			try
			{
				Auth.AttachedReportSha = InterventionAuth.Sha256File(((FileDialog)val).FileName);
				Auth.AttachedReport = ((FileDialog)val).FileName;
				((Control)_reportLbl).Text = Path.GetFileName(((FileDialog)val).FileName) + "  ·  SHA-256 " + Auth.AttachedReportSha.Substring(0, 16) + "…";
			}
			catch (Exception ex)
			{
				((Control)_reportLbl).Text = "Report non leggibile: " + ex.Message;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal void Collect()
	{
		Auth.Company = C(Company);
		Auth.Technician = C(Technician);
		Auth.CompanyContact = C(CompanyContact);
		Auth.Client = C(Client);
		Auth.ClientTaxId = C(TaxId, 40);
		Auth.ClientAddress = C(Address);
		Auth.Contact = C(Contact);
		Auth.ContactRole = C(Role);
		Auth.ContactInfo = C(ContactInfo);
		Auth.BusinessClient = Business.Checked;
		Auth.Art28Annex = Business.Checked && Art28.Checked;
		Auth.Manufacturer = C(Manufacturer);
		Auth.Model = C(Model);
		Auth.Serial = C(Serial, 80);
		Auth.Os = C(Os);
		Auth.PcName = C(PcName, 80);
		for (int i = 0; i < Auth.Operations.Count; i++)
		{
			Auth.Operations[i].Checked = Ops.GetItemChecked(i);
		}
		Auth.OtherOperations = C(Other, 300);
		Auth.Backup = (BackupDone.Checked ? InterventionAuth.BackupChoice.Effettuato : (BackupWaived.Checked ? InterventionAuth.BackupChoice.Rinuncia : InterventionAuth.BackupChoice.DaIndicare));
		Auth.Nis2 = Nis2.Checked;
		Auth.Category = (NisEss.Checked ? InterventionAuth.NisCategory.Essenziale : (NisImp.Checked ? InterventionAuth.NisCategory.Importante : InterventionAuth.NisCategory.DaIndicare));
		Auth.ClientPolicies = C(Policies, 300);
		Auth.Place = C(Place, 80);
		string text = C(Retention, 300);
		if (text.Length > 0)
		{
			Auth.Retention = text;
		}
		Auth.AttachedLog = ((AttachLog.Checked && _sessionLog.Count > 0) ? _sessionLog.ToList() : null);
		static string C(TextBox t, int max = 200)
		{
			return Settings.Clean(((Control)t).Text, max);
		}
	}

	private void DoExport()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Invalid comparison between Unknown and I4
		Collect();
		SaveFileDialog val = new SaveFileDialog
		{
			Filter = "Documento PDF (*.pdf)|*.pdf|Pagina HTML (*.html)|*.html|CSV per Excel (*.csv)|*.csv",
			FilterIndex = 1,
			OverwritePrompt = true,
			AddExtension = true,
			FileName = string.Format("{0}_Autorizzazione_{1}_{2:yyyyMMdd_HHmm}.pdf", "PCXX1", ExportService.Safe((Auth.Client.Length > 0) ? Auth.Client : "Cliente"), DateTime.Now),
			InitialDirectory = (Directory.Exists(AppPaths.ReportDir) ? AppPaths.ReportDir : "")
		};
		try
		{
			if ((int)((CommonDialog)val).ShowDialog((IWin32Window)(object)this) == 1)
			{
				int num = Math.Max(1, Math.Min(3, ((FileDialog)val).FilterIndex));
				string text = Path.ChangeExtension(((FileDialog)val).FileName, ExportService.Extensions[num - 1]);
				try
				{
					Auth.Write(text, num, _logo(), _pcName());
					GeneratedFiles.Register(text);
				}
				catch (Exception ex)
				{
					MessageBox.Show((IWin32Window)(object)this, "Impossibile salvare il modulo: " + ex.Message, ((Control)this).Text, (MessageBoxButtons)0, (MessageBoxIcon)48);
					return;
				}
				FileLog.Write("Modulo di autorizzazione salvato: " + text);
				ExportNotice.Show((IWin32Window?)(object)this, text, "Modulo di autorizzazione salvato");
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
