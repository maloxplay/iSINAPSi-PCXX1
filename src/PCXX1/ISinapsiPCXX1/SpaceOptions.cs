using System.Collections.Generic;

namespace ISinapsiPCXX1;

internal sealed class SpaceOptions
{
	public bool Recurse = true;

	public bool Hidden = true;

	public bool SystemFiles;

	public List<string> Exclude = new List<string>();
}
