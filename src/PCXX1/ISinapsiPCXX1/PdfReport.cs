using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace ISinapsiPCXX1;

internal sealed class PdfReport
{
	public string Title = "";

	public string? PcName;

	public bool Landscape;

	public float FontSize = 8.5f;

	public Image? Logo;

	public string? Stamp;

	public Image? Picture;

	public string? Info;

	public string? FooterNote;

	private readonly List<string> _lines = new List<string>();

	private readonly List<Color?> _swatch = new List<Color?>();

	private readonly List<byte> _style = new List<byte>();

	private const string PageBreakMark = "\f";

	private const float A4W = 595.28f;

	private const float A4H = 841.89f;

	private const float Margin = 36f;

	private static readonly Encoding Win1252 = Encoding.GetEncoding(1252, new EncoderReplacementFallback("?"), new DecoderReplacementFallback("?"));

	public int CharsPerLine => (int)((PageW - 72f) / (FontSize * 0.6f));

	private float PageW
	{
		get
		{
			if (!Landscape)
			{
				return 595.28f;
			}
			return 841.89f;
		}
	}

	private float PageH
	{
		get
		{
			if (!Landscape)
			{
				return 841.89f;
			}
			return 595.28f;
		}
	}

	public void Add(string line)
	{
		_lines.Add(Simplify(line ?? ""));
		_swatch.Add(null);
		_style.Add(0);
	}

	public void AddHeading(string line)
	{
		_lines.Add(Simplify(line ?? ""));
		_swatch.Add(null);
		_style.Add(1);
	}

	public void PageBreak()
	{
		_lines.Add("\f");
		_swatch.Add(null);
		_style.Add(2);
	}

	public void AddColored(string line, Color color)
	{
		_lines.Add("   " + Simplify(line ?? ""));
		_swatch.Add(color);
		_style.Add(0);
	}

	internal static string Simplify(string s)
	{
		StringBuilder stringBuilder = new StringBuilder(s.Length);
		foreach (char c in s)
		{
			switch (c)
			{
			case '→':
				stringBuilder.Append("->");
				break;
			case '√':
			case '✓':
			case '✔':
				stringBuilder.Append("OK");
				break;
			case '×':
				stringBuilder.Append('x');
				break;
			case '▲':
			case '⚠':
				stringBuilder.Append('!');
				break;
			case '●':
				stringBuilder.Append('*');
				break;
			case '○':
				stringBuilder.Append('o');
				break;
			case '▸':
			case '►':
				stringBuilder.Append('>');
				break;
			case '▾':
				stringBuilder.Append('v');
				break;
			case '–':
			case '—':
				stringBuilder.Append(c);
				break;
			case '\u00a0':
			case '\u202f':
				stringBuilder.Append(' ');
				break;
			default:
				stringBuilder.Append(c);
				break;
			}
		}
		return stringBuilder.ToString();
	}

	public void AddRange(IEnumerable<string> lines)
	{
		foreach (string line in lines)
		{
			Add(line);
		}
	}

	public void Save(string path)
	{
		byte[] array = Build();
		using FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
		fileStream.Write(array, 0, array.Length);
	}

