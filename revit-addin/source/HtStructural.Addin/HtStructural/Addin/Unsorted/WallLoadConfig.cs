using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Unsorted;

public class WallLoadConfig
{
	[CompilerGenerated]
	private List<BrickWallTypeLoad> kpCna1m4KaJ = new List<BrickWallTypeLoad>();

	[CompilerGenerated]
	private Dictionary<string, double> iTAna793Kwt = new Dictionary<string, double>();

	private static object kd2G3chp5VSaucx80XtD;

	public List<BrickWallTypeLoad> WallTypes
	{
		[CompilerGenerated]
		get
		{
			return kpCna1m4KaJ;
		}
		[CompilerGenerated]
		set
		{
			kpCna1m4KaJ = value;
		}
	}

	public Dictionary<string, double> BeamHeights
	{
		[CompilerGenerated]
		get
		{
			return iTAna793Kwt;
		}
		[CompilerGenerated]
		set
		{
			iTAna793Kwt = value;
		}
	}

	internal static bool foIoCehpuN0Nb5jPyUwE()
	{
		return kd2G3chp5VSaucx80XtD == null;
	}
}
