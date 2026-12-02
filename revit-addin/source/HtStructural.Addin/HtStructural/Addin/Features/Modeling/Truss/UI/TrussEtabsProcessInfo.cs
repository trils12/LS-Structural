using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public class TrussEtabsProcessInfo
{
	[CompilerGenerated]
	private int Di8j9RyC0RX;

	[CompilerGenerated]
	private string XkSj9JPXsAN;

	internal static object EVQso56X47IQoWBHjXOT;

	public int Pid
	{
		[CompilerGenerated]
		get
		{
			return Di8j9RyC0RX;
		}
		[CompilerGenerated]
		set
		{
			Di8j9RyC0RX = value;
		}
	}

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return XkSj9JPXsAN;
		}
		[CompilerGenerated]
		set
		{
			XkSj9JPXsAN = value;
		}
	}

	public string Display => $"{Title} (PID: {Pid})";

	internal static bool zqe9FN6XoessHmHcCSqh()
	{
		return EVQso56X47IQoWBHjXOT == null;
	}
}
