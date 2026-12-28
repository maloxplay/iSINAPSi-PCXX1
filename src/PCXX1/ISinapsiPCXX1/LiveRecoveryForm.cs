using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class LiveRecoveryForm : Form
{
	private readonly Action<string, Color?> _log;
	private readonly ComboBox _vols = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 520 };
	private readonly Label _mode = new Label { AutoSize = true, ForeColor = Theme.Yellow, Font = new Font("Segoe UI Semibold", 11f) };
	private readonly Label _health = new Label { AutoSize = false, Height = 48, Width = 720, ForeColor = Theme.Text };
	private readonly ListBox _packages = new ListBox { Width = 720, Height = 140, BackColor = Theme.MatrixBg, ForeColor = Theme.Matrix, Font = new Font("Consolas", 9f) };
	private readonly ListBox _drivers = new ListBox { Width = 720, Height = 110, BackColor = Theme.MatrixBg, ForeColor = Theme.Matrix, Font = new Font("Consolas", 9f) };
	private readonly TextBox _bitlocker = Theme.Input(280);
	private readonly ProgressPanel _prog = new ProgressPanel();
	private readonly TextBox _out = new TextBox { Multiline = true, ScrollBars = ScrollBars.Both, ReadOnly = true, BackColor = Theme.MatrixBg, ForeColor = Theme.Matrix, Font = new Font("Consolas", 9f), Dock = DockStyle.Fill };
	private List<OfflineInstall> _found = new List<OfflineInstall>();
	private List<DismPackage> _pkg = new List<DismPackage>();
	private List<DismDriver> _drv = new List<DismDriver>();

	public LiveRecoveryForm(Action<string, Color?> log)
	{
		_log = log;
		Text = "Pronto Soccorso Live - " + AppPaths.ProductName;
		StartPosition = FormStartPosition.CenterParent;
		Size = new Size(980, 760);
		MinimumSize = new Size(860, 640);
		BackColor = Theme.BgApp;
		ForeColor = Theme.Text;
		Font = new Font("Segoe UI", 9.5f);
		AutoScaleMode = AutoScaleMode.Dpi;

		Panel top = new Panel { Dock = DockStyle.Top, Height = 168, Padding = new Padding(12) };
		_mode.Text = WinPeDetect.ModeLabel();
		_mode.Location = new Point(12, 10);
		Label hint = new Label
		{
			Text = "Rileva le installazioni Windows offline (USB/SATA o dischi del PC). Prima di ogni modifica: backup hive e controllo salute disco.",
			AutoSize = false,
			Location = new Point(12, 36),
			Size = new Size(920, 32),
			ForeColor = Theme.TextDim
		};
		_vols.Location = new Point(12, 72);
		Button scan = Theme.Button("Rileva volumi Windows", 180, 30);
		scan.Location = new Point(544, 70);
		scan.Click += async (_, __) => await ScanAsync();
		_bitlocker.Location = new Point(12, 110);
		Button unlock = Theme.Button("Sblocca BitLocker", 150, 30);
		unlock.Location = new Point(304, 108);
		unlock.Click += async (_, __) => await UnlockAsync();
		Button health = Theme.Button("Salute disco", 120, 30);
		health.Location = new Point(464, 108);
		health.Click += async (_, __) => await HealthAsync();
		_health.Location = new Point(596, 108);
		top.Controls.AddRange(new Control[] { _mode, hint, _vols, scan, _bitlocker, unlock, health, _health });

		FlowLayoutPanel actions = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 86, Padding = new Padding(10, 4, 10, 4), WrapContents = true };
		actions.Controls.Add(Btn("Backup hive SYSTEM/SOFTWARE", async () => await BackupHivesAsync()));
		actions.Controls.Add(Btn("RevertPendingActions", async () => await RunDismAsync(DismBcdCommands.RevertPending(NeedDrive()), "Annullamento azioni in sospeso")));
		actions.Controls.Add(Btn("Elenca pacchetti", async () => await ListPackagesAsync()));
		actions.Controls.Add(Btn("Rimuovi pacchetto selezionato", async () => await RemovePackageAsync(), true));
		actions.Controls.Add(Btn("Elenca driver", async () => await ListDriversAsync()));
		actions.Controls.Add(Btn("Rimuovi driver selezionato", async () => await RemoveDriverAsync(), true));
		actions.Controls.Add(Btn("Pausa Windows Update", async () => await PauseWuAsync(), true));
		actions.Controls.Add(Btn("SFC offline", async () => await RunSfcAsync()));
		actions.Controls.Add(Btn("Triage BSOD / eventi", async () => await TriageAsync()));
		actions.Controls.Add(Btn("Servizi di terze parti", async () => await ListServicesAsync()));
		actions.Controls.Add(Btn("Safe Mode minimo", async () => await SafeModeAsync(false), true));
		actions.Controls.Add(Btn("Safe Mode + rete", async () => await SafeModeAsync(true), true));
		actions.Controls.Add(Btn("Ripara avvio (GPT/MBR)", async () => await RepairBootAsync(), true));
		actions.Controls.Add(Btn("Esporta (CSV, HTML, PDF)", async () => { Export(); await Task.CompletedTask; }));

		SplitContainer split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 280 };
		Panel lists = new Panel { Dock = DockStyle.Fill };
		_packages.Dock = DockStyle.Top;
		_drivers.Dock = DockStyle.Fill;
		lists.Controls.Add(_drivers);
		lists.Controls.Add(_packages);
		split.Panel1.Controls.Add(lists);
		split.Panel2.Controls.Add(_out);

		_prog.Dock = DockStyle.Bottom;
		Controls.Add(split);
		Controls.Add(actions);
		Controls.Add(top);
		Controls.Add(_prog);
		Shown += async (_, __) => await ScanAsync();
		Resize += (_, __) =>
		{
			hint.Width = Math.Max(400, ClientSize.Width - 36);
			_health.Width = Math.Max(180, ClientSize.Width - 610);
		};
	}

	private Button Btn(string text, Func<Task> click, bool danger = false)
	{
		Button b = Theme.Button(text, Math.Max(150, text.Length * 8), 28, danger);
		b.Click += async (_, __) =>
		{
			try
			{
				await click();
			}
			catch (Exception ex)
			{
				Write("Errore: " + ex.Message, Theme.Err);
			}
		};
		return b;
	}

	private string NeedDrive()
	{
		if (_vols.SelectedItem is OfflineInstall inst)
		{
			return inst.Drive;
		}
		throw new InvalidOperationException("Selezionare un volume Windows offline.");
	}

	private OfflineInstall NeedInstall()
	{
		if (_vols.SelectedItem is OfflineInstall inst)
		{
			return inst;
		}
		throw new InvalidOperationException("Selezionare un volume Windows offline.");
	}

	private async Task ScanAsync()
	{
		_prog.Begin("Rilevamento volumi");
		_found = await Task.Run(() => OfflineWindows.Scan());
		_vols.Items.Clear();
		foreach (OfflineInstall inst in _found)
		{
			try
			{
				string bde = OfflineWindows.RunCapture(ProcessRunner.Sys32("manage-bde.exe"), DismBcdCommands.ManageBdeStatus(inst.Drive));
				BitLockerInfo info = DismBcdCommands.ParseBitLocker(bde);
				inst.BitLockerLocked = info.Locked;
				inst.BitLockerRaw = bde;
			}
			catch
			{
			}
			_vols.Items.Add(inst);
		}
		_vols.DisplayMember = "";
		_vols.Format += (_, e) =>
		{
			if (e.ListItem is OfflineInstall i)
			{
				e.Value = i.Drive + "  Windows " + i.Version + "  build " + i.Build + "  " + i.PartitionStyle + (i.BitLockerLocked ? "  BITLOCKER BLOCCATO" : "");
			}
		};
		if (_vols.Items.Count > 0)
		{
			_vols.SelectedIndex = 0;
		}
		_prog.Finish(ProgressOutcome.Completed);
		Write(_found.Count == 0 ? "Nessuna installazione Windows offline trovata." : ("Trovate " + _found.Count + " installazioni."), _found.Count == 0 ? Theme.Warn : Theme.Ok);
	}

	private async Task UnlockAsync()
	{
		OfflineInstall inst = NeedInstall();
		string key = _bitlocker.Text.Trim();
		string args = DismBcdCommands.ManageBdeUnlock(inst.Drive, key);
		_prog.Begin("Sblocco BitLocker");
		string output = await Task.Run(() => OfflineWindows.RunCapture(ProcessRunner.Sys32("manage-bde.exe"), args));
		Write(output, Theme.Text);
		_prog.Finish(ProgressOutcome.Completed);
	}

	private async Task HealthAsync()
	{
		string drive = NeedDrive();
		_prog.Begin("Salute disco");
		string report = await Task.Run(() =>
		{
			try
			{
				return OfflineWindows.RunCapture(ProcessRunner.PowerShellExe, "-NoProfile -ExecutionPolicy RemoteSigned -Command \"Get-PhysicalDisk | Select-Object FriendlyName,HealthStatus,OperationalStatus,MediaType | Format-List; Get-PhysicalDisk | Get-StorageReliabilityCounter | Select-Object Temperature,Wear,ReadErrorsTotal,WriteErrorsTotal | Format-List\"");
			}
			catch (Exception ex)
			{
				return "Salute disco non disponibile: " + ex.Message;
			}
		});
		bool bad = report.IndexOf("Unhealthy", StringComparison.OrdinalIgnoreCase) >= 0 || report.IndexOf("Warning", StringComparison.OrdinalIgnoreCase) >= 0;
		_health.Text = bad ? "ATTENZIONE: disco in avviso o guasto. Evitare riparazioni rischiose." : "Salute disco: nessun avviso evidente dai contatori Windows.";
		_health.ForeColor = bad ? Theme.Err : Theme.Ok;
		Write(report, bad ? Theme.Err : Theme.Ok);
		_prog.Finish(ProgressOutcome.Completed);
		_log("Salute disco pre-intervento su " + drive + ": " + (bad ? "AVVISO" : "OK"), bad ? Theme.Err : Theme.Ok);
	}

	private async Task BackupHivesAsync()
	{
		string drive = NeedDrive();
		_prog.Begin("Backup hive");
		string dest = await Task.Run(() => OfflineWindows.BackupHives(drive, Path.Combine(AppPaths.BackupDir, "Offline")));
		Write("Backup hive salvato in " + dest, Theme.Ok);
		_prog.Finish(ProgressOutcome.Completed);
	}

	private async Task RunDismAsync(string args, string title)
	{
		await EnsureSafeAsync();
		_prog.Begin(title);
		string output = await Task.Run(() => OfflineWindows.RunCapture(ProcessRunner.Sys32("dism.exe"), args));
		Write(output, Theme.Text);
		_prog.Finish(ProgressOutcome.Completed);
	}

	private async Task ListPackagesAsync()
	{
		string drive = NeedDrive();
		_prog.Begin("Elenco pacchetti");
		string output = await Task.Run(() => OfflineWindows.RunCapture(ProcessRunner.Sys32("dism.exe"), DismBcdCommands.GetPackages(drive)));
		_pkg = DismBcdCommands.ParsePackages(output);
		_packages.Items.Clear();
		foreach (DismPackage p in _pkg)
		{
			_packages.Items.Add((p.Highlight ? "★ " : "  ") + p.Identity + "  " + p.State + "  " + (p.InstallTime?.ToString("dd/MM/yyyy") ?? ""));
		}
		Write(output, Theme.TextDim);
		_prog.Finish(ProgressOutcome.Completed);
	}

	private async Task RemovePackageAsync()
	{
		if (_packages.SelectedIndex < 0 || _packages.SelectedIndex >= _pkg.Count)
		{
			throw new InvalidOperationException("Selezionare un pacchetto.");
		}
		DismPackage p = _pkg[_packages.SelectedIndex];
		if (MessageBox.Show(this, "Rimuovere il pacchetto?\n\n" + p.Identity, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
		{
			return;
		}
		await RunDismAsync(DismBcdCommands.RemovePackage(NeedDrive(), p.Identity), "Rimozione pacchetto");
	}

	private async Task ListDriversAsync()
	{
		_prog.Begin("Elenco driver");
		string output = await Task.Run(() => OfflineWindows.RunCapture(ProcessRunner.Sys32("dism.exe"), DismBcdCommands.GetDrivers(NeedDrive())));
		_drv = DismBcdCommands.ParseDrivers(output).Where(d => !d.Inbox).ToList();
		_drivers.Items.Clear();
		foreach (DismDriver d in _drv)
		{
			_drivers.Items.Add(d.PublishedName + "  " + d.OriginalName + "  " + d.Provider);
		}
		Write(output, Theme.TextDim);
		_prog.Finish(ProgressOutcome.Completed);
	}

	private async Task RemoveDriverAsync()
	{
		if (_drivers.SelectedIndex < 0 || _drivers.SelectedIndex >= _drv.Count)
		{
			throw new InvalidOperationException("Selezionare un driver.");
		}
		DismDriver d = _drv[_drivers.SelectedIndex];
		if (MessageBox.Show(this, "Rimuovere il driver " + d.PublishedName + "?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
		{
			return;
		}
		await RunDismAsync(DismBcdCommands.RemoveDriver(NeedDrive(), d.PublishedName), "Rimozione driver");
	}

	private async Task PauseWuAsync()
	{
		await EnsureSafeAsync();
		_prog.Begin("Pausa Windows Update");
		string until = await Task.Run(() => OfflineWindows.PauseWindowsUpdate(NeedDrive()));
		Write("Windows Update in pausa fino a " + until, Theme.Ok);
		_prog.Finish(ProgressOutcome.Completed);
	}

	private async Task RunSfcAsync()
	{
		await EnsureSafeAsync();
		_prog.Begin("SFC offline");
		string output = await Task.Run(() => OfflineWindows.RunCapture(ProcessRunner.Sys32("sfc.exe"), DismBcdCommands.SfcOffline(NeedDrive())));
		Write(output, Theme.Text);
		_prog.Finish(ProgressOutcome.Completed);
	}

	private async Task TriageAsync()
	{
		OfflineInstall inst = NeedInstall();
		_prog.Begin("Triage BSOD");
		await Task.Run(() =>
		{
			List<Bsod.Dump> dumps = OfflineBsod.ScanMinidumps(inst.WindowsDir);
			BeginInvoke((Action)(() =>
			{
				Write("Minidump: " + dumps.Count, Theme.Accent);
				foreach (Bsod.Dump d in dumps)
				{
					string code = d.Valid ? ("0x" + d.Code.ToString("X8")) : d.Error;
					string suspects = string.Join(", ", Bsod.Suspects(d.Drivers).Take(6));
					Write(d.When.ToString("dd/MM/yyyy HH:mm") + "  " + Path.GetFileName(d.File) + "  " + code + (suspects != "" ? "  sospetti: " + suspects : ""), Theme.Warn);
				}
				foreach (string line in OfflineBsod.CriticalEvents(inst.WindowsDir))
				{
					Write(line, Theme.Text);
				}
			}));
		});
		_prog.Finish(ProgressOutcome.Completed);
	}

	private async Task ListServicesAsync()
	{
		_prog.Begin("Servizi offline");
		List<OfflineService> list = await Task.Run(() => OfflineWindows.ListThirdPartyServices(NeedDrive()));
		Write("Servizi/driver di terze parti: " + list.Count, Theme.Accent);
		foreach (OfflineService s in list)
		{
			Write(s.Name + "  Start=" + s.Start + "  " + s.ImagePath, Theme.Text);
		}
		if (list.Count > 0 && MessageBox.Show(this, "Disattivare (Start=4) il primo servizio elencato?\n\n" + list[0].Name, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
		{
			await EnsureSafeAsync();
			await Task.Run(() => OfflineWindows.DisableService(NeedDrive(), list[0].Name));
			Write("Disattivato: " + list[0].Name, Theme.Ok);
		}
		_prog.Finish(ProgressOutcome.Completed);
	}

	private async Task SafeModeAsync(bool networking)
	{
		OfflineInstall inst = NeedInstall();
		await EnsureSafeAsync();
		string store = DismBcdCommands.BcdStore(inst.Drive, inst.PartitionStyle == "GPT");
		if (!File.Exists(store))
		{
			store = File.Exists(inst.Drive.TrimEnd('\\') + @"\Boot\BCD") ? inst.Drive.TrimEnd('\\') + @"\Boot\BCD" : store;
		}
		_prog.Begin("Safe Mode");
		string output = await Task.Run(() => OfflineWindows.RunCapture(ProcessRunner.Sys32("bcdedit.exe"), DismBcdCommands.SafeMode(store, networking)));
		Write(output, Theme.Text);
		_prog.Finish(ProgressOutcome.Completed);
	}

	private async Task RepairBootAsync()
	{
		OfflineInstall inst = NeedInstall();
		string style = inst.PartitionStyle;
		if (style != "GPT" && style != "MBR")
		{
			throw new InvalidOperationException("Stile di partizione non riconosciuto: riparazione non avviata.");
		}
		if (MessageBox.Show(this, "Riparare l'avvio " + style + " su " + inst.Drive + "?\n\nVerranno salvati settore di avvio e BCD. Nessun dato utente e nessuna tabella partizioni verranno modificati.", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
		{
			return;
		}
		await EnsureSafeAsync();
		_prog.Begin("Riparazione avvio");
		string backup = await Task.Run(() => PartitionStyle.BackupBootSector(inst.Drive, Path.Combine(AppPaths.BackupDir, "Boot")));
		Write("Backup settore/BCD: " + backup, Theme.Ok);
		if (style == "GPT")
		{
			string efi = FindEfiDrive() ?? inst.Drive;
			string output = await Task.Run(() => OfflineWindows.RunCapture(ProcessRunner.Sys32("bcdboot.exe"), DismBcdCommands.BcdBootUefi(inst.Drive, efi)));
			Write(output, Theme.Text);
		}
		else
		{
			string bootsect = await Task.Run(() => OfflineWindows.RunCapture(ProcessRunner.Sys32("bootsect.exe"), DismBcdCommands.BootsectNt60(inst.Drive)));
			Write(bootsect, Theme.Text);
			string output = await Task.Run(() => OfflineWindows.RunCapture(ProcessRunner.Sys32("bcdboot.exe"), DismBcdCommands.BcdBootBios(inst.Drive, inst.Drive)));
			Write(output, Theme.Text);
		}
		_prog.Finish(ProgressOutcome.Completed);
	}

	private async Task EnsureSafeAsync()
	{
		string drive = NeedDrive();
		string dest = await Task.Run(() => OfflineWindows.BackupHives(drive, Path.Combine(AppPaths.BackupDir, "Offline")));
		Write("Backup automatico hive: " + dest, Theme.Ok);
	}

	private string? FindEfiDrive()
	{
		foreach (DriveInfo d in DriveInfo.GetDrives())
		{
			try
			{
				if (d.IsReady && Directory.Exists(Path.Combine(d.Name, "EFI", "Microsoft", "Boot")))
				{
					return d.Name.TrimEnd('\\');
				}
			}
			catch
			{
			}
		}
		return null;
	}

	private void Export()
	{
		ExportData data = new ExportData
		{
			Title = "Pronto Soccorso Live",
			Outcome = WinPeDetect.ModeLabel()
		};
		data.Lines.Add((_out.Text, "info"));
		ExportService.SaveAs(this, data, "PCXX1_ProntoSoccorsoLive", Environment.MachineName, null);
	}

	private void Write(string text, Color color)
	{
		_out.AppendText(text.TrimEnd() + Environment.NewLine);
		_log(text, color);
	}
}
