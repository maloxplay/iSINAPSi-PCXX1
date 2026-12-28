using System;
using System.Threading;
using System.Threading.Tasks;

namespace ISinapsiPCXX1.Automation;

internal sealed class RunContext
{
	public ProcessRunner Runner = new ProcessRunner();

	public CancellationToken Token;

	public bool DryRun;

	public bool Confirmed;

	public Action<string, LogKind> Log = delegate
	{
	};

	public Action<string>? Raw;

	public Action<string>? BeginStep;

	public Func<string, bool>? ConfirmStep;

	public Func<string, Task<bool>>? RestorePoint;

	public Probe Probe = new Probe();

	public string Client = "";

	public string Technician = "";

	public string ReportDir = "";

	public RunResult Result = new RunResult();

	internal StepResult? Current;

	public void Line(string s)
	{
		StepResult current = Current;
		if (current != null && !s.StartsWith("##PROGRESS|", StringComparison.Ordinal) && current.Righe.Count < 400)
		{
			current.Righe.Add(s);
		}
		if (Raw != null)
		{
			Raw(s);
		}
		else if (!s.StartsWith("##PROGRESS|", StringComparison.Ordinal))
		{
			Log(s, LogKind.Dim);
		}
	}
}
