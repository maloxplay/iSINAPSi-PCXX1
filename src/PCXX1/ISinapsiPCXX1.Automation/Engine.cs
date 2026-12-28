using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace ISinapsiPCXX1.Automation;

internal static class Engine
{
	public static string? CheckConditions(Profile.Step step, RunContext ctx, StepStatus? previous)
	{
		if (step.Se == null)
		{
			return null;
		}
		foreach (KeyValuePair<string, object> item in step.Se)
		{
			switch (item.Key)
			{
			case "admin":
				if (ctx.Probe.IsAdmin() != (bool)item.Value)
				{
					return ((bool)item.Value) ? "servono i privilegi di amministratore" : "eseguito solo senza privilegi";
				}
				break;
			case "winget":
				if (ctx.Probe.HasWinget() != (bool)item.Value)
				{
					return ((bool)item.Value) ? "winget non è presente" : "winget è presente";
				}
				break;
			case "dominio":
				if (ctx.Probe.InDomain() != (bool)item.Value)
				{
					return ((bool)item.Value) ? "il PC non è in un dominio" : "il PC è in un dominio";
				}
				break;
			case "portatile":
				if (ctx.Probe.HasBattery() != (bool)item.Value)
				{
					return ((bool)item.Value) ? "nessuna batteria (non è un portatile)" : "è un portatile";
				}
				break;
			case "spazioLiberoGBMinoreDi":
			{
				double num = ctx.Probe.SystemFreeGB();
				if (!(num < (double)item.Value))
				{
					return $"spazio libero {num:0.0} GB, non inferiore a {(double)item.Value:0} GB";
				}
				break;
			}
			case "buildMinima":
			{
				int num2 = ctx.Probe.WindowsBuild();
				if ((double)num2 < (double)item.Value)
				{
					return $"build di Windows {num2} inferiore a {(double)item.Value:0}";
				}
				break;
			}
			case "esitoPrecedente":
			{
				string text = (string)item.Value;
				string text2 = ((previous == StepStatus.Ok) ? "ok" : ((previous.GetValueOrDefault() == StepStatus.Errore) ? "errore" : "nessuno"));
				if (text2 != text)
				{
					return "esito del passo precedente: " + text2;
				}
				break;
			}
			}
		}
		return null;
	}

