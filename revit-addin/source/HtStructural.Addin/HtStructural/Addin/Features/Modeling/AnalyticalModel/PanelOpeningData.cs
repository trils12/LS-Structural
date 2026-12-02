using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class PanelOpeningData
{
	[CompilerGenerated]
	private int lwSm5g53He4;

	[CompilerGenerated]
	private int nsFm5aRcnHy;

	[CompilerGenerated]
	private double[] eR6m5KvOqYT;

	[CompilerGenerated]
	private double[] NrSm5ELBNST;

	[CompilerGenerated]
	private double[] LpOm54ZetXW;

	private static object uwDk5Y6GhuhT9wgM5onr;

	public int HostPanelRevitId
	{
		[CompilerGenerated]
		get
		{
			return lwSm5g53He4;
		}
		[CompilerGenerated]
		set
		{
			lwSm5g53He4 = value;
		}
	}

	public int RevitId
	{
		[CompilerGenerated]
		get
		{
			return nsFm5aRcnHy;
		}
		[CompilerGenerated]
		set
		{
			nsFm5aRcnHy = value;
		}
	}

	public double[] X
	{
		[CompilerGenerated]
		get
		{
			return eR6m5KvOqYT;
		}
		[CompilerGenerated]
		set
		{
			eR6m5KvOqYT = value;
		}
	}

	public double[] Y
	{
		[CompilerGenerated]
		get
		{
			return NrSm5ELBNST;
		}
		[CompilerGenerated]
		set
		{
			NrSm5ELBNST = value;
		}
	}

	public double[] Z
	{
		[CompilerGenerated]
		get
		{
			return LpOm54ZetXW;
		}
		[CompilerGenerated]
		set
		{
			LpOm54ZetXW = value;
		}
	}

	public int NumPoints => X?.Length ?? 0;

	internal static bool yGFQEQ6Gw210IZfsArLp()
	{
		return uwDk5Y6GhuhT9wgM5onr == null;
	}
}
