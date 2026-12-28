using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace ISinapsiPCXX1.Automation;

internal sealed class Profile
{
	public sealed class Step
	{
		public string Id = "";

		public string Azione = "";

		public string Nome = "";

		public Dictionary<string, object?> Parametri = new Dictionary<string, object>();

		public Dictionary<string, object?>? Se;

		public bool ContinuaSuErrore;

		public bool Conferma;
	}

	public enum RiskLevel
	{
		SolaLettura,
		Modifica,
		Distruttiva
	}

	public const string Format = "isinapsi-pcxx1-profilo/1";

	public const int MaxSteps = 100;

	public string Nome = "";

	public string Descrizione = "";

	public string Autore = "";

	public bool FermaSuErrore = true;

	public bool PuntoRipristino = true;

	public bool ReportHtml = true;

	public bool ReportJson = true;

	public List<Step> Passi = new List<Step>();

	public string Source = "";

	public string Text = "";

	private static readonly string[] TopKeys = new string[10] { "formato", "nome", "descrizione", "autore", "fermaSuErrore", "puntoRipristino", "report", "passi", "$schema", "note" };

	private static readonly string[] StepKeys = new string[8] { "id", "azione", "nome", "parametri", "se", "continuaSuErrore", "conferma", "note" };

	public static readonly string[] ConditionKeys = new string[7] { "admin", "winget", "spazioLiberoGBMinoreDi", "dominio", "portatile", "buildMinima", "esitoPrecedente" };

	private static readonly Regex IdRegex = new Regex("^[A-Za-z0-9][A-Za-z0-9_\\-]{0,39}$");

	public static readonly string[] Recipes = new string[4] { "pc-nuovo-cliente", "pulizia-periodica", "controllo-pre-migrazione", "riparazione-windows" };

	public bool Modifies => Passi.Any((Step p) => Actions.Get(p.Azione)?.Modifies ?? false);

	public RiskLevel Risk
	{
		get
		{
			if (Passi.Count != 0)
			{
				return ((IEnumerable<Step>)Passi).Max((Func<Step, RiskLevel>)StepRisk);
			}
			return RiskLevel.SolaLettura;
		}
	}

	public string DisplayDescription
	{
		get
		{
			if (Descrizione.Trim().Length <= 0)
			{
				return AutoDescription();
			}
			return Descrizione.Trim();
		}
	}

	public bool HasOwnDescription => Descrizione.Trim().Length > 0;

	public static string ProfilesDir => Path.Combine(AppPaths.DataDir, "Profili");

	public static RiskLevel StepRisk(Step s)
	{
		ActionDef actionDef = Actions.Get(s.Azione);
		if (actionDef != null && actionDef.Modifies)
		{
			if (!actionDef.Destructive)
			{
				return RiskLevel.Modifica;
			}
			return RiskLevel.Distruttiva;
		}
		return RiskLevel.SolaLettura;
	}

	public static string RiskLabel(RiskLevel r)
	{
		return r switch
		{
			RiskLevel.Distruttiva => "DISTRUTTIVA (elimina dati o impostazioni in modo non reversibile: backup prima)", 
			RiskLevel.Modifica => "MODIFICA il sistema (punto di ripristino prima della prima modifica)", 
			_ => "SOLA LETTURA (non modifica nulla)", 
		};
	}

	public static string RiskTag(RiskLevel r)
	{
		return r switch
		{
			RiskLevel.Modifica => "modifica", 
			RiskLevel.Distruttiva => "distruttiva", 
			_ => "sola lettura", 
		};
	}

	public string AutoDescription()
	{
		List<string> list = Passi.Select(delegate(Step s)
		{
			object obj;
			if (s.Nome.Length <= 0)
			{
				obj = Actions.Get(s.Azione)?.Description;
				if (obj == null)
				{
					return s.Azione;
				}
			}
			else
			{
				obj = s.Nome;
			}
			return (string)obj;
		}).ToList();
		string text = string.Join("; ", list.Take(6)) + ((list.Count > 6) ? $"; e altri {list.Count - 6} passi" : "");
		return string.Format("Esegue {0} {1} in ordine: {2}. Livello di rischio: {3}.", Passi.Count, (Passi.Count == 1) ? "passo" : "passi", text, RiskTag(Risk));
	}

