using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Management;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ISinapsiPCXX1;

internal sealed class ProcessRunner
{
	private Process? _current;

	public bool CancelRequested { get; private set; }

	public static Encoding Oem => Encoding.GetEncoding(CultureInfo.CurrentCulture.TextInfo.OEMCodePage);

	public static string PowerShellExe => Path.Combine(Environment.SystemDirectory, "WindowsPowerShell", "v1.0", "powershell.exe");

	public static string Sys32(string exe)
	{
		return Path.Combine(Environment.SystemDirectory, exe);
	}

	public void ResetCancel()
	{
		CancelRequested = false;
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool AttachConsole(uint dwProcessId);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool FreeConsole();

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool SetConsoleCtrlHandler(IntPtr handler, bool add);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool GenerateConsoleCtrlEvent(uint dwCtrlEvent, uint dwProcessGroupId);

	public bool SendCtrlC()
	{
		Process current = _current;
		if (current == null)
		{
			return false;
		}
		try
		{
			if (current.HasExited)
			{
				return false;
			}
			FreeConsole();
			if (!AttachConsole((uint)current.Id))
			{
				return false;
			}
			SetConsoleCtrlHandler(IntPtr.Zero, add: true);
			bool num = GenerateConsoleCtrlEvent(0u, 0u);
			Thread.Sleep(300);
			FreeConsole();
			Task.Delay(3000).ContinueWith((Task _) => SetConsoleCtrlHandler(IntPtr.Zero, add: false));
			if (num)
			{
				CancelRequested = true;
			}
			return num;
		}
		catch
		{
			return false;
		}
	}

	public void Cancel()
	{
		CancelRequested = true;
		Process current = _current;
		if (current == null)
		{
			return;
		}
		try
		{
			if (!current.HasExited)
			{
				KillTree(current.Id, 0);
			}
		}
		catch
		{
		}
	}

	private static void KillTree(int pid, int depth)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (depth > 8)
		{
			return;
		}
		try
		{
			ManagementObjectSearcher val = new ManagementObjectSearcher("SELECT ProcessId FROM Win32_Process WHERE ParentProcessId = " + pid);
			try
			{
				var enumerator = val.Get().GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						KillTree(Convert.ToInt32(((ManagementBaseObject)(ManagementObject)enumerator.Current)["ProcessId"]), depth + 1);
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
		try
		{
			using Process process = Process.GetProcessById(pid);
			process.Kill();
			process.WaitForExit(5000);
		}
		catch
		{
		}
	}

	public Task<int> RunAsync(string fileName, string arguments, Encoding encoding, Action<string> onLine)
	{
		Action<string> onLine2 = onLine;
		TaskCompletionSource<int> tcs = new TaskCompletionSource<int>();
		ProcessStartInfo startInfo = new ProcessStartInfo(fileName, arguments)
		{
			UseShellExecute = false,
			CreateNoWindow = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			StandardOutputEncoding = encoding,
			StandardErrorEncoding = encoding,
			WorkingDirectory = Environment.SystemDirectory
		};
		Process p = new Process
		{
			StartInfo = startInfo,
			EnableRaisingEvents = true
		};
		p.OutputDataReceived += delegate(object s, DataReceivedEventArgs e)
		{
			if (e.Data != null)
			{
				onLine2(e.Data.Replace("\0", ""));
			}
		};
		p.ErrorDataReceived += delegate(object s, DataReceivedEventArgs e)
		{
			if (e.Data != null)
			{
				onLine2(e.Data.Replace("\0", ""));
			}
		};
		p.Exited += delegate
		{
			try
			{
				p.WaitForExit();
				tcs.TrySetResult(p.ExitCode);
			}
			catch (Exception exception2)
			{
				tcs.TrySetException(exception2);
			}
			finally
			{
				_current = null;
				p.Dispose();
			}
		};
		try
		{
			p.Start();
			_current = p;
			p.BeginOutputReadLine();
			p.BeginErrorReadLine();
		}
		catch (Exception exception)
		{
			p.Dispose();
			tcs.TrySetException(exception);
		}
		return tcs.Task;
	}

	public async Task<int> RunScriptAsync(string scriptName, string scriptArgs, Action<string> onLine)
	{
		string path2 = AppPaths.EnsureSecureBinDir();
		string path = Path.Combine(path2, Guid.NewGuid().ToString("N").Substring(0, 12) + "_" + scriptName);
		string body = LoadText("Scripts." + scriptName);
		body = InsertAfterParam(body, "[Console]::OutputEncoding = [System.Text.Encoding]::UTF8\r\n$OutputEncoding = [System.Text.Encoding]::UTF8\r\n");
		UTF8Encoding uTF8Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
		byte[] array = Combine(uTF8Encoding.GetPreamble(), uTF8Encoding.GetBytes(body));
		using (FileStream fileStream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
		{
			fileStream.Write(array, 0, array.Length);
		}
		if (!BytesEqual(File.ReadAllBytes(path), array))
		{
			try
			{
				File.Delete(path);
			}
			catch
			{
			}
			throw new IOException("Lo script estratto non coincide con quello incorporato: esecuzione annullata.");
		}
		try
		{
			string arguments = "-NoProfile -NonInteractive -ExecutionPolicy RemoteSigned -File \"" + path + "\" " + scriptArgs;
			return await RunAsync(PowerShellExe, arguments, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), onLine);
		}
		finally
		{
			try
			{
				File.Delete(path);
			}
			catch
			{
			}
		}
	}

	public async Task<(int code, List<string> lines)> CaptureScriptAsync(string scriptName, string scriptArgs, Action<string>? onLine = null, Func<string, bool>? hide = null)
	{
		Action<string> onLine2 = onLine;
		Func<string, bool> hide2 = hide;
		List<string> lines = new List<string>();
		return (code: await RunScriptAsync(scriptName, scriptArgs, delegate(string l)
		{
			if (!l.StartsWith("##PROGRESS|", StringComparison.Ordinal))
			{
				lock (lines)
				{
					lines.Add(l);
				}
			}
			if (onLine2 != null && (hide2 == null || !hide2(l)))
			{
				onLine2(l);
			}
		}).ConfigureAwait(continueOnCapturedContext: false), lines: lines);
	}

	private static byte[] Combine(byte[] a, byte[] b)
	{
		byte[] array = new byte[a.Length + b.Length];
		Buffer.BlockCopy(a, 0, array, 0, a.Length);
		Buffer.BlockCopy(b, 0, array, a.Length, b.Length);
		return array;
	}

	private static bool BytesEqual(byte[] a, byte[] b)
	{
		if (a.Length != b.Length)
		{
			return false;
		}
		for (int i = 0; i < a.Length; i++)
		{
			if (a[i] != b[i])
			{
				return false;
			}
		}
		return true;
	}

	public static string LoadText(string resource)
	{
		using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resource);
		if (stream == null)
		{
			throw new FileNotFoundException("Risorsa non trovata: " + resource);
		}
		using StreamReader streamReader = new StreamReader(stream);
		return streamReader.ReadToEnd();
	}

	private static string InsertAfterParam(string body, string prefix)
	{
		int num = body.IndexOf("\nparam(", StringComparison.OrdinalIgnoreCase);
		if (num < 0)
		{
			return prefix + body;
		}
		int num2 = 0;
		for (int i = num + 1; i < body.Length; i++)
		{
			if (body[i] == '(')
			{
				num2++;
			}
			else
			{
				if (body[i] != ')')
				{
					continue;
				}
				num2--;
				if (num2 == 0)
				{
					int num3 = body.IndexOf('\n', i);
					if (num3 < 0)
					{
						num3 = body.Length - 1;
					}
					return body.Substring(0, num3 + 1) + prefix + body.Substring(num3 + 1);
				}
			}
		}
		return prefix + body;
	}
}
