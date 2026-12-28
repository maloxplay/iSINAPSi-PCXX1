using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed partial class MainForm
{
	private AdapterGrid? _liteAdapterGrid;

	private void AddGroupedPages(FlowLayoutPanel nav)
	{
		if (WinPeDetect.IsWinPe())
		{
			((Control)this).Text = AppPaths.ProductName + "  ·  PRONTO SOCCORSO LIVE";
		}
		if (AppPaths.IsLite)
		{
			AddPage(nav, "SPAZIO E PULIZIA", BuildLiteSpazioPuliziaPage());
			AddPage(nav, "SISTEMA", BuildLiteSistemaPage());
			AddPage(nav, "RETE", BuildLiteRetePage());
			AddPage(nav, "PRONTO SOCCORSO", BuildProntoSoccorsoPage());
			AddPage(nav, "STRUMENTI", BuildLiteStrumentiPage());
			return;
		}
		AddPage(nav, "INTERVENTO", BuildInterventoPage());
		AddPage(nav, "SPAZIO E PULIZIA", BuildSpazioPuliziaPage());
		AddPage(nav, "SISTEMA", BuildSistemaGruppoPage());
		AddPage(nav, "RIPARAZIONE", BuildRiparazioneGruppoPage());
		AddPage(nav, "RETE", BuildRetePage());
		AddPage(nav, "AUTOMAZIONE", BuildAutomazioneGruppoPage());
		AddPage(nav, "STRUMENTI", BuildStrumentiPage());
	}

	private Control BuildInterventoPage()
	{
		return BuildAuditReportPage();
	}

	private Control BuildSpazioPuliziaPage()
	{
		FlowLayoutPanel val = NewPage();
		Section(val, "ANALISI SPAZIO E QUARANTENA");
		Tool(val, "Analizza spazio...", "Treemap, albero per dimensione, spiegazione «A cosa serve», Cestino o Quarantena PCXX1", OnSpaceAnalysis);
		Tool(val, "Ripristina da Quarantena...", "Ripristina file e cartelle spostati in Quarantena PCXX1, anche da USB Live, con verifica SHA-256", OnFileQuarantineRestore);
		Tool(val, "Trova duplicati...", "Scegli una cartella: dimensione, hash parziale e SHA-256 completo; selezione automatica, mai tutte le copie", OnDuplicates);
		Note(val, "Sola lettura finché non scegli un'azione. Giunzioni e collegamenti simbolici non vengono seguiti. Preferire Cestino o Quarantena: l'eliminazione definitiva resta disponibile con doppia conferma.");
		BuildQuickCleanSection(val);
		Section(val, "CARTELLA DOWNLOAD");
		Tool(val, "Cartella Download...", "Anteprima, filtro per età, nessun file preselezionato, Cestino predefinito", OnDownloads, danger: true);
		Section(val, "ELIMINAZIONE SICURA");
		Tool(val, "Eliminazione sicura di file e cartelle...", "Sovrascrittura nel codice (Rapido, Standard NIST 800-88 Clear, Rafforzato, Estremo), avviso SSD/USB, doppia conferma, cartelle di sistema bloccate", OnSecureDelete, danger: true);
		Section(val, "FILE TEMPORANEI");
		Tool(val, "Pulizia file temporanei", "Temp utente e sistema, INetCache, CrashDumps, cache Windows Update, report errori, Cestino", OnCleanup, danger: true);
		Section(val, "AGGIORNAMENTI SCARICATI");
		Tool(val, "Elimina aggiornamenti scaricati", "Arresta wuauserv e BITS, svuota SoftwareDistribution\\Download, riavvia i servizi", OnCleanWU, danger: true);
		Section(val, "STAMPA");
		Tool(val, "Pulizia spooler di stampa", "Arresta lo Spooler, svuota la coda di stampa, riavvia il servizio", OnSpooler, danger: true);
		Tool(val, "Pulizia disco di Windows (cleanmgr)", "Avvia Pulizia disco e, alla chiusura, mostra lo spazio recuperato", OnCleanmgr);
		return val;
	}

	private Control BuildSistemaGruppoPage()
	{
		FlowLayoutPanel val = NewPage();
		Section(val, "STATO DEL SISTEMA");
		Tool(val, "Report di sistema", "CPU, RAM, dischi/SMART, seriale e BIOS, versione e attivazione di Windows, rete", OnReport);
		Tool(val, "Programmi all'avvio...", "Elenco, disattivazione reversibile e backup", OnStartupManager);
		Tool(val, "Servizi...", "Elenco, avvio/arresto e tipo di avvio; servizi essenziali protetti", OnServicesManager);
		Tool(val, "Salute dei dischi (SMART)", "Sola lettura", OnDiskHealth);
		Section(val, "DISINSTALLA");
		Tool(val, "Disinstallazione completa...", "Disinstallatore ufficiale, rimozione forzata e residui", OnUninstall);
		Section(val, "BACKUP DRIVER");
		Tool(val, "Backup driver...", "Esportazione con pnputil, elenco periferiche e ripristino", OnDriverBackup);
		return val;
	}

	private Control BuildRiparazioneGruppoPage()
	{
		FlowLayoutPanel val = NewPage();
		BuildProntoSoccorsoSection(val);
		Section(val, "RIPARAZIONE WINDOWS");
		Tool(val, "Punto di ripristino...", "Crea un punto di ripristino prima delle modifiche", OnRestorePoint);
		Tool(val, "SFC /scannow", "Controllo file di sistema", OnSfc);
		Tool(val, "DISM RestoreHealth", "Ripara l'immagine di Windows", () => RunDism("/RestoreHealth", modifies: true), danger: true);
		Section(val, "WINDOWS UPDATE");
		Tool(val, "Stato di Windows Update", "Sola lettura", OnWUStatus);
		Section(val, "RECUPERO FILE");
		Tool(val, "Avvia recupero con Windows File Recovery", "winfr, se installato dal Microsoft Store", OnWinfrRun, danger: true);
		return val;
	}

	private Control BuildAutomazioneGruppoPage()
	{
		FlowLayoutPanel host = new FlowLayoutPanel
		{
			Dock = DockStyle.Fill,
			FlowDirection = FlowDirection.TopDown,
			WrapContents = false,
			AutoScroll = true,
			BackColor = Theme.BgApp
		};
		Control auto = BuildAutomazionePage();
		auto.Dock = DockStyle.Top;
		auto.Height = 360;
		host.Controls.Add(auto);
		Section(host, "ATTIVITÀ SCHEDULATE");
		Tool(host, "Gestisci attività schedulate...", "Attività in \\iSINAPSi\\PCXX1\\", OnFixedTasks);
		return host;
	}

	private Control BuildProntoSoccorsoPage()
	{
		FlowLayoutPanel val = NewPage();
		BuildProntoSoccorsoSection(val);
		Section(val, "ANALISI SPAZIO OFFLINE");
		Tool(val, "Analizza spazio...", "Stessa treemap e spiegazioni «A cosa serve» sui volumi offline", OnSpaceAnalysis);
		Tool(val, "Ripristina da Quarantena...", "Funziona anche da USB Live", OnFileQuarantineRestore);
		return val;
	}

	private void BuildProntoSoccorsoSection(FlowLayoutPanel val)
	{
		Section(val, "PRONTO SOCCORSO LIVE");
		if (WinPeDetect.IsWinPe())
		{
			Note(val, "Modalità LIVE attiva: PCXX1 è in esecuzione da Windows PE / WinRE. Scegliere il volume Windows offline da riparare.");
		}
		else
		{
			Note(val, "Da Windows in esecuzione si possono analizzare e riparare installazioni offline su USB/SATA. In WinPE la stessa finestra evidenzia la modalità Live.");
		}
		Tool(val, "Apri Pronto Soccorso Live...", "Volumi offline, BitLocker, hive, DISM, SFC, BSOD, Safe Mode, riparazione avvio GPT/MBR", OnLiveRecovery);
		Tool(val, "Crea supporto WinPE Live...", "Genera lo script per ADK/WinRE sul PC del tecnico. Nessun file Microsoft incluso.", OnWinPeBuilder);
		Tool(val, "Ripristina da Quarantena...", "Ripristino con verifica SHA-256, anche da USB", OnFileQuarantineRestore);
	}

	private Control BuildLiteSpazioPuliziaPage()
	{
		FlowLayoutPanel val = NewPage();
		BuildQuickCleanSection(val);
		Section(val, "ANALISI SPAZIO");
		Tool(val, "Analizza spazio...", "Treemap, spiegazione «A cosa serve», Cestino o Quarantena PCXX1", OnSpaceAnalysis);
		Tool(val, "Ripristina da Quarantena...", "Ripristino con verifica di integrità", OnFileQuarantineRestore);
		Section(val, "CARTELLA DOWNLOAD");
		Tool(val, "Cartella Download...", "Mai preselezionata: anteprima, filtro per età, conferma esplicita, Cestino predefinito", OnDownloads, danger: true);
		Note(val, "Le pulizie di sistema e l'eliminazione sicura richiedono l'edizione Pro.");
		return val;
	}

	private Control BuildLiteSistemaPage()
	{
		FlowLayoutPanel val = NewPage();
		Section(val, "INFORMAZIONI SUL PC");
		Tool(val, "Informazioni sul PC", "CPU, RAM, dischi, scheda madre, BIOS, Windows e rete", OnLiteReport);
		BuildHardwareSection(val);
		BuildReportSections(val);
		return val;
	}

	private Control BuildLiteRetePage()
	{
		FlowLayoutPanel val = NewPage();
		Section(val, "STATO DELLA RETE");
		AdapterGrid adapterGrid = new AdapterGrid();
		((Control)adapterGrid).Size = new Size(410, 158);
		((Control)adapterGrid).Margin = new Padding(0, 2, 0, 4);
		_liteAdapterGrid = adapterGrid;
		val.Controls.Add(adapterGrid);
		Note(val, "● Attiva   ○ Disattivata   ⚠ Cavo scollegato   ⚠ Nessun IP / APIPA. Riattivare o disattivare una scheda richiede l'edizione Pro.");
		Tool(val, "Dettagli delle schede di rete", "Nome, stato, velocità, MAC, DHCP, IPv4, gateway e DNS (sola lettura)", OnLiteNetStatus);
		Tool(val, "Test connessione (ping 8.8.8.8 e 1.1.1.1)", "Verifica rapida della connettività Internet", OnLitePing);
		Tool(val, "Speed test (Cloudflare)", "Latenza, jitter, download e upload in Mbps. Risultati indicativi", OnSpeedTest);
		return val;
	}

	private Control BuildLiteStrumentiPage()
	{
		FlowLayoutPanel val = NewPage();
		Section(val, "ASSISTENZA REMOTA - MANUHELP");
		Tool(val, "ManuHelp: pagina di download di RustDesk", "Apre la pagina ufficiale delle release di RustDesk", OnManuHelp);
		Note(val, "RustDesk è software di terze parti (licenza AGPL-3.0): iSINAPSi PCXX1 apre solo la pagina ufficiale di download.");
		Section(val, "FEEDBACK");
		Tool(val, "Segnala un problema o proponi un'idea", "Apre il modulo precompilato. Nulla viene inviato automaticamente", delegate
		{
			FeedbackForm feedbackForm = new FeedbackForm(null, null, "");
			try
			{
				feedbackForm.ShowDialog(this);
			}
			finally
			{
				feedbackForm.Dispose();
			}
			return Task.CompletedTask;
		});
		BuildManutenzioneSection(val);
		return val;
	}

	private Task OnLiveRecovery()
	{
		LogHeader("Pronto Soccorso Live");
		using LiveRecoveryForm form = new LiveRecoveryForm(SpaceLog);
		form.ShowDialog(this);
		return Task.CompletedTask;
	}

	private Task OnWinPeBuilder()
	{
		LogHeader("Creazione supporto WinPE Live");
		using WinPeBuilderForm form = new WinPeBuilderForm();
		form.ShowDialog(this);
		return Task.CompletedTask;
	}

	private Task OnFileQuarantineRestore()
	{
		LogHeader("Ripristina da Quarantena");
		using QuarantineForm form = new QuarantineForm();
		form.ShowDialog(this);
		return Task.CompletedTask;
	}

	private async Task OnLiteNetStatus()
	{
		LogHeader("Stato delle schede di rete");
		BeginStep("Lettura delle schede di rete...");
		var list = await Task.Run(() => NetAdapters.Read());
		_liteAdapterGrid?.SetItems(list);
		foreach (NetAdapters.Info item in list)
		{
			LogLine(NetAdapters.Symbol(item.State) + " " + item.Name + "  [" + item.Desc + "]  " + NetAdapters.Label(item.State) + (item.InUse ? " · in uso" : ""), NetAdapters.ColorOf(item.State));
		}
		if (list.Count == 0)
		{
			LogLine("Nessuna scheda trovata.", Theme.Warn);
		}
	}

	private async Task OnLitePing()
	{
		LogHeader("Test connessione");
		Steps(2);
		AllowCancel();
		foreach (string text in new[] { "8.8.8.8", "1.1.1.1" })
		{
			if (_runner.CancelRequested)
			{
				break;
			}
			await RunProcess(ProcessRunner.Sys32("ping.exe"), "-n 4 " + text, ProcessRunner.Oem);
		}
	}

	private async Task OnLiteReport()
	{
		LogHeader("Informazioni sul PC");
		AllowCancel();
		BeginStep("Raccolta delle informazioni...");
		await RunScript("ReportSistema.ps1");
	}
}
