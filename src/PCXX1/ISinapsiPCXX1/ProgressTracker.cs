using System;
using System.Diagnostics;

namespace ISinapsiPCXX1;

internal sealed class ProgressTracker
{
	private readonly Stopwatch _sw = new Stopwatch();

	private int _pct;

	public TimeSpan? FixedElapsed;

	public bool Running { get; private set; }

	public bool Indeterminate { get; private set; }

	public int Percent => _pct;

	public string? FinalText { get; private set; }

	public ProgressOutcome? Outcome { get; private set; }

	public TimeSpan Elapsed => FixedElapsed ?? _sw.Elapsed;

	public string TimeText => FinalText ?? Clock(Elapsed);

	public string PercentText
	{
		get
		{
			if (!Indeterminate || !Running)
			{
				return _pct + " %";
			}
			return "in corso (totale non stimabile)";
		}
	}

	public void Start()
	{
		_pct = 0;
		Indeterminate = false;
		FinalText = null;
		Outcome = null;
		Running = true;
		_sw.Restart();
	}

	public int Report(int pct)
	{
		if (!Running)
		{
			return _pct;
		}
		if (pct < 0)
		{
			Indeterminate = true;
			return _pct;
		}
		Indeterminate = false;
		int num = Math.Min(99, pct);
		if (num > _pct)
		{
			_pct = num;
		}
		return _pct;
	}

	public string Finish(ProgressOutcome o)
	{
		if (!Running && FinalText != null)
		{
			return FinalText;
		}
		Running = false;
		_sw.Stop();
		Outcome = o;
		if (o == ProgressOutcome.Completed)
		{
			_pct = 100;
			Indeterminate = false;
		}
		FinalText = Final(o, Elapsed);
		return FinalText;
	}

	public static string Clock(TimeSpan t)
	{
		return ScanProgress.Clock(t);
	}

	public static string Final(ProgressOutcome o, TimeSpan t)
	{
		return o switch
		{
			ProgressOutcome.Cancelled => "Annullato dopo " + Clock(t), 
			ProgressOutcome.Completed => "Completato in " + Clock(t), 
			_ => "Errore dopo " + Clock(t), 
		};
	}
}
