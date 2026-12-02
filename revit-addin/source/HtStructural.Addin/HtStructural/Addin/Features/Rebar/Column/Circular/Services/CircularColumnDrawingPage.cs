using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Rebar.Column.Circular.Services;

public class CircularColumnDrawingPage
{
	[CompilerGenerated]
	private DrawingScene Fu7CfEp2FE9 = new DrawingScene();

	[CompilerGenerated]
	private CircularColumnGroupModel pDnCf4SaP1g;

	[CompilerGenerated]
	private List<CircularColumnBbsItem> hLICfoYBmwI = new List<CircularColumnBbsItem>();

	[CompilerGenerated]
	private List<CircularColumnBoqRow> hqYCfkHVpWx = new List<CircularColumnBoqRow>();

	[CompilerGenerated]
	private double CZoCfAITihv = 25.0;

	[CompilerGenerated]
	private double zBGCfFE5ZCT = 25.0;

	[CompilerGenerated]
	private double cjSCfYEOdJt = 20.0;

	[CompilerGenerated]
	private double Oa4CfdBYh6I = 420.0;

	[CompilerGenerated]
	private double N68CfpSoprm = 297.0;

	[CompilerGenerated]
	private int UhjCftiGQcU = 1;

	[CompilerGenerated]
	private double dvkCfzcPPkO;

	[CompilerGenerated]
	private double QtACIVlyKtw;

	[CompilerGenerated]
	private double WaACInm3LEA;

	[CompilerGenerated]
	private double kP4CIsseNTE;

	[CompilerGenerated]
	private bool WDfCIHWaXm9;

	[CompilerGenerated]
	private List<Tuple<double, double, double, double>> lljCIU2liyS = new List<Tuple<double, double, double, double>>();

	[CompilerGenerated]
	private List<CircularColumnBlockHitInfo> iGjCILXUB2s = new List<CircularColumnBlockHitInfo>();

	[CompilerGenerated]
	private List<CircularColumnBarTagHitInfo> zKMCICsawZm = new List<CircularColumnBarTagHitInfo>();

	[CompilerGenerated]
	private List<CircularColumnBarDotHitInfo> U5iCIiCBv9R = new List<CircularColumnBarDotHitInfo>();

	[CompilerGenerated]
	private List<CircularColumnBarHitInfo> piZCIedaaTA = new List<CircularColumnBarHitInfo>();

	internal static object GXW7X7wAIspkINH3NKeg;

	public DrawingScene Scene
	{
		[CompilerGenerated]
		get
		{
			return Fu7CfEp2FE9;
		}
		[CompilerGenerated]
		set
		{
			Fu7CfEp2FE9 = value;
		}
	}

	public CircularColumnGroupModel SourceModel
	{
		[CompilerGenerated]
		get
		{
			return pDnCf4SaP1g;
		}
		[CompilerGenerated]
		set
		{
			pDnCf4SaP1g = value;
		}
	}

	public List<CircularColumnBbsItem> BbsItems
	{
		[CompilerGenerated]
		get
		{
			return hLICfoYBmwI;
		}
		[CompilerGenerated]
		set
		{
			hLICfoYBmwI = value;
		}
	}

	public List<CircularColumnBoqRow> BoqRows
	{
		[CompilerGenerated]
		get
		{
			return hqYCfkHVpWx;
		}
		[CompilerGenerated]
		set
		{
			hqYCfkHVpWx = value;
		}
	}

	public double FrameScale
	{
		[CompilerGenerated]
		get
		{
			return CZoCfAITihv;
		}
		[CompilerGenerated]
		set
		{
			CZoCfAITihv = value;
		}
	}

	public double McdScale
	{
		[CompilerGenerated]
		get
		{
			return zBGCfFE5ZCT;
		}
		[CompilerGenerated]
		set
		{
			zBGCfFE5ZCT = value;
		}
	}

	public double McnScale
	{
		[CompilerGenerated]
		get
		{
			return cjSCfYEOdJt;
		}
		[CompilerGenerated]
		set
		{
			cjSCfYEOdJt = value;
		}
	}

	public double OuterWidthMm
	{
		[CompilerGenerated]
		get
		{
			return Oa4CfdBYh6I;
		}
		[CompilerGenerated]
		set
		{
			Oa4CfdBYh6I = value;
		}
	}

	public double OuterHeightMm
	{
		[CompilerGenerated]
		get
		{
			return N68CfpSoprm;
		}
		[CompilerGenerated]
		set
		{
			N68CfpSoprm = value;
		}
	}

	public int McdSegmentCount
	{
		[CompilerGenerated]
		get
		{
			return UhjCftiGQcU;
		}
		[CompilerGenerated]
		set
		{
			UhjCftiGQcU = value;
		}
	}

	public double TotalConcreteM3
	{
		[CompilerGenerated]
		get
		{
			return dvkCfzcPPkO;
		}
		[CompilerGenerated]
		set
		{
			dvkCfzcPPkO = value;
		}
	}

	public double TotalFormworkM2
	{
		[CompilerGenerated]
		get
		{
			return QtACIVlyKtw;
		}
		[CompilerGenerated]
		set
		{
			QtACIVlyKtw = value;
		}
	}

	public double TotalRebarKg
	{
		[CompilerGenerated]
		get
		{
			return WaACInm3LEA;
		}
		[CompilerGenerated]
		set
		{
			WaACInm3LEA = value;
		}
	}

	public double SteelRatioKgM3
	{
		[CompilerGenerated]
		get
		{
			return kP4CIsseNTE;
		}
		[CompilerGenerated]
		set
		{
			kP4CIsseNTE = value;
		}
	}

	public bool IsUsing3DScanSchedule
	{
		[CompilerGenerated]
		get
		{
			return WDfCIHWaXm9;
		}
		[CompilerGenerated]
		set
		{
			WDfCIHWaXm9 = value;
		}
	}

	public List<Tuple<double, double, double, double>> TitleBlockPreviewLinesScene
	{
		[CompilerGenerated]
		get
		{
			return lljCIU2liyS;
		}
		[CompilerGenerated]
		set
		{
			lljCIU2liyS = value;
		}
	}

	public List<CircularColumnBlockHitInfo> BlockHandles
	{
		[CompilerGenerated]
		get
		{
			return iGjCILXUB2s;
		}
		[CompilerGenerated]
		set
		{
			iGjCILXUB2s = value;
		}
	}

	public List<CircularColumnBarTagHitInfo> TagHandles
	{
		[CompilerGenerated]
		get
		{
			return zKMCICsawZm;
		}
		[CompilerGenerated]
		set
		{
			zKMCICsawZm = value;
		}
	}

	public List<CircularColumnBarDotHitInfo> BarDotHandles
	{
		[CompilerGenerated]
		get
		{
			return U5iCIiCBv9R;
		}
		[CompilerGenerated]
		set
		{
			U5iCIiCBv9R = value;
		}
	}

	public List<CircularColumnBarHitInfo> RebarHits
	{
		[CompilerGenerated]
		get
		{
			return piZCIedaaTA;
		}
		[CompilerGenerated]
		set
		{
			piZCIedaaTA = value;
		}
	}

	internal static bool NTlsApwAylvf990S9J1V()
	{
		return GXW7X7wAIspkINH3NKeg == null;
	}
}