	public List<string> StepLines()
	{
		return Passi.Select((Step s, int i) => $"{i + 1,2}. {s.Nome}  [{RiskTag(StepRisk(s))}]" + (s.Conferma ? " (chiede conferma)" : "") + ((s.Se != null) ? ("  se: " + string.Join(", ", s.Se.Select<KeyValuePair<string, object>, string>((KeyValuePair<string, object> kv) => kv.Key + "=" + Json.Serialize(kv.Value, indent: false)))) : "")).ToList();
	}

	public static string WithDescription(string json, string description)
	{
		Dictionary<string, object?>? obj = Json.Obj(Json.Parse(json)) ?? throw new ProfileException("il profilo deve essere un oggetto JSON { ... }");
		string text = Settings.Clean(description ?? "", 400);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (KeyValuePair<string, object> item in obj)
		{
			if (!(item.Key == "descrizione"))
			{
				dictionary[item.Key] = item.Value;
				if (item.Key == "nome" && text.Length > 0)
				{
					dictionary["descrizione"] = text;
				}
			}
		}
		if (text.Length > 0 && !dictionary.ContainsKey("descrizione"))
		{
			dictionary["descrizione"] = text;
		}
		return Json.Serialize(dictionary) + "\n";
	}

	public static Profile Parse(string json, string source, out List<string> warnings)
	{
		warnings = new List<string>();
		object o;
		try
		{
			o = Json.Parse(json);
		}
		catch (Json.JsonException ex)
		{
			throw new ProfileException("JSON non valido: " + ex.Message);
		}
		Dictionary<string, object> dictionary = Json.Obj(o) ?? throw new ProfileException("il profilo deve essere un oggetto JSON { ... }");
		string text = Json.Str(dictionary, "formato");
		if (text != "isinapsi-pcxx1-profilo/1")
		{
			throw new ProfileException("\"formato\" deve essere \"isinapsi-pcxx1-profilo/1\"" + ((text == null) ? " (chiave mancante)" : (" (trovato \"" + text + "\")")));
		}
		foreach (string key in dictionary.Keys)
		{
			if (!TopKeys.Contains(key))
			{
				warnings.Add("chiave sconosciuta \"" + key + "\" ignorata");
			}
		}
		Profile profile = new Profile
		{
			Source = source,
			Text = json
		};
		profile.Nome = Settings.Clean(Json.Str(dictionary, "nome") ?? Path.GetFileNameWithoutExtension(source), 120);
		profile.Descrizione = Settings.Clean(Json.Str(dictionary, "descrizione") ?? "", 400);
		profile.Autore = Settings.Clean(Json.Str(dictionary, "autore") ?? "", 120);
		profile.FermaSuErrore = BoolOrThrow(dictionary, "fermaSuErrore", def: true, "");
		profile.PuntoRipristino = BoolOrThrow(dictionary, "puntoRipristino", def: true, "");
		if (dictionary.TryGetValue("report", out var value) && value != null)
		{
			Dictionary<string, object> d = Json.Obj(value) ?? throw new ProfileException("\"report\" deve essere un oggetto, es. { \"html\": true, \"json\": true }");
			profile.ReportHtml = BoolOrThrow(d, "html", def: true, "report.");
			profile.ReportJson = BoolOrThrow(d, "json", def: true, "report.");
		}
		object value2;
		List<object> list = (dictionary.TryGetValue("passi", out value2) ? Json.Arr(value2) : null);
		if (list == null || list.Count == 0)
		{
			throw new ProfileException("\"passi\" deve essere un array con almeno un passo");
		}
		if (list.Count > 100)
		{
			throw new ProfileException($"troppi passi (massimo {100})");
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		for (int i = 0; i < list.Count; i++)
		{
			string text2 = $"passo {i + 1}";
			Dictionary<string, object> dictionary2 = Json.Obj(list[i]) ?? throw new ProfileException(text2 + ": deve essere un oggetto");
			foreach (string key2 in dictionary2.Keys)
			{
				if (!StepKeys.Contains(key2))
				{
					warnings.Add(text2 + ": chiave sconosciuta \"" + key2 + "\" ignorata");
				}
			}
			Step step = new Step
			{
				Id = (Json.Str(dictionary2, "id") ?? $"passo{i + 1}"),
				Azione = (Json.Str(dictionary2, "azione") ?? "")
			};
			if (!IdRegex.IsMatch(step.Id))
			{
				throw new ProfileException(text2 + ": \"id\" non valido \"" + step.Id + "\" (lettere, cifre, - e _, massimo 40)");
			}
			if (!hashSet.Add(step.Id))
			{
				throw new ProfileException(text2 + ": \"id\" ripetuto \"" + step.Id + "\"");
			}
			text2 = "passo \"" + step.Id + "\"";
			ActionDef actionDef = Actions.Get(step.Azione) ?? throw new ProfileException(text2 + ": azione sconosciuta \"" + step.Azione + "\" (elenco: --azioni)");
			step.Nome = Settings.Clean(Json.Str(dictionary2, "nome") ?? actionDef.Description, 160);
			if (dictionary2.TryGetValue("parametri", out var value3) && value3 != null)
			{
				step.Parametri = Json.Obj(value3) ?? throw new ProfileException(text2 + ": \"parametri\" deve essere un oggetto");
			}
			foreach (string key3 in step.Parametri.Keys)
			{
				if (!actionDef.Parameters.Contains(key3))
				{
					warnings.Add(text2 + ": parametro sconosciuto \"" + key3 + "\" ignorato");
				}
			}
			string text3 = actionDef.Validate?.Invoke(step);
			if (text3 != null)
			{
				throw new ProfileException(text2 + ": " + text3);
			}
			if (dictionary2.TryGetValue("se", out var value4) && value4 != null)
			{
				step.Se = Json.Obj(value4) ?? throw new ProfileException(text2 + ": \"se\" deve essere un oggetto di condizioni");
				foreach (KeyValuePair<string, object> item in step.Se)
				{
					if (!ConditionKeys.Contains(item.Key))
					{
						throw new ProfileException(text2 + ": condizione sconosciuta \"" + item.Key + "\" (ammesse: " + string.Join(", ", ConditionKeys) + ")");
					}
					bool flag;
					switch (item.Key)
					{
					case "spazioLiberoGBMinoreDi":
					case "buildMinima":
						flag = item.Value is double num && num >= 0.0;
						break;
					case "esitoPrecedente":
						flag = item.Value is string text4 && (text4 == "ok" || text4 == "errore");
						break;
					default:
						flag = item.Value is bool;
						break;
					}
					if (!flag)
					{
						throw new ProfileException(text2 + ": valore non valido per la condizione \"" + item.Key + "\"");
					}
				}
			}
			step.ContinuaSuErrore = BoolOrThrow(dictionary2, "continuaSuErrore", def: false, text2 + ": ");
			step.Conferma = BoolOrThrow(dictionary2, "conferma", def: false, text2 + ": ");
			profile.Passi.Add(step);
		}
		return profile;
	}

	private static bool BoolOrThrow(Dictionary<string, object?> d, string key, bool def, string where)
	{
		if (!d.TryGetValue(key, out object value) || value == null)
		{
			return def;
		}
		if (value is bool)
		{
			return (bool)value;
		}
		throw new ProfileException(where + "\"" + key + "\" deve essere true o false");
	}

	public static string RecipeText(string name)
	{
		if (!Recipes.Contains(name))
		{
			throw new ProfileException("ricetta sconosciuta \"" + name + "\" (elenco: --ricette)");
		}
		using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Ricette." + name + ".json");
		if (stream == null)
		{
			throw new ProfileException("ricetta non incorporata: " + name);
		}
		using StreamReader streamReader = new StreamReader(stream, Encoding.UTF8);
		return streamReader.ReadToEnd();
	}

	public static Profile Load(string fileOrRecipe, out List<string> warnings)
	{
		string name = (fileOrRecipe.StartsWith("ricetta:", StringComparison.OrdinalIgnoreCase) ? fileOrRecipe.Substring(8) : fileOrRecipe);
		if (Recipes.Contains<string>(name, StringComparer.OrdinalIgnoreCase))
		{
			string text = Recipes.First((string x) => x.Equals(name, StringComparison.OrdinalIgnoreCase));
			return Parse(RecipeText(text), "ricetta:" + text, out warnings);
		}
		if (!File.Exists(fileOrRecipe))
		{
			throw new ProfileException("file del profilo non trovato: " + fileOrRecipe + " (o ricetta sconosciuta: elenco con --ricette)");
		}
		FileInfo fileInfo = new FileInfo(fileOrRecipe);
		if (fileInfo.Length > 524288)
		{
			throw new ProfileException("file del profilo troppo grande (massimo 512 KB)");
		}
		return Parse(File.ReadAllText(fileInfo.FullName, Encoding.UTF8), fileInfo.FullName, out warnings);
	}
}
