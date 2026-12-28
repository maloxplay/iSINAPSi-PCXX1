using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading;

namespace ISinapsiPCXX1;

internal static class SecureDelete
{
	public enum Level
	{
		Rapido,
		Standard,
		Rafforzato,
		Estremo
	}

	public enum Pattern
	{
		Zero,
		One,
		Random
	}

	public enum DiskKind
	{
		Sconosciuto,
		Hdd,
		Ssd,
		Usb,
		Rete
	}

	public sealed class Plan
	{
		public readonly List<string> Files = new List<string>();

		public readonly List<string> Dirs = new List<string>();

		public readonly List<string> Links = new List<string>();

		public readonly List<string> Blocked = new List<string>();

		public readonly List<string> Skipped = new List<string>();

		public long Bytes;
	}

	public sealed class Result
	{
		public int Wiped;

		public int Failed;

		public int LinksRemoved;

		public int DirsRemoved;

		public long BytesWritten;

		public bool Cancelled;

		public long FreeSpaceWiped = -1L;

		public readonly List<string> Errors = new List<string>();
	}

	public const string TypedWord = "ELIMINA";

	public static readonly DateTime ZeroTime = new DateTime(1980, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	public const int Chunk = 1048576;

	public static bool TypedOk(string? s)
	{
		return string.Equals((s ?? "").Trim(), "ELIMINA", StringComparison.Ordinal);
	}

	public static string Summary(Plan p, Level l, DiskKind k)
	{
		return $"File da sovrascrivere ed eliminare: {p.Files.Count:N0} ({SpaceScanner.Human(p.Bytes)})\nCartelle: {p.Dirs.Count:N0}" + ((p.Links.Count > 0) ? $"\nCollegamenti/giunzioni: {p.Links.Count} (si rimuove solo il collegamento, la destinazione non viene toccata)" : "") + ((p.Blocked.Count > 0) ? $"\nPercorsi BLOCCATI e saltati: {p.Blocked.Count}" : "") + ((p.Skipped.Count > 0) ? $"\nNon leggibili e saltati: {p.Skipped.Count}" : "") + "\nLivello: " + Describe(l) + "\nDisco: " + KindText(k);
	}

	public static Pattern[] Passes(Level l)
	{
		return l switch
		{
			Level.Rapido => new Pattern[1], 
			Level.Standard => new Pattern[1] { Pattern.Random }, 
			Level.Rafforzato => new Pattern[3]
			{
				Pattern.Zero,
				Pattern.One,
				Pattern.Random
			}, 
			_ => Enumerable.Repeat(Pattern.Random, 7).ToArray(), 
		};
	}

	public static bool Verify(Level l)
	{
		return l == Level.Estremo;
	}

	public static int Renames(Level l)
	{
		if (l != Level.Estremo)
		{
			return 1;
		}
		return 3;
	}

	public static string Describe(Level l)
	{
		return l switch
		{
			Level.Rapido => "Rapido - 1 passaggio di zeri", 
			Level.Standard => "Standard - 1 passaggio casuale (NIST SP 800-88 Clear)", 
			Level.Rafforzato => "Rafforzato - 3 passaggi (zeri, uni, casuale)", 
			_ => "Estremo - 7 passaggi casuali con verifica, rinomina ripetuta, troncamento, date azzerate", 
		};
	}

	public static string BlockReason(string path)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			return "percorso vuoto";
		}
		string full;
		try
		{
			full = Path.GetFullPath(path).TrimEnd('\\', '/');
		}
		catch
		{
			return "percorso non valido";
		}
		bool Under(string root)
		{
			if (!string.IsNullOrEmpty(root))
			{
				if (!full.Equals(root.TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase))
				{
					string text5 = full;
					string text6 = root.TrimEnd('\\', '/');
					char directorySeparatorChar = Path.DirectorySeparatorChar;
					return text5.StartsWith(text6 + directorySeparatorChar, StringComparison.OrdinalIgnoreCase);
				}
				return true;
			}
			return false;
		}
		if (full.Length == 0 || full.Length <= 3 || Path.GetPathRoot(full)?.TrimEnd('\\', '/') == full)
		{
			return "radice di un'unità";
		}
		if (full.StartsWith("\\\\", StringComparison.Ordinal) && full.Split(new char[1] { '\\' }, StringSplitOptions.RemoveEmptyEntries).Length <= 2)
		{
			return "radice di una condivisione di rete";
		}
		(string, string)[] array = new(string, string)[7]
		{
			(F(Environment.SpecialFolder.Windows), "cartella di Windows"),
			(F(Environment.SpecialFolder.System), "cartella di sistema"),
			(F(Environment.SpecialFolder.ProgramFiles), "Program Files"),
			(F(Environment.SpecialFolder.ProgramFilesX86), "Program Files (x86)"),
			(F(Environment.SpecialFolder.CommonApplicationData), "ProgramData"),
			(AppPaths.DataDir, "dati di iSINAPSi PCXX1"),
			(AppDomain.CurrentDomain.BaseDirectory, "cartella di iSINAPSi PCXX1")
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (root2, result) = array[i];
			if (Under(root2))
			{
				return result;
			}
		}
		string text = F(Environment.SpecialFolder.UserProfile);
		string text2 = (string.IsNullOrEmpty(text) ? "" : (Path.GetDirectoryName(text) ?? ""));
		string[] array2 = new string[12]
		{
			text,
			text2,
			F(Environment.SpecialFolder.ApplicationData),
			F(Environment.SpecialFolder.LocalApplicationData),
			F(Environment.SpecialFolder.DesktopDirectory),
			F(Environment.SpecialFolder.Personal),
			F(Environment.SpecialFolder.MyPictures),
			F(Environment.SpecialFolder.MyMusic),
			F(Environment.SpecialFolder.MyVideos),
			F(Environment.SpecialFolder.StartMenu),
			F(Environment.SpecialFolder.CommonDesktopDirectory),
			Path.Combine(text, "Downloads")
		};
		foreach (string text3 in array2)
		{
			if (!string.IsNullOrEmpty(text3) && full.Equals(text3.TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase))
			{
				return "cartella del profilo utente (scegli i file o le sottocartelle al suo interno)";
			}
		}
		string text4 = full.ToLowerInvariant();
		if (text4.Contains("\\appdata\\local\\microsoft") || text4.Contains("\\appdata\\roaming\\microsoft") || text4.Contains("\\windowsapps") || text4.Contains("\\system volume information") || text4.Contains("\\$recycle.bin"))
		{
			return "cartella di sistema dell'utente";
		}
		if (Path.DirectorySeparatorChar == '\\' && Uninstaller.IsProtectedPath(full) && Under(text2))
		{
			return "cartella protetta del profilo";
		}
		return "";
		static string F(Environment.SpecialFolder f)
		{
			try
			{
				return Environment.GetFolderPath(f);
			}
			catch
			{
				return "";
			}
		}
	}

	public static Plan Build(IEnumerable<string> targets, CancellationToken ct)
	{
		Plan plan = new Plan();
		foreach (string item in (from x in targets
			select x.Trim() into x
			where x != ""
			select x).Distinct<string>(StringComparer.OrdinalIgnoreCase))
		{
			string text = BlockReason(item);
			if (text != "")
			{
				plan.Blocked.Add(item + " - " + text);
				continue;
			}
			try
			{
				FileAttributes attributes = File.GetAttributes(item);
				if ((attributes & FileAttributes.ReparsePoint) != 0)
				{
					plan.Links.Add(item);
					continue;
				}
				if ((attributes & FileAttributes.Directory) != 0)
				{
					Walk(item, plan, ct);
					continue;
				}
				plan.Files.Add(item);
				plan.Bytes += new FileInfo(item).Length;
			}
			catch (Exception ex)
			{
				plan.Skipped.Add(item + " - " + ex.Message);
			}
		}
		return plan;
	}

	private static void Walk(string dir, Plan p, CancellationToken ct)
	{
		Stack<string> stack = new Stack<string>();
		stack.Push(dir);
		List<string> list = new List<string>();
		while (stack.Count > 0)
		{
			ct.ThrowIfCancellationRequested();
			string text = stack.Pop();
			list.Add(text);
			IEnumerable<string> enumerable;
			try
			{
				enumerable = Directory.EnumerateFileSystemEntries(text).ToList();
			}
			catch (Exception ex)
			{
				p.Skipped.Add(text + " - " + ex.Message);
				continue;
			}
			foreach (string item in enumerable)
			{
				FileAttributes attributes;
				try
				{
					attributes = File.GetAttributes(item);
				}
				catch (Exception ex2)
				{
					p.Skipped.Add(item + " - " + ex2.Message);
					continue;
				}
				if ((attributes & FileAttributes.ReparsePoint) != 0)
				{
					p.Links.Add(item);
					continue;
				}
				if ((attributes & FileAttributes.Directory) != 0)
				{
					stack.Push(item);
					continue;
				}
				p.Files.Add(item);
				try
				{
					p.Bytes += new FileInfo(item).Length;
				}
				catch
				{
				}
			}
		}
		list.Reverse();
		p.Dirs.AddRange(list);
	}

	public static DiskKind Kind(string path)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected O, but got Unknown
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected O, but got Unknown
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Expected O, but got Unknown
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected O, but got Unknown
		try
		{
			string fullPath = Path.GetFullPath(path);
			if (fullPath.StartsWith("\\\\", StringComparison.Ordinal))
			{
				return DiskKind.Rete;
			}
			string text = Path.GetPathRoot(fullPath) ?? "";
			DriveInfo driveInfo = new DriveInfo(text);
			if (driveInfo.DriveType == DriveType.Network)
			{
				return DiskKind.Rete;
			}
			if (driveInfo.DriveType == DriveType.Removable)
			{
				return DiskKind.Usb;
			}
			if (Path.DirectorySeparatorChar != '\\' || text.Length < 2)
			{
				return DiskKind.Sconosciuto;
			}
			ManagementScope val = new ManagementScope("\\\\.\\root\\Microsoft\\Windows\\Storage");
			uint? num = null;
			ManagementObjectSearcher val2 = new ManagementObjectSearcher(val, new ObjectQuery($"SELECT DiskNumber FROM MSFT_Partition WHERE DriveLetter = '{text[0]}'"));
			((ManagementOptions)val2.Options).Timeout = TimeSpan.FromSeconds(10.0);
			ManagementObjectSearcher val3 = val2;
			try
			{
				var enumerator = val3.Get().GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						ManagementObject val4 = (ManagementObject)enumerator.Current;
						ManagementObject val5 = val4;
						try
						{
							num = Convert.ToUInt32(((ManagementBaseObject)val4)["DiskNumber"]);
						}
						finally
						{
							((IDisposable)val5)?.Dispose();
						}
					}
				}
				finally
				{
					((IDisposable)enumerator)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
			if (!num.HasValue)
			{
				return DiskKind.Sconosciuto;
			}
			ManagementObjectSearcher val6 = new ManagementObjectSearcher(val, new ObjectQuery($"SELECT MediaType, BusType FROM MSFT_PhysicalDisk WHERE DeviceId = '{num}'"));
			((ManagementOptions)val6.Options).Timeout = TimeSpan.FromSeconds(10.0);
			ManagementObjectSearcher val7 = val6;
			try
			{
				var enumerator = val7.Get().GetEnumerator();
				try
				{
					if (enumerator.MoveNext())
					{
						ManagementObject val8 = (ManagementObject)enumerator.Current;
						ManagementObject val5 = val8;
						try
						{
							return FromWmi(Convert.ToInt32(((ManagementBaseObject)val8)["MediaType"] ?? ((object)0)), Convert.ToInt32(((ManagementBaseObject)val8)["BusType"] ?? ((object)0)));
						}
						finally
						{
							((IDisposable)val5)?.Dispose();
						}
					}
				}
				finally
				{
					((IDisposable)enumerator)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val7)?.Dispose();
			}
		}
		catch
		{
		}
		return DiskKind.Sconosciuto;
	}

	public static DiskKind FromWmi(int mediaType, int busType)
	{
		if (busType != 7 && busType != 12 && busType != 13)
		{
			switch (mediaType)
			{
			default:
				return DiskKind.Sconosciuto;
			case 3:
				return DiskKind.Hdd;
			case 4:
			case 5:
				return DiskKind.Ssd;
			}
		}
		return DiskKind.Usb;
	}

	public static string KindText(DiskKind k)
	{
		return k switch
		{
			DiskKind.Hdd => "disco magnetico (HDD)", 
			DiskKind.Ssd => "unità a stato solido (SSD)", 
			DiskKind.Usb => "unità USB o scheda di memoria", 
			DiskKind.Rete => "percorso di rete", 
			_ => "tipo di disco non determinato", 
		};
	}

	public static string Warning(DiskKind k)
	{
		switch (k)
		{
		case DiskKind.Hdd:
			return "Disco magnetico: la sovrascrittura rende i dati non recuperabili con gli strumenti software comuni (NIST SP 800-88: un passaggio è «Clear»). Copie in altre posizioni (backup, cache, punti di ripristino, copie shadow) non vengono toccate.";
		case DiskKind.Ssd:
		case DiskKind.Usb:
			return "ATTENZIONE: su SSD, chiavette USB e schede di memoria la sovrascrittura NON garantisce l'irrecuperabilità: il controller distribuisce le scritture (wear leveling), usa aree di riserva e TRIM, quindi copie dei dati possono restare in celle non raggiungibili dal sistema. Per una cancellazione affidabile: cifratura completa con BitLocker (prima di salvare dati sensibili) oppure Secure Erase / Sanitize con lo strumento del produttore sull'intera unità.";
		case DiskKind.Rete:
			return "ATTENZIONE: su un percorso di rete la sovrascrittura avviene sul server (snapshot, versioni precedenti, cache e RAID possono conservare copie): l'irrecuperabilità non può essere garantita da questo PC.";
		default:
			return "Tipo di disco non determinato: se è un SSD o una chiavetta la sovrascrittura non garantisce l'irrecuperabilità (wear leveling, TRIM). Valuta BitLocker o il Secure Erase del produttore.";
		}
	}

	public static long Work(Plan p, Level l)
	{
		return Math.Max(1L, p.Bytes * Passes(l).Length * ((!Verify(l)) ? 1 : 2));
	}

	public static void Fill(byte[] buf, int n, Pattern pt, RandomNumberGenerator rng)
	{
		int num;
		switch (pt)
		{
		case Pattern.Random:
		{
			byte[] array = new byte[n];
			rng.GetBytes(array);
			Buffer.BlockCopy(array, 0, buf, 0, n);
			return;
		}
		default:
			num = 0;
			break;
		case Pattern.One:
			num = 255;
			break;
		}
		byte b = (byte)num;
		for (int i = 0; i < n; i++)
		{
			buf[i] = b;
		}
	}

	public static string RandomName(int len, RandomNumberGenerator rng)
	{
		byte[] array = new byte[Math.Max(8, Math.Min(len, 40))];
		rng.GetBytes(array);
		return new string(array.Select((byte x) => "abcdefghijklmnopqrstuvwxyz0123456789"[x % "abcdefghijklmnopqrstuvwxyz0123456789".Length]).ToArray());
	}

	public static Result Run(Plan p, Level l, CancellationToken ct, Action<long, string>? progress, Action<string>? log)
	{
		Result result = new Result();
		Pattern[] array = Passes(l);
		bool flag = Verify(l);
		long num = 0L;
		using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
		{
			byte[] array2 = new byte[1048576];
			byte[] array3 = (flag ? new byte[1048576] : null);
			foreach (string file in p.Files)
			{
				if (ct.IsCancellationRequested)
				{
					result.Cancelled = true;
					break;
				}
				long num2 = 0L;
				try
				{
					FileAttributes attributes = File.GetAttributes(file);
					if ((attributes & FileAttributes.ReparsePoint) != 0)
					{
						File.Delete(file);
						result.LinksRemoved++;
						continue;
					}
					if ((attributes & (FileAttributes.ReadOnly | FileAttributes.Hidden | FileAttributes.System)) != 0)
					{
						File.SetAttributes(file, FileAttributes.Normal);
					}
					using (FileStream fileStream = new FileStream(file, FileMode.Open, FileAccess.ReadWrite, FileShare.None, 4096, FileOptions.WriteThrough))
					{
						num2 = fileStream.Length;
						Pattern[] array4 = array;
						foreach (Pattern pt in array4)
						{
							fileStream.Position = 0L;
							for (long num3 = 0L; num3 < num2; num3 += 1048576)
							{
								if (ct.IsCancellationRequested)
								{
									result.Cancelled = true;
									break;
								}
								int num4 = (int)Math.Min(1048576L, num2 - num3);
								Fill(array2, num4, pt, rng);
								fileStream.Position = num3;
								fileStream.Write(array2, 0, num4);
								fileStream.Flush(flushToDisk: true);
								result.BytesWritten += num4;
								num += num4;
								if (flag)
								{
									fileStream.Position = num3;
									int num5;
									for (int j = 0; j < num4; j += num5)
									{
										num5 = fileStream.Read(array3, j, num4 - j);
										if (num5 <= 0)
										{
											break;
										}
									}
									for (int k = 0; k < num4; k++)
									{
										if (array3[k] != array2[k])
										{
											throw new IOException("verifica di lettura non riuscita all'offset " + (num3 + k));
										}
									}
									num += num4;
								}
								progress?.Invoke(num, file);
							}
							if (result.Cancelled)
							{
								break;
							}
						}
						if (result.Cancelled)
						{
							result.Errors.Add(file + " - annullato durante la sovrascrittura (file NON eliminato, parzialmente sovrascritto)");
							break;
						}
						if (l == Level.Estremo)
						{
							fileStream.SetLength(0L);
							fileStream.Flush(flushToDisk: true);
						}
					}
					string text = file;
					if (l == Level.Estremo)
					{
						try
						{
							File.SetCreationTimeUtc(text, ZeroTime);
							File.SetLastWriteTimeUtc(text, ZeroTime);
							File.SetLastAccessTimeUtc(text, ZeroTime);
						}
						catch
						{
						}
					}
					for (int m = 0; m < Renames(l); m++)
					{
						string text2 = Path.Combine(Path.GetDirectoryName(text), RandomName(Path.GetFileName(text).Length, rng));
						if (!File.Exists(text2) && !Directory.Exists(text2))
						{
							File.Move(text, text2);
							text = text2;
						}
					}
					File.Delete(text);
					result.Wiped++;
					continue;
				}
				catch (IOException ex) when (IsInUse(ex))
				{
					result.Failed++;
					result.Errors.Add(file + " - in uso da un altro programma: non toccato (chiudi il programma e riprova)");
					num += num2 * array.Length * ((!flag) ? 1 : 2);
					continue;
				}
				catch (Exception ex2)
				{
					result.Failed++;
					result.Errors.Add(file + " - " + ex2.Message);
					continue;
				}
			}
			if (!result.Cancelled)
			{
				foreach (string link in p.Links)
				{
					try
					{
						if (Directory.Exists(link))
						{
							Directory.Delete(link, recursive: false);
						}
						else
						{
							File.Delete(link);
						}
						result.LinksRemoved++;
					}
					catch (Exception ex3)
					{
						result.Errors.Add(link + " - collegamento non rimosso: " + ex3.Message);
					}
				}
				foreach (string dir in p.Dirs)
				{
					try
					{
						if (!Directory.Exists(dir))
						{
							continue;
						}
						if (Directory.EnumerateFileSystemEntries(dir).Any())
						{
							result.Errors.Add(dir + " - cartella non vuota (elementi non eliminati): lasciata");
							continue;
						}
						string path = dir;
						if (l == Level.Estremo)
						{
							string text3 = Path.Combine(Path.GetDirectoryName(dir), RandomName(Path.GetFileName(dir).Length, rng));
							if (!Directory.Exists(text3) && !File.Exists(text3))
							{
								Directory.Move(dir, text3);
								path = text3;
							}
						}
						Directory.Delete(path, recursive: false);
						result.DirsRemoved++;
					}
					catch (Exception ex4)
					{
						result.Errors.Add(dir + " - " + ex4.Message);
					}
				}
			}
		}
		log?.Invoke($"Sovrascritti ed eliminati {result.Wiped} file, {result.Failed} non riusciti, {result.LinksRemoved} collegamenti rimossi (destinazioni non toccate), {result.DirsRemoved} cartelle.");
		return result;
	}

	private static bool IsInUse(IOException ex)
	{
		int num = Marshal.GetHRForException(ex) & 0xFFFF;
		if (num != 32)
		{
			return num == 33;
		}
		return true;
	}

	public static long WipeFreeSpace(string folder, CancellationToken ct, Action<long, long>? progress)
	{
		string? obj = Path.GetPathRoot(Path.GetFullPath(folder)) ?? folder;
		string b = Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows)) ?? "";
		long num = (string.Equals(obj, b, StringComparison.OrdinalIgnoreCase) ? 536870912 : 67108864);
		long availableFreeSpace = new DriveInfo(obj).AvailableFreeSpace;
		long num2 = Math.Max(0L, availableFreeSpace - num);
		string path = Path.Combine(folder, "PCXX1-spazio-libero-" + Guid.NewGuid().ToString("N").Substring(0, 8) + ".bin");
		long num3 = 0L;
		byte[] buffer = new byte[1048576];
		try
		{
			using FileStream fileStream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, FileOptions.WriteThrough);
			while (num3 < num2 && !ct.IsCancellationRequested)
			{
				int num4 = (int)Math.Min(1048576L, num2 - num3);
				try
				{
					fileStream.Write(buffer, 0, num4);
				}
				catch (IOException)
				{
					break;
				}
				num3 += num4;
				progress?.Invoke(num3, num2);
			}
			try
			{
				fileStream.Flush(flushToDisk: true);
			}
			catch
			{
			}
		}
		finally
		{
			try
			{
				File.Delete(path);
			}
			catch
			{
			}
		}
		return num3;
	}
}
