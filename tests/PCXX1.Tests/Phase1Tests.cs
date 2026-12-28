using ISinapsiPCXX1;
using Xunit;

namespace PCXX1.Tests;

public class Phase1Tests
{
	[Fact]
	public void WinPe_rileva_MiniNT_e_unita_X()
	{
		Assert.True(WinPeDetect.IsWinPe(_ => null, () => true));
		Assert.True(WinPeDetect.IsWinPe(k => k is "SystemDrive" or "SYSTEMDRIVE" ? "X:" : null, () => false));
		Assert.True(WinPeDetect.IsWinPe(k => k == "MININT" ? "1" : null, () => false));
		Assert.False(WinPeDetect.IsWinPe(k => k is "SystemDrive" or "SYSTEMDRIVE" ? "C:" : null, () => false));
	}

	[Fact]
	public void Dism_costruisce_comandi_offline()
	{
		Assert.Equal("/Image:D:\\ /Cleanup-Image /RevertPendingActions", DismBcdCommands.RevertPending("D"));
		Assert.Equal("/Image:E:\\ /Get-Packages /Format:Table", DismBcdCommands.GetPackages("e:"));
		Assert.Equal("/Image:C:\\ /Remove-Package /PackageName:Package_for_KB123", DismBcdCommands.RemovePackage("C:", "Package_for_KB123"));
		Assert.Equal("/Image:C:\\ /Remove-Driver /Driver:oem12.inf", DismBcdCommands.RemoveDriver("C:", "oem12.inf"));
		Assert.Equal("/scannow /offbootdir=C:\\ /offwindir=C:\\Windows", DismBcdCommands.SfcOffline("C:"));
		Assert.Throws<ArgumentException>(() => DismBcdCommands.RemoveDriver("C:", "driver.inf"));
	}

	[Fact]
	public void Bcd_e_BitLocker_costruiscono_comandi()
	{
		Assert.Equal(@"C:\Windows /s S: /f UEFI", DismBcdCommands.BcdBootUefi("C:", "S:"));
		Assert.Equal(@"C:\Windows /s C: /f BIOS", DismBcdCommands.BcdBootBios("C:", "C:"));
		Assert.Equal("/nt60 C: /mbr", DismBcdCommands.BootsectNt60("C:"));
		Assert.Contains("safeboot network", DismBcdCommands.SafeMode(@"C:\Boot\BCD", networking: true));
		Assert.Contains("safeboot minimal", DismBcdCommands.SafeMode(@"C:\Boot\BCD", networking: false));
		string key = "111111-222222-333333-444444-555555-666666-777777-888888";
		Assert.Contains("-RecoveryPassword " + key, DismBcdCommands.ManageBdeUnlock("D:", key));
		Assert.Throws<ArgumentException>(() => DismBcdCommands.ManageBdeUnlock("D:", "chiave-corta"));
	}

	[Fact]
	public void Parser_pacchetti_ordina_dal_piu_recente()
	{
		string output = """
			Package Identity : Stato : Tipo versione : Data installazione
			Package_for_KB111~31bf3856ad364e35~amd64~~10.0.1.0  Installed  Update  01/01/2024 10:00
			Package_for_RollupFix~31bf3856ad364e35~amd64~~10.0.2.0  Installed  Update  15/11/2026 08:30
			""";
		List<DismPackage> pkgs = DismBcdCommands.ParsePackages(output);
		Assert.Equal(2, pkgs.Count);
		Assert.Contains("RollupFix", pkgs[0].Identity);
		Assert.True(pkgs[0].Highlight);
	}

