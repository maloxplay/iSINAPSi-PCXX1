using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ISinapsiPCXX1;

internal static class InterventionLog
{
	public static string Dir => Path.Combine(AppPaths.DataDir, "Interventi");

	public static string FileFor(string client)
	{
		string text = SafeFileName(string.IsNullOrWhiteSpace(client) ? "senza-cliente" : client);
		return Path.Combine(Dir, text + ".jsonl");
	}

	public static string SafeFileName(string s)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = s.Trim();
		int value;
		for (int i = 0; i < text.Length; stringBuilder.Append((char)value), i++)
		{
			char c = text[i];
			if (!char.IsLetterOrDigit(c))
			{
				switch (c)
				{
				default:
					value = 45;
					continue;
				case ' ':
					value = 95;
					continue;
				case '-':
				case '.':
				case '_':
					break;
				}
			}
			value = c;
		}
		string text2 = stringBuilder.ToString().Trim('.', '_', '-');
		if (text2.Length == 0)
		{
			text2 = "senza-cliente";
		}
		if (text2.Length <= 60)
		{
			return text2;
		}
		return text2.Substring(0, 60);
	}

	public static string? Append(string client, Dictionary<string, object?> entry)
	{
		try
		{
			Directory.CreateDirectory(Dir);
			string text = FileFor(client);
			entry["registrato"] = DateTime.Now;
			File.AppendAllText(text, Json.Serialize(entry, indent: false) + "\n", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			return text;
		}
		catch (Exception ex)
		{
			FileLog.Write("Registro interventi non aggiornato: " + ex.Message);
			return null;
		}
	}
}
