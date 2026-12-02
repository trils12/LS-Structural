using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

internal sealed class StairViewCreationOptions
{
	[CompilerGenerated]
	private string WlATssv61cu = string.Empty;

	[CompilerGenerated]
	private ElementId FuJTsHJcyYc = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId MjSTsUpTeQa = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId mcGTsLuaZRq = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId YkyTsClePU8 = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId bJOTsi1O6f1 = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId abbTse3btHn = ElementId.InvalidElementId;

	[CompilerGenerated]
	private int PiPTslQP0PT = 50;

	[CompilerGenerated]
	private int CtFTsMaqNC7 = 25;

	[CompilerGenerated]
	private double ppZTs9YYf0M = 500.0;

	[CompilerGenerated]
	private double b6TTsxb3fg1 = 1500.0;

	[CompilerGenerated]
	private double nqgTsmlFA1G = 250.0;

	[CompilerGenerated]
	private string UmJTsjY7xTD = "MẶT BẰNG THANG {Level}";

	[CompilerGenerated]
	private string UvFTsNevorj = "THANG {Level} _ MC{Index}";

	[CompilerGenerated]
	private bool HCnTscIXyIh = true;

	[CompilerGenerated]
	private bool nCMTsTdMwAV = true;

	internal static object b2KwMyriJKT2cMI5u15S;

	public string DocumentTitle
	{
		[CompilerGenerated]
		get
		{
			return WlATssv61cu;
		}
		[CompilerGenerated]
		set
		{
			WlATssv61cu = value;
		}
	}

	public ElementId FloorPlanTypeId
	{
		[CompilerGenerated]
		get
		{
			return FuJTsHJcyYc;
		}
		[CompilerGenerated]
		set
		{
			FuJTsHJcyYc = value;
		}
	}

	public ElementId SectionTypeId
	{
		[CompilerGenerated]
		get
		{
			return MjSTsUpTeQa;
		}
		[CompilerGenerated]
		set
		{
			MjSTsUpTeQa = value;
		}
	}

	public ElementId PlanTemplateId
	{
		[CompilerGenerated]
		get
		{
			return mcGTsLuaZRq;
		}
		[CompilerGenerated]
		set
		{
			mcGTsLuaZRq = value;
		}
	}

	public ElementId SectionTemplateId
	{
		[CompilerGenerated]
		get
		{
			return YkyTsClePU8;
		}
		[CompilerGenerated]
		set
		{
			YkyTsClePU8 = value;
		}
	}

	public ElementId TextTypeId
	{
		[CompilerGenerated]
		get
		{
			return bJOTsi1O6f1;
		}
		[CompilerGenerated]
		set
		{
			bJOTsi1O6f1 = value;
		}
	}

	public ElementId PathLineStyleId
	{
		[CompilerGenerated]
		get
		{
			return abbTse3btHn;
		}
		[CompilerGenerated]
		set
		{
			abbTse3btHn = value;
		}
	}

	public int PlanScale
	{
		[CompilerGenerated]
		get
		{
			return PiPTslQP0PT;
		}
		[CompilerGenerated]
		set
		{
			PiPTslQP0PT = value;
		}
	}

	public int SectionScale
	{
		[CompilerGenerated]
		get
		{
			return CtFTsMaqNC7;
		}
		[CompilerGenerated]
		set
		{
			CtFTsMaqNC7 = value;
		}
	}

	public double CropMarginMm
	{
		[CompilerGenerated]
		get
		{
			return ppZTs9YYf0M;
		}
		[CompilerGenerated]
		set
		{
			ppZTs9YYf0M = value;
		}
	}

	public double FarClipOffsetMm
	{
		[CompilerGenerated]
		get
		{
			return b6TTsxb3fg1;
		}
		[CompilerGenerated]
		set
		{
			b6TTsxb3fg1 = value;
		}
	}

	public double TextOffsetMm
	{
		[CompilerGenerated]
		get
		{
			return nqgTsmlFA1G;
		}
		[CompilerGenerated]
		set
		{
			nqgTsmlFA1G = value;
		}
	}

	public string PlanNamePattern
	{
		[CompilerGenerated]
		get
		{
			return UmJTsjY7xTD;
		}
		[CompilerGenerated]
		set
		{
			UmJTsjY7xTD = value;
		}
	}

	public string SectionNamePattern
	{
		[CompilerGenerated]
		get
		{
			return UvFTsNevorj;
		}
		[CompilerGenerated]
		set
		{
			UvFTsNevorj = value;
		}
	}

	public bool AddStepNumbers
	{
		[CompilerGenerated]
		get
		{
			return HCnTscIXyIh;
		}
		[CompilerGenerated]
		set
		{
			HCnTscIXyIh = value;
		}
	}

	public bool AddStairPath
	{
		[CompilerGenerated]
		get
		{
			return nCMTsTdMwAV;
		}
		[CompilerGenerated]
		set
		{
			nCMTsTdMwAV = value;
		}
	}

	internal static bool XxCiYtriDByS9bZv95Qt()
	{
		return b2KwMyriJKT2cMI5u15S == null;
	}
}
