using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class WinPeBuilderForm : Form
{
	private readonly TextBox _out = Theme.Input(480);
	private readonly CheckBox _auto = new CheckBox { Text = "Prepara avvio automatico di PCXX1 (startnet.cmd)", AutoSize = true, ForeColor = Theme.Text };
	private readonly CheckBox _winre = new CheckBox { Text = "Usa WinRE locale se presente (altrimenti Windows ADK)", AutoSize = true, ForeColor = Theme.Text };
	private readonly TextBox _script = new TextBox { Multiline = true, ScrollBars = ScrollBars.Both, Dock = DockStyle.Fill, BackColor = Theme.MatrixBg, ForeColor = Theme.Matrix, Font = new Font("Consolas", 9.5f), ReadOnly = true };

	public WinPeBuilderForm()
	{
		Text = "Crea supporto WinPE Live - " + AppPaths.ProductName;
		StartPosition = FormStartPosition.CenterParent;
		Size = new Size(860, 620);
		MinimumSize = new Size(720, 500);
		BackColor = Theme.BgApp;
		ForeColor = Theme.Text;
		Font = new Font("Segoe UI", 9.5f);
		AutoScaleMode = AutoScaleMode.Dpi;

		Panel top = new Panel { Dock = DockStyle.Top, Height = 150, Padding = new Padding(12) };
		Label note = new Label
		{
			Text = "Procedura legale: lo script usa Windows ADK / WinPE-NetFx oppure WinRE già presente sul PC del tecnico.\r\nNessun file Microsoft viene incluso o ridistribuito con iSINAPSi PCXX1.",
			AutoSize = false,
			Size = new Size(800, 40),
			Location = new Point(12, 8),
			ForeColor = Theme.TextDim
		};
		_out.Location = new Point(12, 56);
		_out.Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "PCXX1-WinPE");
		Button browse = Theme.Button("Sfoglia...", 90, 28);
		browse.Location = new Point(504, 54);
		browse.Click += (_, __) =>
		{
			using FolderBrowserDialog d = new FolderBrowserDialog();
			if (d.ShowDialog(this) == DialogResult.OK)
			{
				_out.Text = d.SelectedPath;
			}
		};
		_auto.Location = new Point(12, 92);
		_winre.Location = new Point(12, 116);
		top.Controls.AddRange(new Control[] { note, _out, browse, _auto, _winre });

		FlowLayoutPanel bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 46, Padding = new Padding(10, 8, 10, 0) };
		Button gen = Theme.Button("Genera script", 130, 30);
		gen.Click += (_, __) => Generate();
		Button save = Theme.Button("Salva script...", 130, 30);
		save.Click += (_, __) => Save();
		bottom.Controls.Add(gen);
		bottom.Controls.Add(save);

		Controls.Add(_script);
		Controls.Add(bottom);
		Controls.Add(top);
		Shown += (_, __) => Generate();
	}

	private void Generate()
	{
		string exe = Application.ExecutablePath;
		_script.Text = WinPeBuilder.GenerateScript(_out.Text.Trim(), exe, _auto.Checked, _winre.Checked);
	}

	private void Save()
	{
		Generate();
		using SaveFileDialog d = new SaveFileDialog
		{
			Filter = "Script CMD (*.cmd)|*.cmd",
			FileName = "Crea-PCXX1-WinPE.cmd"
		};
		if (d.ShowDialog(this) == DialogResult.OK)
		{
			File.WriteAllText(d.FileName, _script.Text);
			MessageBox.Show(this, "Script salvato. Eseguirlo sul PC del tecnico dopo aver installato Windows ADK oppure con WinRE locale.\n\nNessun file Microsoft è incluso.", Text);
		}
	}
}
