using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace ISinapsiPCXX1;

internal static class BookmarkExport
{
	public sealed class Node
	{
		public string Title = "";

		public string Url = "";

		public long AddedUnix;

		public List<Node>? Children;

		public int CountUrls()
		{
			if (Children != null)
			{
				return Children.Sum((Node c) => c.CountUrls());
			}
			return 1;
		}
	}

	public sealed class Exported
	{
		public string Browser = "";

		public string Profile = "";

		public string File = "";

		public int Count;
	}

	public static readonly string[] AllowedFiles = new string[2] { "Bookmarks", "*.jsonlz4 (bookmarkbackups)" };

	public static List<Node> ParseChromium(string json)
	{
		Dictionary<string, object> dictionary = Json.Obj(Json.Parse(json));
		object value;
		Dictionary<string, object> dictionary2 = Json.Obj((dictionary != null && dictionary.TryGetValue("roots", out value)) ? value : null);
		List<Node> list = new List<Node>();
		if (dictionary2 == null)
		{
			return list;
		}
		string[] array = new string[3] { "bookmark_bar", "other", "synced" };
		foreach (string key in array)
		{
			if (dictionary2.TryGetValue(key, out var value2))
			{
				Node node = ChromiumNode(Json.Obj(value2), 0);
				if (node?.Children != null && node.Children.Count > 0)
				{
					list.Add(node);
				}
			}
		}
		return list;
	}

	private static Node? ChromiumNode(Dictionary<string, object?>? d, int depth)
	{
		if (d == null || depth > 60)
		{
			return null;
		}
		string? text = Json.Str(d, "type");
		Node node = new Node
		{
			Title = (Json.Str(d, "name") ?? "")
		};
		if (long.TryParse(Json.Str(d, "date_added") ?? "", out var result) && result > 0)
		{
			node.AddedUnix = Math.Max(0L, result / 1000000 - 11644473600L);
		}
		if (text == "url")
		{
			node.Url = Json.Str(d, "url") ?? "";
			if (node.Url.Length <= 0)
			{
				return null;
			}
			return node;
		}
		node.Children = new List<Node>();
		object value;
		foreach (object item in Json.Arr(d.TryGetValue("children", out value) ? value : null) ?? new List<object>())
		{
			Node node2 = ChromiumNode(Json.Obj(item), depth + 1);
			if (node2 != null)
			{
				node.Children.Add(node2);
			}
		}
		return node;
	}

	public static byte[] DecodeMozLz4(byte[] data)
	{
		byte[] bytes = Encoding.ASCII.GetBytes("mozLz40\0");
		if (data.Length < 12 || !bytes.SequenceEqual(data.Take(8)))
		{
			throw new InvalidDataException("non è un file mozLz4");
		}
		int num = BitConverter.ToInt32(data, 8);
		if (num < 0 || num > 268435456)
		{
			throw new InvalidDataException("dimensione non valida");
		}
		return Lz4Block(data, 12, num);
	}

	public static byte[] Lz4Block(byte[] src, int start, int outSize)
	{
		byte[] array = new byte[outSize];
		int num = start;
		int num2 = 0;
		while (num < src.Length)
		{
			int num3 = src[num++];
			int num4 = num3 >> 4;
			if (num4 == 15)
			{
				int num5;
				do
				{
					if (num >= src.Length)
					{
						throw new InvalidDataException("LZ4 troncato");
					}
					num5 = src[num++];
					num4 += num5;
				}
				while (num5 == 255);
			}
			if (num + num4 > src.Length || num2 + num4 > outSize)
			{
				throw new InvalidDataException("LZ4 non valido (letterali)");
			}
			Buffer.BlockCopy(src, num, array, num2, num4);
			num += num4;
			num2 += num4;
			if (num >= src.Length)
			{
				break;
			}
			if (num + 2 > src.Length)
			{
				throw new InvalidDataException("LZ4 troncato");
			}
			int num6 = src[num] | (src[num + 1] << 8);
			num += 2;
			if (num6 == 0 || num6 > num2)
			{
				throw new InvalidDataException("LZ4 non valido (offset)");
			}
			int num7 = num3 & 0xF;
			if (num7 == 15)
			{
				int num8;
				do
				{
					if (num >= src.Length)
					{
						throw new InvalidDataException("LZ4 troncato");
					}
					num8 = src[num++];
					num7 += num8;
				}
				while (num8 == 255);
			}
			num7 += 4;
			if (num2 + num7 > outSize)
			{
				throw new InvalidDataException("LZ4 non valido (lunghezza)");
			}
			int num9 = 0;
			while (num9 < num7)
			{
				array[num2] = array[num2 - num6];
				num9++;
				num2++;
			}
		}
		if (num2 != outSize)
		{
			Array.Resize(ref array, num2);
		}
		return array;
	}

