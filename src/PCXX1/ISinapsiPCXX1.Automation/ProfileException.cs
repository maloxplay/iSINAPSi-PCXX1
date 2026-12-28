using System;

namespace ISinapsiPCXX1.Automation;

internal sealed class ProfileException : Exception
{
	public ProfileException(string msg)
		: base(msg)
	{
	}
}
