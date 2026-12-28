using System;
using System.Collections.Generic;
using System.Globalization;

namespace ISinapsiPCXX1;

internal static class DiskHealth
{
	public enum Level
	{
		Info,
		Ok,
		Warn,
		Err
	}

	public const int TempWarn = 60;

	public const int WearWarn = 80;

	public static List<(string text, Level level)> Interpret(IEnumerable<string> lines)
	{
		List<(string, Level)> list = new List<(string, Level)>();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (string line in lines)
		{
			string[] array = line.Split(new char[1] { '|' });
			if (array[0] == "DISCO" && array.Length >= 14)
			{
				num++;
				string text = array[6];
				Level level = (text.Equals("Healthy", StringComparison.OrdinalIgnoreCase) ? Level.Ok : (text.Equals("Warning", StringComparison.OrdinalIgnoreCase) ? Level.Warn : ((!(text == "")) ? Level.Err : Level.Info)));
				list.Add(("Disco " + array[1] + ": " + array[2] + " - " + array[3] + " " + array[4] + ((array[5] != "") ? (", " + array[5] + " GB") : ""), Level.Info));
				list.Add(("   Stato di salute (Windows): " + Tr(text) + "; stato operativo: " + ((array[7] == "") ? "n/d" : array[7]), level));
				if (level == Level.Warn || level == Level.Err)
				{
					num2++;
				}
				int? num4 = Int(array[8]);
				int? num5 = Int(array[10]);
				long? num6 = Long(array[11]);
				long? num7 = Long(array[12]);
				long? num8 = Long(array[13]);
				string[] obj = new string[8]
				{
					"   Temperatura: ",
					num4?.ToString() ?? "n/d",
					num4.HasValue ? " °C" : "",
					null,
					null,
					null,
					null,
					null
				};
				int? num9 = Int(array[9]);
				object obj2;
				if (num9.HasValue)
				{
					int valueOrDefault = num9.GetValueOrDefault();
					obj2 = $" (max registrata {valueOrDefault} °C)";
				}
				else
				{
					obj2 = "";
				}
				obj[3] = (string)obj2;
				obj[4] = "; usura: ";
				object obj3;
				if (!num5.HasValue)
				{
					obj3 = "n/d";
				}
				else
				{
					num9 = num5;
					obj3 = num9 + " %";
				}
				obj[5] = (string)obj3;
				obj[6] = "; ore di accensione: ";
				obj[7] = num8?.ToString() ?? "n/d";
				list.Add((string.Concat(obj), Level.Info));
				if (num4 >= 60)
				{
					list.Add(($"   ATTENZIONE: temperatura alta ({num4} °C): verificare ventilazione e polvere.", Level.Warn));
					num2++;
				}
				if (num5 >= 80)
				{
					list.Add(($"   ATTENZIONE: usura dichiarata dal disco {num5} %: pianificare la sostituzione e un backup.", Level.Warn));
					num2++;
				}
				if (num6 > 0 || num7 > 0)
				{
					list.Add(($"   ATTENZIONE: errori non corretti (lettura {num6.GetValueOrDefault()}, scrittura {num7.GetValueOrDefault()}): fare subito un backup.", Level.Err));
					num2++;
				}
			}
			else if (array[0] == "SMART" && array.Length >= 4)
			{
				num3++;
				if (array[2].Equals("True", StringComparison.OrdinalIgnoreCase))
				{
					list.Add(("SMART: il firmware PREVEDE UN GUASTO (" + array[1] + ", codice del produttore " + array[3] + "). Fare subito un backup.", Level.Err));
					num2++;
				}
				else
				{
					list.Add(("SMART: nessun guasto previsto (" + array[1] + ").", Level.Ok));
				}
			}
		}
		if (num == 0)
		{
			list.Add(("Nessun dato da Get-PhysicalDisk (disco non supportato, driver RAID/USB o servizio Spazi di archiviazione non disponibile).", Level.Warn));
		}
		if (num3 == 0)
		{
			list.Add(("SMART: nessun disco espone MSStorageDriver_FailurePredictStatus (normale per molti NVMe, USB e controller RAID).", Level.Info));
		}
		list.Add(((num2 == 0) ? "Esito: nessuna anomalia segnalata dai dati disponibili." : $"Esito: {num2} segnalazioni da verificare.", (num2 == 0) ? Level.Ok : Level.Warn));
		list.Add(("I valori vengono dal disco e dal driver: possono mancare o essere imprecisi. Non è una diagnosi certa né una garanzia di funzionamento.", Level.Info));
		return list;
	}

	private static string Tr(string h)
	{
		if (!h.Equals("Healthy", StringComparison.OrdinalIgnoreCase))
		{
			if (!h.Equals("Warning", StringComparison.OrdinalIgnoreCase))
			{
				if (!h.Equals("Unhealthy", StringComparison.OrdinalIgnoreCase))
				{
					if (!(h == ""))
					{
						return h;
					}
					return "n/d";
				}
				return "NON INTEGRO (Unhealthy)";
			}
			return "avviso (Warning)";
		}
		return "integro (Healthy)";
	}

	private static int? Int(string s)
	{
		if (!int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return null;
		}
		return result;
	}

	private static long? Long(string s)
	{
		if (!long.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return null;
		}
		return result;
	}
}
