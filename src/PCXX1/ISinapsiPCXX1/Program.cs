using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Net;
using System.Security.Principal;
using System.Text;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal static class Program
{
	[STAThread]
	private static int Main(string[] args)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Invalid comparison between Unknown and I4
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Invalid comparison between Unknown and I4
		try
		{
			ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
		}
		catch
		{
		}
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(false);
		CrashReporter.Install();
		bool flag = Cli.IsCliRequest(args);
		if (flag || Cli.IsUnknownOption(args))
		{
			Cli.AttachParent();
			if (!flag)
			{
				AppPaths.Init();
				Cli.Bad("comando sconosciuto: " + args[0]);
				return 2;
			}
		}
		if (!AppPaths.IsLite)
		{
			using (WindowsIdentity ntIdentity = WindowsIdentity.GetCurrent())
			{
				if (!new WindowsPrincipal(ntIdentity).IsInRole(WindowsBuiltInRole.Administrator))
				{
					if (flag)
					{
						Cli.W("iSINAPSi PCXX1 Pro: servono i privilegi di amministratore (aprire il prompt dei comandi come amministratore).");
						return 5;
					}
					if ((int)MessageBox.Show("iSINAPSi PCXX1 Pro modifica impostazioni di sistema e va eseguito come amministratore.\n\nRiaprirlo come amministratore? (Windows chiederà la conferma del Controllo account utente)", "iSINAPSi PCXX1 Pro", (MessageBoxButtons)4, (MessageBoxIcon)64) != 6)
					{
						return 5;
					}
					try
					{
						Process.Start(new ProcessStartInfo(Application.ExecutablePath, QuoteArgs(args))
						{
							UseShellExecute = true,
							Verb = "runas",
							WorkingDirectory = AppDomain.CurrentDomain.BaseDirectory
						});
					}
					catch (Win32Exception)
					{
					}
					return 0;
				}
			}
		}
		AppPaths.Init();
		if (flag)
		{
			return Cli.Run(args);
		}
		if (!Disclaimer.Accepted())
		{
			DisclaimerForm disclaimerForm = new DisclaimerForm();
			try
			{
				if ((int)((Form)disclaimerForm).ShowDialog() != 1 || !disclaimerForm.AcceptLicense.Checked || !disclaimerForm.AcceptClauses.Checked)
				{
					return 0;
				}
			}
			finally
			{
				((IDisposable)(object)disclaimerForm)?.Dispose();
			}
			Disclaimer.SaveAcceptance();
		}
		MainForm form = new MainForm();
		try
		{
			((Form)form).Shown += delegate
			{
				UiWatchdog.Start((Control)(object)form);
			};
			Application.Run((Form)(object)form);
		}
		finally
		{
			if (form != null)
			{
				((IDisposable)(object)form).Dispose();
			}
		}
		UiWatchdog.Stop();
		return 0;
	}

	private static string QuoteArgs(string[] args)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string text in args)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append((text.Length > 0 && text.IndexOfAny(new char[3] { ' ', '\t', '"' }) < 0) ? text : ("\"" + text.Replace("\"", "\\\"") + "\""));
		}
		return stringBuilder.ToString();
	}
}
