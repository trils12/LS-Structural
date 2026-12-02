using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.RevitToCadBridge.Models;

public sealed class BridgeExportOptions
{
	[CompilerGenerated]
	private BridgeScopeMode mPjerycRsa3 = BridgeScopeMode.EntireModel;

	[CompilerGenerated]
	private List<long> RLIerS9bYFM = new List<long>();

	[CompilerGenerated]
	private List<long> gLmerWiMCm4 = new List<long>();

	[CompilerGenerated]
	private BridgeRebarSourceMode h3Per8wT4NC = BridgeRebarSourceMode.PreferRevit3DRebar;

	[CompilerGenerated]
	private bool AmRer5NVStu = true;

	[CompilerGenerated]
	private bool WdCeru90UxN = true;

	[CompilerGenerated]
	private bool PyTer1NYo5w = true;

	[CompilerGenerated]
	private bool i48er7v5mD7 = true;

	[CompilerGenerated]
	private bool Y6xerOXQ3RY = true;

	[CompilerGenerated]
	private bool wQderqU5Xa2 = true;

	[CompilerGenerated]
	private bool o5gergE1ffF = true;

	[CompilerGenerated]
	private bool jKlera3boJg = true;

	[CompilerGenerated]
	private BridgeSheetPaper uvQerKExqsB = BridgeSheetPaper.A3;

	[CompilerGenerated]
	private double enperEgr7lf = 100.0;

	[CompilerGenerated]
	private double GNder411V6L = 50.0;

	[CompilerGenerated]
	private double UQleroy9cRn = 25.0;

	[CompilerGenerated]
	private string fOuerkxak5m = "B25";

	[CompilerGenerated]
	private string ngIerASKedt = "CB400-V";

	[CompilerGenerated]
	private string DUterFKp0gR = "CB300-V";

	[CompilerGenerated]
	private string LgderYrBgB8 = "";

	[CompilerGenerated]
	private double ClRerdqvApE;

	[CompilerGenerated]
	private double qiWerpLeRE9;

	internal static object kGQwwHQN9KbqBgiyuHDN;

	public BridgeScopeMode Scope
	{
		[CompilerGenerated]
		get
		{
			return mPjerycRsa3;
		}
		[CompilerGenerated]
		set
		{
			mPjerycRsa3 = value;
		}
	}

	public List<long> SelectedLevelIds
	{
		[CompilerGenerated]
		get
		{
			return RLIerS9bYFM;
		}
		[CompilerGenerated]
		set
		{
			RLIerS9bYFM = value;
		}
	}

	public List<long> PreselectedElementIds
	{
		[CompilerGenerated]
		get
		{
			return gLmerWiMCm4;
		}
		[CompilerGenerated]
		set
		{
			gLmerWiMCm4 = value;
		}
	}

	public BridgeRebarSourceMode RebarMode
	{
		[CompilerGenerated]
		get
		{
			return h3Per8wT4NC;
		}
		[CompilerGenerated]
		set
		{
			h3Per8wT4NC = value;
		}
	}

	public bool IncludeStructuralPlans
	{
		[CompilerGenerated]
		get
		{
			return AmRer5NVStu;
		}
		[CompilerGenerated]
		set
		{
			AmRer5NVStu = value;
		}
	}

	public bool IncludeFoundationPlan
	{
		[CompilerGenerated]
		get
		{
			return WdCeru90UxN;
		}
		[CompilerGenerated]
		set
		{
			WdCeru90UxN = value;
		}
	}

	public bool IncludeBeamDetails
	{
		[CompilerGenerated]
		get
		{
			return PyTer1NYo5w;
		}
		[CompilerGenerated]
		set
		{
			PyTer1NYo5w = value;
		}
	}

	public bool IncludeColumnDetails
	{
		[CompilerGenerated]
		get
		{
			return i48er7v5mD7;
		}
		[CompilerGenerated]
		set
		{
			i48er7v5mD7 = value;
		}
	}

	public bool IncludeFoundationDetails
	{
		[CompilerGenerated]
		get
		{
			return Y6xerOXQ3RY;
		}
		[CompilerGenerated]
		set
		{
			Y6xerOXQ3RY = value;
		}
	}

	public bool IncludeCombinedSchedule
	{
		[CompilerGenerated]
		get
		{
			return wQderqU5Xa2;
		}
		[CompilerGenerated]
		set
		{
			wQderqU5Xa2 = value;
		}
	}

	public bool IncludeBim3DFrame
	{
		[CompilerGenerated]
		get
		{
			return o5gergE1ffF;
		}
		[CompilerGenerated]
		set
		{
			o5gergE1ffF = value;
		}
	}

	public bool IncludeBim3DGridsAndTags
	{
		[CompilerGenerated]
		get
		{
			return jKlera3boJg;
		}
		[CompilerGenerated]
		set
		{
			jKlera3boJg = value;
		}
	}

	public BridgeSheetPaper SheetPaper
	{
		[CompilerGenerated]
		get
		{
			return uvQerKExqsB;
		}
		[CompilerGenerated]
		set
		{
			uvQerKExqsB = value;
		}
	}

	public double PlanScale
	{
		[CompilerGenerated]
		get
		{
			return enperEgr7lf;
		}
		[CompilerGenerated]
		set
		{
			enperEgr7lf = value;
		}
	}

	public double ElevationScale
	{
		[CompilerGenerated]
		get
		{
			return GNder411V6L;
		}
		[CompilerGenerated]
		set
		{
			GNder411V6L = value;
		}
	}

	public double SectionScale
	{
		[CompilerGenerated]
		get
		{
			return UQleroy9cRn;
		}
		[CompilerGenerated]
		set
		{
			UQleroy9cRn = value;
		}
	}

	public string ConcreteGrade
	{
		[CompilerGenerated]
		get
		{
			return fOuerkxak5m;
		}
		[CompilerGenerated]
		set
		{
			fOuerkxak5m = value;
		}
	}

	public string MainSteelGrade
	{
		[CompilerGenerated]
		get
		{
			return ngIerASKedt;
		}
		[CompilerGenerated]
		set
		{
			ngIerASKedt = value;
		}
	}

	public string StirrupSteelGrade
	{
		[CompilerGenerated]
		get
		{
			return DUterFKp0gR;
		}
		[CompilerGenerated]
		set
		{
			DUterFKp0gR = value;
		}
	}

	public string ProjectName
	{
		[CompilerGenerated]
		get
		{
			return LgderYrBgB8;
		}
		[CompilerGenerated]
		set
		{
			LgderYrBgB8 = value;
		}
	}

	public double OriginXMm
	{
		[CompilerGenerated]
		get
		{
			return ClRerdqvApE;
		}
		[CompilerGenerated]
		set
		{
			ClRerdqvApE = value;
		}
	}

	public double OriginYMm
	{
		[CompilerGenerated]
		get
		{
			return qiWerpLeRE9;
		}
		[CompilerGenerated]
		set
		{
			qiWerpLeRE9 = value;
		}
	}

	internal static bool GNEWOHQNxB8l9BqUZr7r()
	{
		return kGQwwHQN9KbqBgiyuHDN == null;
	}
}
