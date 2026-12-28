using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace ISinapsiPCXX1;

internal static class CsvText
{
	public static string Csv(IEnumerable<string> header, IEnumerable<IEnumerable<string>> rows)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.Join(";", header.Select(Field))).Append("\r\n");
		foreach (IEnumerable<string> row in rows)
		{
			stringBuilder.Append(string.Join(";", row.Select(Field))).Append("\r\n");
		}
		return stringBuilder.ToString();
	}

	public static string Field(string s)
	{
		if (s == null)
		{
			s = "";
		}
		if (s.Length > 0 && "=+-@".IndexOf(s[0]) >= 0)
		{
			s = "'" + s;
		}
		if (s.IndexOfAny(new char[4] { ';', '"', '\r', '\n' }) < 0)
		{
			return s;
		}
		return "\"" + s.Replace("\"", "\"\"") + "\"";
	}

	public static void SaveCsv(string path, string csv, bool info = true)
	{
		File.WriteAllText(path, (info ? InfoHeader() : "") + csv, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
	}

	public static string InfoHeader()
	{
		List<string[]> list = Personalization.CsvRows().ToList();
		if (list.Count != 0)
		{
			return string.Join("\r\n", list.Select((string[] r) => string.Join(";", r.Select(Field)))) + "\r\n\r\n";
		}
		return "";
	}
}
