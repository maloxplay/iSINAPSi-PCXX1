using System.Drawing;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class RecipeDescriptionForm : Form
{
	internal readonly TextBox Description;

	public RecipeDescriptionForm(string name, string current, string auto)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Expected O, but got Unknown
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected O, but got Unknown
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Expected O, but got Unknown
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Expected O, but got Unknown
		((Control)this).Text = "Descrizione della ricetta - " + name;
		((Control)this).BackColor = Color.Black;
		((Control)this).ForeColor = AutomationGuideForm.MatrixGreen;
		((Control)this).Font = new Font("Consolas", 9.5f);
		((ContainerControl)this).AutoScaleDimensions = new SizeF(96f, 96f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)2;
		((Form)this).ClientSize = new Size(680, 330);
		((Form)this).FormBorderStyle = (FormBorderStyle)3;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Form)this).StartPosition = (FormStartPosition)4;
		((Form)this).ShowInTaskbar = false;
		Label val = new Label
		{
			Text = "Descrizione (facoltativa, massimo 400 caratteri):",
			AutoSize = true,
			Location = new Point(14, 12)
		};
		Description = new TextBox
		{
			Multiline = true,
			MaxLength = 400,
			Location = new Point(14, 34),
			Size = new Size(652, 110),
			BackColor = Color.FromArgb(2, 16, 5),
			ForeColor = AutomationGuideForm.MatrixGreen,
			BorderStyle = (BorderStyle)1,
			Text = current
		};
		Label val2 = new Label
		{
			Text = "Se la lasci vuota viene usata quella automatica:",
			AutoSize = true,
			Location = new Point(14, 154)
		};
		Label val3 = new Label
		{
			Text = auto,
			AutoSize = false,
			Location = new Point(14, 176),
			Size = new Size(652, 96),
			ForeColor = Color.FromArgb(124, 252, 154)
		};
		Button val4 = new Button
		{
			Text = "Salva",
			Size = new Size(110, 32),
			Location = new Point(556, 286),
			FlatStyle = (FlatStyle)0,
			DialogResult = (DialogResult)1
		};
		Button val5 = new Button
		{
			Text = "Annulla",
			Size = new Size(110, 32),
			Location = new Point(436, 286),
			FlatStyle = (FlatStyle)0,
			DialogResult = (DialogResult)2
		};
		Button[] array = (Button[])(object)new Button[2] { val4, val5 };
		foreach (Button obj in array)
		{
			((Control)obj).BackColor = Color.Black;
			((Control)obj).ForeColor = AutomationGuideForm.MatrixGreen;
			((ButtonBase)obj).FlatAppearance.BorderColor = AutomationGuideForm.MatrixGreen;
		}
		((Control)this).Controls.AddRange((Control[])(object)new Control[6]
		{
			(Control)val,
			(Control)Description,
			(Control)val2,
			(Control)val3,
			(Control)val5,
			(Control)val4
		});
		((Form)this).AcceptButton = (IButtonControl)(object)val4;
		((Form)this).CancelButton = (IButtonControl)(object)val5;
	}
}
