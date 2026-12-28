using System;
using System.Collections.Generic;
using System.Linq;

namespace ISinapsiPCXX1.Automation;

internal sealed class RunResult
{
	public const string Format = "isinapsi-pcxx1-risultato/1";

	public string Profilo = "";

	public string Fonte = "";

	public string Cliente = "";

	public string Tecnico = "";

	public bool Prova;

	public bool RiavvioRichiesto;

	public bool ConfermaMancante;

	public bool Annullato;

	public string PuntoRipristino = "non necessario";

	public DateTime Inizio = DateTime.Now;

	public DateTime Fine;

	public int CodiceUscita;

	public string Esito = "";

	public readonly List<StepResult> Passi = new List<StepResult>();

	public Dictionary<string, long>? SpazioPrima;

	public Dictionary<string, long>? SpazioDopo;

	public Inventory? Inventario;

	public List<SecurityAudit.Item>? Audit;

	public readonly List<(string text, int level)> Smart = new List<(string, int)>();

	public readonly List<Winget.Package> Winget = new List<Winget.Package>();

	public readonly List<string> WindowsUpdate = new List<string>();

	public string ReportHtml = "";

	public string FileJson = "";

	public long Recuperato
	{
		get
		{
			if (SpazioPrima == null || SpazioDopo == null)
			{
				return 0L;
			}
			long num = 0L;
			foreach (KeyValuePair<string, long> item in SpazioDopo)
			{
				if (SpazioPrima.TryGetValue(item.Key, out var value))
				{
					num += Math.Max(0L, item.Value - value);
				}
			}
			return num;
		}
	}

	public Dictionary<string, object?> ToJson()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>
		{
			["formato"] = "isinapsi-pcxx1-risultato/1",
			["prodotto"] = "iSINAPSi PCXX1 Pro",
			["versione"] = AppPaths.Version,
			["edizione"] = "Portable",
			["pc"] = Environment.MachineName,
			["utente"] = Environment.UserName,
			["cliente"] = Cliente,
			["tecnico"] = Tecnico,
			["profilo"] = Profilo,
			["fonte"] = Fonte,
			["prova"] = Prova,
			["inizio"] = Inizio,
			["fine"] = Fine,
			["esito"] = Esito,
			["codiceUscita"] = CodiceUscita,
			["descrizioneCodice"] = ExitCodes.Describe(CodiceUscita),
			["riavvioRichiesto"] = RiavvioRichiesto,
			["puntoRipristino"] = PuntoRipristino,
			["spazio"] = new Dictionary<string, object>
			{
				["prima"] = Space(SpazioPrima),
				["dopo"] = Space(SpazioDopo),
				["recuperatoByte"] = Recuperato
			},
			["passi"] = ((IEnumerable<StepResult>)Passi).Select((Func<StepResult, object>)((StepResult p) => new Dictionary<string, object>
			{
				["id"] = p.Id,
				["azione"] = p.Azione,
				["nome"] = p.Nome,
				["modifica"] = p.Modifica,
				["esito"] = StepResult.StatusText(p.Esito),
				["durataMs"] = p.DurataMs,
				["messaggio"] = p.Messaggio,
				["righe"] = p.Righe.ToList()
			})).ToList()
		};
		if (Inventario != null)
		{
			dictionary["inventario"] = Inventario.ToJson();
		}
		if (Audit != null)
		{
			dictionary["audit"] = SecurityAudit.ToJson(Audit);
		}
		if (Smart.Count > 0)
		{
			dictionary["smart"] = Smart.Select<(string, int), object>(((string text, int level) s) => new Dictionary<string, object>
			{
				["testo"] = s.text.Trim(),
				["livello"] = s.level
			}).ToList();
		}
		if (Winget.Count > 0)
		{
			dictionary["winget"] = ((IEnumerable<Winget.Package>)Winget).Select((Func<Winget.Package, object>)((Winget.Package w) => new Dictionary<string, object>
			{
				["nome"] = w.Name,
				["id"] = w.Id,
				["versione"] = w.Version,
				["disponibile"] = w.Available,
				["origine"] = w.Source
			})).ToList();
		}
		if (WindowsUpdate.Count > 0)
		{
			dictionary["windowsUpdate"] = WindowsUpdate.Cast<object>().ToList();
		}
		if (ReportHtml.Length > 0)
		{
			dictionary["reportHtml"] = ReportHtml;
		}
		return dictionary;
		static Dictionary<string, object?> Space(Dictionary<string, long>? s)
		{
			if (s != null)
			{
				return s.ToDictionary<KeyValuePair<string, long>, string, object>((KeyValuePair<string, long> kv) => kv.Key.TrimEnd(new char[1] { '\\' }), (KeyValuePair<string, long> kv) => kv.Value);
			}
			return new Dictionary<string, object>();
		}
	}
}
