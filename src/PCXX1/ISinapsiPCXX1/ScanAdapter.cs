using System.Collections.Generic;

namespace ISinapsiPCXX1;

internal sealed class ScanAdapter
{
	public string Name = "";

	public uint Ip;

	public uint Mask;

	public string Mac = "";

	public List<uint> Gateways = new List<uint>();

	public int Prefix => CountBits(Mask);

	public override string ToString()
	{
		return $"{Name} - {IpRange.ToText(Ip)}/{Prefix}" + ((Gateways.Count > 0) ? (" (gateway " + IpRange.ToText(Gateways[0]) + ")") : "");
	}

	private static int CountBits(uint m)
	{
		int num = 0;
		while (m != 0)
		{
			num += (int)(m & 1);
			m >>= 1;
		}
		return num;
	}
}
