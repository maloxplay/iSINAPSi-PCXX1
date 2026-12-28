using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class NeonButton : Button
{
	private bool _hover;

	private bool _down;

	public NeonButton()
	{
		SetStyle((ControlStyles)139282, true);
	}

	protected override void OnMouseEnter(EventArgs e)
	{
		_hover = true;
		((Control)this).Invalidate();
		base.OnMouseEnter(e);
	}

	protected override void OnMouseLeave(EventArgs e)
	{
		_hover = false;
		_down = false;
		((Control)this).Invalidate();
		base.OnMouseLeave(e);
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)e.Button == 1048576)
		{
			_down = true;
			((Control)this).Invalidate();
		}
		base.OnMouseDown(e);
	}

	protected override void OnMouseUp(MouseEventArgs e)
	{
		_down = false;
		((Control)this).Invalidate();
		base.OnMouseUp(e);
	}

	protected override void OnEnabledChanged(EventArgs e)
	{
		((Control)this).Invalidate();
		base.OnEnabledChanged(e);
	}

	protected override void OnGotFocus(EventArgs e)
	{
		((Control)this).Invalidate();
		base.OnGotFocus(e);
	}

	protected override void OnLostFocus(EventArgs e)
	{
		((Control)this).Invalidate();
		base.OnLostFocus(e);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Expected O, but got Unknown
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Invalid comparison between Unknown and I4
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Expected O, but got Unknown
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Invalid comparison between Unknown and I4
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Invalid comparison between Unknown and I4
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Expected O, but got Unknown
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Invalid comparison between Unknown and I4
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Invalid comparison between Unknown and I4
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Invalid comparison between Unknown and I4
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Invalid comparison between Unknown and I4
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		Graphics graphics = e.Graphics;
		Control parent = ((Control)this).Parent;
		graphics.Clear((parent != null) ? parent.BackColor : Theme.BgApp);
		graphics.SmoothingMode = (SmoothingMode)4;
		float num = Math.Max(1f, (float)((Control)this).Height / 34f);
		RectangleF rectangleF = new RectangleF(num / 2f, num / 2f, (float)((Control)this).Width - num - 1f, (float)((Control)this).Height - num - 1f);
		float num2 = Math.Max(3f, (float)((Control)this).Height / 6f);
		Color color = ((!((Control)this).Enabled) ? Theme.BgDisabled : (_down ? (((ButtonBase)this).FlatAppearance.MouseDownBackColor.IsEmpty ? Theme.BgButtonDown : ((ButtonBase)this).FlatAppearance.MouseDownBackColor) : ((!_hover) ? ((Control)this).BackColor : (((ButtonBase)this).FlatAppearance.MouseOverBackColor.IsEmpty ? Theme.BgButtonHover : ((ButtonBase)this).FlatAppearance.MouseOverBackColor))));
		if (((Control)this).Enabled && (_hover || _down) && ((Control)this).BackColor != Theme.BgButton && ((Control)this).BackColor != Theme.BgPanel)
		{
			color = ControlPaint.Light(((Control)this).BackColor, _down ? 0.05f : 0.2f);
		}
		GraphicsPath val = Theme.Rounded(rectangleF, num2);
		try
		{
			SolidBrush val2 = new SolidBrush(color);
			try
			{
				graphics.FillPath((Brush)(object)val2, val);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			if (((ButtonBase)this).FlatAppearance.BorderSize > 0)
			{
				Pen val3 = new Pen(((Control)this).Enabled ? ((ButtonBase)this).FlatAppearance.BorderColor : Theme.BorderDim, num);
				try
				{
					graphics.DrawPath(val3, val);
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (((Control)this).Focused && ShowFocusCues)
		{
			Pen val4 = new Pen(Theme.Cyan, num)
			{
				DashStyle = (DashStyle)2
			};
			try
			{
				GraphicsPath val5 = Theme.Rounded(RectangleF.Inflate(rectangleF, -3f * num, -3f * num), Math.Max(2f, num2 - 2f));
				try
				{
					graphics.DrawPath(val4, val5);
				}
				finally
				{
					((IDisposable)val5)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val4)?.Dispose();
			}
		}
		TextFormatFlags val6 = (TextFormatFlags)34852;
		ContentAlignment textAlign = ((ButtonBase)this).TextAlign;
		if ((int)textAlign <= 16)
		{
			if ((int)textAlign != 1)
			{
				if ((int)textAlign == 4)
				{
					goto IL_02a8;
				}
				if ((int)textAlign != 16)
				{
					goto IL_02b0;
				}
			}
			goto IL_02a0;
		}
		if ((int)textAlign != 64)
		{
			if ((int)textAlign == 256)
			{
				goto IL_02a0;
			}
			if ((int)textAlign != 1024)
			{
				goto IL_02b0;
			}
		}
		goto IL_02a8;
		IL_02a8:
		val6 = val6 | (TextFormatFlags)2;
		goto IL_02b6;
		IL_02b0:
		val6 = val6 | (TextFormatFlags)1;
		goto IL_02b6;
		IL_02a0:
		val6 = val6 | (TextFormatFlags)0;
		goto IL_02b6;
		IL_02b6:
		int num3 = (int)Math.Round((float)((Control)this).Height / 5f);
		if (TextRenderer.MeasureText((IDeviceContext)(object)graphics, ((Control)this).Text, ((Control)this).Font, Size.Empty, (TextFormatFlags)2080).Width > ((Control)this).Width - 2 * num3)
		{
			num3 = Math.Max(2, (int)Math.Ceiling(num * 2f));
		}
		Rectangle rectangle = new Rectangle(num3, 0, ((Control)this).Width - 2 * num3, ((Control)this).Height);
		TextRenderer.DrawText((IDeviceContext)(object)graphics, ((Control)this).Text, ((Control)this).Font, rectangle, ((Control)this).Enabled ? ((Control)this).ForeColor : Theme.TextDisabled, val6);
	}
}
