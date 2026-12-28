namespace ISinapsiPCXX1;

internal sealed class ServiceInfo
{
	public string Name = "";

	public string Display = "";

	public string Status = "";

	public string StartMode = "";

	public string ImagePath = "";

	public bool Delayed;

	public bool Critical;

	public bool Windows;

	public string StartText
	{
		get
		{
			if (!(StartMode == "Automatic"))
			{
				if (!(StartMode == "Manual"))
				{
					if (!(StartMode == "Disabled"))
					{
						if (!(StartMode == "Boot") && !(StartMode == "System"))
						{
							return StartMode;
						}
						return "Driver (" + StartMode + ")";
					}
					return "Disabilitato";
				}
				return "Manuale";
			}
			if (!Delayed)
			{
				return "Automatico";
			}
			return "Automatico (ritardato)";
		}
	}

	public string StatusText
	{
		get
		{
			if (!(Status == "Running"))
			{
				if (!(Status == "Stopped"))
				{
					if (!(Status == "Paused"))
					{
						return Status;
					}
					return "In pausa";
				}
				return "Arrestato";
			}
			return "In esecuzione";
		}
	}

	public string ScStart
	{
		get
		{
			if (!(StartMode == "Automatic"))
			{
				if (!(StartMode == "Manual"))
				{
					if (!(StartMode == "Disabled"))
					{
						return "";
					}
					return "disabled";
				}
				return "demand";
			}
			if (!Delayed)
			{
				return "auto";
			}
			return "delayed-auto";
		}
	}
}
