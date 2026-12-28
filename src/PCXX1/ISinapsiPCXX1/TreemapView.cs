using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class TreemapView : Control
{
	private SpaceNode? _root;

	private Dictionary<string, Color> _colors = new Dictionary<string, Color>();

	private List<Treemap.Leaf> _leaves = new List<Treemap.Leaf>();

	private readonly Dictionary<SpaceNode, RectangleF> _rects = new Dictionary<SpaceNode, RectangleF>();

	private Bitmap? _cache;

	private readonly ToolTip _tip = new ToolTip
	{
		InitialDelay = 300,
		ReshowDelay = 100
	};

	private SpaceNode? _hover;

	public HashSet<SpaceNode> Selected = new HashSet<SpaceNode>();

	public SpaceNode? Focused;

	public event Action<SpaceNode, bool>? NodeClicked;

	public TreemapView()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		DoubleBuffered = true;
		((Control)this).BackColor = Theme.BgInput;
		SetStyle((ControlStyles)139282, true);
	}

	public void SetData(SpaceNode? root, Dictionary<string, Color> colors)
	{
		_root = root;
		_colors = colors;
		Rebuild();
	}

	public void Rebuild()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		Bitmap? cache = _cache;
		if (cache != null)
		{
			((Image)cache).Dispose();
		}
		_cache = null;
		_rects.Clear();
		_leaves.Clear();
		if (_root == null || ((Control)this).Width < 10 || ((Control)this).Height < 10)
		{
			((Control)this).Invalidate();
			return;
		}
		_leaves = Treemap.Build(_root, new RectangleF(0f, 0f, ((Control)this).Width, ((Control)this).Height), 3f, 64, _rects);
		_cache = new Bitmap(((Control)this).Width, ((Control)this).Height);
		Graphics val = Graphics.FromImage((Image)(object)_cache);
		try
		{
			val.Clear(Theme.BgInput);
			val.SmoothingMode = (SmoothingMode)3;
			foreach (Treemap.Leaf leaf in _leaves)
			{
				Cushion(val, leaf.Rect, ColorOf(leaf.Node));
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		((Control)this).Invalidate();
	}

	public Color ColorOf(SpaceNode n)
	{
		if (!n.IsDir)
		{
			if (!_colors.TryGetValue(n.Ext, out var value))
			{
				return FileTypes.Other;
			}
			return value;
		}
		return FileTypes.Folder;
	}

	internal static void Cushion(Graphics g, RectangleF r, Color c)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected O, but got Unknown
		if (r.Width < 1f || r.Height < 1f)
		{
			return;
		}
		Color color = ControlPaint.Light(c, 0.55f);
		Color color2 = ControlPaint.Dark(c, 0.35f);
		LinearGradientBrush val = new LinearGradientBrush(new RectangleF(r.X, r.Y, Math.Max(1f, r.Width), Math.Max(1f, r.Height)), color, color2, 45f);
		try
		{
			ColorBlend val2 = new ColorBlend();
			val2.Colors = new Color[3] { color, c, color2 };
			val2.Positions = new float[3] { 0f, 0.45f, 1f };
			ColorBlend interpolationColors = val2;
			val.InterpolationColors = interpolationColors;
			g.FillRectangle((Brush)(object)val, r);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (!(r.Width > 4f) || !(r.Height > 4f))
		{
			return;
		}
		Pen val3 = new Pen(Color.FromArgb(70, 0, 0, 0));
		try
		{
			g.DrawRectangle(val3, r.X, r.Y, r.Width - 1f, r.Height - 1f);
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
	}

	protected override void OnResize(EventArgs e)
	{
		base.OnResize(e);
		Rebuild();
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected O, but got Unknown
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Expected O, but got Unknown
		if (_cache != null)
		{
			e.Graphics.DrawImageUnscaled((Image)(object)_cache, 0, 0);
			foreach (SpaceNode item in Selected)
			{
				if (_rects.TryGetValue(item, out var value))
				{
					Pen val = new Pen(Color.White, 3f);
					try
					{
						e.Graphics.DrawRectangle(val, value.X + 1f, value.Y + 1f, Math.Max(1f, value.Width - 3f), Math.Max(1f, value.Height - 3f));
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
					Pen val2 = new Pen(Color.Black, 1f)
					{
						DashStyle = (DashStyle)2
					};
					try
					{
						e.Graphics.DrawRectangle(val2, value.X + 1f, value.Y + 1f, Math.Max(1f, value.Width - 3f), Math.Max(1f, value.Height - 3f));
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
			}
			if (Focused != null && _rects.TryGetValue(Focused, out var value2))
			{
				Pen val3 = new Pen(Theme.LogoGreen, 2f);
				try
				{
					e.Graphics.DrawRectangle(val3, value2.X + 1f, value2.Y + 1f, Math.Max(1f, value2.Width - 2f), Math.Max(1f, value2.Height - 2f));
					return;
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			return;
		}
		SolidBrush val4 = new SolidBrush(Theme.TextDim);
		try
		{
			e.Graphics.DrawString("Scegli un'unità o una cartella e premi «Analizza».", ((Control)this).Font, (Brush)(object)val4, 12f, 12f);
		}
		finally
		{
			((IDisposable)val4)?.Dispose();
		}
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		base.OnMouseMove(e);
		Treemap.Leaf leaf = Treemap.Hit(_leaves, e.Location);
		if (leaf?.Node != _hover)
		{
			_hover = leaf?.Node;
			if (_hover != null)
			{
				_tip.SetToolTip((Control)(object)this, _hover.Path + "\n" + SpaceScanner.Human(_hover.Size) + (_hover.IsDir ? $" · {_hover.Files} file" : (" · " + FileTypes.CategoryOf(_hover.Ext))));
			}
		}
	}

	protected override void OnMouseClick(MouseEventArgs e)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		base.OnMouseClick(e);
		Treemap.Leaf leaf = Treemap.Hit(_leaves, e.Location);
		if (leaf != null)
		{
			this.NodeClicked?.Invoke(leaf.Node, ((int)Control.ModifierKeys & 0x20000) > 0);
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			Bitmap? cache = _cache;
			if (cache != null)
			{
				((Image)cache).Dispose();
			}
			((Component)(object)_tip).Dispose();
		}
		base.Dispose(disposing);
	}
}
