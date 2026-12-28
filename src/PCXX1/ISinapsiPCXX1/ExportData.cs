using System;
using System.Collections.Generic;

namespace ISinapsiPCXX1;

internal sealed class ExportData
{
	public string Title = "";

	public string Outcome = "";

	public List<string> Summary = new List<string>();

	public string[]? Columns;

	public List<string[]> Rows = new List<string[]>();

	public List<(string Text, string Level)> Lines = new List<(string, string)>();

	public DateTime When = DateTime.Now;

	public string? Stamp;

	public string StampText()
	{
		try
		{
			return (Stamp ?? TechStamp.Current.Text()).Trim();
		}
		catch
		{
			return "";
		}
	}
}
