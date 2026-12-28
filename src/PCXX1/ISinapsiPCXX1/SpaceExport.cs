using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Linq;

namespace ISinapsiPCXX1;

internal static class SpaceExport
{
	internal sealed class Row
	{
		public string Number = "";

		public int Depth;

		public SpaceNode Node;

		public double Percent;

		public string ColorExt = "";

		public Color Color;
	}

	internal static string DominantExt(SpaceNode n)
	{
		if (!n.IsDir)
		{
			return n.Ext;
		}
		string text = "";
		long num = -1L;
		foreach (IGrouping<string, SpaceNode> item in from f in n.AllFiles()
			group f by f.Ext)
		{
			long num2 = item.Sum((SpaceNode f) => f.Size);
			if (num2 > num || (num2 == num && string.CompareOrdinal(item.Key, text) < 0))
			{
				text = item.Key;
				num = num2;
			}
		}
		return text;
	}

	internal static List<Row> Represented(SpaceNode root, Func<string, Color> colorOfExt, int maxTop = 30, int maxSub = 3)
	{
		List<Row> list = new List<Row>();
		long num = Math.Max(1L, root.Size);
		int num2 = 0;
		foreach (SpaceNode item in (from c in root.Children
			where c.Size > 0
			orderby c.Size descending
			select c).ThenBy<SpaceNode, string>((SpaceNode c) => c.Name, StringComparer.OrdinalIgnoreCase).Take(maxTop))
		{
			num2++;
			string text = DominantExt(item);
			list.Add(new Row
			{
				Number = num2.ToString(CultureInfo.InvariantCulture),
				Depth = 0,
				Node = item,
				Percent = 100.0 * (double)item.Size / (double)num,
				ColorExt = text,
				Color = colorOfExt(text)
			});
			if (!item.IsDir)
			{
				continue;
			}
			int num3 = 0;
			foreach (SpaceNode item2 in (from c in item.Children
				where c.Size > 0
				orderby c.Size descending
				select c).ThenBy<SpaceNode, string>((SpaceNode c) => c.Name, StringComparer.OrdinalIgnoreCase).Take(maxSub))
			{
				num3++;
				string text2 = DominantExt(item2);
				list.Add(new Row
				{
					Number = num2 + "." + num3,
					Depth = 1,
					Node = item2,
					Percent = 100.0 * (double)item2.Size / (double)num,
					ColorExt = text2,
					Color = colorOfExt(text2)
				});
			}
		}
		return list;
	}

	internal static string Pct(double p)
	{
		return p.ToString((p < 10.0) ? "0.0" : "0", CultureInfo.GetCultureInfo("it-IT")) + " %";
	}

	internal static string ExtLabel(string ext)
	{
		if (!(ext == ""))
		{
			return ext;
		}
		return "(nessuna)";
	}

	internal static string Line(Row r, int pathWidth = 52)
	{
		string text = ((r.Depth == 0) ? (r.Number + ". ") : ("   " + r.Number + " ")) + ((r.Depth == 0) ? r.Node.Path : r.Node.Name) + (r.Node.IsDir ? "\\" : "");
		if (text.Length > pathWidth)
		{
			text = text.Substring(0, pathWidth - 1) + "…";
		}
		return $"{text.PadRight(pathWidth)} {SpaceScanner.Human(r.Node.Size),10} {Pct(r.Percent),7} {r.Node.Files,9:N0}  {ExtLabel(r.ColorExt)} ({FileTypes.CategoryOf(r.ColorExt)})";
	}

	internal static string Csv(IEnumerable<Row> rows)
	{
		return CsvText.Csv(new string[11]
		{
			"N.", "Livello", "Percorso", "Tipo", "Byte", "Dimensione", "Percentuale", "File", "Estensione prevalente", "Categoria",
			"Colore legenda"
		}, rows.Select((Func<Row, IEnumerable<string>>)((Row r) => new string[11]
		{
			r.Number,
			r.Depth.ToString(),
			r.Node.Path,
			r.Node.IsDir ? "cartella" : "file",
			r.Node.Size.ToString(CultureInfo.InvariantCulture),
			SpaceScanner.Human(r.Node.Size),
			r.Percent.ToString("0.00", CultureInfo.InvariantCulture),
			r.Node.Files.ToString(CultureInfo.InvariantCulture),
			ExtLabel(r.ColorExt),
			FileTypes.CategoryOf(r.ColorExt),
			$"#{r.Color.R:X2}{r.Color.G:X2}{r.Color.B:X2}"
		})));
	}

