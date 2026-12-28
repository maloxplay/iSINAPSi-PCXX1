using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class NeonProgress : Control
{
	private int _value;

	private bool _indeterminate;

	public bool Indeterminate
	{
		get
		{
			return _indeterminate;
		}
		set
		{
			if (_indeterminate != value)
			{
				_indeterminate = value;
				((Control)this).Invalidate();
			}
		}
	}

	public int Minimum { get; set; }

	public int Maximum { get; set; } = 100;


	public int Value
	{
		get
		{
			return _value;
		}
		set
		{
			int num = Math.Max(Minimum, Math.Min(Maximum, value));
			if (num != _value)
			{
				_value = num;
				((Control)this).Invalidate();
			}
		}
	}

	public NeonProgress()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		SetStyle((ControlStyles)139282, true);
		((Control)this).Height = 22;
		((Control)this).BackColor = Theme.BgInput;
		((Control)this).ForeColor = Theme.Text;
		((Control)this).Font = new Font("Segoe UI Semibold", 9.75f);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected O, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected O, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		Graphics graphics = e.Graphics;
		Control parent = ((Control)this).Parent;
		graphics.Clear((parent != null) ? parent.BackColor : Theme.BgApp);
		int num = Math.Max(1, (int)Math.Round((float)((Control)this).Height / 22f));
		Rectangle rectangle = new Rectangle(0, 0, ((Control)this).Width - 1, ((Control)this).Height - 1);
		SolidBrush val = new SolidBrush(((Control)this).BackColor);
		try
		{
			graphics.FillRectangle((Brush)(object)val, rectangle);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		Rectangle rectangle2 = Rectangle.Inflate(rectangle, -num - 1, -num - 1);
		int num2 = Math.Max(1, Maximum - Minimum);
		int num3 = (int)Math.Round((double)rectangle2.Width * (double)(_value - Minimum) / (double)num2);
		Rectangle rectangle3 = new Rectangle(rectangle2.X, rectangle2.Y, num3, rectangle2.Height + 1);
		if (num3 > 0)
		{
			SolidBrush val2 = new SolidBrush(Theme.Green);
			try
			{
				graphics.FillRectangle((Brush)(object)val2, rectangle3);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		Pen val3 = new Pen(Theme.Magenta, (float)num);
		try
		{
			graphics.DrawRectangle(val3, rectangle);
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
		string text = (_indeterminate ? "in corso · totale non stimabile" : (_value + " %"));
		TextFormatFlags val4 = (TextFormatFlags)2085;
		TextRenderer.DrawText((IDeviceContext)(object)graphics, text, ((Control)this).Font, rectangle, ((Control)this).ForeColor, val4);
		if (num3 > 0)
		{
			GraphicsState val5 = graphics.Save();
			graphics.SetClip(rectangle3);
			TextRenderer.DrawText((IDeviceContext)(object)graphics, text, ((Control)this).Font, rectangle, Theme.BgApp, val4);
			graphics.Restore(val5);
		}
	}
}
