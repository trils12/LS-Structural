using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class WindDirectionResult
{
	[CompilerGenerated]
	private string l5GNRYbYIJY;

	[CompilerGenerated]
	private double oaWNRd51TEG;

	[CompilerGenerated]
	private double LQpNRpneqay;

	[CompilerGenerated]
	private double jMPNRt2trAx;

	[CompilerGenerated]
	private double rmxNRzPaP85;

	[CompilerGenerated]
	private List<WindStoryLoadResult> XPINJVCHBi3 = new List<WindStoryLoadResult>();

	internal static object uLc5lA64sr6Dcm9e67qD;

	public string DirectionName
	{
		[CompilerGenerated]
		get
		{
			return l5GNRYbYIJY;
		}
		[CompilerGenerated]
		set
		{
			l5GNRYbYIJY = value;
		}
	}

	public double B
	{
		[CompilerGenerated]
		get
		{
			return oaWNRd51TEG;
		}
		[CompilerGenerated]
		set
		{
			oaWNRd51TEG = value;
		}
	}

	public double D
	{
		[CompilerGenerated]
		get
		{
			return LQpNRpneqay;
		}
		[CompilerGenerated]
		set
		{
			LQpNRpneqay = value;
		}
	}

	public double C
	{
		[CompilerGenerated]
		get
		{
			return jMPNRt2trAx;
		}
		[CompilerGenerated]
		set
		{
			jMPNRt2trAx = value;
		}
	}

	public double Gf
	{
		[CompilerGenerated]
		get
		{
			return rmxNRzPaP85;
		}
		[CompilerGenerated]
		set
		{
			rmxNRzPaP85 = value;
		}
	}

	public List<WindStoryLoadResult> FloorResults
	{
		[CompilerGenerated]
		get
		{
			return XPINJVCHBi3;
		}
		[CompilerGenerated]
		set
		{
			XPINJVCHBi3 = value;
		}
	}

	public double TotalFk => FloorResults.Sum((WindStoryLoadResult f) => f.Fk);

	public double TotalFtt => FloorResults.Sum((WindStoryLoadResult f) => f.Ftt);

	internal static bool iJhi6t64HolgDFwBtl9L()
	{
		return uLc5lA64sr6Dcm9e67qD == null;
	}
}
