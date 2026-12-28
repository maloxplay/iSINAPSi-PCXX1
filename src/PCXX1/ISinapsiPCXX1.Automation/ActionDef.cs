using System;
using System.Threading.Tasks;

namespace ISinapsiPCXX1.Automation;

internal sealed class ActionDef
{
	public string Id = "";

	public string Description = "";

	public string Category = "";

	public bool Modifies;

	public bool Destructive;

	public string[] Parameters = Array.Empty<string>();

	public string ParamHelp = "";

	public Func<Profile.Step, string?>? Validate;

	public Func<Profile.Step, string> Preview = (Profile.Step s) => s.Nome;

	public Func<RunContext, Profile.Step, Task<Outcome>> Run = (RunContext c, Profile.Step s) => Task.FromResult(Outcome.Fail("non implementata"));
}
