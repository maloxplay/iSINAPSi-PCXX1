using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace ISinapsiPCXX1;

internal sealed class QuarantineItem
{
	public string OriginalPath = "";
	public string StoredPath = "";
	public string Sha256 = "";
	public string Attributes = "";
	public long Size;
	public bool IsDirectory;
	public string Timestamp = "";
}

internal sealed class QuarantineManifest
{
	public string Format = "isinapsi-pcxx1-quarantena/1";
	public string Session = "";
	public string Created = "";
	public string Root = "";
	public List<QuarantineItem> Items = new List<QuarantineItem>();

	public override string ToString()
	{
		return Session + "  (" + Items.Count + " elementi)";
	}
}

internal static class QuarantineStore
{
	public static string DefaultRoot()
	{
		string data = string.IsNullOrEmpty(AppPaths.DataDir) ? Path.Combine(Path.GetTempPath(), "PCXX1-Quarantena") : Path.Combine(AppPaths.DataDir, "Quarantena");
		return data;
	}

	public static QuarantineManifest MoveToQuarantine(IEnumerable<string> paths, string quarantineRoot, Action<int, int>? progress = null)
	{
		if (string.IsNullOrWhiteSpace(quarantineRoot))
		{
			throw new ArgumentException("Cartella di quarantena non impostata.");
		}
		Directory.CreateDirectory(quarantineRoot);
		string session = DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture);
		string sessionDir = Path.Combine(quarantineRoot, session);
		Directory.CreateDirectory(sessionDir);
		QuarantineManifest man = new QuarantineManifest
		{
			Session = session,
			Created = DateTime.Now.ToString("o"),
			Root = quarantineRoot
		};
		List<string> list = paths.Where(p => !string.IsNullOrWhiteSpace(p)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
		int i = 0;
		foreach (string path in list)
		{
			i++;
			progress?.Invoke(i, list.Count);
			if (!File.Exists(path) && !Directory.Exists(path))
			{
				continue;
			}
			bool isDir = Directory.Exists(path);
			string stored = Path.Combine(sessionDir, i.ToString("0000", CultureInfo.InvariantCulture) + "_" + SafeName(path));
			if (isDir)
			{
				CopyDirectory(path, stored);
				Directory.Delete(path, true);
			}
			else
			{
				File.Copy(path, stored, overwrite: false);
				File.SetAttributes(path, FileAttributes.Normal);
				File.Delete(path);
			}
			man.Items.Add(new QuarantineItem
			{
				OriginalPath = Path.GetFullPath(path),
				StoredPath = stored,
				Sha256 = isDir ? HashDirectory(stored) : HashFile(stored),
				Attributes = isDir ? File.GetAttributes(stored).ToString() : File.GetAttributes(stored).ToString(),
				Size = isDir ? DirSize(stored) : new FileInfo(stored).Length,
				IsDirectory = isDir,
				Timestamp = DateTime.Now.ToString("o")
			});
		}
		WriteManifest(sessionDir, man);
		return man;
	}

	public static List<QuarantineManifest> ListSessions(string quarantineRoot)
	{
		List<QuarantineManifest> list = new List<QuarantineManifest>();
		if (!Directory.Exists(quarantineRoot))
		{
			return list;
		}
		foreach (string dir in Directory.GetDirectories(quarantineRoot).OrderByDescending(d => d))
		{
			string mf = Path.Combine(dir, "manifest.json");
			if (File.Exists(mf))
			{
				QuarantineManifest? man = ReadManifest(mf);
				if (man != null)
				{
					list.Add(man);
				}
			}
		}
		return list;
	}

	public static int RestoreSession(QuarantineManifest man, bool verifyHash, Action<int, int>? progress = null)
	{
		int ok = 0;
		int i = 0;
		foreach (QuarantineItem item in man.Items)
		{
			i++;
			progress?.Invoke(i, man.Items.Count);
			if (RestoreItem(item, verifyHash))
			{
				ok++;
			}
		}
		return ok;
	}

