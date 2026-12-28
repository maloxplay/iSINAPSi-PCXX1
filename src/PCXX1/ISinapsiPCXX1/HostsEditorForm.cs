using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class HostsEditorForm : Form
{
	private readonly TextBox _text = new TextBox();

	public static string HostsPath => Path.Combine(Environment.SystemDirectory, "drivers", "etc", "hosts");

	public string? BackupCreated { get; private set; }

	public HostsEditorForm()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected O, but got Unknown
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Expected O, but got Unknown
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		((Control)this).Text = "Editor file hosts - iSINAPSi PCXX1";
		((Control)this).Width = 820;
		((Control)this).Height = 600;
		((Form)this).StartPosition = (FormStartPosition)4;
		((Control)this).BackColor = Theme.BgApp;
		((Control)this).ForeColor = Theme.Text;
		((Control)this).Font = new Font("Segoe UI", 9.75f);
		((Form)this).MinimizeBox = false;
		Label val = new Label
		{
			Dock = (DockStyle)1,
			Height = 44,
			ForeColor = Theme.TextDim,
			Padding = new Padding(10, 6, 10, 0),
			Text = HostsPath + "\r\nAl salvataggio viene creata una copia di backup e svuotata la cache DNS."
		};
		((TextBoxBase)_text).Multiline = true;
		_text.ScrollBars = (ScrollBars)3;
		((TextBoxBase)_text).WordWrap = false;
		((Control)_text).Dock = (DockStyle)5;
		((Control)_text).Font = new Font("Consolas", 10f);
		((Control)_text).BackColor = Theme.BgInput;
		((Control)_text).ForeColor = Theme.Text;
		((TextBoxBase)_text).BorderStyle = (BorderStyle)0;
		((TextBoxBase)_text).AcceptsTab = true;
		FlowLayoutPanel val2 = new FlowLayoutPanel
		{
			Dock = (DockStyle)2,
			Height = 48,
			FlowDirection = (FlowDirection)2,
			Padding = new Padding(8)
		};
		Button val3 = Theme.Button("Annulla", 110, 32);
		val3.DialogResult = (DialogResult)2;
		Button val4 = Theme.Button("Salva", 110, 32, danger: true);
		((Control)val4).Click += OnSave;
		((Control)val2).Controls.Add((Control)(object)val3);
		((Control)val2).Controls.Add((Control)(object)val4);
		((Form)this).CancelButton = (IButtonControl)(object)val3;
		((Control)this).Controls.Add((Control)(object)_text);
		((Control)this).Controls.Add((Control)(object)val);
		((Control)this).Controls.Add((Control)(object)val2);
		try
		{
			((Control)_text).Text = File.ReadAllText(HostsPath).Replace("\r\n", "\n").Replace("\n", "\r\n");
		}
		catch (Exception ex)
		{
			((Control)_text).Text = "";
			MessageBox.Show((IWin32Window)(object)this, "Impossibile leggere il file hosts: " + ex.Message, ((Control)this).Text);
		}
		((TextBoxBase)_text).SelectionStart = 0;
	}

	private void OnSave(object? sender, EventArgs e)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		if ((int)MessageBox.Show((IWin32Window)(object)this, "Salvare le modifiche al file hosts?\n\nPrima del salvataggio viene creata una copia di backup.", "Conferma", (MessageBoxButtons)4, (MessageBoxIcon)48, (MessageBoxDefaultButton)256) != 6)
		{
			return;
		}
		try
		{
			string text = DateTime.Now.ToString("yyyyMMdd_HHmmss");
			string text2 = HostsPath + ".pcxx1_" + text + ".bak";
			if (File.Exists(HostsPath))
			{
				File.Copy(HostsPath, text2, overwrite: false);
				try
				{
					File.Copy(HostsPath, Path.Combine(AppPaths.BackupDir, "hosts_" + text + ".bak"), overwrite: true);
				}
				catch
				{
				}
			}
			File.WriteAllText(HostsPath, ((Control)_text).Text, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			BackupCreated = text2;
			((Form)this).DialogResult = (DialogResult)1;
			((Form)this).Close();
		}
		catch (Exception ex)
		{
			MessageBox.Show((IWin32Window)(object)this, "Salvataggio non riuscito: " + ex.Message + "\n\nUn antivirus potrebbe proteggere il file hosts.", ((Control)this).Text, (MessageBoxButtons)0, (MessageBoxIcon)16);
		}
	}
}
