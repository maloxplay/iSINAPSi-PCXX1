using System;
using System.Collections.Generic;

namespace ISinapsiPCXX1;

internal sealed class SpaceStats
{
	public long Files;

	public long Dirs;

	public long Bytes;

	public int Denied;

	public int Links;

	public int Excluded;

	public int Errors;

	public bool Cancelled;

	public List<string> DeniedPaths = new List<string>();

	public TimeSpan Elapsed;

	public volatile string Current = "";
}
