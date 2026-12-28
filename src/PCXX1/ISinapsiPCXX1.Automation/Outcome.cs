namespace ISinapsiPCXX1.Automation;

internal sealed class Outcome
{
	public bool Ok = true;

	public string Message = "";

	public bool Reboot;

	public static Outcome Success(string msg = "")
	{
		return new Outcome
		{
			Ok = true,
			Message = msg
		};
	}

	public static Outcome Fail(string msg)
	{
		return new Outcome
		{
			Ok = false,
			Message = msg
		};
	}
}
