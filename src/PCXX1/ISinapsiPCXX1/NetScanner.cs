using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ISinapsiPCXX1;

internal static class NetScanner
{
	public static readonly string[] Columns = new string[7] { "IP", "MAC", "Produttore", "Nome", "Ping (ms)", "Rilevato con", "Note" };

	public static List<ScanAdapter> Adapters()
	{
		List<ScanAdapter> list = new List<ScanAdapter>();
		NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
		foreach (NetworkInterface networkInterface in allNetworkInterfaces)
		{
			try
			{
				if (networkInterface.OperationalStatus != OperationalStatus.Up || networkInterface.NetworkInterfaceType == NetworkInterfaceType.Loopback || networkInterface.NetworkInterfaceType == NetworkInterfaceType.Tunnel)
				{
					continue;
				}
				IPInterfaceProperties iPProperties = networkInterface.GetIPProperties();
				List<uint> gateways = (from g in iPProperties.GatewayAddresses
					where g.Address.AddressFamily == AddressFamily.InterNetwork && !g.Address.Equals(IPAddress.Any)
					select IpRange.ToNum(g.Address)).ToList();
				byte[] addressBytes = networkInterface.GetPhysicalAddress().GetAddressBytes();
				foreach (UnicastIPAddressInformation unicastAddress in iPProperties.UnicastAddresses)
				{
					if (unicastAddress.Address.AddressFamily != AddressFamily.InterNetwork || unicastAddress.IPv4Mask == null)
					{
						continue;
					}
					uint num = IpRange.ToNum(unicastAddress.Address);
					if (num >> 24 == 169 && ((num >> 16) & 0xFF) == 254)
					{
						continue;
					}
					uint num2 = IpRange.ToNum(unicastAddress.IPv4Mask);
					if (num2 != 0 && num2 != uint.MaxValue)
					{
						list.Add(new ScanAdapter
						{
							Name = networkInterface.Name,
							Ip = num,
							Mask = num2,
							Gateways = gateways,
							Mac = ((addressBytes.Length == 6) ? string.Join("-", addressBytes.Select((byte b) => b.ToString("X2"))) : "")
						});
					}
				}
			}
			catch
			{
			}
		}
		return list;
	}