	public static List<Node> ParseFirefox(string json)
	{
		return FirefoxNode(Json.Obj(Json.Parse(json)), 0)?.Children?.Where((Node c) => c.Children == null || c.Children.Count > 0).ToList() ?? new List<Node>();
	}

	private static Node? FirefoxNode(Dictionary<string, object?>? d, int depth)
	{
		if (d == null || depth > 60)
		{
			return null;
		}
		string text = Json.Str(d, "type");
		Node node = new Node
		{
			Title = (Json.Str(d, "title") ?? "")
		};
		double? num = Json.Num(d, "dateAdded");
		if (num.HasValue && num > 0.0)
		{
			node.AddedUnix = (long)(num.Value / 1000000.0);
		}
		if (text == "text/x-moz-place")
		{
			node.Url = Json.Str(d, "uri") ?? "";
			if (node.Url.Length <= 0 || node.Url.StartsWith("place:", StringComparison.OrdinalIgnoreCase))
			{
				return null;
			}
			return node;
		}
		if (text != "text/x-moz-place-container")
		{
			return null;
		}
		node.Children = new List<Node>();
		object value;
		foreach (object item in Json.Arr(d.TryGetValue("children", out value) ? value : null) ?? new List<object>())
		{
			Node node2 = FirefoxNode(Json.Obj(item), depth + 1);
			if (node2 != null)
			{
				node.Children.Add(node2);
			}
		}
		if (node.Title.Length == 0)
		{
			Node node3 = node;
			node3.Title = Json.Str(d, "root") switch
			{
				"toolbarFolder" => "Barra dei preferiti", 
				"menuFolder" => "Menu dei preferiti", 
				"unfiledBookmarksFolder" => "Altri preferiti", 
				"mobileFolder" => "Dispositivi mobili", 
				_ => "Preferiti", 
			};
		}
		return node;
	}

