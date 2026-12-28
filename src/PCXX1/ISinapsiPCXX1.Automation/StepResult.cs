using System.Collections.Generic;

namespace ISinapsiPCXX1.Automation;

internal sealed class StepResult
{
	public string Id = "";

	public string Azione = "";

	public string Nome = "";

	public string Messaggio = "";

	public StepStatus Esito;

	public long DurataMs;

	public bool Modifica;

	public readonly List<string> Righe = new List<string>();

	public const int MaxLines = 400;

	public static string StatusText(StepStatus s)
	{
		return s switch
		{
			StepStatus.Ok => "ok", 
			StepStatus.Errore => "errore", 
			StepStatus.Saltato => "saltato", 
			StepStatus.Prova => "prova", 
			_ => "annullato", 
		};
	}
}
