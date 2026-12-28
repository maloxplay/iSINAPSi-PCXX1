using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Microsoft.VisualBasic.FileIO;

namespace ISinapsiPCXX1;

internal static class FileActions
{
	public enum Conflict
	{
		Salta,
		Sovrascrivi,
		Rinomina
	}

	public sealed class Result
	{
		public int Done;

		public int Skipped;

		public int Failed;

		public long Bytes;

		public List<string> Messages = new List<string>();
	}

	private static readonly string[] RootSystemFiles = new string[6] { "pagefile.sys", "hiberfil.sys", "swapfile.sys", "bootmgr", "bootnxt", "dumpstack.log.tmp" };

	private static readonly string[] RootSystemDirs = new string[8] { "system volume information", "$recycle.bin", "recovery", "boot", "efi", "$windows.~bt", "$windows.~ws", "$winreagent" };

	internal static Func<string, RemovalPolicy.Env, string?> Check = Protection;

	public static void Note(string op, string detail, Result r)
	{
		FileOpLog.Note(op, detail, r.Done, r.Bytes, r.Failed);
	}

	public static string? Protection(string path, RemovalPolicy.Env env)
	{
		string text = RemovalPolicy.Norm(path);
		if (RemovalPolicy.IsBlacklisted(text, env))
		{
			return "cartella di sistema protetta";
		}
		string[] array = new string[2] { env.ProgramFiles, env.ProgramFilesX86 };
		foreach (string folder in array)
		{
			if (RemovalPolicy.IsUnder(text, folder))
			{
				return "programma installato: usa Disinstalla";
			}
		}
		string[] array2 = text.Split(new char[1] { '\\' });
		if (array2.Length >= 2 && array2[0].Length == 2 && array2[0][1] == ':')
		{
			string value = array2[1].ToLowerInvariant();
			if (array2.Length == 2 && RootSystemFiles.Contains(value))
			{
				return "file di sistema in radice";
			}
			if (RootSystemDirs.Contains(value))
			{
				return "cartella di sistema in radice";
			}
		}
		return null;
	}

	public static string FreeName(string target, Func<string, bool> exists)
	{
		if (!exists(target))
		{
			return target;
		}
		string path = Path.GetDirectoryName(target) ?? "";
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(target);
		string extension = Path.GetExtension(target);
		for (int i = 2; i < 10000; i++)
		{
			string text = Path.Combine(path, $"{fileNameWithoutExtension} ({i}){extension}");
			if (!exists(text))
			{
				return text;
			}
		}
		throw new IOException("Nessun nome libero per " + target);
	}

	private static bool Exists(string p)
	{
		if (!File.Exists(p))
		{
			return Directory.Exists(p);
		}
		return true;
	}

	public static Result Transfer(IEnumerable<string> sources, string destDir, bool move, Conflict conflict, RemovalPolicy.Env env, CancellationToken ct, Action<string>? progress = null)
	{
		Result result = new Result();
		string text = Check(destDir, env);
		if (text != null)
		{
			result.Messages.Add("Destinazione non ammessa (" + text + "): " + destDir);
			result.Failed++;
			return result;
		}
		Directory.CreateDirectory(destDir);
		string text2 = Path.GetFullPath(destDir).TrimEnd('\\', '/');
		foreach (string source in sources)
		{
			if (ct.IsCancellationRequested)
			{
				break;
			}
			string text3 = Path.GetFullPath(source).TrimEnd('\\', '/');
			progress?.Invoke(text3);
			try
			{
				if (move && (text = Check(text3, env)) != null)
				{
					result.Skipped++;
					result.Messages.Add("Non spostato (" + text + "): " + text3);
					continue;
				}
				bool flag = Directory.Exists(text3);
				if (!flag && !File.Exists(text3))
				{
					result.Skipped++;
					result.Messages.Add("Non trovato: " + text3);
					continue;
				}
				if (!flag)
				{
					goto IL_01a5;
				}
				if (!text2.Equals(text3, StringComparison.OrdinalIgnoreCase))
				{
					char directorySeparatorChar = Path.DirectorySeparatorChar;
					if (!text2.StartsWith(text3 + directorySeparatorChar, StringComparison.OrdinalIgnoreCase) && !text2.StartsWith(text3 + "\\", StringComparison.OrdinalIgnoreCase))
					{
						goto IL_01a5;
					}
				}
				result.Skipped++;
				result.Messages.Add("La destinazione è dentro la cartella da copiare: " + text3);
				goto end_IL_00b4;
				IL_01a5:
				string text4 = Path.Combine(destDir, Path.GetFileName(text3));
				if (Exists(text4))
				{
					switch (conflict)
					{
					case Conflict.Salta:
						result.Skipped++;
						result.Messages.Add("Già presente, saltato: " + text4);
						goto end_IL_00b4;
					case Conflict.Rinomina:
						text4 = FreeName(text4, Exists);
						break;
					default:
						if (flag == Directory.Exists(text4))
						{
							break;
						}
						result.Skipped++;
						result.Messages.Add("Conflitto file/cartella, saltato: " + text4);
						goto end_IL_00b4;
					}
				}
				long num = (flag ? DirSize(text3) : new FileInfo(text3).Length);
				if (flag)
				{
					CopyDir(text3, text4, conflict == Conflict.Sovrascrivi, ct);
				}
				else
				{
					File.Copy(text3, text4, conflict == Conflict.Sovrascrivi);
				}
				if (move)
				{
					if (flag)
					{
						Directory.Delete(text3, recursive: true);
					}
					else
					{
						File.SetAttributes(text3, FileAttributes.Normal);
						File.Delete(text3);
					}
				}
				result.Done++;
				result.Bytes += num;
				end_IL_00b4:;
			}
			catch (Exception ex)
			{
				result.Failed++;
				result.Messages.Add("Errore su " + text3 + ": " + ex.Message);
			}
		}
		return result;
	}

