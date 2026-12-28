using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class ExportNotice : Form
{
	internal readonly Button OpenFile;

	internal readonly Button OpenFolder;

	internal readonly Button CloseBtn;

	internal readonly string FilePath;

	private readonly Label _msg;

	public ExportNotice(string file, string? what = null)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected O, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected O, but got Unknown
		FilePath = file;
		((Control)this).Text = "Esportazione completata - iSINAPSi PCXX1 Pro";
		((Form)this).FormBorderStyle = (FormBorderStyle)3;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Form)this).ShowInTaskbar = false;
		((Form)this).StartPosition = (FormStartPosition)4;
		((Form)this).ClientSize = new Size(640, 168);
		((Control)this).BackColor = Theme.BgApp;
		((Control)this).ForeColor = Theme.Text;
		((Control)this).Font = new Font("Segoe UI", 9.5f);
		Label val = new Label
		{
			Text = (what ?? "File salvato") + ": " + Path.GetFileName(file),
			AutoSize = false,
			Location = new Point(14, 12),
			Size = new Size(612, 22),
			Font = new Font("Segoe UI Semibold", 10.5f),
			ForeColor = Theme.Ok,
			AutoEllipsis = true
		};
		TextBox val2 = Theme.Input(612);
		((Control)val2).Location = new Point(14, 40);
		((TextBoxBase)val2).ReadOnly = true;
		((Control)val2).Text = file;
		_msg = new Label
		{
			AutoSize = false,
			Location = new Point(14, 72),
			Size = new Size(612, 36),
			ForeColor = Theme.TextDim,
			Text = "Il file non viene aperto automaticamente. Usa i pulsanti qui sotto se vuoi aprirlo ora."
		};
		bool flag = OpenOnClick.Validate(file) == "";
		OpenFile = Theme.Button("Apri file", 130);
		((Control)OpenFile).Location = new Point(14, 120);
		((Control)OpenFile).Enabled = flag;
		OpenFolder = Theme.Button("Apri cartella", 140);
		((Control)OpenFolder).Location = new Point(152, 120);
		((Control)OpenFolder).Enabled = flag;
		CloseBtn = Theme.Button("Chiudi", 110);
		((Control)CloseBtn).Location = new Point(516, 120);
		CloseBtn.DialogResult = (DialogResult)1;
		((Control)OpenFile).Click += delegate
		{
			Report(OpenOnClick.OpenFileClick(FilePath));
		};
		((Control)OpenFolder).Click += delegate
		{
			Report(OpenOnClick.OpenFolderClick(FilePath));
		};
		if (!flag)
		{
			((Control)_msg).Text = "Apertura non disponibile: " + OpenOnClick.Validate(file) + ".";
		}
		((Control)this).Controls.AddRange((Control[])(object)new Control[6]
		{
			(Control)val,
			(Control)val2,
			(Control)_msg,
			(Control)OpenFile,
			(Control)OpenFolder,
			(Control)CloseBtn
		});
		((Form)this).AcceptButton = (IButtonControl)(object)CloseBtn;
		((Form)this).CancelButton = (IButtonControl)(object)CloseBtn;
		((ContainerControl)this).ActiveControl = (Control)(object)CloseBtn;
	}

	private void Report(string err)
	{
		if (err == "")
		{
			((Control)_msg).Text = "Aperto su tua richiesta.";
			((Control)_msg).ForeColor = Theme.TextDim;
		}
		else
		{
			((Control)_msg).Text = "Impossibile aprire: " + err;
			((Control)_msg).ForeColor = Theme.Warn;
		}
	}

	public static void Show(IWin32Window? owner, string file, string? what = null)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ExportNotice exportNotice = new ExportNotice(file, what);
			try
			{
				if (owner != null)
				{
					((Form)exportNotice).ShowDialog(owner);
				}
				else
				{
					((Form)exportNotice).ShowDialog();
				}
			}
			finally
			{
				((IDisposable)(object)exportNotice)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			FileLog.Write("Notifica di esportazione non mostrata: " + ex.Message);
		}
	}
}
