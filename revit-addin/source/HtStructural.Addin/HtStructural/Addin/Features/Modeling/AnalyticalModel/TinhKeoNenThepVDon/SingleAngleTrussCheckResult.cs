using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepVDon;

public class SingleAngleTrussCheckResult
{
	[CompilerGenerated]
	private SingleAngleSectionProperties B48MkcdbZnF = new SingleAngleSectionProperties();

	[CompilerGenerated]
	private double eOFMkTOIwQR;

	[CompilerGenerated]
	private double KGmMk3leO8x;

	[CompilerGenerated]
	private double yqXMkZNKQUO;

	[CompilerGenerated]
	private double NJ5MkPpL698;

	[CompilerGenerated]
	private double uxiMkRFsBj7;

	[CompilerGenerated]
	private double v6RMkJSjkD4;

	[CompilerGenerated]
	private double dpHMkDWDA06;

	[CompilerGenerated]
	private double Ag0MkbQFGwQ;

	[CompilerGenerated]
	private double X3ZMkvwm932;

	[CompilerGenerated]
	private double FVCMkBwx9VM;

	[CompilerGenerated]
	private double rpqMkGWh8qx;

	[CompilerGenerated]
	private double ocuMkhXvcwO;

	[CompilerGenerated]
	private double P5JMkwsWWca;

	[CompilerGenerated]
	private bool BblMkQ8AM9E;

	[CompilerGenerated]
	private SingleAngleTrussCheckState KQBMk6p1VC0;

	[CompilerGenerated]
	private double LTIMkrZAJt3;

	[CompilerGenerated]
	private string LaoMkXnxLIG = string.Empty;

	[CompilerGenerated]
	private List<SingleAngleCheckSummaryItem> mlQMk09mmNZ = new List<SingleAngleCheckSummaryItem>();

	[CompilerGenerated]
	private List<SingleAngleCheckItem> GKvMk24sOfk = new List<SingleAngleCheckItem>();

	[CompilerGenerated]
	private List<SingleAngleCalcStep> zwmMkfTPfRg = new List<SingleAngleCalcStep>();

	[CompilerGenerated]
	private string mBDMkIN1kxw = string.Empty;

	[CompilerGenerated]
	private string x16MkyNYFmC = string.Empty;

	[CompilerGenerated]
	private string ryBMkSRVp0Z = string.Empty;

	internal static object NLHZhdQE1tXL0NX8SWMe;

	public SingleAngleSectionProperties Props
	{
		[CompilerGenerated]
		get
		{
			return B48MkcdbZnF;
		}
		[CompilerGenerated]
		set
		{
			B48MkcdbZnF = value;
		}
	}

	public double Length0M
	{
		[CompilerGenerated]
		get
		{
			return eOFMkTOIwQR;
		}
		[CompilerGenerated]
		set
		{
			eOFMkTOIwQR = value;
		}
	}

	public double LamX
	{
		[CompilerGenerated]
		get
		{
			return KGmMk3leO8x;
		}
		[CompilerGenerated]
		set
		{
			KGmMk3leO8x = value;
		}
	}

	public double LamY
	{
		[CompilerGenerated]
		get
		{
			return yqXMkZNKQUO;
		}
		[CompilerGenerated]
		set
		{
			yqXMkZNKQUO = value;
		}
	}

	public double LamMin
	{
		[CompilerGenerated]
		get
		{
			return NJ5MkPpL698;
		}
		[CompilerGenerated]
		set
		{
			NJ5MkPpL698 = value;
		}
	}

	public double LamMax
	{
		[CompilerGenerated]
		get
		{
			return uxiMkRFsBj7;
		}
		[CompilerGenerated]
		set
		{
			uxiMkRFsBj7 = value;
		}
	}

	public double LamBar
	{
		[CompilerGenerated]
		get
		{
			return v6RMkJSjkD4;
		}
		[CompilerGenerated]
		set
		{
			v6RMkJSjkD4 = value;
		}
	}

	public double LamLimit
	{
		[CompilerGenerated]
		get
		{
			return dpHMkDWDA06;
		}
		[CompilerGenerated]
		set
		{
			dpHMkDWDA06 = value;
		}
	}

