using System.Text.RegularExpressions;

namespace ISinapsiPCXX1;

internal static class FeedbackConfig
{
	public const string Repo = "maloxplay/iSINAPSi-PCXX1";

	public const string Email = "isinapsicloud@gmail.com";

	public static bool RepoConfigured
	{
		get
		{
			if (!"maloxplay/iSINAPSi-PCXX1".Contains("OWNER") && !"maloxplay/iSINAPSi-PCXX1".Contains("REPO"))
			{
				return Regex.IsMatch("maloxplay/iSINAPSi-PCXX1", "^[A-Za-z0-9-]+/[A-Za-z0-9._-]+$");
			}
			return false;
		}
	}

	public static bool EmailConfigured => Regex.IsMatch("isinapsicloud@gmail.com", "^[^@\\s]+@[^@\\s]+\\.[^@\\s]+$");
}
