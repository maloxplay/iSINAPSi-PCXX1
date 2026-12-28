using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace ISinapsiPCXX1;

internal static class OpenOnClick
{
	public static readonly string[] AllowedExtensions = new string[5] { ".pdf", ".html", ".csv", ".png", ".zip" };

	public static string ExplorerExe => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe");

	public static string Validate(string? path)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			return "percorso vuoto";
		}
		if (path.IndexOfAny(new char[9] { '"', '\r', '\n', '\0', '*', '?', '<', '>', '|' }) >= 0)
		{
			return "caratteri non ammessi nel percorso";
		}
		if (!Path.IsPathRooted(path))
		{
			return "percorso non assoluto";
		}
		string fullPath;
		try
		{
			fullPath = Path.GetFullPath(path);
		}
		catch
		{
			return "percorso non valido";
		}
		if (!string.Equals(fullPath.TrimEnd('\\', '/'), path.TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase))
		{
			return "percorso non normalizzato";
		}
		string text = Path.GetExtension(fullPath).ToLowerInvariant();
		if (!AllowedExtensions.Contains(text))
		{
			return "estensione non ammessa (" + ((text == "") ? "nessuna" : text) + ")";
		}
		if (Directory.Exists(fullPath))
		{
			return "è una cartella";
		}
		if (!File.Exists(fullPath))
		{
			return "il file non esiste più";
		}
		return "";
	}

	public static string ExplorerArgs(string validatedFullPath)
	{
		return "/select,\"" + validatedFullPath + "\"";
	}

	public static string OpenFileClick(string path)
	{
		string text = Validate(path);
		if (text != "")
		{
			return text;
		}
		try
		{
			using (Process.Start(new ProcessStartInfo(Path.GetFullPath(path))
			{
				UseShellExecute = true
			}))
			{
			}
		}
		catch (Exception ex)
		{
			return ex.Message;
		}
		FileLog.Write("Aperto su richiesta dell'utente: " + path);
		return "";
	}

	public static string OpenFolderClick(string path)
	{
		string text = Validate(path);
		if (text != "")
		{
			return text;
		}
		try
		{
			using (Process.Start(new ProcessStartInfo(ExplorerExe, ExplorerArgs(Path.GetFullPath(path)))
			{
				UseShellExecute = false
			}))
			{
			}
		}
		catch (Exception ex)
		{
			return ex.Message;
		}
		FileLog.Write("Cartella aperta su richiesta dell'utente: " + path);
		return "";
	}
}
