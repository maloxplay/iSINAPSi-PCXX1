using Microsoft.Win32;

namespace ISinapsiPCXX1;

internal sealed class StartupEntry
{
	public enum Kind
	{
		Registro,
		Cartella,
		Attivita
	}

	public Kind Type;

	public string Name = "";

	public string Location = "";

	public string Command = "";

	public bool Enabled = true;

	public bool CanToggle = true;

	public string Note = "";

	public RegistryHive ApprovedHive;

	public string ApprovedSub = "";

	public string FilePath = "";

	public string TaskFullName = "";

	public bool IsMicrosoftTask;

	public string TypeText
	{
		get
		{
			if (Type != 0)
			{
				if (Type != Kind.Cartella)
				{
					return "Attività pianificata";
				}
				return "Cartella Esecuzione automatica";
			}
			return "Registro (Run)";
		}
	}

	public string Key
	{
		get
		{
			if (Type != Kind.Attivita)
			{
				return "approved|" + ApprovedHive.ToString() + "|" + ApprovedSub + "|" + Name;
			}
			return "task|" + TaskFullName;
		}
	}
}
