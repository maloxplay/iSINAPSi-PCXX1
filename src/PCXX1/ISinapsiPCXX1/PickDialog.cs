using System.Drawing;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class PickDialog : Form
{
	private readonly ListBox _list = new ListBox();

	public string? Selected => _list.SelectedItem as string;

	public PickDialog(string title, string prompt, string[] items)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected O, but got Unknown
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected O, but got Unknown
		((Control)this).Text = title;
		((Control)this).Width = 460;
		((Control)this).Height = 420;
		((Form)this).StartPosition = (FormStartPosition)4;
		((Control)this).BackColor = Theme.BgApp;
		((Control)this).ForeColor = Theme.Text;
		((Control)this).Font = new Font("Segoe UI", 9.75f);
		((Form)this).MinimizeBox = false;
		((Form)this).MaximizeBox = false;
		((Form)this).FormBorderStyle = (FormBorderStyle)3;
		Label val = new Label
		{
			Text = prompt,
			Dock = (DockStyle)1,
			Height = 34,
			Padding = new Padding(10, 8, 10, 0)
		};
		((Control)_list).Dock = (DockStyle)5;
		((Control)_list).BackColor = Theme.BgInput;
		((Control)_list).ForeColor = Theme.Text;
		_list.BorderStyle = (BorderStyle)0;
		_list.Items.AddRange((object[])items);
		if (items.Length != 0)
		{
			((ListControl)_list).SelectedIndex = 0;
		}
		((Control)_list).DoubleClick += delegate
		{
			if (Selected != null)
			{
				((Form)this).DialogResult = (DialogResult)1;
				((Form)this).Close();
			}
		};
		FlowLayoutPanel val2 = new FlowLayoutPanel
		{
			Dock = (DockStyle)2,
			Height = 48,
			FlowDirection = (FlowDirection)2,
			Padding = new Padding(8)
		};
		Button val3 = Theme.Button("Annulla", 100, 32);
		val3.DialogResult = (DialogResult)2;
		Button val4 = Theme.Button("OK", 100, 32);
		val4.DialogResult = (DialogResult)1;
		((Control)val2).Controls.Add((Control)(object)val3);
		((Control)val2).Controls.Add((Control)(object)val4);
		((Form)this).AcceptButton = (IButtonControl)(object)val4;
		((Form)this).CancelButton = (IButtonControl)(object)val3;
		Panel val5 = new Panel
		{
			Dock = (DockStyle)5,
			Padding = new Padding(10, 0, 10, 0)
		};
		((Control)val5).Controls.Add((Control)(object)_list);
		((Control)this).Controls.Add((Control)(object)val5);
		((Control)this).Controls.Add((Control)(object)val);
		((Control)this).Controls.Add((Control)(object)val2);
	}
}
