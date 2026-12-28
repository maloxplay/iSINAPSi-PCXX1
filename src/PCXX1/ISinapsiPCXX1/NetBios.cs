using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ISinapsiPCXX1;

internal static class NetBios
{
	public static async Task<string> QueryAsync(IPAddress ip, int timeoutMs, CancellationToken ct)
	{
		byte[] req = new byte[50];
		ushort num = (ushort)new Random().Next(1, 65535);
		req[0] = (byte)(num >> 8);
		req[1] = (byte)num;
		req[5] = 1;
		req[12] = 32;
		req[13] = 67;
		req[14] = 75;
		for (int i = 15; i < 45; i++)
		{
			req[i] = 65;
		}
		req[45] = 0;
		req[47] = 33;
		req[49] = 1;
		using (UdpClient udp = new UdpClient(AddressFamily.InterNetwork))
		{
			_ = 1;
			try
			{
				await udp.SendAsync(req, req.Length, new IPEndPoint(ip, 137)).ConfigureAwait(continueOnCapturedContext: false);
				Task<UdpReceiveResult> recv = udp.ReceiveAsync();
				if (await Task.WhenAny(new Task[2]
				{
					recv,
					Task.Delay(timeoutMs, ct)
				}).ConfigureAwait(continueOnCapturedContext: false) != recv)
				{
					return "";
				}
				byte[] buffer = recv.Result.Buffer;
				if (buffer.Length < 57 || buffer[0] != req[0] || buffer[1] != req[1])
				{
					return "";
				}
				byte b = buffer[56];
				for (int j = 0; j < b; j++)
				{
					int num2 = 57 + j * 18;
					if (num2 + 18 <= buffer.Length)
					{
						byte num3 = buffer[num2 + 15];
						bool flag = (((buffer[num2 + 16] << 8) | buffer[num2 + 17]) & 0x8000) != 0;
						if (num3 == 0 && !flag)
						{
							return Encoding.ASCII.GetString(buffer, num2, 15).Trim().Trim(new char[1]);
						}
						continue;
					}
					break;
				}
			}
			catch
			{
			}
		}
		return "";
	}
}
