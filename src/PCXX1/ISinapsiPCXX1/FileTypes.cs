using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace ISinapsiPCXX1;

internal static class FileTypes
{
	public sealed class TypeStat
	{
		public string Ext = "";

		public string Category = "";

		public long Files;

		public long Bytes;

		public Color Color;
	}

	private static readonly (string cat, string[] exts)[] Categories = new(string, string[])[8]
	{
		("Video", new string[11]
		{
			".mp4", ".mkv", ".avi", ".mov", ".wmv", ".m4v", ".webm", ".mpg", ".mpeg", ".ts",
			".vob"
		}),
		("Audio", new string[8] { ".mp3", ".wav", ".flac", ".aac", ".m4a", ".ogg", ".wma", ".opus" }),
		("Immagini", new string[15]
		{
			".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tif", ".tiff", ".heic", ".webp", ".raw",
			".cr2", ".nef", ".psd", ".svg", ".ico"
		}),
		("Documenti", new string[17]
		{
			".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".odt", ".ods", ".txt",
			".rtf", ".csv", ".md", ".pst", ".ost", ".eml", ".msg"
		}),
		("Archivi e immagini disco", new string[15]
		{
			".zip", ".7z", ".rar", ".gz", ".tar", ".bz2", ".xz", ".iso", ".img", ".vhd",
			".vhdx", ".vmdk", ".cab", ".wim", ".esd"
		}),
		("Programmi e librerie", new string[10] { ".exe", ".dll", ".msi", ".msp", ".sys", ".ocx", ".appx", ".msix", ".jar", ".apk" }),
		("Codice e dati", new string[18]
		{
			".cs", ".js", ".ts", ".py", ".java", ".c", ".cpp", ".h", ".json", ".xml",
			".html", ".css", ".sql", ".db", ".sqlite", ".mdb", ".accdb", ".bak"
		}),
		("Temporanei e registri", new string[8] { ".tmp", ".log", ".etl", ".dmp", ".old", ".cache", ".temp", ".chk" })
	};

	public static readonly Color[] Palette = new Color[14]
	{
		Hex(29362),
		Hex(15113984),
		Hex(40563),
		Hex(13400487),
		Hex(5682409),
		Hex(13983232),
		Hex(15787074),
		Hex(8338573),
		Hex(1156473),
		Hex(3762604),
		Hex(15906561),
		Hex(15155060),
		Hex(8436314),
		Hex(15106832)
	};

	public static readonly Color Other = Hex(9211020);

	public static readonly Color Folder = Hex(5989751);

	private static Color Hex(int v)
	{
		return Color.FromArgb((v >> 16) & 0xFF, (v >> 8) & 0xFF, v & 0xFF);
	}

	public static string CategoryOf(string ext)
	{
		(string, string[])[] categories = Categories;
		for (int i = 0; i < categories.Length; i++)
		{
			(string, string[]) tuple = categories[i];
			var (result, _) = tuple;
			if (tuple.Item2.Contains(ext))
			{
				return result;
			}
		}
		if (!(ext == ""))
		{
			return "Altro";
		}
		return "Senza estensione";
	}

	public static List<TypeStat> ByExtension(SpaceNode root)
	{
		Dictionary<string, TypeStat> dictionary = new Dictionary<string, TypeStat>();
		foreach (SpaceNode item in root.AllFiles())
		{
			if (!dictionary.TryGetValue(item.Ext, out var value))
			{
				string ext = item.Ext;
				TypeStat obj = new TypeStat
				{
					Ext = item.Ext,
					Category = CategoryOf(item.Ext)
				};
				value = obj;
				dictionary[ext] = obj;
			}
			value.Files++;
			value.Bytes += item.Size;
		}
		List<TypeStat> list = dictionary.Values.OrderByDescending((TypeStat t) => t.Bytes).ThenBy<TypeStat, string>((TypeStat t) => t.Ext, StringComparer.Ordinal).ToList();
		for (int i = 0; i < list.Count; i++)
		{
			list[i].Color = ((i < Palette.Length) ? Palette[i] : Other);
		}
		return list;
	}

	public static List<(string category, long files, long bytes)> ByCategory(IEnumerable<TypeStat> exts)
	{
		return (from t in exts
			group t by t.Category into g
			select (Key: g.Key, g.Sum((TypeStat x) => x.Files), g.Sum((TypeStat x) => x.Bytes)) into x
			orderby x.Item3 descending
			select x).ToList();
	}
}
