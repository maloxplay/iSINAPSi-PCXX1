using System;
using System.IO;
using System.Text;

namespace ISinapsiPCXX1;

internal static class Disclaimer
{
	public const string LicenseVersion = "3.0";

	public const string Title = "Esclusione di responsabilità";

	public static readonly string[] Points = new string[6] { "Il programma è fornito «così com'è» (AS IS), senza garanzie di alcun tipo: lo usi a tuo rischio.", "Distribuito per test, feedback e critiche migliorative da parte di collaboratori e sistemisti appassionati.", "Riservato a tecnici qualificati. Sei l'unico responsabile dell'uso del programma, dei backup dei tuoi dati e delle conseguenze delle operazioni che esegui.", "Usalo solo su computer tuoi o per i quali hai l'autorizzazione del proprietario; tieni indenne l'autore da ogni uso illecito o non autorizzato.", "Prima di ogni operazione distruttiva esegui un backup completo e verificato: alcune operazioni non sono reversibili.", "Nei limiti massimi di legge l'autore non risponde di danni diretti o indiretti, perdita di dati, uso improprio o non autorizzato; la limitazione non vale per dolo o colpa grave (art. 1229 del codice civile)." };

	public const string SpecificClauses = "2.5 (uso riservato a tecnici qualificati), 4 (limitazioni), 5.2 (correzione degli errori riservata al Licenziante), 6 (esclusione di garanzia e uso a proprio rischio), 7 (limitazione di responsabilità e obbligo di backup), 8.3 e 8.7 (manleva), 15.2 (risoluzione di diritto)";

	public const string FirstAcceptText = "Ho letto e accetto la licenza d'uso (EULA) 3.0 e l'esclusione di responsabilità";

	public const string SecondAcceptText = "Approvo specificamente, ai sensi degli artt. 1341 e 1342 c.c., le clausole 2.5 (uso riservato a tecnici qualificati), 4 (limitazioni), 5.2 (correzione degli errori riservata al Licenziante), 6 (esclusione di garanzia e uso a proprio rischio), 7 (limitazione di responsabilità e obbligo di backup), 8.3 e 8.7 (manleva), 15.2 (risoluzione di diritto)";

	public const string DestructiveNote = "\n\nATTENZIONE: operazione eseguita sotto la tua responsabilità. Assicurati di avere un backup dei dati importanti prima di continuare.";

	public static string Text => string.Join("\n", Array.ConvertAll(Points, (string p) => "• " + p)) + "\n\nCondizioni complete nella licenza d'uso (LICENZA.txt), versione 3.0. Legge italiana.\niSINAPSi · powered by Manuele overnext";

	public static string FilePath => Path.Combine(AppPaths.DataDir, "Accettazione.txt");

	public static string Record(DateTime when)
	{
		return string.Format("licenza={0};accettata={1:yyyy-MM-dd HH:mm:ss};clausole-1341-1342=approvate", "3.0", when);
	}

	public static bool IsAccepted(string? saved)
	{
		if (saved != null && saved.Split(new char[1] { ';' })[0].Trim() == "licenza=3.0")
		{
			return saved.Contains("clausole-1341-1342=approvate");
		}
		return false;
	}

	public static bool Accepted()
	{
		try
		{
			return File.Exists(FilePath) && IsAccepted(File.ReadAllText(FilePath, Encoding.UTF8));
		}
		catch
		{
			return false;
		}
	}

	public static void SaveAcceptance()
	{
		try
		{
			Directory.CreateDirectory(AppPaths.DataDir);
			File.WriteAllText(FilePath, Record(DateTime.Now) + "\n", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			FileLog.Write("Licenza 3.0 accettata con approvazione specifica delle clausole (artt. 1341-1342 c.c.).");
		}
		catch (Exception ex)
		{
			FileLog.Write("Impossibile salvare l'accettazione: " + ex.Message);
		}
	}
}
