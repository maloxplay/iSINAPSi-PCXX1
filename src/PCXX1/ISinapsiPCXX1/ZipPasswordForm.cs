using System.Drawing;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class ZipPasswordForm : Form
{
	private readonly RadioButton _html = new RadioButton
	{
		Text = "File HTML (uno per profilo), non protetti",
		AutoSize = true,
		Checked = true,
		ForeColor = Theme.Text
	};

	private readonly RadioButton _zip = new RadioButton
	{
		Text = "Archivio .zip protetto da password (AES-256)",
		AutoSize = true,
		ForeColor = Theme.Text
	};

	private readonly TextBox _p1 = Theme.Input(330);

	private readonly TextBox _p2 = Theme.Input(330);

	public string? Password { get; private set; }

	public ZipPasswordForm()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected O, but got Unknown
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Expected O, but got Unknown
		((Control)this).Text = "Esporta i preferiti - iSINAPSi PCXX1 Pro";
		((Form)this).FormBorderStyle = (FormBorderStyle)3;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Form)this).StartPosition = (FormStartPosition)4;
		((Control)this).BackColor = Theme.BgApp;
		((Control)this).ForeColor = Theme.Text;
		((Control)this).Font = new Font("Segoe UI", 9.75f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)2;
		((Form)this).ClientSize = new Size(380, 360);
		TextBox p = _p1;
		bool useSystemPasswordChar = (_p2.UseSystemPasswordChar = true);
		p.UseSystemPasswordChar = useSystemPasswordChar;
		FlowLayoutPanel val = new FlowLayoutPanel
		{
			Dock = (DockStyle)5,
			FlowDirection = (FlowDirection)1,
			WrapContents = false,
			Padding = new Padding(22, 14, 22, 10)
		};
		((Control)val).Controls.Add((Control)(object)L("Formato", Theme.Accent));
		((Control)val).Controls.Add((Control)(object)_html);
		((Control)val).Controls.Add((Control)(object)_zip);
		((Control)val).Controls.Add((Control)(object)L($"Password (almeno {8} caratteri)"));
		((Control)val).Controls.Add((Control)(object)_p1);
		((Control)val).Controls.Add((Control)(object)L("Ripeti la password"));
		((Control)val).Controls.Add((Control)(object)_p2);
		((Control)val).Controls.Add((Control)(object)L("Con lo zip nessun file in chiaro resta su disco. La password non viene salvata: se la perdi l'archivio non si può aprire. Comunicala al cliente a voce o su un canale diverso da quello del file. I nomi dei file nello zip non sono cifrati."));
		FlowLayoutPanel val2 = new FlowLayoutPanel
		{
			AutoSize = true,
			FlowDirection = (FlowDirection)0,
			Margin = new Padding(0, 12, 0, 0)
		};
		Button val3 = Theme.Button("Scegli la cartella...", 170, 32);
		Button val4 = Theme.Button("Annulla", 100, 32);
		((Control)val3).Click += delegate
		{
			OnOk();
		};
		((Control)val4).Click += delegate
		{
			((Form)this).DialogResult = (DialogResult)2;
			((Form)this).Close();
		};
		((Control)val2).Controls.Add((Control)(object)val3);
		((Control)val2).Controls.Add((Control)(object)val4);
		((Control)val).Controls.Add((Control)(object)val2);
		((Control)this).Controls.Add((Control)(object)val);
		((Form)this).AcceptButton = (IButtonControl)(object)val3;
		((Form)this).CancelButton = (IButtonControl)(object)val4;
		void Sync()
		{
			TextBox p2 = _p1;
			bool enabled = (((Control)_p2).Enabled = _zip.Checked);
			((Control)p2).Enabled = enabled;
		}
		_zip.CheckedChanged += delegate
		{
			Sync();
		};
		Sync();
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
				MaximumSize = new Size(336, 0),
				ForeColor = (c ?? Theme.TextDim),
				Margin = new Padding(0, 8, 0, 2)
			};
		}
	}

	private void OnOk()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (_zip.Checked)
		{
			string text = AesZip.CheckPassword(((Control)_p1).Text, ((Control)_p2).Text);
			if (text != null)
			{
				MessageBox.Show((IWin32Window)(object)this, char.ToUpper(text[0]) + text.Substring(1) + ".", ((Control)this).Text, (MessageBoxButtons)0, (MessageBoxIcon)48);
				return;
			}
			Password = ((Control)_p1).Text;
		}
		((TextBoxBase)_p1).Clear();
		((TextBoxBase)_p2).Clear();
		((Form)this).DialogResult = (DialogResult)1;
		((Form)this).Close();
	}
}
