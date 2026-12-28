using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ISinapsiPCXX1.Automation;
using Microsoft.Win32;

namespace ISinapsiPCXX1;

internal sealed partial class MainForm : Form
{
	private sealed class ProfileItem
	{
		public string Key = "";

		public string Label = "";

		public override string ToString()
		{
			return Label;
		}
	}

	internal enum UninstallMode
	{
		Normale,
		Forzata,
		SoloResidui
	}

	private sealed class DriveItem
	{
		public string Letter = "";

		public string Text = "";

		public override string ToString()
		{
			return Text;
		}
	}

	[CompilerGenerated]
	private sealed class _003CFmtSnapshot_003Ed__116 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private Dictionary<string, long> s;

		public Dictionary<string, long> _003C_003E3__s;

		private Dictionary<string, long>.Enumerator _003C_003E7__wrap1;

		string IEnumerator<string>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CFmtSnapshot_003Ed__116(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 1)
			{
				try
				{
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			}
			_003C_003E7__wrap1 = default(Dictionary<string, long>.Enumerator);
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			try
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = s.GetEnumerator();
					_003C_003E1__state = -3;
					break;
				case 1:
					_003C_003E1__state = -3;
					break;
				}
				if (_003C_003E7__wrap1.MoveNext())
				{
					KeyValuePair<string, long> current = _003C_003E7__wrap1.Current;
					_003C_003E2__current = current.Key.TrimEnd(new char[1] { '\\' }) + " " + DiskSpace.Fmt(current.Value);
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003Em__Finally1();
				_003C_003E7__wrap1 = default(Dictionary<string, long>.Enumerator);
				return false;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap1).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			_003CFmtSnapshot_003Ed__116 _003CFmtSnapshot_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CFmtSnapshot_003Ed__ = this;
			}
			else
			{
				_003CFmtSnapshot_003Ed__ = new _003CFmtSnapshot_003Ed__116(0);
			}
			_003CFmtSnapshot_003Ed__.s = _003C_003E3__s;
			return _003CFmtSnapshot_003Ed__;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<string>)this).GetEnumerator();
		}
	}

	private readonly ComboBox _cmbProfile = new ComboBox();

	private readonly TextBox _profileInfo = new TextBox();

	private Button? _btnEditDesc;

	private CheckBox? _chkDryRun;

	private TextBox? _txtHosts;

	private CheckBox? _chkSsl;

	private Label? _lblCred;

	private CredentialStore.Protected? _remoteCred;

	private RunResult? _lastRun;

	private List<Winget.Package> _lastWinget = new List<Winget.Package>();

	private string? _servicesBackup;

	private static string AppTitle => AppPaths.ProductName;

	private const string PoweredBy = "iSINAPSi · powered by Manuele overnext";

	private const string Roles = "Autore, titolare dei diritti e licenziante: iSINAPSi\nIdeatore: overnext";

	private const string CopyrightLine = "© 2026 iSINAPSi - ideato da overnext";

	private const int ContentWidth = 480;

	private const int ToolWidth = 410;

	private readonly ProcessRunner _runner = new ProcessRunner();

	private readonly List<Control> _lockable = new List<Control>();

	private readonly RichTextBox _log = new RichTextBox();

	private readonly Label _status = new Label();

	private readonly NeonProgress _progress = new NeonProgress();

	private readonly Label _opStep = new Label();

	private readonly Label _opTime = new Label();

	private readonly Label _opPct = new Label();

	private int _stepTotal = 1;

	private int _stepIndex;

	private int _lastShownPct;

	private readonly Timer _clock = new Timer
	{
		Interval = 1000
	};

	private readonly Stopwatch _opWatch = new Stopwatch();

	private ProgressPanel _opPanel;

	private readonly List<(string Text, string Level)> _opLines = new List<(string, string)>();

	private ExportData? _lastOp;

	private readonly List<(string File, string What)> _pendingNotices = new List<(string, string)>();

	private readonly DiskBar _diskBar = new DiskBar();

	private string _opName = "";

	private bool _opFailed;

	private bool _opCancelled;

	private bool _cancellable;

	private bool _softStopOnly;

	private int _diskTick;

	private readonly Button _btnStop = Theme.Button("Interrompi", 88, 30);

	private readonly Panel _content = new Panel();

	private readonly List<(Button nav, Control page)> _pages = new List<(Button, Control)>();

	private CancellationTokenSource? _cts;

	private bool _restorePointThisSession;

	private bool _busy;

	private int _lastPct = -1;

	private bool _lastBlank;

	private bool _suppressFileLog;

	private static readonly Regex PctRegex = new Regex("(\\d{1,3})(?:[.,]\\d+)?\\s?%", RegexOptions.Compiled);

	internal const int NavButtonWidth = 232;

	internal const int NavPanelWidth = 254;

	internal static readonly Font NavFont = new Font("Segoe UI Semibold", 10.5f);

	internal static readonly Font NavFontActive = new Font("Segoe UI", 10.5f, (FontStyle)1);

	private CheckBox _unQuiet;

	private CheckBox _unAllProfiles;

	private CheckBox _unRestorePoint;

	internal static readonly (UninstallMode mode, string text, string tip)[] UninstallMenuItems = new(UninstallMode, string, string)[3]
	{
		(UninstallMode.Normale, "Disinstalla", "Disinstallatore ufficiale; se manca o non riesce viene proposta la rimozione forzata. Poi residui da confermare"),
		(UninstallMode.Forzata, "Disinstallazione forzata", "Senza disinstallatore ufficiale: ricerca di file, chiavi, servizi, attività, avvio, firewall del programma; stesse conferme, backup e quarantena"),
		(UninstallMode.SoloResidui, "Solo ricerca residui", "Nessun disinstallatore: cerca i residui di un programma già disinstallato; nulla viene eliminato senza selezione e conferma")
	};

	private TextBox? _drvDir;

	private CheckBox? _drvZip;

	private Label? _drvSpace;

	private Label? _drvPct;

	private Label? _drvClock;

	private NeonProgress? _drvBar;

	private ProgressPanel? _drvProg;

	private Button? _drvOpen;

	private string _drvLast = "";

	private ScanProgress? _drvProgress;

	private readonly Stopwatch _drvSw = new Stopwatch();

	private Timer? _drvTimer;

	private int _drvUnits;

	private CheckBox _chkPrefetch;

	private CheckBox _chkDismTemp;

	private CheckBox _chkDismWU;

	private readonly List<(BrowserCleaner.Browser b, CheckBox box)> _browserBoxes = new List<(BrowserCleaner.Browser, CheckBox)>();

	private CheckBox _bcHistory;

	private CheckBox _bcCache;

	private CheckBox _bcCookies;

	private const string WinfrStoreId = "9N26S50LN705";

	private const int WinfrMinBuild = 19041;

	private readonly ComboBox _cmbRecSrc = new ComboBox();

	private readonly ComboBox _cmbRecDst = new ComboBox();

	private readonly ComboBox _cmbRecMode = new ComboBox();

	private TextBox _txtRecFilter;

	private const uint SHOP_FILEPATH = 2u;

	private Settings? _settings;

	private TextBox? _txtCliente;

	private TextBox? _txtTecnico;

	private TextBox? _txtAzienda;

	private CheckBox? _chkOscura;

	private Inventory? _lastInventory;

	private List<SecurityAudit.Item>? _lastAudit;

	private List<(string text, int level)>? _lastSmart;

	private CheckBox? _chkRicorda;

	private readonly AdapterGrid _adapterGrid = new AdapterGrid();

	private Button _btnReenable;

	private Button _btnDisable;

	private readonly RadioButton _rbDhcp = new RadioButton();

	private readonly RadioButton _rbStatic = new RadioButton();

	private TextBox _txtIp;

	private TextBox _txtMask;

	private TextBox _txtGw;

	private TextBox _txtDns1;

	private TextBox _txtDns2;

	private TextBox _txtHost;

	private TextBox _txtPort;

	private readonly ComboBox _cmbScan = new ComboBox();

	private TextBox _txtScanRange;

	private Label _lblScanNote;

	private List<ScanAdapter> _scanAdapters = new List<ScanAdapter>();

	private Settings Cfg => _settings ?? (_settings = Settings.Load());

	private string ClientName
	{
		get
		{
			TextBox? txtCliente = _txtCliente;
			return Settings.Clean(((txtCliente != null) ? ((Control)txtCliente).Text : null) ?? Cfg.Cliente, 120);
		}
	}

	private NetAdapters.Info? SelectedAdapter => _adapterGrid.Selected;

	private void SpaceLog(string text, Color? color)
	{
		LogLine(text, color);
	}

	private Control BuildAnalisiSpazioPage()
	{
		FlowLayoutPanel val = NewPage();
		Section(val, "ANALISI SPAZIO");
		Tool(val, "Analizza spazio...", "Dischi locali, unità di rete mappate, percorsi UNC o cartelle: albero per dimensione e treemap per tipo di file", OnSpaceAnalysis);
		Tool(val, "Trova duplicati...", "Scegli una cartella: dimensione, hash parziale e SHA-256 completo; selezione automatica, mai tutte le copie", OnDuplicates);
		Note(val, "Sola lettura finché non scegli un'azione. Giunzioni e collegamenti simbolici non vengono seguiti; le cartelle senza accesso sono segnalate e non conteggiate. Azioni sulla selezione: copia, sposta (conflitti gestiti), Cestino o eliminazione definitiva con doppia conferma, CSV. Le cartelle di sistema e i programmi installati sono protetti.");
		Section(val, "PULIZIA MIRATA");
		Tool(val, "Cartella Download...", "Anteprima, filtro per età, nessun file preselezionato, Cestino predefinito", OnDownloads, danger: true);
		Note(val, "Le operazioni sui file vengono riportate nel report per il cliente (Audit e report).");
		return (Control)(object)val;
	}

	private Task OnSpaceAnalysis()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		LogHeader("Analisi spazio");
		SpaceAnalysisForm spaceAnalysisForm = new SpaceAnalysisForm(SpaceLog)
		{
			Logo = LoadLogo(),
			PcName = (Cfg.OscuraNomePC ? null : Environment.MachineName)
		};
		try
		{
			((Form)spaceAnalysisForm).ShowDialog((IWin32Window)(object)this);
		}
		finally
		{
			((IDisposable)(object)spaceAnalysisForm)?.Dispose();
		}
		return Task.CompletedTask;
	}

	private Task OnDownloads()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		LogHeader("Cartella Download");
		DownloadsForm downloadsForm = new DownloadsForm(SpaceLog);
		try
		{
			((Form)downloadsForm).ShowDialog((IWin32Window)(object)this);
		}
		finally
		{
			((IDisposable)(object)downloadsForm)?.Dispose();
		}
		return Task.CompletedTask;
	}

	private async Task OnDuplicates()
	{
		LogHeader("Duplicati");
		FolderBrowserDialog val = new FolderBrowserDialog
		{
			Description = "Cartella in cui cercare i duplicati",
			ShowNewFolderButton = false
		};
		string folder;
		try
		{
			if ((int)((CommonDialog)val).ShowDialog((IWin32Window)(object)this) != 1)
			{
				return;
			}
			folder = val.SelectedPath;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		BeginStep("Elenco dei file di " + folder + "...");
		AllowCancel();
		CancellationToken token = _cts.Token;
		SpaceStats st = null;
		SpaceNode spaceNode = await Task.Run(() => SpaceScanner.Scan(folder, new SpaceOptions(), token, delegate(string p, long n, long b)
		{
			SetProgress(-1, $"{n:N0} file · {p}");
		}, out st));
		LogLine($"{spaceNode.Files:N0} file ({SpaceScanner.Human(spaceNode.Size)}) in {folder}" + ((st.Denied > 0) ? $", {st.Denied} cartelle senza accesso" : ""), Theme.TextDim);
		DuplicatesForm duplicatesForm = new DuplicatesForm(SpaceLog, spaceNode);
		try
		{
			((Form)duplicatesForm).ShowDialog((IWin32Window)(object)this);
		}
		finally
		{
			((IDisposable)(object)duplicatesForm)?.Dispose();
		}
	}

	private Control BuildAutomazionePage()
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected O, but got Unknown
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Expected O, but got Unknown
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Expected O, but got Unknown
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Expected O, but got Unknown
		FlowLayoutPanel val = NewPage();
		Section(val, "PROFILI E RICETTE");
		_cmbProfile.DropDownStyle = (ComboBoxStyle)2;
		((Control)_cmbProfile).Width = 410;
		((Control)_cmbProfile).BackColor = Theme.BgInput;
		((Control)_cmbProfile).ForeColor = Theme.Text;
		_cmbProfile.FlatStyle = (FlatStyle)0;
		_lockable.Add((Control)(object)_cmbProfile);
		((Control)val).Controls.Add((Control)(object)_cmbProfile);
		((TextBoxBase)_profileInfo).Multiline = true;
		((TextBoxBase)_profileInfo).ReadOnly = true;
		_profileInfo.ScrollBars = (ScrollBars)2;
		((Control)_profileInfo).TabStop = false;
		((Control)_profileInfo).Size = new Size(410, 178);
		((Control)_profileInfo).Margin = new Padding(0, 4, 0, 4);
		((Control)_profileInfo).BackColor = Color.Black;
		((Control)_profileInfo).ForeColor = AutomationGuideForm.MatrixGreen;
		((Control)_profileInfo).Font = new Font("Consolas", 9f);
		((TextBoxBase)_profileInfo).BorderStyle = (BorderStyle)1;
		((Control)val).Controls.Add((Control)(object)_profileInfo);
		_cmbProfile.SelectedIndexChanged += delegate
		{
			ShowProfileInfo();
		};
		FillProfiles(null);
		_chkDryRun = Check(val, "Prova a vuoto (mostra cosa farebbe, nessuna modifica)");
		_chkDryRun.Checked = true;
		Tool(val, "Esegui il profilo selezionato", "Passi in ordine con condizioni; punto di ripristino prima della prima modifica; report HTML, risultato JSON e registro interventi", OnRunProfile);
		ButtonRow(val, ("Apri profilo...", "Carica un profilo .json (formato isinapsi-pcxx1-profilo/1)", OnLoadProfileFile, false), ("Esporta ricetta...", "Salva la ricetta selezionata in un file .json da personalizzare", OnExportRecipe, false), ("Cartella profili", "I file .json in questa cartella compaiono nell'elenco", delegate
		{
			Directory.CreateDirectory(Profile.ProfilesDir);
			OpenTarget(Profile.ProfilesDir);
			return Task.CompletedTask;
		}, false));
		FlowLayoutPanel val2 = ButtonRow(val, ("? Come creare un'automazione", "Guida passo passo con un esempio: ordine dei passi, prova a vuoto, backup, esportazione e importazione", delegate
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			AutomationGuideForm automationGuideForm = new AutomationGuideForm();
			try
			{
				((Form)automationGuideForm).ShowDialog((IWin32Window)(object)this);
			}
			finally
			{
				((IDisposable)(object)automationGuideForm)?.Dispose();
			}
			return Task.CompletedTask;
		}, false), ("Modifica descrizione...", "Descrizione facoltativa delle ricette dell'utente (vuota = automatica dai passi)", OnEditRecipeDescription, false));
		_btnEditDesc = ((IEnumerable)((Control)val2).Controls).OfType<Button>().LastOrDefault();
		Tool(val, "Catalogo delle azioni e riga di comando", "Elenca azioni, parametri, condizioni, opzioni della riga di comando e codici di uscita", OnShowCatalog);
		Note(val, "Le ricette «PC nuovo cliente» e «Controllo pre-migrazione» sono in sola lettura. I passi che modificano il sistema chiedono conferma; da riga di comando serve --si.");
		Section(val, "REMOTING (BETA)");
		Label val3 = new Label
		{
			Text = "BETA · opzionale · solo su PC che sei autorizzato ad amministrare",
			AutoSize = true,
			ForeColor = Theme.Gold,
			Font = new Font("Segoe UI Semibold", 8.75f),
			Margin = new Padding(4, 0, 0, 4)
		};
		((Control)val).Controls.Add((Control)(object)val3);
		Note(val, "PC remoti (nomi o IP, separati da virgola o a capo):");
		_txtHosts = Theme.Input(410);
		((TextBoxBase)_txtHosts).Multiline = true;
		((Control)_txtHosts).Height = 54;
		_txtHosts.ScrollBars = (ScrollBars)2;
		((Control)_txtHosts).Margin = new Padding(0, 2, 0, 4);
		_lockable.Add((Control)(object)_txtHosts);
		((Control)val).Controls.Add((Control)(object)_txtHosts);
		_chkSsl = Check(val, "WinRM su HTTPS (porta 5986)");
		_lblCred = new Label
		{
			Text = "Credenziali: utente corrente di Windows",
			AutoSize = true,
			ForeColor = Theme.TextDim,
			Margin = new Padding(4, 2, 0, 4)
		};
		((Control)val).Controls.Add((Control)(object)_lblCred);
		ButtonRow(val, ("Credenziali...", "Altre credenziali: in memoria protette con DPAPI o salvate in Gestione credenziali di Windows", OnRemoteCredentials, false), ("Prova connessione", "Test-WSMan e sessione PowerShell: sistema, privilegi, .NET 4.8 (sola lettura)", OnRemoteTest, false), ("Esegui profilo", "Copia l'exe e il profilo sui PC remoti, lo esegue e raccoglie risultati e report", OnRemoteRun, true));
		Note(val, "Richiede PowerShell Remoting attivo sui PC remoti (attivo di norma su Windows Server; sui client: Enable-PSRemoting o criterio di gruppo). L'app non modifica WinRM, TrustedHosts o firewall. Risultati in Report\\Remoto\\<data>\\<PC>.");
		return (Control)(object)val;
	}

	private Control BuildAuditReportPage()
	{
		FlowLayoutPanel val = NewPage();
		BuildReportSections(val);
		return (Control)(object)val;
	}

	private void FillProfiles(string? select)
	{
		string select2 = select;
		_cmbProfile.Items.Clear();
		string[] recipes = Profile.Recipes;
		foreach (string text in recipes)
		{
			string text2;
			try
			{
				text2 = Profile.Parse(Profile.RecipeText(text), text, out List<string> _).Nome;
			}
			catch
			{
				text2 = text;
			}
			_cmbProfile.Items.Add((object)new ProfileItem
			{
				Key = "ricetta:" + text,
				Label = "Ricetta: " + text2
			});
		}
		try
		{
			if (Directory.Exists(Profile.ProfilesDir))
			{
				foreach (string item in from x in Directory.GetFiles(Profile.ProfilesDir, "*.json")
					orderby x
					select x)
				{
					_cmbProfile.Items.Add((object)new ProfileItem
					{
						Key = item,
						Label = "File: " + Path.GetFileName(item)
					});
				}
			}
		}
		catch
		{
		}
		if (select2 != null && !((IEnumerable)_cmbProfile.Items).Cast<ProfileItem>().Any((ProfileItem i) => i.Key == select2))
		{
			_cmbProfile.Items.Add((object)new ProfileItem
			{
				Key = select2,
				Label = "File: " + Path.GetFileName(select2)
			});
		}
		int val = ((select2 != null) ? ((IEnumerable)_cmbProfile.Items).Cast<ProfileItem>().ToList().FindIndex((ProfileItem i) => i.Key == select2) : 0);
		((ListControl)_cmbProfile).SelectedIndex = Math.Max(0, val);
	}

	private void ShowProfileInfo()
	{
		if (!(_cmbProfile.SelectedItem is ProfileItem profileItem))
		{
			((Control)_profileInfo).Text = "";
			return;
		}
		try
		{
			List<string> warnings;
			Profile prof = Profile.Load(profileItem.Key, out warnings);
			((Control)_profileInfo).Text = ProfileInfoText(prof).Replace("\n", "\r\n");
			if (_btnEditDesc != null)
			{
				((Control)_btnEditDesc).Enabled = !profileItem.Key.StartsWith("ricetta:");
			}
		}
		catch (ProfileException ex)
		{
			((Control)_profileInfo).Text = "Profilo non valido: " + ex.Message;
		}
	}

	internal static string ProfileInfoText(Profile prof)
	{
		return "> " + prof.Nome + "\nRISCHIO: " + Profile.RiskLabel(prof.Risk) + "\n\n" + prof.DisplayDescription + (prof.HasOwnDescription ? "" : "  (descrizione automatica)") + "\n\nPASSI ESEGUITI:\n" + string.Join("\n", prof.StepLines());
	}

	private Task OnEditRecipeDescription()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Invalid comparison between Unknown and I4
		if (!(_cmbProfile.SelectedItem is ProfileItem profileItem))
		{
			return Task.CompletedTask;
		}
		if (profileItem.Key.StartsWith("ricetta:"))
		{
			MessageBox.Show((IWin32Window)(object)this, "Le ricette predefinite hanno una descrizione fissa.\n\nUsa «Esporta ricetta...» per crearne una copia modificabile nella Cartella profili.", "iSINAPSi PCXX1 Pro");
			return Task.CompletedTask;
		}
		try
		{
			List<string> warnings;
			Profile profile = Profile.Load(profileItem.Key, out warnings);
			RecipeDescriptionForm recipeDescriptionForm = new RecipeDescriptionForm(profile.Nome, profile.Descrizione, profile.AutoDescription());
			try
			{
				if ((int)((Form)recipeDescriptionForm).ShowDialog((IWin32Window)(object)this) != 1)
				{
					return Task.CompletedTask;
				}
				string text = Profile.WithDescription(File.ReadAllText(profileItem.Key, Encoding.UTF8), ((Control)recipeDescriptionForm.Description).Text);
				Profile.Parse(text, profileItem.Key, out warnings);
				File.WriteAllText(profileItem.Key, text, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
				LogLine("Descrizione della ricetta aggiornata: " + Path.GetFileName(profileItem.Key), Theme.Ok);
			}
			finally
			{
				((IDisposable)(object)recipeDescriptionForm)?.Dispose();
			}
			ShowProfileInfo();
		}
		catch (Exception ex)
		{
			_opFailed = true;
			LogLine("Impossibile aggiornare la descrizione: " + ex.Message, Theme.Err);
		}
		return Task.CompletedTask;
	}

	private Profile? LoadSelectedProfile()
	{
		if (!(_cmbProfile.SelectedItem is ProfileItem profileItem))
		{
			return null;
		}
		try
		{
			List<string> warnings;
			Profile result = Profile.Load(profileItem.Key, out warnings);
			foreach (string item in warnings)
			{
				LogLine("Avviso profilo: " + item, Theme.Warn);
			}
			return result;
		}
		catch (ProfileException ex)
		{
			_opFailed = true;
			LogLine("Profilo non valido: " + ex.Message, Theme.Err);
			return null;
		}
	}

	private RunContext NewContext(bool dryRun, bool confirmed)
	{
		return new RunContext
		{
			Runner = _runner,
			Token = _cts.Token,
			DryRun = dryRun,
			Confirmed = confirmed,
			Client = ClientName,
			Technician = Cfg.Tecnico,
			ReportDir = AppPaths.ReportDir,
			Log = delegate(string s, LogKind k)
			{
				string text = ((k == LogKind.Header) ? ("--- " + s) : s);
				LogLine(text, k switch
				{
					LogKind.Ok => Theme.Ok, 
					LogKind.Warn => Theme.Warn, 
					LogKind.Err => Theme.Err, 
					LogKind.Header => Theme.Accent, 
					LogKind.Cmd => Theme.Cmd, 
					LogKind.Dim => Theme.TextDim, 
					_ => Theme.Text, 
				});
			},
			Raw = OnProcessLine,
			BeginStep = delegate(string s)
			{
				BeginStep(s);
			},
			ConfirmStep = delegate(string msg)
			{
				string msg2 = msg;
				return (bool)((Control)this).Invoke((Delegate)(Func<bool>)(() => Confirm("Conferma del passo:\n\n" + msg2)));
			},
			RestorePoint = async (string d) => await EnsureRestorePoint(d)
		};
	}

	private async Task OnRunProfile()
	{
		Profile prof = LoadSelectedProfile();
		if (prof == null)
		{
			return;
		}
		bool dry = _chkDryRun.Checked;
		List<Profile.Step> list = prof.Passi.Where((Profile.Step s) => Actions.Get(s.Azione).Modifies).ToList();
		bool flag = false;
		if (!dry && list.Count > 0)
		{
			string text = string.Join("\n", list.Select((Profile.Step s) => "- " + s.Nome));
			flag = Confirm("Eseguire il profilo «" + prof.Nome + "»?\n\nPassi che MODIFICANO il sistema:\n" + text + "\n\nPrima della prima modifica viene creato un punto di ripristino. Continuare?");
			if (!flag)
			{
				return;
			}
		}
		SaveClientFields();
		LogHeader("Profilo: " + prof.Nome + (dry ? " (prova a vuoto)" : ""));
		AllowCancel();
		Steps(prof.Passi.Count + 1);
		RunContext ctx = NewContext(dry, flag);
		RunResult runResult = (_lastRun = await Engine.RunAsync(prof, ctx));
		if (runResult.Inventario != null)
		{
			_lastInventory = runResult.Inventario;
		}
		if (runResult.Audit != null)
		{
			_lastAudit = runResult.Audit;
		}
		if (runResult.Smart.Count > 0)
		{
			_lastSmart = runResult.Smart.ToList();
		}
		if (runResult.Esito == "errore")
		{
			_opFailed = true;
		}
		BeginStep("Report e registro interventi...");
		Output.Write(prof, runResult, Cfg, AppPaths.ReportDir, null, Cfg.OscuraNomePC, ctx.Log);
		if (runResult.ReportHtml.Length > 0 && !dry)
		{
			NotifyExport(runResult.ReportHtml, "Report dell'automazione salvato");
		}
	}

	private Task OnLoadProfileFile()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		OpenFileDialog val = new OpenFileDialog
		{
			Filter = "Profili PCXX1 (*.json)|*.json",
			InitialDirectory = (Directory.Exists(Profile.ProfilesDir) ? Profile.ProfilesDir : AppPaths.DataDir)
		};
		try
		{
			if ((int)((CommonDialog)val).ShowDialog((IWin32Window)(object)this) != 1)
			{
				return Task.CompletedTask;
			}
			LogHeader("Controllo del profilo " + Path.GetFileName(((FileDialog)val).FileName));
			try
			{
				List<string> warnings;
				Profile profile = Profile.Load(((FileDialog)val).FileName, out warnings);
				foreach (string item in warnings)
				{
					LogLine("Avviso: " + item, Theme.Warn);
				}
				LogLine($"Profilo valido: «{profile.Nome}», {profile.Passi.Count} passi" + (profile.Modifies ? ", alcuni modificano il sistema." : ", tutti in sola lettura."), Theme.Ok);
				FillProfiles(((FileDialog)val).FileName);
			}
			catch (ProfileException ex)
			{
				_opFailed = true;
				LogLine("Profilo non valido: " + ex.Message, Theme.Err);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return Task.CompletedTask;
	}

	private Task OnExportRecipe()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Invalid comparison between Unknown and I4
		if (!(_cmbProfile.SelectedItem is ProfileItem profileItem) || !profileItem.Key.StartsWith("ricetta:"))
		{
			LogLine("Selezionare una ricetta da esportare.", Theme.Warn);
			return Task.CompletedTask;
		}
		string text = profileItem.Key.Substring(8);
		Directory.CreateDirectory(Profile.ProfilesDir);
		SaveFileDialog val = new SaveFileDialog
		{
			Filter = "Profili PCXX1 (*.json)|*.json",
			FileName = text + ".json",
			InitialDirectory = Profile.ProfilesDir
		};
		try
		{
			if ((int)((CommonDialog)val).ShowDialog((IWin32Window)(object)this) != 1)
			{
				return Task.CompletedTask;
			}
			File.WriteAllText(((FileDialog)val).FileName, Profile.RecipeText(text), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			LogLine("Ricetta esportata: " + ((FileDialog)val).FileName + " (modificala e ricaricala con «Apri profilo...»)", Theme.Ok);
			FillProfiles(((FileDialog)val).FileName);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return Task.CompletedTask;
	}

	private Task OnShowCatalog()
	{
		LogHeader("Catalogo delle azioni dei profili");
		foreach (IGrouping<string, ActionDef> item in from a in Actions.All
			group a by a.Category)
		{
			LogLine(item.Key, Theme.Accent);
			foreach (ActionDef item2 in item)
			{
				LogLine(string.Format("  {0,-28} {1} {2}", item2.Id, item2.Modifies ? "MODIFICA " : "lettura  ", item2.Description) + ((item2.ParamHelp.Length > 0) ? ("  [" + item2.ParamHelp + "]") : ""), item2.Modifies ? Theme.Warn : Theme.Text);
			}
		}
		LogLine("Condizioni (\"se\"): " + string.Join(", ", Profile.ConditionKeys), Theme.TextDim);
		LogLine("");
		foreach (string item3 in Cli.HelpLines())
		{
			LogLine(item3, Theme.TextDim);
		}
		return Task.CompletedTask;
	}

	private async Task OnAuditFixes()
	{
		if (_lastAudit == null)
		{
			LogHeader("Audit di sicurezza (sola lettura)");
			List<SecurityAudit.Item> item = (await SecurityAudit.RunAsync(_runner, OnProcessLine)).Item1;
			if (item.Count == 0)
			{
				_opFailed = true;
				LogLine("Audit non riuscito.", Theme.Err);
				return;
			}
			_lastAudit = item;
			LogAudit(item);
		}
		List<string> fixes = (from i in _lastAudit
			where i.Fix.Length > 0
			select i.Fix).Distinct().ToList();
		if (fixes.Count == 0)
		{
			LogLine("Nessuna correzione automatica proposta dall'ultimo audit (le altre segnalazioni vanno verificate a mano).", Theme.Ok);
			return;
		}
		Form val = new Form
		{
			Text = "Correzioni proposte - iSINAPSi PCXX1 Pro",
			ClientSize = new Size(560, 330),
			FormBorderStyle = (FormBorderStyle)3,
			MaximizeBox = false,
			MinimizeBox = false,
			StartPosition = (FormStartPosition)4,
			BackColor = Theme.BgApp,
			ForeColor = Theme.Text,
			Font = ((Control)this).Font
		};
		List<string> chosen;
		try
		{
			CheckedListBox val2 = new CheckedListBox
			{
				Dock = (DockStyle)1,
				Height = 200,
				BackColor = Theme.BgInput,
				ForeColor = Theme.Text,
				BorderStyle = (BorderStyle)1,
				CheckOnClick = true
			};
			foreach (string item3 in fixes)
			{
				val2.Items.Add((object)(SecurityAudit.Fixes[item3].title + "  —  " + SecurityAudit.Fixes[item3].command + (SecurityAudit.Fixes[item3].reboot ? "  (riavvio)" : "")), false);
			}
			Label val3 = new Label
			{
				Dock = (DockStyle)1,
				Height = 60,
				ForeColor = Theme.TextDim,
				Padding = new Padding(4, 8, 4, 0),
				Text = "Scegli le correzioni da applicare. Nulla è selezionato in partenza. Prima viene creato un punto di ripristino; ogni correzione è registrata nel log."
			};
			Button val4 = Theme.Button("Applica le selezionate", 190, 32);
			val4.DialogResult = (DialogResult)1;
			((Control)val4).Location = new Point(240, 286);
			Button val5 = Theme.Button("Annulla", 100, 32);
			val5.DialogResult = (DialogResult)2;
			((Control)val5).Location = new Point(440, 286);
			((Control)val).Controls.Add((Control)(object)val4);
			((Control)val).Controls.Add((Control)(object)val5);
			((Control)val).Controls.Add((Control)(object)val3);
			((Control)val).Controls.Add((Control)(object)val2);
			val.AcceptButton = (IButtonControl)(object)val4;
			val.CancelButton = (IButtonControl)(object)val5;
			if ((int)val.ShowDialog((IWin32Window)(object)this) != 1)
			{
				return;
			}
			chosen = (from int i in (IEnumerable)val2.CheckedIndices
				select fixes[i]).ToList();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (chosen.Count == 0 || !Confirm("Applicare queste correzioni?\n\n" + string.Join("\n", chosen.Select((string c) => "- " + SecurityAudit.Fixes[c].title))))
		{
			return;
		}
		LogHeader("Correzioni dell'audit");
		Steps(chosen.Count + 2);
		if (!(await EnsureRestorePoint("Prima delle correzioni di sicurezza (iSINAPSi PCXX1)")))
		{
			return;
		}
		bool reboot = false;
		foreach (string c2 in chosen)
		{
			LogLine("> CorreggiAudit.ps1 -Correzione " + c2 + "   (" + SecurityAudit.Fixes[c2].command + ")", Theme.Cmd);
			int num = await RunScript("CorreggiAudit.ps1", "-Correzione " + c2, SecurityAudit.Fixes[c2].title + "...");
			switch (num)
			{
			case 3010:
				reboot = true;
				break;
			default:
				_opFailed = true;
				LogLine($"{c2}: non riuscita (codice {num}).", Theme.Err);
				break;
			case 0:
				break;
			}
		}
		if (reboot)
		{
			LogLine("Alcune correzioni richiedono un RIAVVIO del PC.", Theme.Warn);
		}
		BeginStep("Nuovo audit...");
		List<SecurityAudit.Item> item2 = (await SecurityAudit.RunAsync(_runner, OnProcessLine)).Item1;
		if (item2.Count > 0)
		{
			_lastAudit = item2;
			LogAudit(item2);
		}
	}

	private void BuildUpdateSections(FlowLayoutPanel p)
	{
		Section(p, "AGGIORNAMENTI DISPONIBILI (SOLA LETTURA)");
		Tool(p, "Elenca gli aggiornamenti di Windows disponibili", "Windows Update Agent API: aggiornamenti non installati. Non scarica e non installa nulla", OnWuList);
		Section(p, "PROGRAMMI - WINGET");
		ButtonRow(p, ("Elenca aggiornamenti", "winget upgrade: programmi con una versione più recente (sola lettura)", OnWingetList, false), ("Aggiorna...", "Scegli i programmi da aggiornare con winget (conferma)", OnWingetUpgrade, true));
		Note(p, "winget (Programma di installazione app di Microsoft) va già presente sul PC: l'app non lo installa. I pacchetti sono software di terzi con le rispettive licenze.");
	}

	private async Task OnWuList()
	{
		LogHeader("Aggiornamenti di Windows disponibili (sola lettura)");
		AllowCancel();
		BeginStep("Ricerca degli aggiornamenti...");
		int i = 0;
		int num = await _runner.RunScriptAsync("ElencoWU.ps1", "", delegate(string l)
		{
			if (!l.StartsWith("WU|", StringComparison.Ordinal))
			{
				OnProcessLine(l);
			}
			else
			{
				string[] array = l.Split(new char[1] { '|' });
				i++;
				LogLine("* " + array[1] + ((array.Length > 4) ? ("   [" + array[3] + ", " + array[4] + " MB]") : ""));
			}
		});
		LogLine((i == 0 && num == 0) ? "Nessun aggiornamento disponibile." : $"{i} aggiornamenti disponibili: si installano da Impostazioni › Windows Update.", (num == 0) ? Theme.Ok : Theme.Warn);
		if (num != 0)
		{
			LogExit(num);
		}
	}

	private async Task OnWingetList()
	{
		LogHeader("Programmi da aggiornare (winget)");
		if (!Winget.IsAvailable)
		{
			LogLine("winget non è presente su questo PC (Programma di installazione app, dal Microsoft Store).", Theme.Warn);
			return;
		}
		AllowCancel();
		BeginStep("winget upgrade...");
		List<Winget.Package> list = (_lastWinget = (await Winget.ListUpgradesAsync(_runner, OnProcessLine)).Item2);
		LogLine((list.Count == 0) ? "Nessun aggiornamento riconosciuto nell'elenco di winget." : $"{list.Count} programmi aggiornabili. Usa «Aggiorna...» per sceglierli.", Theme.Ok);
	}

	private async Task OnWingetUpgrade()
	{
		if (!Winget.IsAvailable)
		{
			LogLine("winget non è presente su questo PC.", Theme.Warn);
			return;
		}
		if (_lastWinget.Count == 0)
		{
			await OnWingetList();
			if (_lastWinget.Count == 0)
			{
				return;
			}
		}
		Form val = new Form
		{
			Text = "Aggiorna con winget - iSINAPSi PCXX1 Pro",
			ClientSize = new Size(620, 380),
			FormBorderStyle = (FormBorderStyle)3,
			MaximizeBox = false,
			MinimizeBox = false,
			StartPosition = (FormStartPosition)4,
			BackColor = Theme.BgApp,
			ForeColor = Theme.Text,
			Font = ((Control)this).Font
		};
		List<string> ids;
		try
		{
			CheckedListBox val2 = new CheckedListBox
			{
				Dock = (DockStyle)1,
				Height = 290,
				BackColor = Theme.BgInput,
				ForeColor = Theme.Text,
				BorderStyle = (BorderStyle)1,
				CheckOnClick = true
			};
			foreach (Winget.Package item in _lastWinget)
			{
				val2.Items.Add((object)item.ToString(), false);
			}
			Button val3 = Theme.Button("Aggiorna i selezionati", 190, 32);
			val3.DialogResult = (DialogResult)1;
			((Control)val3).Location = new Point(300, 336);
			Button val4 = Theme.Button("Annulla", 100, 32);
			val4.DialogResult = (DialogResult)2;
			((Control)val4).Location = new Point(500, 336);
			((Control)val).Controls.Add((Control)(object)val3);
			((Control)val).Controls.Add((Control)(object)val4);
			((Control)val).Controls.Add((Control)(object)val2);
			if ((int)val.ShowDialog((IWin32Window)(object)this) != 1)
			{
				return;
			}
			ids = (from int i in (IEnumerable)val2.CheckedIndices
				select _lastWinget[i].Id).ToList();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (ids.Count == 0 || !Confirm(string.Format("Aggiornare {0} programmi con winget?\n\n{1}\n\nI programmi da aggiornare è meglio chiuderli. Alcuni installer possono riavviare servizi o chiedere un riavvio.", ids.Count, string.Join("\n", ids))))
		{
			return;
		}
		LogHeader("Aggiornamento programmi (winget)");
		Steps(ids.Count + 1);
		if (await EnsureRestorePoint("Prima degli aggiornamenti winget (iSINAPSi PCXX1)"))
		{
			int num = await Winget.UpgradeAsync(_runner, ids, all: false, delegate(string l)
			{
				OnProcessLine(l);
			});
			if (num > 0)
			{
				_opFailed = true;
				LogLine($"{num} aggiornamenti non riusciti.", Theme.Warn);
			}
			else
			{
				LogLine("Aggiornamenti completati.", Theme.Ok);
			}
			_lastWinget.Clear();
		}
	}

	private List<string>? RemoteHosts()
	{
		List<string> invalid;
		List<string> list = Remoting.ParseHosts(((Control)_txtHosts).Text, out invalid);
		if (invalid.Count > 0)
		{
			LogLine("Nomi non validi ignorati: " + string.Join(", ", invalid), Theme.Warn);
		}
		if (list.Count == 0)
		{
			LogLine("Indicare almeno un PC remoto (nome o indirizzo IP).", Theme.Warn);
			return null;
		}
		if (list.Count > 50)
		{
			LogLine("Massimo 50 PC per esecuzione nella beta.", Theme.Warn);
			return null;
		}
		return list;
	}

	private Task OnRemoteCredentials()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		CredentialForm credentialForm = new CredentialForm();
		try
		{
			if ((int)((Form)credentialForm).ShowDialog((IWin32Window)(object)this) == 1 && credentialForm.Result != null)
			{
				_remoteCred = credentialForm.Result;
				((Control)_lblCred).Text = "Credenziali: " + _remoteCred;
				LogLine("Credenziali per il remoting impostate per questa sessione: " + _remoteCred?.ToString() + " (password protetta con DPAPI, mai registrata).", Theme.TextDim);
			}
			else if (_remoteCred != null && Confirm("Tornare alle credenziali dell'utente corrente di Windows?"))
			{
				_remoteCred = null;
				((Control)_lblCred).Text = "Credenziali: utente corrente di Windows";
			}
		}
		finally
		{
			((IDisposable)(object)credentialForm)?.Dispose();
		}
		return Task.CompletedTask;
	}

	private async Task OnRemoteTest()
	{
		List<string> list = RemoteHosts();
		if (list == null)
		{
			return;
		}
		LogHeader("Remoting (beta): prova di connessione");
		AllowCancel();
		BeginStep("Test-WSMan e sessione PowerShell...");
		List<Remoting.HostResult> list2 = await Remoting.TestAsync(_runner, list, _chkSsl.Checked, _remoteCred, delegate(string l)
		{
			if (!l.StartsWith("HOST|"))
			{
				OnProcessLine(l);
			}
		});
		foreach (Remoting.HostResult item in list2)
		{
			LogLine(item.Host + ": " + ((item.Status == "ok") ? "OK - " : "NON RAGGIUNGIBILE - ") + item.Message, (item.Status == "ok") ? Theme.Ok : Theme.Err);
		}
		if (list2.Any((Remoting.HostResult h) => h.Status != "ok"))
		{
			LogLine("Suggerimenti: sul PC remoto «Enable-PSRemoting» (amministratore); fuori dominio servono HTTPS o TrustedHosts sul PC del tecnico, da configurare consapevolmente; firewall: porta 5985/5986.", Theme.TextDim);
		}
	}

	private async Task OnRemoteRun()
	{
		List<string> hosts = RemoteHosts();
		if (hosts == null)
		{
			return;
		}
		Profile profile = LoadSelectedProfile();
		if (profile == null)
		{
			return;
		}
		bool @checked = _chkDryRun.Checked;
		bool flag = false;
		if (!@checked && profile.Modifies)
		{
			flag = Confirm(string.Format("REMOTING (BETA)\n\nEseguire il profilo «{0}» su {1} PC remoti?\n\n{2}\n\nAlcuni passi MODIFICANO il sistema dei PC remoti e verranno eseguiti senza altre conferme. Procedi solo se sei autorizzato ad amministrare questi PC.", profile.Nome, hosts.Count, string.Join(", ", hosts)));
			if (!flag)
			{
				return;
			}
		}
		else if (!Confirm(string.Format("Eseguire il profilo «{0}»{1} su {2} PC remoti?\n\nL'exe viene copiato temporaneamente sui PC remoti e poi rimosso.", profile.Nome, @checked ? " in prova a vuoto" : " (sola lettura)", hosts.Count)))
		{
			return;
		}
		SaveClientFields();
		LogHeader($"Remoting (beta): {profile.Nome} su {hosts.Count} PC");
		BeginStep("Esecuzione remota...");
		List<Remoting.HostResult> res;
		string text;
		(res, text) = await Remoting.RunProfileAsync(_runner, hosts, profile, _chkSsl.Checked, _remoteCred, flag, @checked, ClientName, AppPaths.ReportDir, delegate(string l)
		{
			if (!l.StartsWith("HOST|"))
			{
				OnProcessLine(l);
			}
		});
		foreach (Remoting.HostResult item in res)
		{
			LogLine(string.Format("{0}: {1} - codice {2} ({3}){4}", item.Host, item.Status, item.Code, ExitCodes.Describe(item.Code), (item.Message.Length > 0) ? (" - " + item.Message) : ""), (item.Status == "ok") ? Theme.Ok : Theme.Err);
		}
		List<string> list = hosts.Where((string h) => !res.Any((Remoting.HostResult r) => r.Host.Equals(h, StringComparison.OrdinalIgnoreCase))).ToList();
		if (list.Count > 0)
		{
			LogLine("Senza risposta: " + string.Join(", ", list), Theme.Warn);
		}
		if (res.Any((Remoting.HostResult h) => h.Status != "ok") || list.Count > 0)
		{
			_opFailed = true;
		}
		LogLine("Risultati e report raccolti in: " + text + " (pulsante «Cartella dati» o Esplora risorse)", Theme.Accent);
	}

	private Control BuildAvvioPage()
	{
		FlowLayoutPanel val = NewPage();
		Section(val, "PROGRAMMI ALL'AVVIO");
		Tool(val, "Gestisci i programmi all'avvio...", "Chiavi Run (HKCU, HKLM e WOW6432Node), cartelle Esecuzione automatica e attività pianificate all'accesso: disattiva o riattiva", OnStartupManager);
		Tool(val, "Ripristina un backup dei programmi all'avvio...", "Rimette lo stato salvato prima di una modifica", OnStartupRestore);
		Note(val, "La disattivazione è la stessa di Gestione attività > App di avvio: il programma resta installato e la voce originale non viene cancellata. Prima di ogni modifica lo stato precedente viene salvato in un file di backup. Alcune modifiche valgono dal prossimo accesso.");
		Section(val, "SERVIZI");
		Tool(val, "Gestisci i servizi...", "Elenco, avvio e arresto, tipo di avvio. I servizi essenziali di Windows sono protetti", OnServicesManager);
		Tool(val, "Ripristina un backup dei servizi...", "Rimette il tipo di avvio salvato prima della prima modifica", OnServicesRestore);
		Section(val, "DISCHI");
		Tool(val, "Salute dei dischi (SMART)", "Stato di salute, temperatura, usura, errori e previsione di guasto SMART, quando il disco li fornisce", OnDiskHealth);
		Section(val, "ASSISTENZA");
		Tool(val, "Crea pacchetto diagnostico...", "Uno .zip con sistema, rete, dischi, errori di Windows, avvio, servizi e log dell'app. Nessun file personale: scegli tu dove salvarlo", OnDiagBundle);
		Note(val, "Il pacchetto contiene dati che identificano il PC (nome, numero di serie, IP e MAC): condividilo solo con chi ti assiste. L'app non lo invia da nessuna parte.");
		return (Control)(object)val;
	}

	private async Task OnStartupManager()
	{
		LogHeader("Programmi all'avvio");
		Steps(2);
		BeginStep("Lettura di chiavi Run e cartelle Esecuzione automatica...");
		List<StartupEntry> list = await Task.Run(() => StartupManager.ListRegistryAndFolders());
		BeginStep("Lettura delle attività pianificate all'accesso...");
		await _runner.RunScriptAsync("ElencoAvvioAttivita.ps1", "", delegate(string l)
		{
			StartupEntry startupEntry = StartupManager.ParseTaskLine(l);
			if (startupEntry != null)
			{
				lock (list)
				{
					list.Add(startupEntry);
					return;
				}
			}
			if (l.Trim() != "")
			{
				LogLine(l, Theme.TextDim);
			}
		});
		SetProgress(100, "Elenco pronto");
		LogLine($"Trovati {list.Count} elementi ({list.Count((StartupEntry e) => !e.Enabled)} disattivati).", Theme.TextDim);
		StartupForm startupForm = new StartupForm(list);
		List<(StartupEntry, bool)> changes;
		try
		{
			if ((int)((Form)startupForm).ShowDialog((IWin32Window)(object)this) != 1)
			{
				LogLine("Nessuna modifica.", Theme.TextDim);
				return;
			}
			changes = startupForm.Changes;
		}
		finally
		{
			((IDisposable)(object)startupForm)?.Dispose();
		}
		if (changes.Count == 0)
		{
			LogLine("Nessuna modifica.", Theme.TextDim);
		}
		else
		{
			if (!Confirm($"Applicare {changes.Count} modifiche?\n\n" + string.Join("\n", from c in changes.Take(15)
				select (c.Item2 ? "Riattiva: " : "Disattiva: ") + c.Item1.Name) + ((changes.Count > 15) ? "\n..." : "") + "\n\nLo stato attuale viene salvato prima in un file di backup."))
			{
				return;
			}
			try
			{
				string text = StartupManager.Backup(changes.Select<(StartupEntry, bool), StartupEntry>(((StartupEntry e, bool enable) c) => c.e));
				LogLine("Backup dello stato attuale: " + text, Theme.Ok);
			}
			catch (Exception ex)
			{
				LogLine("Backup non riuscito, nessuna modifica: " + ex.Message, Theme.Err);
				return;
			}
			foreach (var item3 in changes)
			{
				StartupEntry item = item3.Item1;
				bool item2 = item3.Item2;
				string text2 = StartupManager.SetEnabled(item, item2, RunSync);
				if (text2 == null)
				{
					LogLine((item2 ? "Riattivato" : "Disattivato") + ": " + item.Name + " (" + item.Location + ")", Theme.Ok);
				}
				else
				{
					LogLine("Non riuscito su " + item.Name + ": " + text2, Theme.Err);
				}
			}
		}
	}

	private Task OnStartupRestore()
	{
		LogHeader("Ripristino programmi all'avvio");
		string text = PickBackup(StartupManager.BackupFolder, "avvio_*.txt");
		if (text == null)
		{
			return Task.CompletedTask;
		}
		if (!Confirm("Ripristinare lo stato salvato in\n" + text + "?"))
		{
			return Task.CompletedTask;
		}
		foreach (string item in StartupManager.Restore(text, RunSync))
		{
			LogLine(item, item.StartsWith("Ripristinat") ? Theme.Ok : Theme.Warn);
		}
		return Task.CompletedTask;
	}

	private string? PickBackup(string folder, string pattern)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Invalid comparison between Unknown and I4
		if (!Directory.Exists(folder) || Directory.GetFiles(folder, pattern).Length == 0)
		{
			LogLine("Nessun backup in " + folder, Theme.TextDim);
			return null;
		}
		OpenFileDialog val = new OpenFileDialog
		{
			InitialDirectory = folder,
			Filter = "Backup (" + pattern + ")|" + pattern,
			Title = "Scegli il backup da ripristinare"
		};
		try
		{
			return ((int)((CommonDialog)val).ShowDialog((IWin32Window)(object)this) == 1) ? ((FileDialog)val).FileName : null;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private async Task OnServicesManager()
	{
		LogHeader("Servizi");
		BeginStep("Lettura dei servizi...");
		List<ServiceInfo> list = await Task.Run(() => ServiceManager.List());
		SetProgress(100, "Elenco pronto");
		LogLine(string.Format("{0} servizi ({1} in esecuzione, {2} protetti).", list.Count, list.Count((ServiceInfo s) => s.Status == "Running"), list.Count((ServiceInfo s) => s.Critical)), Theme.TextDim);
		ServicesForm servicesForm = new ServicesForm(list, this);
		try
		{
			((Form)servicesForm).ShowDialog((IWin32Window)(object)this);
		}
		finally
		{
			((IDisposable)(object)servicesForm)?.Dispose();
		}
	}

	internal async Task<bool> ServiceAction(ServiceInfo s, string action, List<ServiceInfo> all)
	{
		string action2 = action;
		ServiceInfo s2 = s;
		if (!ServiceManager.IsValidName(s2.Name))
		{
			LogLine("Nome di servizio non valido: " + s2.Name, Theme.Err);
			return false;
		}
		bool flag = action2 == "stop" || action2 == "disabled" || action2 == "demand";
		if (s2.Critical && (flag || action2 == "auto" || action2 == "delayed-auto"))
		{
			MessageBox.Show((IWin32Window)(object)this, "«" + s2.Display + "» (" + s2.Name + ") è un servizio essenziale di Windows: l'app non lo arresta e non ne cambia il tipo di avvio.", "iSINAPSi PCXX1 Pro", (MessageBoxButtons)0, (MessageBoxIcon)64);
			LogLine("Servizio protetto, nessuna modifica: " + s2.Name, Theme.Warn);
			return false;
		}
		string text = ((action2 == "start") ? "Avviare" : ((action2 == "stop") ? "Arrestare" : ("Impostare il tipo di avvio «" + action2 + "» per")));
		string text2 = ((s2.Windows && flag) ? "\n\nÈ un servizio di Windows: arrestarlo o disattivarlo può far smettere di funzionare alcune funzioni. Procedi solo se sai a cosa serve." : "");
		if ((int)MessageBox.Show((IWin32Window)(object)this, text + " il servizio «" + s2.Display + "» (" + s2.Name + ")?" + text2, "iSINAPSi PCXX1 Pro", (MessageBoxButtons)4, (MessageBoxIcon)((text2 != "") ? 48 : 32), (MessageBoxDefaultButton)256) != 6)
		{
			return false;
		}
		if (action2 != "start" && action2 != "stop" && _servicesBackup == null)
		{
			try
			{
				_servicesBackup = ServiceManager.Backup(all);
				LogLine("Backup del tipo di avvio di tutti i servizi: " + _servicesBackup, Theme.Ok);
			}
			catch (Exception ex)
			{
				LogLine("Backup non riuscito, nessuna modifica: " + ex.Message, Theme.Err);
				return false;
			}
		}
		if (action2 == "start" || action2 == "stop")
		{
			LogLine(((action2 == "start") ? "Avvio di " : "Arresto di ") + s2.Name + "...", Theme.Cmd);
			string text3 = await Task.Run(() => (!(action2 == "start")) ? ServiceManager.Stop(s2.Name) : ServiceManager.Start(s2.Name));
			LogLine((text3 == null) ? (s2.Name + ": " + ((action2 == "start") ? "avviato" : "arrestato") + ".") : (s2.Name + ": non riuscito (" + text3 + ")."), (text3 == null) ? Theme.Ok : Theme.Err);
			return text3 == null;
		}
		if (Array.IndexOf(ServiceManager.StartValues, action2) < 0)
		{
			return false;
		}
		int num = RunSync(ProcessRunner.Sys32("sc.exe"), "config \"" + s2.Name + "\" start= " + action2);
		LogLine((num == 0) ? (s2.Name + ": tipo di avvio impostato (" + action2 + ").") : $"{s2.Name}: sc config ha restituito il codice {num}.", (num == 0) ? Theme.Ok : Theme.Err);
		return num == 0;
	}

	private Task OnServicesRestore()
	{
		LogHeader("Ripristino servizi");
		string text = PickBackup(ServiceManager.BackupFolder, "servizi_*.txt");
		if (text == null)
		{
			return Task.CompletedTask;
		}
		Dictionary<string, ServiceInfo> current = ServiceManager.List().ToDictionary<ServiceInfo, string>((ServiceInfo s) => s.Name, StringComparer.OrdinalIgnoreCase);
		List<(string, string)> list = new List<(string, string)>();
		string[] array = File.ReadAllLines(text);
		foreach (string text2 in array)
		{
			if (!text2.StartsWith("#") && !(text2.Trim() == ""))
			{
				string[] array2 = text2.Split(new char[1] { '|' });
				if (array2.Length >= 2 && ServiceManager.IsValidName(array2[0]) && Array.IndexOf(ServiceManager.StartValues, array2[1]) >= 0 && current.TryGetValue(array2[0], out var value) && value.ScStart != "" && value.ScStart != array2[1])
				{
					list.Add((array2[0], array2[1]));
				}
			}
		}
		if (list.Count == 0)
		{
			LogLine("Nessuna differenza rispetto al backup.", Theme.Ok);
			return Task.CompletedTask;
		}
		if (!Confirm($"Ripristinare il tipo di avvio di {list.Count} servizi?\n\n" + string.Join("\n", from t in list.Take(20)
			select t.Item1 + ": " + current[t.Item1].ScStart + " -> " + t.Item2) + ((list.Count > 20) ? "\n..." : "")))
		{
			return Task.CompletedTask;
		}
		foreach (var item3 in list)
		{
			string item = item3.Item1;
			string item2 = item3.Item2;
			int num = RunSync(ProcessRunner.Sys32("sc.exe"), "config \"" + item + "\" start= " + item2);
			LogLine((num == 0) ? (item + ": ripristinato (" + item2 + ").") : $"{item}: codice {num}.", (num == 0) ? Theme.Ok : Theme.Err);
		}
		return Task.CompletedTask;
	}

	private async Task OnDiskHealth()
	{
		LogHeader("Salute dei dischi");
		BeginStep("Lettura dei dati dei dischi...");
		List<string> lines = new List<string>();
		int code = await _runner.RunScriptAsync("SaluteDischi.ps1", "", delegate(string l)
		{
			lock (lines)
			{
				lines.Add(l);
			}
		});
		foreach (string item in lines.Where((string x) => !x.StartsWith("DISCO|") && !x.StartsWith("SMART|") && x.Trim() != ""))
		{
			LogLine(item, Theme.TextDim);
		}
		foreach (var item2 in DiskHealth.Interpret(lines))
		{
			var (text, _) = item2;
			LogLine(text, item2.level switch
			{
				DiskHealth.Level.Ok => Theme.Ok, 
				DiskHealth.Level.Warn => Theme.Warn, 
				DiskHealth.Level.Err => Theme.Err, 
				_ => null, 
			});
		}
		SetProgress(100, "Completato");
		LogExit(code);
	}

	private async Task OnDiagBundle()
	{
		SaveFileDialog val = new SaveFileDialog
		{
			Filter = "Archivio zip (*.zip)|*.zip",
			FileName = $"Diagnostica_{Environment.MachineName}_{DateTime.Now:yyyyMMdd_HHmm}.zip",
			Title = "Dove salvare il pacchetto diagnostico",
			InitialDirectory = AppPaths.ReportDir
		};
		string zip;
		try
		{
			if ((int)((CommonDialog)val).ShowDialog((IWin32Window)(object)this) != 1)
			{
				return;
			}
			zip = ((FileDialog)val).FileName;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		LogHeader("Pacchetto diagnostico");
		Steps(9);
		try
		{
			await DiagBundle.CreateAsync(zip, _runner, delegate(string s)
			{
				BeginOnUi(s);
			});
			GeneratedFiles.Register(zip);
			SetProgress(100, "Completato");
			LogLine("Pacchetto creato: " + zip + " (" + DiskSpace.Fmt(new FileInfo(zip).Length) + ")", Theme.Ok);
			NotifyExport(zip, "Pacchetto diagnostico creato");
			LogLine("Contiene dati che identificano il PC: condividilo solo con chi ti assiste.", Theme.Warn);
		}
		catch (Exception ex)
		{
			LogLine("Pacchetto non creato: " + ex.Message, Theme.Err);
		}
	}

	private void BeginOnUi(string s)
	{
		string s2 = s;
		if (((Control)this).InvokeRequired)
		{
			((Control)this).BeginInvoke((Delegate)(Action)delegate
			{
				BeginStep(s2);
			});
		}
		else
		{
			BeginStep(s2);
		}
	}

	private Task OnManuHelp()
	{
		LogHeader("ManuHelp - pagina di download di RustDesk");
		LogLine("Apertura nel browser: https://github.com/rustdesk/rustdesk/releases/latest", Theme.Cmd);
		ManuHelp.OpenDownloadPage();
		LogLine("RustDesk è software di terze parti: scaricalo solo dalla pagina ufficiale e usalo con il consenso di chi usa il PC.", Theme.TextDim);
		SetProgress(100, "Pagina aperta nel browser");
		return Task.CompletedTask;
	}

	public MainForm()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected O, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected O, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Expected O, but got Unknown
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected O, but got Unknown
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Expected O, but got Unknown
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Expected O, but got Unknown
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Expected O, but got Unknown
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Expected O, but got Unknown
		((Control)this).SuspendLayout();
		((ContainerControl)this).AutoScaleDimensions = new SizeF(96f, 96f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)2;
		((Control)this).Text = AppPaths.ProductName + " Portable";
		((Form)this).ClientSize = new Size(1320, 820);
		((Control)this).MinimumSize = new Size(1200, 700);
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).BackColor = Theme.BgApp;
		((Control)this).ForeColor = Theme.Text;
		((Control)this).Font = new Font("Segoe UI", 9.75f);
		try
		{
			((Form)this).Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
		}
		catch
		{
		}
		BuildLayout();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
		((Form)this).FormClosing += new FormClosingEventHandler(OnClosing);
		((Form)this).Shown += delegate
		{
			LogLine(AppPaths.ProductName + " " + AppPaths.Version + " (Portable) avviato" + (AppPaths.IsLite ? "" : " come amministratore") + " su " + Environment.MachineName + ".", Theme.Accent);
			if (WinPeDetect.IsWinPe())
			{
				LogLine("PRONTO SOCCORSO LIVE: ambiente Windows PE / WinRE rilevato. Le operazioni offline agiscono sul volume Windows scelto, non sul sistema in esecuzione.", Theme.Yellow);
			}
			if (AppPaths.MigrationNote != "")
			{
				LogLine(AppPaths.MigrationNote.Trim(), Theme.TextDim);
				FileLog.Write(AppPaths.MigrationNote.Trim());
			}
			LogLine("Registro su file: " + FileLog.CurrentFile, Theme.TextDim);
			LogLine("Prima di ogni modifica al sistema viene creato automaticamente un punto di ripristino.", Theme.TextDim);
		};
	}

	private void BuildLayout()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected O, but got Unknown
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Expected O, but got Unknown
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Expected O, but got Unknown
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Expected O, but got Unknown
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Expected O, but got Unknown
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Expected O, but got Unknown
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Expected O, but got Unknown
		//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0607: Unknown result type (might be due to invalid IL or missing references)
		//IL_0611: Unknown result type (might be due to invalid IL or missing references)
		//IL_061e: Expected O, but got Unknown
		//IL_061e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0623: Unknown result type (might be due to invalid IL or missing references)
		//IL_062a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0632: Unknown result type (might be due to invalid IL or missing references)
		//IL_063f: Expected O, but got Unknown
		//IL_063f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0644: Unknown result type (might be due to invalid IL or missing references)
		//IL_064f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0656: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_066b: Expected O, but got Unknown
		//IL_066b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0676: Unknown result type (might be due to invalid IL or missing references)
		//IL_0685: Expected O, but got Unknown
		//IL_06d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_071d: Unknown result type (might be due to invalid IL or missing references)
		//IL_074a: Unknown result type (might be due to invalid IL or missing references)
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0756: Unknown result type (might be due to invalid IL or missing references)
		//IL_075d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0764: Unknown result type (might be due to invalid IL or missing references)
		//IL_076b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0778: Expected O, but got Unknown
		//IL_078a: Unknown result type (might be due to invalid IL or missing references)
		//IL_078f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0796: Unknown result type (might be due to invalid IL or missing references)
		//IL_079e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b9: Expected O, but got Unknown
		//IL_0817: Unknown result type (might be due to invalid IL or missing references)
		//IL_081c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0823: Unknown result type (might be due to invalid IL or missing references)
		//IL_0825: Unknown result type (might be due to invalid IL or missing references)
		//IL_082f: Unknown result type (might be due to invalid IL or missing references)
		//IL_083c: Expected O, but got Unknown
		//IL_0890: Unknown result type (might be due to invalid IL or missing references)
		//IL_089a: Expected O, but got Unknown
		//IL_08c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f5: Expected O, but got Unknown
		//IL_0955: Unknown result type (might be due to invalid IL or missing references)
		Panel val = new Panel
		{
			Dock = (DockStyle)1,
			Height = 92,
			Width = ((Form)this).ClientSize.Width,
			BackColor = Theme.BgPanel
		};
		PictureBox val2 = new PictureBox
		{
			Size = new Size(68, 68),
			Location = new Point(18, 12),
			SizeMode = (PictureBoxSizeMode)4,
			BackColor = Color.Transparent
		};
		val2.Image = LoadLogo();
		Label val3 = new Label
		{
			Text = AppPaths.ProductName,
			AutoSize = true,
			Font = new Font("Segoe UI Semibold", 22f),
			ForeColor = Color.White,
			Location = new Point(100, 10),
			BackColor = Color.Transparent
		};
		Label val4 = new Label
		{
			Text = "Il coltellino svizzero per Windows  ·  edizione " + AppPaths.Flavor + " (Portable)",
			AutoSize = true,
			ForeColor = Theme.TextDim,
			Location = new Point(104, 56),
			BackColor = Color.Transparent
		};
		Button val5 = Theme.Button("Informazioni", 120, 32);
		((Control)val5).Anchor = (AnchorStyles)9;
		((Control)val5).Location = new Point(((Form)this).ClientSize.Width - 120 - 18, 30);
		((Control)val5).Click += delegate
		{
			ShowAbout();
		};
		Button val6 = Theme.Button("ManuHelp", 120, 32);
		((Control)val6).Anchor = (AnchorStyles)9;
		((Control)val6).Location = new Point(((Form)this).ClientSize.Width - 240 - 26, 30);
		((Control)val6).BackColor = Theme.IconPurple;
		((Control)val6).ForeColor = Theme.Green;
		((ButtonBase)val6).FlatAppearance.BorderColor = Theme.Green;
		((Control)val6).Font = new Font("Segoe UI Semibold", 9.75f);
		new ToolTip().SetToolTip((Control)(object)val6, "Assistenza remota: apre la pagina ufficiale di download di RustDesk (software di terze parti)");
		((Control)val6).Click += async delegate
		{
			await RunTool("ManuHelp - pagina di RustDesk", OnManuHelp);
		};
		_lockable.Add((Control)(object)val6);
		((Control)_diskBar).Anchor = (AnchorStyles)9;
		((Control)_diskBar).Size = new Size(360, 44);
		Button val7 = Theme.Button("Feedback", 100, 32);
		((Control)val7).Anchor = (AnchorStyles)9;
		((Control)val7).Location = new Point(((Form)this).ClientSize.Width - 266 - 12 - 100, 30);
		new ToolTip().SetToolTip((Control)(object)val7, "Segnala un problema o proponi un'idea: apre il modulo precompilato nel browser o nella posta. Nulla viene inviato automaticamente.");
		((Control)val7).Click += delegate
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			FeedbackForm feedbackForm = new FeedbackForm(null, null, "");
			try
			{
				((Form)feedbackForm).ShowDialog((IWin32Window)(object)this);
			}
			finally
			{
				((IDisposable)(object)feedbackForm)?.Dispose();
			}
		};
		CrashReporter.BackgroundErrorLogged += delegate(string file)
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			string file2 = file;
			try
			{
				((Control)this).BeginInvoke((Delegate)(MethodInvoker)delegate
				{
					LogLine("Errore in un'attività in background registrato" + ((file2.Length > 0) ? (": " + file2) : "") + " (pulsante «Feedback» per segnalarlo).", Theme.Warn);
				});
			}
			catch
			{
			}
		};
		((Control)_diskBar).Location = new Point(((Form)this).ClientSize.Width - 378 - 24 - 360, 24);
		((Control)val).Controls.AddRange((Control[])(object)new Control[7]
		{
			(Control)val2,
			(Control)val3,
			(Control)val4,
			_diskBar,
			(Control)val7,
			(Control)val6,
			(Control)val5
		});
		Panel val8 = new Panel
		{
			Dock = (DockStyle)1,
			Height = 2,
			BackColor = Theme.Magenta
		};
		Panel val9 = new Panel
		{
			Dock = (DockStyle)2,
			Height = 34,
			BackColor = Theme.BgPanel,
			Padding = new Padding(14, 0, 14, 0)
		};
		Label val10 = new Label
		{
			Text = "iSINAPSi · powered by Manuele overnext",
			Dock = (DockStyle)4,
			AutoSize = false,
			Width = 330,
			TextAlign = (ContentAlignment)64,
			ForeColor = Theme.MagentaText,
			Font = new Font("Segoe UI Semibold", 9.75f),
			Cursor = Cursors.Hand
		};
		new ToolTip
		{
			AutoPopDelay = 30000
		}.SetToolTip((Control)(object)val10, "iSINAPSi PCXX1 Pro " + AppPaths.Version + "\nAutore, titolare dei diritti e licenziante: iSINAPSi\nIdeatore: overnext\n© 2026 iSINAPSi - ideato da overnext\n\n" + SupportedOs() + "\n\nClic per Informazioni");
		((Control)val10).Click += delegate
		{
			ShowAbout();
		};
		((Control)_status).Dock = (DockStyle)5;
		_status.TextAlign = (ContentAlignment)16;
		((Control)_status).ForeColor = Theme.TextDim;
		((Control)_status).Text = "Pronto.";
		((Control)val9).Controls.Add((Control)(object)_status);
		((Control)val9).Controls.Add((Control)(object)val10);
		FlowLayoutPanel val11 = new FlowLayoutPanel
		{
			Dock = (DockStyle)3,
			Width = 254,
			FlowDirection = (FlowDirection)1,
			WrapContents = false,
			BackColor = Theme.BgPanel,
			Padding = new Padding(10, 14, 10, 10)
		};
		((Control)_content).Dock = (DockStyle)3;
		((Control)_content).Width = 480;
		((Control)_content).BackColor = Theme.BgApp;
		AddGroupedPages(val11);
		SelectPage(StartPageFromArgs());
		Panel val12 = new Panel
		{
			Dock = (DockStyle)5,
			Padding = new Padding(8, 14, 16, 12),
			BackColor = Theme.BgApp
		};
		Panel val13 = new Panel
		{
			Dock = (DockStyle)1,
			Height = 38,
			BackColor = Theme.BgApp
		};
		Label val14 = new Label
		{
			Text = "Registro",
			AutoSize = true,
			Font = new Font("Segoe UI Semibold", 11f),
			ForeColor = Color.White,
			Location = new Point(0, 8)
		};
		Button val15 = SmallButton("Pulisci", delegate
		{
			((TextBoxBase)_log).Clear();
		});
		Button val16 = SmallButton("Salva log", OnSaveLog);
		Button val17 = SmallButton("Esporta", OnExportResult);
		new ToolTip().SetToolTip((Control)(object)val17, "Esporta il risultato dell'ultima operazione (PDF, HTML o CSV) con timbro del tecnico e firma. Nessuna apertura automatica.");
		Button val18 = SmallButton("Salva PDF", OnSaveLogPdf);
		Button val19 = SmallButton("Cartella dati", delegate
		{
			OpenTarget(AppPaths.DataDir);
		});
		((Control)_btnStop).Margin = new Padding(6, 4, 0, 0);
		((Control)_btnStop).Enabled = false;
		((Control)_btnStop).Click += delegate
		{
			if (_cancellable)
			{
				((Control)_btnStop).Enabled = false;
				if (_softStopOnly)
				{
					if (_runner.SendCtrlC())
					{
						_opCancelled = true;
						LogLine("Inviato Ctrl+C: attendere che lo strumento si fermi.", Theme.Warn);
					}
					else
					{
						((Control)_btnStop).Enabled = true;
						LogLine("Impossibile inviare Ctrl+C: attendere la fine dell'operazione.", Theme.Warn);
					}
				}
				else
				{
					_runner.Cancel();
					_cts?.Cancel();
					LogLine("Interruzione richiesta dall'utente.", Theme.Warn);
				}
			}
		};
		FlowLayoutPanel val20 = new FlowLayoutPanel
		{
			Dock = (DockStyle)4,
			AutoSize = true,
			FlowDirection = (FlowDirection)2,
			WrapContents = false,
			BackColor = Theme.BgApp
		};
		((Control)val20).Controls.Add((Control)(object)_btnStop);
		FlowLayoutPanel val21 = new FlowLayoutPanel
		{
			Dock = (DockStyle)2,
			Height = 38,
			FlowDirection = (FlowDirection)2,
			WrapContents = false,
			BackColor = Theme.BgApp
		};
		((Control)val21).Controls.AddRange((Control[])(object)new Control[5]
		{
			(Control)val19,
			(Control)val15,
			(Control)val18,
			(Control)val16,
			(Control)val17
		});
		((Control)val13).Height = 76;
		((Control)val13).Controls.Add((Control)(object)val14);
		((Control)val13).Controls.Add((Control)(object)val20);
		((Control)val13).Controls.Add((Control)(object)val21);
		Panel val22 = new Panel
		{
			Dock = (DockStyle)5,
			Padding = new Padding(1),
			BackColor = Theme.Border
		};
		((Control)_log).Dock = (DockStyle)5;
		((TextBoxBase)_log).ReadOnly = true;
		((TextBoxBase)_log).BorderStyle = (BorderStyle)0;
		((Control)_log).BackColor = Theme.MatrixBg;
		((Control)_log).ForeColor = Theme.Matrix;
		((Control)_log).Font = new Font("Consolas", 10f);
		((TextBoxBase)_log).WordWrap = false;
		_log.DetectUrls = false;
		((Control)val22).Controls.Add((Control)(object)_log);
		Panel val23 = new Panel
		{
			Dock = (DockStyle)1,
			Height = 68,
			BackColor = Theme.BgApp,
			Padding = new Padding(0, 2, 0, 10)
		};
		ProgressPanel progressPanel = new ProgressPanel(_progress, _opStep, _opTime);
		((Control)progressPanel).Dock = (DockStyle)5;
		_opPanel = progressPanel;
		ExportService.PcName = () => (!Cfg.OscuraNomePC) ? Environment.MachineName : null;
		Personalization.From(Cfg);
		ExportService.Logo = LoadLogo;
		new ToolTip().SetToolTip((Control)(object)_progress, "Percentuale reale (file, byte, percentuali degli strumenti) oppure passi completati: mai stimata a caso.");
		((Control)_opPct).Text = "0 %";
		((Control)val23).Controls.Add((Control)(object)_opPanel);
		_clock.Tick += delegate
		{
			OnClockTick();
		};
		_clock.Start();
		RefreshDisk();
		((Control)val12).Controls.Add((Control)(object)val22);
		((Control)val12).Controls.Add((Control)(object)val23);
		((Control)val12).Controls.Add((Control)(object)val13);
		((Control)this).Controls.Add((Control)(object)val12);
		((Control)this).Controls.Add((Control)(object)_content);
		((Control)this).Controls.Add((Control)(object)val11);
		((Control)this).Controls.Add((Control)(object)val8);
		((Control)this).Controls.Add((Control)(object)val);
		((Control)this).Controls.Add((Control)(object)val9);
	}

	private int StartPageFromArgs()
	{
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		for (int i = 1; i < commandLineArgs.Length - 1; i++)
		{
			if (!string.Equals(commandLineArgs[i], "--scheda", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			string b = commandLineArgs[i + 1].Replace(" ", "");
			for (int j = 0; j < _pages.Count; j++)
			{
				if (string.Equals(((Control)_pages[j].nav).Text.Trim().TrimStart(new char[1] { '▸' }).Replace(" ", ""), b, StringComparison.OrdinalIgnoreCase))
				{
					return j;
				}
			}
		}
		return 0;
	}

	private void AddPage(FlowLayoutPanel nav, string name, Control page)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Button val = Theme.Button("  " + name.ToUpper(CultureInfo.GetCultureInfo("it-IT")), 232, 40);
		((ButtonBase)val).TextAlign = (ContentAlignment)16;
		((Control)val).Font = NavFont;
		((Control)val).Margin = new Padding(0, 0, 0, 6);
		((ButtonBase)val).FlatAppearance.BorderSize = 0;
		((Control)val).BackColor = Theme.BgPanel;
		int index = _pages.Count;
		((Control)val).Click += delegate
		{
			SelectPage(index);
		};
		((Control)nav).Controls.Add((Control)(object)val);
		page.Dock = (DockStyle)5;
		page.Visible = false;
		((Control)_content).Controls.Add(page);
		_pages.Add((val, page));
	}

	private void SelectPage(int index)
	{
		for (int i = 0; i < _pages.Count; i++)
		{
			bool flag = i == index;
			_pages[i].page.Visible = flag;
			((Control)_pages[i].nav).BackColor = (flag ? Theme.NavActive : Theme.BgPanel);
			((Control)_pages[i].nav).ForeColor = (flag ? Theme.NavActiveText : Theme.Text);
			((Control)_pages[i].nav).Font = (flag ? NavFontActive : NavFont);
			string text = ((Control)_pages[i].nav).Text.TrimStart(' ', '▸');
			((Control)_pages[i].nav).Text = (flag ? " ▸ " : "   ") + text;
		}
	}

	private static FlowLayoutPanel NewPage()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		return new FlowLayoutPanel
		{
			FlowDirection = (FlowDirection)1,
			WrapContents = false,
			AutoScroll = true,
			BackColor = Theme.BgApp,
			Padding = new Padding(18, 6, 8, 16)
		};
	}

	private static Image? LoadLogo()
	{
		string path = Path.Combine(AppPaths.ExeDir, "assets", "logo.png");
		try
		{
			if (File.Exists(path))
			{
				return Image.FromStream((Stream)new MemoryStream(File.ReadAllBytes(path)));
			}
			using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("logo.png");
			if (stream != null)
			{
				MemoryStream memoryStream = new MemoryStream();
				stream.CopyTo(memoryStream);
				memoryStream.Position = 0L;
				return Image.FromStream((Stream)memoryStream);
			}
		}
		catch
		{
		}
		return null;
	}

	private static void Section(FlowLayoutPanel page, string text)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		((Control)page).Controls.Add((Control)new Label
		{
			Text = text,
			AutoSize = true,
			ForeColor = Theme.Accent,
			Font = new Font("Segoe UI Semibold", 8.5f),
			Margin = new Padding(2, 14, 0, 4)
		});
	}

	private static void Note(FlowLayoutPanel page, string text)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_005e: Expected O, but got Unknown
		((Control)page).Controls.Add((Control)new Label
		{
			Text = text,
			AutoSize = true,
			MaximumSize = new Size(410, 0),
			ForeColor = Theme.TextDim,
			Margin = new Padding(4, 0, 0, 4),
			Font = new Font("Segoe UI", 8.75f)
		});
	}

	private Button Tool(FlowLayoutPanel page, string text, string tip, Func<Task> action, bool danger = false)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		string text2 = text;
		Func<Task> action2 = action;
		Button val = Theme.Button("  " + text2, 410, 36, danger);
		((ButtonBase)val).TextAlign = (ContentAlignment)16;
		((Control)val).Margin = new Padding(0, 2, 0, 3);
		new ToolTip().SetToolTip((Control)(object)val, tip);
		((Control)val).Click += async delegate
		{
			await RunTool(text2, action2);
		};
		_lockable.Add((Control)(object)val);
		((Control)page).Controls.Add((Control)(object)val);
		return val;
	}

	private FlowLayoutPanel ButtonRow(FlowLayoutPanel page, params (string text, string tip, Func<Task> action, bool danger)[] items)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		FlowLayoutPanel val = new FlowLayoutPanel
		{
			AutoSize = true,
			WrapContents = false,
			Margin = new Padding(0, 2, 0, 2),
			BackColor = Theme.BgApp
		};
		int width = (410 - 6 * (items.Length - 1)) / items.Length;
		for (int i = 0; i < items.Length; i++)
		{
			(string, string, Func<Task>, bool) tuple = items[i];
			Button val2 = Theme.Button(tuple.Item1, width, 34, tuple.Item4);
			((Control)val2).Margin = new Padding(0, 0, (i != items.Length - 1) ? 6 : 0, 4);
			new ToolTip().SetToolTip((Control)(object)val2, tuple.Item2);
			Func<Task> action = tuple.Item3;
			var (name, _, _, _) = tuple;
			((Control)val2).Click += async delegate
			{
				await RunTool(name, action);
			};
			_lockable.Add((Control)(object)val2);
			((Control)val).Controls.Add((Control)(object)val2);
		}
		((Control)page).Controls.Add((Control)(object)val);
		return val;
	}

	private CheckBox Check(FlowLayoutPanel page, string text)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		ThemedCheckBox themedCheckBox = new ThemedCheckBox();
		((Control)themedCheckBox).Text = text;
		((Control)themedCheckBox).AutoSize = true;
		((Control)themedCheckBox).ForeColor = Theme.TextDim;
		((Control)themedCheckBox).Margin = new Padding(6, 0, 0, 2);
		ThemedCheckBox themedCheckBox2 = themedCheckBox;
		_lockable.Add((Control)(object)themedCheckBox2);
		((Control)page).Controls.Add((Control)(object)themedCheckBox2);
		return (CheckBox)(object)themedCheckBox2;
	}

	private Button SmallButton(string text, EventHandler onClick)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Button obj = Theme.Button(text, 88, 30);
		((Control)obj).Margin = new Padding(6, 4, 0, 0);
		((Control)obj).Click += onClick;
		return obj;
	}

	private async Task RunTool(string name, Func<Task> action)
	{
		if (_busy)
		{
			return;
		}
		SetBusy(busy: true, name.Trim());
		try
		{
			await action();
		}
		catch (OperationCanceledException)
		{
			_opCancelled = true;
			LogLine("Operazione interrotta.", Theme.Warn);
		}
		catch (Exception ex2)
		{
			_opFailed = true;
			LogLine("ERRORE: " + ex2.Message, Theme.Err);
			string text = CrashReporter.Handle(ex2, "Operazione: " + name.Trim(), canContinue: true, showDialog: false);
			if (text != null)
			{
				LogLine("Rapporto di errore salvato in locale: " + text + " (pulsante «Feedback» per segnalarlo, nulla viene inviato automaticamente).", Theme.TextDim);
			}
		}
		finally
		{
			SetBusy(busy: false, null);
		}
	}

	private void SetBusy(bool busy, string? name)
	{
		_busy = busy;
		foreach (Control item in _lockable)
		{
			item.Enabled = !busy;
		}
		if (busy)
		{
			_runner.ResetCancel();
			_cts?.Dispose();
			_cts = new CancellationTokenSource();
			_opName = name ?? "";
			CrashReporter.CurrentOperation = _opName;
			_opFailed = false;
			_opCancelled = false;
			_cancellable = false;
			_softStopOnly = false;
			((Control)_btnStop).Enabled = false;
			((Control)_status).Text = "In esecuzione: " + name + "...";
			_opWatch.Restart();
			_opPanel.Tracker.Start();
			lock (_opLines)
			{
				_opLines.Clear();
			}
			((Control)_opStep).ForeColor = Theme.Text;
			_stepTotal = 1;
			_stepIndex = 0;
			_lastShownPct = 0;
			SetProgress(-1, name + "...");
			OnClockTick();
			return;
		}
		CrashReporter.CurrentOperation = "";
		_opWatch.Stop();
		((Control)_btnStop).Enabled = false;
		_cancellable = false;
		_softStopOnly = false;
		bool flag = _opCancelled || _runner.CancelRequested || (_cts?.IsCancellationRequested ?? false);
		string text = FmtElapsed(_opWatch.Elapsed);
		ProgressOutcome o = (flag ? ProgressOutcome.Cancelled : (_opFailed ? ProgressOutcome.Error : ProgressOutcome.Completed));
		_opPanel.Tracker.FixedElapsed = _opWatch.Elapsed;
		string text2 = _opPanel.Tracker.Finish(o);
		_opPanel.Tracker.FixedElapsed = null;
		string text3;
		Color foreColor;
		if (flag)
		{
			text3 = _opName + ": interrotto dopo " + text;
			foreColor = Theme.Warn;
		}
		else if (_opFailed)
		{
			text3 = _opName + ": terminato con errori in " + text;
			foreColor = Theme.Err;
		}
		else
		{
			text3 = _opName + ": completato in " + text + " - OK";
			foreColor = Theme.Ok;
		}
		_progress.Value = ((flag || _opFailed) ? Math.Max(0, Math.Min(100, _progress.Value)) : 100);
		((Control)_opPct).Text = _progress.Value + " %";
		((Control)_opStep).Text = text3;
		((Control)_opStep).ForeColor = foreColor;
		((Control)_opTime).Text = text2;
		((Control)_opTime).ForeColor = foreColor;
		lock (_opLines)
		{
			_lastOp = new ExportData
			{
				Title = _opName,
				Outcome = text2,
				Lines = new List<(string, string)>(_opLines)
			};
		}
		((Control)_status).Text = "Pronto.  Ultima operazione: " + text3;
		if (_opWatch.Elapsed.TotalSeconds >= 1.0)
		{
			FileLog.Write("ESITO: " + text3);
		}
		if (_pendingNotices.Count > 0)
		{
			(string File, string What) last = _pendingNotices[_pendingNotices.Count - 1];
			_pendingNotices.Clear();
			((Control)this).BeginInvoke((Delegate)(Action)delegate
			{
				ExportNotice.Show((IWin32Window?)(object)this, last.File, last.What);
			});
		}
		RefreshDisk();
	}

	private void AllowCancel()
	{
		if (((Control)this).InvokeRequired)
		{
			((Control)this).BeginInvoke((Delegate)new Action(AllowCancel));
			return;
		}
		_cancellable = true;
		if (_busy)
		{
			((Control)_btnStop).Enabled = true;
		}
	}

	private void Steps(int total)
	{
		if (((Control)this).InvokeRequired)
		{
			((Control)this).BeginInvoke((Delegate)(Action)delegate
			{
				Steps(total);
			});
		}
		else
		{
			_stepTotal = Math.Max(1, total);
		}
	}

	private void BeginStep(string text)
	{
		string text2 = text;
		if (((Control)this).InvokeRequired)
		{
			((Control)this).BeginInvoke((Delegate)(Action)delegate
			{
				BeginStep(text2);
			});
			return;
		}
		_stepIndex++;
		if (_stepIndex > _stepTotal)
		{
			_stepTotal = _stepIndex;
		}
		SetProgress(-1, text2);
	}

	private void SetProgress(int pct, string? text)
	{
		string text2 = text;
		if (((Control)this).InvokeRequired)
		{
			((Control)this).BeginInvoke((Delegate)(Action)delegate
			{
				SetProgress(pct, text2);
			});
			return;
		}
		int num = Math.Max(1, _stepIndex);
		int val = (int)((pct < 0) ? ((num - 1) * 100 / _stepTotal) : (((long)(num - 1) * 100L + Math.Min(100, pct)) / _stepTotal));
		val = Math.Max(0, Math.Min(100, val));
		if (_busy)
		{
			val = Math.Max(val, _lastShownPct);
		}
		_lastShownPct = val;
		_progress.Value = val;
		((Control)_opPct).Text = val + " %";
		if (!string.IsNullOrEmpty(text2))
		{
			((Control)_opStep).Text = ((_stepTotal > 1 || pct < 0) ? $"Passo {num} di {_stepTotal}  ·  {text2}" : text2);
		}
	}

	private void OnClockTick()
	{
		if (_busy)
		{
			((Control)_opTime).ForeColor = Theme.TextDim;
			((Control)_opTime).Text = "Tempo trascorso " + FmtElapsed(_opWatch.Elapsed) + (_cancellable ? "  ·  annullabile" : "");
		}
		if (++_diskTick >= 30)
		{
			_diskTick = 0;
			RefreshDisk();
		}
	}

	private static string FmtElapsed(TimeSpan t)
	{
		if (!(t.TotalHours >= 1.0))
		{
			return $"{t.Minutes:00}:{t.Seconds:00}";
		}
		return $"{(int)t.TotalHours}:{t.Minutes:00}:{t.Seconds:00}";
	}

	private void RefreshDisk()
	{
		if (((Control)this).InvokeRequired)
		{
			((Control)this).BeginInvoke((Delegate)new Action(RefreshDisk));
		}
		else
		{
			_diskBar.UpdateDrive(DiskSpace.SystemDrive());
		}
	}

	private async Task WithSpaceReport(string what, Func<Task> action)
	{
		Dictionary<string, long> before = DiskSpace.Snapshot();
		LogLine("Spazio libero PRIMA: " + string.Join("   ", FmtSnapshot(before)), Theme.TextDim);
		try
		{
			await action();
		}
		finally
		{
			Dictionary<string, long> dictionary = DiskSpace.Snapshot();
			LogLine("Spazio disco - " + what + ":", Theme.Accent);
			long num = 0L;
			string systemRoot = DiskSpace.SystemRoot;
			foreach (KeyValuePair<string, long> item in before)
			{
				if (dictionary.TryGetValue(item.Key, out var value))
				{
					long num2 = value - item.Value;
					bool flag = string.Equals(item.Key, systemRoot, StringComparison.OrdinalIgnoreCase);
					if (flag || Math.Abs(num2) >= 1048576)
					{
						num += num2;
						LogLine("  " + item.Key.TrimEnd(new char[1] { '\\' }) + (flag ? " (sistema)" : "") + "  prima " + DiskSpace.Fmt(item.Value) + "  ->  dopo " + DiskSpace.Fmt(value) + "  =  " + ((num2 >= 0) ? ("recuperati " + DiskSpace.Fmt(num2)) : (DiskSpace.Fmt(-num2) + " in meno")), (num2 > 0) ? Theme.Ok : Theme.Text);
					}
				}
			}
			LogLine((num >= 0) ? ("  Spazio recuperato totale: " + DiskSpace.Fmt(num)) : ("  Spazio libero diminuito di " + DiskSpace.Fmt(-num) + " (altri programmi stanno scrivendo su disco)"), (num > 0) ? Theme.Ok : Theme.TextDim);
			RefreshDisk();
		}
	}

	[IteratorStateMachine(typeof(_003CFmtSnapshot_003Ed__116))]
	private static IEnumerable<string> FmtSnapshot(Dictionary<string, long> s)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CFmtSnapshot_003Ed__116(-2)
		{
			_003C_003E3__s = s
		};
	}

	private bool Confirm(string message)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		bool flag = (int)MessageBox.Show((IWin32Window)(object)this, message + "\n\nATTENZIONE: operazione eseguita sotto la tua responsabilità. Assicurati di avere un backup dei dati importanti prima di continuare.", "Conferma - iSINAPSi PCXX1 Pro", (MessageBoxButtons)4, (MessageBoxIcon)48, (MessageBoxDefaultButton)256) == 6;
		FileLog.Write((flag ? "CONFERMATO: " : "ANNULLATO: ") + message.Split(new char[1] { '\n' })[0]);
		return flag;
	}

	private void LogHeader(string text)
	{
		LogLine("");
		LogLine($"=== {DateTime.Now:HH:mm:ss}  {text} ===", Theme.Accent);
	}

	private void LogLine(string text, Color? color = null)
	{
		string text2 = text;
		if (((Control)this).InvokeRequired)
		{
			((Control)this).BeginInvoke((Delegate)(Action)delegate
			{
				LogLine(text2, color);
			});
			return;
		}
		if (!_suppressFileLog)
		{
			FileLog.Write(text2);
		}
		if (_busy)
		{
			lock (_opLines)
			{
				if (_opLines.Count < 50000)
				{
					_opLines.Add((text2, ExportService.Level(color ?? Theme.Text)));
				}
			}
		}
		((TextBoxBase)_log).SelectionStart = ((TextBoxBase)_log).TextLength;
		((TextBoxBase)_log).SelectionLength = 0;
		_log.SelectionColor = color ?? Theme.Text;
		((TextBoxBase)_log).AppendText(StatePrefix(text2, color) + text2 + Environment.NewLine);
		_log.SelectionColor = ((Control)_log).ForeColor;
		((TextBoxBase)_log).ScrollToCaret();
	}

	internal static string StatePrefix(string text, Color? color)
	{
		if (!color.HasValue || text.Length == 0 || text.StartsWith(" "))
		{
			return "";
		}
		int num = color.Value.ToArgb();
		Color ok = Theme.Ok;
		object obj;
		if (num != ok.ToArgb())
		{
			ok = Theme.Warn;
			if (num != ok.ToArgb())
			{
				ok = Theme.Err;
				obj = ((num == ok.ToArgb()) ? "× " : "");
			}
			else
			{
				obj = "▲ ";
			}
		}
		else
		{
			obj = "√ ";
		}
		string text2 = (string)obj;
		if (text2.Length <= 0 || !text.StartsWith(text2))
		{
			return text2;
		}
		return "";
	}

	private void OnProcessLine(string raw)
	{
		string raw2 = raw;
		if (((Control)this).InvokeRequired)
		{
			((Control)this).BeginInvoke((Delegate)(Action)delegate
			{
				OnProcessLine(raw2);
			});
			return;
		}
		string text = raw2.TrimEnd(Array.Empty<char>());
		if (text.Trim().Length == 0)
		{
			if (!_lastBlank)
			{
				_lastBlank = true;
				LogLine("");
			}
			return;
		}
		if (text.StartsWith("##PROGRESS|", StringComparison.Ordinal))
		{
			string[] array = text.Split(new char[1] { '|' }, 3);
			if (array.Length >= 2 && int.TryParse(array[1], out var result))
			{
				string text2 = ((array.Length == 3) ? array[2] : "");
				SetProgress(result, text2);
				if (text2.Length > 0)
				{
					((Control)_status).Text = text2;
				}
			}
			return;
		}
		_lastBlank = false;
		Match match = PctRegex.Match(text);
		if (match.Success && text.Trim().Length < 90 && IsProgressLine(text))
		{
			int num = int.Parse(match.Groups[1].Value);
			((Control)_status).Text = "Avanzamento: " + text.Trim();
			SetProgress(Math.Min(100, num), _opName + ": " + text.Trim());
			if (num / 10 != _lastPct / 10 || num == 100)
			{
				if (num != _lastPct)
				{
					LogLine("  " + text.Trim(), Theme.TextDim);
				}
				_lastPct = num;
			}
		}
		else
		{
			Color value = Theme.Text;
			string text3 = text.ToLowerInvariant();
			if (text3.Contains("errore") || text3.Contains("error") || text3.Contains("guasto") || text3.Contains("failed"))
			{
				value = Theme.Err;
			}
			else if (text3.Contains("avviso") || text3.Contains("warning"))
			{
				value = Theme.Warn;
			}
			LogLine(text, value);
		}
	}

	private static bool IsProgressLine(string line)
	{
		string text = line.Trim();
		if (!text.StartsWith("["))
		{
			return Regex.IsMatch(text, "^\\D{0,30}\\d{1,3}(?:[.,]\\d+)?\\s?%\\s?\\D{0,30}$");
		}
		return true;
	}

	private async Task<int> RunProcess(string exe, string args, Encoding enc, bool logExit = true)
	{
		_lastPct = -1;
		LogLine("> " + Path.GetFileName(exe) + " " + args, Theme.Cmd);
		BeginStep(("Esecuzione: " + Path.GetFileName(exe) + " " + args).TrimEnd(Array.Empty<char>()) + "...");
		int num = await _runner.RunAsync(exe, args, enc, OnProcessLine);
		if (logExit)
		{
			LogExit(num);
		}
		return num;
	}

	private Task<int> RunScript(string script, string args = "", string? stepText = null)
	{
		_lastPct = -1;
		BeginStep(stepText ?? ("Esecuzione script " + script + "..."));
		return _runner.RunScriptAsync(script, args, OnProcessLine);
	}

	private void LogExit(int code)
	{
		if (_runner.CancelRequested)
		{
			_opCancelled = true;
			LogLine("Operazione interrotta.", Theme.Warn);
		}
		else if (code == 0)
		{
			LogLine("Completato (codice 0).", Theme.Ok);
		}
		else
		{
			_opFailed = true;
			LogLine($"Terminato con codice {code}.", Theme.Warn);
		}
	}

	private async Task<bool> EnsureRestorePoint(string description)
	{
		if (_restorePointThisSession)
		{
			BeginStep("Punto di ripristino già creato in questa sessione");
			LogLine("Punto di ripristino già creato in questa sessione.", Theme.TextDim);
			return true;
		}
		LogLine("Creazione automatica del punto di ripristino...", Theme.TextDim);
		int num = await RunScript("PuntoRipristino.ps1", "-Descrizione \"" + description + "\"", "Creazione del punto di ripristino...");
		if (num == 0 || num == 2)
		{
			_restorePointThisSession = true;
			LogLine((num == 0) ? "Punto di ripristino pronto." : "Punto di ripristino recente già presente.", Theme.Ok);
			return true;
		}
		if (_runner.CancelRequested)
		{
			return false;
		}
		bool flag = Confirm("Non è stato possibile creare il punto di ripristino.\n\nContinuare comunque senza punto di ripristino?");
		LogLine(flag ? "Si prosegue senza punto di ripristino (scelta dell'utente)." : "Operazione annullata.", Theme.Warn);
		return flag;
	}

	private void OpenTarget(string target, string args = "")
	{
		try
		{
			Process.Start(new ProcessStartInfo(target, args)
			{
				UseShellExecute = true
			});
			LogLine(("Aperto: " + target + " " + args).TrimEnd(Array.Empty<char>()), Theme.TextDim);
		}
		catch (Exception ex)
		{
			LogLine("Impossibile aprire " + target + ": " + ex.Message, Theme.Err);
		}
	}

	private static string Q(string s)
	{
		return "\"" + s.Replace("\"", "") + "\"";
	}

	private static string SupportedOs()
	{
		try
		{
			return ProcessRunner.LoadText("SISTEMI.txt").Trim();
		}
		catch
		{
			return "Windows 10 versione 1607 o successiva e Windows 11, con .NET Framework 4.8.";
		}
	}

	private void ShowAbout()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		string text = "iSINAPSi PCXX1 Pro " + AppPaths.Version + " - Portable\niSINAPSi · powered by Manuele overnext\n\n" + "Esclusione di responsabilità".ToUpperInvariant() + "\n" + Disclaimer.Text + "\n\nAutore, titolare dei diritti e licenziante: iSINAPSi\nIdeatore: overnext\n© 2026 iSINAPSi - ideato da overnext\nSoftware proprietario, concesso in licenza d'uso (EULA): non è open source. Le edizioni Lite e Pro non richiedono chiavi di licenza.\n\n" + SupportedOs() + "\n\nWindows è un marchio registrato di Microsoft Corporation. Questa app non è affiliata a Microsoft.\nComponente di terze parti nell'installer: NSIS (licenza zlib/libpng).\nManuHelp apre soltanto la pagina ufficiale di download di RustDesk (software di terze parti, licenza AGPL-3.0): RustDesk non è incluso né distribuito con questa app.\nLa scheda Recupero usa Windows File Recovery di Microsoft, installato separatamente dal Microsoft Store: non è incluso né distribuito con questa app.\nwinget (Windows Package Manager), PowerShell Remoting/WinRM (Remoting, BETA) e Gestione credenziali sono componenti di Windows di Microsoft, non distribuiti con questa app; i pacchetti installati con winget sono software di terze parti.\nL'esportazione dei preferiti legge solo i segnalibri dei browser: mai password, cookie o cronologia (zip AES-256 facoltativo, implementazione propria). La chiave OEM si legge solo su richiesta e nei report è sempre mascherata.\n\nCartella dati: " + AppPaths.DataDir + "\n\nSegnalazioni e suggerimenti: pulsante «Feedback» in alto. Nulla viene inviato automaticamente: il testo si apre nel browser o nel programma di posta e si invia solo se lo decidi tu.\n\nPersonalizzazione: timbro del tecnico (nome o nickname e gruppo) e intestazioni facoltative Azienda, Tecnico e Cliente qui sotto, stampati su PDF, HTML e CSV (salvati solo in locale).";
		AboutForm aboutForm = new AboutForm("iSINAPSi PCXX1 Pro", text, Cfg);
		bool openLicense;
		try
		{
			((Form)aboutForm).ShowDialog((IWin32Window)(object)this);
			openLicense = aboutForm.OpenLicense;
		}
		finally
		{
			((IDisposable)(object)aboutForm)?.Dispose();
		}
		RefreshClientFields();
		if (!openLicense)
		{
			return;
		}
		string text2 = Path.Combine(AppPaths.ExeDir, "LICENZA.txt");
		if (!File.Exists(text2))
		{
			text2 = Path.Combine(AppPaths.DataDir, "LICENZA.txt");
			try
			{
				File.WriteAllText(text2, ProcessRunner.LoadText("LICENZA.txt"), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
				GeneratedFiles.Register(text2);
			}
			catch (Exception ex)
			{
				LogLine("Impossibile estrarre la licenza: " + ex.Message, Theme.Err);
				return;
			}
		}
		OpenTarget(text2);
	}

	private void OnExportResult(object? sender, EventArgs e)
	{
		if (_busy)
		{
			LogLine("Attendere la fine dell'operazione in corso.", Theme.Warn);
			return;
		}
		if (_lastOp == null)
		{
			LogLine("Nessuna operazione da esportare: eseguine una, poi premi «Esporta».", Theme.Warn);
			return;
		}
		try
		{
			string text = ExportService.SaveAs((IWin32Window)(object)this, _lastOp, _lastOp.Title, Cfg.OscuraNomePC ? null : Environment.MachineName, LoadLogo());
			if (text != null)
			{
				GeneratedFiles.Register(text);
				LogLine("Risultato esportato: " + text, Theme.Ok);
				NotifyExport(text, "Risultato esportato");
			}
		}
		catch (Exception ex)
		{
			LogLine("Esportazione non riuscita: " + ex.Message, Theme.Err);
		}
	}

	private void NotifyExport(string file, string what = "File salvato")
	{
		string file2 = file;
		string what2 = what;
		if (((Control)this).InvokeRequired)
		{
			((Control)this).BeginInvoke((Delegate)(Action)delegate
			{
				NotifyExport(file2, what2);
			});
		}
		else if (_busy)
		{
			_pendingNotices.Add((file2, what2));
		}
		else
		{
			ExportNotice.Show((IWin32Window?)(object)this, file2, what2);
		}
	}

	private void OnSaveLog(object? sender, EventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		SaveFileDialog val = new SaveFileDialog
		{
			Filter = "File di testo (*.txt)|*.txt",
			FileName = string.Format("{0}_Log_{1}_{2:yyyyMMdd_HHmmss}.txt", "PCXX1", Environment.MachineName, DateTime.Now),
			InitialDirectory = AppPaths.ReportDir
		};
		try
		{
			if ((int)((CommonDialog)val).ShowDialog((IWin32Window)(object)this) == 1)
			{
				File.WriteAllText(((FileDialog)val).FileName, ((Control)_log).Text + Environment.NewLine + "iSINAPSi · powered by Manuele overnext" + Environment.NewLine, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
				GeneratedFiles.Register(((FileDialog)val).FileName);
				LogLine("Log salvato: " + ((FileDialog)val).FileName, Theme.Ok);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void OnClosing(object? sender, FormClosingEventArgs e)
	{
		if (!_busy)
		{
			FileLog.Write("Chiusura applicazione.");
			return;
		}
		if (!Confirm("Un'operazione è ancora in corso. Interromperla e chiudere?"))
		{
			((CancelEventArgs)(object)e).Cancel = true;
			return;
		}
		_runner.Cancel();
		_cts?.Cancel();
	}

	private static Task<int> WaitProcessAsync(string exe, string args)
	{
		TaskCompletionSource<int> tcs = new TaskCompletionSource<int>();
		Process p = new Process
		{
			StartInfo = new ProcessStartInfo(exe, args)
			{
				UseShellExecute = false
			},
			EnableRaisingEvents = true
		};
		p.Exited += delegate
		{
			int result;
			try
			{
				result = p.ExitCode;
			}
			catch
			{
				result = -1;
			}
			tcs.TrySetResult(result);
			p.Dispose();
		};
		p.Start();
		return tcs.Task;
	}

	private Control BuildDisinstallaPage()
	{
		FlowLayoutPanel val = NewPage();
		Section(val, "DISINSTALLAZIONE COMPLETA");
		UninstallMenuButton(val);
		_unRestorePoint = Check(val, "Crea un punto di ripristino prima di disinstallare (consigliato)");
		_unRestorePoint.Checked = true;
		_unQuiet = Check(val, "Disinstallazione silenziosa, se prevista dal programma");
		_unAllProfiles = Check(val, "Cerca residui anche negli altri profili utente");
		Note(val, "Prima viene avviato il disinstallatore ufficiale del programma (per i pacchetti MSI: msiexec /x). Se manca, non riesce o il programma risulta ancora installato, l'app propone la rimozione forzata: cerca cartelle (Program Files, ProgramData, AppData Roaming/Local/LocalLow), chiavi di registro, servizi, driver, attività pianificate, avvio automatico, collegamenti e regole del firewall del programma.");
		Note(val, "«Sicuro» (preselezionato): appartiene solo a questo programma. «Condiviso o incerto» (mai preselezionato, con il motivo): cartella del produttore con altri prodotti, DLL condivise, Common Files, runtime, nome solo simile; si può selezionare dopo una conferma esplicita. Prima di eliminare: backup .reg delle chiavi, file e cartelle in quarantena ripristinabile, chiusura dei processi del programma; i file bloccati vengono eliminati al riavvio.");
		Note(val, "Mai toccati: Windows (System32, WinSxS, DriverStore), componenti Microsoft condivisi, radici di Program Files, Common Files, ProgramData e dei profili utente. La ricerca può non trovare tutto e può proporre elementi non pertinenti: controlla l'elenco. L'operazione viene registrata nel report per il cliente.");
		Section(val, "QUARANTENA");
		ButtonRow(val, ("Ripristina...", "Rimette al loro posto file, cartelle, chiavi, servizi e attività di una rimozione", OnQuarantineRestore, false), ("Svuota quarantena", "Elimina definitivamente il contenuto della quarantena", OnQuarantineEmpty, true));
		Tool(val, "Apri la cartella della quarantena", "Quarantena nella cartella dati dell'app", delegate
		{
			Directory.CreateDirectory(Uninstaller.QuarantineRoot);
			OpenTarget(Uninstaller.QuarantineRoot);
			return Task.CompletedTask;
		});
		return (Control)(object)val;
	}

	private int RunSync(string exe, string args)
	{
		LogLine("> " + Path.GetFileName(exe) + " " + args, Theme.Cmd);
		using Process process = new Process
		{
			StartInfo = new ProcessStartInfo(exe, args)
			{
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				StandardOutputEncoding = ProcessRunner.Oem,
				StandardErrorEncoding = ProcessRunner.Oem
			}
		};
		process.Start();
		string text = process.StandardOutput.ReadToEnd() + process.StandardError.ReadToEnd();
		process.WaitForExit();
		foreach (string item in from x in text.Split(new char[1] { '\n' })
			select x.TrimEnd(Array.Empty<char>()) into x
			where x.Length > 0
			select x)
		{
			LogLine("  " + item, Theme.TextDim);
		}
		return process.ExitCode;
	}

	private Button UninstallMenuButton(FlowLayoutPanel p)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		Button b = Theme.Button("  DISINSTALLA ▾", 410, 36, danger: true);
		((ButtonBase)b).TextAlign = (ContentAlignment)16;
		((Control)b).Margin = new Padding(0, 2, 0, 3);
		new ToolTip().SetToolTip((Control)(object)b, "Scegli: Disinstalla, Disinstallazione forzata, Solo ricerca residui");
		ContextMenuStrip menu = UninstallMenu((UninstallMode m) => RunTool(UninstallMenuItems.First(((UninstallMode mode, string text, string tip) i) => i.mode == m).text, () => OnUninstall(m)));
		((Control)b).Click += delegate
		{
			if (!_busy)
			{
				((ToolStripDropDown)menu).Show((Control)(object)b, new Point(0, ((Control)b).Height));
			}
		};
		_lockable.Add((Control)(object)b);
		((Control)p).Controls.Add((Control)(object)b);
		return b;
	}

	internal static ContextMenuStrip UninstallMenu(Func<UninstallMode, Task> run)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected O, but got Unknown
		Func<UninstallMode, Task> run2 = run;
		ContextMenuStrip val = new ContextMenuStrip
		{
			Renderer = (ToolStripRenderer)new ToolStripProfessionalRenderer((ProfessionalColorTable)(object)new DarkMenuColors()),
			ShowImageMargin = false,
			Font = new Font("Segoe UI", 10f),
			BackColor = Theme.BgPanel,
			ForeColor = Theme.Text
		};
		(UninstallMode, string, string)[] uninstallMenuItems = UninstallMenuItems;
		for (int i = 0; i < uninstallMenuItems.Length; i++)
		{
			(UninstallMode, string, string) tuple = uninstallMenuItems[i];
			UninstallMode mode = tuple.Item1;
			ToolStripMenuItem val2 = new ToolStripMenuItem(tuple.Item2)
			{
				ToolTipText = tuple.Item3,
				ForeColor = ((mode == UninstallMode.Forzata) ? Theme.Warn : Theme.Text),
				Padding = new Padding(4, 6, 4, 6)
			};
			if (mode == UninstallMode.Normale)
			{
				((ToolStripItem)val2).Font = new Font("Segoe UI", 10f, (FontStyle)1);
			}
			((ToolStripItem)val2).Click += async delegate
			{
				await run2(mode);
			};
			((ToolStrip)val).Items.Add((ToolStripItem)(object)val2);
			if (mode == UninstallMode.Normale)
			{
				((ToolStrip)val).Items.Add((ToolStripItem)new ToolStripSeparator());
			}
		}
		return val;
	}

	private Task OnUninstall()
	{
		return OnUninstall(UninstallMode.Normale);
	}

	private async Task OnUninstall(UninstallMode mode)
	{
		LogHeader(mode switch
		{
			UninstallMode.SoloResidui => "Solo ricerca residui", 
			UninstallMode.Forzata => "Disinstallazione forzata", 
			_ => "Disinstallazione completa", 
		});
		Steps(5);
		BeginStep("Lettura dei programmi installati e delle app di Windows...");
		List<InstalledApp> apps = await Task.Run(() => Uninstaller.ListPrograms());
		var (list, text) = await Task.Run(delegate
		{
			try
			{
				return (AppxPackages.List(), "");
			}
			catch (Exception ex4)
			{
				return (new List<InstalledApp>(), ex4.Message);
			}
		});
		if (text != "")
		{
			LogLine("App di Windows non leggibili (PackageManager): " + text, Theme.Warn);
		}
		LogLine($"Trovati {apps.Count} programmi e {list.Count} app di Windows ({list.Count((InstalledApp a) => a.NonRemovable)} di sistema, protette).", Theme.TextDim);
		SetProgress(100, "Elenco pronto");
		PickProgramForm pickProgramForm = new PickProgramForm(apps, list, text);
		InstalledApp app;
		try
		{
			((Form)pickProgramForm).ShowDialog((IWin32Window)(object)this);
			app = pickProgramForm.Selected;
		}
		finally
		{
			((IDisposable)(object)pickProgramForm)?.Dispose();
		}
		if (app == null)
		{
			LogLine("Nessun programma scelto.", Theme.TextDim);
			return;
		}
		if (app.NonRemovable)
		{
			LogLine("«" + app.Name + "» è un'app protetta (" + app.ProtectedReason + "): non viene rimossa.", Theme.Warn);
			return;
		}
		LogLine("Scelto: " + app.Name + " " + app.Version + ((app.Publisher != "") ? (" - " + app.Publisher) : "") + (app.IsStore ? " (app dello Store)" : (" [" + app.KeyPath + "]")));
		if (app.Protected && (int)MessageBox.Show((IWin32Window)(object)this, "«" + app.Name + "» è un " + app.ProtectedReason + ".\n\nAltri programmi o Windows stesso possono averne bisogno: rimuoverlo può impedire il loro funzionamento.\n\nProcedere comunque? (sconsigliato)\n\nATTENZIONE: operazione eseguita sotto la tua responsabilità. Assicurati di avere un backup dei dati importanti prima di continuare.", "iSINAPSi PCXX1 Pro", (MessageBoxButtons)4, (MessageBoxIcon)48, (MessageBoxDefaultButton)256) != 6)
		{
			LogLine("Componente protetto: annullato.", Theme.Warn);
			return;
		}
		bool quiet = _unQuiet.Checked && !app.IsStore && app.QuietUninstallString != "";
		bool withRp = _unRestorePoint.Checked;
		if (mode == UninstallMode.Forzata && app.IsStore)
		{
			LogLine("Le app di Windows si rimuovono con «Disinstalla» (PackageManager): la rimozione forzata non si applica.", Theme.Warn);
		}
		else if (mode == UninstallMode.Forzata && !ConfirmForced(app, "scelta dal menu, senza avviare il disinstallatore ufficiale"))
		{
			LogLine("Rimozione forzata annullata.", Theme.TextDim);
		}
		else
		{
			if ((mode == UninstallMode.SoloResidui && !Confirm("Cercare i residui di «" + app.Name + "» senza avviare il disinstallatore?\n\nVerranno elencati file, cartelle, chiavi, servizi, attività e collegamenti: potrai controllarli e scegliere cosa eliminare (backup .reg e quarantena ripristinabile). Senza la tua selezione non viene eliminato nulla.")) || (mode == UninstallMode.Normale && !Confirm("Disinstallare «" + app.Name + "»?\n\n1. " + (withRp ? "punto di ripristino" : "nessun punto di ripristino (opzione disattivata)") + "\n2. " + (app.IsStore ? "rimozione dell'app per l'utente corrente (PackageManager.RemovePackageAsync)" : (quiet ? "disinstallatore ufficiale in modalità silenziosa" : "disinstallatore ufficiale del programma")) + "\n3. ricerca dei residui, che potrai controllare prima di eliminarli\n   (se il disinstallatore manca o non riesce, ti verrà proposta la rimozione forzata)\n\nContinuare?")))
			{
				return;
			}
			await OfferFixedTasksRemoval(app);
			ClientReport.Removal rep = new ClientReport.Removal
			{
				App = app.Name,
				Version = app.Version,
				Publisher = app.Publisher,
				RestorePoint = "non creato (opzione disattivata dal tecnico)"
			};
			if (withRp && mode != UninstallMode.SoloResidui)
			{
				BeginStep("Punto di ripristino...");
				if (!(await EnsureRestorePoint("Prima di disinstallare " + app.Name + " (iSINAPSi PCXX1)")))
				{
					return;
				}
				rep.RestorePoint = "creato prima della disinstallazione";
			}
			int? exitCode = null;
			bool forced = mode == UninstallMode.Forzata;
			if (mode != 0)
			{
				rep.Uninstaller = ((mode == UninstallMode.Forzata) ? "non avviato: rimozione forzata scelta dal tecnico" : "non avviato: solo ricerca dei residui");
				LogLine("Disinstallatore ufficiale: " + rep.Uninstaller + ".", Theme.TextDim);
			}
			else
			{
				BeginStep(app.IsStore ? "Rimozione dell'app dello Store..." : "Disinstallatore ufficiale in esecuzione...");
				RemovalPolicy.Outcome outcome;
				if (app.IsStore)
				{
					LogLine("> PackageManager.RemovePackageAsync " + app.PackageFullName, Theme.Cmd);
					string full = app.PackageFullName;
					string text2 = await Task.Run(delegate
					{
						try
						{
							return AppxPackages.Remove(full, CancellationToken.None, TimeSpan.FromMinutes(10.0));
						}
						catch (Exception ex3)
						{
							return ex3.Message;
						}
					});
					int num = ((!(text2 == "")) ? 1 : 0);
					LogLine((text2 == "") ? "App rimossa." : ("Rimozione non riuscita: " + text2), (text2 == "") ? Theme.Ok : Theme.Warn);
					if (num != 0)
					{
						_opFailed = true;
					}
					exitCode = num;
					outcome = ((num != 0) ? RemovalPolicy.Outcome.Fallito : RemovalPolicy.Outcome.Riuscito);
				}
				else
				{
					var (exe, text3) = Uninstaller.SplitCommand(quiet ? app.QuietUninstallString : app.UninstallString);
					LogLine("> " + exe + " " + text3, Theme.Cmd);
					bool found = File.Exists(exe);
					if (!found)
					{
						LogLine("Disinstallatore non trovato: " + exe, Theme.Warn);
					}
					else
					{
						try
						{
							exitCode = await WaitProcessAsync(exe, text3);
							LogLine($"Disinstallatore terminato (codice {exitCode}).", (exitCode == 0) ? Theme.Ok : Theme.Warn);
						}
						catch (Exception ex)
						{
							LogLine("Impossibile avviare il disinstallatore: " + ex.Message, Theme.Err);
						}
						if (exitCode.HasValue)
						{
							MessageBox.Show((IWin32Window)(object)this, "Quando la finestra del disinstallatore di «" + app.Name + "» è chiusa (o se non ne è comparsa nessuna), premere OK per controllare il risultato.", "iSINAPSi PCXX1 Pro", (MessageBoxButtons)0, (MessageBoxIcon)64);
						}
					}
					outcome = RemovalPolicy.Evaluate(found, exitCode, Uninstaller.IsMsiCommand(exe), Uninstaller.UninstallKeyExists(app));
				}
				rep.Uninstaller = RemovalPolicy.Describe(outcome) + (exitCode.HasValue ? $" (codice {exitCode})" : "");
				LogLine("Esito: " + rep.Uninstaller + ".", (outcome == RemovalPolicy.Outcome.Riuscito || outcome == RemovalPolicy.Outcome.RiavvioRichiesto) ? Theme.Ok : Theme.Warn);
				if (outcome == RemovalPolicy.Outcome.AnnullatoUtente)
				{
					LogLine("Disinstallazione annullata: nessun residuo cercato.", Theme.TextDim);
					return;
				}
				if (RemovalPolicy.OfferForced(outcome))
				{
					forced = ConfirmForced(app, "esito: " + RemovalPolicy.Describe(outcome));
					if (!forced)
					{
						LogLine("Rimozione forzata non eseguita. Si cercano comunque i residui.", Theme.TextDim);
					}
				}
			}
			BeginStep(forced ? "Rimozione forzata: ricerca degli elementi del programma..." : "Ricerca dei residui...");
			bool all = _unAllProfiles.Checked;
			List<Leftover> list2 = await Task.Run(() => Uninstaller.Scan(app, all, delegate(string s)
			{
				SetProgress(50, s);
			}, apps));
			if (forced)
			{
				foreach (Leftover item2 in list2.Where((Leftover l) => l.Type == Leftover.Kind.Registro && l.SubKey == app.SubKey && l.Hive == app.Hive && l.View == app.View))
				{
					item2.Safe = true;
					item2.Reason = "voce di disinstallazione del programma (rimozione forzata)";
				}
			}
			LogLine($"Elementi trovati: {list2.Count((Leftover l) => l.Safe)} sicuri, {list2.Count((Leftover l) => !l.Safe)} condivisi o incerti.", Theme.Accent);
			foreach (Leftover item3 in list2)
			{
				LogLine("  [" + item3.Label + "] " + item3.TypeText + ": " + item3.Path + "  (" + item3.Reason + ")", item3.Safe ? Theme.Text : Theme.TextDim);
			}
			if (list2.Count == 0)
			{
				LogLine("Nessun residuo trovato con i criteri dell'app (non significa che non ne esistano).", Theme.Ok);
				SaveRemovalReport(rep, forced, 0, 0);
				return;
			}
			LeftoverForm leftoverForm = new LeftoverForm(app.Name, list2, forced);
			List<Leftover> chosen;
			try
			{
				if ((int)((Form)leftoverForm).ShowDialog((IWin32Window)(object)this) != 1)
				{
					LogLine("Nessun elemento eliminato (annullato).", Theme.TextDim);
					return;
				}
				chosen = leftoverForm.Chosen;
			}
			finally
			{
				((IDisposable)(object)leftoverForm)?.Dispose();
			}
			if (chosen.Count == 0)
			{
				LogLine("Nessun elemento selezionato.", Theme.TextDim);
				return;
			}
			List<string> paths = (from c in chosen
				where c.Type == Leftover.Kind.Cartella || c.Type == Leftover.Kind.File
				select c.Path).ToList();
			List<(int, string, string)> list3 = ((paths.Count <= 0) ? new List<(int, string, string)>() : (await Task.Run(() => ForcedRemoval.ProcessesUsing(paths))));
			List<(int, string, string)> list4 = list3;
			if (list4.Count > 0)
			{
				string text4 = string.Join("\n", from p in list4.Take(12)
					select $"  {p.Item2} (PID {p.Item1})") + ((list4.Count > 12) ? $"\n  ... e altri {list4.Count - 12}" : "");
				if (Confirm("Questi processi sono in esecuzione dalle cartelle da rimuovere:\n\n" + text4 + "\n\nChiuderli? Il lavoro non salvato in questi programmi andrà perso.\n(Se rispondi No, i file in uso " + (forced ? "verranno eliminati al prossimo riavvio)." : "non verranno rimossi).")))
				{
					foreach (var item4 in list4)
					{
						LogLine((ForcedRemoval.Kill(item4.Item1) ? "Processo chiuso: " : "Impossibile chiudere: ") + $"{item4.Item2} (PID {item4.Item1})", Theme.TextDim);
					}
				}
			}
			if (mode == UninstallMode.SoloResidui && withRp)
			{
				BeginStep("Punto di ripristino...");
				if (!(await EnsureRestorePoint("Prima di rimuovere i residui di " + app.Name + " (iSINAPSi PCXX1)")))
				{
					return;
				}
				rep.RestorePoint = "creato prima della rimozione dei residui";
			}
			BeginStep($"Backup e rimozione di {chosen.Count} elementi...");
			string text5 = (rep.Quarantine = Uninstaller.NewSession(app.Name));
			LogLine("Quarantena di questa rimozione: " + text5, Theme.TextDim);
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			foreach (Leftover item5 in chosen.OrderBy((Leftover x) => x.Type switch
			{
				Leftover.Kind.Servizio => 0, 
				Leftover.Kind.Driver => 0, 
				Leftover.Kind.Attivita => 1, 
				Leftover.Kind.Avvio => 2, 
				Leftover.Kind.Firewall => 2, 
				Leftover.Kind.Registro => 3, 
				_ => 4, 
			}))
			{
				num4++;
				SetProgress(num4 * 100 / chosen.Count, $"{num4}/{chosen.Count} {item5.TypeText}");
				string item = "rimosso";
				try
				{
					switch (item5.Type)
					{
					case Leftover.Kind.Registro:
					{
						string text6 = Uninstaller.ExportKey(text5, item5, num4, RunSync);
						Uninstaller.DeleteKey(item5);
						Uninstaller.RecordKey(text5, item5, text6);
						LogLine("Chiave eliminata (backup " + Path.GetFileName(text6) + "): " + item5.Path, Theme.Ok);
						break;
					}
					case Leftover.Kind.Servizio:
					case Leftover.Kind.Driver:
					{
						string text7 = Uninstaller.ExportKey(text5, item5, num4, RunSync);
						RunSync(ProcessRunner.Sys32("sc.exe"), "stop \"" + item5.Path + "\"");
						int num8 = RunSync(ProcessRunner.Sys32("sc.exe"), "delete \"" + item5.Path + "\"");
						if (num8 != 0)
						{
							throw new IOException("sc delete codice " + num8);
						}
						Uninstaller.RecordService(text5, item5, text7);
						LogLine(((item5.Type == Leftover.Kind.Driver) ? "Registrazione del driver eliminata" : "Servizio eliminato") + " (backup " + Path.GetFileName(text7) + "): " + item5.Path, Theme.Ok);
						break;
					}
					case Leftover.Kind.Attivita:
					{
						Uninstaller.BackupTask(text5, item5, num4);
						int num7 = RunSync(ProcessRunner.Sys32("schtasks.exe"), "/delete /tn \"" + item5.Path + "\" /f");
						if (num7 != 0)
						{
							throw new IOException("schtasks /delete codice " + num7);
						}
						LogLine("Attività eliminata (copia XML in quarantena): " + item5.Path, Theme.Ok);
						break;
					}
					case Leftover.Kind.Avvio:
					{
						string path2 = ForcedRemoval.RemoveValue(text5, item5, num4, RunSync);
						LogLine("Avvio automatico eliminato (backup " + Path.GetFileName(path2) + "): " + item5.Path, Theme.Ok);
						break;
					}
					case Leftover.Kind.Firewall:
					{
						string path = ForcedRemoval.RemoveFirewallRule(text5, item5, num4, RunSync);
						LogLine("Regola del firewall eliminata (backup " + Path.GetFileName(path) + "): " + item5.Path, Theme.Ok);
						break;
					}
					default:
						if (Uninstaller.IsProtectedPath(item5.Path) && item5.Type == Leftover.Kind.Cartella)
						{
							throw new IOException("percorso protetto");
						}
						if (forced)
						{
							int num6 = ForcedRemoval.ForceQuarantine(text5, item5, num4, RunSync);
							num5 += num6;
							if (num6 > 0)
							{
								item = "riavvio";
								LogLine($"Copiato in quarantena, {num6} elementi in uso eliminati al riavvio: " + item5.Path, Theme.Warn);
							}
							else
							{
								LogLine("Spostato in quarantena: " + item5.Path, Theme.Ok);
							}
						}
						else
						{
							Uninstaller.MoveToQuarantine(text5, item5, num4);
							LogLine("Spostato in quarantena: " + item5.Path, Theme.Ok);
						}
						break;
					}
					num2++;
				}
				catch (Exception ex2)
				{
					num3++;
					item = "non rimosso";
					LogLine("Non rimosso: " + item5.Path + " (" + ex2.Message + ")", Theme.Warn);
				}
				rep.Items.Add((item5.TypeText, item5.Path, item5.Label, item));
			}
			LogLine($"Rimozione completata: {num2} elementi rimossi, {num3} non rimossi" + ((num5 > 0) ? $", {num5} in uso eliminati al prossimo riavvio" : "") + ". Si possono ripristinare con Quarantena › Ripristina.", (num3 == 0) ? Theme.Ok : Theme.Warn);
			if (num3 > 0 && !forced)
			{
				LogLine("Per gli elementi non rimossi si può ripetere la disinstallazione: se il programma risulta ancora installato verrà proposta la rimozione forzata.", Theme.TextDim);
			}
			SaveRemovalReport(rep, forced, num5, num3);
			SetProgress(100, "Completato");
		}
	}

	private bool ConfirmForced(InstalledApp app, string why)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		return (int)MessageBox.Show((IWin32Window)(object)this, char.ToUpper(why[0]) + why.Substring(1) + ".\n\nVuoi la rimozione forzata di «" + app.Name + "»?\n\nVengono cercati file, cartelle, chiavi di registro, servizi, driver, attività pianificate, avvio automatico, collegamenti e regole del firewall del programma. Sceglierai tu cosa eliminare: «sicuro» è preselezionato, «condiviso o incerto» no.\n\nPrima di eliminare: backup .reg delle chiavi, copia dei file in quarantena (ripristinabile), chiusura dei processi del programma; i file bloccati vengono eliminati al prossimo riavvio.\n\nATTENZIONE: operazione eseguita sotto la tua responsabilità. Assicurati di avere un backup dei dati importanti prima di continuare.", "iSINAPSi PCXX1 Pro", (MessageBoxButtons)4, (MessageBoxIcon)48, (MessageBoxDefaultButton)256) == 6;
	}

	private void SaveRemovalReport(ClientReport.Removal rep, bool forced, int pending, int fail)
	{
		try
		{
			rep.Forced = forced;
			rep.PendingReboot = pending;
			ClientReport.Data data = new ClientReport.Data
			{
				Title = "Report di disinstallazione",
				Client = ClientName,
				Technician = Cfg.Tecnico,
				HidePcName = Cfg.OscuraNomePC,
				Outcome = ((fail == 0) ? "ok" : "avvisi"),
				RebootRequired = (pending > 0),
				Removal = rep
			};
			string text = ClientReport.Save(data, AppPaths.ReportDir);
			LogLine("Report per il cliente salvato: " + text, Theme.Ok);
			NotifyExport(text, "Report di disinstallazione salvato");
			InterventionLog.Append(ClientName, new Dictionary<string, object>
			{
				["data"] = DateTime.Now,
				["pc"] = (Cfg.OscuraNomePC ? "(oscurato)" : Environment.MachineName),
				["tecnico"] = Cfg.Tecnico,
				["profilo"] = "Disinstallazione: " + rep.App,
				["esito"] = data.Outcome,
				["report"] = text
			});
		}
		catch (Exception ex)
		{
			LogLine("Report non salvato: " + ex.Message, Theme.Warn);
		}
	}

	private Uninstaller.Session? PickSession(string title)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		//IL_00af: Expected O, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected O, but got Unknown
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Invalid comparison between Unknown and I4
		List<Uninstaller.Session> list = Uninstaller.Sessions();
		if (list.Count == 0)
		{
			LogLine("La quarantena è vuota.", Theme.TextDim);
			return null;
		}
		Form val = new Form
		{
			Text = title,
			StartPosition = (FormStartPosition)4,
			Size = new Size(720, 420),
			BackColor = Theme.BgApp,
			ForeColor = Theme.Text,
			Font = ((Control)this).Font
		};
		try
		{
			ListBox val2 = new ListBox
			{
				Dock = (DockStyle)5,
				BackColor = Theme.BgInput,
				ForeColor = Theme.Text,
				BorderStyle = (BorderStyle)0,
				Font = new Font("Consolas", 10f)
			};
			foreach (Uninstaller.Session item in list)
			{
				val2.Items.Add((object)item);
			}
			((ListControl)val2).SelectedIndex = 0;
			FlowLayoutPanel val3 = new FlowLayoutPanel
			{
				Dock = (DockStyle)2,
				Height = 50,
				FlowDirection = (FlowDirection)2,
				Padding = new Padding(8)
			};
			Button val4 = Theme.Button("Ripristina", 120, 32);
			val4.DialogResult = (DialogResult)1;
			Button val5 = Theme.Button("Annulla", 100, 32);
			val5.DialogResult = (DialogResult)2;
			((Control)val3).Controls.AddRange((Control[])(object)new Control[2]
			{
				(Control)val4,
				(Control)val5
			});
			((Control)val).Controls.Add((Control)(object)val2);
			((Control)val).Controls.Add((Control)(object)val3);
			val.AcceptButton = (IButtonControl)(object)val4;
			val.CancelButton = (IButtonControl)(object)val5;
			return ((int)val.ShowDialog((IWin32Window)(object)this) == 1) ? (val2.SelectedItem as Uninstaller.Session) : null;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private async Task OnQuarantineRestore()
	{
		Uninstaller.Session s = PickSession("Ripristina dalla quarantena");
		if (s == null || !Confirm("Ripristinare " + Path.GetFileName(s.Dir) + "?\n\nFile e cartelle tornano al loro posto (se il posto è libero), le chiavi vengono reimportate, servizi e attività ricreati. Il programma disinstallato non viene reinstallato."))
		{
			return;
		}
		LogHeader("Ripristino dalla quarantena: " + Path.GetFileName(s.Dir));
		foreach (string item in await Task.Run(() => Uninstaller.Restore(s, RunSync)))
		{
			LogLine("  " + item);
		}
		try
		{
			if (!Directory.EnumerateFiles(s.Dir, "*", SearchOption.AllDirectories).Any((string f) => !f.EndsWith("manifest.txt") && !f.EndsWith(".reg") && !f.EndsWith(".xml")))
			{
				LogLine("La sessione resta in quarantena (file .reg e .xml) finché non la svuoti.", Theme.TextDim);
			}
		}
		catch
		{
		}
	}

	private async Task OnQuarantineEmpty()
	{
		List<Uninstaller.Session> list = Uninstaller.Sessions();
		if (list.Count == 0)
		{
			LogLine("La quarantena è vuota.", Theme.TextDim);
			return;
		}
		long bytes = list.Sum((Uninstaller.Session x) => x.Bytes);
		if (!Confirm($"Svuotare la quarantena?\n\n{list.Count} rimozioni, {DiskSpace.Fmt(bytes)}.\n\nDopo non si potrà più ripristinare nulla di quanto rimosso."))
		{
			return;
		}
		LogHeader("Svuota quarantena");
		await WithSpaceReport("Svuota quarantena", async delegate
		{
			await Task.Run(delegate
			{
				foreach (Uninstaller.Session item in list)
				{
					try
					{
						Directory.Delete(item.Dir, recursive: true);
						LogLine("Eliminata: " + Path.GetFileName(item.Dir), Theme.Ok);
					}
					catch (Exception ex)
					{
						LogLine("Non eliminata: " + item.Dir + " (" + ex.Message + ")", Theme.Warn);
					}
				}
			});
		});
	}

	private Control BuildDriverPage()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Expected O, but got Unknown
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Expected O, but got Unknown
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		FlowLayoutPanel p = NewPage();
		Section(p, "DESTINAZIONE DEL BACKUP");
		FlowLayoutPanel val = new FlowLayoutPanel
		{
			AutoSize = true,
			WrapContents = false,
			Margin = new Padding(0, 2, 0, 2),
			BackColor = Theme.BgApp
		};
		_drvDir = Theme.Input(300);
		((Control)_drvDir).Margin = new Padding(0, 4, 6, 0);
		((Control)_drvDir).Text = Cfg.BackupDriverCartella;
		new ToolTip().SetToolTip((Control)(object)_drvDir, "Cartella locale, chiavetta USB, disco esterno o percorso di rete \\\\server\\condivisione\\cartella");
		((Control)_drvDir).Leave += delegate
		{
			SaveDriverPrefs();
		};
		Button val2 = Theme.Button("Sfoglia...", 104, 30);
		((Control)val2).Margin = new Padding(0, 2, 0, 0);
		((Control)val2).Click += delegate
		{
			BrowseDriverDir();
		};
		_lockable.Add((Control)(object)val2);
		_lockable.Add((Control)(object)_drvDir);
		((Control)val).Controls.Add((Control)(object)_drvDir);
		((Control)val).Controls.Add((Control)(object)val2);
		((Control)p).Controls.Add((Control)(object)val);
		_drvSpace = new Label
		{
			AutoSize = true,
			ForeColor = Theme.TextDim,
			Margin = new Padding(4, 2, 0, 2),
			Text = ""
		};
		((Control)p).Controls.Add((Control)(object)_drvSpace);
		_drvZip = Check(p, "Crea anche lo zip (sostituisce la cartella dopo la verifica)");
		_drvZip.Checked = Cfg.BackupDriverZip;
		_drvZip.CheckedChanged += delegate
		{
			SaveDriverPrefs();
			UpdateDriverSpace();
		};
		Note(p, "Prima di partire si controllano spazio libero e permessi di scrittura. Nella destinazione viene creata la sottocartella Driver_<PC>_<aaaammgg_hhmm> con i pacchetti, periferiche.csv, periferiche.html e LEGGIMI-RIPRISTINO.txt.");
		Section(p, "BACKUP");
		Tool(p, "Backup di tutti i driver", "pnputil /export-driver *: tutti i pacchetti driver di terze parti, elenco delle periferiche CSV e HTML, zip facoltativo", OnDriverBackup);
		FlowLayoutPanel val3 = new FlowLayoutPanel
		{
			AutoSize = true,
			WrapContents = false,
			Margin = new Padding(0, 4, 0, 2),
			BackColor = Theme.BgApp
		};
		ProgressPanel progressPanel = new ProgressPanel();
		((Control)progressPanel).Width = 406;
		((Control)progressPanel).Height = 58;
		((Control)progressPanel).Margin = new Padding(2, 2, 0, 0);
		_drvProg = progressPanel;
		((Control)_drvProg.Step).Text = "Nessun backup in corso.";
		((Control)_drvProg.Time).Text = "";
		((Control)_drvProg.Time).Width = 150;
		_drvBar = _drvProg.Bar;
		_drvPct = _drvProg.Step;
		_drvClock = _drvProg.Time;
		((Control)val3).Controls.Add((Control)(object)_drvProg);
		((Control)p).Controls.Add((Control)(object)val3);
		_drvOpen = Theme.Button("Apri la cartella del backup", 230, 32);
		((Control)_drvOpen).Margin = new Padding(0, 4, 0, 4);
		((Control)_drvOpen).Enabled = false;
		((Control)_drvOpen).Click += delegate
		{
			if (_drvLast.Length > 0)
			{
				SpaceUi.ShowInExplorer(_drvLast);
			}
		};
		((Control)p).Controls.Add((Control)(object)_drvOpen);
		Section(p, "RIPRISTINO ED ELENCO");
		Tool(p, "Ripristina driver da backup...", "pnputil /add-driver *.inf /subdirs /install da uno zip o da una cartella di backup, dopo un punto di ripristino", OnDriverRestore, danger: true);
		Tool(p, "Elenco periferiche e driver (CSV)", "Periferica, classe, produttore, versione, data, INF, firma (WMI Win32_PnPSignedDriver), sola lettura", OnDriverList);
		Note(p, "Usare il ripristino solo con backup dello stesso PC o di hardware identico. Mai rimozione di driver, mai opzioni forzate.");
		((Control)p).VisibleChanged += delegate
		{
			if (((Control)p).Visible)
			{
				UpdateDriverSpace();
			}
		};
		return (Control)(object)p;
	}

	private void BrowseDriverDir()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		FolderBrowserDialog val = new FolderBrowserDialog
		{
			Description = "Cartella di destinazione del backup dei driver (chiavetta, disco esterno o cartella di rete)",
			ShowNewFolderButton = true
		};
		try
		{
			try
			{
				if (Directory.Exists(((Control)_drvDir).Text))
				{
					val.SelectedPath = ((Control)_drvDir).Text;
				}
			}
			catch
			{
			}
			if ((int)((CommonDialog)val).ShowDialog((IWin32Window)(object)this) != 1)
			{
				return;
			}
			((Control)_drvDir).Text = val.SelectedPath;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		SaveDriverPrefs();
		UpdateDriverSpace();
	}

	private void SaveDriverPrefs()
	{
		Settings cfg = Cfg;
		TextBox? drvDir = _drvDir;
		cfg.BackupDriverCartella = Settings.Clean(((drvDir != null) ? ((Control)drvDir).Text : null) ?? "", 260);
		Settings cfg2 = Cfg;
		CheckBox? drvZip = _drvZip;
		cfg2.BackupDriverZip = drvZip == null || drvZip.Checked;
		Cfg.Save();
	}

	private void UpdateDriverSpace()
	{
		if (_drvSpace == null || _drvDir == null)
		{
			return;
		}
		string path = ((Control)_drvDir).Text.Trim();
		string text = DriverBackup.ValidateTarget(path);
		if (text.Length > 0)
		{
			((Control)_drvSpace).Text = text;
			((Control)_drvSpace).ForeColor = Theme.TextDim;
			return;
		}
		long num = DriverBackup.FreeBytes(path);
		int packages = DriverBackup.ThirdPartyPackages();
		CheckBox? drvZip = _drvZip;
		long num2 = DriverBackup.EstimateNeed(packages, drvZip == null || drvZip.Checked);
		if (num < 0)
		{
			((Control)_drvSpace).Text = "Spazio libero non leggibile (cartella inesistente o non raggiungibile).";
			((Control)_drvSpace).ForeColor = Theme.Warn;
			return;
		}
		bool flag = DriverBackup.CheckSpace(num, num2).Length == 0;
		((Control)_drvSpace).Text = "Libero: " + HardwareInfo.Bytes(num) + " · necessari circa " + HardwareInfo.Bytes(num2) + " (stima prudente)" + (flag ? "" : " · INSUFFICIENTE");
		((Control)_drvSpace).ForeColor = (flag ? Theme.Ok : Theme.Err);
	}

	private void DriverProgress(string? final)
	{
		if (_drvBar != null && _drvProgress != null)
		{
			int num = ((final == null) ? _drvProgress.Percent(Volatile.Read(ref _drvUnits)) : (final.StartsWith("Completato", StringComparison.Ordinal) ? _drvProgress.Complete() : _drvProgress.Last));
			if (num > _drvBar.Value || final != null)
			{
				_drvBar.Value = Math.Min(100, Math.Max(0, num));
			}
			((Control)_drvPct).Text = ((final == null) ? ("Backup dei driver in corso · " + num + " %") : ("Backup dei driver · " + num + " %"));
			((Control)_drvClock).Text = final ?? ("Tempo trascorso " + ScanProgress.Clock(_drvSw.Elapsed));
			((Control)_drvClock).ForeColor = ((final == null) ? Theme.TextDim : (final.StartsWith("Completato", StringComparison.Ordinal) ? Theme.Ok : Theme.Warn));
		}
	}

	private void SetDriverUnits(int u)
	{
		if (u > Volatile.Read(ref _drvUnits))
		{
			Volatile.Write(ref _drvUnits, Math.Min(100, u));
		}
	}

	private async Task OnDriverList()
	{
		LogHeader("Elenco periferiche e driver (sola lettura)");
		BeginStep("Lettura delle periferiche...");
		List<DriverBackup.Device> list = await Task.Run(() => DriverBackup.ListDevices());
		string text = Path.Combine(AppPaths.ReportDir, string.Format("{0}_Periferiche_{1}_{2:yyyyMMdd_HHmmss}.csv", "PCXX1", InterventionLog.SafeFileName(Environment.MachineName), DateTime.Now));
		CsvText.SaveCsv(text, DriverBackup.DevicesCsv(list));
		GeneratedFiles.Register(text);
		foreach (IGrouping<string, DriverBackup.Device> item in from d in list
			group d by d.Class)
		{
			LogLine($"  {item.Key,-18} {item.Count(),4} periferiche" + (item.Any((DriverBackup.Device d) => !d.Inbox) ? $" ({item.Count((DriverBackup.Device d) => !d.Inbox)} con driver di terze parti)" : ""), Theme.TextDim);
		}
		LogLine($"{list.Count} periferiche, {list.Count((DriverBackup.Device d) => !d.Inbox)} con driver di terze parti, {list.Count((DriverBackup.Device d) => !d.Signed)} non firmati. Elenco: {text}", Theme.Ok);
		NotifyExport(text, "Elenco periferiche salvato");
	}

	private async Task OnDriverBackup()
	{
		SaveDriverPrefs();
		string text = ((Control)_drvDir).Text.Trim();
		bool @checked = _drvZip.Checked;
		LogHeader("Backup di tutti i driver");
		string text2 = DriverBackup.ValidateTarget(text);
		if (text2.Length == 0 && !Directory.Exists(text))
		{
			text2 = "La cartella di destinazione non esiste o non è raggiungibile: " + text;
		}
		int num = DriverBackup.ThirdPartyPackages();
		long need = DriverBackup.EstimateNeed(num, @checked);
		if (text2.Length == 0)
		{
			text2 = DriverBackup.CheckSpace(DriverBackup.FreeBytes(text), need);
		}
		if (text2.Length > 0)
		{
			_opFailed = true;
			LogLine(text2, Theme.Err);
			UpdateDriverSpace();
			return;
		}
		_drvLast = "";
		((Control)_drvOpen).Enabled = false;
		_drvBar.Value = 0;
		_drvUnits = 0;
		_drvProgress = new ScanProgress
		{
			Mode = ScanProgress.Basis.PreCount,
			Total = 100L
		};
		_drvSw.Restart();
		if (_drvTimer == null)
		{
			_drvTimer = new Timer
			{
				Interval = 100
			};
		}
		_drvTimer.Tick -= DriverTick;
		_drvTimer.Tick += DriverTick;
		_drvTimer.Start();
		string text3;
		try
		{
			text3 = await DriverBackupCore(text, @checked, num);
		}
		catch (Exception ex)
		{
			_opFailed = true;
			LogLine("Backup non riuscito: " + ex.Message, Theme.Err);
			text3 = ScanProgress.Final(cancelled: false, error: true, _drvSw.Elapsed);
		}
		finally
		{
			_drvTimer.Stop();
			_drvSw.Stop();
		}
		if (_runner.CancelRequested && !text3.StartsWith("Interrotto", StringComparison.Ordinal))
		{
			text3 = ScanProgress.Final(cancelled: true, error: false, _drvSw.Elapsed);
		}
		DriverProgress(text3);
		LogLine(text3, text3.StartsWith("Completato", StringComparison.Ordinal) ? Theme.Ok : Theme.Warn);
		UpdateDriverSpace();
	}

	private void DriverTick(object? s, EventArgs e)
	{
		DriverProgress(null);
	}

	private async Task<string> DriverBackupCore(string dest, bool zip, int expected)
	{
		DateTime now = DateTime.Now;
		string folder = Path.Combine(dest, DriverBackup.BaseName(Environment.MachineName, now));
		Steps(zip ? 4 : 3);
		BeginStep("Elenco delle periferiche...");
		List<DriverBackup.Device> devs = await Task.Run(delegate
		{
			try
			{
				return DriverBackup.ListDevices();
			}
			catch
			{
				return new List<DriverBackup.Device>();
			}
		});
		SetDriverUnits(3);
		try
		{
			Directory.CreateDirectory(folder);
			CsvText.SaveCsv(Path.Combine(folder, "periferiche.csv"), DriverBackup.DevicesCsv(devs));
			File.WriteAllText(Path.Combine(folder, "periferiche.html"), DriverBackup.DevicesHtml(devs, Environment.MachineName, now), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
		}
		catch (Exception ex) when (ex is UnauthorizedAccessException || ex is IOException || ex is SecurityException)
		{
			_opFailed = true;
			LogLine("Impossibile scrivere nella destinazione (permessi o supporto protetto da scrittura): " + ex.Message, Theme.Err);
			return ScanProgress.Final(cancelled: false, error: true, _drvSw.Elapsed);
		}
		SetDriverUnits(6);
		BeginStep("Esportazione dei pacchetti driver (pnputil)...");
		AllowCancel();
		HashSet<string> seen = new HashSet<string>();
		LogLine("> pnputil.exe " + DriverBackup.ExportArgs(folder), Theme.Cmd);
		int num = await _runner.RunAsync(DriverBackup.PnpUtil, DriverBackup.ExportArgs(folder), ProcessRunner.Oem, delegate(string line)
		{
			OnProcessLine(line);
			string text = DriverBackup.ExportedPackage(line);
			if (text != null)
			{
				lock (seen)
				{
					seen.Add(text);
					SetDriverUnits(6 + (int)(82.0 * (double)seen.Count / (double)Math.Max(1, expected)));
				}
			}
		});
		LogExit(num);
		if (_runner.CancelRequested)
		{
			LogLine("Backup interrotto: la cartella parziale resta in " + folder, Theme.Warn);
			return ScanProgress.Final(cancelled: true, error: false, _drvSw.Elapsed);
		}
		int packages = DriverBackup.CountPackages(folder);
		if (packages == 0)
		{
			_opFailed = true;
			LogLine($"Nessun pacchetto esportato (codice {num}). Il backup richiede Windows 10 1607 o successivo e i privilegi di amministratore.", Theme.Err);
			return ScanProgress.Final(cancelled: false, error: true, _drvSw.Elapsed);
		}
		File.WriteAllText(Path.Combine(folder, "LEGGIMI-RIPRISTINO.txt"), DriverBackup.RestoreReadme(Environment.MachineName, now, devs.Count, packages), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
		SetDriverUnits(88);
		string result = folder;
		if (zip)
		{
			BeginStep("Creazione dello zip...");
			try
			{
				result = await Task.Run(() => DriverBackup.Zip(folder, delegate(long d, long t)
				{
					SetDriverUnits(88 + (int)(11.0 * (double)d / (double)Math.Max(1L, t)));
				}));
			}
			catch (Exception ex2)
			{
				_opFailed = true;
				LogLine("Zip non creato (la cartella resta disponibile): " + ex2.Message, Theme.Err);
			}
		}
		long num2 = (File.Exists(result) ? new FileInfo(result).Length : SafeDirSize(result));
		LogLine($"Backup completato: {packages} pacchetti driver, {devs.Count} periferiche elencate (CSV e HTML), {HardwareInfo.Bytes(num2)}.", Theme.Ok);
		LogLine("Percorso: " + result, Theme.Ok);
		FileOpLog.Note("Backup driver (pnputil)", result, packages, num2, 0);
		_drvLast = result;
		((Control)_drvOpen).Enabled = true;
		if (result.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
		{
			NotifyExport(result, "Backup dei driver (zip) creato");
		}
		return ScanProgress.Final(cancelled: false, error: false, _drvSw.Elapsed);
	}

	private static long SafeDirSize(string dir)
	{
		try
		{
			return Directory.GetFiles(dir, "*", SearchOption.AllDirectories).Sum((string f) => new FileInfo(f).Length);
		}
		catch
		{
			return 0L;
		}
	}

	private async Task OnDriverRestore()
	{
		OpenFileDialog val = new OpenFileDialog
		{
			Title = "Scegli lo zip di backup dei driver oppure un file .inf nella cartella di backup",
			Filter = "Backup driver (*.zip;*.inf;LEGGIMI-RIPRISTINO.txt)|*.zip;*.inf;LEGGIMI-RIPRISTINO.txt",
			InitialDirectory = (Directory.Exists(Cfg.BackupDriverCartella) ? Cfg.BackupDriverCartella : AppPaths.ReportDir)
		};
		string pick;
		try
		{
			if ((int)((CommonDialog)val).ShowDialog((IWin32Window)(object)this) != 1)
			{
				return;
			}
			pick = ((FileDialog)val).FileName;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		LogHeader("Ripristino dei driver da backup");
		Steps(3);
		string folder = Path.GetDirectoryName(pick);
		if (pick.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
		{
			BeginStep("Estrazione dello zip accanto al file...");
			try
			{
				folder = await Task.Run(() => DriverBackup.Extract(pick));
			}
			catch (Exception ex)
			{
				_opFailed = true;
				LogLine("Impossibile estrarre lo zip: " + ex.Message, Theme.Err);
				return;
			}
		}
		int packages = DriverBackup.CountPackages(folder);
		if (packages == 0)
		{
			_opFailed = true;
			LogLine("Nessun file .inf trovato in " + folder, Theme.Err);
			return;
		}
		string path = Path.Combine(folder, "LEGGIMI-RIPRISTINO.txt");
		string arg = (File.Exists(path) ? (File.ReadLines(path).Skip(1).FirstOrDefault() ?? "") : "origine sconosciuta");
		if (!Confirm($"Installare {packages} pacchetti driver da:\n{folder}\n\n{arg}\n\nVerrà creato prima un punto di ripristino, poi:\npnputil /add-driver \"*.inf\" /subdirs /install\n\nUsare solo backup dello stesso PC o di hardware identico."))
		{
			return;
		}
		BeginStep("Punto di ripristino...");
		if (await EnsureRestorePoint("Prima del ripristino dei driver (iSINAPSi PCXX1)"))
		{
			BeginStep("Installazione dei driver (pnputil)...");
			int num = await RunProcess(DriverBackup.PnpUtil, DriverBackup.RestoreArgs(folder), ProcessRunner.Oem);
			switch (num)
			{
			case 3010:
				LogLine("Riavviare il PC per completare l'installazione dei driver.", Theme.Warn);
				break;
			default:
				LogLine("pnputil ha segnalato errori per alcuni pacchetti (codice " + num + "): i driver già presenti o non adatti a questo hardware vengono saltati.", Theme.Warn);
				break;
			case 0:
				break;
			}
			FileOpLog.Note("Ripristino driver (pnputil)", folder, packages, 0L, (num != 0 && num != 3010) ? 1 : 0);
		}
	}

	private void BuildBsodSection(FlowLayoutPanel p)
	{
		Section(p, "BSOD E ARRESTI IMPREVISTI");
		Tool(p, "Analizza BSOD e minidump", "Codici di arresto spiegati, driver presenti nei minidump, eventi BugCheck 1001 e Kernel-Power 41 degli ultimi 90 giorni (sola lettura)", OnBsod);
	}

	private async Task OnBsod()
	{
		LogHeader("BSOD e arresti imprevisti (sola lettura)");
		Steps(2);
		BeginStep("Lettura dei minidump...");
		List<Bsod.Dump> dumps = await Task.Run(() => Bsod.ReadDumps());
		BeginStep("Lettura del registro eventi...");
		List<(DateTime, int, string)> list = await Task.Run(() => Bsod.ReadEvents());
		if (dumps.Count == 0)
		{
			LogLine("Nessun file di dump in %SystemRoot%\\Minidump né MEMORY.DMP.", Theme.Ok);
		}
		foreach (Bsod.Dump item in dumps)
		{
			LogLine($"{item.When:dd/MM/yyyy HH:mm}  {Path.GetFileName(item.File)}  ({HardwareInfo.Bytes(item.Size)})", item.Valid ? Theme.Warn : Theme.TextDim);
			if (!item.Valid)
			{
				LogLine("    " + ((item.Error.Length > 0) ? item.Error : "non leggibile"), Theme.TextDim);
				continue;
			}
			LogLine("    " + Bsod.Describe(item.Code), Theme.Text);
			LogLine("    parametri: " + string.Join(" ", item.Params.Select((ulong x) => "0x" + x.ToString("X"))), Theme.TextDim);
			List<string> list2 = Bsod.Suspects(item.Drivers);
			if (list2.Count > 0)
			{
				LogLine("    driver non di base presenti nel dump (indizio, non diagnosi): " + string.Join(", ", list2.Take(12)), Theme.TextDim);
			}
		}
		IGrouping<uint, Bsod.Dump> grouping = (from d in dumps
			where d.Valid
			group d by d.Code into g
			orderby g.Count() descending
			select g).FirstOrDefault();
		if (grouping != null && grouping.Count() > 1)
		{
			LogLine($"Codice più frequente: {Bsod.Describe(grouping.Key)} ({grouping.Count()} volte).", Theme.Warn);
		}
		LogLine((list.Count == 0) ? "Nessun evento BugCheck o Kernel-Power 41 negli ultimi 90 giorni." : $"Eventi degli ultimi 90 giorni: {list.Count}", (list.Count == 0) ? Theme.Ok : Theme.Warn);
		foreach (var (dateTime, num, arg) in list.Take(20))
		{
			LogLine($"  {dateTime:dd/MM/yyyy HH:mm}  [{num}] {arg}", Theme.TextDim);
		}
		LogLine("Per individuare con certezza il modulo responsabile: WinDbg (Microsoft Store) › !analyze -v sul minidump. «Salva PDF» del registro per il report.", Theme.TextDim);
	}

	private void BuildHardwareSection(FlowLayoutPanel p)
	{
		Section(p, "HARDWARE");
		Tool(p, "Stato hardware (sensori senza driver)...", "CPU, memoria, GPU, temperature ACPI, salute e temperatura dei dischi, batteria: solo WMI e API di Windows, aggiornamento ogni 5 s mentre la finestra è aperta", OnHardware);
		Note(p, "Nessun driver aggiuntivo: alcune temperature possono mancare. Ventole e tensioni complete richiedono un driver kernel di terze parti e non sono incluse.");
	}

	private Task OnHardware()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		LogHeader("Stato hardware (sensori senza driver)");
		HardwareForm hardwareForm = new HardwareForm(delegate(string t, Color c)
		{
			LogLine(t, c);
		}, LoadLogo());
		try
		{
			((Form)hardwareForm).ShowDialog((IWin32Window)(object)this);
		}
		finally
		{
			((IDisposable)(object)hardwareForm)?.Dispose();
		}
		return Task.CompletedTask;
	}

	private void BuildManutenzioneSection(FlowLayoutPanel p)
	{
		Section(p, "MANUTENZIONE DELL'APP");
		Tool(p, "Elimina report, log e backup dell'app", "Elenca e, dopo conferma, elimina solo i file creati da iSINAPSi PCXX1 (report, registri, backup, rapporti di errore)", OnCleanAppFiles, danger: true);
		Tool(p, "Rimuovi tracce da questo PC", "Elimina la cartella " + AppPaths.ProgramDataRoot + " (script estratti e dati) creata dall'edizione Portable", OnRemoveTraces, danger: true);
		Note(p, "Vengono eliminati solo i file creati dall'app: nelle sue cartelle per nome, altrove (Desktop, \"Salva log\") solo se registrati alla creazione e non modificati. I file dell'utente non vengono mai toccati.");
	}

	internal static string FmtBytes(long bytes)
	{
		if (bytes >= 1073741824)
		{
			return $"{(double)bytes / 1073741824.0:N2} GB";
		}
		if (bytes >= 1048576)
		{
			return $"{(double)bytes / 1048576.0:N1} MB";
		}
		if (bytes >= 1024)
		{
			return $"{(double)bytes / 1024.0:N0} KB";
		}
		return $"{bytes} byte";
	}

	private async Task OnCleanAppFiles()
	{
		string[] array = ManuHelp.RemoveLegacyLeftovers();
		foreach (string text in array)
		{
			LogLine("Rimosso residuo di ManuHelp delle versioni precedenti: " + text, Theme.TextDim);
		}
		LogHeader("Eliminazione di report, log e backup dell'app");
		Steps(2);
		BeginStep("Ricerca dei file generati dall'app...");
		List<string> untracked = new List<string>();
		List<GeneratedFiles.Item> items = await Task.Run(() => GeneratedFiles.Collect(out untracked));
		LogLine("Cartella dati: " + AppPaths.DataDir, Theme.TextDim);
		List<IGrouping<string, GeneratedFiles.Item>> list = (from i in items
			group i by i.Category into g
			orderby g.Key
			select g).ToList();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (IGrouping<string, GeneratedFiles.Item> item in list)
		{
			string text2 = $"{item.Key}: {item.Count()} file, {FmtBytes(item.Sum((GeneratedFiles.Item i) => i.Size))}";
			stringBuilder.AppendLine("• " + text2);
			LogLine("  " + text2);
		}
		if (untracked.Count > 0)
		{
			LogLine($"  Report sul Desktop non registrati o modificati (creati da versioni precedenti alla 1.1.4 o modificati): {untracked.Count} - NON vengono eliminati.", Theme.TextDim);
		}
		if (items.Count == 0)
		{
			SetProgress(100, "Nessun file da eliminare");
			LogLine("Nessun file generato dall'app da eliminare.", Theme.Ok);
			return;
		}
		long bytes = items.Sum((GeneratedFiles.Item i) => i.Size);
		if (!Confirm($"Eliminare {items.Count} file generati dall'app ({FmtBytes(bytes)})?\n\n{stringBuilder}\n" + "Vengono eliminati solo file creati da iSINAPSi PCXX1. " + ((untracked.Count > 0) ? $"{untracked.Count} report sul Desktop non registrati o modificati restano dove sono.\n" : "") + "Il backup del file hosts nella cartella di sistema (hosts.pcxx1_*.bak) non viene toccato.\n\nL'operazione non è reversibile."))
		{
			SetProgress(100, "Annullato");
			return;
		}
		BeginStep("Eliminazione dei file...");
		int done = 0;
		long freed = 0L;
		List<string> errors = new List<string>();
		for (int j = 0; j < items.Count; j += 25)
		{
			List<GeneratedFiles.Item> part = items.Skip(j).Take(25).ToList();
			(int, long, List<string>) tuple = await Task.Run(() => GeneratedFiles.Delete(part));
			done += tuple.Item1;
			freed += tuple.Item2;
			errors.AddRange(tuple.Item3);
			int num = Math.Min(items.Count, j + 25);
			SetProgress(num * 100 / items.Count, $"Eliminazione file {num}/{items.Count}");
		}
		foreach (string item2 in errors)
		{
			LogLine("  Non eliminato: " + item2, Theme.Warn);
		}
		FileLog.Write($"Eliminati {done} file generati dall'app, spazio liberato {freed} byte");
		LogLine($"Eliminati {done} file su {items.Count}. Spazio liberato: {FmtBytes(freed)}.", (done == items.Count) ? Theme.Ok : Theme.Warn);
		if (errors.Count > 0)
		{
			_opFailed = true;
		}
	}

	private static bool InstalledEditionPresent()
	{
		RegistryView[] array = new RegistryView[2]
		{
			RegistryView.Registry64,
			RegistryView.Registry32
		};
		foreach (RegistryView view in array)
		{
			try
			{
				using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view).OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\iSINAPSi-PCXX1-Pro");
				if (registryKey != null)
				{
					return true;
				}
			}
			catch
			{
			}
		}
		return false;
	}

	private static bool ScheduledTaskExists(string name)
	{
		try
		{
			using Process process = Process.Start(new ProcessStartInfo(ProcessRunner.Sys32("schtasks.exe"), "/Query /TN \"" + name + "\"")
			{
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true
			});
			process.StandardOutput.ReadToEnd();
			process.StandardError.ReadToEnd();
			if (!process.WaitForExit(15000))
			{
				return false;
			}
			return process.ExitCode == 0;
		}
		catch
		{
			return false;
		}
	}

	private static bool IsReparse(string path)
	{
		try
		{
			return (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0;
		}
		catch
		{
			return false;
		}
	}

	private static long TreeSize(string dir, ref int files)
	{
		long num = 0L;
		try
		{
			string[] files2 = Directory.GetFiles(dir);
			foreach (string fileName in files2)
			{
				try
				{
					num += new FileInfo(fileName).Length;
					files++;
				}
				catch
				{
				}
			}
			files2 = Directory.GetDirectories(dir);
			foreach (string text in files2)
			{
				if (!IsReparse(text))
				{
					num += TreeSize(text, ref files);
				}
			}
		}
		catch
		{
		}
		return num;
	}

	private static void DeleteTree(string dir, ref int files, ref long bytes, List<string> errors, Action<int> onFile)
	{
		if (IsReparse(dir))
		{
			try
			{
				Directory.Delete(dir, recursive: false);
				return;
			}
			catch (Exception ex)
			{
				errors.Add(dir + ": " + ex.Message);
				return;
			}
		}
		string[] array = Array.Empty<string>();
		string[] array2 = Array.Empty<string>();
		try
		{
			array = Directory.GetFiles(dir);
			array2 = Directory.GetDirectories(dir);
		}
		catch (Exception ex2)
		{
			errors.Add(dir + ": " + ex2.Message);
		}
		string[] array3 = array;
		foreach (string text in array3)
		{
			try
			{
				long length = new FileInfo(text).Length;
				File.SetAttributes(text, FileAttributes.Normal);
				File.Delete(text);
				files++;
				bytes += length;
				onFile(files);
			}
			catch (Exception ex3)
			{
				errors.Add(text + ": " + ex3.Message);
			}
		}
		array3 = array2;
		for (int i = 0; i < array3.Length; i++)
		{
			DeleteTree(array3[i], ref files, ref bytes, errors, onFile);
		}
		try
		{
			Directory.Delete(dir, recursive: false);
		}
		catch (Exception ex4)
		{
			errors.Add(dir + ": " + ex4.Message);
		}
	}

	private async Task OnRemoveTraces()
	{
		LogHeader("Rimozione delle tracce dell'edizione Portable");
		Steps(3);
		BeginStep("Analisi delle cartelle create su questo PC...");
		bool installed = InstalledEditionPresent();
		List<string> targets = new List<string>();
		if (installed)
		{
			targets.Add(AppPaths.BinDir);
			LogLine("È installata anche l'edizione Setup: viene rimossa solo la cartella bin (ricreata quando serve); log e report dell'edizione installata restano.", Theme.Warn);
		}
		else
		{
			targets.Add(AppPaths.ProgramDataRoot);
		}
		string item = Path.Combine(Path.GetTempPath(), "PCTOOLS-iSINAPSi");
		targets.Add(item);
		string dataNearExe = Path.Combine(AppPaths.ExeDir, "iSINAPSi-PCXX1-Pro-Dati");
		if (await Task.Run(() => ScheduledTaskExists("\\iSINAPSi\\BloccoWU") || ScheduledTaskExists("\\ELECTROSYSTEM\\BloccoWU")))
		{
			LogLine("Il blocco di Windows Update risulta attivo (attività BloccoWU): \"Rimuovi tracce\" non lo annulla e non tocca C:\\ProgramData\\BloccoWU.", Theme.Warn);
			if ((int)MessageBox.Show((IWin32Window)(object)this, "Il blocco di Windows Update è attivo su questo PC.\n\n\"Rimuovi tracce\" non lo annulla: per ripristinare gli aggiornamenti usa prima Windows Update › \"Ripristina Windows Update\".\n\nContinuare comunque con la rimozione delle tracce (il blocco resterà attivo)?", "Rimuovi tracce - iSINAPSi PCXX1 Pro", (MessageBoxButtons)4, (MessageBoxIcon)48, (MessageBoxDefaultButton)256) != 6)
			{
				SetProgress(100, "Annullato");
				return;
			}
		}
		if (!installed && Uninstaller.Sessions().Count > 0 && (int)MessageBox.Show((IWin32Window)(object)this, "La quarantena della Disinstallazione completa non è vuota: rimuovendo le tracce viene eliminata e non si potrà più ripristinare quanto rimosso.\n\nContinuare?", "Rimuovi tracce - iSINAPSi PCXX1 Pro", (MessageBoxButtons)4, (MessageBoxIcon)48, (MessageBoxDefaultButton)256) != 6)
		{
			SetProgress(100, "Annullato");
			return;
		}
		List<string> existing = targets.Where(Directory.Exists).ToList();
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		long num2 = 0L;
		foreach (string item2 in existing)
		{
			if (IsReparse(item2))
			{
				LogLine("Saltata (collegamento): " + item2, Theme.Warn);
				continue;
			}
			int files = 0;
			long num3 = TreeSize(item2, ref files);
			num += files;
			num2 += num3;
			stringBuilder.AppendLine($"• {item2}  ({files} file, {FmtBytes(num3)})");
			LogLine($"  {item2}: {files} file, {FmtBytes(num3)}");
		}
		if (Directory.Exists(dataNearExe) && !IsReparse(dataNearExe))
		{
			int files2 = 0;
			long num4 = TreeSize(dataNearExe, ref files2);
			if ((int)MessageBox.Show((IWin32Window)(object)this, $"Eliminare anche la cartella dati della Portable accanto al programma?\n\n{dataNearExe}\n({files2} file, {FmtBytes(num4)}: report, registri, backup)\n\nScegli No per conservarla (consigliato se contiene report da consegnare).", "Rimuovi tracce - iSINAPSi PCXX1 Pro", (MessageBoxButtons)4, (MessageBoxIcon)32, (MessageBoxDefaultButton)256) == 6)
			{
				existing.Add(dataNearExe);
				num += files2;
				num2 += num4;
				stringBuilder.AppendLine($"• {dataNearExe}  ({files2} file, {FmtBytes(num4)})");
			}
		}
		existing = existing.Where((string t) => !IsReparse(t)).ToList();
		if (existing.Count == 0)
		{
			SetProgress(100, "Nessuna traccia");
			LogLine("Nessuna cartella dell'app da rimuovere su questo PC.", Theme.Ok);
			return;
		}
		if (!Confirm(string.Format("Rimuovere le tracce di {0} da questo PC?\n\n{1}\nTotale: {2} file, {3}.\n\n", "iSINAPSi PCXX1", stringBuilder, num, FmtBytes(num2)) + "Non vengono toccati: i backup hosts.pcxx1_*.bak nella cartella di sistema, C:\\ProgramData\\BloccoWU, i report salvati sul Desktop e le tracce che Windows registra da sé (es. Prefetch, cronologia esecuzioni).\n\nDopo la rimozione chiudi l'app: ogni nuova operazione ricreerebbe la cartella."))
		{
			SetProgress(100, "Annullato");
			return;
		}
		BeginStep("Eliminazione delle cartelle...");
		if (existing.Any((string t) => (AppPaths.LogDir + "\\").StartsWith(t.TrimEnd(new char[1] { '\\' }) + "\\", StringComparison.OrdinalIgnoreCase)))
		{
			FileLog.Suspended = true;
		}
		int done = 0;
		long freed = 0L;
		List<string> errors = new List<string>();
		int total = Math.Max(1, num);
		Progress<int> progress = new Progress<int>(delegate(int n)
		{
			SetProgress(Math.Min(100, n * 100 / total), $"Eliminazione file {Math.Min(n, total)}/{total}");
		});
		IProgress<int> rep = progress;
		await Task.Run(delegate
		{
			int files3 = 0;
			long bytes = 0L;
			int last = 0;
			foreach (string item3 in existing)
			{
				DeleteTree(item3, ref files3, ref bytes, errors, delegate(int n)
				{
					if (n - last >= 20)
					{
						last = n;
						rep.Report(n);
					}
				});
			}
			done = files3;
			freed = bytes;
		});
		BeginStep("Verifica...");
		foreach (string item4 in errors.Take(20))
		{
			LogLine("  Non eliminato: " + item4, Theme.Warn);
		}
		if (errors.Count > 20)
		{
			LogLine($"  ... e altri {errors.Count - 20} elementi non eliminati.", Theme.Warn);
		}
		List<string> list = existing.Where(Directory.Exists).ToList();
		foreach (string item5 in list)
		{
			LogLine("  Cartella ancora presente: " + item5, Theme.Warn);
		}
		LogLine($"Eliminati {done} file, spazio liberato: {FmtBytes(freed)}.", (list.Count == 0) ? Theme.Ok : Theme.Warn);
		if (list.Count > 0)
		{
			_opFailed = true;
		}
		LogLine(FileLog.Suspended ? "Registro su file sospeso per non ricreare le cartelle. Chiudi ora l'app." : "Chiudi ora l'app per non ricreare le cartelle.", Theme.Warn);
		SetProgress(100, "Tracce rimosse");
	}

	private bool? AskShowPcName()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		DialogResult val = MessageBox.Show((IWin32Window)(object)this, "Mostrare il nome del PC (" + Environment.MachineName + ") nell'intestazione del PDF?\n\nSì = nome visibile\nNo = nome del PC, utente e dominio oscurati anche nel testo", "iSINAPSi PCXX1 Pro", (MessageBoxButtons)3, (MessageBoxIcon)32, (MessageBoxDefaultButton)0);
		if ((int)val == 2)
		{
			return null;
		}
		return (int)val == 6;
	}

	private bool WritePdf(string file, string title, IEnumerable<string> lines, bool showPc, bool landscape = false, float fontSize = 8.5f)
	{
		try
		{
			PdfReport obj = new PdfReport
			{
				Title = (showPc ? title : Diagnostics.MaskIdentity(title)),
				PcName = (showPc ? Environment.MachineName : null),
				Landscape = landscape,
				FontSize = fontSize,
				Logo = LoadLogo()
			};
			IEnumerable<string> lines2;
			if (!showPc)
			{
				lines2 = lines.Select(Diagnostics.MaskIdentity);
			}
			else
			{
				lines2 = lines;
			}
			obj.AddRange(lines2);
			obj.Save(file);
			GeneratedFiles.Register(file);
			return true;
		}
		catch (Exception ex)
		{
			LogLine("Impossibile creare il PDF: " + ex.Message, Theme.Err);
			FileLog.Write("PDF non creato (" + file + "): " + ex);
			return false;
		}
	}

	private void OnSaveLogPdf(object? sender, EventArgs e)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Invalid comparison between Unknown and I4
		if (((TextBoxBase)_log).TextLength == 0)
		{
			LogLine("Il registro è vuoto: niente da salvare.", Theme.Warn);
			return;
		}
		bool? flag = AskShowPcName();
		if (!flag.HasValue)
		{
			return;
		}
		string arg = (flag.Value ? (Environment.MachineName + "_") : "");
		SaveFileDialog val = new SaveFileDialog
		{
			Filter = "Documento PDF (*.pdf)|*.pdf",
			FileName = string.Format("{0}_Log_{1}{2:yyyyMMdd_HHmmss}.pdf", "PCXX1", arg, DateTime.Now),
			InitialDirectory = AppPaths.ReportDir
		};
		try
		{
			if ((int)((CommonDialog)val).ShowDialog((IWin32Window)(object)this) == 1 && WritePdf(((FileDialog)val).FileName, "Registro attività", ((TextBoxBase)_log).Lines, flag.Value))
			{
				LogLine("PDF salvato: " + ((FileDialog)val).FileName, Theme.Ok);
				NotifyExport(((FileDialog)val).FileName, "PDF del registro salvato");
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private Control BuildPianificazionePage()
	{
		FlowLayoutPanel val = NewPage();
		Section(val, "ATTIVITÀ SCHEDULATE");
		Tool(val, "Gestisci le attività schedulate...", "Elenco della cartella \\iSINAPSi\\PCXX1\\: modifica, attiva/disattiva, esegui ora, rimuovi", OnFixedTasks);
		Tool(val, "Nuova attività...", "Pianifica un profilo, una ricetta o un comando di PCXX1 (SYSTEM o un account scelto)", OnNewFixedTask);
		ButtonRow(val, ("Ripulisci orfane", "Rimuove le attività di PCXX1 il cui eseguibile non esiste più", OnFixedOrphans, false), ("Rimuovi tutto", "Rimuove tutte le attività di PCXX1 e la cartella stabile se non serve più", OnFixedRemoveAll, true));
		ButtonRow(val, ("Report per il cliente", "Report con le operazioni di questa sessione e le attività presenti", OnFixedReport, false), ("Apri cartella", "Cartella stabile con lo script di emergenza", delegate
		{
			Directory.CreateDirectory(ScheduleManager.StableDir);
			OpenTarget(ScheduleManager.StableDir);
			return Task.CompletedTask;
		}, false));
		Note(val, "Le attività sono create nell'Utilità di pianificazione di Windows, cartella \\iSINAPSi\\PCXX1\\ (non servizi), autore «iSINAPSi · powered by Manuele overnext» e marcatore «iSINAPSi-PCXX1-managed». Vengono eseguite come SYSTEM (predefinito) o con un account scelto, anche se nessun utente è connesso, con i privilegi più elevati (PCXX1 Pro li richiede).");
		Note(val, "Dalla portable (anche su chiavetta) l'eseguibile e i profili vengono prima copiati in " + ScheduleManager.StableDir + ", cartella modificabile solo dagli amministratori: l'attività non dipende dalla chiavetta. Qualsiasi copia di PCXX1 Pro, anche su un PC dove il programma è stato eliminato, ritrova e gestisce le attività dal marcatore.");
		Note(val, "Senza l'app: " + ScheduleManager.StableDir + "\\Rimuovi-attivita-iSINAPSi.cmd (come amministratore) rimuove tutte le attività e la cartella. Riga di comando: /schedule-list, /unschedule <nome>, /unschedule-all.");
		return (Control)(object)val;
	}

	private async Task OnFixedTasks()
	{
		LogHeader("Attività schedulate");
		List<FixedTask> list = await Task.Run(() => TaskSchedulerCom.List());
		LogFixedList(list);
		FixedTasksForm fixedTasksForm = new FixedTasksForm(this, list);
		try
		{
			((Form)fixedTasksForm).ShowDialog((IWin32Window)(object)this);
		}
		finally
		{
			((IDisposable)(object)fixedTasksForm)?.Dispose();
		}
	}

	private void LogFixedList(List<FixedTask> list)
	{
		if (list.Count == 0)
		{
			LogLine("Nessuna attività nella cartella \\iSINAPSi\\PCXX1\\.", Theme.TextDim);
			return;
		}
		foreach (FixedTask item in list)
		{
			LogLine("  " + item.Name + ": " + item.TriggerText + " · " + item.StateText + " · ultima " + ((item.LastRun.Year < 2000) ? "-" : item.LastRun.ToString("dd/MM HH:mm")) + " (" + item.ResultText + ") · prossima " + ((item.NextRun.Year < 2000) ? "-" : item.NextRun.ToString("dd/MM HH:mm")) + (item.ExeMissing ? (" · ESEGUIBILE MANCANTE: " + item.Job.Exe) : ""), item.ExeMissing ? Theme.Warn : (item.Managed ? Theme.Text : Theme.TextDim));
		}
	}

	private async Task OnNewFixedTask()
	{
		LogHeader("Nuova attività schedulata");
		await EditFixedTask(null);
	}

	internal async Task<bool> EditFixedTask(Pianificazione.Job? existing)
	{
		Pianificazione.Job existing2 = existing;
		ScheduleEditForm scheduleEditForm = new ScheduleEditForm(existing2, ClientName);
		Pianificazione.Job job;
		string pwd;
		try
		{
			if ((int)((Form)scheduleEditForm).ShowDialog((IWin32Window)(object)this) != 1)
			{
				LogLine("Annullato.", Theme.TextDim);
				return false;
			}
			job = scheduleEditForm.Result;
			pwd = scheduleEditForm.Password;
		}
		finally
		{
			((IDisposable)(object)scheduleEditForm)?.Dispose();
		}
		if (!Confirm("Questa è la versione portable: l'eseguibile verrà copiato in\n" + ScheduleManager.StableDir + "\n(cartella modificabile solo dagli amministratori) e l'attività userà quella copia, non la chiavetta.\n\nContinuare?"))
		{
			return false;
		}
		try
		{
			List<string> obj = await Task.Run(() => ScheduleManager.Save(job, pwd, existing2 == null));
			pwd = null;
			foreach (string item in obj)
			{
				LogLine(item, Theme.Warn);
			}
			LogLine("Attività " + ((existing2 == null) ? "creata" : "modificata") + ": \\iSINAPSi\\PCXX1\\" + job.Name + " - " + Pianificazione.DescribeTrigger(job) + " - " + job.Exe + " " + Pianificazione.BuildArguments(job), Theme.Ok);
			LogLine("Script di emergenza aggiornato: " + Path.Combine(ScheduleManager.StableDir, "Rimuovi-attivita-iSINAPSi.cmd"), Theme.TextDim);
			return true;
		}
		catch (Exception ex)
		{
			LogLine("Attività non salvata: " + ex.Message, Theme.Err);
			return false;
		}
	}

	private async Task OnFixedOrphans()
	{
		LogHeader("Ripulisci attività orfane");
		foreach (string item in await Task.Run(() => ScheduleManager.RemoveOrphans()))
		{
			LogLine("  " + item, Theme.Ok);
		}
	}

	private async Task OnFixedRemoveAll()
	{
		List<FixedTask> list = (await Task.Run(() => TaskSchedulerCom.List())).Where((FixedTask t) => t.Managed).ToList();
		if (list.Count == 0)
		{
			LogLine("Nessuna attività di PCXX1 da rimuovere.", Theme.TextDim);
			await Task.Run(() => ScheduleManager.CleanupStableDir());
		}
		else
		{
			if (!Confirm(string.Format("Rimuovere tutte le {0} attività schedulate da PCXX1?\n\n{1}\n\nLa cartella {2} viene eliminata se nessun'altra attività la usa.", list.Count, string.Join("\n", from t in list.Take(15)
				select "• " + t.Name), ScheduleManager.StableDir)))
			{
				return;
			}
			LogHeader("Rimuovi tutte le attività schedulate");
			foreach (string item in await Task.Run(() => ScheduleManager.RemoveAll()))
			{
				LogLine("  " + item, Theme.Ok);
			}
		}
	}

	private async Task OnFixedReport()
	{
		List<FixedTask> source = await Task.Run(delegate
		{
			try
			{
				return TaskSchedulerCom.List();
			}
			catch
			{
				return new List<FixedTask>();
			}
		});
		ClientReport.Data data = new ClientReport.Data
		{
			Title = "Report attività pianificate",
			Client = ClientName,
			Technician = Cfg.Tecnico,
			HidePcName = Cfg.OscuraNomePC,
			Outcome = "ok"
		};
		lock (ScheduleManager.Events)
		{
			data.ScheduleEvents.AddRange(ScheduleManager.Events);
		}
		foreach (FixedTask item in source.Where((FixedTask t) => t.Managed))
		{
			data.ScheduleEvents.Add(new ClientReport.ScheduleEvent
			{
				When = DateTime.Now,
				Operation = "presente",
				Task = item.Name,
				Detail = item.TriggerText + " · " + item.StateText + " · ultimo esito: " + item.ResultText
			});
		}
		string text = ClientReport.Save(data, AppPaths.ReportDir);
		LogLine("Report salvato: " + text, Theme.Ok);
		NotifyExport(text, "Report attività pianificate salvato");
	}

	internal async Task OfferFixedTasksRemoval(InstalledApp app)
	{
		InstalledApp app2 = app;
		List<FixedTask> source;
		try
		{
			source = await Task.Run(() => TaskSchedulerCom.List());
		}
		catch
		{
			return;
		}
		bool isSelf = app2.Name.IndexOf("PCXX1", StringComparison.OrdinalIgnoreCase) >= 0 || app2.Name.IndexOf("PCXX1", StringComparison.OrdinalIgnoreCase) >= 0;
		List<FixedTask> list = source.Where((FixedTask t) => t.Managed && (isSelf || (app2.InstallLocation != "" && RemovalPolicy.IsUnder(t.Job.Exe, app2.InstallLocation)))).ToList();
		if (list.Count == 0)
		{
			return;
		}
		if (!Confirm(string.Format("Ci sono {0} attività schedulate da PCXX1 {1}:\n\n{2}\n\nRimuoverle insieme al programma?", list.Count, isSelf ? "" : ("che avviano file di «" + app2.Name + "»"), string.Join("\n", from t in list.Take(12)
			select "• " + t.Name + " - " + t.TriggerText)) + (isSelf ? "\n\n(Se rispondi No restano attive e si possono gestire da una copia portable di PCXX1 o con lo script Rimuovi-attivita-iSINAPSi.cmd.)" : "")))
		{
			LogLine("Attività schedulate lasciate al loro posto.", Theme.TextDim);
			return;
		}
		foreach (FixedTask t2 in list)
		{
			try
			{
				await Task.Run(delegate
				{
					ScheduleManager.Remove(t2.Name);
				});
				LogLine("Attività rimossa: " + t2.Name, Theme.Ok);
			}
			catch (Exception ex)
			{
				LogLine("Attività non rimossa: " + t2.Name + " (" + ex.Message + ")", Theme.Warn);
			}
		}
		foreach (string item in await Task.Run(() => ScheduleManager.CleanupStableDir()))
		{
			LogLine("  " + item, Theme.TextDim);
		}
	}

	private Control BuildPuliziaPage()
	{
		FlowLayoutPanel val = NewPage();
		BuildQuickCleanSection(val);
		Section(val, "CARTELLA DOWNLOAD");
		Tool(val, "Cartella Download...", "Mai preselezionata: anteprima, filtro per età, conferma esplicita, Cestino predefinito", OnDownloads, danger: true);
		Section(val, "ELIMINAZIONE SICURA");
		Tool(val, "Eliminazione sicura di file e cartelle...", "Sovrascrittura nel codice (Rapido, Standard NIST 800-88 Clear, Rafforzato, Estremo), avviso SSD/USB, doppia conferma, cartelle di sistema bloccate", OnSecureDelete, danger: true);
		Section(val, "FILE TEMPORANEI");
		Tool(val, "Pulizia file temporanei", "Temp utente e sistema, INetCache, CrashDumps, cache Windows Update, report errori, Cestino", OnCleanup, danger: true);
		_chkPrefetch = Check(val, "Includi Prefetch");
		_chkDismTemp = Check(val, "Includi pulizia componenti WinSxS (DISM, lenta)");
		Section(val, "AGGIORNAMENTI SCARICATI");
		Tool(val, "Elimina aggiornamenti scaricati", "Arresta wuauserv e BITS, svuota SoftwareDistribution\\Download, riavvia i servizi", OnCleanWU, danger: true);
		_chkDismWU = Check(val, "Esegui anche DISM /StartComponentCleanup");
		Section(val, "STAMPA");
		Tool(val, "Pulizia spooler di stampa", "Arresta lo Spooler, svuota la coda di stampa, riavvia il servizio", OnSpooler, danger: true);
		Tool(val, "Elenco stampanti installate", "Sola lettura", OnPrinters);
		Section(val, "ALTRO");
		Tool(val, "Pulizia disco di Windows (cleanmgr)", "Avvia Pulizia disco e, alla chiusura, mostra lo spazio recuperato", OnCleanmgr);
		Note(val, "Per ogni pulizia vengono registrati lo spazio libero prima e dopo e lo spazio recuperato.");
		return (Control)(object)val;
	}

	private Task OnSecureDelete()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		LogHeader("Eliminazione sicura");
		SecureDeleteForm secureDeleteForm = new SecureDeleteForm(delegate(string t, Color? c)
		{
			LogLine(t, c);
		});
		try
		{
			((Form)secureDeleteForm).ShowDialog((IWin32Window)(object)this);
		}
		finally
		{
			((IDisposable)(object)secureDeleteForm)?.Dispose();
		}
		return Task.CompletedTask;
	}

	private async Task OnCleanup()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (_chkPrefetch.Checked)
		{
			stringBuilder.Append("\n- Prefetch");
		}
		if (_chkDismTemp.Checked)
		{
			stringBuilder.Append("\n- Pulizia componenti DISM (lenta)");
		}
		if (!Confirm("Verranno eliminati definitivamente:\n- file temporanei utente e di sistema\n- cache download di Windows Update\n- report errori e dump\n- contenuto del Cestino" + stringBuilder?.ToString() + "\n\nIl Cestino non sarà recuperabile. Continuare?"))
		{
			return;
		}
		LogHeader("Pulizia file temporanei");
		Steps(2);
		if (await EnsureRestorePoint("Prima della pulizia temp (iSINAPSi PCXX1)"))
		{
			await WithSpaceReport("pulizia file temporanei", async delegate
			{
				LogExit(await RunScript("PuliziaTemp.ps1", $"-Prefetch {(_chkPrefetch.Checked ? 1 : 0)} -Dism {(_chkDismTemp.Checked ? 1 : 0)}"));
			});
		}
	}

	private async Task OnCleanWU()
	{
		if (!Confirm("Eliminare gli aggiornamenti di Windows già scaricati?\n\nI servizi Windows Update e BITS vengono arrestati e riavviati. Gli aggiornamenti in sospeso verranno riscaricati." + (_chkDismWU.Checked ? "\n\nVerrà eseguito anche DISM /StartComponentCleanup (diversi minuti)." : "")))
		{
			return;
		}
		LogHeader("Elimina aggiornamenti scaricati");
		Steps(2);
		if (await EnsureRestorePoint("Prima della pulizia aggiornamenti (iSINAPSi PCXX1)"))
		{
			await WithSpaceReport("eliminazione aggiornamenti scaricati", async delegate
			{
				LogExit(await RunScript("PuliziaWU.ps1", $"-Dism {(_chkDismWU.Checked ? 1 : 0)}"));
			});
		}
	}

	private async Task OnSpooler()
	{
		if (Confirm("Pulire lo spooler di stampa?\n\nTutti i documenti in coda su questo PC verranno eliminati e il servizio Spooler riavviato."))
		{
			LogHeader("Pulizia spooler di stampa");
			await WithSpaceReport("pulizia spooler", async delegate
			{
				LogExit(await RunScript("Spooler.ps1", "-Pulisci 1"));
			});
		}
	}

	private async Task OnCleanmgr()
	{
		LogHeader("Pulizia disco di Windows (cleanmgr)");
		await WithSpaceReport("Pulizia disco di Windows", async delegate
		{
			string exe = ProcessRunner.Sys32("cleanmgr.exe");
			LogLine("> cleanmgr.exe", Theme.Cmd);
			BeginStep("Pulizia disco in corso: completare la procedura nella finestra di Pulizia disco...");
			LogLine(string.Format("Pulizia disco chiusa (codice {0}).", await WaitProcessAsync(exe, "")), Theme.TextDim);
		});
	}

	private async Task OnPrinters()
	{
		LogHeader("Stampanti installate");
		AllowCancel();
		await RunScript("Spooler.ps1", "-Pulisci 0");
	}

	private void BuildQuickCleanSection(FlowLayoutPanel p)
	{
		Section(p, "PULIZIA RAPIDA");
		Tool(p, "Pulizia rapida", "Temp dell'utente (file più vecchi di 24 ore), Cestino e cache dei browser chiusi. Non tocca cronologia, cookie, preferiti e password", OnQuickClean);
		ButtonRow(p, ("Temp dell'utente", "Elimina i file di %TEMP% non modificati nelle ultime 24 ore", OnUserTemp, false), ("Svuota Cestino", "Svuota il Cestino dell'utente su tutte le unità", OnEmptyBin, true));
		Section(p, "BROWSER");
		foreach (BrowserCleaner.Browser item in BrowserCleaner.All())
		{
			bool flag = false;
			try
			{
				flag = BrowserCleaner.IsInstalled(item);
			}
			catch
			{
			}
			CheckBox val = Check(p, flag ? item.Name : ("○ " + item.Name + " - non installato"));
			val.Checked = flag;
			((Control)val).Enabled = flag;
			((Control)val).Tag = flag;
			_browserBoxes.Add((item, val));
		}
		Note(p, "Cosa eliminare:");
		_bcHistory = Check(p, "Cronologia (pagine visitate e download; i preferiti restano)");
		_bcCache = Check(p, "Cache (file temporanei di Internet)");
		_bcCache.Checked = true;
		_bcCookies = Check(p, "Cookie (esce da tutti i siti: servirà accedere di nuovo)");
		Tool(p, "Pulisci i browser selezionati", "I browser devono essere chiusi: quelli aperti vengono saltati. Password e preferiti non vengono toccati", OnBrowserClean, danger: true);
		Note(p, "Firefox: la cronologia non viene eliminata (è nello stesso archivio dei preferiti): usa Ctrl+Maiusc+Canc in Firefox.");
	}

	private async Task OnQuickClean()
	{
		(long, long)? tuple = QuickClean.RecycleBinInfo();
		string text = ((!tuple.HasValue) ? "" : $" (ora {tuple.Value.Item1} elementi, {DiskSpace.Fmt(tuple.Value.Item2)})");
		if (!Confirm("Pulizia rapida:\n\n- file temporanei dell'utente più vecchi di 24 ore\n- Cestino" + text + "\n- cache dei browser chiusi\n\nCronologia, cookie, preferiti e password non vengono toccati. Il Cestino svuotato non si recupera. Continuare?"))
		{
			return;
		}
		LogHeader("Pulizia rapida");
		AllowCancel();
		Steps(3);
		await WithSpaceReport("Pulizia rapida", async delegate
		{
			BeginStep("Temp dell'utente...");
			QuickClean.Result result = await Task.Run(() => QuickClean.CleanUserTemp(_cts.Token, delegate(string s)
			{
				SetProgress(50, s);
			}));
			LogLine($"Temp dell'utente: {result.Files} file eliminati ({DiskSpace.Fmt(result.Bytes)}), {result.Skipped} saltati (in uso o recenti).", Theme.Ok);
			BeginStep("Svuotamento del Cestino...");
			int num = await Task.Run(() => QuickClean.EmptyRecycleBin());
			LogLine((num == 0) ? "Cestino svuotato." : $"Cestino già vuoto o non svuotabile (codice 0x{num:X8}).", (num == 0) ? Theme.Ok : Theme.TextDim);
			BeginStep("Cache dei browser...");
			List<BrowserCleaner.Browser> all = BrowserCleaner.All().Where(BrowserCleaner.IsInstalled).ToList();
			for (int i = 0; i < all.Count; i++)
			{
				BrowserCleaner.Browser b = all[i];
				SetProgress(i * 100 / Math.Max(1, all.Count), b.Name);
				if (BrowserCleaner.IsRunning(b))
				{
					LogLine(b.Name + ": aperto, saltato (chiuderlo e ripetere).", Theme.Warn);
				}
				else
				{
					QuickClean.Result result2 = await Task.Run(() => BrowserCleaner.Clean(b, history: false, cache: true, cookies: false, _cts.Token));
					LogLine($"{b.Name}: cache, {result2.Files} file ({DiskSpace.Fmt(result2.Bytes)})" + ((result2.Skipped > 0) ? $", {result2.Skipped} saltati" : "") + ".", Theme.Ok);
				}
			}
			SetProgress(100, "Pulizia rapida completata");
		});
	}

	private async Task OnUserTemp()
	{
		LogHeader("Temp dell'utente");
		AllowCancel();
		await WithSpaceReport("Temp dell'utente", async delegate
		{
			BeginStep("Eliminazione dei file temporanei dell'utente...");
			QuickClean.Result result = await Task.Run(() => QuickClean.CleanUserTemp(_cts.Token, delegate(string s)
			{
				SetProgress(50, s);
			}));
			LogLine($"{result.Files} file eliminati ({DiskSpace.Fmt(result.Bytes)}), {result.Skipped} saltati (in uso o modificati nelle ultime 24 ore).", Theme.Ok);
			SetProgress(100, "Completato");
		});
	}

	private async Task OnEmptyBin()
	{
		(long, long)? tuple = QuickClean.RecycleBinInfo();
		if (tuple.HasValue && tuple.Value.Item1 == 0L)
		{
			LogLine("Il Cestino è già vuoto.", Theme.TextDim);
		}
		else
		{
			if (!Confirm("Svuotare il Cestino" + ((!tuple.HasValue) ? "" : $" ({tuple.Value.Item1} elementi, {DiskSpace.Fmt(tuple.Value.Item2)})") + "?\n\nI file non si potranno più ripristinare dal Cestino."))
			{
				return;
			}
			LogHeader("Svuota Cestino");
			await WithSpaceReport("Svuota Cestino", async delegate
			{
				BeginStep("Svuotamento del Cestino...");
				int num = await Task.Run(() => QuickClean.EmptyRecycleBin());
				LogLine((num == 0) ? "Cestino svuotato." : $"Cestino non svuotato (codice 0x{num:X8}).", (num == 0) ? Theme.Ok : Theme.Warn);
				SetProgress(100, "Completato");
			});
		}
	}

	private async Task OnBrowserClean()
	{
		List<BrowserCleaner.Browser> chosen = (from x in _browserBoxes
			where x.box.Checked && (bool)((Control)x.box).Tag
			select x.b).ToList();
		bool h = _bcHistory.Checked;
		bool c = _bcCache.Checked;
		bool i = _bcCookies.Checked;
		if (chosen.Count == 0 || !(h || c || i))
		{
			LogLine("Selezionare almeno un browser e cosa eliminare.", Theme.Warn);
			return;
		}
		string text = string.Join(", ", new string[3]
		{
			h ? "cronologia" : null,
			c ? "cache" : null,
			i ? "cookie" : null
		}.Where((string x) => x != null));
		List<string> list = (from b in chosen.Where(BrowserCleaner.IsRunning)
			select b.Name).ToList();
		if ((list.Count > 0 && (int)MessageBox.Show((IWin32Window)(object)this, "Questi browser sono aperti e verranno saltati:\n\n" + string.Join("\n", list) + "\n\nChiuderli (anche dall'area di notifica) e premere Riprova, oppure Annulla.", "iSINAPSi PCXX1 Pro", (MessageBoxButtons)5, (MessageBoxIcon)48) != 4) || !Confirm("Eliminare " + text + " di: " + string.Join(", ", chosen.Select((BrowserCleaner.Browser b) => b.Name)) + "?" + (i ? "\n\nCon i cookie si esce da tutti i siti (posta, social, banca): servirà accedere di nuovo." : "") + "\n\nPreferiti, password salvate e impostazioni non vengono toccati."))
		{
			return;
		}
		LogHeader("Pulizia browser: " + text);
		AllowCancel();
		Steps(chosen.Count);
		await WithSpaceReport("Pulizia browser", async delegate
		{
			foreach (BrowserCleaner.Browser b2 in chosen)
			{
				BeginStep(b2.Name + "...");
				if (BrowserCleaner.IsRunning(b2))
				{
					LogLine(b2.Name + ": aperto, saltato.", Theme.Warn);
				}
				else
				{
					QuickClean.Result result = await Task.Run(() => BrowserCleaner.Clean(b2, h, c, i, _cts.Token));
					LogLine($"{b2.Name}: {result.Files} file eliminati ({DiskSpace.Fmt(result.Bytes)})" + ((result.Skipped > 0) ? $", {result.Skipped} saltati (in uso)" : "") + ".", Theme.Ok);
					if (h && b2.HistoryNote != "")
					{
						LogLine("  " + b2.HistoryNote, Theme.TextDim);
					}
					SetProgress(100, b2.Name + " completato");
				}
			}
		});
	}

	[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
	private static extern bool SHObjectProperties(IntPtr hwnd, uint shopObjectType, string pszObjectName, string? pszPropertyPage);

	private Control BuildRecuperoPage()
	{
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Expected O, but got Unknown
		FlowLayoutPanel val = NewPage();
		Section(val, "CONTROLLI RAPIDI");
		Note(val, "Prima di tutto: smetti di usare il disco da cui hai perso i file. Ogni nuovo file scritto può sovrascrivere i dati cancellati.");
		ButtonRow(val, ("Apri il Cestino", "shell:RecycleBinFolder", delegate
		{
			OpenTarget("explorer.exe", "shell:RecycleBinFolder");
			return Task.CompletedTask;
		}, false), ("Versioni precedenti...", "Apre la scheda Versioni precedenti delle proprietà di una cartella", OnPreviousVersions, false));
		ButtonRow(val, ("Elenco copie shadow", "vssadmin list shadows (sola lettura)", OnListShadows, false), ("Cronologia file", "Pannello di controllo > Cronologia file", delegate
		{
			OpenTarget(ProcessRunner.Sys32("control.exe"), "/name Microsoft.FileHistory");
			return Task.CompletedTask;
		}, false), ("Backup Windows", "Impostazioni > Backup (ms-settings:backup)", delegate
		{
			OpenTarget("ms-settings:backup");
			return Task.CompletedTask;
		}, false));
		Section(val, "WINDOWS FILE RECOVERY (MICROSOFT)");
		Note(val, "App di Microsoft (winfr), installata a parte dal Microsoft Store. Richiede Windows 10 versione 2004 (build 19041) o successiva.");
		ButtonRow(val, ("Verifica / installa winfr", "Controlla se Windows File Recovery è installato; altrimenti lo installa con winget (sorgente msstore) o apre il Microsoft Store", OnWinfrInstall, false), ("Guida Microsoft", "Pagina ufficiale di Windows File Recovery", delegate
		{
			OpenTarget("https://support.microsoft.com/it-it/windows/experience/backup-recovery/windows-file-recovery");
			return Task.CompletedTask;
		}, false));
		AddLabeledCombo(val, "Disco da cui recuperare (origine)", _cmbRecSrc);
		AddLabeledCombo(val, "Disco su cui salvare (destinazione, diverso)", _cmbRecDst);
		AddLabeledCombo(val, "Modalità", _cmbRecMode);
		_cmbRecMode.Items.AddRange(new object[2] { "Regular - NTFS, file cancellati di recente", "Extensive - FAT/exFAT, cancellati da tempo, disco formattato o danneggiato" });
		((ListControl)_cmbRecMode).SelectedIndex = 0;
		((Control)val).Controls.Add((Control)new Label
		{
			Text = "Filtro nome/tipo/cartella (separati da ;)",
			AutoSize = true,
			ForeColor = Theme.TextDim,
			Margin = new Padding(2, 6, 0, 2)
		});
		_txtRecFilter = Theme.Input(410);
		((Control)_txtRecFilter).Text = "*.docx;*.xlsx;*.pdf;*.jpg";
		_lockable.Add((Control)(object)_txtRecFilter);
		((Control)val).Controls.Add((Control)(object)_txtRecFilter);
		Note(val, "Esempi: *.pdf   *fattura*   \\Users\\Mario\\Documents\\   (cartella: barra finale obbligatoria).");
		ButtonRow(val, ("Aggiorna dischi", "Rilegge le unità disponibili", delegate
		{
			FillRecoveryDrives();
			return Task.CompletedTask;
		}, false));
		Tool(val, "Avvia recupero con Windows File Recovery", "winfr origine: destinazione: /regular|/extensive /n filtro /a", OnWinfrRun, danger: true);
		Note(val, "Su SSD con TRIM attivo le probabilità di recupero sono basse. Il risultato non è garantito.");
		FillRecoveryDrives();
		return (Control)(object)val;
	}

	private void AddLabeledCombo(FlowLayoutPanel p, string label, ComboBox cmb)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		((Control)p).Controls.Add((Control)new Label
		{
			Text = label,
			AutoSize = true,
			ForeColor = Theme.TextDim,
			Margin = new Padding(2, 6, 0, 2)
		});
		cmb.DropDownStyle = (ComboBoxStyle)2;
		((Control)cmb).Width = 410;
		((Control)cmb).BackColor = Theme.BgInput;
		((Control)cmb).ForeColor = Theme.Text;
		cmb.FlatStyle = (FlatStyle)0;
		_lockable.Add((Control)(object)cmb);
		((Control)p).Controls.Add((Control)(object)cmb);
	}

	private void FillRecoveryDrives()
	{
		List<DriveItem> list = new List<DriveItem>();
		DriveInfo[] drives = DriveInfo.GetDrives();
		foreach (DriveInfo driveInfo in drives)
		{
			try
			{
				if (driveInfo.IsReady && (driveInfo.DriveType == DriveType.Fixed || driveInfo.DriveType == DriveType.Removable))
				{
					string text = driveInfo.Name.Substring(0, 2);
					string text2 = (string.Equals(driveInfo.Name, DiskSpace.SystemRoot, StringComparison.OrdinalIgnoreCase) ? "  · sistema" : "");
					string text3 = (string.IsNullOrEmpty(driveInfo.VolumeLabel) ? "" : (" " + driveInfo.VolumeLabel));
					list.Add(new DriveItem
					{
						Letter = text,
						Text = text + text3 + "  [" + driveInfo.DriveFormat + ", " + ((driveInfo.DriveType == DriveType.Removable) ? "rimovibile" : "fisso") + "]  " + DiskSpace.Fmt(driveInfo.AvailableFreeSpace) + " liberi su " + DiskSpace.Fmt(driveInfo.TotalSize) + text2
					});
				}
			}
			catch
			{
			}
		}
		ComboBox[] array = (ComboBox[])(object)new ComboBox[2] { _cmbRecSrc, _cmbRecDst };
		foreach (ComboBox val in array)
		{
			string prev = (val.SelectedItem as DriveItem)?.Letter;
			val.Items.Clear();
			foreach (DriveItem item in list)
			{
				val.Items.Add((object)item);
			}
			int num = list.FindIndex((DriveItem i) => i.Letter == prev);
			if (num >= 0)
			{
				((ListControl)val).SelectedIndex = num;
			}
		}
		if (((ListControl)_cmbRecSrc).SelectedIndex < 0 && list.Count > 0)
		{
			((ListControl)_cmbRecSrc).SelectedIndex = 0;
		}
		if (((ListControl)_cmbRecDst).SelectedIndex < 0 && list.Count > 1)
		{
			((ListControl)_cmbRecDst).SelectedIndex = 1;
		}
	}

	private Task OnPreviousVersions()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		FolderBrowserDialog val = new FolderBrowserDialog
		{
			Description = "Scegli la cartella che conteneva i file persi: si aprirà la scheda \"Versioni precedenti\".",
			ShowNewFolderButton = false
		};
		try
		{
			if ((int)((CommonDialog)val).ShowDialog((IWin32Window)(object)this) != 1)
			{
				return Task.CompletedTask;
			}
			LogHeader("Versioni precedenti: " + val.SelectedPath);
			LogLine("Le versioni precedenti esistono solo se sono attivi Protezione sistema (punti di ripristino/copie shadow) o Cronologia file sul disco.", Theme.TextDim);
			if (!SHObjectProperties(((Control)this).Handle, 2u, val.SelectedPath, "Versioni precedenti"))
			{
				LogLine("Impossibile aprire le proprietà: clic destro sulla cartella > Proprietà > Versioni precedenti.", Theme.Warn);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return Task.CompletedTask;
	}

	private async Task OnListShadows()
	{
		LogHeader("Copie shadow (vssadmin list shadows)");
		AllowCancel();
		await RunProcess(ProcessRunner.Sys32("vssadmin.exe"), "list shadows", ProcessRunner.Oem);
		LogLine("Se l'elenco è vuoto non ci sono versioni precedenti dalle copie shadow: restano Cestino, Cronologia file, backup e Windows File Recovery.", Theme.TextDim);
	}

	private static string? FindOnPath(string exe)
	{
		string text = Path.Combine(Environment.GetEnvironmentVariable("LOCALAPPDATA") ?? "", "Microsoft", "WindowsApps", exe);
		if (File.Exists(text))
		{
			return text;
		}
		string[] array = (Environment.GetEnvironmentVariable("PATH") ?? "").Split(new char[1] { ';' });
		foreach (string text2 in array)
		{
			try
			{
				string text3 = Path.Combine(text2.Trim(), exe);
				if (text2.Trim().Length > 0 && File.Exists(text3))
				{
					return text3;
				}
			}
			catch
			{
			}
		}
		return null;
	}

	private bool WinfrSupported(out int build)
	{
		build = Environment.OSVersion.Version.Build;
		if (Environment.OSVersion.Version.Major >= 10)
		{
			return build >= 19041;
		}
		return false;
	}

	private async Task OnWinfrInstall()
	{
		LogHeader("Windows File Recovery");
		if (!WinfrSupported(out var build))
		{
			_opFailed = true;
			LogLine($"Windows File Recovery richiede la build {19041} o successiva (questo PC: build {build}).", Theme.Err);
			return;
		}
		string text = FindOnPath("winfr.exe");
		if (text != null)
		{
			LogLine("Windows File Recovery è installato: " + text, Theme.Ok);
			return;
		}
		LogLine("Windows File Recovery non è installato.", Theme.Warn);
		string text2 = FindOnPath("winget.exe");
		if (text2 == null)
		{
			LogLine("winget non disponibile: si apre la pagina del Microsoft Store.", Theme.TextDim);
			OpenTarget("ms-windows-store://pdp/?productid=9N26S50LN705");
		}
		else if (Confirm("Installare Windows File Recovery (Microsoft) dal Microsoft Store con winget?\n\nÈ un'app di Microsoft, installata a parte e soggetta ai termini Microsoft.") && (await RunProcess(text2, "install --id 9N26S50LN705 --source msstore --exact --accept-package-agreements --accept-source-agreements --disable-interactivity", Encoding.UTF8) != 0 || FindOnPath("winfr.exe") == null))
		{
			LogLine("Installazione con winget non riuscita o non ancora visibile: si apre la pagina del Microsoft Store.", Theme.Warn);
			OpenTarget("ms-windows-store://pdp/?productid=9N26S50LN705");
		}
	}

	private async Task OnWinfrRun()
	{
		LogHeader("Recupero file con Windows File Recovery");
		if (!WinfrSupported(out var build))
		{
			_opFailed = true;
			LogLine($"Richiede Windows 10 build {19041} o successiva (questo PC: build {build}).", Theme.Err);
			return;
		}
		string text = FindOnPath("winfr.exe");
		if (text == null)
		{
			_opFailed = true;
			LogLine("Windows File Recovery non è installato: usare \"Verifica / installa winfr\".", Theme.Warn);
			return;
		}
		DriveItem driveItem = _cmbRecSrc.SelectedItem as DriveItem;
		DriveItem dst = _cmbRecDst.SelectedItem as DriveItem;
		if (driveItem == null || dst == null)
		{
			LogLine("Scegliere disco di origine e di destinazione.", Theme.Warn);
			return;
		}
		if (string.Equals(driveItem.Letter, dst.Letter, StringComparison.OrdinalIgnoreCase))
		{
			LogLine("Origine e destinazione devono essere dischi diversi (salvare sullo stesso disco sovrascrive i dati da recuperare).", Theme.Err);
			MessageBox.Show((IWin32Window)(object)this, "Origine e destinazione devono essere dischi diversi.\n\nSe hai un solo disco usa una chiavetta USB o un disco esterno come destinazione.", "Recupero - iSINAPSi PCXX1 Pro", (MessageBoxButtons)0, (MessageBoxIcon)48);
			return;
		}
		List<string> list = (from f in ((Control)_txtRecFilter).Text.Split(new char[1] { ';' })
			select f.Trim().Replace("\"", "") into f
			where f.Length > 0
			select f).ToList();
		bool flag = string.Equals(driveItem.Letter + "\\", DiskSpace.SystemRoot, StringComparison.OrdinalIgnoreCase);
		if (list.Count == 0 && flag)
		{
			LogLine("Dal disco di sistema Microsoft raccomanda di indicare file o cartelle con un filtro (/n).", Theme.Warn);
			return;
		}
		bool flag2 = ((ListControl)_cmbRecMode).SelectedIndex == 1;
		StringBuilder stringBuilder = new StringBuilder(driveItem.Letter + " " + dst.Letter + " " + (flag2 ? "/extensive" : "/regular"));
		foreach (string item in list)
		{
			stringBuilder.Append(" /n ").Append(item.Contains(" ") ? ("\"" + item + "\"") : item);
		}
		stringBuilder.Append(" /a");
		if (!Confirm("Avviare Windows File Recovery?\n\nOrigine: " + driveItem.Letter + "   Destinazione: " + dst.Letter + " (cartella Recovery_<data>)\nModalità: " + (flag2 ? "Extensive (lenta)" : "Regular") + "\nFiltri: " + ((list.Count == 0) ? "nessuno" : string.Join("  ", list)) + "\n\n- Non usare il disco di origine durante e prima del recupero.\n- Su SSD con TRIM le probabilità sono basse.\n- Il risultato non è garantito.\n- Può durare a lungo; l'interruzione invia Ctrl+C, come indicato da Microsoft."))
		{
			return;
		}
		_softStopOnly = true;
		AllowCancel();
		DateTime before = DateTime.Now;
		await RunProcess(text, stringBuilder.ToString(), ProcessRunner.Oem);
		string text2 = dst.Letter + "\\";
		string text3 = text2;
		try
		{
			DirectoryInfo directoryInfo = (from d in new DirectoryInfo(text2).GetDirectories("Recovery_*")
				where d.LastWriteTime >= before.AddMinutes(-1.0)
				orderby d.LastWriteTime descending
				select d).FirstOrDefault();
			if (directoryInfo != null)
			{
				text3 = directoryInfo.FullName;
			}
		}
		catch
		{
		}
		LogLine("Cartella dei file recuperati: " + text3, Theme.TextDim);
		RefreshDisk();
		OpenTarget(text3);
	}

	private void BuildClientFields(FlowLayoutPanel p)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected O, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Expected O, but got Unknown
		Section(p, "CLIENTE E FIRMA DEL REPORT");
		TableLayoutPanel grid = new TableLayoutPanel
		{
			ColumnCount = 2,
			AutoSize = true,
			Margin = new Padding(0, 0, 0, 2)
		};
		grid.ColumnStyles.Add(new ColumnStyle((SizeType)1, 120f));
		grid.ColumnStyles.Add(new ColumnStyle((SizeType)1, 290f));
		_txtAzienda = Field("Azienda", Cfg.Azienda);
		_txtTecnico = Field("Tecnico", Cfg.Tecnico);
		_txtCliente = Field("Cliente", Cfg.Cliente);
		((Control)p).Controls.Add((Control)(object)grid);
		FlowLayoutPanel val = new FlowLayoutPanel
		{
			AutoSize = true,
			WrapContents = false,
			Margin = new Padding(0, 0, 0, 2)
		};
		Button val2 = Theme.Button("Nuovo cliente", 130, 28);
		((Control)val2).Margin = new Padding(120, 0, 8, 0);
		((Control)val2).Click += delegate
		{
			((Control)_txtCliente).Text = "";
			SaveClientFields();
			((Control)_txtCliente).Focus();
			LogLine("Nuovo cliente: campo Cliente svuotato.", Theme.TextDim);
		};
		_chkRicorda = new CheckBox
		{
			Text = "Ricorda al riavvio",
			AutoSize = true,
			Checked = Cfg.RicordaCliente,
			ForeColor = Theme.Text,
			Margin = new Padding(0, 5, 0, 0)
		};
		_chkRicorda.CheckedChanged += delegate
		{
			SaveClientFields();
		};
		((Control)val).Controls.AddRange((Control[])(object)new Control[2]
		{
			(Control)val2,
			(Control)_chkRicorda
		});
		_lockable.Add((Control)(object)val2);
		((Control)p).Controls.Add((Control)(object)val);
		_chkOscura = Check(p, "Oscura il nome del PC nei report");
		_chkOscura.Checked = Cfg.OscuraNomePC;
		_chkOscura.CheckedChanged += delegate
		{
			SaveClientFields();
		};
		Note(p, "Facoltativi: compaiono nelle intestazioni di CSV, HTML e PDF e nel modulo di autorizzazione; se vuoti l'intestazione resta quella attuale. Salvati in Impostazioni.json nella cartella dati (anche da Informazioni › Personalizzazione). Il cliente dà il nome al registro interventi. Firma dei report: iSINAPSi · powered by Manuele overnext.");
		TextBox Field(string label, string value)
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Expected O, but got Unknown
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			grid.Controls.Add((Control)new Label
			{
				Text = label,
				AutoSize = true,
				Margin = new Padding(0, 6, 0, 0),
				ForeColor = Theme.TextDim
			});
			TextBox val3 = Theme.Input(284);
			((Control)val3).Margin = new Padding(0, 2, 0, 2);
			((Control)val3).Text = value;
			((Control)val3).Leave += delegate
			{
				SaveClientFields();
			};
			grid.Controls.Add((Control)(object)val3);
			_lockable.Add((Control)(object)val3);
			return val3;
		}
	}

	private void SaveClientFields()
	{
		if (_txtCliente != null)
		{
			Cfg.Cliente = Settings.Clean(((Control)_txtCliente).Text, 120);
			Cfg.Tecnico = Settings.Clean(((Control)_txtTecnico).Text, 80);
			Cfg.Azienda = Settings.Clean(((Control)_txtAzienda).Text, 120);
			Cfg.RicordaCliente = _chkRicorda.Checked;
			Cfg.OscuraNomePC = _chkOscura.Checked;
			Cfg.Save();
			Personalization.From(Cfg);
		}
	}

	private void RefreshClientFields()
	{
		Personalization.From(Cfg);
		if (_txtCliente != null)
		{
			((Control)_txtCliente).Text = Cfg.Cliente;
			((Control)_txtTecnico).Text = Cfg.Tecnico;
			((Control)_txtAzienda).Text = Cfg.Azienda;
			_chkRicorda.Checked = Cfg.RicordaCliente;
		}
	}

	private void BuildReportSections(FlowLayoutPanel p)
	{
		BuildClientFields(p);
		Section(p, "INVENTARIO DEL PC");
		Tool(p, "Inventario del PC (sola lettura)", "Hardware, programmi installati con versione, hotfix, driver, stato della licenza e presenza della chiave OEM (mascherata). Salvato in .txt, .csv e .json", OnInventory);
		Tool(p, "Mostra la chiave OEM completa...", "Solo su richiesta esplicita: compare in una finestra, non viene scritta nel registro né nei report", OnShowOemKey, danger: true);
		Section(p, "AUDIT DI SICUREZZA");
		Tool(p, "Audit di sicurezza (sola lettura)", "Defender, firewall, BitLocker, Secure Boot, TPM, amministratori locali, condivisioni, SMBv1, Desktop remoto/NLA, UAC", OnAudit);
		Tool(p, "Correzioni proposte dall'audit...", "Mostra le correzioni disponibili per i punti critici dell'ultimo audit: ognuna va scelta e confermata", OnAuditFixes, danger: true);
		Section(p, "MODULO DI AUTORIZZAZIONE ALL'INTERVENTO");
		Tool(p, "Modulo di autorizzazione da far firmare al cliente...", "PDF, HTML o CSV: parti, dispositivo (dati letti dal PC), operazioni autorizzate, backup o rinuncia, responsabilità (art. 1229 c.c.), informativa privacy GDPR, sezione NIS2 facoltativa, firme e approvazione specifica. Modello da far rivedere a un legale", OnAuthorizationForm);
		Section(p, "REPORT PER IL CLIENTE");
		Tool(p, "Esporta il report per il cliente in PDF", "Hardware, salute dei dischi, sicurezza, azioni dell'ultimo profilo e spazio recuperato. PDF creato dall'app (testo ricercabile): nessun browser, stampante o programma esterno", () => OnClientReport(pdf: true));
		Tool(p, "Crea il report per il cliente (HTML)", "Stesso contenuto in HTML, aperto nel browser predefinito", () => OnClientReport(pdf: false));
		Tool(p, "Apri il registro interventi", "Cartella Interventi: un file per cliente con data, PC, esito e report di ogni intervento", delegate
		{
			Directory.CreateDirectory(InterventionLog.Dir);
			OpenTarget(InterventionLog.Dir);
			return Task.CompletedTask;
		});
		Section(p, "MIGRAZIONE - PREFERITI DEI BROWSER");
		Tool(p, "Esporta i preferiti dei browser (senza password)...", "Chrome, Edge, Brave, Opera, Opera GX, Firefox: un file HTML per profilo, importabile in qualsiasi browser, oppure uno zip AES-256 con password. Non legge password, cookie né cronologia", OnExportBookmarks);
		Note(p, "Vengono letti solo i file dei preferiti (Bookmarks e, per Firefox, l'ultimo backup automatico): le password salvate non vengono mai lette né esportate. Per le password usare la sincronizzazione o l'esportazione del browser stesso.");
	}

	private async Task OnAuthorizationForm()
	{
		SaveClientFields();
		InterventionAuth auth = await Task.Run(() => InterventionAuth.FromPersonalization());
		List<string> sessionLog = ((TextBoxBase)_log).Lines.Where((string l) => l.Trim().Length > 0).ToList();
		InterventionAuthForm interventionAuthForm = new InterventionAuthForm(auth, sessionLog, LoadLogo, () => (!Cfg.OscuraNomePC) ? Environment.MachineName : null);
		try
		{
			((Form)interventionAuthForm).ShowDialog((IWin32Window)(object)this);
		}
		finally
		{
			((IDisposable)(object)interventionAuthForm)?.Dispose();
		}
	}

	private async Task OnInventory()
	{
		LogHeader("Inventario del PC (sola lettura)");
		AllowCancel();
		BeginStep("Raccolta dell'inventario...");
		var (inventory, num, _) = await Inventory.CollectAsync(_runner, drivers: true, showKey: false, OnProcessLine);
		if (_runner.CancelRequested)
		{
			LogExit(num);
			return;
		}
		if (inventory.Hardware.Count == 0)
		{
			_opFailed = true;
			LogLine($"Inventario non disponibile (codice {num}).", Theme.Err);
			return;
		}
		_lastInventory = inventory;
		foreach (string item in inventory.SummaryLines())
		{
			LogLine("  " + item);
		}
		string text = Path.Combine(AppPaths.ReportDir, string.Format("{0}_Inventario_{1}_{2:yyyyMMdd_HHmmss}", "PCXX1", Cfg.OscuraNomePC ? "PC" : InterventionLog.SafeFileName(Environment.MachineName), DateTime.Now));
		try
		{
			File.WriteAllText(text + ".txt", string.Join(Environment.NewLine, inventory.FullText()) + Environment.NewLine + Environment.NewLine + "iSINAPSi · powered by Manuele overnext" + Environment.NewLine, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
			CsvText.SaveCsv(text + "_programmi.csv", inventory.ProgramsCsv());
			File.WriteAllText(text + ".json", Json.Serialize(inventory.ToJson()) + "\n", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			string[] array = new string[3] { ".txt", "_programmi.csv", ".json" };
			foreach (string text2 in array)
			{
				GeneratedFiles.Register(text + text2);
			}
			LogLine("Inventario salvato: " + text + ".txt (.csv dei programmi e .json accanto)", Theme.Ok);
			NotifyExport(text + "_programmi.csv", "Inventario salvato (.txt e .json nella stessa cartella)");
		}
		catch (Exception ex)
		{
			LogLine("Impossibile salvare l'inventario: " + ex.Message, Theme.Err);
		}
	}

	private async Task OnShowOemKey()
	{
		if (!Confirm("Mostrare la chiave di prodotto OEM completa salvata nel firmware?\n\nLa chiave compare solo in una finestra: non viene scritta nel registro attività, nei log né nei report. Mostrala solo al proprietario del PC."))
		{
			return;
		}
		LogHeader("Chiave OEM (richiesta esplicita)");
		BeginStep("Lettura della chiave OEM...");
		var (inventory, _, text) = await Inventory.CollectAsync(_runner, drivers: false, showKey: true, null);
		if (text == null)
		{
			LogLine(inventory.OemKeyPresent ? "Chiave presente ma non leggibile." : "Nessuna chiave OEM nel firmware (licenza digitale, retail o volume).", Theme.Warn);
			return;
		}
		FileLog.Write("Chiave OEM mostrata a schermo su richiesta dell'utente (non registrata).");
		LogLine("Chiave OEM mostrata in una finestra (non registrata): " + inventory.OemKeyMasked, Theme.TextDim);
		if ((int)MessageBox.Show((IWin32Window)(object)this, "Chiave OEM nel firmware:\n\n" + text + "\n\nCopiarla negli appunti?", "Chiave OEM - iSINAPSi PCXX1 Pro", (MessageBoxButtons)4, (MessageBoxIcon)64, (MessageBoxDefaultButton)256) != 6)
		{
			return;
		}
		try
		{
			Clipboard.SetText(text);
			LogLine("Chiave copiata negli appunti: ricordati di svuotarli.", Theme.Warn);
		}
		catch
		{
		}
	}

	private async Task OnAudit()
	{
		LogHeader("Audit di sicurezza (sola lettura)");
		AllowCancel();
		BeginStep("Controlli di sicurezza...");
		var (list, num) = await SecurityAudit.RunAsync(_runner, OnProcessLine);
		if (_runner.CancelRequested)
		{
			LogExit(num);
		}
		else if (list.Count == 0)
		{
			_opFailed = true;
			LogLine($"Nessun controllo eseguito (codice {num}).", Theme.Err);
		}
		else
		{
			_lastAudit = list;
			LogAudit(list);
		}
	}

	private void LogAudit(List<SecurityAudit.Item> items)
	{
		foreach (SecurityAudit.Item item in items.OrderByDescending((SecurityAudit.Item x) => x.State))
		{
			Color value = ((item.State == SecurityAudit.State.CRITICO) ? Theme.Err : ((item.State == SecurityAudit.State.AVVISO) ? Theme.Warn : ((item.State == SecurityAudit.State.OK) ? Theme.Ok : Theme.TextDim)));
			LogLine($"[{SecurityAudit.Label(item.State),-7}] {item.Area}: {item.Value}", value);
			if (item.Advice.Length > 0 && item.State >= SecurityAudit.State.AVVISO)
			{
				LogLine("          → " + item.Advice + ((item.Fix.Length > 0) ? " (correzione disponibile)" : ""), Theme.TextDim);
			}
		}
		LogLine("Riepilogo: " + SecurityAudit.Summary(items), (SecurityAudit.Worst(items) == SecurityAudit.State.CRITICO) ? Theme.Err : Theme.Accent);
		LogLine("Audit in sola lettura: nessuna impostazione è stata modificata. Non è una certificazione di sicurezza.", Theme.TextDim);
	}

	private async Task OnClientReport(bool pdf)
	{
		SaveClientFields();
		LogHeader("Report per il cliente" + (pdf ? " (PDF)" : ""));
		Steps(4);
		if (_lastInventory == null)
		{
			BeginStep("Inventario...");
			Inventory item = (await Inventory.CollectAsync(_runner, drivers: false, showKey: false, OnProcessLine)).Item1;
			if (item.Hardware.Count > 0)
			{
				_lastInventory = item;
			}
		}
		if (_lastSmart == null)
		{
			BeginStep("Salute dei dischi...");
			List<string> item2 = (await _runner.CaptureScriptAsync("SaluteDischi.ps1", "")).Item2;
			_lastSmart = ClientReport.SmartFrom(DiskHealth.Interpret(item2));
		}
		if (_lastAudit == null)
		{
			BeginStep("Audit di sicurezza...");
			List<SecurityAudit.Item> item3 = (await SecurityAudit.RunAsync(_runner, OnProcessLine)).Item1;
			if (item3.Count > 0)
			{
				_lastAudit = item3;
			}
		}
		BeginStep("Creazione del report...");
		ClientReport.Data data;
		if (_lastRun != null && !_lastRun.Prova)
		{
			data = Output.ToReportData(_lastRun, Cfg, Cfg.OscuraNomePC);
			ClientReport.Data data2 = data;
			if (data2.Inventory == null)
			{
				data2.Inventory = _lastInventory;
			}
			data2 = data;
			if (data2.Audit == null)
			{
				data2.Audit = _lastAudit;
			}
			if (data.Smart.Count == 0)
			{
				data.Smart.AddRange(_lastSmart);
			}
			data.Client = ClientName;
			data.Technician = Cfg.Tecnico;
		}
		else
		{
			data = new ClientReport.Data
			{
				Title = "Report di controllo",
				Client = ClientName,
				Technician = Cfg.Tecnico,
				HidePcName = Cfg.OscuraNomePC,
				Inventory = _lastInventory,
				Audit = _lastAudit
			};
			data.Smart.AddRange(_lastSmart ?? new List<(string, int)>());
		}
		data.FileOperations.AddRange(FileOpLog.Snapshot());
		if (pdf)
		{
			string text = ExportClientReportPdf(data);
			if (text != null)
			{
				LogIntervention(data, text);
			}
		}
		else
		{
			string text2 = ClientReport.Save(data, AppPaths.ReportDir);
			LogLine("Report salvato: " + text2, Theme.Ok);
			LogIntervention(data, text2);
			NotifyExport(text2, "Report per il cliente salvato");
			LogLine("Per il PDF usa «Esporta il report per il cliente in PDF» (creato dall'app, senza browser).", Theme.TextDim);
		}
	}

	private void LogIntervention(ClientReport.Data d, string file)
	{
		InterventionLog.Append(ClientName, new Dictionary<string, object>
		{
			["data"] = DateTime.Now,
			["pc"] = (Cfg.OscuraNomePC ? "(oscurato)" : Environment.MachineName),
			["tecnico"] = Cfg.Tecnico,
			["profilo"] = d.ProfileName,
			["esito"] = d.Outcome,
			["report"] = file
		});
	}

	private string? ExportClientReportPdf(ClientReport.Data d)
	{
		try
		{
			string text = ClientReport.SavePdf(d, AppPaths.ReportDir, LoadLogo());
			LogLine("Report PDF salvato: " + text, Theme.Ok);
			NotifyExport(text, "Report PDF per il cliente salvato");
			return text;
		}
		catch (Exception ex)
		{
			_opFailed = true;
			LogLine("Impossibile creare il PDF: " + ex.Message, Theme.Err);
			FileLog.Write("PDF del report non creato: " + ex);
			return null;
		}
	}

	private Task OnExportBookmarks()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		ZipPasswordForm zipPasswordForm = new ZipPasswordForm();
		string password;
		try
		{
			if ((int)((Form)zipPasswordForm).ShowDialog((IWin32Window)(object)this) != 1)
			{
				return Task.CompletedTask;
			}
			password = zipPasswordForm.Password;
		}
		finally
		{
			((IDisposable)(object)zipPasswordForm)?.Dispose();
		}
		FolderBrowserDialog val = new FolderBrowserDialog
		{
			Description = "Cartella in cui salvare i preferiti esportati (per esempio una chiavetta USB)",
			SelectedPath = AppPaths.ReportDir,
			ShowNewFolderButton = true
		};
		string selectedPath;
		try
		{
			if ((int)((CommonDialog)val).ShowDialog((IWin32Window)(object)this) != 1)
			{
				return Task.CompletedTask;
			}
			selectedPath = val.SelectedPath;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		LogHeader("Esportazione dei preferiti dei browser (senza password)" + ((password != null) ? " in zip AES-256" : ""));
		string text;
		List<BookmarkExport.Exported> list;
		List<string> list2;
		try
		{
			(text, list, list2) = BookmarkExport.ExportAll(selectedPath, password);
		}
		catch (Exception ex)
		{
			_opFailed = true;
			LogLine("Esportazione non riuscita: " + ex.Message, Theme.Err);
			return Task.CompletedTask;
		}
		finally
		{
			password = null;
		}
		foreach (BookmarkExport.Exported item in list)
		{
			LogLine($"{item.Browser} ({item.Profile}): {item.Count} preferiti → {Path.GetFileName(item.File)}", Theme.Ok);
		}
		foreach (string item2 in list2)
		{
			LogLine(item2, Theme.TextDim);
		}
		if (list.Count == 0)
		{
			LogLine("Nessun preferito trovato nei browser supportati di questo utente.", Theme.Warn);
			return Task.CompletedTask;
		}
		LogLine("Preferiti salvati in: " + text, Theme.Ok);
		LogLine("Sul nuovo PC: " + (text.EndsWith(".zip") ? "estrarre lo zip con la password, poi " : "") + "nel browser, Importa preferiti › File HTML. Le password dei siti non sono incluse.", Theme.TextDim);
		NotifyExport(text.EndsWith(".zip") ? text : (list.Select((BookmarkExport.Exported e) => e.File).FirstOrDefault(File.Exists) ?? text), "Preferiti esportati");
		return Task.CompletedTask;
	}

	private Control BuildRetePage()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected O, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected O, but got Unknown
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected O, but got Unknown
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Expected O, but got Unknown
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Expected O, but got Unknown
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Expected O, but got Unknown
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Expected O, but got Unknown
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Expected O, but got Unknown
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Expected O, but got Unknown
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Expected O, but got Unknown
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		FlowLayoutPanel val = NewPage();
		Section(val, "SCHEDE DI RETE");
		((Control)_adapterGrid).Size = new Size(410, 158);
		((Control)_adapterGrid).Margin = new Padding(0, 2, 0, 4);
		_adapterGrid.SelectionInfoChanged += delegate
		{
			FillAdapterFields();
			UpdateAdapterButtons();
		};
		((Control)val).Controls.Add((Control)(object)_adapterGrid);
		FlowLayoutPanel val2 = ButtonRow(val, ("Aggiorna elenco", "Rilegge le schede e scrive i dettagli nel registro attività", OnRefreshAdapters, false), ("Riattiva", "Riattiva la scheda disattivata selezionata", () => OnAdapterAdmin(enable: true), false), ("Disattiva...", "Disattiva la scheda selezionata (avviso se è in uso)", () => OnAdapterAdmin(enable: false), true));
		_btnReenable = (Button)((Control)val2).Controls[1];
		_btnDisable = (Button)((Control)val2).Controls[2];
		((Control)_btnReenable).BackColor = Theme.Ok;
		((Control)_btnReenable).ForeColor = Color.FromArgb(8, 47, 73);
		Note(val, "● Attiva   ○ Disattivata (riga attenuata, icona barrata)   ⚠ Cavo scollegato   ⚠ Nessun IP / APIPA 169.254.x.x (il DHCP non risponde). L'elenco si aggiorna da solo mentre la scheda RETE è aperta.");
		Section(val, "CONFIGURAZIONE IPv4 DELLA SCHEDA SELEZIONATA");
		FlowLayoutPanel val3 = new FlowLayoutPanel
		{
			AutoSize = true,
			Margin = new Padding(0, 0, 0, 2)
		};
		((Control)_rbDhcp).Text = "Automatico (DHCP)";
		((Control)_rbDhcp).AutoSize = true;
		_rbDhcp.Checked = true;
		((Control)_rbDhcp).ForeColor = Theme.Text;
		((Control)_rbStatic).Text = "IP statico";
		((Control)_rbStatic).AutoSize = true;
		((Control)_rbStatic).ForeColor = Theme.Text;
		_rbDhcp.CheckedChanged += delegate
		{
			UpdateIpFieldsEnabled();
		};
		((Control)val3).Controls.Add((Control)(object)_rbDhcp);
		((Control)val3).Controls.Add((Control)(object)_rbStatic);
		_lockable.Add((Control)(object)_rbDhcp);
		_lockable.Add((Control)(object)_rbStatic);
		((Control)val).Controls.Add((Control)(object)val3);
		TableLayoutPanel val4 = new TableLayoutPanel
		{
			ColumnCount = 2,
			AutoSize = true,
			Margin = new Padding(0, 0, 0, 2)
		};
		val4.ColumnStyles.Add(new ColumnStyle((SizeType)1, 140f));
		val4.ColumnStyles.Add(new ColumnStyle((SizeType)1, 270f));
		_txtIp = AddField(val4, "Indirizzo IP");
		_txtMask = AddField(val4, "Subnet mask");
		_txtGw = AddField(val4, "Gateway");
		_txtDns1 = AddField(val4, "DNS primario");
		_txtDns2 = AddField(val4, "DNS secondario");
		((Control)val).Controls.Add((Control)(object)val4);
		Note(val, "Con DHCP: lasciare vuoti i DNS per riceverli dal router, oppure impostarli a mano.");
		FlowLayoutPanel val5 = new FlowLayoutPanel
		{
			AutoSize = true,
			WrapContents = false,
			Margin = new Padding(0, 0, 0, 2)
		};
		int width = 98;
		(string, string, string)[] array = new(string, string, string)[4]
		{
			("Cloudflare", "1.1.1.1", "1.0.0.1"),
			("Google", "8.8.8.8", "8.8.4.4"),
			("Quad9", "9.9.9.9", "149.112.112.112"),
			("DNS automatici", "", "")
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, string, string) tuple = array[i];
			string item = tuple.Item1;
			string d1 = tuple.Item2;
			string d2 = tuple.Item3;
			Button val6 = Theme.Button(item, width, 30);
			((Control)val6).Margin = new Padding(0, 0, (!(item == "DNS automatici")) ? 6 : 0, 0);
			((Control)val6).Click += delegate
			{
				((Control)_txtDns1).Text = d1;
				((Control)_txtDns2).Text = d2;
			};
			_lockable.Add((Control)(object)val6);
			((Control)val5).Controls.Add((Control)(object)val6);
		}
		((Control)val).Controls.Add((Control)(object)val5);
		Tool(val, "Applica configurazione IPv4", "netsh interface ipv4 set address / set dnsservers", OnApplyIp, danger: true);
		UpdateIpFieldsEnabled();
		Section(val, "DIAGNOSTICA");
		FlowLayoutPanel val7 = new FlowLayoutPanel
		{
			AutoSize = true,
			Margin = new Padding(0, 0, 0, 2)
		};
		((Control)val7).Controls.Add((Control)new Label
		{
			Text = "Host",
			AutoSize = true,
			Margin = new Padding(0, 6, 6, 0)
		});
		_txtHost = Theme.Input(230);
		((Control)_txtHost).Text = "8.8.8.8";
		((Control)val7).Controls.Add((Control)(object)_txtHost);
		((Control)val7).Controls.Add((Control)new Label
		{
			Text = "Porta",
			AutoSize = true,
			Margin = new Padding(10, 6, 6, 0)
		});
		_txtPort = Theme.Input(70);
		((Control)_txtPort).Text = "443";
		((Control)val7).Controls.Add((Control)(object)_txtPort);
		((Control)val).Controls.Add((Control)(object)val7);
		ButtonRow(val, ("Ping", "ping -n 4 host", OnPingHost, false), ("Traceroute", "tracert -d host", OnTracert, false), ("Nslookup", "nslookup host", OnNslookup, false), ("Test porta", "Connessione TCP all'host e porta indicati", OnPortTest, false));
		Tool(val, "Test ping 8.8.8.8 e 1.1.1.1", "Verifica rapida della connettività Internet", OnPingDefault);
		Tool(val, "Speed test (Cloudflare)", "Latenza, jitter, download e upload in Mbps. Risultati indicativi", OnSpeedTest);
		BuildScannerSection(val);
		Section(val, "MANUTENZIONE");
		ButtonRow(val, ("Svuota cache DNS", "ipconfig /flushdns", OnFlushDns, false), ("Svuota cache ARP", "netsh interface ip delete arpcache", OnFlushArp, false));
		Tool(val, "Rilascia e rinnova IP", "ipconfig /release + /renew", OnRenewIp, danger: true);
		Tool(val, "Reset completo stack di rete", "winsock reset, int ip reset, flushdns, release/renew. Richiede riavvio", OnNetReset, danger: true);
		Section(val, "WI-FI");
		ButtonRow(val, ("Elenca profili Wi-Fi", "netsh wlan show profiles", OnWifiProfiles, false), ("Password Wi-Fi...", "Apre le impostazioni di Windows dove il proprietario può vedere la chiave (l'app non la legge)", OnWifiPassword, false));
		return (Control)(object)val;
	}

	private TextBox AddField(TableLayoutPanel grid, string label)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		grid.Controls.Add((Control)new Label
		{
			Text = label,
			AutoSize = true,
			Margin = new Padding(0, 6, 0, 0),
			ForeColor = Theme.TextDim
		});
		TextBox val = Theme.Input(266);
		((Control)val).Margin = new Padding(0, 2, 0, 2);
		grid.Controls.Add((Control)(object)val);
		_lockable.Add((Control)(object)val);
		return val;
	}

	private void UpdateIpFieldsEnabled()
	{
		bool @checked = _rbStatic.Checked;
		TextBox[] array = (TextBox[])(object)new TextBox[3] { _txtIp, _txtMask, _txtGw };
		foreach (TextBox val in array)
		{
			if (val != null)
			{
				((TextBoxBase)val).ReadOnly = !@checked;
			}
		}
	}

	private void UpdateAdapterButtons()
	{
		NetAdapters.Info selectedAdapter = SelectedAdapter;
		if (_btnReenable != null)
		{
			((Control)_btnReenable).Visible = selectedAdapter == null || selectedAdapter.State == NetAdapters.State.Disattivata;
			((Control)_btnDisable).Visible = selectedAdapter == null || selectedAdapter.State != NetAdapters.State.Disattivata;
		}
	}

	private void FillAdapterFields()
	{
		NetAdapters.Info selectedAdapter = SelectedAdapter;
		if (selectedAdapter != null)
		{
			(selectedAdapter.Dhcp ? _rbDhcp : _rbStatic).Checked = true;
			((Control)_txtIp).Text = selectedAdapter.Ip;
			((Control)_txtMask).Text = (int.TryParse(selectedAdapter.Prefix, out var result) ? PrefixToMask(result) : "");
			((Control)_txtGw).Text = selectedAdapter.Gateway;
			string[] array = selectedAdapter.Dns.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			((Control)_txtDns1).Text = ((array.Length != 0) ? array[0] : "");
			((Control)_txtDns2).Text = ((array.Length > 1) ? array[1] : "");
			UpdateIpFieldsEnabled();
		}
	}

	private static string PrefixToMask(int prefix)
	{
		int num;
		switch (prefix)
		{
		default:
			return "";
		case 1:
		case 2:
		case 3:
		case 4:
		case 5:
		case 6:
		case 7:
		case 8:
		case 9:
		case 10:
		case 11:
		case 12:
		case 13:
		case 14:
		case 15:
		case 16:
		case 17:
		case 18:
		case 19:
		case 20:
		case 21:
		case 22:
		case 23:
		case 24:
		case 25:
		case 26:
		case 27:
		case 28:
		case 29:
		case 30:
		case 31:
		case 32:
			num = -1 << 32 - prefix;
			break;
		case 0:
			num = 0;
			break;
		}
		uint num2 = (uint)num;
		return $"{num2 >> 24}.{(num2 >> 16) & 0xFFu}.{(num2 >> 8) & 0xFFu}.{num2 & 0xFFu}";
	}

	private static bool IsIPv4(string s)
	{
		if (IPAddress.TryParse(s.Trim(), out IPAddress address) && address.AddressFamily == AddressFamily.InterNetwork)
		{
			return s.Count((char c) => c == '.') == 3;
		}
		return false;
	}

	private static bool IsValidMask(string s)
	{
		if (!IsIPv4(s))
		{
			return false;
		}
		byte[] addressBytes = IPAddress.Parse(s.Trim()).GetAddressBytes();
		uint num = (uint)((addressBytes[0] << 24) | (addressBytes[1] << 16) | (addressBytes[2] << 8) | addressBytes[3]);
		if (num == 0)
		{
			return false;
		}
		uint num2 = ~num;
		return (num2 & (num2 + 1)) == 0;
	}

	private async Task OnRefreshAdapters()
	{
		LogHeader("Schede di rete");
		BeginStep("Lettura delle schede di rete...");
		List<NetAdapters.Info> list = await Task.Run(() => NetAdapters.Read());
		_adapterGrid.SetItems(list);
		LogAdapters(list);
	}

	private void LogAdapters(List<NetAdapters.Info> list)
	{
		foreach (NetAdapters.Info item in list)
		{
			LogLine(NetAdapters.Symbol(item.State) + " " + item.Name + "  [" + item.Desc + "]  " + NetAdapters.Label(item.State) + (item.InUse ? " · in uso" : ""), NetAdapters.ColorOf(item.State));
			if (item.State != NetAdapters.State.Disattivata)
			{
				LogLine("    Velocità: " + ((item.Speed == "") ? "-" : item.Speed) + "   MAC: " + ((item.Mac == "") ? "-" : item.Mac) + "   DHCP: " + (item.Dhcp ? "sì" : "no"), Theme.TextDim);
				LogLine("    IPv4: " + ((item.Ip == "") ? "-" : (item.Ip + "/" + item.Prefix)) + "   Gateway: " + ((item.Gateway == "") ? "-" : item.Gateway) + "   DNS: " + ((item.Dns == "") ? "-" : item.Dns), Theme.TextDim);
			}
		}
		if (list.Count == 0)
		{
			LogLine("Nessuna scheda trovata.", Theme.Warn);
		}
	}

	private async Task OnAdapterAdmin(bool enable)
	{
		NetAdapters.Info selectedAdapter = SelectedAdapter;
		if (selectedAdapter == null)
		{
			LogLine("Selezionare prima una scheda nell'elenco.", Theme.Warn);
			return;
		}
		if (enable && selectedAdapter.State != NetAdapters.State.Disattivata)
		{
			LogLine("La scheda «" + selectedAdapter.Name + "» è già attiva.", Theme.TextDim);
			return;
		}
		int activeCount = _adapterGrid.Items.Count((NetAdapters.Info x) => x.State == NetAdapters.State.Attiva);
		if (!(enable ? (!Confirm("Riattivare la scheda «" + selectedAdapter.Name + "»?")) : ((int)MessageBox.Show((IWin32Window)(object)this, NetAdapters.DisableWarning(selectedAdapter, activeCount) + "\n\nATTENZIONE: operazione eseguita sotto la tua responsabilità. Assicurati di avere un backup dei dati importanti prima di continuare.", "iSINAPSi PCXX1 Pro", (MessageBoxButtons)4, (MessageBoxIcon)(selectedAdapter.InUse ? 48 : 32), (MessageBoxDefaultButton)256) != 6)))
		{
			LogHeader((enable ? "Riattiva" : "Disattiva") + " scheda " + selectedAdapter.Name);
			LogLine("Win32_NetworkAdapter." + (enable ? "Enable" : "Disable") + "() su «" + selectedAdapter.Name + "»", Theme.Cmd);
			string guid = selectedAdapter.Guid;
			uint num = await Task.Run(() => NetAdapters.SetEnabled(guid, enable));
			LogLine((enable ? "Riattivazione: " : "Disattivazione: ") + NetAdapters.WmiResult(num) + ".", (num == 0) ? Theme.Ok : Theme.Err);
			if (num != 0)
			{
				_opFailed = true;
			}
			await Task.Delay(1500);
			_adapterGrid.RefreshNow();
		}
	}

	private async Task OnApplyIp()
	{
		NetAdapters.Info selectedAdapter = SelectedAdapter;
		if (selectedAdapter == null)
		{
			LogLine("Selezionare prima una scheda (Aggiorna elenco).", Theme.Warn);
			return;
		}
		string dns1 = ((Control)_txtDns1).Text.Trim();
		string dns2 = ((Control)_txtDns2).Text.Trim();
		string[] array = new string[2] { dns1, dns2 };
		foreach (string text in array)
		{
			if (text != "" && !IsIPv4(text))
			{
				LogLine("DNS non valido: " + text, Theme.Err);
				return;
			}
		}
		if (dns1 == "" && dns2 != "")
		{
			dns1 = dns2;
			dns2 = "";
		}
		string text2 = ((Control)_txtIp).Text.Trim();
		string text3 = ((Control)_txtMask).Text.Trim();
		string text4 = ((Control)_txtGw).Text.Trim();
		if (_rbStatic.Checked)
		{
			if (!IsIPv4(text2))
			{
				LogLine("Indirizzo IP non valido.", Theme.Err);
				return;
			}
			if (!IsValidMask(text3))
			{
				LogLine("Subnet mask non valida.", Theme.Err);
				return;
			}
			if (text4 != "" && !IsIPv4(text4))
			{
				LogLine("Gateway non valido.", Theme.Err);
				return;
			}
		}
		string text5 = (_rbStatic.Checked ? ("IP statico " + text2 + " / " + text3 + ", gateway " + ((text4 == "") ? "nessuno" : text4)) : "IP automatico (DHCP)");
		text5 += ((!(dns1 == "")) ? (", DNS " + dns1 + ((dns2 == "") ? "" : (" e " + dns2))) : (_rbStatic.Checked ? ", nessun DNS" : ", DNS automatici"));
		if (!Confirm("Applicare alla scheda \"" + selectedAdapter.Name + "\":\n" + text5 + "?\n\nLa connessione può cadere per qualche secondo: se sei collegato in remoto la sessione può interrompersi."))
		{
			return;
		}
		LogHeader("Configurazione IPv4 " + selectedAdapter.Name);
		Steps(2 + ((dns1 != "" && dns2 != "") ? 1 : 0) + 1);
		string netsh = ProcessRunner.Sys32("netsh.exe");
		string i = Q(selectedAdapter.Name);
		if (!_rbStatic.Checked)
		{
			await RunProcess(netsh, "interface ipv4 set address name=" + i + " source=dhcp", ProcessRunner.Oem);
		}
		else
		{
			await RunProcess(netsh, "interface ipv4 set address name=" + i + " source=static address=" + text2 + " mask=" + text3 + " gateway=" + ((text4 == "") ? "none" : text4), ProcessRunner.Oem);
		}
		if (dns1 == "")
		{
			if (!_rbStatic.Checked)
			{
				await RunProcess(netsh, "interface ipv4 set dnsservers name=" + i + " source=dhcp", ProcessRunner.Oem);
			}
			else
			{
				await RunProcess(netsh, "interface ipv4 set dnsservers name=" + i + " source=static address=none", ProcessRunner.Oem);
			}
		}
		else
		{
			await RunProcess(netsh, "interface ipv4 set dnsservers name=" + i + " source=static address=" + dns1 + " register=primary validate=no", ProcessRunner.Oem);
			if (dns2 != "")
			{
				await RunProcess(netsh, "interface ipv4 add dnsservers name=" + i + " address=" + dns2 + " index=2 validate=no", ProcessRunner.Oem);
			}
		}
		await RunProcess(ProcessRunner.Sys32("ipconfig.exe"), "/flushdns", ProcessRunner.Oem, logExit: false);
		LogLine("Configurazione applicata. Premere \"Aggiorna elenco\" per verificare.", Theme.Ok);
	}

	private string HostOrWarn()
	{
		string text = ((Control)_txtHost).Text.Trim();
		if (text == "" || !Regex.IsMatch(text, "^[A-Za-z0-9\\.\\-:]+$"))
		{
			LogLine("Inserire un host valido (nome o indirizzo IP).", Theme.Warn);
			return "";
		}
		return text;
	}

	private async Task OnPingHost()
	{
		string text = HostOrWarn();
		if (!(text == ""))
		{
			LogHeader("Ping " + text);
			AllowCancel();
			await RunProcess(ProcessRunner.Sys32("ping.exe"), "-n 4 " + text, ProcessRunner.Oem);
		}
	}

	private async Task OnTracert()
	{
		string text = HostOrWarn();
		if (!(text == ""))
		{
			LogHeader("Traceroute " + text);
			AllowCancel();
			await RunProcess(ProcessRunner.Sys32("tracert.exe"), "-d -h 30 " + text, ProcessRunner.Oem);
		}
	}

	private async Task OnNslookup()
	{
		string text = HostOrWarn();
		if (!(text == ""))
		{
			LogHeader("Nslookup " + text);
			AllowCancel();
			await RunProcess(ProcessRunner.Sys32("nslookup.exe"), text, ProcessRunner.Oem);
		}
	}

	private async Task OnPortTest()
	{
		string h = HostOrWarn();
		if (h == "")
		{
			return;
		}
		if (!int.TryParse(((Control)_txtPort).Text.Trim(), out var port) || port < 1 || port > 65535)
		{
			LogLine("Porta non valida (1-65535).", Theme.Warn);
			return;
		}
		LogHeader($"Test porta TCP {h}:{port}");
		AllowCancel();
		Stopwatch sw = Stopwatch.StartNew();
		using TcpClient client = new TcpClient();
		Task connect = client.ConnectAsync(h, port);
		Task task = await Task.WhenAny(new Task[2]
		{
			connect,
			Task.Delay(5000, _cts.Token)
		});
		sw.Stop();
		if (task == connect && !connect.IsFaulted && client.Connected)
		{
			LogLine($"Porta {port} APERTA su {h} (connessione in {sw.ElapsedMilliseconds} ms).", Theme.Ok);
		}
		else if (task == connect && connect.IsFaulted)
		{
			LogLine($"Porta {port} CHIUSA o non raggiungibile: {connect.Exception?.GetBaseException().Message}", Theme.Warn);
		}
		else
		{
			LogLine("Nessuna risposta entro 5 secondi (porta filtrata o host non raggiungibile).", Theme.Warn);
		}
	}

	private async Task OnPingDefault()
	{
		LogHeader("Test ping");
		Steps(2);
		AllowCancel();
		string[] array = new string[2] { "8.8.8.8", "1.1.1.1" };
		foreach (string text in array)
		{
			if (_runner.CancelRequested)
			{
				break;
			}
			await RunProcess(ProcessRunner.Sys32("ping.exe"), "-n 4 " + text, ProcessRunner.Oem);
		}
	}

	private async Task OnSpeedTest()
	{
		LogHeader("Speed test (speed.cloudflare.com)");
		AllowCancel();
		LogLine("Trasferisce circa 85 MB in download e 35 MB in upload. Attenzione alle connessioni a consumo.", Theme.TextDim);
		await SpeedTest.RunAsync(delegate(string s)
		{
			LogLine(s, s.StartsWith("RISULTATO") ? new Color?(Theme.Ok) : null);
		}, SetProgress, _cts.Token);
	}

	private async Task OnFlushDns()
	{
		LogHeader("Svuota cache DNS");
		await RunProcess(ProcessRunner.Sys32("ipconfig.exe"), "/flushdns", ProcessRunner.Oem);
	}

	private async Task OnFlushArp()
	{
		LogHeader("Svuota cache ARP");
		await RunProcess(ProcessRunner.Sys32("netsh.exe"), "interface ip delete arpcache", ProcessRunner.Oem);
	}

	private async Task OnRenewIp()
	{
		if (Confirm("Rilasciare e rinnovare l'indirizzo IP di tutte le schede?\n\nLa connessione cade per qualche secondo: se sei collegato in remoto (AnyDesk, RustDesk, RDP) la sessione può interrompersi."))
		{
			LogHeader("Rilascia e rinnova IP");
			Steps(2);
			await RunProcess(ProcessRunner.Sys32("ipconfig.exe"), "/release", ProcessRunner.Oem);
			if (!_runner.CancelRequested)
			{
				await RunProcess(ProcessRunner.Sys32("ipconfig.exe"), "/renew", ProcessRunner.Oem);
			}
		}
	}

	private async Task OnNetReset()
	{
		if (!Confirm("Eseguire il reset completo dello stack di rete?\n\nVerranno eseguiti: netsh winsock reset, netsh int ip reset, ipconfig /flushdns, ipconfig /release e /renew.\nLe impostazioni IP statiche e alcuni software di rete (VPN, firewall di terze parti) potrebbero dover essere riconfigurati. La sessione remota può cadere.\n\nAl termine è NECESSARIO riavviare il PC."))
		{
			return;
		}
		LogHeader("Reset completo stack di rete");
		Steps(6);
		if (!(await EnsureRestorePoint("Prima del reset di rete (iSINAPSi PCXX1)")))
		{
			return;
		}
		string item = ProcessRunner.Sys32("netsh.exe");
		string item2 = ProcessRunner.Sys32("ipconfig.exe");
		(string, string)[] array = new(string, string)[5]
		{
			(item, "winsock reset"),
			(item, "int ip reset"),
			(item2, "/flushdns"),
			(item2, "/release"),
			(item2, "/renew")
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (exe, args) = array[i];
			if (_runner.CancelRequested)
			{
				return;
			}
			await RunProcess(exe, args, ProcessRunner.Oem);
		}
		LogLine("Riavviare il PC per completare il reset.", Theme.Warn);
		MessageBox.Show((IWin32Window)(object)this, "Reset di rete completato.\n\nRiavviare il PC per renderlo effettivo.", "iSINAPSi PCXX1 Pro", (MessageBoxButtons)0, (MessageBoxIcon)64);
	}

	private async Task OnWifiProfiles()
	{
		LogHeader("Profili Wi-Fi");
		AllowCancel();
		await RunProcess(ProcessRunner.Sys32("netsh.exe"), "wlan show profiles", ProcessRunner.Oem);
	}

	private Task OnWifiPassword()
	{
		LogHeader("Password Wi-Fi");
		LogLine("Windows 11: Impostazioni › Rete e Internet › Wi-Fi › Gestisci reti note › (rete) › «Visualizza la chiave di sicurezza Wi-Fi».", Theme.TextDim);
		LogLine("Windows 10: Centro connessioni di rete › (rete Wi-Fi) › Proprietà wireless › Sicurezza › «Mostra caratteri».", Theme.TextDim);
		OpenTarget("ms-settings:network-wifisettings");
		return Task.CompletedTask;
	}

	private Control BuildRiparazionePage()
	{
		FlowLayoutPanel val = NewPage();
		Section(val, "PUNTI DI RIPRISTINO");
		Tool(val, "Crea punto di ripristino", "Checkpoint-Computer (max uno ogni 24 ore)", OnRestorePoint);
		Tool(val, "Apri Ripristino configurazione di sistema", "rstrui.exe", delegate
		{
			OpenTarget(ProcessRunner.Sys32("rstrui.exe"));
			return Task.CompletedTask;
		});
		Section(val, "FILE DI SISTEMA E IMMAGINE");
		Tool(val, "SFC /scannow", "Controllo integrità dei file di sistema", OnSfc, danger: true);
		Tool(val, "DISM CheckHealth", "Controllo rapido dello stato dell'immagine (sola lettura)", () => RunDism("/CheckHealth", modifies: false));
		Tool(val, "DISM ScanHealth", "Scansione completa dell'immagine (sola lettura, alcuni minuti)", () => RunDism("/ScanHealth", modifies: false));
		Tool(val, "DISM RestoreHealth", "Ripristino dell'immagine di Windows", () => RunDism("/RestoreHealth", modifies: true), danger: true);
		Note(val, "Ordine consigliato: DISM RestoreHealth, poi SFC /scannow.");
		Section(val, "RETE");
		Tool(val, "Reset completo stack di rete", "winsock reset, int ip reset, flushdns, release/renew. Richiede riavvio (stesso strumento della scheda Rete)", OnNetReset, danger: true);
		Note(val, "Le riparazioni si possono anche concatenare con la ricetta «Riparazione di Windows» (scheda Automazione).");
		Section(val, "DISCO");
		Tool(val, "Controllo disco C: online (chkdsk /scan)", "Scansione online del volume C: senza riavvio", OnChkdsk);
		return (Control)(object)val;
	}

	private async Task OnRestorePoint()
	{
		LogHeader("Punto di ripristino");
		int num = await RunScript("PuntoRipristino.ps1", string.Format("-Descrizione \"{0} manuale {1:dd-MM-yyyy HH.mm}\"", "iSINAPSi PCXX1", DateTime.Now));
		if (num == 0 || num == 2)
		{
			_restorePointThisSession = true;
		}
		LogLine(num switch
		{
			2 => "Nessun nuovo punto creato (ne esiste uno recente).", 
			0 => "Fatto.", 
			_ => "Creazione non riuscita.", 
		}, (num == 1) ? Theme.Err : Theme.Ok);
	}

	private async Task OnSfc()
	{
		if (Confirm("Avviare SFC /scannow?\n\nLa scansione richiede in genere 10-30 minuti e può sostituire file di sistema danneggiati."))
		{
			LogHeader("SFC /scannow");
			Steps(2);
			if (await EnsureRestorePoint("Prima di SFC (iSINAPSi PCXX1)"))
			{
				await RunProcess(ProcessRunner.Sys32("sfc.exe"), "/scannow", Encoding.Unicode);
				LogLine("Dettagli: C:\\Windows\\Logs\\CBS\\CBS.log", Theme.TextDim);
			}
		}
	}

	private async Task RunDism(string op, bool modifies)
	{
		if (modifies && !Confirm("Avviare DISM /Online /Cleanup-Image /RestoreHealth?\n\nRichiede connessione a Internet (o Windows Update attivo) e può durare 15-45 minuti."))
		{
			return;
		}
		LogHeader("DISM " + op);
		Steps((!modifies) ? 1 : 2);
		bool flag = modifies;
		if (flag)
		{
			flag = !(await EnsureRestorePoint("Prima di DISM (iSINAPSi PCXX1)"));
		}
		if (!flag)
		{
			if (!modifies)
			{
				AllowCancel();
			}
			await RunProcess(ProcessRunner.Sys32("Dism.exe"), "/Online /Cleanup-Image " + op, ProcessRunner.Oem);
			LogLine("Dettagli: C:\\Windows\\Logs\\DISM\\dism.log", Theme.TextDim);
		}
	}

	private async Task OnChkdsk()
	{
		LogHeader("chkdsk C: /scan");
		AllowCancel();
		await RunProcess(ProcessRunner.Sys32("chkdsk.exe"), "C: /scan", ProcessRunner.Oem);
	}

	private void BuildScannerSection(FlowLayoutPanel p)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected O, but got Unknown
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Expected O, but got Unknown
		Section(p, "SCANNER DI RETE (IP E MAC)");
		_cmbScan.DropDownStyle = (ComboBoxStyle)2;
		((Control)_cmbScan).Width = 410;
		((Control)_cmbScan).BackColor = Theme.BgInput;
		((Control)_cmbScan).ForeColor = Theme.Text;
		_cmbScan.FlatStyle = (FlatStyle)0;
		_cmbScan.SelectedIndexChanged += delegate
		{
			SuggestScanRange();
		};
		_lockable.Add((Control)(object)_cmbScan);
		((Control)p).Controls.Add((Control)(object)_cmbScan);
		FlowLayoutPanel val = new FlowLayoutPanel
		{
			AutoSize = true,
			WrapContents = false,
			Margin = new Padding(0, 2, 0, 2)
		};
		((Control)val).Controls.Add((Control)new Label
		{
			Text = "Intervallo",
			AutoSize = true,
			Margin = new Padding(0, 6, 6, 0)
		});
		_txtScanRange = Theme.Input(220);
		((Control)val).Controls.Add((Control)(object)_txtScanRange);
		_lockable.Add((Control)(object)_txtScanRange);
		Button val2 = Theme.Button("Schede", 104, 28);
		((Control)val2).Margin = new Padding(8, 0, 0, 0);
		((Control)val2).Click += delegate
		{
			LoadScanAdapters();
		};
		_lockable.Add((Control)(object)val2);
		((Control)val).Controls.Add((Control)(object)val2);
		((Control)p).Controls.Add((Control)(object)val);
		_lblScanNote = new Label
		{
			AutoSize = true,
			MaximumSize = new Size(410, 0),
			ForeColor = Theme.Warn,
			Margin = new Padding(0, 0, 0, 2),
			Text = ""
		};
		((Control)p).Controls.Add((Control)(object)_lblScanNote);
		Tool(p, "Scansiona la rete", "Ping in parallelo, tabella ARP, nomi DNS/NetBIOS, produttore dal MAC (registro IEEE). Massimo 1.024 indirizzi", OnNetScan);
		Note(p, "Esempi: 192.168.1.0/24, 192.168.1.10-192.168.1.50, 192.168.1.10-50. Scansiona solo reti tue o che sei autorizzato ad analizzare.");
		LoadScanAdapters();
	}

	private void LoadScanAdapters()
	{
		try
		{
			_scanAdapters = NetScanner.Adapters();
		}
		catch
		{
			_scanAdapters = new List<ScanAdapter>();
		}
		_cmbScan.Items.Clear();
		foreach (ScanAdapter scanAdapter in _scanAdapters)
		{
			_cmbScan.Items.Add((object)scanAdapter);
		}
		_cmbScan.Items.Add((object)"Intervallo personalizzato");
		((ListControl)_cmbScan).SelectedIndex = 0;
	}

	private void SuggestScanRange()
	{
		if (!(_cmbScan.SelectedItem is ScanAdapter scanAdapter))
		{
			((Control)_lblScanNote).Text = ((_scanAdapters.Count == 0) ? "Nessuna scheda IPv4 attiva: indicare l'intervallo a mano." : "");
			((Control)_lblScanNote).Visible = ((Control)_lblScanNote).Text != "";
		}
		else
		{
			((Control)_txtScanRange).Text = IpRange.Suggest(scanAdapter, out var reduced);
			((Control)_lblScanNote).Text = (reduced ? $"La rete della scheda è una /{scanAdapter.Prefix} (oltre 1.024 indirizzi): proposta la /24 di questo PC." : "");
			((Control)_lblScanNote).Visible = ((Control)_lblScanNote).Text != "";
		}
	}

	private async Task OnNetScan()
	{
		if (!IpRange.TryParse(((Control)_txtScanRange).Text, out uint first, out uint last, out string error))
		{
			MessageBox.Show((IWin32Window)(object)this, error, "iSINAPSi PCXX1 Pro", (MessageBoxButtons)0, (MessageBoxIcon)48);
			return;
		}
		uint num = last - first + 1;
		if ((int)MessageBox.Show((IWin32Window)(object)this, $"Analizzare {num:N0} indirizzi ({IpRange.ToText(first)} - {IpRange.ToText(last)})?\n\n" + "Usa la scansione solo su reti tue o che sei autorizzato ad analizzare: su reti altrui può violare regole interne o la legge.\n\nVengono inviati ping ICMP e richieste di nome (DNS, NetBIOS): nessuna porta viene sondata e nulla viene modificato.", "iSINAPSi PCXX1 Pro", (MessageBoxButtons)1, (MessageBoxIcon)64, (MessageBoxDefaultButton)0) != 1)
		{
			return;
		}
		LogHeader("Scanner di rete " + IpRange.ToText(first) + " - " + IpRange.ToText(last));
		AllowCancel();
		Steps(3);
		DateTime t0 = DateTime.Now;
		List<ScanHost> list = await NetScanner.ScanAsync(first, last, _scanAdapters, delegate(string s)
		{
			LogLine(s);
		}, BeginStep, SetProgress, _cts.Token);
		double totalSeconds = (DateTime.Now - t0).TotalSeconds;
		LogLine(string.Format("Trovati {0} dispositivi in {1:0} s ({2} con MAC, {3} con nome).", list.Count, totalSeconds, list.Count((ScanHost h) => h.Mac != ""), list.Count((ScanHost h) => h.Name != "")), Theme.Ok);
		foreach (ScanHost item in list)
		{
			LogLine(string.Format("  {0,-15} {1,-17} {2,-30} {3}{4}", item.IpText, item.Mac, Cut(item.Vendor, 30), item.Name, (item.Note != "") ? ("  [" + item.Note + "]") : ""));
		}
		string range = IpRange.ToText(first) + " - " + IpRange.ToText(last);
		ScanResultsForm scanResultsForm = new ScanResultsForm(this, list, range);
		try
		{
			((Form)scanResultsForm).ShowDialog((IWin32Window)(object)this);
		}
		finally
		{
			((IDisposable)(object)scanResultsForm)?.Dispose();
		}
	}

	private static string Cut(string s, int n)
	{
		if (s.Length <= n)
		{
			return s;
		}
		return s.Substring(0, n - 1) + "~";
	}

	internal void ExportScan(IWin32Window owner, List<ScanHost> hosts, string range, bool pdf)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Invalid comparison between Unknown and I4
		bool showPc = true;
		if (pdf)
		{
			bool? flag = AskShowPcName();
			if (!flag.HasValue)
			{
				return;
			}
			showPc = flag.Value;
		}
		string text = DateTime.Now.ToString("yyyyMMdd_HHmmss");
		SaveFileDialog val = new SaveFileDialog
		{
			Filter = (pdf ? "Documento PDF (*.pdf)|*.pdf" : "CSV per Excel (*.csv)|*.csv"),
			FileName = "PCXX1_Scansione_" + text + "." + (pdf ? "pdf" : "csv"),
			InitialDirectory = AppPaths.ReportDir
		};
		try
		{
			if ((int)((CommonDialog)val).ShowDialog(owner) != 1)
			{
				return;
			}
			string text2 = $"Scansione di rete {range} - {DateTime.Now:dd/MM/yyyy HH:mm} - {hosts.Count} dispositivi";
			if (pdf)
			{
				PdfReport pdfReport = new PdfReport
				{
					Landscape = true,
					FontSize = 7.5f
				};
				List<string> list = new List<string> { text2, "" };
				list.AddRange(NetScanner.TextTable(hosts, pdfReport.CharsPerLine));
				list.Add("");
				list.Add("Produttore dal prefisso OUI: registro pubblico IEEE MA-L incorporato. MAC locale/casuale = indirizzo privato del dispositivo.");
				list.Add("Gli host che bloccano ping e ARP non compaiono. Analizzare solo reti proprie o autorizzate.");
				if (!WritePdf(((FileDialog)val).FileName, "Scansione di rete " + range, list, showPc, landscape: true, 7.5f))
				{
					return;
				}
			}
			else
			{
				try
				{
					NetScanner.SaveCsv(((FileDialog)val).FileName, hosts, text2);
					GeneratedFiles.Register(((FileDialog)val).FileName);
				}
				catch (Exception ex)
				{
					LogLine("Impossibile salvare il CSV: " + ex.Message, Theme.Err);
					return;
				}
			}
			LogLine((pdf ? "PDF" : "CSV") + " della scansione salvato: " + ((FileDialog)val).FileName, Theme.Ok);
			ExportNotice.Show(owner, ((FileDialog)val).FileName, (pdf ? "PDF" : "CSV") + " della scansione salvato");
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private Control BuildSistemaPage()
	{
		FlowLayoutPanel val = NewPage();
		Section(val, "INFORMAZIONI");
		Tool(val, "Report di sistema", "CPU, RAM, dischi/SMART, seriale e BIOS, versione e attivazione di Windows, rete. Salvato in .txt", OnReport);
		Tool(val, "Report batteria (powercfg)", "powercfg /batteryreport: report HTML su capacità e usura della batteria", OnBatteryReport);
		Note(val, "I report vengono salvati in " + AppPaths.ReportDir);
		BuildHardwareSection(val);
		BuildBsodSection(val);
		Section(val, "PROGRAMMI");
		Tool(val, "Programmi all'avvio", "Elenco in sola lettura (Win32_StartupCommand)", OnStartup);
		Tool(val, "Programmi installati", "Elenco in sola lettura dalle chiavi Uninstall", OnInstalled);
		ButtonRow(val, ("App installate", "Apre Impostazioni > App installate per disinstallare", delegate
		{
			OpenTarget("ms-settings:appsfeatures");
			return Task.CompletedTask;
		}, false), ("Programmi e funzionalità", "Apre appwiz.cpl", delegate
		{
			OpenTarget("appwiz.cpl");
			return Task.CompletedTask;
		}, false));
		Section(val, "INTERFACCIA");
		Tool(val, "Riavvia Esplora risorse", "Termina explorer.exe: Windows riavvia la shell", OnRestartExplorer, danger: true);
		Tool(val, "Reset cache Microsoft Store (wsreset)", "Esegue wsreset.exe", OnWsReset);
		return (Control)(object)val;
	}

	private async Task OnReport()
	{
		LogHeader("Report di sistema");
		AllowCancel();
		List<string> lines = new List<string>();
		_lastPct = -1;
		BeginStep("Raccolta delle informazioni di sistema...");
		int code = await _runner.RunScriptAsync("ReportSistema.ps1", "", delegate(string l)
		{
			if (!l.StartsWith("##PROGRESS|", StringComparison.Ordinal))
			{
				lines.Add(l);
			}
			OnProcessLine(l);
		});
		if (_runner.CancelRequested)
		{
			LogExit(code);
			return;
		}
		try
		{
			string text = Path.Combine(AppPaths.ReportDir, string.Format("{0}_Report_{1}_{2:yyyyMMdd_HHmmss}.txt", "PCXX1", Environment.MachineName, DateTime.Now));
			string contents = string.Join(Environment.NewLine, lines) + Environment.NewLine + Environment.NewLine + "iSINAPSi · powered by Manuele overnext" + Environment.NewLine;
			File.WriteAllText(text, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
			GeneratedFiles.Register(text);
			LogLine("Report salvato: " + text, Theme.Ok);
			string text2 = Path.ChangeExtension(text, ".pdf");
			if (WritePdf(text2, "Report di sistema", lines, showPc: true))
			{
				LogLine("Report PDF salvato: " + text2, Theme.Ok);
				NotifyExport(text2, "Report di sistema salvato");
			}
		}
		catch (Exception ex)
		{
			LogLine("Impossibile salvare il report: " + ex.Message, Theme.Err);
		}
	}

	private async Task OnBatteryReport()
	{
		LogHeader("Report batteria");
		AllowCancel();
		string file = Path.Combine(AppPaths.ReportDir, $"battery-report_{Environment.MachineName}_{DateTime.Now:yyyyMMdd_HHmmss}.html");
		if (await RunProcess(ProcessRunner.Sys32("powercfg.exe"), "/batteryreport /output " + Q(file), ProcessRunner.Oem) == 0 && File.Exists(file))
		{
			GeneratedFiles.Register(file);
			LogLine("Report batteria salvato: " + file, Theme.Ok);
			NotifyExport(file, "Report batteria salvato");
		}
		else
		{
			LogLine("Report non generato: il PC potrebbe non avere una batteria.", Theme.Warn);
		}
	}

	private async Task OnStartup()
	{
		LogHeader("Programmi all'avvio (sola lettura)");
		AllowCancel();
		int num = await RunScript("ProgrammiAvvio.ps1");
		if (num != 0)
		{
			LogExit(num);
		}
	}

	private async Task OnInstalled()
	{
		LogHeader("Programmi installati (sola lettura)");
		AllowCancel();
		int num = await RunScript("ProgrammiInstallati.ps1");
		if (num != 0)
		{
			LogExit(num);
		}
	}

	private async Task OnRestartExplorer()
	{
		if (!Confirm("Riavviare Esplora risorse?\n\nBarra delle applicazioni e finestre delle cartelle verranno chiuse e riaperte. I documenti aperti nelle altre applicazioni non vengono toccati."))
		{
			return;
		}
		LogHeader("Riavvio Esplora risorse");
		Process[] processesByName = Process.GetProcessesByName("explorer");
		foreach (Process process in processesByName)
		{
			try
			{
				process.Kill();
				LogLine($"Terminato explorer.exe (PID {process.Id}).");
			}
			catch (Exception ex)
			{
				LogLine("Impossibile terminare explorer: " + ex.Message, Theme.Err);
			}
		}
		for (int i = 0; i < 12; i++)
		{
			await Task.Delay(500);
			if (Process.GetProcessesByName("explorer").Any())
			{
				LogLine("Esplora risorse riavviato da Windows.", Theme.Ok);
				return;
			}
		}
		OpenTarget(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe"));
		LogLine("Esplora risorse avviato manualmente.", Theme.Ok);
	}

	private async Task OnWsReset()
	{
		LogHeader("Reset cache Microsoft Store");
		await RunProcess(ProcessRunner.Sys32("wsreset.exe"), "", ProcessRunner.Oem);
		LogLine("Al termine Windows apre il Microsoft Store.", Theme.TextDim);
	}

	private Control BuildStrumentiPage()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		FlowLayoutPanel val = NewPage();
		Section(val, "ASSISTENZA REMOTA - MANUHELP");
		Tool(val, "ManuHelp: pagina di download di RustDesk", "Apre nel browser la pagina ufficiale delle release di RustDesk (https://github.com/rustdesk/rustdesk/releases/latest)", OnManuHelp);
		Note(val, "RustDesk è software di terze parti (licenza AGPL-3.0): iSINAPSi PCXX1 apre solo la pagina ufficiale di download, non lo scarica, non lo installa e non lo configura.");
		Section(val, "FILE HOSTS");
		Tool(val, "Modifica file hosts (con backup)", "Editor del file hosts: backup automatico e flush DNS al salvataggio", OnHosts, danger: true);
		Section(val, "STRUMENTI DI WINDOWS");
		FlowLayoutPanel val2 = new FlowLayoutPanel
		{
			AutoSize = true,
			WrapContents = true,
			MaximumSize = new Size(414, 0),
			Margin = new Padding(0, 2, 0, 2)
		};
		(string, string, string)[] array = new(string, string, string)[20]
		{
			("Gestione dispositivi", "devmgmt.msc", ""),
			("Servizi", "services.msc", ""),
			("Visualizzatore eventi", "eventvwr.msc", ""),
			("Gestione disco", "diskmgmt.msc", ""),
			("Gestione computer", "compmgmt.msc", ""),
			("Utilità di pianificazione", "taskschd.msc", ""),
			("Configurazione di sistema", "msconfig.exe", ""),
			("Informazioni di sistema", "msinfo32.exe", ""),
			("Gestione attività", "taskmgr.exe", ""),
			("Monitoraggio risorse", "resmon.exe", ""),
			("Pannello di controllo", "control.exe", ""),
			("Connessioni di rete", "ncpa.cpl", ""),
			("Proprietà del sistema", "sysdm.cpl", ""),
			("Opzioni risparmio energia", "powercfg.cpl", ""),
			("Windows Defender Firewall", "firewall.cpl", ""),
			("Dispositivi e stampanti", "control.exe", "printers"),
			("Editor del Registro", "regedit.exe", ""),
			("Prompt dei comandi", "cmd.exe", ""),
			("PowerShell", "powershell.exe", ""),
			("Impostazioni", "ms-settings:", "")
		};
		int width = 202;
		for (int i = 0; i < array.Length; i++)
		{
			(string, string, string) tuple = array[i];
			Button val3 = Theme.Button(tuple.Item1, width, 32);
			((Control)val3).Margin = new Padding(0, 0, (i % 2 == 0) ? 6 : 0, 5);
			string target = tuple.Item2;
			string args = tuple.Item3;
			new ToolTip().SetToolTip((Control)(object)val3, (target + " " + args).Trim());
			((Control)val3).Click += delegate
			{
				OpenTarget(target, args);
			};
			((Control)val2).Controls.Add((Control)(object)val3);
		}
		((Control)val).Controls.Add((Control)(object)val2);
		Note(val, "Gli strumenti vengono aperti con i privilegi di amministratore dell'app.");
		BuildManutenzioneSection(val);
		return (Control)(object)val;
	}

	private async Task OnHosts()
	{
		LogHeader("Editor file hosts");
		HostsEditorForm hostsEditorForm = new HostsEditorForm();
		try
		{
			if ((int)((Form)hostsEditorForm).ShowDialog((IWin32Window)(object)this) != 1)
			{
				LogLine("Nessuna modifica salvata.", Theme.TextDim);
				return;
			}
			LogLine("File hosts salvato. Backup: " + hostsEditorForm.BackupCreated, Theme.Ok);
		}
		finally
		{
			((IDisposable)(object)hostsEditorForm)?.Dispose();
		}
		await RunProcess(ProcessRunner.Sys32("ipconfig.exe"), "/flushdns", ProcessRunner.Oem);
	}

	private Control BuildWindowsUpdatePage()
	{
		FlowLayoutPanel val = NewPage();
		Section(val, "STATO");
		Tool(val, "Stato di Windows Update", "Servizi, attività BloccoWU, criterio NoAutoUpdate, aggiornamenti scaricati (sola lettura)", OnWUStatus);
		Tool(val, "Apri Windows Update (Impostazioni)", "ms-settings:windowsupdate", delegate
		{
			OpenTarget("ms-settings:windowsupdate");
			return Task.CompletedTask;
		});
		Section(val, "BLOCCO (LOGICA BloccoWU)");
		Tool(val, "Blocca Windows Update", "Criteri, servizi, attività pianificate, pausa; attività \\iSINAPSi\\BloccoWU", OnBlockWU, danger: true);
		Tool(val, "Ripristina Windows Update", "Annulla il blocco e riattiva gli aggiornamenti", OnRestoreWU, danger: true);
		Section(val, "PULIZIA");
		Tool(val, "Elimina aggiornamenti scaricati", "Svuota SoftwareDistribution\\Download (stesso strumento della scheda Pulizia)", OnCleanWU, danger: true);
		BuildUpdateSections(val);
		return (Control)(object)val;
	}

	private async Task OnWUStatus()
	{
		LogHeader("Stato di Windows Update");
		AllowCancel();
		await RunScript("StatoWU.ps1");
	}

	private async Task OnBlockWU()
	{
		if (Confirm("Bloccare Windows Update su questo PC?\n\nVerranno applicati criteri, disattivati servizi e attività di aggiornamento e registrata l'attività \\iSINAPSi\\BloccoWU che riapplica il blocco all'avvio e ogni 6 ore.\n\nIl PC non riceverà più aggiornamenti di sicurezza finché non si usa \"Ripristina Windows Update\"."))
		{
			LogHeader("Blocco Windows Update");
			Steps(2);
			if (await EnsureRestorePoint("Prima del blocco Windows Update (iSINAPSi PCXX1)"))
			{
				LogExit(await RunScript("Blocca_WindowsUpdate.ps1"));
				LogLine("Riavviare il PC per completare. Log: C:\\ProgramData\\BloccoWU\\BloccoWU.log", Theme.Warn);
			}
		}
	}

	private async Task OnRestoreWU()
	{
		if (Confirm("Ripristinare Windows Update?\n\nVerranno rimossi i criteri del blocco, riattivati servizi e attività e rimossa l'attività BloccoWU (anche quella creata dalle versioni precedenti).\n\nAttenzione: viene rimossa l'intera chiave dei criteri di Windows Update; eventuali criteri aziendali o WSUS preesistenti andranno reimpostati."))
		{
			LogHeader("Ripristino Windows Update");
			Steps(2);
			if (await EnsureRestorePoint("Prima del ripristino Windows Update (iSINAPSi PCXX1)"))
			{
				LogExit(await RunScript("Ripristina_WindowsUpdate.ps1"));
			}
		}
	}
}
