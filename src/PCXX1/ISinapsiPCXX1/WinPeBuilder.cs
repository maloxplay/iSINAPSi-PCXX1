using System;
using System.IO;
using System.Text;

namespace ISinapsiPCXX1;

internal static class WinPeBuilder
{
	public static string GenerateScript(string outputDir, string pcxx1Exe, bool autoLaunch, bool useLocalWinRe)
	{
		if (string.IsNullOrWhiteSpace(outputDir))
		{
			throw new ArgumentException("Cartella di destinazione mancante.");
		}
		StringBuilder sb = new StringBuilder();
		sb.AppendLine("@echo off");
		sb.AppendLine("REM iSINAPSi PCXX1 - creazione guidata di un supporto WinPE sul PC del tecnico.");
		sb.AppendLine("REM Questo script NON include e NON ridistribuisce file Microsoft.");
		sb.AppendLine("REM Serve Windows ADK + componente WinPE, oppure WinRE gia' presente sul PC.");
		sb.AppendLine("REM " + Brand.PoweredBy);
		sb.AppendLine("setlocal");
		sb.AppendLine("set OUT=" + Quote(outputDir));
		sb.AppendLine("set APP=" + Quote(pcxx1Exe));
		sb.AppendLine("if not exist \"%APP%\" (echo Eseguibile PCXX1 non trovato: %APP% & exit /b 1)");
		sb.AppendLine("mkdir \"%OUT%\" 2>nul");
		if (useLocalWinRe)
		{
			sb.AppendLine("echo Uso WinRE locale (reagentc / copia winre.wim) se disponibile...");
			sb.AppendLine("if exist \"%SystemRoot%\\System32\\Recovery\\Winre.wim\" (");
			sb.AppendLine("  copy /y \"%SystemRoot%\\System32\\Recovery\\Winre.wim\" \"%OUT%\\winpe.wim\"");
			sb.AppendLine(") else (");
			sb.AppendLine("  echo WinRE non trovato. Installare Windows ADK e ripetere con l'opzione ADK.");
			sb.AppendLine("  exit /b 2");
			sb.AppendLine(")");
		}
		else
		{
			sb.AppendLine("set ADK=%ProgramFiles(x86)%\\Windows Kits\\10\\Assessment and Deployment Kit");
			sb.AppendLine("if not exist \"%ADK%\\Windows Preinstallation Environment\\copype.cmd\" (");
			sb.AppendLine("  echo Windows ADK / WinPE non trovato. Installarlo dal sito Microsoft, poi rilanciare.");
			sb.AppendLine("  exit /b 2");
			sb.AppendLine(")");
			sb.AppendLine("call \"%ADK%\\Windows Preinstallation Environment\\copype.cmd\" amd64 \"%OUT%\\work\"");
			sb.AppendLine("if errorlevel 1 exit /b 3");
			sb.AppendLine("dism /Mount-Image /ImageFile:\"%OUT%\\work\\media\\sources\\boot.wim\" /Index:1 /MountDir:\"%OUT%\\work\\mount\"");
			sb.AppendLine("dism /Image:\"%OUT%\\work\\mount\" /Add-Package /PackagePath:\"%ADK%\\Windows Preinstallation Environment\\amd64\\WinPE_OCs\\WinPE-NetFx.cab\"");
			sb.AppendLine("dism /Image:\"%OUT%\\work\\mount\" /Add-Package /PackagePath:\"%ADK%\\Windows Preinstallation Environment\\amd64\\WinPE_OCs\\it-it\\WinPE-NetFx_it-it.cab\"");
		}
		sb.AppendLine("mkdir \"%OUT%\\media\\PCXX1\" 2>nul");
		sb.AppendLine("copy /y \"%APP%\" \"%OUT%\\media\\PCXX1\\PCXX1.exe\"");
		if (autoLaunch)
		{
			sb.AppendLine("echo Avvio automatico di PCXX1 richiesto: aggiungere in startnet.cmd la riga seguente dopo wpeinit:");
			sb.AppendLine("echo   %%~d0\\PCXX1\\PCXX1.exe");
		}
		sb.AppendLine("echo Copia PCXX1 completata. Creare ISO/USB con gli strumenti ADK (MakeWinPEMedia) sul PC del tecnico.");
		sb.AppendLine("echo MakeWinPEMedia /ISO \"%OUT%\\work\" \"%OUT%\\PCXX1-WinPE.iso\"");
		sb.AppendLine("echo MakeWinPEMedia /UFD \"%OUT%\\work\" X:");
		sb.AppendLine("echo Nessun file Microsoft e' incluso in questo script.");
		sb.AppendLine("endlocal");
		return sb.ToString();
	}

	private static string Quote(string path)
	{
		return "\"" + (path ?? "").Replace("\"", "") + "\"";
	}
}
