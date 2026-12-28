using System;
using System.Drawing;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class DisclaimerForm : Form
{
	internal readonly CheckBox AcceptLicense;

	internal readonly CheckBox AcceptClauses;

	internal readonly Button Ok;

	internal readonly Button No;

	internal readonly TextBox Full;

	public DisclaimerForm()
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected O, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected O, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected O, but got Unknown
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Expected O, but got Unknown
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Expected O, but got Unknown
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Expected O, but got Unknown
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Expected O, but got Unknown
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Expected O, but got Unknown
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Expected O, but got Unknown
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Expected O, but got Unknown
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Expected O, but got Unknown
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Expected O, but got Unknown
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Expected O, but got Unknown
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Expected O, but got Unknown
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Expected O, but got Unknown
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Expected O, but got Unknown
		((Control)this).Text = "Esclusione di responsabilità e licenza 3.0 - iSINAPSi PCXX1";
		((ContainerControl)this).AutoScaleDimensions = new SizeF(96f, 96f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)2;
		((Form)this).FormBorderStyle = (FormBorderStyle)3;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Form)this).StartPosition = (FormStartPosition)1;
		((Form)this).ClientSize = new Size(860, 720);
		((Control)this).BackColor = Color.White;
		((Control)this).ForeColor = Color.FromArgb(31, 41, 55);
		try
		{
			((Form)this).Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
		}
		catch
		{
		}
		Label val = new Label
		{
			Text = "Esclusione di responsabilità · licenza d'uso 3.0",
			Font = new Font("Segoe UI Semibold", 17f),
			AutoSize = false,
			Location = new Point(24, 14),
			Size = new Size(812, 36)
		};
		Label val2 = new Label
		{
			Text = Disclaimer.Text,
			Font = new Font("Segoe UI", 11f),
			AutoSize = false,
			Location = new Point(24, 54),
			Size = new Size(812, 250)
		};
		Label val3 = new Label
		{
			Text = "Testo completo della licenza (scorri per leggerlo):",
			Font = new Font("Segoe UI Semibold", 9.5f),
			AutoSize = true,
			Location = new Point(24, 306)
		};
		string text;
		try
		{
			text = ProcessRunner.LoadText("LICENZA.txt");
		}
		catch
		{
			text = "La licenza è nel file LICENZA.txt accanto al programma.";
		}
		Full = new TextBox
		{
			Multiline = true,
			ReadOnly = true,
			ScrollBars = (ScrollBars)2,
			Text = text.Replace("\r\n", "\n").Replace("\n", "\r\n"),
			Font = new Font("Segoe UI", 9f),
			Location = new Point(24, 328),
			Size = new Size(812, 220),
			BackColor = Color.FromArgb(246, 246, 248),
			TabStop = true
		};
		AcceptLicense = new CheckBox
		{
			Text = "1) Ho letto e accetto la licenza d'uso (EULA) 3.0 e l'esclusione di responsabilità",
			Font = new Font("Segoe UI Semibold", 10.5f),
			AutoSize = false,
			Size = new Size(812, 26),
			Location = new Point(24, 558)
		};
		AcceptClauses = new CheckBox
		{
			Text = "2) Approvo specificamente, ai sensi degli artt. 1341 e 1342 c.c., le clausole 2.5 (uso riservato a tecnici qualificati), 4 (limitazioni), 5.2 (correzione degli errori riservata al Licenziante), 6 (esclusione di garanzia e uso a proprio rischio), 7 (limitazione di responsabilità e obbligo di backup), 8.3 e 8.7 (manleva), 15.2 (risoluzione di diritto)",
			Font = new Font("Segoe UI", 9.5f),
			AutoSize = false,
			Size = new Size(812, 64),
			Location = new Point(24, 588),
			CheckAlign = (ContentAlignment)1,
			TextAlign = (ContentAlignment)1
		};
		Ok = new Button
		{
			Text = "Accetto",
			Font = new Font("Segoe UI Semibold", 11f),
			Size = new Size(150, 40),
			Location = new Point(686, 664),
			Enabled = false,
			DialogResult = (DialogResult)1
		};
		No = new Button
		{
			Text = "Non accetto ed esco",
			Font = new Font("Segoe UI", 11f),
			Size = new Size(200, 40),
			Location = new Point(476, 664),
			DialogResult = (DialogResult)2
		};
		Label val4 = new Label
		{
			Text = "Servono entrambe le accettazioni.",
			Font = new Font("Segoe UI", 9f),
			ForeColor = Color.FromArgb(75, 85, 99),
			AutoSize = true,
			Location = new Point(24, 676)
		};
		AcceptLicense.CheckedChanged += Upd;
		AcceptClauses.CheckedChanged += Upd;
		((Control)this).Controls.AddRange((Control[])(object)new Control[9]
		{
			(Control)val,
			(Control)val2,
			(Control)val3,
			(Control)Full,
			(Control)AcceptLicense,
			(Control)AcceptClauses,
			(Control)val4,
			(Control)No,
			(Control)Ok
		});
		((ContainerControl)this).ActiveControl = (Control)(object)AcceptLicense;
		((Form)this).AcceptButton = (IButtonControl)(object)Ok;
		((Form)this).CancelButton = (IButtonControl)(object)No;
		void Upd(object? s, EventArgs e)
		{
			((Control)Ok).Enabled = AcceptLicense.Checked && AcceptClauses.Checked;
		}
	}
}
