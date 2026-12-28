using System.Drawing;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class AutomationGuideForm : Form
{
	internal static readonly Color MatrixGreen = Color.FromArgb(0, 255, 65);

	internal readonly TextBox Body;

	public AutomationGuideForm()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected O, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected O, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected O, but got Unknown
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Expected O, but got Unknown
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Expected O, but got Unknown
		AutomationGuideForm automationGuideForm = this;
		((Control)this).Text = "Come creare un'automazione - iSINAPSi PCXX1 Pro";
		((Control)this).BackColor = Color.Black;
		((Control)this).ForeColor = MatrixGreen;
		((Control)this).Font = new Font("Consolas", 10f);
		((ContainerControl)this).AutoScaleDimensions = new SizeF(96f, 96f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)2;
		((Form)this).ClientSize = new Size(760, 680);
		((Control)this).MinimumSize = new Size(600, 420);
		((Form)this).StartPosition = (FormStartPosition)4;
		((Form)this).ShowInTaskbar = false;
		((Form)this).MinimizeBox = false;
		Body = new TextBox
		{
			Multiline = true,
			ReadOnly = true,
			ScrollBars = (ScrollBars)2,
			Dock = (DockStyle)5,
			BorderStyle = (BorderStyle)0,
			BackColor = Color.Black,
			ForeColor = MatrixGreen,
			Font = new Font("Consolas", 10f),
			Text = AutomationGuide.Text.Replace("\r\n", "\n").Replace("\n", "\r\n"),
			TabStop = false
		};
		Panel val = new Panel
		{
			Dock = (DockStyle)5,
			Padding = new Padding(16, 12, 12, 6),
			BackColor = Color.Black
		};
		((Control)val).Controls.Add((Control)(object)Body);
		FlowLayoutPanel val2 = new FlowLayoutPanel
		{
			Dock = (DockStyle)2,
			Height = 50,
			FlowDirection = (FlowDirection)2,
			Padding = new Padding(10, 8, 10, 8),
			BackColor = Color.FromArgb(2, 16, 5)
		};
		Button close = new Button
		{
			Text = "Chiudi",
			Size = new Size(110, 32),
			FlatStyle = (FlatStyle)0,
			BackColor = Color.Black,
			ForeColor = MatrixGreen,
			DialogResult = (DialogResult)2
		};
		((ButtonBase)close).FlatAppearance.BorderColor = MatrixGreen;
		((Control)val2).Controls.Add((Control)(object)close);
		((Control)this).Controls.Add((Control)(object)val);
		((Control)this).Controls.Add((Control)(object)val2);
		((Form)this).CancelButton = (IButtonControl)(object)close;
		((Form)this).AcceptButton = (IButtonControl)(object)close;
		((Form)this).Shown += delegate
		{
			((TextBoxBase)automationGuideForm.Body).SelectionLength = 0;
			((Control)close).Focus();
		};
	}
}