	public byte[] Build()
	{
		int charsPerLine = CharsPerLine;
		List<string> wrapped = new List<string>();
		List<Color?> wrappedColor = new List<Color?>();
		List<byte> wrappedStyle = new List<byte>();
		string text;
		try
		{
			text = Simplify((Info ?? Personalization.Line()).Trim());
		}
		catch
		{
			text = "";
		}
		List<string> list = new List<string>();
		List<Color?> srcSwatch = new List<Color?>();
		List<byte> srcStyle = new List<byte>();
		if (text.Length > 0)
		{
			list.Add(text);
			srcSwatch.Add(null);
			srcStyle.Add(0);
			list.Add("");
			srcSwatch.Add(null);
			srcStyle.Add(0);
		}
		list.AddRange(_lines);
		srcSwatch.AddRange(_swatch);
		srcStyle.AddRange(_style);
		int li;
		for (li = 0; li < list.Count; li++)
		{
			string text2 = list[li].Replace("\t", "    ").TrimEnd(new char[1] { '\r' });
			int startCount = wrapped.Count;
			if (srcStyle[li] == 2)
			{
				wrapped.Add("\f");
				Mark();
				continue;
			}
			if (text2.Length <= charsPerLine)
			{
				wrapped.Add(text2);
				Mark();
				continue;
			}
			bool flag = true;
			while (text2.Length > 0)
			{
				int num = (flag ? charsPerLine : (charsPerLine - 2));
				if (text2.Length <= num)
				{
					wrapped.Add(flag ? text2 : ("  " + text2));
					break;
				}
				int num2 = text2.LastIndexOf(' ', num);
				if (num2 < num / 2)
				{
					num2 = num;
				}
				wrapped.Add((flag ? "" : "  ") + text2.Substring(0, num2).TrimEnd(Array.Empty<char>()));
				text2 = text2.Substring(num2).TrimStart(Array.Empty<char>());
				flag = false;
			}
			Mark();
			void Mark()
			{
				while (wrappedColor.Count < wrapped.Count)
				{
					wrappedColor.Add((wrappedColor.Count == startCount) ? srcSwatch[li] : null);
				}
				while (wrappedStyle.Count < wrapped.Count)
				{
					wrappedStyle.Add(srcStyle[li]);
				}
			}
		}
		float num3 = FontSize * 1.25f;
		float num4 = PageH - 36f - 58f;
		float num5 = 36f + (string.IsNullOrWhiteSpace(FooterNote) ? 22f : 32f);
		int num6 = Math.Max(1, (int)((num4 - num5) / num3));
		int w;
		int h;
		byte[] array = EncodeRgb(Picture, 1800, out w, out h);
		float num7 = 0f;
		float num8 = 0f;
		if (array != null)
		{
			num7 = PageW - 72f;
			num8 = num7 * (float)h / (float)w;
			float num9 = (num4 - num5) * 0.55f;
			if (num8 > num9)
			{
				num7 = num7 * num9 / num8;
				num8 = num9;
			}
		}
		float num10 = ((array != null) ? (num4 - num8 - 10f) : num4);
		int num11 = Math.Max(1, (int)((num10 - num5) / num3));
		List<List<string>> list2 = new List<List<string>>();
		List<int> list3 = new List<int>();
		int num12 = 0;
		while (num12 < wrapped.Count)
		{
			int num13 = Math.Min((list2.Count == 0) ? num11 : num6, wrapped.Count - num12);
			int num14 = wrapped.IndexOf("\f", num12, num13);
			if (num14 >= 0)
			{
				num13 = num14 - num12;
			}
			if (num13 == 0 && num14 >= 0 && list2.Count > 0)
			{
				num12++;
				continue;
			}
			list3.Add(num12);
			list2.Add(wrapped.GetRange(num12, num13));
			num12 += num13;
			if (num14 >= 0)
			{
				num12++;
			}
		}
		if (list2.Count == 0)
		{
			list2.Add(new List<string>());
			list3.Add(0);
		}
		Dictionary<int, byte[]> dictionary = new Dictionary<int, byte[]>();
		int w2;
		int h2;
		byte[] array2 = EncodeLogo(Logo, out w2, out h2);
		int count = list2.Count;
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < count; i++)
		{
			stringBuilder.Append(8 + i * 2).Append(" 0 R ");
		}
		dictionary[1] = A("<< /Type /Catalog /Pages 2 0 R >>");
		dictionary[2] = A($"<< /Type /Pages /Kids [{stringBuilder.ToString().Trim()}] /Count {count} >>");
		dictionary[3] = A("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>");
		dictionary[4] = A("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>");
		dictionary[5] = A("<< /Type /Font /Subtype /Type1 /BaseFont /Courier /Encoding /WinAnsiEncoding >>");
		if (array2 != null)
		{
			dictionary[6] = Concat(A($"<< /Type /XObject /Subtype /Image /Width {w2} /Height {h2} /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /FlateDecode /Length {array2.Length} >>\nstream\n"), array2, A("\nendstream"));
		}
		else
		{
			dictionary[6] = A("null");
		}
		DateTime now = DateTime.Now;
		TimeSpan utcOffset = TimeZoneInfo.Local.GetUtcOffset(now);
		string text3 = now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture) + ((utcOffset < TimeSpan.Zero) ? "-" : "+") + utcOffset.ToString("hh", CultureInfo.InvariantCulture) + "'" + utcOffset.ToString("mm", CultureInfo.InvariantCulture) + "'";
		dictionary[7] = A("<< /Title " + Lit(Title) + " /Author " + Lit("iSINAPSi") + " /Creator " + Lit("iSINAPSi PCXX1 Pro " + AppPaths.Version) + " /Producer " + Lit("iSINAPSi PCXX1 (iSINAPSi · powered by Manuele overnext)") + " /CreationDate " + Lit("D:" + text3) + " >>");
		string text4 = now.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
		string text5 = ((PcName == null) ? "PC: (nome oscurato)" : ("PC: " + PcName));
		string text6;
		try
		{
			text6 = Simplify(Stamp ?? TechStamp.Current.Text());
		}
		catch
		{
			text6 = "";
		}
		if (text6.Length > 70)
		{
			text6 = text6.Substring(0, 70);
		}
		for (int j = 0; j < count; j++)
		{
			StringBuilder stringBuilder2 = new StringBuilder();
			float num15 = PageH - 36f;
			float num16 = 36f;
			if (array2 != null)
			{
				stringBuilder2.Append(F($"q 40 0 0 40 {36f} {num15 - 40f} cm /Im1 Do Q\n"));
				num16 = 86f;
			}
			stringBuilder2.Append("0.427 0.157 0.851 rg\n");
			stringBuilder2.Append(F(FormattableStringFactory.Create("BT /F2 14 Tf {0} {1} Td {2} Tj ET\n", num16, num15 - 14f, Lit("iSINAPSi PCXX1 Pro"))));
			stringBuilder2.Append("0.2 0.2 0.2 rg\n");
			stringBuilder2.Append(F(FormattableStringFactory.Create("BT /F1 9 Tf {0} {1} Td {2} Tj ET\n", num16, num15 - 27f, Lit("Versione " + AppPaths.Version + "  -  " + text4 + "  -  " + text5))));
			stringBuilder2.Append("0 0 0 rg\n");
			stringBuilder2.Append(F($"BT /F2 10.5 Tf {num16} {num15 - 41f} Td {Lit(Title)} Tj ET\n"));
			stringBuilder2.Append("0.753 0.149 0.827 RG 0.8 w\n");
			stringBuilder2.Append(F($"{36f} {num15 - 48f} m {PageW - 36f} {num15 - 48f} l S\n"));
			if (text6.Length > 0)
			{
				float num17 = (float)text6.Length * 4.8f + 10f;
				float num18 = PageW - 36f - num17;
				stringBuilder2.Append("0.427 0.157 0.851 RG 1 w\n");
				stringBuilder2.Append(F($"{num18} {num15 - 18f} {num17} 14 re S\n"));
				stringBuilder2.Append("0.357 0.129 0.714 rg\n");
				stringBuilder2.Append(F($"BT /F3 8 Tf {num18 + 5f} {num15 - 13.5f} Td {Lit(text6)} Tj ET\n"));
			}
			float num19 = num4;
			if (j == 0 && array != null)
			{
				stringBuilder2.Append(F($"q {num7} 0 0 {num8} {36f} {num4 + 4f - num8} cm /Im2 Do Q\n"));
				stringBuilder2.Append("0.6 0.6 0.6 RG 0.5 w\n");
				stringBuilder2.Append(F($"{36f} {num4 + 4f - num8} {num7} {num8} re S\n"));
				num19 = num10;
			}
			stringBuilder2.Append("0.1 0.1 0.1 rg\n");
			stringBuilder2.Append(F($"BT /F3 {FontSize} Tf {num3} TL {36f} {num19} Td\n"));
			for (int k = 0; k < list2[j].Count; k++)
			{
				stringBuilder2.Append(Lit((wrappedStyle[list3[j] + k] == 1) ? "" : list2[j][k])).Append(" '\n");
			}
			stringBuilder2.Append("ET\n");
			for (int l = 0; l < list2[j].Count; l++)
			{
				if (wrappedStyle[list3[j] + l] == 1)
				{
					float num20 = num19 - (float)(l + 1) * num3;
					stringBuilder2.Append("0.357 0.129 0.714 rg\n");
					stringBuilder2.Append(F($"BT /F2 {FontSize + 1.5f} Tf {36f} {num20} Td {Lit(list2[j][l])} Tj ET\n"));
					stringBuilder2.Append("0.753 0.149 0.827 RG 0.4 w\n").Append(F($"{36f} {num20 - 2.5f} m {PageW - 36f} {num20 - 2.5f} l S\n"));
					stringBuilder2.Append("0.1 0.1 0.1 rg\n");
				}
			}
			for (int m = 0; m < list2[j].Count; m++)
			{
				Color? color = wrappedColor[list3[j] + m];
				if (color.HasValue)
				{
					Color value = color.Value;
					float num21 = FontSize * 0.85f;
					float num22 = num19 - (float)(m + 1) * num3 - 1f;
					stringBuilder2.Append(F($"{(float)(int)value.R / 255f:0.###} {(float)(int)value.G / 255f:0.###} {(float)(int)value.B / 255f:0.###} rg {37f} {num22} {num21 * 1.3f} {num21} re f\n"));
					stringBuilder2.Append("0.3 0.3 0.3 RG 0.3 w\n").Append(F($"{37f} {num22} {num21 * 1.3f} {num21} re S\n"));
				}
			}
			stringBuilder2.Append("0.6 0.6 0.6 RG 0.5 w\n");
			stringBuilder2.Append(F($"{36f} {48f} m {PageW - 36f} {48f} l S\n"));
			stringBuilder2.Append("0.3 0.3 0.3 rg\n");
			stringBuilder2.Append(F(FormattableStringFactory.Create("BT /F1 8 Tf {0} {1} Td {2} Tj ET\n", 36f, 36f, Lit("iSINAPSi · powered by Manuele overnext"))));
			if (!string.IsNullOrWhiteSpace(FooterNote))
			{
				stringBuilder2.Append("0.6 0.1 0.1 rg\n").Append(F($"BT /F2 7.5 Tf {36f} {53f} Td {Lit(Simplify(FooterNote.Trim()))} Tj ET\n")).Append("0.3 0.3 0.3 rg\n");
			}
			string text7 = $"Pagina {j + 1} di {count}";
			stringBuilder2.Append(F($"BT /F3 8 Tf {PageW - 36f - (float)text7.Length * 4.8f} {36f} Td {Lit(text7)} Tj ET\n"));
			byte[] bytes = Win1252.GetBytes(stringBuilder2.ToString());
			int num23 = 8 + count * 2;
			string text8 = ((array2 != null || (j == 0 && array != null)) ? ("/XObject << " + ((array2 != null) ? "/Im1 6 0 R " : "") + ((j == 0 && array != null) ? $"/Im2 {num23} 0 R " : "") + ">> ") : "");
			dictionary[8 + j * 2] = A(F($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {PageW} {PageH}] /Resources << /Font << /F1 3 0 R /F2 4 0 R /F3 5 0 R >> {text8}/ProcSet [/PDF /Text /ImageC] >> /Contents {9 + j * 2} 0 R >>"));
			dictionary[9 + j * 2] = Concat(A($"<< /Length {bytes.Length} >>\nstream\n"), bytes, A("\nendstream"));
		}
		if (array != null)
		{
			dictionary[8 + count * 2] = Concat(A($"<< /Type /XObject /Subtype /Image /Width {w} /Height {h} /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /FlateDecode /Length {array.Length} >>\nstream\n"), array, A("\nendstream"));
		}
		MemoryStream ms = new MemoryStream();
		W(A("%PDF-1.4\n"));
		W(new byte[6] { 37, 226, 227, 207, 211, 10 });
		int num24 = 9 + (count - 1) * 2 + 1 + ((array != null) ? 1 : 0);
		long[] array3 = new long[num24];
		for (int n = 1; n < num24; n++)
		{
			array3[n] = ms.Position;
			W(A($"{n} 0 obj\n"));
			W(dictionary[n]);
			W(A("\nendobj\n"));
		}
		long position = ms.Position;
		StringBuilder stringBuilder3 = new StringBuilder();
		stringBuilder3.Append("xref\n0 ").Append(num24).Append('\n');
		stringBuilder3.Append("0000000000 65535 f \n");
		for (int num25 = 1; num25 < num24; num25++)
		{
			stringBuilder3.Append(array3[num25].ToString("D10", CultureInfo.InvariantCulture)).Append(" 00000 n \n");
		}
		stringBuilder3.Append($"trailer\n<< /Size {num24} /Root 1 0 R /Info 7 0 R >>\nstartxref\n{position}\n%%EOF\n");
		W(A(stringBuilder3.ToString()));
		return ms.ToArray();
		void W(byte[] b)
		{
			ms.Write(b, 0, b.Length);
		}
	}

	private static byte[] A(string s)
	{
		return Encoding.ASCII.GetBytes(s);
	}

	private static byte[] Concat(params byte[][] parts)
	{
		MemoryStream memoryStream = new MemoryStream();
		foreach (byte[] array in parts)
		{
			memoryStream.Write(array, 0, array.Length);
		}
		return memoryStream.ToArray();
	}

	private static string F(FormattableString s)
	{
		return s.ToString(CultureInfo.InvariantCulture);
	}

	internal static string Lit(string s)
	{
		byte[] bytes = Win1252.GetBytes(s ?? "");
		StringBuilder stringBuilder = new StringBuilder(bytes.Length + 2).Append('(');
		byte[] array = bytes;
		foreach (byte b in array)
		{
			switch (b)
			{
			case 40:
			case 41:
			case 92:
				stringBuilder.Append('\\').Append((char)b);
				break;
			default:
				stringBuilder.Append('\\').Append(Convert.ToString(b, 8).PadLeft(3, '0'));
				break;
			case 32:
			case 33:
			case 34:
			case 35:
			case 36:
			case 37:
			case 38:
			case 39:
			case 42:
			case 43:
			case 44:
			case 45:
			case 46:
			case 47:
			case 48:
			case 49:
			case 50:
			case 51:
			case 52:
			case 53:
			case 54:
			case 55:
			case 56:
			case 57:
			case 58:
			case 59:
			case 60:
			case 61:
			case 62:
			case 63:
			case 64:
			case 65:
			case 66:
			case 67:
			case 68:
			case 69:
			case 70:
			case 71:
			case 72:
			case 73:
			case 74:
			case 75:
			case 76:
			case 77:
			case 78:
			case 79:
			case 80:
			case 81:
			case 82:
			case 83:
			case 84:
			case 85:
			case 86:
			case 87:
			case 88:
			case 89:
			case 90:
			case 91:
			case 93:
			case 94:
			case 95:
			case 96:
			case 97:
			case 98:
			case 99:
			case 100:
			case 101:
			case 102:
			case 103:
			case 104:
			case 105:
			case 106:
			case 107:
			case 108:
			case 109:
			case 110:
			case 111:
			case 112:
			case 113:
			case 114:
			case 115:
			case 116:
			case 117:
			case 118:
			case 119:
			case 120:
			case 121:
			case 122:
			case 123:
			case 124:
			case 125:
			case 126:
				stringBuilder.Append((char)b);
				break;
			}
		}
		return stringBuilder.Append(')').ToString();
	}

	internal static byte[]? EncodeRgb(Image? img, int maxW, out int w, out int h)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		w = (h = 0);
		if (img == null || img.Width < 1 || img.Height < 1)
		{
			return null;
		}
		try
		{
			float num = Math.Min(1f, (float)maxW / (float)img.Width);
			int num2 = Math.Max(1, (int)((float)img.Width * num));
			int num3 = Math.Max(1, (int)((float)img.Height * num));
			Bitmap val = new Bitmap(num2, num3, (PixelFormat)137224);
			try
			{
				Graphics val2 = Graphics.FromImage((Image)(object)val);
				try
				{
					val2.Clear(Color.White);
					val2.InterpolationMode = (InterpolationMode)7;
					val2.DrawImage(img, 0, 0, num2, num3);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
				BitmapData val3 = val.LockBits(new Rectangle(0, 0, num2, num3), (ImageLockMode)1, (PixelFormat)137224);
				byte[] array = new byte[Math.Abs(val3.Stride)];
				byte[] array2 = new byte[num2 * num3 * 3];
				try
				{
					for (int i = 0; i < num3; i++)
					{
						Marshal.Copy(val3.Scan0 + i * val3.Stride, array, 0, array.Length);
						for (int j = 0; j < num2; j++)
						{
							int num4 = (i * num2 + j) * 3;
							array2[num4] = array[j * 3 + 2];
							array2[num4 + 1] = array[j * 3 + 1];
							array2[num4 + 2] = array[j * 3];
						}
					}
				}
				finally
				{
					val.UnlockBits(val3);
				}
				w = num2;
				h = num3;
				return Zlib(array2);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch
		{
			w = (h = 0);
			return null;
		}
	}

	private static byte[]? EncodeLogo(Image? img, out int w, out int h)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		w = (h = 0);
		if (img == null)
		{
			return null;
		}
		try
		{
			Bitmap val = new Bitmap(96, 96, (PixelFormat)137224);
			try
			{
				Graphics val2 = Graphics.FromImage((Image)(object)val);
				try
				{
					val2.Clear(Color.White);
					val2.InterpolationMode = (InterpolationMode)7;
					float num = Math.Min(96f / (float)img.Width, 96f / (float)img.Height);
					float num2 = (float)img.Width * num;
					float num3 = (float)img.Height * num;
					val2.DrawImage(img, (96f - num2) / 2f, (96f - num3) / 2f, num2, num3);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
				byte[] array = new byte[27648];
				int num4 = 0;
				for (int i = 0; i < 96; i++)
				{
					for (int j = 0; j < 96; j++)
					{
						Color pixel = val.GetPixel(j, i);
						array[num4++] = pixel.R;
						array[num4++] = pixel.G;
						array[num4++] = pixel.B;
					}
				}
				w = (h = 96);
				return Zlib(array);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch
		{
			w = (h = 0);
			return null;
		}
	}

	internal static byte[] Zlib(byte[] data)
	{
		MemoryStream memoryStream = new MemoryStream();
		memoryStream.WriteByte(120);
		memoryStream.WriteByte(156);
		using (DeflateStream deflateStream = new DeflateStream(memoryStream, CompressionMode.Compress, leaveOpen: true))
		{
			deflateStream.Write(data, 0, data.Length);
		}
		uint num = 1u;
		uint num2 = 0u;
		foreach (byte b in data)
		{
			num = (num + b) % 65521;
			num2 = (num2 + num) % 65521;
		}
		uint num3 = (num2 << 16) | num;
		memoryStream.WriteByte((byte)(num3 >> 24));
		memoryStream.WriteByte((byte)(num3 >> 16));
		memoryStream.WriteByte((byte)(num3 >> 8));
		memoryStream.WriteByte((byte)num3);
		return memoryStream.ToArray();
	}
}
