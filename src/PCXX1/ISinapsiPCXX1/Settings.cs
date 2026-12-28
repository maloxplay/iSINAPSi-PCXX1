using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ISinapsiPCXX1;

internal sealed class Settings
{
	public const string Signature = "iSINAPSi";

	public const string SignaturePoweredBy = "powered by Manuele overnext";

	public const string SignatureFull = "iSINAPSi · powered by Manuele overnext";

	public string Tecnico = "";

	public string Cliente = "";

	public string Azienda = "";

	public bool RicordaCliente = true;

	public bool OscuraNomePC;

	public string BackupDriverCartella = "";

	public bool BackupDriverZip = true;

	public static string FilePath => Path.Combine(AppPaths.DataDir, "Impostazioni.json");

	public static Settings Load()
	{
		Settings settings = new Settings();
		try
		{
			if (!File.Exists(FilePath))
			{
				return settings;
			}
			Dictionary<string, object> d = Json.Obj(Json.Parse(File.ReadAllText(FilePath, Encoding.UTF8)));
			settings.Tecnico = Clean(Json.Str(d, "tecnico") ?? "", 80);
			settings.Cliente = Clean(Json.Str(d, "cliente") ?? "", 120);
			settings.Azienda = Clean(Json.Str(d, "azienda") ?? "", 120);
			settings.RicordaCliente = Json.Bool(d, "ricordaCliente").GetValueOrDefault(true);
			if (!settings.RicordaCliente)
			{
				settings.Cliente = "";
			}
			settings.OscuraNomePC = Json.Bool(d, "oscuraNomePC").GetValueOrDefault();
			settings.BackupDriverCartella = Clean(Json.Str(d, "backupDriverCartella") ?? "", 260);
			settings.BackupDriverZip = Json.Bool(d, "backupDriverZip").GetValueOrDefault(true);
		}
		catch (Exception ex)
		{
			FileLog.Write("Impostazioni.json non leggibile, uso i valori predefiniti: " + ex.Message);
		}
		return settings;
	}

	public void Save()
	{
		try
		{
			Dictionary<string, object> value = new Dictionary<string, object>
			{
				["azienda"] = Azienda,
				["tecnico"] = Tecnico,
				["cliente"] = (RicordaCliente ? Cliente : ""),
				["ricordaCliente"] = RicordaCliente,
				["oscuraNomePC"] = OscuraNomePC,
				["backupDriverCartella"] = BackupDriverCartella,
				["backupDriverZip"] = BackupDriverZip
			};
			Directory.CreateDirectory(AppPaths.DataDir);
			File.WriteAllText(FilePath, Json.Serialize(value) + "\n", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch (Exception ex)
		{
			FileLog.Write("Impossibile salvare Impostazioni.json: " + ex.Message);
		}
	}

	public static string Clean(string s, int max)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = s ?? "";
		foreach (char c in text)
		{
			if (!char.IsControl(c))
			{
				stringBuilder.Append(c);
			}
		}
		string text2 = stringBuilder.ToString().Trim();
		if (text2.Length <= max)
		{
			return text2;
		}
		return text2.Substring(0, max);
	}
}