	public double Phi
	{
		[CompilerGenerated]
		get
		{
			return Ag0MkbQFGwQ;
		}
		[CompilerGenerated]
		set
		{
			Ag0MkbQFGwQ = value;
		}
	}

	public double StressMpa
	{
		[CompilerGenerated]
		get
		{
			return X3ZMkvwm932;
		}
		[CompilerGenerated]
		set
		{
			X3ZMkvwm932 = value;
		}
	}

	public double StressLimitMpa
	{
		[CompilerGenerated]
		get
		{
			return FVCMkBwx9VM;
		}
		[CompilerGenerated]
		set
		{
			FVCMkBwx9VM = value;
		}
	}

	public double FsRatio
	{
		[CompilerGenerated]
		get
		{
			return rpqMkGWh8qx;
		}
		[CompilerGenerated]
		set
		{
			rpqMkGWh8qx = value;
		}
	}

	public double LamBarF
	{
		[CompilerGenerated]
		get
		{
			return ocuMkhXvcwO;
		}
		[CompilerGenerated]
		set
		{
			ocuMkhXvcwO = value;
		}
	}

	public double LamBarUf
	{
		[CompilerGenerated]
		get
		{
			return P5JMkwsWWca;
		}
		[CompilerGenerated]
		set
		{
			P5JMkwsWWca = value;
		}
	}

	public bool IsLocalStable
	{
		[CompilerGenerated]
		get
		{
			return BblMkQ8AM9E;
		}
		[CompilerGenerated]
		set
		{
			BblMkQ8AM9E = value;
		}
	}

	public SingleAngleTrussCheckState OverallState
	{
		[CompilerGenerated]
		get
		{
			return KQBMk6p1VC0;
		}
		[CompilerGenerated]
		set
		{
			KQBMk6p1VC0 = value;
		}
	}

	public string OverallText
	{
		get
		{
			if (OverallState == SingleAngleTrussCheckState.Pass)
			{
				return "ĐẠT";
			}
			return "KHÔNG ĐẠT";
		}
	}

	public double MaxRatio
	{
		[CompilerGenerated]
		get
		{
			return LTIMkrZAJt3;
		}
		[CompilerGenerated]
		set
		{
			LTIMkrZAJt3 = value;
		}
	}

	public string MaxRatioCheckName
	{
		[CompilerGenerated]
		get
		{
			return LaoMkXnxLIG;
		}
		[CompilerGenerated]
		set
		{
			LaoMkXnxLIG = value;
		}
	}

	public List<SingleAngleCheckSummaryItem> CheckItems
	{
		[CompilerGenerated]
		get
		{
			return mlQMk09mmNZ;
		}
		[CompilerGenerated]
		set
		{
			mlQMk09mmNZ = value;
		}
	}

	public List<SingleAngleCheckItem> Checks
	{
		[CompilerGenerated]
		get
		{
			return GKvMk24sOfk;
		}
		[CompilerGenerated]
		set
		{
			GKvMk24sOfk = value;
		}
	}

	public List<SingleAngleCalcStep> ExplanationSteps
	{
		[CompilerGenerated]
		get
		{
			return zwmMkfTPfRg;
		}
		[CompilerGenerated]
		set
		{
			zwmMkfTPfRg = value;
		}
	}

	public string FullExplanationText
	{
		[CompilerGenerated]
		get
		{
			return mBDMkIN1kxw;
		}
		[CompilerGenerated]
		set
		{
			mBDMkIN1kxw = value;
		}
	}

	public string DetailReport
	{
		[CompilerGenerated]
		get
		{
			return x16MkyNYFmC;
		}
		[CompilerGenerated]
		set
		{
			x16MkyNYFmC = value;
		}
	}

	public string HtmlReport
	{
		[CompilerGenerated]
		get
		{
			return ryBMkSRVp0Z;
		}
		[CompilerGenerated]
		set
		{
			ryBMkSRVp0Z = value;
		}
	}

	internal static bool bqFEdbQE7vGIMedA4xsV()
	{
		return NLHZhdQE1tXL0NX8SWMe == null;
	}
}
