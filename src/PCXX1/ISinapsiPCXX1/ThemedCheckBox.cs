using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class ThemedCheckBox : CheckBox
{
	public ThemedCheckBox()
	{
		SetStyle((ControlStyles)139282, true);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected O, but got Unknown
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected O, but got Unknown
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected O, but got Unknown
		Graphics graphics = e.Graphics;
		Control parent = ((Control)this).Parent;
		graphics.Clear((parent != null) ? parent.BackColor : Theme.BgApp);
		graphics.SmoothingMode = (SmoothingMode)4;
		int num = Math.Max(12, (int)Math.Round((double)((Control)this).Font.Height * 0.8));
		Rectangle rectangle = new Rectangle(1, (((Control)this).Height - num) / 2, num, num);
		Color color = ((!((Control)this).Enabled) ? Theme.TextDisabled : (((Control)this).Focused ? Theme.Accent : Theme.TextDim));
		GraphicsPath val = Theme.Rounded(rectangle, 3f);
		try
		{
			SolidBrush val2 = new SolidBrush((!((CheckBox)this).Checked) ? Theme.BgInput : (((Control)this).Enabled ? Theme.Accent : Theme.BgButtonDown));
			try
			{
				graphics.FillPath((Brush)(object)val2, val);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			Pen val3 = new Pen(color, 1.2f);
			try
			{
				graphics.DrawPath(val3, val);
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (((CheckBox)this).Checked)
		{
			Pen val4 = new Pen(((Control)this).Enabled ? Theme.BgApp : Theme.Text, Math.Max(1.6f, (float)num / 7f));
			try
			{
				graphics.DrawLines(val4, new PointF[3]
				{
					new PointF((float)rectangle.X + (float)num * 0.22f, (float)rectangle.Y + (float)num * 0.52f),
					new PointF((float)rectangle.X + (float)num * 0.42f, (float)rectangle.Y + (float)num * 0.72f),
					new PointF((float)rectangle.X + (float)num * 0.8f, (float)rectangle.Y + (float)num * 0.28f)
				});
			}
			finally
			{
				((IDisposable)val4)?.Dispose();
			}
		}
		Rectangle rectangle2 = new Rectangle(rectangle.Right + 6, 0, ((Control)this).Width - rectangle.Right - 6, ((Control)this).Height);
		TextRenderer.DrawText((IDeviceContext)(object)graphics, ((Control)this).Text, ((Control)this).Font, rectangle2, ((Control)this).Enabled ? ((Control)this).ForeColor : Theme.TextDisabled, (TextFormatFlags)2084);
		if (((Control)this).Focused && ShowFocusCues)
		{
			ControlPaint.DrawFocusRectangle(graphics, new Rectangle(rectangle2.X - 2, 1, Math.Min(rectangle2.Width, TextRenderer.MeasureText(((Control)this).Text, ((Control)this).Font).Width) + 4, ((Control)this).Height - 2));
		}
	}
}
