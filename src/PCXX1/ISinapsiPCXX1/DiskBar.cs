using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class DiskBar : Control
{
	public double UsedFraction { get; private set; }

	public string Caption { get; private set; } = "";


	public DiskBar()
	{
		SetStyle((ControlStyles)139282, true);
		((Control)this).Height = 44;
		((Control)this).Width = 300;
		((Control)this).ForeColor = Theme.Text;
		((Control)this).BackColor = Theme.BgPanel;
	}

	public void UpdateDrive(DriveInfo? d)
	{
		if (d == null)
		{
			UsedFraction = 0.0;
			Caption = "Unità di sistema non disponibile";
			((Control)this).Invalidate();
			return;
		}
		try
		{
			long totalSize = d.TotalSize;
			long availableFreeSpace = d.AvailableFreeSpace;
			UsedFraction = ((totalSize > 0) ? (1.0 - (double)availableFreeSpace / (double)totalSize) : 0.0);
			string text = d.Name.TrimEnd(new char[1] { '\\' });
			Caption = $"Disco {text}  {DiskSpace.Fmt(availableFreeSpace)} liberi su {DiskSpace.Fmt(totalSize)}  ({UsedFraction * 100.0:N0}% usato)";
		}
		catch (Exception ex)
		{
			Caption = "Spazio disco non leggibile: " + ex.Message;
		}
		((Control)this).Invalidate();
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected O, but got Unknown
		Graphics graphics = e.Graphics;
		graphics.Clear(((Control)this).BackColor);
		Font val = new Font("Segoe UI", 9f);
		try
		{
			SolidBrush val2 = new SolidBrush(((Control)this).ForeColor);
			try
			{
				graphics.DrawString(Caption, val, (Brush)(object)val2, 0f, 0f);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		Rectangle rectangle = new Rectangle(0, ((Control)this).Height - 16, ((Control)this).Width - 1, 12);
		SolidBrush val3 = new SolidBrush(Theme.BgInput);
		try
		{
			graphics.FillRectangle((Brush)(object)val3, rectangle);
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
		Color obj = ((UsedFraction >= 0.95) ? Theme.Err : ((UsedFraction >= 0.85) ? Theme.Warn : Theme.Accent));
		Rectangle rectangle2 = new Rectangle(rectangle.X, rectangle.Y, (int)((double)rectangle.Width * Math.Max(0.0, Math.Min(1.0, UsedFraction))), rectangle.Height);
		SolidBrush val4 = new SolidBrush(obj);
		try
		{
			graphics.FillRectangle((Brush)(object)val4, rectangle2);
		}
		finally
		{
			((IDisposable)val4)?.Dispose();
		}
		Pen val5 = new Pen(Theme.Border);
		try
		{
			graphics.DrawRectangle(val5, rectangle);
		}
		finally
		{
			((IDisposable)val5)?.Dispose();
		}
	}
}
