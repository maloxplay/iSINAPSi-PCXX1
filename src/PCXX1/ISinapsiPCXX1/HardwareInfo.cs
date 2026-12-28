using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Management;

namespace ISinapsiPCXX1;

internal static class HardwareInfo
{
	internal sealed class Sensor
	{
		public string Category = "";

		public string Name = "";

		public string Value = "";

		public string Note = "";

		public int Level;
	}

	internal static double TenthKelvinToC(double tenths)
	{
		return Math.Round(tenths / 10.0 - 273.15, 1);
	}

	internal static double KelvinToC(double k)
	{
		return Math.Round(k - 273.15, 1);
	}

	internal static int TempLevel(double c, double warn = 80.0, double crit = 95.0)
	{
		if (!(c <= 0.0) && !(c > 130.0))
		{
			if (!(c >= crit))
			{
				if (!(c >= warn))
				{
					return 1;
				}
				return 2;
			}
			return 3;
		}
		return -1;
	}

	internal static int DiskTempLevel(double c, bool ssd)
	{
		if (!ssd)
		{
			return TempLevel(c, 50.0, 60.0);
		}
		return TempLevel(c, 70.0, 80.0);
	}

	internal static double? BatteryWear(long design, long full)
	{
		if (design <= 0 || full <= 0 || (double)full > (double)design * 1.5)
		{
			return null;
		}
		return Math.Round(Math.Max(0.0, (1.0 - (double)full / (double)design) * 100.0), 1);
	}

	internal static int WearLevel(double wear)
	{
		if (!(wear >= 40.0))
		{
			if (!(wear >= 20.0))
			{
				return 1;
			}
			return 2;
		}
		return 3;
	}

	internal static string BatteryStatusText(int s)
	{
		return s switch
		{
			1 => "in scarica", 
			2 => "alimentazione da rete", 
			3 => "carica completa", 
			4 => "bassa", 
			5 => "critica", 
			6 => "in carica", 
			7 => "in carica (alta)", 
			8 => "in carica (bassa)", 
			9 => "in carica (critica)", 
			10 => "non definito", 
			11 => "parzialmente carica", 
			_ => "sconosciuto", 
		};
	}

	internal static (string text, int level) DiskHealth(int h)
	{
		return h switch
		{
			0 => (text: "integro", level: 1), 
			1 => (text: "avviso", level: 2), 
			2 => (text: "non integro", level: 3), 
			_ => (text: "sconosciuto", level: -1), 
		};
	}

	internal static string Bytes(long b)
	{
		string[] array = new string[5] { "B", "KB", "MB", "GB", "TB" };
		double num = b;
		int num2 = 0;
		while (num >= 1024.0 && num2 < array.Length - 1)
		{
			num /= 1024.0;
			num2++;
		}
		return num.ToString((num2 == 0) ? "0" : "0.0", CultureInfo.GetCultureInfo("it-IT")) + " " + array[num2];
	}

	internal static string Symbol(int level)
	{
		return level switch
		{
			1 => "●", 
			2 => "▲", 
			3 => "×", 
			-1 => "○", 
			_ => "·", 
		};
	}

	private static string C(double c)
	{
		return c.ToString("0.0", CultureInfo.GetCultureInfo("it-IT")) + " °C";
	}

	private static IEnumerable<ManagementObject> Query(string wql, string scope = "root\\cimv2")
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0017: Expected O, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		List<ManagementObject> list = new List<ManagementObject>();
		try
		{
			ManagementObjectSearcher val = new ManagementObjectSearcher(new ManagementScope(scope), new ObjectQuery(wql));
			((ManagementOptions)val.Options).Timeout = TimeSpan.FromSeconds(10.0);
			ManagementObjectSearcher val2 = val;
			try
			{
				var enumerator = val2.Get().GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						ManagementObject item = (ManagementObject)enumerator.Current;
						list.Add(item);
					}
				}
				finally
				{
					((IDisposable)enumerator)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch
		{
		}
		return list;
	}

