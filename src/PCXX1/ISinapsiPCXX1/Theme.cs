using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal static class Theme
{
	public static readonly Color BgApp = Color.FromArgb(15, 23, 42);

	public static readonly Color BgPanel = Color.FromArgb(17, 24, 39);

	public static readonly Color BgButton = Color.FromArgb(30, 41, 59);

	public static readonly Color BgButtonHover = Color.FromArgb(51, 65, 85);

	public static readonly Color BgButtonDown = Color.FromArgb(71, 85, 105);

	public static readonly Color BgDisabled = Color.FromArgb(23, 32, 51);

	public static readonly Color BgInput = Color.FromArgb(11, 18, 32);

	public static readonly Color Magenta = Color.FromArgb(14, 165, 233);

	public static readonly Color MagentaText = Color.FromArgb(56, 189, 248);

	public static readonly Color Cyan = Color.FromArgb(14, 165, 233);

	public static readonly Color Green = Color.FromArgb(74, 222, 128);

	public static readonly Color IconPurple = Color.FromArgb(109, 40, 217);

	public static readonly Color LogoGreen = Color.FromArgb(176, 255, 0);

	public static readonly Color Gold = Color.FromArgb(251, 191, 36);

	public static readonly Color Yellow = Color.FromArgb(255, 212, 0);

	public static readonly Color Matrix = Color.FromArgb(0, 255, 65);

	public static readonly Color MatrixBg = Color.Black;

	public static readonly Color Border = Color.FromArgb(51, 65, 85);

	public static readonly Color BorderDim = Color.FromArgb(51, 65, 85);

	public static readonly Color BorderDanger = Color.FromArgb(120, 85, 20);

	public static readonly Color Accent = Color.FromArgb(56, 189, 248);

	public static readonly Color NavActive = LogoGreen;

	public static readonly Color NavActiveText = Color.FromArgb(8, 47, 73);

	public static readonly Color Warn = Color.FromArgb(245, 158, 11);

	public static readonly Color Text = Color.FromArgb(226, 232, 240);

	public static readonly Color TextDim = Color.FromArgb(148, 163, 184);

	public static readonly Color TextDisabled = Color.FromArgb(138, 153, 173);

	public static readonly Color Ok = Green;

	public static readonly Color Err = Color.FromArgb(248, 113, 113);

	public static readonly Color Cmd = Color.FromArgb(103, 232, 249);

	public static double ContrastRatio(Color a, Color b)
	{
		double val = L(a);
		double val2 = L(b);
		return (Math.Max(val, val2) + 0.05) / (Math.Min(val, val2) + 0.05);
		static double Ch(int v)
		{
			double num = (double)v / 255.0;
			if (!(num <= 0.03928))
			{
				return Math.Pow((num + 0.055) / 1.055, 2.4);
			}
			return num / 12.92;
		}
		static double L(Color c)
		{
			return 0.2126 * Ch(c.R) + 0.7152 * Ch(c.G) + 0.0722 * Ch(c.B);
		}
	}

	public static Button Button(string text, int width, int height = 34, bool danger = false)
	{
		NeonButton neonButton = new NeonButton();
		((Control)neonButton).Text = text;
		((Control)neonButton).Width = width;
		((Control)neonButton).Height = height;
		((ButtonBase)neonButton).FlatStyle = (FlatStyle)0;
		((Control)neonButton).BackColor = BgButton;
		((Control)neonButton).ForeColor = Text;
		((Control)neonButton).Cursor = Cursors.Hand;
		((ButtonBase)neonButton).UseVisualStyleBackColor = false;
		((ButtonBase)neonButton).FlatAppearance.BorderSize = 1;
		((ButtonBase)neonButton).FlatAppearance.BorderColor = (danger ? BorderDanger : Border);
		((ButtonBase)neonButton).FlatAppearance.MouseOverBackColor = BgButtonHover;
		((ButtonBase)neonButton).FlatAppearance.MouseDownBackColor = BgButtonDown;
		return (Button)(object)neonButton;
	}

	public static TextBox Input(int width)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		return new TextBox
		{
			Width = width,
			BackColor = BgInput,
			ForeColor = Text,
			BorderStyle = (BorderStyle)1
		};
	}

	internal static GraphicsPath Rounded(RectangleF r, float radius)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		GraphicsPath val = new GraphicsPath();
		float num = Math.Max(1f, Math.Min(radius * 2f, Math.Min(r.Width, r.Height)));
		val.AddArc(r.X, r.Y, num, num, 180f, 90f);
		val.AddArc(r.Right - num, r.Y, num, num, 270f, 90f);
		val.AddArc(r.Right - num, r.Bottom - num, num, num, 0f, 90f);
		val.AddArc(r.X, r.Bottom - num, num, num, 90f, 90f);
		val.CloseFigure();
		return val;
	}
}