	public static async Task<List<ScanHost>> ScanAsync(uint first, uint last, IList<ScanAdapter> own, Action<string> log, Action<string> beginStep, Action<int, string> progress, CancellationToken ct)
	{
		Action<int, string> progress2 = progress;
		int total = (int)(last - first + 1);
		Dictionary<uint, ScanHost> hosts = new Dictionary<uint, ScanHost>();
		SemaphoreSlim gate = new SemaphoreSlim(64);
		int done = 0;
		int pingErrors = 0;
		string firstPingError = "";
		beginStep($"Ping di {total:N0} indirizzi...");
		List<Task> list2 = new List<Task>();
		uint num = first;
		while (true)
		{
			uint ipNum = num;
			list2.Add(Task.Run(async delegate
			{
				await gate.WaitAsync(ct).ConfigureAwait(continueOnCapturedContext: false);
				try
				{
					if (!ct.IsCancellationRequested)
					{
						using Ping p = new Ping();
						_ = 1;
						try
						{
							PingReply pingReply = await p.SendPingAsync(IpRange.ToAddr(ipNum), 1000).ConfigureAwait(continueOnCapturedContext: false);
							if (pingReply.Status == IPStatus.Success)
							{
								lock (hosts)
								{
									hosts[ipNum] = new ScanHost
									{
										Ip = ipNum,
										IpText = IpRange.ToText(ipNum),
										Ping = true,
										Rtt = pingReply.RoundtripTime
									};
								}
							}
						}
						catch (Exception ex4) when (!(ex4 is OperationCanceledException))
						{
							if (Interlocked.Increment(ref pingErrors) == 1)
							{
								_ = ex4.InnerException;
								if (ex4 == null)
								{
								}
								firstPingError = ex4.Message;
							}
						}
					}
				}
				finally
				{
					gate.Release();
					int num4 = Interlocked.Increment(ref done);
					if (num4 % 8 == 0 || num4 == total)
					{
						progress2(num4 * 100 / total, $"Ping {num4:N0}/{total:N0} - attivi {hosts.Count}");
					}
				}
			}, ct));
			if (num == last)
			{
				break;
			}
			num++;
		}
		try
		{
			await Task.WhenAll(list2).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException)
		{
		}
		ct.ThrowIfCancellationRequested();
		log($"Ping completato: {hosts.Count} host rispondono.");
		if (pingErrors > 0)
		{
			log($"Ping non riuscito per {pingErrors} indirizzi ({firstPingError}): quegli host vengono cercati solo nella tabella ARP.");
		}
		beginStep("Lettura della tabella ARP...");
		Dictionary<uint, string> dictionary;
		string error;
		try
		{
			dictionary = ArpTable.Read(out error);
		}
		catch (Exception ex2)
		{
			dictionary = new Dictionary<uint, string>();
			error = ex2.GetType().Name;
		}
		if (error != "")
		{
			log("Tabella ARP non disponibile (" + error + "): MAC solo per questo PC.");
		}
		int num2 = 0;
		foreach (KeyValuePair<uint, string> item in dictionary)
		{
			if (item.Key >= first && item.Key <= last)
			{
				if (!hosts.TryGetValue(item.Key, out ScanHost value))
				{
					value = new ScanHost
					{
						Ip = item.Key,
						IpText = IpRange.ToText(item.Key)
					};
					hosts[item.Key] = value;
					num2++;
				}
				value.Arp = true;
				value.Mac = item.Value;
			}
		}
		if (num2 > 0)
		{
			log($"Dalla tabella ARP: {num2} host in più che non rispondono al ping.");
		}
		foreach (ScanAdapter item2 in own)
		{
			if (item2.Ip >= first && item2.Ip <= last)
			{
				if (!hosts.TryGetValue(item2.Ip, out ScanHost value2))
				{
					value2 = new ScanHost
					{
						Ip = item2.Ip,
						IpText = IpRange.ToText(item2.Ip)
					};
					hosts[item2.Ip] = value2;
				}
				value2.Mac = item2.Mac;
				value2.Note = "Questo PC";
				value2.Name = Environment.MachineName;
			}
		}
		HashSet<uint> hashSet = new HashSet<uint>(own.SelectMany((ScanAdapter a) => a.Gateways));
		foreach (ScanHost value3 in hosts.Values)
		{
			if (hashSet.Contains(value3.Ip))
			{
				value3.Note = ((value3.Note == "") ? "Gateway" : (value3.Note + ", gateway"));
			}
			if (value3.Mac != "")
			{
				value3.Vendor = OuiDb.Lookup(value3.Mac);
			}
		}
		progress2(100, "Tabella ARP letta");
		List<ScanHost> list = hosts.Values.OrderBy((ScanHost h) => h.Ip).ToList();
		beginStep($"Risoluzione dei nomi di {list.Count} host...");
		done = 0;
		SemaphoreSlim gate2 = new SemaphoreSlim(32);
		Task[] tasks = list.Select((ScanHost h) => Task.Run(async delegate
		{
			await gate2.WaitAsync(ct).ConfigureAwait(continueOnCapturedContext: false);
			try
			{
				if (!(h.Name != "") && !ct.IsCancellationRequested)
				{
					try
					{
						Task<IPHostEntry> dns = Dns.GetHostEntryAsync(IpRange.ToAddr(h.Ip));
						if (await Task.WhenAny(new Task[2]
						{
							dns,
							Task.Delay(1500, ct)
						}).ConfigureAwait(continueOnCapturedContext: false) == dns && dns.Status == TaskStatus.RanToCompletion)
						{
							string hostName = dns.Result.HostName;
							if (!string.IsNullOrEmpty(hostName) && hostName != h.IpText)
							{
								h.Name = hostName;
							}
						}
					}
					catch
					{
					}
					if (h.Name == "")
					{
						string text = await NetBios.QueryAsync(IpRange.ToAddr(h.Ip), 800, ct).ConfigureAwait(continueOnCapturedContext: false);
						if (text != "")
						{
							h.Name = text + " (NetBIOS)";
						}
					}
				}
			}
			finally
			{
				gate2.Release();
				int num3 = Interlocked.Increment(ref done);
				progress2(num3 * 100 / Math.Max(1, list.Count), $"Nomi {num3}/{list.Count}");
			}
		}, ct)).ToArray();
		try
		{
			await Task.WhenAll(tasks).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException)
		{
		}
		ct.ThrowIfCancellationRequested();
		progress2(100, "Scansione completata");
		return list;
	}

	public static string[] Row(ScanHost h)
	{
		return new string[7]
		{
			h.IpText,
			h.Mac,
			h.Vendor,
			h.Name,
			h.Rtt.HasValue ? h.Rtt.Value.ToString(CultureInfo.InvariantCulture) : "",
			h.Source,
			h.Note
		};
	}

	public static void SaveCsv(string file, IEnumerable<ScanHost> hosts, string header)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string[] item in Personalization.CsvRows())
		{
			stringBuilder.AppendLine(string.Join(";", item.Select(Q)));
		}
		stringBuilder.AppendLine(Q(header));
		stringBuilder.AppendLine(string.Join(";", Columns.Select(Q)));
		foreach (ScanHost host in hosts)
		{
			stringBuilder.AppendLine(string.Join(";", Row(host).Select(Q)));
		}
		stringBuilder.AppendLine(Q("iSINAPSi · powered by Manuele overnext"));
		File.WriteAllText(file, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
		static string Q(string s)
		{
			return "\"" + (s ?? "").Replace("\"", "\"\"") + "\"";
		}
	}

	public static List<string> TextTable(IEnumerable<ScanHost> hosts, int width)
	{
		int[] w = new int[7] { 15, 17, 34, 30, 9, 12, 0 };
		w[6] = Math.Max(10, Math.Min(40, width - w.Take(6).Sum() - 6));
		List<string> list = new List<string>();
		list.Add(Line(Columns));
		list.Add(new string('-', Math.Min(width, w.Sum() + 6)));
		list.AddRange(hosts.Select((ScanHost h) => Line(Row(h))));
		return list;
		static string Cell(string s, int n)
		{
			s = s ?? "";
			if (s.Length <= n)
			{
				return s.PadRight(n);
			}
			return s.Substring(0, n - 1) + "~";
		}
		string Line(string[] c)
		{
			return string.Join(" ", c.Select((string x, int i) => Cell(x, w[i]))).TrimEnd(Array.Empty<char>());
		}
	}
}
