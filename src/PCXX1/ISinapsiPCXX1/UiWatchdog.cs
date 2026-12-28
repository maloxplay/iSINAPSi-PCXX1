using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal static class UiWatchdog
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static MethodInvoker _003C_003E9__11_0;

		internal void _003CLoop_003Eb__11_0()
		{
			Interlocked.Exchange(ref _lastBeatMs, Clock.ElapsedMilliseconds);
			Interlocked.Exchange(ref _pending, 0);
		}
	}

	public const int ThresholdSeconds = 5;

	private static readonly Stopwatch Clock = Stopwatch.StartNew();

	private static long _lastBeatMs;

	private static int _pending;

	private static int _freezes;

	private static Thread? _thread;

	private static volatile bool _stop;

	public static int FreezeCount => Volatile.Read(ref _freezes);

	public static void Start(Control ui)
	{
		Control ui2 = ui;
		if (_thread == null)
		{
			Interlocked.Exchange(ref _lastBeatMs, Clock.ElapsedMilliseconds);
			_thread = new Thread((ThreadStart)delegate
			{
				Loop(ui2);
			})
			{
				IsBackground = true,
				Name = "UiWatchdog",
				Priority = ThreadPriority.BelowNormal
			};
			_thread.Start();
		}
	}

	public static void Stop()
	{
		_stop = true;
	}

	private static void Loop(Control ui)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		bool flag = false;
		long num = 0L;
		while (!_stop)
		{
			Thread.Sleep(500);
			if (ui.IsDisposed)
			{
				break;
			}
			if (Interlocked.CompareExchange(ref _pending, 1, 0) == 0)
			{
				try
				{
					if (!ui.IsHandleCreated)
					{
						Interlocked.Exchange(ref _pending, 0);
						continue;
					}
					object obj = _003C_003Ec._003C_003E9__11_0;
					if (obj == null)
					{
						MethodInvoker val = delegate
						{
							Interlocked.Exchange(ref _lastBeatMs, Clock.ElapsedMilliseconds);
							Interlocked.Exchange(ref _pending, 0);
						};
						_003C_003Ec._003C_003E9__11_0 = val;
						obj = (object)val;
					}
					ui.BeginInvoke((Delegate)obj);
				}
				catch
				{
					Interlocked.Exchange(ref _pending, 0);
					break;
				}
			}
			long num2 = Clock.ElapsedMilliseconds - Interlocked.Read(ref _lastBeatMs);
			if (!flag && num2 > 5000)
			{
				flag = true;
				num = Clock.ElapsedMilliseconds - num2;
				Interlocked.Increment(ref _freezes);
				string currentOperation = CrashReporter.CurrentOperation;
				FileLog.Write($"WATCHDOG: l'interfaccia non risponde da oltre {5} s" + (string.IsNullOrEmpty(currentOperation) ? "" : (" (operazione: " + currentOperation + ")")));
			}
			else if (flag && num2 < 1000)
			{
				flag = false;
				FileLog.Write($"WATCHDOG: interfaccia di nuovo reattiva dopo circa {(double)(Clock.ElapsedMilliseconds - num) / 1000.0:0.0} s di blocco");
			}
		}
	}
}
