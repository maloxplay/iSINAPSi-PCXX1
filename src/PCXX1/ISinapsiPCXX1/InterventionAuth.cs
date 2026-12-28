using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Management;
using System.Security.Cryptography;
using System.Text;

namespace ISinapsiPCXX1;

internal sealed class InterventionAuth
{
	public enum BackupChoice
	{
		DaIndicare,
		Effettuato,
		Rinuncia
	}

	public enum NisCategory
	{
		DaIndicare,
		Essenziale,
		Importante
	}

	public sealed class Operation
	{
		public string Key = "";

		public string Label = "";

		public bool Checked;

		public Operation(string key, string label)
		{
			Key = key;
			Label = label;
		}
	}

	public enum K
	{
		Heading,
		Para,
		Check,
		Field,
		Sign,
		PageBreak,
		Small
	}

	public sealed class Block
	{
		public K Kind;

		public string Text = "";

		public string Value = "";

		public bool On;

		public Block(K k, string t, string v = "", bool on = false)
		{
			Kind = k;
			Text = t;
			Value = v;
			On = on;
		}
	}

	public const string Title = "Modulo di autorizzazione all'intervento tecnico";

	public string Company = "";

	public string Technician = "";

	public string CompanyContact = "";

	public string Client = "";

	public string ClientTaxId = "";

	public string ClientAddress = "";

	public string Contact = "";

	public string ContactRole = "";

	public string ContactInfo = "";

	public bool BusinessClient;

	public string PcName = "";

	public string Manufacturer = "";

	public string Model = "";

	public string Serial = "";

	public string Os = "";

	public DateTime When = DateTime.Now;

	public List<Operation> Operations = DefaultOperations();

	public string OtherOperations = "";

	public BackupChoice Backup;

	public bool Nis2;

	public NisCategory Category;

	public string ClientPolicies = "";

	public bool Art28Annex;

	public string Retention = "10 anni dalla firma del modulo (termine ordinario di prescrizione, art. 2946 c.c.), salvo obblighi di legge diversi";

	public string Place = "";

	public List<string>? AttachedLog;

	public string AttachedReport = "";

	public string AttachedReportSha = "";

	public string? Stamp;

	private const string Blank = "______________________________";

	public static List<Operation> DefaultOperations()
	{
		return new List<Operation>
		{
			new Operation("diagnosi", "Diagnosi e inventario in sola lettura (hardware, dischi, sicurezza, programmi installati)"),
			new Operation("pulizia", "Pulizia di file temporanei, cache, Cestino e dati di navigazione indicati"),
			new Operation("cancellazione", "Cancellazione sicura di file e cartelle indicati dal cliente (IRREVERSIBILE)"),
			new Operation("disinstallazione", "Disinstallazione di programmi e app, con rimozione dei residui"),
			new Operation("driver", "Backup e ripristino dei driver"),
			new Operation("rete", "Modifiche alla configurazione di rete (IP, DNS, schede, reset dello stack, file hosts)"),
			new Operation("avvio", "Gestione di programmi all'avvio, servizi e attività pianificate"),
			new Operation("update", "Gestione di Windows Update (sospensione, ripristino, pulizia degli aggiornamenti)"),
			new Operation("riparazione", "Riparazione del sistema (SFC, DISM, punto di ripristino)"),
			new Operation("recupero", "Tentativo di recupero di file cancellati (esito non garantito)"),
			new Operation("remoto", "Assistenza remota, solo con il consenso del cliente per ogni sessione")
		};
	}

	public static InterventionAuth FromPersonalization(bool readDevice = true)
	{
		InterventionAuth interventionAuth = new InterventionAuth
		{
			Company = Personalization.Company,
			Technician = Personalization.Technician,
			Client = Personalization.Client,
			PcName = Environment.MachineName
		};
		interventionAuth.Os = SafeOs();
		if (readDevice)
		{
			interventionAuth.ReadDevice();
		}
		return interventionAuth;
	}

