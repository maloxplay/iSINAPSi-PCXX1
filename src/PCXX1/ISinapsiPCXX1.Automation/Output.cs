using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace ISinapsiPCXX1.Automation;

internal static class Output
{
	public static ClientReport.Data ToReportData(RunResult r, Settings s, bool hidePc)
	{
		ClientReport.Data data = new ClientReport.Data
		{
			Title = "Report di intervento",
			Client = r.Cliente,
			Technician = r.Tecnico,
			HidePcName = hidePc,
			Date = r.Inizio,
			ProfileName = r.Profilo,
			Outcome = r.Esito,
			DryRun = r.Prova,
			RebootRequired = r.RiavvioRichiesto,
			Inventory = r.Inventario,
			Audit = r.Audit,
			SpaceBefore = r.SpazioPrima,
			SpaceAfter = r.SpazioDopo
		};
		data.Smart.AddRange(r.Smart);
		data.WindowsUpdates.AddRange(r.WindowsUpdate);
		data.WingetUpdates.AddRange(r.Winget.Select((Winget.Package w) => w.ToString()));
		foreach (StepResult item in r.Passi)
		{
			data.Steps.Add(new ClientReport.Step
			{
				Name = item.Nome,
				Action = item.Azione,
				Outcome = StepResult.StatusText(item.Esito),
				Message = item.Messaggio,
				DurationMs = item.DurataMs,
				Modifies = item.Modifica
			});
		}
		if (r.PuntoRipristino != "non necessario")
		{
			data.Notes = "Punto di ripristino: " + r.PuntoRipristino + ".";
		}
		return data;
	}

	public static List<string> Write(Profile p, RunResult r, Settings s, string reportDir, string? jsonPath, bool hidePc, Action<string, LogKind> log)
	{
		List<string> list = new List<string>();
		string text = r.Inizio.ToString("yyyyMMdd_HHmmss");
		string text2 = (hidePc ? "PC" : InterventionLog.SafeFileName(Environment.MachineName));
		try
		{
			if (p.ReportHtml)
			{
				r.ReportHtml = ClientReport.Save(ToReportData(r, s, hidePc), reportDir);
				list.Add(r.ReportHtml);
				log("Report per il cliente: " + r.ReportHtml, LogKind.Ok);
			}
		}
		catch (Exception ex)
		{
			log("Report HTML non creato: " + ex.Message, LogKind.Err);
		}
		try
		{
			if (jsonPath != null || p.ReportJson)
			{
				string text3 = jsonPath ?? Path.Combine(reportDir, "PCXX1_Risultato_" + text2 + "_" + text + ".json");
				string directoryName = Path.GetDirectoryName(Path.GetFullPath(text3));
				if (!string.IsNullOrEmpty(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				r.FileJson = text3;
				File.WriteAllText(text3, Json.Serialize(r.ToJson()) + "\n", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
				try
				{
					GeneratedFiles.Register(text3);
				}
				catch
				{
				}
				list.Add(text3);
				log("Risultato JSON: " + text3, LogKind.Dim);
			}
		}
		catch (Exception ex2)
		{
			log("Risultato JSON non scritto: " + ex2.Message, LogKind.Err);
		}
		if (!r.Prova)
		{
			string text4 = InterventionLog.Append(r.Cliente, new Dictionary<string, object>
			{
				["data"] = r.Inizio,
				["pc"] = (hidePc ? "(oscurato)" : Environment.MachineName),
				["tecnico"] = r.Tecnico,
				["profilo"] = r.Profilo,
				["esito"] = r.Esito,
				["codiceUscita"] = r.CodiceUscita,
				["recuperatoByte"] = r.Recuperato,
				["report"] = r.ReportHtml,
				["passi"] = ((IEnumerable<StepResult>)r.Passi).Select((Func<StepResult, object>)((StepResult x) => x.Id + ":" + StepResult.StatusText(x.Esito))).ToList()
			});
			if (text4 != null)
			{
				log("Registro interventi: " + text4, LogKind.Dim);
			}
		}
		return list;
	}
}