	public static string ToNetscapeHtml(IEnumerable<Node> roots, string title)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<!DOCTYPE NETSCAPE-Bookmark-file-1>\n<!-- Esportato da ").Append(WebUtility.HtmlEncode("iSINAPSi PCXX1 Pro " + AppPaths.Version)).Append(": solo preferiti, nessuna password. -->\n");
		stringBuilder.Append("<META HTTP-EQUIV=\"Content-Type\" CONTENT=\"text/html; charset=UTF-8\">\n");
		stringBuilder.Append("<TITLE>").Append(WebUtility.HtmlEncode(title)).Append("</TITLE>\n<H1>")
			.Append(WebUtility.HtmlEncode(title))
			.Append("</H1>\n<DL><p>\n");
		foreach (Node root in roots)
		{
			Write(stringBuilder, root, 1);
		}
		stringBuilder.Append("</DL><p>\n");
		return stringBuilder.ToString();
	}

	private static void Write(StringBuilder sb, Node n, int level)
	{
		string value = new string(' ', level * 4);
		string value2 = ((n.AddedUnix > 0) ? $" ADD_DATE=\"{n.AddedUnix}\"" : "");
		if (n.Children == null)
		{
			sb.Append(value).Append("<DT><A HREF=\"").Append(WebUtility.HtmlEncode(n.Url))
				.Append('"')
				.Append(value2)
				.Append('>')
				.Append(WebUtility.HtmlEncode((n.Title.Length > 0) ? n.Title : n.Url))
				.Append("</A>\n");
			return;
		}
		sb.Append(value).Append("<DT><H3").Append(value2)
			.Append('>')
			.Append(WebUtility.HtmlEncode(n.Title))
			.Append("</H3>\n");
		sb.Append(value).Append("<DL><p>\n");
		foreach (Node child in n.Children)
		{
			Write(sb, child, level + 1);
		}
		sb.Append(value).Append("</DL><p>\n");
	}

	private static byte[] ReadShared(string path)
	{
		using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
		if (fileStream.Length > 67108864)
		{
			throw new IOException("file dei preferiti troppo grande");
		}
		MemoryStream memoryStream = new MemoryStream();
		fileStream.CopyTo(memoryStream);
		return memoryStream.ToArray();
	}

	private static bool IsReparse(string p)
	{
		try
		{
			return (File.GetAttributes(p) & FileAttributes.ReparsePoint) != 0;
		}
		catch
		{
			return true;
		}
	}

	public static (string dir, List<Exported> done, List<string> notes) ExportAll(string targetRoot, string? zipPassword = null)
	{
		string text = string.Format("{0}_Preferiti_{1:yyyyMMdd_HHmmss}", "PCXX1", DateTime.Now);
		string text2 = Path.Combine(targetRoot, text);
		List<(string, byte[])> list = new List<(string, byte[])>();
		List<Exported> list2 = new List<Exported>();
		List<string> list3 = new List<string>();
		foreach (BrowserCleaner.Browser item in BrowserCleaner.All())
		{
			List<string> list4;
			try
			{
				list4 = item.Profiles().ToList();
			}
			catch
			{
				continue;
			}
			foreach (string item2 in list4)
			{
				if (IsReparse(item2))
				{
					continue;
				}
				string fileName = Path.GetFileName(item2.TrimEnd('\\', '/'));
				try
				{
					List<Node> list5;
					if (item.Name.Contains("Firefox"))
					{
						string path = Path.Combine(item2, "bookmarkbackups");
						FileInfo fileInfo = (Directory.Exists(path) ? (from f in new DirectoryInfo(path).GetFiles("*.jsonlz4")
							orderby f.LastWriteTimeUtc descending
							select f).FirstOrDefault() : null);
						if (fileInfo != null)
						{
							list5 = ParseFirefox(Encoding.UTF8.GetString(DecodeMozLz4(ReadShared(fileInfo.FullName))));
							list3.Add($"{item.Name} ({fileName}): usato il backup automatico del {fileInfo.LastWriteTime:dd/MM/yyyy HH:mm} (i preferiti aggiunti dopo non sono inclusi).");
							goto IL_01bd;
						}
						list3.Add(item.Name + " (" + fileName + "): nessun backup automatico dei preferiti (bookmarkbackups): esportarli da Firefox › Preferiti › Gestisci › Importa e backup.");
					}
					else
					{
						string path2 = Path.Combine(item2, "Bookmarks");
						if (File.Exists(path2))
						{
							list5 = ParseChromium(Encoding.UTF8.GetString(ReadShared(path2)));
							goto IL_01bd;
						}
					}
					goto end_IL_00ab;
					IL_01bd:
					int num = list5.Sum((Node r) => r.CountUrls());
					if (num == 0)
					{
						continue;
					}
					string text3 = InterventionLog.SafeFileName(item.Name + "_" + fileName) + ".html";
					byte[] bytes = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(ToNetscapeHtml(list5, "Preferiti " + item.Name + " - " + fileName));
					if (zipPassword == null)
					{
						Directory.CreateDirectory(text2);
						string text4 = Path.Combine(text2, text3);
						File.WriteAllBytes(text4, bytes);
						try
						{
							GeneratedFiles.Register(text4);
						}
						catch
						{
						}
						list2.Add(new Exported
						{
							Browser = item.Name,
							Profile = fileName,
							File = text4,
							Count = num
						});
					}
					else
					{
						list.Add((text3, bytes));
						list2.Add(new Exported
						{
							Browser = item.Name,
							Profile = fileName,
							File = text + ".zip › " + text3,
							Count = num
						});
					}
					end_IL_00ab:;
				}
				catch (Exception ex)
				{
					list3.Add(item.Name + " (" + fileName + "): preferiti non leggibili (" + ex.Message + ").");
				}
			}
		}
		if (zipPassword != null && list.Count > 0)
		{
			text2 = Path.Combine(targetRoot, text + ".zip");
			AesZip.Write(text2, list, zipPassword);
			try
			{
				GeneratedFiles.Register(text2);
			}
			catch
			{
			}
			list3.Add("Archivio cifrato AES-256: si apre con 7-Zip, WinZip, WinRAR o Esplora file di Windows 11 23H2+ e la password scelta (non salvata dall'app).");
		}
		return (dir: text2, done: list2, notes: list3);
	}
}