	private static string SafeOs()
	{
		try
		{
			return Environment.OSVersion.VersionString;
		}
		catch
		{
			return "";
		}
	}

	public void ReadDevice()
	{
		PcName = Environment.MachineName;
		When = DateTime.Now;
		string text = Q("SELECT Manufacturer FROM Win32_ComputerSystem", "Manufacturer");
		if (text.Length > 0)
		{
			Manufacturer = text;
		}
		string text2 = Q("SELECT Model FROM Win32_ComputerSystem", "Model");
		if (text2.Length > 0)
		{
			Model = text2;
		}
		string text3 = Q("SELECT SerialNumber FROM Win32_BIOS", "SerialNumber");
		if (text3.Length > 0)
		{
			Serial = text3;
		}
		string text4 = Q("SELECT Caption FROM Win32_OperatingSystem", "Caption");
		string text5 = Q("SELECT Version FROM Win32_OperatingSystem", "Version");
		if (text4.Length > 0)
		{
			Os = text4 + ((text5.Length > 0) ? (" (" + text5 + ")") : "");
		}
		static string Q(string wql, string prop)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Expected O, but got Unknown
			//IL_0015: Expected O, but got Unknown
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected O, but got Unknown
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				ManagementObjectSearcher val = new ManagementObjectSearcher(new ManagementScope("root\\cimv2"), new ObjectQuery(wql));
				((ManagementOptions)val.Options).Timeout = TimeSpan.FromSeconds(8.0);
				ManagementObjectSearcher val2 = val;
				try
				{
					var enumerator = val2.Get().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							string text6 = ((ManagementBaseObject)(ManagementObject)enumerator.Current)[prop]?.ToString()?.Trim() ?? "";
							if (text6.Length > 0)
							{
								return text6;
							}
						}
					}
					finally
					{
						((IDisposable)enumerator)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			catch
			{
			}
			return "";
		}
	}

	public string InterventionId()
	{
		using SHA256 sHA = SHA256.Create();
		byte[] array = sHA.ComputeHash(Encoding.UTF8.GetBytes(PcName + "|" + Serial + "|" + Client + "|" + When.ToString("o", CultureInfo.InvariantCulture)));
		return When.ToString("yyyyMMdd-HHmm", CultureInfo.InvariantCulture) + "-" + BitConverter.ToString(array, 0, 3).Replace("-", "");
	}

	public static string Sha256Hex(byte[] data)
	{
		using SHA256 sHA = SHA256.Create();
		return BitConverter.ToString(sHA.ComputeHash(data)).Replace("-", "").ToLowerInvariant();
	}

	public static string Sha256File(string path)
	{
		using SHA256 sHA = SHA256.Create();
		using FileStream inputStream = File.OpenRead(path);
		return BitConverter.ToString(sHA.ComputeHash(inputStream)).Replace("-", "").ToLowerInvariant();
	}

	public string LogSha()
	{
		if (AttachedLog != null)
		{
			return Sha256Hex(Encoding.UTF8.GetBytes(string.Join("\n", AttachedLog)));
		}
		return "";
	}

	private static string V(string s)
	{
		if (!string.IsNullOrWhiteSpace(s))
		{
			return s.Trim();
		}
		return "______________________________";
	}

	public List<Block> Blocks()
	{
		List<Block> b = new List<Block>();
		string text = ((Company.Trim().Length > 0) ? Company.Trim() : ((Technician.Trim().Length > 0) ? Technician.Trim() : "il fornitore indicato al punto 1"));
		Fd("Codice intervento", InterventionId());
		Fd("Data e ora", When.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture));
		H("1. PARTI");
		Fd("Fornitore (azienda)", Company);
		Fd("Tecnico incaricato", Technician);
		Fd("Contatti del fornitore", CompanyContact);
		Fd("Cliente (nome o ragione sociale)", Client);
		Fd("Codice fiscale / Partita IVA", ClientTaxId);
		Fd("Indirizzo", ClientAddress);
		Fd("Referente", Contact);
		Fd("Ruolo del referente", ContactRole);
		Fd("Telefono / e-mail", ContactInfo);
		H("2. DISPOSITIVO OGGETTO DELL'INTERVENTO");
		Fd("Produttore", Manufacturer);
		Fd("Modello", Model);
		Fd("Numero di serie", Serial);
		Fd("Sistema operativo", Os);
		Fd("Nome del computer", PcName);
		Sm("Dati letti dal computer con il software al momento della compilazione (" + When.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture) + ").");
		H("3. OPERAZIONI AUTORIZZATE");
		P("Il cliente autorizza il tecnico a eseguire sul dispositivo soltanto le operazioni contrassegnate:");
		foreach (Operation operation in Operations)
		{
			C(operation.Checked, operation.Label);
		}
		C(OtherOperations.Trim().Length > 0, "Altro: " + V(OtherOperations));
		P("Le operazioni non contrassegnate non sono autorizzate. Le operazioni irreversibili vengono comunque confermate nel software prima dell'esecuzione. Il cliente può revocare l'autorizzazione in qualsiasi momento, anche a voce; la revoca non riguarda le operazioni già eseguite.");
		H("4. DICHIARAZIONI DEL CLIENTE");
		P("4.1 Il cliente dichiara di essere proprietario del dispositivo e dei dati in esso contenuti, oppure di avere il potere di disporne e di autorizzare l'intervento (per esempio come legale rappresentante o su incarico del titolare).");
		P("4.2 Backup dei dati (contrassegnare una sola casella):");
		C(Backup == BackupChoice.Effettuato, "Il cliente dichiara di aver eseguito, prima dell'intervento, un backup completo e verificato dei dati che intende conservare.");
		C(Backup == BackupChoice.Rinuncia, "Il cliente dichiara di NON aver eseguito un backup e vi RINUNCIA espressamente, consapevole che alcune operazioni possono causare la perdita irreversibile dei dati. Il tecnico ha consigliato di eseguirlo.");
		P("4.3 Il cliente comunica al tecnico, prima dell'intervento, ogni informazione utile (password di cifratura, programmi critici, dati da non toccare).");
		H("5. RESPONSABILITÀ E MANLEVA");
		P("5.1 Il tecnico esegue l'intervento con la diligenza richiesta dalla natura dell'attività (art. 1176, secondo comma, c.c.), limitandosi alle operazioni autorizzate.");
		P("5.2 Salvo dolo o colpa grave, il tecnico non risponde: della perdita di dati per i quali il cliente non ha eseguito un backup o vi ha rinunciato (punto 4.2); di guasti o malfunzionamenti preesistenti o non causati dall'intervento; del funzionamento di programmi e licenze di terzi; dei danni indiretti, come mancato guadagno o fermo dell'attività.");
		P("5.3 La limitazione del punto 5.2 non si applica ai danni causati con dolo o colpa grave, né ai casi in cui il fatto del tecnico o dei suoi ausiliari costituisce violazione di obblighi derivanti da norme di ordine pubblico (art. 1229 c.c.), né ai danni alla persona. Se il cliente è un consumatore restano fermi i diritti che il Codice del consumo (D.Lgs. 6 settembre 2005, n. 206) gli riconosce in modo inderogabile.");
		P("5.4 Il cliente tiene indenne il tecnico dalle pretese di terzi derivanti da dichiarazioni non veritiere sul punto 4.1 (titolarità del dispositivo e dei dati o potere di autorizzare l'intervento).");
		H("6. INFORMATIVA SUL TRATTAMENTO DEI DATI PERSONALI (art. 13 Reg. UE 2016/679)");
		P("6.1 Titolare del trattamento dei dati raccolti con questo modulo: " + text + ((CompanyContact.Trim().Length > 0) ? (", contatti: " + CompanyContact.Trim()) : "") + ".");
		P("6.2 Finalità e base giuridica: esecuzione dell'intervento richiesto (art. 6, par. 1, lett. b); adempimento di obblighi di legge, per esempio fiscali (art. 6, par. 1, lett. c); documentazione dell'intervento e tutela dei diritti in caso di contestazioni, per legittimo interesse del titolare (art. 6, par. 1, lett. f).");
		P("6.3 Dati presenti sul dispositivo: il tecnico vi accede solo nella misura strettamente necessaria all'intervento (minimizzazione, art. 5, par. 1, lett. c), non li copia né li comunica a terzi salvo richiesta del cliente e adotta misure di sicurezza adeguate (art. 32). Il software usato non invia dati in modo automatico.");
		P("6.4 Destinatari: i dati non sono diffusi; possono essere comunicati a fornitori di servizi strumentali del titolare (per esempio contabilità), nominati se necessario responsabili del trattamento, e alle autorità quando la legge lo impone.");
		P("6.5 Conservazione: " + Retention.Trim() + ". Il conferimento dei dati è necessario per eseguire l'intervento.");
		P("6.6 Diritti: l'interessato può chiedere al titolare l'accesso, la rettifica, la cancellazione, la limitazione, la portabilità dei dati e opporsi al trattamento (artt. 15-22) e può proporre reclamo al Garante per la protezione dei dati personali (art. 77).");
		if (BusinessClient)
		{
			P("6.7 Cliente organizzazione: per i dati personali di cui il cliente è titolare e che il tecnico tratta per suo conto durante l'intervento, il tecnico agisce come responsabile del trattamento ai sensi dell'art. 28" + (Art28Annex ? ", secondo l'Allegato B." : "; le parti possono sottoscrivere un atto di nomina separato."));
		}
		int num = 7;
		if (Nis2)
		{
			H($"{num}. SEZIONE NIS2 (D.Lgs. 4 settembre 2024, n. 138, recepimento della direttiva (UE) 2022/2555)");
			P($"{num}.1 Il cliente dichiara di essere, ai sensi dell'art. 6 del D.Lgs. 138/2024:");
			C(Category == NisCategory.Essenziale, "soggetto essenziale");
			C(Category == NisCategory.Importante, "soggetto importante");
			P($"{num}.2 Il cliente resta l'unico responsabile dell'adozione delle misure di gestione dei rischi per la sicurezza informatica (art. 24) e degli obblighi di notifica degli incidenti significativi al CSIRT Italia (art. 25: pre-notifica entro 24 ore, notifica entro 72 ore, relazione finale entro un mese). Il tecnico non assume tali obblighi.");
			P($"{num}.3 Sicurezza della catena di approvvigionamento (art. 24, comma 2, lettera d): il tecnico opera come fornitore di servizi del cliente, si attiene alle politiche e procedure di sicurezza che il cliente gli comunica e agisce solo con l'autorizzazione del referente indicato al punto 1.");
			Fd("Politiche o procedure del cliente da rispettare", ClientPolicies);
			P($"{num}.4 Tracciabilità: l'intervento è identificato dal codice riportato in testa al modulo; data e ora, operazioni eseguite ed esiti risultano dal registro delle operazioni" + ((AttachedLog != null) ? " allegato (Allegato A), con impronta SHA-256." : " che il tecnico consegna al cliente su richiesta."));
			P($"{num}.5 Il tecnico informa il cliente senza ingiustificato ritardo di qualsiasi evento rilevato durante l'intervento che possa costituire un incidente, affinché il cliente valuti gli obblighi di notifica a suo carico.");
			P($"{num}.6 Misure adottate durante l'intervento: accesso solo con l'autorizzazione del referente; credenziali mai conservate in chiaro (Gestione credenziali di Windows); nessuna copia dei dati fuori dal dispositivo senza richiesta del cliente; assistenza remota solo con il consenso del cliente per ogni sessione.");
			num++;
		}
		H($"{num}. ALLEGATI");
		C(AttachedLog != null, "Allegato A - Registro delle operazioni eseguite" + ((AttachedLog != null) ? $" ({AttachedLog.Count} righe, SHA-256 {LogSha()})" : ""));
		if (AttachedReport.Length > 0)
		{
			C(on: true, "Report delle operazioni: " + Path.GetFileName(AttachedReport) + " (SHA-256 " + AttachedReportSha + ")");
		}
		C(Art28Annex, "Allegato B - Nomina a responsabile del trattamento (art. 28 Reg. UE 2016/679), per clienti organizzazione");
		num++;
		H($"{num}. FIRME");
		Fd("Luogo e data", (Place.Trim().Length > 0) ? (Place.Trim() + ", " + When.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)) : "");
		S("Il cliente (o il referente autorizzato)");
		S("Il tecnico");
		num++;
		H($"{num}. APPROVAZIONE SPECIFICA (artt. 1341 e 1342 c.c.)");
		P("Il cliente dichiara di aver letto e di approvare specificamente le seguenti clausole: 4.2 (backup o rinuncia al backup), 5.2 e 5.3 (limitazione di responsabilità), 5.4 (manleva).");
		S("Il cliente (o il referente autorizzato)");
		if (AttachedLog != null)
		{
			b.Add(new Block(K.PageBreak, ""));
			H("ALLEGATO A - REGISTRO DELLE OPERAZIONI ESEGUITE");
			Sm($"Codice intervento {InterventionId()} - {AttachedLog.Count} righe - SHA-256 del testo: {LogSha()}");
			foreach (string item in AttachedLog)
			{
				b.Add(new Block(K.Small, item));
			}
		}
		if (Art28Annex)
		{
			b.Add(new Block(K.PageBreak, ""));
			H("ALLEGATO B - NOMINA A RESPONSABILE DEL TRATTAMENTO (art. 28 Reg. UE 2016/679)");
			P("Il cliente, titolare del trattamento dei dati personali presenti sul dispositivo, nomina " + text + " responsabile del trattamento per l'esecuzione dell'intervento descritto nel modulo. Oggetto e durata: le operazioni autorizzate al punto 3, per il tempo dell'intervento. Natura e finalità: assistenza tecnica. Tipi di dati e categorie di interessati: quelli presenti sul dispositivo (per esempio dipendenti, clienti, fornitori del titolare).");
			P("Il responsabile si impegna a: a) trattare i dati soltanto su istruzione documentata del titolare; b) garantire che le persone autorizzate al trattamento siano impegnate alla riservatezza; c) adottare le misure di sicurezza richieste dall'art. 32; d) non ricorrere a un altro responsabile senza autorizzazione scritta del titolare; e) assistere il titolare nel dare seguito alle richieste degli interessati; f) assistere il titolare negli obblighi degli artt. 32-36, compresa la comunicazione senza ingiustificato ritardo di ogni violazione dei dati personali di cui venga a conoscenza (art. 33, par. 2); g) al termine dell'intervento cancellare o restituire i dati, su scelta del titolare, salvo obblighi di legge; h) mettere a disposizione del titolare le informazioni necessarie a dimostrare il rispetto di questi obblighi e consentire le attività di revisione.");
			Fd("Luogo e data", (Place.Trim().Length > 0) ? (Place.Trim() + ", " + When.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)) : "");
			S("Il titolare (cliente)");
			S("Il responsabile (tecnico / fornitore)");
		}
		return b;
		void C(bool on, string t)
		{
			b.Add(new Block(K.Check, t, "", on));
		}
		void Fd(string l, string v)
		{
			b.Add(new Block(K.Field, l, V(v)));
		}
		void H(string t)
		{
			b.Add(new Block(K.Heading, t));
		}
		void P(string t)
		{
			b.Add(new Block(K.Para, t));
		}
		void S(string l)
		{
			b.Add(new Block(K.Sign, l));
		}
		void Sm(string t)
		{
			b.Add(new Block(K.Small, t));
		}
	}

	public PdfReport Pdf(Image? logo, string? pcName)
	{
		PdfReport pdfReport = new PdfReport
		{
			Title = "Modulo di autorizzazione all'intervento tecnico",
			PcName = pcName,
			Logo = logo,
			FontSize = 8.5f,
			Stamp = Stamp,
			Info = ""
		};
		foreach (Block item in Blocks())
		{
			switch (item.Kind)
			{
			case K.Heading:
				pdfReport.Add("");
				pdfReport.AddHeading(item.Text);
				break;
			case K.Para:
				pdfReport.Add(item.Text);
				break;
			case K.Check:
				pdfReport.Add((item.On ? "[X] " : "[ ] ") + item.Text);
				break;
			case K.Field:
				pdfReport.Add(item.Text + ": " + item.Value);
				break;
			case K.Sign:
				pdfReport.Add("");
				pdfReport.Add(item.Text + ":  ______________________________" + "______________________________".Substring(10));
				break;
			case K.PageBreak:
				pdfReport.PageBreak();
				break;
			case K.Small:
				pdfReport.Add(item.Text);
				break;
			}
		}
		return pdfReport;
	}

	public string Html()
	{
		StringBuilder sb = new StringBuilder();
		sb.Append("<!DOCTYPE html>\n<html lang=\"it\"><head><meta charset=\"utf-8\"><title>").Append(E("Modulo di autorizzazione all'intervento tecnico")).Append("</title><style>")
			.Append("body{font-family:Segoe UI,Arial,sans-serif;margin:24px auto;max-width:820px;color:#111;font-size:13px;line-height:1.45}")
			.Append("header{border-bottom:2px solid #c026d3;padding-bottom:8px;margin-bottom:10px}h1{font-size:19px;margin:0;color:#4c1d95}.sub{color:#555;font-size:12px}")
			.Append(".stamp{display:inline-block;border:1px solid #6d28d9;color:#5b21b6;padding:2px 8px;font:12px Consolas,monospace;margin-top:6px}")
			.Append("h2{font-size:14px;color:#5b21b6;border-bottom:1px solid #c026d3;margin:18px 0 6px}table.f{border-collapse:collapse;width:100%}table.f td{padding:2px 6px;vertical-align:top}table.f td.l{color:#555;width:38%}")
			.Append(".ck{margin:2px 0 2px 4px}.ck b{display:inline-block;width:14px;height:14px;border:1.5px solid #333;margin-right:8px;text-align:center;line-height:13px;font-size:12px;vertical-align:-2px}")
			.Append(".sign{display:flex;gap:24px;margin-top:14px}.sign div{flex:1;border-top:1px solid #333;padding-top:4px;margin-top:38px;color:#444}.small{font:11px Consolas,monospace;color:#333;white-space:pre-wrap}")
			.Append(".pb{page-break-before:always;break-before:page}footer{margin-top:8px;color:#555;font-size:12px}")
			.Append("@media print{body{margin:0;max-width:none}}</style></head><body>\n<header><h1>")
			.Append(E("iSINAPSi PCXX1 Pro"))
			.Append(" - ")
			.Append(E("Modulo di autorizzazione all'intervento tecnico"))
			.Append("</h1>")
			.Append("<div class=\"sub\">Versione ")
			.Append(E(AppPaths.Version))
			.Append(" · ")
			.Append(When.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
			.Append("</div>");
		string text;
		try
		{
			text = (Stamp ?? TechStamp.Current.Text()).Trim();
		}
		catch
		{
			text = "";
		}
		if (text != "")
		{
			sb.Append("<div class=\"stamp\">").Append(E(text)).Append("</div>");
		}
		sb.Append("</header>\n");
		bool inTable = false;
		List<string> signs = new List<string>();
		foreach (Block item in Blocks())
		{
			if (item.Kind != K.Field && inTable)
			{
				sb.Append("</table>\n");
				inTable = false;
			}
			if (item.Kind != K.Sign && signs.Count > 0)
			{
				Close();
			}
			switch (item.Kind)
			{
			case K.Heading:
				sb.Append("<h2>").Append(E(item.Text)).Append("</h2>\n");
				break;
			case K.Para:
				sb.Append("<p>").Append(E(item.Text)).Append("</p>\n");
				break;
			case K.Check:
				sb.Append("<div class=\"ck\"><b>").Append(item.On ? "X" : "&nbsp;").Append("</b>")
					.Append(E(item.Text))
					.Append("</div>\n");
				break;
			case K.Field:
				if (!inTable)
				{
					sb.Append("<table class=\"f\">");
					inTable = true;
				}
				sb.Append("<tr><td class=\"l\">").Append(E(item.Text)).Append("</td><td>")
					.Append(E(item.Value))
					.Append("</td></tr>\n");
				break;
			case K.Sign:
				signs.Add(item.Text);
				break;
			case K.PageBreak:
				sb.Append("<div class=\"pb\"></div>\n");
				break;
			case K.Small:
				sb.Append("<div class=\"small\">").Append(E(item.Text)).Append("</div>\n");
				break;
			}
		}
		Close();
		sb.Append("<footer>").Append(E("iSINAPSi · powered by Manuele overnext")).Append("</footer>\n</body></html>\n");
		return sb.ToString();
		void Close()
		{
			if (inTable)
			{
				sb.Append("</table>\n");
				inTable = false;
			}
			if (signs.Count > 0)
			{
				sb.Append("<div class=\"sign\">");
				foreach (string item2 in signs)
				{
					sb.Append("<div>").Append(E(item2)).Append("</div>");
				}
				sb.Append("</div>\n");
				signs.Clear();
			}
		}
		static string E(string s)
		{
			return ExportService.H(s);
		}
	}

	public string Csv()
	{
		List<string[]> list = new List<string[]>();
		list.Add(new string[2]
		{
			"Prodotto",
			"iSINAPSi PCXX1 Pro " + AppPaths.Version
		});
		list.Add(new string[2] { "Documento", "Modulo di autorizzazione all'intervento tecnico" });
		List<string[]> list2 = list;
		string text;
		try
		{
			text = (Stamp ?? TechStamp.Current.Text()).Trim();
		}
		catch
		{
			text = "";
		}
		if (text != "")
		{
			list2.Add(new string[2] { "Timbro", text });
		}
		foreach (Block item in Blocks())
		{
			switch (item.Kind)
			{
			case K.Heading:
				list2.Add(new string[2] { "Sezione", item.Text });
				break;
			case K.Field:
				list2.Add(new string[2]
				{
					item.Text,
					(item.Value == "______________________________") ? "" : item.Value
				});
				break;
			case K.Check:
				list2.Add(new string[2]
				{
					item.On ? "Sì" : "No",
					item.Text
				});
				break;
			case K.Para:
				list2.Add(new string[2] { "Testo", item.Text });
				break;
			case K.Sign:
				list2.Add(new string[2] { "Firma", item.Text });
				break;
			case K.Small:
				list2.Add(new string[2] { "Allegato", item.Text });
				break;
			}
		}
		list2.Add(new string[2] { "Firma", "iSINAPSi · powered by Manuele overnext" });
		return CsvText.Csv(new string[2] { "Campo", "Valore" }, list2);
	}

	public void Write(string file, int kind, Image? logo, string? pcName)
	{
		switch (kind)
		{
		case 1:
			Pdf(logo, pcName).Save(file);
			break;
		case 2:
		{
			using FileStream fileStream = new FileStream(file, FileMode.Create, FileAccess.Write, FileShare.None);
			byte[] bytes = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(Html());
			fileStream.Write(bytes, 0, bytes.Length);
			break;
		}
		default:
			CsvText.SaveCsv(file, Csv(), info: false);
			break;
		}
	}
}