	private static void CopyDir(string src, string dst, bool overwrite, CancellationToken ct)
	{
		Directory.CreateDirectory(dst);
		foreach (FileInfo item in new DirectoryInfo(src).EnumerateFiles())
		{
			if (ct.IsCancellationRequested)
			{
				throw new OperationCanceledException();
			}
			item.CopyTo(Path.Combine(dst, item.Name), overwrite);
		}
		foreach (DirectoryInfo item2 in new DirectoryInfo(src).EnumerateDirectories())
		{
			if ((item2.Attributes & FileAttributes.ReparsePoint) == 0)
			{
				CopyDir(item2.FullName, Path.Combine(dst, item2.Name), overwrite, ct);
			}
		}
	}

	public static long DirSize(string dir)
	{
		long num = 0L;
		try
		{
			foreach (FileInfo item in new DirectoryInfo(dir).EnumerateFiles())
			{
				try
				{
					num += item.Length;
				}
				catch
				{
				}
			}
			foreach (DirectoryInfo item2 in new DirectoryInfo(dir).EnumerateDirectories())
			{
				if ((item2.Attributes & FileAttributes.ReparsePoint) == 0)
				{
					num += DirSize(item2.FullName);
				}
			}
		}
		catch
		{
		}
		return num;
	}

	public static Result Delete(IEnumerable<string> paths, bool recycle, RemovalPolicy.Env env, CancellationToken ct, Action<string, bool, bool>? deleter = null, Action<string>? progress = null)
	{
		Result result = new Result();
		if (deleter == null)
		{
			deleter = DefaultDelete;
		}
		foreach (string path in paths)
		{
			if (ct.IsCancellationRequested)
			{
				break;
			}
			string fullPath = Path.GetFullPath(path);
			progress?.Invoke(fullPath);
			string text = Check(fullPath, env);
			if (text != null)
			{
				result.Skipped++;
				result.Messages.Add("Non eliminato (" + text + "): " + fullPath);
				continue;
			}
			try
			{
				bool flag = Directory.Exists(fullPath);
				if (!flag && !File.Exists(fullPath))
				{
					result.Skipped++;
					continue;
				}
				if ((File.GetAttributes(fullPath) & FileAttributes.ReparsePoint) != 0 && flag)
				{
					result.Skipped++;
					result.Messages.Add("Collegamento o giunzione, non toccato: " + fullPath);
					continue;
				}
				long num = (flag ? DirSize(fullPath) : new FileInfo(fullPath).Length);
				deleter(fullPath, flag, recycle);
				result.Done++;
				result.Bytes += num;
			}
			catch (Exception ex)
			{
				result.Failed++;
				result.Messages.Add("Errore su " + fullPath + ": " + ex.Message);
			}
		}
		return result;
	}

	private static void DefaultDelete(string p, bool isDir, bool recycle)
	{
		if (recycle)
		{
			if (isDir)
			{
				FileSystem.DeleteDirectory(p, (UIOption)2, (RecycleOption)3);
			}
			else
			{
				FileSystem.DeleteFile(p, (UIOption)2, (RecycleOption)3);
			}
		}
		else if (isDir)
		{
			Directory.Delete(p, recursive: true);
		}
		else
		{
			File.SetAttributes(p, FileAttributes.Normal);
			File.Delete(p);
		}
	}
}