	[Fact]
	public void Parser_driver_e_BitLocker()
	{
		string drivers = "oem12.inf    nvlddmkm.inf    No    NVIDIA\r\noem1.inf     usb.inf         Yes    Microsoft";
		List<DismDriver> list = DismBcdCommands.ParseDrivers(drivers);
		Assert.Contains(list, d => d.PublishedName.Equals("oem12.inf", StringComparison.OrdinalIgnoreCase));
		BitLockerInfo locked = DismBcdCommands.ParseBitLocker("Lock Status: Locked\nProtection Status: Protection On");
		Assert.True(locked.Locked);
		BitLockerInfo open = DismBcdCommands.ParseBitLocker("Lock Status: Unlocked\nProtection Status: Protection On");
		Assert.False(open.Locked);
	}

	[Theory]
	[InlineData(@"C:\hiberfil.sys", "Ibernazione", "Attenzione")]
	[InlineData(@"C:\pagefile.sys", "File di paging", "Critico di sistema")]
	[InlineData(@"C:\Windows\WinSxS", "Archivio componenti", "Critico di sistema")]
	[InlineData(@"C:\Windows\SoftwareDistribution\Download", "Cache Windows Update", "Sicuro")]
	[InlineData(@"C:\Users\Mario\AppData\Local\Temp\foo.tmp", "Temporanei utente", "Sicuro")]
	[InlineData(@"D:\posta\archivio.pst", "Archivio Outlook", "Attenzione")]
	public void Dizionario_spiega_elementi_noti(string path, string title, string risk)
	{
		FileExplanation ex = FileExplain.Explain(path);
		Assert.Equal(title, ex.Title);
		Assert.Equal(risk, FileExplain.RiskLabel(ex.Risk));
		Assert.False(string.IsNullOrWhiteSpace(ex.Action));
	}

	[Fact]
	public void Quarantena_sposta_e_ripristina_con_hash()
	{
		string root = Path.Combine(Path.GetTempPath(), "pcxx1-q-" + Guid.NewGuid().ToString("N"));
		string srcDir = Path.Combine(root, "src");
		string qDir = Path.Combine(root, "q");
		Directory.CreateDirectory(srcDir);
		string file = Path.Combine(srcDir, "nota.txt");
		File.WriteAllText(file, "contenuto di prova");
		string hash = QuarantineStore.HashFile(file);
		try
		{
			QuarantineManifest man = QuarantineStore.MoveToQuarantine(new[] { file }, qDir);
			Assert.False(File.Exists(file));
			Assert.Single(man.Items);
			Assert.Equal(hash, man.Items[0].Sha256);
			Assert.True(File.Exists(Path.Combine(qDir, man.Session, "manifest.json")));
			QuarantineManifest? loaded = QuarantineStore.ReadManifest(Path.Combine(qDir, man.Session, "manifest.json"));
			Assert.NotNull(loaded);
			Assert.Equal(1, QuarantineStore.RestoreSession(loaded!, verifyHash: true));
			Assert.True(File.Exists(file));
			Assert.Equal(hash, QuarantineStore.HashFile(file));
		}
		finally
		{
			try { Directory.Delete(root, true); } catch { }
		}
	}

	[Fact]
	public void Script_WinPE_non_include_binari_Microsoft()
	{
		string script = WinPeBuilder.GenerateScript(@"C:\Temp\PCXX1-WinPE", @"C:\Tools\PCXX1.exe", autoLaunch: true, useLocalWinRe: false);
		Assert.Contains("copype.cmd", script);
		Assert.Contains("WinPE-NetFx", script);
		Assert.Contains("PCXX1.exe", script);
		Assert.Contains("Nessun file Microsoft", script);
		Assert.DoesNotContain("gratuita", script, StringComparison.OrdinalIgnoreCase);
		Assert.Contains("overnext", script);
		Assert.DoesNotContain("Overnext", script);
		Assert.DoesNotContain("ELECTROSYSTEM", script);
	}

	[Fact]
	public void Firma_e_marchio_rispettano_le_regole()
	{
		Assert.Equal("iSINAPSi · powered by Manuele overnext", Brand.PoweredBy);
		Assert.DoesNotContain("Overnext", Brand.PoweredBy);
		Assert.DoesNotContain("ELECTROSYSTEM", Brand.PoweredBy);
	}
}
