using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal static class CrashReporter
{
	private static int _showing;

	public static volatile string CurrentOperation = "";

	public static event Action<string>? BackgroundErrorLogged;

	public static void Install()
	{
		Application.SetUnhandledExceptionMode((UnhandledExceptionMode)2);
		Application.ThreadException += delegate(object s, ThreadExceptionEventArgs e)
		{
			Handle(e.Exception, "Application.ThreadException", canContinue: true, showDialog: true);
		};
		AppDomain.CurrentDomain.UnhandledException += delegate(object s, UnhandledExceptionEventArgs e)
		{
			Handle(e.ExceptionObject as Exception, "AppDomain.UnhandledException", canContinue: false, showDialog: true);
		};
		TaskScheduler.UnobservedTaskException += delegate(object s, UnobservedTaskExceptionEventArgs e)
		{
			e.SetObserved();
			string text = Handle(e.Exception, "TaskScheduler.UnobservedTaskException", canContinue: true, showDialog: false);
			try
			{
				CrashReporter.BackgroundErrorLogged?.Invoke(text ?? "");
			}
			catch
			{
			}
		};
	}

	public static string? Handle(Exception? ex, string source, bool canContinue, bool showDialog)
	{
		string text = null;
		string text2;
		try
		{
			text2 = BuildReport(ex, source, canContinue);
			FileLog.Write("ERRORE NON GESTITO (" + source + "): " + Diagnostics.Mask(ex?.GetType().FullName + ": " + ex?.Message));
			try
			{
				Directory.CreateDirectory(GeneratedFiles.CrashDir);
				text = Path.Combine(GeneratedFiles.CrashDir, string.Format("{0}_Crash_{1:yyyyMMdd_HHmmss_fff}.txt", "PCXX1", DateTime.Now));
				File.WriteAllText(text, text2, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
				FileLog.Write("Rapporto di errore salvato: " + text);
			}
			catch
			{
				text = null;
			}
		}
		catch (Exception ex2)
		{
			text2 = "Impossibile creare il rapporto: " + ex2.Message;
		}
		if (!showDialog)
		{
			return text;
		}
		if (Interlocked.Exchange(ref _showing, 1) == 1)
		{
			return text;
		}
		string summary;
		string fileShown;
		string textShown;
		try
		{
			summary = ((ex == null) ? source : (ex.GetType().Name + ": " + Diagnostics.Mask(FirstLine(ex.Message))));
			if (summary.Length > 120)
			{
				summary = summary.Substring(0, 120);
			}
			fileShown = text;
			textShown = text2;
			if (Thread.CurrentThread.GetApartmentState() == ApartmentState.STA)
			{
				Show();
			}
			else
			{
				Thread thread = new Thread(Show);
				thread.IsBackground = true;
				thread.SetApartmentState(ApartmentState.STA);
				thread.Start();
				thread.Join();
			}
		}
		catch
		{
		}
		finally
		{
			Interlocked.Exchange(ref _showing, 0);
		}
		return text;
		void Show()
		{
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			FeedbackForm feedbackForm = new FeedbackForm(textShown + (canContinue ? "" : "\r\n\r\nL'applicazione verrà chiusa."), fileShown, summary);
			try
			{
				((Form)feedbackForm).ShowDialog();
			}
			finally
			{
				((IDisposable)(object)feedbackForm)?.Dispose();
			}
		}
	}

	private static string FirstLine(string s)
	{
		int num = s.IndexOfAny(new char[2] { '\r', '\n' });
		if (num >= 0)
		{
			return s.Substring(0, num);
		}
		return s;
	}

	private static string BuildReport(Exception? ex, string source, bool canContinue)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("iSINAPSi PCXX1 Pro - rapporto di errore (generato in locale, non inviato)");
		stringBuilder.AppendLine("=====================================================================");
		stringBuilder.AppendLine(Diagnostics.Header());
		stringBuilder.AppendLine($"Data: {DateTime.Now:yyyy-MM-dd HH:mm:ss} (UTC{DateTimeOffset.Now:zzz})");
		stringBuilder.AppendLine("Origine: " + source + (canContinue ? "" : " (errore irreversibile)"));
		string currentOperation = CurrentOperation;
		stringBuilder.AppendLine("Operazione in corso: " + (string.IsNullOrEmpty(currentOperation) ? "nessuna" : Diagnostics.Mask(currentOperation)));
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("--- Eccezione ---");
		stringBuilder.AppendLine((ex == null) ? "(oggetto eccezione non disponibile)" : Diagnostics.Mask(ex.ToString()));
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("--- Ultime righe del registro ---");
		stringBuilder.AppendLine(Diagnostics.LastLogLines(30));
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("Dati identificativi oscurati: nome utente, nome del PC, dominio, percorsi del profilo, IP, MAC, e-mail, GUID, numeri di serie e chiavi.");
		return stringBuilder.ToString();
	}
}
