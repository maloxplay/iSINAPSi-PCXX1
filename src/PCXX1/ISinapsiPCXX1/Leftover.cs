using Microsoft.Win32;

namespace ISinapsiPCXX1;

internal sealed class Leftover
{
	public enum Kind
	{
		Cartella,
		File,
		Registro,
		Servizio,
		Attivita,
		Collegamento,
		Avvio,
		Firewall,
		Driver
	}

	public Kind Type;

	public string Path = "";

	public string Detail = "";

	public bool Safe;

	public string Reason = "";

	public RegistryHive Hive;

	public RegistryView View;

	public string SubKey = "";

	public string ValueName = "";

	public string Label => RemovalPolicy.Label(Safe);

	public string TypeText => Type switch
	{
		Kind.Attivita => "Attività pianificata", 
		Kind.Avvio => "Avvio automatico", 
		Kind.Firewall => "Regola firewall", 
		_ => Type.ToString(), 
	};
}
