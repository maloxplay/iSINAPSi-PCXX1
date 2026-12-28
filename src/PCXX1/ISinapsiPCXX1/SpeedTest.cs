using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace ISinapsiPCXX1;

internal static class SpeedTest
{
	private sealed class ProgressContent : HttpContent
	{
		private readonly byte[] _data;

		private readonly Action<long> _onBytes;

		public ProgressContent(byte[] data, Action<long> onBytes)
		{
			_data = data;
			_onBytes = onBytes;
		}

		protected override async Task SerializeToStreamAsync(Stream stream, TransportContext? context)
		{
			for (int off = 0; off < _data.Length; off += 262144)
			{
				int i = Math.Min(262144, _data.Length - off);
				await stream.WriteAsync(_data, off, i);
				_onBytes(off + i);
			}
		}

		protected override bool TryComputeLength(out long length)
		{
			length = _data.Length;
			return true;
		}
	}

	private const string Base = "https://speed.cloudflare.com";

	public static async Task RunAsync(Action<string> log, Action<int, string> progress, CancellationToken ct)
	{
		Action<int, string> progress2 = progress;
		HttpClient http = new HttpClient
		{
			Timeout = TimeSpan.FromSeconds(90.0)
		};
		try
		{
			http.DefaultRequestHeaders.UserAgent.ParseAdd("iSINAPSi-PCXX1/" + AppPaths.Version);
			log("Latenza (10 richieste HTTPS verso speed.cloudflare.com)...");
			List<double> lat = new List<double>();
			for (int k = 0; k < 11; k++)
			{
				ct.ThrowIfCancellationRequested();
				progress2(k * 10 / 11, $"Latenza: richiesta {k + 1}/11");
				Stopwatch sw = Stopwatch.StartNew();
				HttpResponseMessage val = await http.GetAsync("https://speed.cloudflare.com/__down?bytes=0", (HttpCompletionOption)1, ct);
				try
				{
					val.EnsureSuccessStatusCode();
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
				sw.Stop();
				if (k > 0)
				{
					lat.Add(sw.Elapsed.TotalMilliseconds);
				}
			}
			double jitter = ((lat.Count > 1) ? lat.Zip(lat.Skip(1), (double a, double b) => Math.Abs(a - b)).Average() : 0.0);
			List<double> list = lat.OrderBy((double x) => x).ToList();
			double median = list[list.Count / 2];
			log($"  Latenza: minima {list.First():N0} ms, mediana {median:N0} ms, jitter {jitter:N1} ms");
			double bestDown = 0.0;
			long doneDown = 0L;
			int[] array = new int[3] { 10000000, 25000000, 50000000 };
			foreach (int bytes2 in array)
			{
				ct.ThrowIfCancellationRequested();
				long baseDown = doneDown;
				double num = await DownloadAsync(http, bytes2, ct, delegate(long n)
				{
					progress2(10 + (int)(50 * (baseDown + n) / 85000000), $"Download {bytes2 / 1000000} MB: {(double)n / 1000000.0:N1} MB ricevuti");
				});
				doneDown += bytes2;
				bestDown = Math.Max(bestDown, num);
				log($"  Download {bytes2 / 1000000} MB: {num:N1} Mbps");
			}
			double bestUp = 0.0;
			long doneUp = 0L;
			array = new int[3] { 5000000, 10000000, 20000000 };
			foreach (int bytes in array)
			{
				ct.ThrowIfCancellationRequested();
				long baseUp = doneUp;
				double num2 = await UploadAsync(http, bytes, ct, delegate(long n)
				{
					progress2(60 + (int)(40 * (baseUp + n) / 35000000), $"Upload {bytes / 1000000} MB: {(double)n / 1000000.0:N1} MB inviati");
				});
				doneUp += bytes;
				bestUp = Math.Max(bestUp, num2);
				log($"  Upload {bytes / 1000000} MB: {num2:N1} Mbps");
			}
			progress2(100, "Speed test completato");
			log("");
			log($"RISULTATO  Download {bestDown:N1} Mbps  |  Upload {bestUp:N1} Mbps  |  Latenza {median:N0} ms  |  Jitter {jitter:N1} ms");
			log("Valori indicativi: dipendono dal Wi-Fi, dal carico della rete e dal server Cloudflare raggiunto.");
		}
		finally
		{
			((IDisposable)http)?.Dispose();
		}
	}

	private static async Task<double> DownloadAsync(HttpClient http, int bytes, CancellationToken ct, Action<long> onBytes)
	{
		byte[] buffer = new byte[81920];
		long total = 0L;
		Stopwatch sw = Stopwatch.StartNew();
		HttpResponseMessage r = await http.GetAsync(string.Format("{0}/__down?bytes={1}", "https://speed.cloudflare.com", bytes), (HttpCompletionOption)1, ct);
		try
		{
			r.EnsureSuccessStatusCode();
			using Stream s = await r.Content.ReadAsStreamAsync();
			long lastReport = 0L;
			int num;
			while ((num = await s.ReadAsync(buffer, 0, buffer.Length, ct)) > 0)
			{
				total += num;
				if (total - lastReport >= 1000000)
				{
					lastReport = total;
					onBytes(total);
				}
			}
		}
		finally
		{
			((IDisposable)r)?.Dispose();
		}
		sw.Stop();
		return (double)(total * 8) / sw.Elapsed.TotalSeconds / 1000000.0;
	}

	private static async Task<double> UploadAsync(HttpClient http, int bytes, CancellationToken ct, Action<long> onBytes)
	{
		byte[] array = new byte[bytes];
		new Random().NextBytes(array);
		ProgressContent progressContent = new ProgressContent(array, onBytes);
		((HttpContent)progressContent).Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
		Stopwatch sw = Stopwatch.StartNew();
		HttpResponseMessage val = await http.PostAsync("https://speed.cloudflare.com/__up", (HttpContent)(object)progressContent, ct);
		try
		{
			val.EnsureSuccessStatusCode();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		sw.Stop();
		return (double)bytes * 8.0 / sw.Elapsed.TotalSeconds / 1000000.0;
	}
}
