using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Linq;

namespace ISinapsiPCXX1;

internal static class OfflineBsod
{
	public static List<Bsod.Dump> ScanMinidumps(string windowsDir)
	{
		List<Bsod.Dump> list = new List<Bsod.Dump>();
		string dir = Path.Combine(windowsDir, "Minidump");
		if (!Directory.Exists(dir))
		{
			return list;
		}
		foreach (string file in Directory.GetFiles(dir, "*.dmp").OrderByDescending(File.GetLastWriteTime))
		{
			Bsod.Dump dump = new Bsod.Dump
			{
				File = file,
				When = File.GetLastWriteTime(file),
				Size = new FileInfo(file).Length
			};
			try
			{
				byte[] header = new byte[Math.Min(4096, (int)Math.Min(dump.Size, 65536))];
				using (FileStream fs = File.OpenRead(file))
				{
					int n = fs.Read(header, 0, header.Length);
					if (n < header.Length)
					{
						Array.Resize(ref header, n);
					}
				}
				Bsod.Dump parsed = Bsod.ParseHeader(header);
				dump.Code = parsed.Code;
				dump.Params = parsed.Params;
				dump.Is64 = parsed.Is64;
				dump.Valid = parsed.Valid;
				dump.Error = parsed.Error;
				byte[] all = File.ReadAllBytes(file);
				dump.Drivers = Bsod.DriverNames(all);
			}
			catch (Exception ex)
			{
				dump.Error = ex.Message;
			}
			list.Add(dump);
		}
		return list;
	}

	public static List<string> CriticalEvents(string windowsDir, int max = 40)
	{
		List<string> lines = new List<string>();
		string evtx = Path.Combine(windowsDir, "System32", "winevt", "Logs", "System.evtx");
		if (!File.Exists(evtx))
		{
			lines.Add("System.evtx non trovato in " + evtx);
			return lines;
		}
		try
		{
			EventLogQuery q = new EventLogQuery(evtx, PathType.FilePath, "*[System[(Level=1 or Level=2)]]");
			using EventLogReader reader = new EventLogReader(q);
			for (int i = 0; i < max; i++)
			{
				using EventRecord? rec = reader.ReadEvent();
				if (rec == null)
				{
					break;
				}
				string time = rec.TimeCreated?.ToString("dd/MM/yyyy HH:mm:ss") ?? "?";
				string msg;
				try
				{
					msg = rec.FormatDescription() ?? "";
				}
				catch
				{
					msg = "";
				}
				if (msg.Length > 180)
				{
					msg = msg.Substring(0, 180) + "…";
				}
				lines.Add(time + "  Id " + rec.Id + "  " + rec.ProviderName + "  " + msg.Replace("\r", " ").Replace("\n", " "));
			}
		}
		catch (Exception ex)
		{
			lines.Add("Lettura eventi offline non riuscita: " + ex.Message);
			try
			{
				string output = OfflineWindows.RunCapture(ProcessRunner.Sys32("wevtutil.exe"), "qe \"" + evtx + "\" /lf:true /c:" + max + " /rd:true /f:text");
				lines.AddRange(output.Replace("\r\n", "\n").Split('\n').Where(l => l.Trim().Length > 0).Take(max));
			}
			catch (Exception ex2)
			{
				lines.Add("wevtutil: " + ex2.Message);
			}
		}
		return lines;
	}
}