	public static async Task<RunResult> RunAsync(Profile profile, RunContext ctx)
	{
		RunResult res = ctx.Result;
		res.Profilo = profile.Nome;
		res.Fonte = profile.Source;
		res.Prova = ctx.DryRun;
		res.Cliente = ctx.Client;
		res.Tecnico = ctx.Technician;
		res.Inizio = DateTime.Now;
		ctx.Log("Profilo: " + profile.Nome + ((profile.Descrizione.Length > 0) ? (" - " + profile.Descrizione) : ""), LogKind.Header);
		if (ctx.DryRun)
		{
			ctx.Log("PROVA A VUOTO: nessuna modifica, vengono eseguiti solo i passi in sola lettura.", LogKind.Warn);
		}
		else if (profile.Modifies && !ctx.Confirmed)
		{
			ctx.Log("Conferma mancante: i passi che modificano il sistema vengono solo mostrati (riga di comando: aggiungere --si).", LogKind.Warn);
		}
		res.SpazioPrima = ctx.Probe.SpaceSnapshot();
		bool stop = false;
		bool restoreDone = !profile.PuntoRipristino;
		StepStatus? previous = null;
		int i = 0;
		foreach (Profile.Step step in profile.Passi)
		{
			i++;
			ActionDef def = Actions.Get(step.Azione);
			StepResult sr = new StepResult
			{
				Id = step.Id,
				Azione = step.Azione,
				Nome = step.Nome,
				Modifica = def.Modifies
			};
			res.Passi.Add(sr);
			string tag = $"[{i}/{profile.Passi.Count}] {step.Nome}";
			ctx.BeginStep?.Invoke(step.Nome);
			if (ctx.Token.IsCancellationRequested || ctx.Runner.CancelRequested)
			{
				sr.Esito = StepStatus.Annullato;
				sr.Messaggio = "interrotto dall'utente";
				res.Annullato = true;
				continue;
			}
			if (stop)
			{
				sr.Esito = StepStatus.Saltato;
				sr.Messaggio = "saltato: un passo precedente è fallito (fermaSuErrore)";
				ctx.Log(tag + ": saltato dopo un errore", LogKind.Dim);
				continue;
			}
			string text = CheckConditions(step, ctx, previous);
			if (text != null)
			{
				sr.Esito = StepStatus.Saltato;
				sr.Messaggio = "condizione non soddisfatta: " + text;
				ctx.Log(tag + ": saltato (" + text + ")", LogKind.Dim);
				continue;
			}
			if (def.Modifies && (ctx.DryRun || !ctx.Confirmed))
			{
				sr.Esito = StepStatus.Prova;
				sr.Messaggio = "verrebbe eseguito: " + def.Preview(step);
				if (!ctx.DryRun)
				{
					res.ConfermaMancante = true;
				}
				ctx.Log(tag + ": " + sr.Messaggio, LogKind.Warn);
				continue;
			}
			if (def.Modifies && step.Conferma && ctx.ConfirmStep != null && !ctx.ConfirmStep(step.Nome + "\n\n" + def.Preview(step)))
			{
				sr.Esito = StepStatus.Annullato;
				sr.Messaggio = "non confermato dall'utente";
				ctx.Log(tag + ": non confermato", LogKind.Warn);
				continue;
			}
			if (def.Modifies && !restoreDone)
			{
				restoreDone = true;
				if (!((ctx.RestorePoint == null) ? (await DefaultRestorePoint(ctx, profile.Nome)) : (await ctx.RestorePoint("Prima del profilo " + profile.Nome + " (iSINAPSi PCXX1)"))))
				{
					sr.Esito = StepStatus.Annullato;
					sr.Messaggio = "annullato: punto di ripristino non creato";
					res.Annullato = true;
					stop = true;
					continue;
				}
			}
			ctx.Log(tag, LogKind.Header);
			ctx.Current = sr;
			Stopwatch sw = Stopwatch.StartNew();
			try
			{
				Outcome outcome = await def.Run(ctx, step);
				sr.Esito = ((!outcome.Ok) ? StepStatus.Errore : StepStatus.Ok);
				sr.Messaggio = outcome.Message;
				if (outcome.Reboot)
				{
					res.RiavvioRichiesto = true;
				}
			}
			catch (OperationCanceledException)
			{
				sr.Esito = StepStatus.Annullato;
				sr.Messaggio = "interrotto";
				res.Annullato = true;
			}
			catch (Exception ex2)
			{
				sr.Esito = StepStatus.Errore;
				sr.Messaggio = ex2.Message;
			}
			finally
			{
				sw.Stop();
				sr.DurataMs = sw.ElapsedMilliseconds;
				ctx.Current = null;
			}
			if (ctx.Runner.CancelRequested && sr.Esito != 0)
			{
				sr.Esito = StepStatus.Annullato;
				res.Annullato = true;
			}
			LogKind arg = ((sr.Esito == StepStatus.Ok) ? LogKind.Ok : ((sr.Esito == StepStatus.Annullato) ? LogKind.Warn : ((sr.Esito == StepStatus.Errore && step.ContinuaSuErrore) ? LogKind.Warn : LogKind.Err)));
			ctx.Log("Esito: " + StepResult.StatusText(sr.Esito) + ((sr.Messaggio.Length > 0) ? (" - " + sr.Messaggio) : "") + $" ({(double)sr.DurataMs / 1000.0:0.0} s)", arg);
			if (sr.Esito == StepStatus.Errore && !step.ContinuaSuErrore && profile.FermaSuErrore)
			{
				stop = true;
			}
			if (sr.Esito == StepStatus.Ok || sr.Esito == StepStatus.Errore)
			{
				previous = sr.Esito;
			}
		}
		res.SpazioDopo = ctx.Probe.SpaceSnapshot();
		res.Fine = DateTime.Now;
		res.CodiceUscita = ComputeExitCode(profile, res);
		res.Esito = ((res.Prova || (res.ConfermaMancante && res.CodiceUscita == 3)) ? "prova" : ((res.CodiceUscita == 0 || res.CodiceUscita == 3010) ? "ok" : ((res.CodiceUscita == 4) ? "avvisi" : "errore")));
		if (res.Annullato)
		{
			res.Esito = "annullato";
		}
		ctx.Log($"Fine del profilo: {res.Esito} - codice {res.CodiceUscita} ({ExitCodes.Describe(res.CodiceUscita)})" + ((res.Recuperato > 0) ? (" - spazio recuperato " + DiskSpace.Fmt(res.Recuperato)) : ""), (res.Esito == "ok") ? LogKind.Ok : ((res.Esito == "errore") ? LogKind.Err : LogKind.Warn));
		if (res.RiavvioRichiesto)
		{
			ctx.Log("Per completare alcune operazioni serve un RIAVVIO del PC.", LogKind.Warn);
		}
		return res;
	}

	public static int ComputeExitCode(Profile profile, RunResult res)
	{
		Profile profile2 = profile;
		if (res.Annullato)
		{
			return 1;
		}
		if (res.Passi.Any((StepResult p) => p.Esito == StepStatus.Errore && !(profile2.Passi.FirstOrDefault((Profile.Step s) => s.Id == p.Id)?.ContinuaSuErrore ?? false)))
		{
			return 1;
		}
		if (res.ConfermaMancante && !res.Prova)
		{
			return 3;
		}
		if (res.Passi.Any((StepResult p) => p.Esito == StepStatus.Errore) || (res.Audit != null && res.Audit.Any((SecurityAudit.Item a) => a.State == SecurityAudit.State.CRITICO)))
		{
			return 4;
		}
		if (res.RiavvioRichiesto)
		{
			return 3010;
		}
		return 0;
	}

	private static async Task<bool> DefaultRestorePoint(RunContext ctx, string profileName)
	{
		ctx.Log("Creazione del punto di ripristino...", LogKind.Dim);
		string text = ("iSINAPSi PCXX1 profilo " + profileName).Replace("\"", "");
		if (text.Length > 60)
		{
			text = text.Substring(0, 60);
		}
		int num = await ctx.Runner.RunScriptAsync("PuntoRipristino.ps1", "-Descrizione \"" + text + "\"", ctx.Line);
		if (num == 0 || num == 2)
		{
			ctx.Result.PuntoRipristino = ((num == 0) ? "creato" : "recente già presente");
			ctx.Log("Punto di ripristino pronto.", LogKind.Ok);
			return true;
		}
		ctx.Result.PuntoRipristino = "non creato";
		ctx.Log("ATTENZIONE: punto di ripristino non creato (Protezione sistema disattivata?). Si prosegue.", LogKind.Warn);
		return true;
	}
}