	internal static PdfReport BuildPdf(SpaceNode root, SpaceStats? st, Image treemap, List<FileTypes.TypeStat> exts, List<Row> rows, string? pcName, Image? logo)
	{
		PdfReport pdfReport = new PdfReport
		{
			Title = "Analisi spazio - " + root.Path,
			PcName = pcName,
			Logo = logo,
			Picture = treemap,
			FontSize = 7.5f
		};
		pdfReport.Add($"Analizzato: {root.Path}   Totale: {SpaceScanner.Human(root.Size)}   File: {root.Files:N0}" + ((st != null) ? $"   Cartelle: {st.Dirs:N0}   Durata: {ScanProgress.Clock(st.Elapsed)}" : "") + ((st != null && st.Cancelled) ? "   (analisi interrotta: dati parziali)" : ""));
		if (st != null && st.Denied > 0)
		{
			pdfReport.Add($"Cartelle senza accesso (non conteggiate): {st.Denied}");
		}
		pdfReport.Add("I numeri sull'immagine corrispondono alle righe 1, 2, 3... dell'elenco. Il colore indica il tipo di file prevalente.");
		pdfReport.Add("");
		pdfReport.Add("LEGENDA DEI COLORI (tipi di file per spazio occupato)");
		foreach (FileTypes.TypeStat item in exts.Take(16))
		{
			pdfReport.AddColored($"{ExtLabel(item.Ext),-12} {item.Category,-26} {SpaceScanner.Human(item.Bytes),10} {Pct((root.Size > 0) ? (100.0 * (double)item.Bytes / (double)root.Size) : 0.0),7} {item.Files,9:N0} file", item.Color);
		}
		pdfReport.AddColored(string.Format("{0,-12} {1,-26}", "cartelle", "area senza file visibili"), FileTypes.Folder);
		pdfReport.Add("");
		pdfReport.Add("SPAZI RAPPRESENTATI");
		pdfReport.Add("   " + string.Format("{0,-52} {1,10} {2,7} {3,9}  Colore (tipo prevalente)", "Percorso", "Dimensione", "%", "File"));
		foreach (Row row in rows)
		{
			pdfReport.AddColored(Line(row), row.Color);
		}
		return pdfReport;
	}

	internal static Bitmap Render(SpaceNode root, Func<SpaceNode, Color> colorOf, List<Row> rows, int w = 1600, int h = 1000)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Expected O, but got Unknown
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Expected O, but got Unknown
		Bitmap val = new Bitmap(w, h, (PixelFormat)137224);
		Dictionary<SpaceNode, RectangleF> dictionary = new Dictionary<SpaceNode, RectangleF>();
		List<Treemap.Leaf> list = Treemap.Build(root, new RectangleF(0f, 0f, w, h), 2f, 64, dictionary);
		Graphics val2 = Graphics.FromImage((Image)(object)val);
		try
		{
			val2.Clear(Color.White);
			val2.SmoothingMode = (SmoothingMode)3;
			foreach (Treemap.Leaf item in list)
			{
				TreemapView.Cushion(val2, item.Rect, colorOf(item.Node));
			}
			val2.SmoothingMode = (SmoothingMode)4;
			val2.TextRenderingHint = (TextRenderingHint)3;
			Font val3 = new Font("Segoe UI", 15f, (FontStyle)1, (GraphicsUnit)2);
			try
			{
				Pen val4 = new Pen(Color.White, 3f);
				try
				{
					foreach (Row item2 in rows.Where((Row x) => x.Depth == 0))
					{
						if (!dictionary.TryGetValue(item2.Node, out var value))
						{
							continue;
						}
						val2.DrawRectangle(val4, value.X + 1f, value.Y + 1f, Math.Max(1f, value.Width - 2f), Math.Max(1f, value.Height - 2f));
						if (!(value.Width < 34f) && !(value.Height < 24f))
						{
							string text = item2.Number + ((value.Width > 140f && value.Height > 40f) ? ("  " + item2.Node.Name) : "");
							SizeF sizeF = val2.MeasureString(text, val3);
							if (sizeF.Width > value.Width - 8f)
							{
								text = item2.Number;
								sizeF = val2.MeasureString(text, val3);
							}
							RectangleF rectangleF = new RectangleF(value.X + 5f, value.Y + 5f, sizeF.Width + 8f, sizeF.Height + 2f);
							SolidBrush val5 = new SolidBrush(Color.FromArgb(205, 15, 23, 42));
							try
							{
								val2.FillRectangle((Brush)(object)val5, rectangleF);
							}
							finally
							{
								((IDisposable)val5)?.Dispose();
							}
							SolidBrush val6 = new SolidBrush(Color.White);
							try
							{
								val2.DrawString(text, val3, (Brush)(object)val6, rectangleF.X + 4f, rectangleF.Y + 1f);
							}
							finally
							{
								((IDisposable)val6)?.Dispose();
							}
						}
					}
					return val;
				}
				finally
				{
					((IDisposable)val4)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public static ExportData Data(SpaceNode root, SpaceStats? st, List<Row> rows)
	{
		ExportData exportData = new ExportData();
		exportData.Title = "Analisi spazio - " + root.Path;
		exportData.Outcome = ((st == null) ? "" : ((st.Cancelled ? "Annullato dopo " : "Completato in ") + ScanProgress.Clock(st.Elapsed)));
		exportData.Summary.Add($"Totale: {SpaceScanner.Human(root.Size)} · {root.Files:N0} file");
		exportData.Columns = new string[7] { "N.", "Percorso", "Dimensione", "%", "File", "Tipo prevalente", "Colore legenda" };
		exportData.Rows = rows.Select((Row r) => new string[7]
		{
			r.Number,
			r.Node.Path,
			SpaceScanner.Human(r.Node.Size),
			Pct(r.Percent),
			r.Node.Files.ToString("N0"),
			ExtLabel(r.ColorExt) + " (" + FileTypes.CategoryOf(r.ColorExt) + ")",
			$"#{r.Color.R:X2}{r.Color.G:X2}{r.Color.B:X2}"
		}).ToList();
		return exportData;
	}

	public static void SavePng(Bitmap bmp, string path)
	{
		using FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
		((Image)bmp).Save((Stream)fileStream, ImageFormat.Png);
	}
}
