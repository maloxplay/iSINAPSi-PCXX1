using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace ISinapsiPCXX1;

internal static class Bsod
{
	internal sealed class Dump
	{
		public string File = "";

		public DateTime When;

		public long Size;

		public uint Code;

		public ulong[] Params = new ulong[4];

		public bool Is64;

		public bool Valid;

		public List<string> Drivers = new List<string>();

		public string Error = "";
	}

	internal static readonly string[] CoreDrivers = new string[46]
	{
		"ntoskrnl.exe", "hal.dll", "kdcom.dll", "ci.dll", "clfs.sys", "tm.sys", "cng.sys", "pci.sys", "acpi.sys", "wdf01000.sys",
		"wdfldr.sys", "msrpc.sys", "ksecdd.sys", "fltmgr.sys", "ntfs.sys", "volmgr.sys", "partmgr.sys", "disk.sys", "classpnp.sys", "storport.sys",
		"tcpip.sys", "ndis.sys", "netio.sys", "fwpkclnt.sys", "win32k.sys", "win32kbase.sys", "win32kfull.sys", "dxgkrnl.sys", "dxgmms2.sys", "fltmgr.sys",
		"mountmgr.sys", "volsnap.sys", "afd.sys", "http.sys", "srv2.sys", "mrxsmb.sys", "rdbss.sys", "npfs.sys", "msfs.sys", "cdd.dll",
		"werkernel.sys", "pshed.dll", "bootvid.dll", "spaceport.sys", "intelpep.sys", "acpiex.sys"
	};

	internal static readonly Dictionary<uint, (string name, string text)> Codes = new Dictionary<uint, (string, string)>
	{
		[10u] = ("IRQL_NOT_LESS_OR_EQUAL", "un driver ha usato memoria non valida a un livello di priorità troppo alto: di solito un driver difettoso o la RAM"),
		[26u] = ("MEMORY_MANAGEMENT", "errore nella gestione della memoria: controllare la RAM (Diagnostica memoria Windows) e i driver"),
		[30u] = ("KMODE_EXCEPTION_NOT_HANDLED", "eccezione non gestita in un driver: aggiornare o rimuovere il driver indicato"),
		[36u] = ("NTFS_FILE_SYSTEM", "errore del file system NTFS: chkdsk e verifica della salute del disco"),
		[59u] = ("SYSTEM_SERVICE_EXCEPTION", "eccezione in un servizio di sistema, spesso driver grafici o antivirus"),
		[80u] = ("PAGE_FAULT_IN_NONPAGED_AREA", "accesso a memoria inesistente: RAM, driver o antivirus"),
		[122u] = ("KERNEL_DATA_INPAGE_ERROR", "impossibile leggere dati dal file di paging: disco o cavo difettoso"),
		[123u] = ("INACCESSIBLE_BOOT_DEVICE", "Windows non raggiunge il disco di avvio: modalità SATA (AHCI/RAID) cambiata o driver di archiviazione"),
		[126u] = ("SYSTEM_THREAD_EXCEPTION_NOT_HANDLED", "eccezione in un thread di sistema: driver indicato nel dump"),
		[127u] = ("UNEXPECTED_KERNEL_MODE_TRAP", "trappola del processore: spesso hardware (RAM, overclock, temperatura)"),
		[159u] = ("DRIVER_POWER_STATE_FAILURE", "un driver non ha gestito sospensione o ripresa: aggiornare driver di rete, grafica o chipset"),
		[160u] = ("INTERNAL_POWER_ERROR", "errore della gestione energetica: BIOS e driver del chipset"),
		[190u] = ("ATTEMPTED_WRITE_TO_READONLY_MEMORY", "un driver ha scritto in memoria di sola lettura"),
		[194u] = ("BAD_POOL_CALLER", "richiesta di memoria non valida da parte di un driver"),
		[196u] = ("DRIVER_VERIFIER_DETECTED_VIOLATION", "Driver Verifier ha individuato un driver difettoso"),
		[197u] = ("DRIVER_CORRUPTED_EXPOOL", "memoria del sistema danneggiata da un driver"),
		[209u] = ("DRIVER_IRQL_NOT_LESS_OR_EQUAL", "un driver ha usato un indirizzo non valido: tipico di driver di rete, Wi-Fi o antivirus"),
		[239u] = ("CRITICAL_PROCESS_DIED", "un processo essenziale di Windows è terminato: file di sistema (sfc /scannow, DISM) o disco"),
		[244u] = ("CRITICAL_OBJECT_TERMINATION", "processo critico terminato: spesso disco o cavo SATA"),
		[252u] = ("ATTEMPTED_EXECUTE_OF_NOEXECUTE_MEMORY", "tentativo di eseguire codice in memoria non eseguibile: driver o malware"),
		[257u] = ("CLOCK_WATCHDOG_TIMEOUT", "un core del processore non risponde: overclock, BIOS, temperatura"),
		[265u] = ("CRITICAL_STRUCTURE_CORRUPTION", "struttura del kernel modificata: driver, RAM o software che altera il kernel"),
		[275u] = ("VIDEO_DXGKRNL_FATAL_ERROR", "errore del sottosistema grafico: driver della scheda video"),
		[278u] = ("VIDEO_TDR_FAILURE", "la scheda video non si è ripresa dopo un blocco: driver video, temperatura o alimentazione"),
		[281u] = ("VIDEO_SCHEDULER_INTERNAL_ERROR", "errore della pianificazione grafica: driver video"),
		[292u] = ("WHEA_UNCORRECTABLE_ERROR", "errore hardware non correggibile (CPU, RAM, scheda madre, alimentazione, overclock)"),
		[307u] = ("DPC_WATCHDOG_VIOLATION", "un driver ha impiegato troppo tempo: spesso firmware SSD o driver di archiviazione"),
		[313u] = ("KERNEL_SECURITY_CHECK_FAILURE", "struttura del kernel danneggiata: driver o RAM"),
		[314u] = ("KERNEL_MODE_HEAP_CORRUPTION", "memoria del kernel danneggiata: driver"),
		[340u] = ("UNEXPECTED_STORE_EXCEPTION", "errore della memoria compressa o del disco: salute del disco"),
		[351u] = ("CONNECTED_STANDBY_WATCHDOG_TIMEOUT_LIVEDUMP", "un componente non ha risposto in standby moderno"),
		[456u] = ("MANUALLY_INITIATED_POWER_BUTTON_HOLD", "arresto forzato tenendo premuto il pulsante di accensione"),
		[3221226010u] = ("STATUS_SYSTEM_PROCESS_TERMINATED", "processo di sistema terminato (winlogon/csrss): file di sistema o aggiornamenti non riusciti"),
		[226u] = ("MANUALLY_INITIATED_CRASH", "arresto avviato volutamente (tastiera o strumento di debug)")
	};

