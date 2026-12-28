using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Management;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace ISinapsiPCXX1;

internal static class NetAdapters
{
	internal enum State
	{
		Attiva,
		Disattivata,
		CavoScollegato,
		NessunIp,
		Apipa,
		Altro
	}

	internal sealed class Info
	{
		public string Name = "";

		public string Desc = "";

		public string Guid = "";

		public string Mac = "";

		public string Speed = "";

		public string Ip = "";

		public string Prefix = "";

		public string Gateway = "";

		public string Dns = "";

		public string Detail = "";

		public bool Dhcp;

		public bool NetEnabled = true;

		public bool InUse;

		public int ConnStatus = -1;

		public State State;

		public string Status
		{
			get
			{
				if (State != 0)
				{
					if (State != State.Disattivata)
					{
						if (State != State.CavoScollegato)
						{
							return "Up";
						}
						return "Disconnected";
					}
					return "Disabled";
				}
				return "Up";
			}
		}

		public override string ToString()
		{
			return Symbol(State) + " " + Name + "  (" + Label(State) + ")";
		}
	}

	internal static State Classify(bool netEnabled, int connStatus, bool operUp, IEnumerable<string> ipv4)
	{
		List<string> list = (ipv4 ?? Enumerable.Empty<string>()).Where((string s) => !string.IsNullOrWhiteSpace(s)).ToList();
		if (!netEnabled && (connStatus == 0 || connStatus == 5 || connStatus == -1))
		{
			return State.Disattivata;
		}
		switch (connStatus)
		{
		case 5:
			return State.Disattivata;
		case 7:
			return State.CavoScollegato;
		case 4:
		case 6:
			return State.Altro;
		default:
			if (!operUp)
			{
				switch (connStatus)
				{
				default:
					return State.Altro;
				case 0:
					return State.CavoScollegato;
				case 2:
					break;
				}
			}
			if (list.Count == 0)
			{
				return State.NessunIp;
			}
			if (list.All(IsApipa))
			{
				return State.Apipa;
			}
			return State.Attiva;
		}
	}

	internal static bool IsApipa(string ip)
	{
		if (IPAddress.TryParse(ip.Trim(), out IPAddress address) && address.AddressFamily == AddressFamily.InterNetwork && address.GetAddressBytes()[0] == 169)
		{
			return address.GetAddressBytes()[1] == 254;
		}
		return false;
	}

	internal static string Symbol(State s)
	{
		return s switch
		{
			State.Attiva => "●", 
			State.Disattivata => "○", 
			State.CavoScollegato => "⚠", 
			State.NessunIp => "⚠", 
			State.Apipa => "⚠", 
			_ => "?", 
		};
	}

	internal static string Label(State s)
	{
		return s switch
		{
			State.Attiva => "Attiva", 
			State.Disattivata => "Disattivata", 
			State.CavoScollegato => "Cavo scollegato", 
			State.NessunIp => "Nessun IP", 
			State.Apipa => "Nessun IP (APIPA)", 
			_ => "Non disponibile", 
		};
	}

	internal static Color ColorOf(State s)
	{
		return s switch
		{
			State.Attiva => Theme.Ok, 
			State.Disattivata => Theme.TextDim, 
			State.CavoScollegato => Theme.Warn, 
			State.NessunIp => Theme.Warn, 
			State.Apipa => Theme.Warn, 
			_ => Theme.TextDim, 
		};
	}

	internal static bool IsInUse(State s, string gateway)
	{
		if (s == State.Attiva)
		{
			return !string.IsNullOrWhiteSpace(gateway);
		}
		return false;
	}

	internal static string DisableWarning(Info a, int activeCount)
	{
		string text = "Disattivare la scheda «" + a.Name + "»?";
		if (a.InUse)
		{
			text = text + "\n\nATTENZIONE: questa scheda è IN USO (ha il gateway " + a.Gateway + ")." + ((activeCount <= 1) ? " È l'unica scheda attiva: il PC resterà senza rete." : "") + "\nSe sei collegato in remoto (RustDesk, Desktop remoto, PCXX1 Remoting) la sessione si interromperà e potresti non riuscire a riattivarla a distanza.";
		}
		return text + "\n\nPer riattivarla: pulsante «Riattiva» oppure Pannello di controllo › Connessioni di rete.";
	}

