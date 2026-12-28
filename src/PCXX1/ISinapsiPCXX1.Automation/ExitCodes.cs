namespace ISinapsiPCXX1.Automation;

internal static class ExitCodes
{
	public const int Ok = 0;

	public const int Error = 1;

	public const int BadArgs = 2;

	public const int ConfirmationMissing = 3;

	public const int Warnings = 4;

	public const int NeedAdmin = 5;

	public const int InvalidProfile = 6;

	public const int RebootRequired = 3010;

	public static string Describe(int c)
	{
		return c switch
		{
			0 => "completato senza errori", 
			1 => "errore", 
			2 => "argomenti non validi", 
			3 => "conferma mancante (--si): nulla è stato modificato", 
			4 => "completato con avvisi", 
			5 => "servono i privilegi di amministratore", 
			6 => "profilo non valido", 
			3010 => "completato, riavvio richiesto", 
			_ => "codice " + c, 
		};
	}
}
