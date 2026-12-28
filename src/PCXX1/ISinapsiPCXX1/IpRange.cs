using System.Globalization;
using System.Net;

namespace ISinapsiPCXX1;

internal static class IpRange
{
	public const int MaxHosts = 1024;

	public static uint ToNum(IPAddress a)
	{
		byte[] addressBytes = a.GetAddressBytes();
		return (uint)((addressBytes[0] << 24) | (addressBytes[1] << 16) | (addressBytes[2] << 8) | addressBytes[3]);
	}

	public static string ToText(uint n)
	{
		return $"{n >> 24}.{(n >> 16) & 0xFFu}.{(n >> 8) & 0xFFu}.{n & 0xFFu}";
	}

	public static IPAddress ToAddr(uint n)
	{
		return new IPAddress(new byte[4]
		{
			(byte)(n >> 24),
			(byte)(n >> 16),
			(byte)(n >> 8),
			(byte)n
		});
	}

	private static bool TryIp(string s, out uint n)
	{
		n = 0u;
		string[] array = s.Trim().Split(new char[1] { '.' });
		if (array.Length != 4)
		{
			return false;
		}
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (!byte.TryParse(array2[i], NumberStyles.None, CultureInfo.InvariantCulture, out var result))
			{
				return false;
			}
			n = (n << 8) | result;
		}
		return true;
	}

	public static bool TryParse(string text, out uint first, out uint last, out string error)
	{
		first = (last = 0u);
		error = "";
		text = (text ?? "").Trim();
		if (text.Contains("/"))
		{
			string[] array = text.Split(new char[1] { '/' });
			if (array.Length != 2 || !TryIp(array[0], out var n) || !int.TryParse(array[1], NumberStyles.None, CultureInfo.InvariantCulture, out var result) || result < 0 || result > 32)
			{
				error = "Formato non valido. Esempi: 192.168.1.0/24, 192.168.1.10-192.168.1.50, 192.168.1.10-50";
				return false;
			}
			uint num = ((result != 0) ? ((uint)(-1 << 32 - result)) : 0u);
			uint num2 = n & num;
			uint num3 = num2 | ~num;
			if (result <= 30)
			{
				first = num2 + 1;
				last = num3 - 1;
			}
			else
			{
				first = num2;
				last = num3;
			}
		}
		else if (text.Contains("-"))
		{
			string[] array2 = text.Split(new char[1] { '-' });
			if (array2.Length != 2 || !TryIp(array2[0], out first))
			{
				error = "Formato non valido. Esempi: 192.168.1.0/24, 192.168.1.10-192.168.1.50, 192.168.1.10-50";
				return false;
			}
			string s = array2[1].Trim();
			if (byte.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out var result2))
			{
				last = (first & 0xFFFFFF00u) | result2;
			}
			else if (!TryIp(s, out last))
			{
				error = "Formato non valido. Esempi: 192.168.1.0/24, 192.168.1.10-192.168.1.50, 192.168.1.10-50";
				return false;
			}
			if (last < first)
			{
				error = "L'indirizzo finale è minore di quello iniziale.";
				return false;
			}
		}
		else
		{
			if (!TryIp(text, out first))
			{
				error = "Formato non valido. Esempi: 192.168.1.0/24, 192.168.1.10-192.168.1.50, 192.168.1.10-50";
				return false;
			}
			last = first;
		}
		long num4 = (long)last - (long)first + 1;
		if (num4 > 1024)
		{
			error = $"L'intervallo contiene {num4:N0} indirizzi: il massimo è {1024:N0} (una /22). Restringere l'intervallo, ad esempio alla /24 del PC.";
			return false;
		}
		uint num5 = first >> 24;
		if (num5 == 0 || num5 == 127 || num5 >= 224)
		{
			error = "Intervallo non analizzabile (0.x, loopback 127.x, multicast o riservato).";
			return false;
		}
		return true;
	}

	public static string Suggest(ScanAdapter a, out bool reduced)
	{
		int num = a.Prefix;
		reduced = num < 22;
		if (reduced)
		{
			num = 24;
		}
		uint num2 = (uint)(-1 << 32 - num);
		return ToText(a.Ip & num2) + "/" + num;
	}
}
