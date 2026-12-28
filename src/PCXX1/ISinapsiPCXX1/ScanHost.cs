namespace ISinapsiPCXX1;

internal sealed class ScanHost
{
	public uint Ip;

	public string IpText = "";

	public string Mac = "";

	public string Vendor = "";

	public string Name = "";

	public long? Rtt;

	public bool Ping;

	public bool Arp;

	public string Note = "";

	public string Source
	{
		get
		{
			if (!Ping || !Arp)
			{
				if (!Ping)
				{
					if (!Arp)
					{
						return "";
					}
					return "solo ARP";
				}
				return "ping";
			}
			return "ping + ARP";
		}
	}
}
