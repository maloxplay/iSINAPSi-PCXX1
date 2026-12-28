using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ISinapsiPCXX1;

internal sealed class TechStamp
{
	public const string OvernextGroup = "overnext";

	public string Nick = "";

	public string Group = "";

	public bool Enabled = true;

	public bool OvernextUnlocked;

	private static TechStamp? _current;

	public static string FilePath => Path.Combine(AppPaths.DataDir, "Timbro.json");

	public static TechStamp Current
	{
		get
		{
			return _current ?? (_current = Load());
		}
		set
		{
			_current = value;
		}
	}

	public string Text()
	{
		if (!Enabled || Nick.Trim().Length == 0)
		{
			return "";
		}
		string text = Group.Trim();
		bool flag = OvernextUnlocked && text.Equals("overnext", StringComparison.OrdinalIgnoreCase);
		return "Tecnico: " + Nick.Trim() + ((text.Length > 0) ? (" @ " + text) : "") + (flag ? "  [badge overnext]" : "");
	}

	public static TechStamp Load()
	{
		TechStamp techStamp = new TechStamp();
		try
		{
			if (!File.Exists(FilePath))
			{
				return techStamp;
			}
			Dictionary<string, object> d = Json.Obj(Json.Parse(File.ReadAllText(FilePath, Encoding.UTF8)));
			techStamp.Nick = Settings.Clean(Json.Str(d, "nick") ?? "", 40);
			techStamp.Group = Settings.Clean(Json.Str(d, "gruppo") ?? "", 40);
			techStamp.Enabled = Json.Bool(d, "attivo").GetValueOrDefault(true);
			techStamp.OvernextUnlocked = Json.Bool(d, "overnext").GetValueOrDefault();
		}
		catch (Exception ex)
		{
			FileLog.Write("Timbro.json non leggibile: " + ex.Message);
		}
		return techStamp;
	}

	public void Save()
	{
		Nick = Settings.Clean(Nick, 40);
		Group = Settings.Clean(Group, 40);
		try
		{
			Directory.CreateDirectory(AppPaths.DataDir);
			File.WriteAllText(FilePath, Json.Serialize(new Dictionary<string, object>
			{
				["nick"] = Nick,
				["gruppo"] = Group,
				["attivo"] = Enabled,
				["overnext"] = OvernextUnlocked
			}) + "\n", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch (Exception ex)
		{
			FileLog.Write("Impossibile salvare Timbro.json: " + ex.Message);
		}
		_current = this;
	}
}