	internal static List<Info> Read()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		Dictionary<string, NetworkInterface> dictionary = new Dictionary<string, NetworkInterface>(StringComparer.OrdinalIgnoreCase);
		try
		{
			NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
			foreach (NetworkInterface networkInterface in allNetworkInterfaces)
			{
				dictionary[networkInterface.Id] = networkInterface;
			}
		}
		catch
		{
		}
		List<Info> list = new List<Info>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		try
		{
			ManagementObjectSearcher val = new ManagementObjectSearcher("SELECT Name, NetConnectionID, GUID, MACAddress, NetEnabled, NetConnectionStatus, PhysicalAdapter FROM Win32_NetworkAdapter WHERE NetConnectionID IS NOT NULL");
			try
			{
				var enumerator = val.Get().GetEnumerator();
				try
				{
					bool flag = default(bool);
					while (enumerator.MoveNext())
					{
						ManagementObject val2 = (ManagementObject)enumerator.Current;
						string text = Convert.ToString(((ManagementBaseObject)val2)["GUID"]) ?? "";
						Info obj2 = new Info
						{
							Name = (Convert.ToString(((ManagementBaseObject)val2)["NetConnectionID"]) ?? ""),
							Desc = (Convert.ToString(((ManagementBaseObject)val2)["Name"]) ?? ""),
							Guid = text,
							Mac = (Convert.ToString(((ManagementBaseObject)val2)["MACAddress"]) ?? "")
						};
						object obj3 = ((ManagementBaseObject)val2)["NetEnabled"];
						int num;
						if (obj3 is bool)
						{
							flag = (bool)obj3;
							num = 1;
						}
						else
						{
							num = 0;
						}
						obj2.NetEnabled = (byte)((uint)num & (flag ? 1u : 0u)) != 0;
						obj2.ConnStatus = ((((ManagementBaseObject)val2)["NetConnectionStatus"] == null) ? (-1) : Convert.ToInt32(((ManagementBaseObject)val2)["NetConnectionStatus"]));
						Info info = obj2;
						dictionary.TryGetValue(text, out var value);
						Fill(info, value);
						list.Add(info);
						hashSet.Add(text);
					}
				}
				finally
				{
					((IDisposable)enumerator)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch
		{
		}
		foreach (NetworkInterface value2 in dictionary.Values)
		{
			if (!hashSet.Contains(value2.Id) && value2.NetworkInterfaceType != NetworkInterfaceType.Loopback && value2.NetworkInterfaceType != NetworkInterfaceType.Tunnel)
			{
				Info info2 = new Info
				{
					Name = value2.Name,
					Desc = value2.Description,
					Guid = value2.Id,
					ConnStatus = ((value2.OperationalStatus == OperationalStatus.Up) ? 2 : 7)
				};
				Fill(info2, value2);
				list.Add(info2);
			}
		}
		return list.OrderBy((Info a) => (a.State == State.Disattivata) ? 1 : 0).ThenBy<Info, string>((Info a) => a.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
	}

	private static void Fill(Info a, NetworkInterface? ni)
	{
		List<string> list = new List<string>();
		bool flag = false;
		if (ni != null)
		{
			try
			{
				flag = ni.OperationalStatus == OperationalStatus.Up;
				if (a.Mac == "")
				{
					a.Mac = string.Join(":", from x in ni.GetPhysicalAddress().GetAddressBytes()
						select x.ToString("X2"));
				}
				if (flag && ni.Speed > 0)
				{
					a.Speed = ((ni.Speed >= 1000000000) ? $"{(double)ni.Speed / 1000000000.0:0.#} Gbps" : $"{ni.Speed / 1000000} Mbps");
				}
				IPInterfaceProperties iPProperties = ni.GetIPProperties();
				foreach (UnicastIPAddressInformation item in iPProperties.UnicastAddresses.Where((UnicastIPAddressInformation u) => u.Address.AddressFamily == AddressFamily.InterNetwork))
				{
					list.Add(item.Address.ToString());
					if (a.Ip == "")
					{
						a.Ip = item.Address.ToString();
						try
						{
							a.Prefix = item.PrefixLength.ToString();
						}
						catch
						{
						}
					}
				}
				a.Gateway = (from g in iPProperties.GatewayAddresses
					where g.Address.AddressFamily == AddressFamily.InterNetwork && !g.Address.Equals(IPAddress.Any)
					select g.Address.ToString()).FirstOrDefault() ?? "";
				a.Dns = string.Join(",", from d in iPProperties.DnsAddresses
					where d.AddressFamily == AddressFamily.InterNetwork
					select d.ToString());
				try
				{
					a.Dhcp = iPProperties.GetIPv4Properties()?.IsDhcpEnabled ?? false;
				}
				catch
				{
				}
			}
			catch
			{
			}
		}
		a.State = Classify(a.NetEnabled, a.ConnStatus, flag, list);
		a.InUse = IsInUse(a.State, a.Gateway);
		a.Detail = ((a.State == State.Attiva) ? (a.Ip + ((a.Prefix != "") ? ("/" + a.Prefix) : "")) : ((a.State == State.Apipa) ? (a.Ip + " (il DHCP non risponde)") : ""));
	}

	internal static uint SetEnabled(string guid, bool enable)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		ManagementObjectSearcher val = new ManagementObjectSearcher("SELECT * FROM Win32_NetworkAdapter WHERE GUID = '" + guid.Replace("'", "") + "'");
		try
		{
			var enumerator = val.Get().GetEnumerator();
			try
			{
				if (enumerator.MoveNext())
				{
					return Convert.ToUInt32(((ManagementObject)enumerator.Current).InvokeMethod(enable ? "Enable" : "Disable", (object[])null));
				}
			}
			finally
			{
				((IDisposable)enumerator)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		throw new InvalidOperationException("Scheda non trovata");
	}

	internal static string WmiResult(uint code)
	{
		return code switch
		{
			0u => "operazione riuscita", 
			5u => "accesso negato: servono i privilegi di amministratore", 
			_ => "codice WMI " + code, 
		};
	}
}
