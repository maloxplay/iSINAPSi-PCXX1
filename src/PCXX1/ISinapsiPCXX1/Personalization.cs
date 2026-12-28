using System.Collections.Generic;
using System.Linq;

namespace ISinapsiPCXX1;

internal static class Personalization
{
	public static string Company = "";

	public static string Technician = "";

	public static string Client = "";

	public static void From(Settings s)
	{
		Company = s.Azienda;
		Technician = s.Tecnico;
		Client = s.Cliente;
	}

	public static List<(string Label, string Value)> Pairs(string? company = null, string? technician = null, string? client = null)
	{
		List<(string, string)> r = new List<(string, string)>();
		Add("Azienda", company ?? Company);
		Add("Tecnico", technician ?? Technician);
		Add("Cliente", client ?? Client);
		return r;
		void Add(string l, string? v)
		{
			v = Settings.Clean(v ?? "", 120);
			if (v.Length > 0)
			{
				r.Add((l, v));
			}
		}
	}

	public static string Line()
	{
		return string.Join(" · ", from p in Pairs()
			select p.Label + ": " + p.Value);
	}

	public static IEnumerable<string[]> CsvRows()
	{
		return from p in Pairs()
			select new string[2] { p.Label, p.Value };
	}
}
