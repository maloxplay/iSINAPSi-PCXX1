using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text;

namespace ISinapsiPCXX1;

internal static class OuiDb
{
	private static Dictionary<string, string>? _db;

	private static readonly object Lock = new object();

	public static int Count
	{
		get
		{
			Load();
			return _db.Count;
		}
	}

	private static void Load()
	{
		lock (Lock)
		{
			if (_db != null)
			{
				return;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>(45000, StringComparer.OrdinalIgnoreCase);
			try
			{
				using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("oui.tsv.gz");
				if (stream != null)
				{
					using GZipStream stream2 = new GZipStream(stream, CompressionMode.Decompress);
					using StreamReader streamReader = new StreamReader(stream2, Encoding.UTF8);
					string text;
					while ((text = streamReader.ReadLine()) != null)
					{
						if (text.IndexOf('\t') == 6)
						{
							dictionary[text.Substring(0, 6)] = text.Substring(7);
						}
					}
				}
			}
			catch
			{
			}
			_db = dictionary;
		}
	}

	public static string SourceInfo()
	{
		try
		{
			using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("oui-fonte.txt");
			if (stream != null)
			{
				using (StreamReader streamReader = new StreamReader(stream, Encoding.UTF8))
				{
					return streamReader.ReadToEnd().Trim();
				}
			}
		}
		catch
		{
		}
		return "";
	}

	public static string Lookup(string mac)
	{
		string text = new string((mac ?? "").Where(Uri.IsHexDigit).ToArray()).ToUpperInvariant();
		if (text.Length < 6)
		{
			return "";
		}
		byte b = Convert.ToByte(text.Substring(0, 2), 16);
		if (((uint)b & (true ? 1u : 0u)) != 0)
		{
			return "(indirizzo multicast)";
		}
		Load();
		if (_db.TryGetValue(text.Substring(0, 6), out string value))
		{
			return value;
		}
		if ((b & 2u) != 0)
		{
			return "(MAC locale/casuale: privacy del dispositivo)";
		}
		return "";
	}
}