	internal static Dump ParseHeader(byte[] h)
	{
		Dump dump = new Dump();
		if (h.Length < 96)
		{
			dump.Error = "file troppo corto";
			return dump;
		}
		string @string = Encoding.ASCII.GetString(h, 0, 4);
		string string2 = Encoding.ASCII.GetString(h, 4, 4);
		if (@string != "PAGE")
		{
			dump.Error = "intestazione non riconosciuta";
			return dump;
		}
		if (string2 == "DU64")
		{
			dump.Is64 = true;
			dump.Code = BitConverter.ToUInt32(h, 56);
			for (int i = 0; i < 4; i++)
			{
				dump.Params[i] = BitConverter.ToUInt64(h, 64 + 8 * i);
			}
		}
		else
		{
			if (!(string2 == "DUMP"))
			{
				dump.Error = "tipo di dump non riconosciuto";
				return dump;
			}
			dump.Code = BitConverter.ToUInt32(h, 40);
			for (int j = 0; j < 4; j++)
			{
				dump.Params[j] = BitConverter.ToUInt32(h, 44 + 4 * j);
			}
		}
		dump.Valid = true;
		return dump;
	}

	internal static List<string> DriverNames(byte[] data, int max = 40)
	{
		List<string> list = new List<string>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i + 1 < data.Length; i += 2)
		{
			char c = (char)(data[i] | (data[i + 1] << 8));
			if (c >= ' ' && c < '\u007f')
			{
				stringBuilder.Append(c);
				if (stringBuilder.Length < 80)
				{
					continue;
				}
			}
			if (stringBuilder.Length >= 5)
			{
				string text = stringBuilder.ToString();
				int num = text.LastIndexOf('\\');
				string text2 = ((num >= 0) ? text.Substring(num + 1) : text);
				if (text2.EndsWith(".sys", StringComparison.OrdinalIgnoreCase) && text2.Length > 4 && text2.Length <= 40 && text2.All((char ch) => char.IsLetterOrDigit(ch) || ch == '.' || ch == '_' || ch == '-') && hashSet.Add(text2))
				{
					list.Add(text2);
					if (list.Count >= max)
					{
						break;
					}
				}
			}
			stringBuilder.Clear();
		}
		return list;
	}

	internal static List<string> Suspects(IEnumerable<string> drivers)
	{
		return drivers.Where((string d) => !CoreDrivers.Contains<string>(d, StringComparer.OrdinalIgnoreCase)).ToList();
	}

	internal static string Describe(uint code)
	{
		if (!Codes.TryGetValue(code, out (string, string) value))
		{
			return $"0x{code:X8}: codice non in elenco (cercarlo nella «Bug check code reference» di Microsoft)";
		}
		return $"0x{code:X8} {value.Item1}: {value.Item2}";
	}

	public static List<Dump> ReadDumps(string? windowsDir = null, int max = 30)
	{
		string path = windowsDir ?? Environment.GetFolderPath(Environment.SpecialFolder.Windows);
		List<string> list = new List<string>();
		string path2 = Path.Combine(path, "Minidump");
		try
		{
			if (Directory.Exists(path2))
			{
				list.AddRange(Directory.GetFiles(path2, "*.dmp"));
			}
		}
		catch
		{
		}
		string text = Path.Combine(path, "MEMORY.DMP");
		if (File.Exists(text))
		{
			list.Add(text);
		}
		List<Dump> list2 = new List<Dump>();
		foreach (string item in list.OrderByDescending(SafeTime).Take(max))
		{
			Dump dump = new Dump
			{
				File = item
			};
			try
			{
				FileInfo fileInfo = new FileInfo(item);
				dump.When = fileInfo.LastWriteTime;
				dump.Size = fileInfo.Length;
				using FileStream fileStream = new FileStream(item, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
				byte[] array = new byte[4096];
				int count = fileStream.Read(array, 0, array.Length);
				Dump dump2 = ParseHeader(array.Take(count).ToArray());
				dump2.File = item;
				dump2.When = dump.When;
				dump2.Size = dump.Size;
				dump = dump2;
				if (dump.Valid && fileInfo.Length <= 8388608)
				{
					fileStream.Position = 0L;
					byte[] array2 = new byte[fileInfo.Length];
					int num;
					for (int i = 0; i < array2.Length; i += num)
					{
						num = fileStream.Read(array2, i, array2.Length - i);
						if (num <= 0)
						{
							break;
						}
					}
					dump.Drivers = DriverNames(array2);
				}
			}
			catch (UnauthorizedAccessException)
			{
				dump.Error = "accesso negato (servono i privilegi di amministratore)";
			}
			catch (Exception ex2)
			{
				dump.Error = ex2.Message;
			}
			list2.Add(dump);
		}
		return list2;
	}

	private static DateTime SafeTime(string f)
	{
		try
		{
			return File.GetLastWriteTime(f);
		}
		catch
		{
			return DateTime.MinValue;
		}
	}

	public static List<(DateTime when, int id, string text)> ReadEvents(int days = 90, int max = 50)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		List<(DateTime, int, string)> list = new List<(DateTime, int, string)>();
		string text = "*[System[(EventID=1001 and Provider[@Name='Microsoft-Windows-WER-SystemErrorReporting']) or (EventID=41 and Provider[@Name='Microsoft-Windows-Kernel-Power'])] and System[TimeCreated[timediff(@SystemTime) <= " + (long)TimeSpan.FromDays(days).TotalMilliseconds + "]]]";
		try
		{
			EventLogReader val = new EventLogReader(new EventLogQuery("System", (PathType)1, text)
			{
				ReverseDirection = true
			});
			try
			{
				EventRecord val2 = val.ReadEvent();
				while (val2 != null && list.Count < max)
				{
					EventRecord val3 = val2;
					try
					{
						string s;
						try
						{
							s = val2.FormatDescription() ?? "";
						}
						catch
						{
							s = "";
						}
						object obj2;
						if (val2.Id == 41)
						{
							uint? num = BugcheckFrom41(val2);
							if (num.HasValue)
							{
								uint valueOrDefault = num.GetValueOrDefault();
								if (valueOrDefault != 0)
								{
									obj2 = " - " + Describe(valueOrDefault);
									goto IL_00bf;
								}
							}
							obj2 = " (mancanza di corrente, blocco o pulsante tenuto premuto)";
							goto IL_00bf;
						}
						goto IL_00c6;
						IL_00bf:
						s = "Arresto imprevisto (Kernel-Power 41): il sistema si è riavviato senza arresto regolare" + (string?)obj2;
						goto IL_00c6;
						IL_00c6:
						list.Add((val2.TimeCreated ?? DateTime.MinValue, val2.Id, OneLine(s)));
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
					val2 = val.ReadEvent();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			list.Add((DateTime.Now, 0, "Registro eventi non leggibile: " + ex.Message));
		}
		return list;
	}

	private static uint? BugcheckFrom41(EventRecord e)
	{
		try
		{
			return (e.Properties.Count > 0) ? new uint?(Convert.ToUInt32(e.Properties[0].Value, CultureInfo.InvariantCulture)) : null;
		}
		catch
		{
			return null;
		}
	}

	private static string OneLine(string s)
	{
		string text = string.Join(" ", s.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)).Trim();
		if (text.Length <= 400)
		{
			return text;
		}
		return text.Substring(0, 400) + "…";
	}
}
