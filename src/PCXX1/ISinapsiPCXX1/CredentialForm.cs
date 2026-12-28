using System;
using System.Drawing;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class CredentialForm : Form
{
	private readonly ComboBox _saved = new ComboBox
	{
		DropDownStyle = (ComboBoxStyle)2,
		Width = 330
	};

	private readonly TextBox _user = Theme.Input(330);

	private readonly TextBox _pass = Theme.Input(330);

	private readonly CheckBox _store;

	private readonly TextBox _name;

	public CredentialStore.Protected? Result { get; private set; }

	public CredentialForm()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected O, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Expected O, but got Unknown
		ThemedCheckBox themedCheckBox = new ThemedCheckBox();
		((Control)themedCheckBox).Text = "Salva in Gestione credenziali di Windows con il nome:";
		((Control)themedCheckBox).AutoSize = true;
		((Control)themedCheckBox).ForeColor = Theme.TextDim;
		_store = (CheckBox)(object)themedCheckBox;
		_name = Theme.Input(330);
		((Control)this).Text = "Credenziali per il remoting (beta) - iSINAPSi PCXX1 Pro";
		((Form)this).FormBorderStyle = (FormBorderStyle)3;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Form)this).StartPosition = (FormStartPosition)4;
		((Control)this).BackColor = Theme.BgApp;
		((Control)this).ForeColor = Theme.Text;
		((Control)this).Font = new Font("Segoe UI", 9.75f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)2;
		((Form)this).ClientSize = new Size(380, 390);
		_pass.UseSystemPasswordChar = true;
		FlowLayoutPanel val = new FlowLayoutPanel
		{
			Dock = (DockStyle)5,
			FlowDirection = (FlowDirection)1,
			WrapContents = false,
			Padding = new Padding(22, 14, 22, 10)
		};
		((Control)val).Controls.Add((Control)(object)L("Credenziali salvate", Theme.Accent));
		_saved.Items.Add((object)"(nessuna: inserisci sotto)");
		try
		{
			foreach (var (text, text2) in CredentialStore.List())
			{
				_saved.Items.Add((object)(text + "  ·  " + text2));
			}
		}
		catch
		{
		}
		((ListControl)_saved).SelectedIndex = 0;
		((Control)val).Controls.Add((Control)(object)_saved);
		((Control)val).Controls.Add((Control)(object)L("Utente (DOMINIO\\utente oppure NOMEPC\\utente)"));
		((Control)val).Controls.Add((Control)(object)_user);
		((Control)val).Controls.Add((Control)(object)L("Password"));
		((Control)val).Controls.Add((Control)(object)_pass);
		((Control)_store).Margin = new Padding(0, 10, 0, 2);
		((Control)val).Controls.Add((Control)(object)_store);
		((Control)val).Controls.Add((Control)(object)_name);
		((Control)_name).Enabled = false;
		_store.CheckedChanged += delegate
		{
			((Control)_name).Enabled = _store.Checked;
		};
		((Control)val).Controls.Add((Control)(object)L("La password non viene salvata in chiaro: resta in memoria protetta con DPAPI per questa sessione o, se scegli di salvarla, in Gestione credenziali di Windows (eliminabile da Pannello di controllo › Gestione credenziali).", Theme.TextDim));
		FlowLayoutPanel val2 = new FlowLayoutPanel
		{
			AutoSize = true,
			FlowDirection = (FlowDirection)0,
			Margin = new Padding(0, 12, 0, 0)
		};
		Button val3 = Theme.Button("Usa queste credenziali", 190, 32);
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
		_saved.SelectedIndexChanged += delegate
		{
			bool enabled = ((ListControl)_saved).SelectedIndex == 0;
			((Control)_user).Enabled = enabled;
			((Control)_pass).Enabled = enabled;
			((Control)_store).Enabled = enabled;
		};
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
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (((ListControl)_saved).SelectedIndex > 0)
			{
				string name = _saved.SelectedItem.ToString().Split(new string[1] { "  ·  " }, StringSplitOptions.None)[0];
				Result = CredentialStore.Read(name) ?? throw new InvalidOperationException("Credenziale non trovata in Gestione credenziali.");
			}
			else
			{
				string text = ((Control)_user).Text.Trim();
				if (text.Length == 0 || ((TextBoxBase)_pass).TextLength == 0)
				{
					MessageBox.Show((IWin32Window)(object)this, "Inserire utente e password.", ((Control)this).Text, (MessageBoxButtons)0, (MessageBoxIcon)48);
					return;
				}
				string text2 = "";
				if (_store.Checked)
				{
					text2 = ((Control)_name).Text.Trim();
					if (!CredentialStore.IsValidName(text2))
					{
						MessageBox.Show((IWin32Window)(object)this, "Indicare un nome valido per la credenziale (massimo 64 caratteri, senza *).", ((Control)this).Text, (MessageBoxButtons)0, (MessageBoxIcon)48);
						return;
					}
					CredentialStore.Save(text2, text, ((Control)_pass).Text);
					FileLog.Write("Credenziale per il remoting salvata in Gestione credenziali di Windows: " + text2 + " (" + text + ").");
				}
				Result = CredentialStore.FromPassword(text, ((Control)_pass).Text, text2);
			}
			((TextBoxBase)_pass).Clear();
			((Form)this).DialogResult = (DialogResult)1;
			((Form)this).Close();
		}
		catch (Exception ex)
		{
			MessageBox.Show((IWin32Window)(object)this, "Credenziali non disponibili: " + ex.Message, ((Control)this).Text, (MessageBoxButtons)0, (MessageBoxIcon)16);
		}
	}
}
