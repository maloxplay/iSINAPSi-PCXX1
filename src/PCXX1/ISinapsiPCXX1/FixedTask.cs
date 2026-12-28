using System;

namespace ISinapsiPCXX1;

internal sealed class FixedTask
{
	public string Name = "";

	public string Path = "";

	public string Xml = "";

	public bool Managed;

	public bool Enabled;

	public bool ExeMissing;

	public int State;

	public DateTime LastRun;

	public DateTime NextRun;

	public int LastResult;

	public Pianificazione.Job Job = new Pianificazione.Job();

	public string StateText
	{
		get
		{
			if (State != 4)
			{
				if (Enabled && State != 1)
				{
					return "attiva";
				}
				return "disattivata";
			}
			return "in esecuzione";
		}
	}

	public string ResultText => Pianificazione.DescribeResult(LastResult, LastRun);

	public string TriggerText
	{
		get
		{
			if (!Managed)
			{
				return "(attività non creata da PCXX1)";
			}
			return Pianificazione.DescribeTrigger(Job);
		}
	}
}