	public static bool RestoreItem(QuarantineItem item, bool verifyHash)
	{
		if (item.IsDirectory)
		{
			if (!Directory.Exists(item.StoredPath))
			{
				return false;
			}
			if (verifyHash && !string.Equals(HashDirectory(item.StoredPath), item.Sha256, StringComparison.OrdinalIgnoreCase))
			{
				throw new InvalidDataException("Hash della cartella non corrisponde: " + item.OriginalPath);
			}
			string? parent = Path.GetDirectoryName(item.OriginalPath);
			if (!string.IsNullOrEmpty(parent))
			{
				Directory.CreateDirectory(parent);
			}
			if (Directory.Exists(item.OriginalPath))
			{
				throw new IOException("Destinazione già presente: " + item.OriginalPath);
			}
			CopyDirectory(item.StoredPath, item.OriginalPath);
			Directory.Delete(item.StoredPath, true);
			return true;
		}
		if (!File.Exists(item.StoredPath))
		{
			return false;
		}
		if (verifyHash && !string.Equals(HashFile(item.StoredPath), item.Sha256, StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidDataException("Hash del file non corrisponde: " + item.OriginalPath);
		}
		string? dir = Path.GetDirectoryName(item.OriginalPath);
		if (!string.IsNullOrEmpty(dir))
		{
			Directory.CreateDirectory(dir);
		}
		if (File.Exists(item.OriginalPath))
		{
			throw new IOException("Destinazione già presente: " + item.OriginalPath);
		}
		File.Copy(item.StoredPath, item.OriginalPath, overwrite: false);
		File.Delete(item.StoredPath);
		return true;
	}

	public static string HashFile(string path)
	{
		using SHA256 sha = SHA256.Create();
		using FileStream fs = File.OpenRead(path);
		return ToHex(sha.ComputeHash(fs));
	}

	public static string HashDirectory(string path)
	{
		using SHA256 sha = SHA256.Create();
		StringBuilder sb = new StringBuilder();
		foreach (string file in Directory.GetFiles(path, "*", SearchOption.AllDirectories).OrderBy(f => f, StringComparer.OrdinalIgnoreCase))
		{
			sb.Append(file.Substring(path.Length).Replace('\\', '/')).Append('|').Append(HashFile(file)).Append('\n');
		}
		return ToHex(sha.ComputeHash(Encoding.UTF8.GetBytes(sb.ToString())));
	}

	public static void WriteManifest(string sessionDir, QuarantineManifest man)
	{
		StringBuilder sb = new StringBuilder();
		sb.Append("{\n  \"format\": ");
		Json.Quote(sb, man.Format);
		sb.Append(",\n  \"session\": ");
		Json.Quote(sb, man.Session);
		sb.Append(",\n  \"created\": ");
		Json.Quote(sb, man.Created);
		sb.Append(",\n  \"root\": ");
		Json.Quote(sb, man.Root);
		sb.Append(",\n  \"items\": [\n");
		for (int i = 0; i < man.Items.Count; i++)
		{
			QuarantineItem it = man.Items[i];
			sb.Append("    {\"originalPath\": ");
			Json.Quote(sb, it.OriginalPath);
			sb.Append(", \"storedPath\": ");
			Json.Quote(sb, it.StoredPath);
			sb.Append(", \"sha256\": ");
			Json.Quote(sb, it.Sha256);
			sb.Append(", \"attributes\": ");
			Json.Quote(sb, it.Attributes);
			sb.Append(", \"size\": ").Append(it.Size.ToString(CultureInfo.InvariantCulture));
			sb.Append(", \"isDirectory\": ").Append(it.IsDirectory ? "true" : "false");
			sb.Append(", \"timestamp\": ");
			Json.Quote(sb, it.Timestamp);
			sb.Append('}');
			if (i < man.Items.Count - 1)
			{
				sb.Append(',');
			}
			sb.Append('\n');
		}
		sb.Append("  ]\n}\n");
		File.WriteAllText(Path.Combine(sessionDir, "manifest.json"), sb.ToString(), new UTF8Encoding(false));
	}

	public static QuarantineManifest? ReadManifest(string path)
	{
		Dictionary<string, object?>? obj = Json.Obj(Json.Parse(File.ReadAllText(path)));
		if (obj == null)
		{
			return null;
		}
		QuarantineManifest man = new QuarantineManifest
		{
			Format = Json.Str(obj, "format") ?? "",
			Session = Json.Str(obj, "session") ?? "",
			Created = Json.Str(obj, "created") ?? "",
			Root = Json.Str(obj, "root") ?? ""
		};
		List<object?>? items = Json.Arr(obj.TryGetValue("items", out object? raw) ? raw : null);
		if (items != null)
		{
			foreach (object? row in items)
			{
				Dictionary<string, object?>? it = Json.Obj(row);
				if (it == null)
				{
					continue;
				}
				man.Items.Add(new QuarantineItem
				{
					OriginalPath = Json.Str(it, "originalPath") ?? "",
					StoredPath = Json.Str(it, "storedPath") ?? "",
					Sha256 = Json.Str(it, "sha256") ?? "",
					Attributes = Json.Str(it, "attributes") ?? "",
					Size = (long)(Json.Num(it, "size") ?? 0),
					IsDirectory = Json.Bool(it, "isDirectory") ?? false,
					Timestamp = Json.Str(it, "timestamp") ?? ""
				});
			}
		}
		return man;
	}

	private static void CopyDirectory(string src, string dst)
	{
		Directory.CreateDirectory(dst);
		foreach (string file in Directory.GetFiles(src))
		{
			File.Copy(file, Path.Combine(dst, Path.GetFileName(file)), overwrite: false);
		}
		foreach (string dir in Directory.GetDirectories(src))
		{
			CopyDirectory(dir, Path.Combine(dst, Path.GetFileName(dir)));
		}
	}

	private static long DirSize(string path)
	{
		long n = 0;
		try
		{
			foreach (string f in Directory.GetFiles(path, "*", SearchOption.AllDirectories))
			{
				n += new FileInfo(f).Length;
			}
		}
		catch
		{
		}
		return n;
	}

	private static string SafeName(string path)
	{
		string name = Path.GetFileName(path.TrimEnd('\\', '/'));
		foreach (char c in Path.GetInvalidFileNameChars())
		{
			name = name.Replace(c, '_');
		}
		return string.IsNullOrEmpty(name) ? "elemento" : name;
	}

	private static string ToHex(byte[] hash)
	{
		StringBuilder sb = new StringBuilder(hash.Length * 2);
		foreach (byte b in hash)
		{
			sb.Append(b.ToString("x2", CultureInfo.InvariantCulture));
		}
		return sb.ToString();
	}
}