	private static string S(ManagementBaseObject o, string p)
	{
		try
		{
			return Convert.ToString(o[p], CultureInfo.InvariantCulture)?.Trim() ?? "";
		}
		catch
		{
			return "";
		}
	}

	private static long L(ManagementBaseObject o, string p)
	{
		try
		{
			object obj = o[p];
			return (obj == null) ? (-1) : Convert.ToInt64(obj, CultureInfo.InvariantCulture);
		}
		catch
		{
			return -1L;
		}
	}

	public static List<Sensor> Read()
	{
		List<Sensor> r = new List<Sensor>();
		foreach (ManagementObject item in Query("SELECT Name, NumberOfCores, NumberOfLogicalProcessors, CurrentClockSpeed, MaxClockSpeed, LoadPercentage FROM Win32_Processor"))
		{
			Add("CPU", S((ManagementBaseObject)(object)item, "Name"), string.Format("{0} core / {1} thread", L((ManagementBaseObject)(object)item, "NumberOfCores"), L((ManagementBaseObject)(object)item, "NumberOfLogicalProcessors")));
			long num = L((ManagementBaseObject)(object)item, "LoadPercentage");
			Add("CPU", "Carico", (num >= 0) ? (num + " %") : "n/d", (num < 0) ? (-1) : ((num < 95) ? 1 : 2));
			Add("CPU", "Frequenza", string.Format("{0} / {1} MHz", L((ManagementBaseObject)(object)item, "CurrentClockSpeed"), L((ManagementBaseObject)(object)item, "MaxClockSpeed")));
		}
		foreach (ManagementObject item2 in Query("SELECT TotalVisibleMemorySize, FreePhysicalMemory, LastBootUpTime FROM Win32_OperatingSystem"))
		{
			long num2 = L((ManagementBaseObject)(object)item2, "TotalVisibleMemorySize") * 1024;
			long num3 = L((ManagementBaseObject)(object)item2, "FreePhysicalMemory") * 1024;
			if (num2 > 0)
			{
				double num4 = 100.0 * (double)(num2 - num3) / (double)num2;
				Add("Memoria", "RAM in uso", $"{Bytes(num2 - num3)} di {Bytes(num2)} ({num4:0} %)", (!(num4 >= 90.0)) ? 1 : 2);
			}
			try
			{
				DateTime dateTime = ManagementDateTimeConverter.ToDateTime(S((ManagementBaseObject)(object)item2, "LastBootUpTime"));
				TimeSpan timeSpan = DateTime.Now - dateTime;
				Add("Sistema", "Acceso da", $"{(int)timeSpan.TotalDays} g {timeSpan.Hours} h (dal {dateTime:dd/MM/yyyy HH:mm})", (!(timeSpan.TotalDays >= 30.0)) ? 1 : 2, (timeSpan.TotalDays >= 30.0) ? "consigliato un riavvio" : "");
			}
			catch
			{
			}
		}
		List<ManagementObject> list = Query("SELECT Capacity, Speed, Manufacturer, DeviceLocator FROM Win32_PhysicalMemory").ToList();
		if (list.Count > 0)
		{
			Add("Memoria", "Moduli", string.Join(", ", list.Select((ManagementObject m) => S((ManagementBaseObject)(object)m, "DeviceLocator") + " " + Bytes(L((ManagementBaseObject)(object)m, "Capacity")) + ((L((ManagementBaseObject)(object)m, "Speed") > 0) ? string.Format(" {0} MHz", L((ManagementBaseObject)(object)m, "Speed")) : ""))));
		}
		foreach (ManagementObject item3 in Query("SELECT Name, DriverVersion, CurrentHorizontalResolution, CurrentVerticalResolution FROM Win32_VideoController"))
		{
			Add("GPU", S((ManagementBaseObject)(object)item3, "Name"), ((L((ManagementBaseObject)(object)item3, "CurrentHorizontalResolution") > 0) ? string.Format("{0}x{1}  ", L((ManagementBaseObject)(object)item3, "CurrentHorizontalResolution"), L((ManagementBaseObject)(object)item3, "CurrentVerticalResolution")) : "") + "driver " + S((ManagementBaseObject)(object)item3, "DriverVersion"));
		}
		int num5 = 0;
		foreach (ManagementObject item4 in Query("SELECT Name, HighPrecisionTemperature, Temperature FROM Win32_PerfFormattedData_Counters_ThermalZoneInformation"))
		{
			long num6 = L((ManagementBaseObject)(object)item4, "HighPrecisionTemperature");
			long num7 = L((ManagementBaseObject)(object)item4, "Temperature");
			double num8 = ((num6 > 0) ? TenthKelvinToC(num6) : ((num7 > 0) ? KelvinToC(num7) : double.NaN));
			if (!double.IsNaN(num8))
			{
				int num9 = TempLevel(num8);
				num5++;
				Add("Temperature", "Zona ACPI " + S((ManagementBaseObject)(object)item4, "Name").Replace("\\_TZ.", ""), (num9 < 0) ? "non attendibile" : C(num8), num9);
			}
		}
		if (num5 == 0)
		{
			foreach (ManagementObject item5 in Query("SELECT InstanceName, CurrentTemperature FROM MSAcpi_ThermalZoneTemperature", "root\\WMI"))
			{
				double c = TenthKelvinToC(L((ManagementBaseObject)(object)item5, "CurrentTemperature"));
				int num10 = TempLevel(c);
				num5++;
				Add("Temperature", "Zona ACPI " + S((ManagementBaseObject)(object)item5, "InstanceName"), (num10 < 0) ? "non attendibile" : C(c), num10);
			}
		}
		if (num5 == 0)
		{
			Add("Temperature", "Zone termiche ACPI", "non esposte da questo PC", -1, "molti PC fissi non le pubblicano a Windows");
		}
		foreach (ManagementObject item6 in Query("SELECT ObjectId, DeviceId, FriendlyName, MediaType, HealthStatus, Size, BusType FROM MSFT_PhysicalDisk", "root\\Microsoft\\Windows\\Storage"))
		{
			string text = S((ManagementBaseObject)(object)item6, "FriendlyName");
			bool flag = L((ManagementBaseObject)(object)item6, "MediaType") == 4;
			var (text2, level2) = DiskHealth((int)L((ManagementBaseObject)(object)item6, "HealthStatus"));
			Add("Dischi", text, (flag ? "SSD" : ((L((ManagementBaseObject)(object)item6, "MediaType") == 3) ? "HDD" : "disco")) + " " + Bytes(L((ManagementBaseObject)(object)item6, "Size")) + ", salute: " + text2, level2);
			try
			{
				foreach (ManagementObject item7 in Query("ASSOCIATORS OF {MSFT_PhysicalDisk.ObjectId=\"" + S((ManagementBaseObject)(object)item6, "ObjectId").Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"} WHERE ResultClass = MSFT_StorageReliabilityCounter", "root\\Microsoft\\Windows\\Storage"))
				{
					long num11 = L((ManagementBaseObject)(object)item7, "Temperature");
					long num12 = L((ManagementBaseObject)(object)item7, "TemperatureMax");
					if (num11 > 0)
					{
						Add("Dischi", text + " - temperatura", C(num11) + ((num12 > 0) ? $" (max {num12} °C)" : ""), DiskTempLevel(num11, flag));
					}
					long num13 = L((ManagementBaseObject)(object)item7, "Wear");
					if (num13 >= 0 && flag)
					{
						Add("Dischi", text + " - usura SSD", num13 + " %", (num13 >= 90) ? 3 : ((num13 < 70) ? 1 : 2));
					}
					long num14 = L((ManagementBaseObject)(object)item7, "PowerOnHours");
					if (num14 > 0)
					{
						Add("Dischi", text + " - ore di accensione", num14.ToString("N0", CultureInfo.GetCultureInfo("it-IT")) + " h");
					}
					long num15 = L((ManagementBaseObject)(object)item7, "ReadErrorsUncorrected");
					if (num15 > 0)
					{
						Add("Dischi", text + " - errori di lettura non corretti", num15.ToString(), 3);
					}
				}
			}
			catch
			{
			}
		}
		List<ManagementObject> list2 = Query("SELECT Name, EstimatedChargeRemaining, BatteryStatus, EstimatedRunTime FROM Win32_Battery").ToList();
		if (list2.Count == 0)
		{
			Add("Batteria", "Batteria", "non presente");
		}
		foreach (ManagementObject item8 in list2)
		{
			long num16 = L((ManagementBaseObject)(object)item8, "EstimatedChargeRemaining");
			Add("Batteria", S((ManagementBaseObject)(object)item8, "Name"), string.Format("{0} %, {1}", num16, BatteryStatusText((int)L((ManagementBaseObject)(object)item8, "BatteryStatus"))), (num16 < 0 || num16 >= 10) ? 1 : 2);
		}
		if (list2.Count > 0)
		{
			long num17 = (from x in Query("SELECT DesignedCapacity FROM BatteryStaticData", "root\\WMI")
				select L((ManagementBaseObject)(object)x, "DesignedCapacity")).FirstOrDefault();
			long num18 = (from x in Query("SELECT FullChargedCapacity FROM BatteryFullChargedCapacity", "root\\WMI")
				select L((ManagementBaseObject)(object)x, "FullChargedCapacity")).FirstOrDefault();
			double? num19 = BatteryWear(num17, num18);
			if (num19.HasValue)
			{
				Add("Batteria", "Usura", $"{num19:0.0} % (piena carica {num18:N0} di {num17:N0} mWh)", WearLevel(num19.Value));
			}
			else
			{
				Add("Batteria", "Usura", "n/d", -1, "dati di capacità non esposti");
			}
			long num20 = (from x in Query("SELECT CycleCount FROM BatteryCycleCount", "root\\WMI")
				select L((ManagementBaseObject)(object)x, "CycleCount")).FirstOrDefault();
			if (num20 > 0)
			{
				Add("Batteria", "Cicli di carica", num20.ToString());
			}
		}
		List<ManagementObject> list3 = Query("SELECT Name, DesiredSpeed, ActiveCooling FROM Win32_Fan").ToList();
		if (list3.Count == 0)
		{
			Add("Ventole", "Ventole e tensioni", "non esposte da Windows", -1, "servirebbe un driver kernel di terze parti: modulo non incluso");
		}
		foreach (ManagementObject item9 in list3)
		{
			Add("Ventole", S((ManagementBaseObject)(object)item9, "Name"), (L((ManagementBaseObject)(object)item9, "DesiredSpeed") > 0) ? (L((ManagementBaseObject)(object)item9, "DesiredSpeed") + " giri/min (richiesti)") : "presente");
		}
		return r;
		void Add(string cat, string name, string value, int level = 0, string note = "")
		{
			r.Add(new Sensor
			{
				Category = cat,
				Name = name,
				Value = value,
				Level = level,
				Note = note
			});
		}
	}

	public static List<string> Lines(IEnumerable<Sensor> items)
	{
		List<string> list = new List<string>();
		foreach (IGrouping<string, Sensor> item in from s in items
			group s by s.Category)
		{
			list.Add(item.Key.ToUpperInvariant());
			foreach (Sensor item2 in item)
			{
				list.Add($"  {Symbol(item2.Level)} {item2.Name,-44} {item2.Value}" + ((item2.Note.Length > 0) ? ("  (" + item2.Note + ")") : ""));
			}
			list.Add("");
		}
		list.Add("Legenda: ● ok  ▲ avviso  × critico  ○ non disponibile. Sola lettura (WMI), nessun driver aggiuntivo.");
		return list;
	}
}
