using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal static class ExportService
{
	public const string Filter = "Documento PDF (*.pdf)|*.pdf|Pagina HTML (*.html)|*.html|CSV per Excel (*.csv)|*.csv";

	public static readonly string[] Extensions = new string[3] { ".pdf", ".html", ".csv" };

	public static Func<string?> PcName = () => Environment.MachineName;

	public static Func<Image?> Logo = () => (Image?)null;

	public static string Csv(ExportData d)
	{
		StringBuilder stringBuilder = new StringBuilder();
		List<string[]> list = new List<string[]>();
		list.Add(new string[2]
		{
			"Prodotto",
			"iSINAPSi PCXX1 Pro " + AppPaths.Version
		});
		list.Add(new string[2] { "Operazione", d.Title });
		list.Add(new string[2]
		{
			"Data",
			d.When.ToString("dd/MM/yyyy HH:mm:ss")
		});
		List<string[]> list2 = list;
		if (d.Outcome != "")
		{
			list2.Add(new string[2] { "Esito", d.Outcome });
		}
		list2.AddRange(Personalization.CsvRows());
		string text = d.StampText();
		if (text != "")
		{
			list2.Add(new string[2] { "Timbro", text });
		}
		foreach (string item in d.Summary)
		{
			list2.Add(new string[2] { "Riepilogo", item });
		}
		list2.Add(new string[2] { "Firma", "iSINAPSi · powered by Manuele overnext" });
		stringBuilder.Append(CsvText.Csv(new string[2] { "Campo", "Valore" }, list2)).Append("\r\n");
		if (d.Columns != null)
		{
			stringBuilder.Append(CsvText.Csv(d.Columns, d.Rows)).Append("\r\n");
		}
		if (d.Lines.Count > 0)
		{
			stringBuilder.Append(CsvText.Csv(new string[2] { "Livello", "Registro" }, d.Lines.Select<(string, string), string[]>(((string Text, string Level) l) => new string[2] { l.Level, l.Text })));
		}
		return stringBuilder.ToString();
	}

	public static string H(string s)
	{
		return (s ?? "").Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;")
			.Replace("\"", "&quot;");
	}

	public static string Html(ExportData d)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<!DOCTYPE html>\n<html lang=\"it\"><head><meta charset=\"utf-8\"><title>").Append(H(d.Title)).Append("</title><style>")
			.Append("body{font-family:Segoe UI,Arial,sans-serif;margin:24px;color:#111}h1{font-size:20px;margin:0}.sub{color:#555;font-size:12px}")
			.Append(".stamp{display:inline-block;border:1px solid #c0c;color:#606;padding:2px 8px;font:12px Consolas,monospace;margin-top:6px}")
			.Append("table{border-collapse:collapse;margin-top:12px;font-size:12px}td,th{border:1px solid #ccc;padding:3px 6px;text-align:left}th{background:#eee}")
			.Append("pre{font:12px Consolas,monospace;background:#f6f6f6;padding:8px}.errore{color:#b00}.avviso{color:#a60}.ok{color:#070}footer{margin-top:20px;color:#555;font-size:12px}")
			.Append("</style></head><body>\n<header><h1>")
			.Append(H("iSINAPSi PCXX1 Pro"))
			.Append(" - ")
			.Append(H(d.Title))
			.Append("</h1>")
			.Append("<div class=\"sub\">Versione ")
			.Append(H(AppPaths.Version))
			.Append(" · ")
			.Append(d.When.ToString("dd/MM/yyyy HH:mm"))
			.Append((d.Outcome != "") ? (" · " + H(d.Outcome)) : "")
			.Append("</div>");
		string text = Personalization.Line();
		if (text != "")
		{
			stringBuilder.Append("<div class=\"sub info\">").Append(H(text)).Append("</div>");
		}
		string text2 = d.StampText();
		if (text2 != "")
		{
			stringBuilder.Append("<div class=\"stamp\">").Append(H(text2)).Append("</div>");
		}
		stringBuilder.Append("</header>\n");
		if (d.Summary.Count > 0)
		{
			stringBuilder.Append("<ul>");
			foreach (string item in d.Summary)
			{
				stringBuilder.Append("<li>").Append(H(item)).Append("</li>");
			}
			stringBuilder.Append("</ul>\n");
		}
		if (d.Columns != null)
		{
			stringBuilder.Append("<table><tr>");
			string[] columns = d.Columns;
			foreach (string s in columns)
			{
				stringBuilder.Append("<th>").Append(H(s)).Append("</th>");
			}
			stringBuilder.Append("</tr>\n");
			foreach (string[] row in d.Rows)
			{
				stringBuilder.Append("<tr>");
				columns = row;
				foreach (string s2 in columns)
				{
					stringBuilder.Append("<td>").Append(H(s2)).Append("</td>");
				}
				stringBuilder.Append("</tr>\n");
			}
			stringBuilder.Append("</table>\n");
		}
		if (d.Lines.Count > 0)
		{
			stringBuilder.Append("<pre>");
			foreach (var line in d.Lines)
			{
				stringBuilder.Append((line.Level == "info" || line.Level == "") ? H(line.Text) : ("<span class=\"" + H(line.Level) + "\">" + H(line.Text) + "</span>")).Append('\n');
			}
			stringBuilder.Append("</pre>\n");
		}
		stringBuilder.Append("<footer>").Append(H("iSINAPSi · powered by Manuele overnext")).Append("</footer>\n</body></html>\n");
		return stringBuilder.ToString();
	}

	public static PdfReport Pdf(ExportData d, string? pcName, Image? logo)
	{
		PdfReport pdfReport = new PdfReport
		{
			Title = d.Title,
			PcName = pcName,
			Logo = logo,
			Stamp = d.StampText()
		};
		if (d.Outcome != "")
		{
			pdfReport.Add("Esito: " + d.Outcome);
		}
		foreach (string item in d.Summary)
		{
			pdfReport.Add(item);
		}
		if (d.Outcome != "" || d.Summary.Count > 0)
		{
			pdfReport.Add("");
		}
		if (d.Columns != null)
		{
			pdfReport.Landscape = d.Columns.Length > 5;
			pdfReport.FontSize = 7.5f;
			pdfReport.Add(string.Join(" | ", d.Columns));
			pdfReport.Add(new string('-', Math.Min(pdfReport.CharsPerLine, 140)));
			foreach (string[] row in d.Rows)
			{
				pdfReport.Add(string.Join(" | ", row));
			}
			if (d.Lines.Count > 0)
			{
				pdfReport.Add("");
			}
		}
		foreach (var line in d.Lines)
		{
			pdfReport.Add(line.Text);
		}
		return pdfReport;
	}

	public static void Write(string file, int kind, ExportData d, string? pcName, Image? logo)
	{
		switch (kind)
		{
		case 1:
			Pdf(d, pcName, logo).Save(file);
			break;
		case 2:
		{
			using FileStream fileStream = new FileStream(file, FileMode.Create, FileAccess.Write, FileShare.None);
			byte[] bytes = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(Html(d));
			fileStream.Write(bytes, 0, bytes.Length);
			break;
		}
		default:
			CsvText.SaveCsv(file, Csv(d), info: false);
			break;
		}
	}

	public static string? SaveAs(IWin32Window owner, ExportData d, string baseName, string? pcName, Image? logo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Invalid comparison between Unknown and I4
		SaveFileDialog val = new SaveFileDialog
		{
			Filter = "Documento PDF (*.pdf)|*.pdf|Pagina HTML (*.html)|*.html|CSV per Excel (*.csv)|*.csv",
			FilterIndex = 1,
			OverwritePrompt = true,
			AddExtension = true,
			FileName = string.Format("{0}_{1}_{2:yyyyMMdd_HHmmss}.pdf", "PCXX1", Safe(baseName), DateTime.Now),
			InitialDirectory = (Directory.Exists(AppPaths.ReportDir) ? AppPaths.ReportDir : "")
		};
		try
		{
			if ((int)((CommonDialog)val).ShowDialog(owner) != 1)
			{
				return null;
			}
			int num = Math.Max(1, Math.Min(3, ((FileDialog)val).FilterIndex));
			string text = Path.ChangeExtension(((FileDialog)val).FileName, Extensions[num - 1]);
			Write(text, num, d, pcName, logo);
			FileOpLog.Note("Esportazione " + Extensions[num - 1].TrimStart(new char[1] { '.' }).ToUpperInvariant(), d.Title + " -> " + text, 1, new FileInfo(text).Length, 0);
			return text;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static string Safe(string s)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = s ?? "";
		foreach (char c in text)
		{
			stringBuilder.Append(char.IsLetterOrDigit(c) ? c : '_');
		}
		string text2 = stringBuilder.ToString().Trim(new char[1] { '_' });
		while (text2.Contains("__"))
		{
			text2 = text2.Replace("__", "_");
		}
		if (text2.Length != 0)
		{
			if (text2.Length <= 40)
			{
				return text2;
			}
			return text2.Substring(0, 40);
		}
		return "Esportazione";
	}

	public static ExportData FromGrid(DataGridView g, string title, string outcome = "", params string[] summary)
	{
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		List<DataGridViewColumn> source = (from DataGridViewColumn c in (IEnumerable)g.Columns
			where ((DataGridViewBand)c).Visible
			orderby c.DisplayIndex
			select c).ToList();
		ExportData exportData = new ExportData
		{
			Title = title,
			Outcome = outcome,
			Columns = source.Select((DataGridViewColumn c) => (!(c.HeaderText == "")) ? c.HeaderText : "Sel.").ToArray()
		};
		exportData.Summary.AddRange(summary.Where((string x) => !string.IsNullOrWhiteSpace(x)));
		foreach (DataGridViewRow item in (IEnumerable)g.Rows)
		{
			DataGridViewRow r = item;
			if (r.IsNewRow || !((DataGridViewBand)r).Visible)
			{
				continue;
			}
			exportData.Rows.Add(source.Select(delegate(DataGridViewColumn c)
			{
				object value = r.Cells[((DataGridViewBand)c).Index].Value;
				object obj;
				if (value is bool)
				{
					if (!(bool)value)
					{
						return "No";
					}
					obj = "Sì";
				}
				else
				{
					obj = Convert.ToString(value);
					if (obj == null)
					{
						return "";
					}
				}
				return (string)obj;
			}).ToArray());
		}
		return exportData;
	}

	public static Button Button(Form owner, Func<ExportData?> data, string baseName, int width = 200)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Func<ExportData?> data2 = data;
		Form owner2 = owner;
		string baseName2 = baseName;
		Button obj = Theme.Button("Esporta (PDF, HTML, CSV)...", width);
		((Control)obj).Margin = new Padding(0, 0, 6, 0);
		((Control)obj).Click += delegate
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				ExportData exportData = data2();
				if (exportData == null)
				{
					MessageBox.Show((IWin32Window)(object)owner2, "Niente da esportare: esegui prima l'operazione.", ((Control)owner2).Text);
				}
				else
				{
					string text = SaveAs((IWin32Window)(object)owner2, exportData, baseName2, PcName(), Logo());
					if (text != null)
					{
						ExportNotice.Show((IWin32Window?)(object)owner2, text, "Esportazione salvata");
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show((IWin32Window)(object)owner2, "Esportazione non riuscita: " + ex.Message, ((Control)owner2).Text, (MessageBoxButtons)0, (MessageBoxIcon)48);
			}
		};
		return obj;
	}

	public static string Level(Color c)
	{
		if (!(c == Theme.Err))
		{
			if (!(c == Theme.Warn))
			{
				if (!(c == Theme.Ok))
				{
					if (!(c == Theme.Cmd))
					{
						return "info";
					}
					return "comando";
				}
				return "ok";
			}
			return "avviso";
		}
		return "errore";
	}
}
