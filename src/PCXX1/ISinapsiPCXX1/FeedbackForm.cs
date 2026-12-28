using System;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class FeedbackForm : Form
{
	private readonly TextBox _text;

	private readonly string? _reportFile;

	private readonly string _summary;

	private readonly bool _isCrash;

	public FeedbackForm(string? crashText, string? reportFile, string summary)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected O, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Expected O, but got Unknown
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Expected O, but got Unknown
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Expected O, but got Unknown
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Expected O, but got Unknown
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Expected O, but got Unknown
		_isCrash = crashText != null;
		_reportFile = reportFile;
		_summary = summary;
		((Control)this).Text = (_isCrash ? "iSINAPSi PCXX1 Pro - si è verificato un errore" : "iSINAPSi PCXX1 Pro - Feedback");
		((Form)this).StartPosition = (FormStartPosition)1;
		((Form)this).Size = new Size(820, 600);
		((Control)this).MinimumSize = new Size(640, 420);
		((Control)this).BackColor = Theme.BgApp;
		((Control)this).ForeColor = Theme.Text;
		((Control)this).Font = new Font("Segoe UI", 9.75f);
		((Form)this).ShowInTaskbar = true;
		((Form)this).TopMost = _isCrash;
		Label val = new Label
		{
			Dock = (DockStyle)1,
			Height = 92,
			Padding = new Padding(14, 12, 14, 0),
			ForeColor = Theme.Text,
			Text = (_isCrash ? ("Si è verificato un errore imprevisto. È stato salvato un rapporto in locale" + ((reportFile != null) ? (":\n" + reportFile) : ".") + "\n\nNulla viene inviato automaticamente. Qui sotto vedi esattamente il testo che puoi condividere (nome utente, nome del PC, IP, MAC e numeri di serie sono oscurati).") : "Segnala un problema o proponi un miglioramento. Nulla viene inviato automaticamente: i pulsanti aprono la pagina GitHub o il programma di posta con il testo qui sotto, che puoi rileggere e modificare prima di inviarlo.\nI dati identificativi sono oscurati.")
		};
		_text = new TextBox
		{
			Dock = (DockStyle)5,
			Multiline = true,
			ReadOnly = true,
			ScrollBars = (ScrollBars)3,
			WordWrap = false,
			BackColor = Theme.BgInput,
			ForeColor = Theme.Text,
			BorderStyle = (BorderStyle)1,
			Font = new Font("Consolas", 9f),
			Text = (crashText ?? Diagnostics.Header())
		};
		Panel val2 = new Panel
		{
			Dock = (DockStyle)5,
			Padding = new Padding(14, 6, 14, 6)
		};
		((Control)val2).Controls.Add((Control)(object)_text);
		FlowLayoutPanel bar = new FlowLayoutPanel
		{
			Dock = (DockStyle)2,
			Height = 54,
			Padding = new Padding(10, 8, 10, 8),
			FlowDirection = (FlowDirection)0,
			BackColor = Theme.BgPanel
		};
		ToolTip tips = new ToolTip();
		string text = "Non ancora configurato (segnaposto in Feedback.cs): usa «Copia».";
		Btn(_isCrash ? "Segnala su GitHub" : "Segnala un problema", 168, delegate
		{
			OpenIssue("bug_report.yml");
		}, FeedbackConfig.RepoConfigured, FeedbackConfig.RepoConfigured ? "Apre nel browser il modulo di segnalazione precompilato (serve un account GitHub). Nulla viene inviato finché non premi Submit." : text);
		if (!_isCrash)
		{
			Btn("Proponi un'idea", 140, delegate
			{
				OpenIssue("feature_request.yml");
			}, FeedbackConfig.RepoConfigured, FeedbackConfig.RepoConfigured ? "Apre nel browser il modulo per proporre una funzione." : text);
		}
		Btn("Scrivi un'e-mail", 140, delegate
		{
			OpenMail();
		}, FeedbackConfig.EmailConfigured, FeedbackConfig.EmailConfigured ? "Apre il programma di posta con il testo precompilato." : text);
		Btn("Copia", 90, delegate
		{
			try
			{
				Clipboard.SetText(((Control)_text).Text);
			}
			catch
			{
			}
		}, enabled: true, "Copia il testo negli appunti");
		if (_reportFile != null)
		{
			Btn("Mostra file", 110, delegate
			{
				try
				{
					Process.Start("explorer.exe", "/select,\"" + _reportFile + "\"");
				}
				catch
				{
				}
			});
		}
		Button close = Btn("Chiudi", 90, delegate
		{
			((Form)this).Close();
		});
		((Form)this).CancelButton = (IButtonControl)(object)close;
		((Form)this).Shown += delegate
		{
			((TextBoxBase)_text).SelectionStart = 0;
			((TextBoxBase)_text).SelectionLength = 0;
			((Control)close).Focus();
		};
		((Control)this).Controls.Add((Control)(object)val2);
		((Control)this).Controls.Add((Control)(object)val);
		((Control)this).Controls.Add((Control)(object)bar);
		Button Btn(string t, int w, EventHandler h, bool enabled = true, string? tip = null)
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			Button val3 = Theme.Button(t, w);
			((Control)val3).Click += h;
			((Control)val3).Enabled = enabled;
			((Control)val3).Margin = new Padding(4, 0, 4, 0);
			if (tip != null)
			{
				tips.SetToolTip((Control)(object)val3, tip);
			}
			((Control)bar).Controls.Add((Control)(object)val3);
			return val3;
		}
	}

	private void OpenIssue(string template)
	{
		if (!FeedbackConfig.RepoConfigured)
		{
			return;
		}
		bool num = template == "bug_report.yml";
		StringBuilder url = new StringBuilder("https://github.com/maloxplay/iSINAPSi-PCXX1/issues/new?template=" + template);
		if (num)
		{
			P("title", "[Bug] " + _summary);
			P("versione", AppPaths.Version);
			P("edizione", "Pro portable");
			P("build", Diagnostics.BuildOnly());
			P("descrizione", _isCrash ? ("Errore imprevisto: " + _summary + "\n\n(descrivi cosa stavi facendo)") : "");
			string text = ((Control)_text).Text;
			if (text.Length > 3000)
			{
				text = text.Substring(0, 3000) + "\n[... testo troncato: il rapporto completo si copia con il pulsante «Copia»]";
			}
			P("log", text);
		}
		else
		{
			P("title", "[Idea] ");
		}
		OpenUrl(url.ToString());
		void P(string k, string v)
		{
			url.Append('&').Append(k).Append('=')
				.Append(Uri.EscapeDataString(v));
		}
	}

	private void OpenMail()
	{
		if (FeedbackConfig.EmailConfigured)
		{
			string text = ((Control)_text).Text;
			if (text.Length > 1500)
			{
				text = text.Substring(0, 1500) + "\r\n[... testo troncato: incolla il rapporto completo copiato con «Copia»]";
			}
			string stringToEscape = (_isCrash ? "Errore iSINAPSi PCXX1 " : "Feedback iSINAPSi PCXX1 ") + AppPaths.Version;
			OpenUrl("mailto:isinapsicloud@gmail.com?subject=" + Uri.EscapeDataString(stringToEscape) + "&body=" + Uri.EscapeDataString(text));
		}
	}

	private void OpenUrl(string url)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Process.Start(new ProcessStartInfo(url)
			{
				UseShellExecute = true
			});
			FileLog.Write("Feedback: aperto " + (url.StartsWith("mailto:") ? "programma di posta" : "modulo GitHub") + " (nessun invio automatico).");
		}
		catch (Exception ex)
		{
			MessageBox.Show((IWin32Window)(object)this, "Impossibile aprire il collegamento: " + ex.Message + "\n\nUsa «Copia».", ((Control)this).Text);
		}
	}
}
