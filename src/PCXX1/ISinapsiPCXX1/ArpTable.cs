using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace ISinapsiPCXX1;

internal static class ArpTable
{
	private const int ERROR_INSUFFICIENT_BUFFER = 122;

	private const int NO_ERROR = 0;

	private const int MIB_IPNET_TYPE_INVALID = 2;

	[DllImport("iphlpapi.dll")]
	private static extern int GetIpNetTable(IntPtr pIpNetTable, ref int pdwSize, bool bOrder);

	public static Dictionary<uint, string> Read(out string error)
	{
		error = "";
		Dictionary<uint, string> dictionary = new Dictionary<uint, string>();
		int pdwSize = 0;
		int ipNetTable = GetIpNetTable(IntPtr.Zero, ref pdwSize, bOrder: true);
		if (ipNetTable != 122 && ipNetTable != 0)
		{
			error = "GetIpNetTable: codice " + ipNetTable;
			return dictionary;
		}
		if (pdwSize == 0)
		{
			return dictionary;
		}
		IntPtr intPtr = Marshal.AllocHGlobal(pdwSize);
		try
		{
			ipNetTable = GetIpNetTable(intPtr, ref pdwSize, bOrder: true);
			if (ipNetTable != 0)
			{
				error = "GetIpNetTable: codice " + ipNetTable;
				return dictionary;
			}
			int num = Marshal.ReadInt32(intPtr);
			for (int i = 0; i < num; i++)
			{
				IntPtr intPtr2 = intPtr + 4 + i * 24;
				int num2 = Marshal.ReadInt32(intPtr2, 4);
				if (Marshal.ReadInt32(intPtr2, 20) == 2 || num2 != 6)
				{
					continue;
				}
				byte[] array = new byte[6];
				Marshal.Copy(intPtr2 + 8, array, 0, 6);
				if (!array.All((byte b) => b == 0) && !array.All((byte b) => b == byte.MaxValue))
				{
					byte[] array2 = new byte[4];
					Marshal.Copy(intPtr2 + 16, array2, 0, 4);
					uint key = (uint)((array2[0] << 24) | (array2[1] << 16) | (array2[2] << 8) | array2[3]);
					dictionary[key] = string.Join("-", array.Select((byte b) => b.ToString("X2")));
				}
			}
			return dictionary;
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}
}
