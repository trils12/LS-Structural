using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Utility;

namespace HtStructural.Addin.Features.Rebar.Utility.VaryingRebarSet;

internal sealed class VaryingRebarSetRequest
{
	[CompilerGenerated]
	private Floor wXEesBf95sJ;

	[CompilerGenerated]
	private RebarBarType inUesGGlf1c;

	[CompilerGenerated]
	private XYZ Tuuesh0iDgZ;

	[CompilerGenerated]
	private double MeyeswiOisZ;

	[CompilerGenerated]
	private double goQesQrOBIc;

	[CompilerGenerated]
	private double toKes6cIWR5;

	[CompilerGenerated]
	private double p1uesrLKPKl;

	[CompilerGenerated]
	private double? qx1esXfFVog;

	[CompilerGenerated]
	private double? DMAes06AMYs;

	[CompilerGenerated]
	private double Ekhes2ribyo;

	[CompilerGenerated]
	private XYZ OwyesfDRuSa;

	[CompilerGenerated]
	private XYZ EKZesIyd9Ac;

	[CompilerGenerated]
	private XYZ GtIesyt4MvT;

	[CompilerGenerated]
	private double CLuesSMu3QQ;

	[CompilerGenerated]
	private double DioesWvx2E2;

	[CompilerGenerated]
	private RebarHookType a67es8dfnGO;

	[CompilerGenerated]
	private RebarHookType bRKes5f0Rjj;

	[CompilerGenerated]
	private HTRebarHookOrientation jisesuxTq6a = HTRebarHookOrientation.Right;

	[CompilerGenerated]
	private HTRebarHookOrientation wXaes1uidpk = HTRebarHookOrientation.Right;

	[CompilerGenerated]
	private double bbkes7bZinm;

	[CompilerGenerated]
	private bool Gh7esOvIIpg;

	[CompilerGenerated]
	private bool Axtesqam1LP = true;

	internal static object lpfvH1QlsXgyi6K0N7eS;

	public Floor Floor
	{
		[CompilerGenerated]
		get
		{
			return wXEesBf95sJ;
		}
		[CompilerGenerated]
		set
		{
			wXEesBf95sJ = value;
		}
	}

	public RebarBarType BarType
	{
		[CompilerGenerated]
		get
		{
			return inUesGGlf1c;
		}
		[CompilerGenerated]
		set
		{
			inUesGGlf1c = value;
		}
	}

	public XYZ BarDirection
	{
		[CompilerGenerated]
		get
		{
			return Tuuesh0iDgZ;
		}
		[CompilerGenerated]
		set
		{
			Tuuesh0iDgZ = value;
		}
	}

	public double Spacing
	{
		[CompilerGenerated]
		get
		{
			return MeyeswiOisZ;
		}
		[CompilerGenerated]
		set
		{
			MeyeswiOisZ = value;
		}
	}

	public double TopCover
	{
		[CompilerGenerated]
		get
		{
			return goQesQrOBIc;
		}
		[CompilerGenerated]
		set
		{
			goQesQrOBIc = value;
		}
	}

	public double BottomCover
	{
		[CompilerGenerated]
		get
		{
			return toKes6cIWR5;
		}
		[CompilerGenerated]
		set
		{
			toKes6cIWR5 = value;
		}
	}

	public double SideCover
	{
		[CompilerGenerated]
		get
		{
			return p1uesrLKPKl;
		}
		[CompilerGenerated]
		set
		{
			p1uesrLKPKl = value;
		}
	}

	public double? StartSideCover
	{
		[CompilerGenerated]
		get
		{
			return qx1esXfFVog;
		}
		[CompilerGenerated]
		set
		{
			qx1esXfFVog = value;
		}
	}

	public double? EndSideCover
	{
		[CompilerGenerated]
		get
		{
			return DMAes06AMYs;
		}
		[CompilerGenerated]
		set
		{
			DMAes06AMYs = value;
		}
	}

	public double DistributionEdgeOffset
	{
		[CompilerGenerated]
		get
		{
			return Ekhes2ribyo;
		}
		[CompilerGenerated]
		set
		{
			Ekhes2ribyo = value;
		}
	}

	public XYZ DistributionStartPoint
	{
		[CompilerGenerated]
		get
		{
			return OwyesfDRuSa;
		}
		[CompilerGenerated]
		set
		{
			OwyesfDRuSa = value;
		}
	}

	public XYZ DistributionEndPoint
	{
		[CompilerGenerated]
		get
		{
			return EKZesIyd9Ac;
		}
		[CompilerGenerated]
		set
		{
			EKZesIyd9Ac = value;
		}
	}

	public XYZ HookDirection
	{
		[CompilerGenerated]
		get
		{
			return GtIesyt4MvT;
		}
		[CompilerGenerated]
		set
		{
			GtIesyt4MvT = value;
		}
	}

	public double StartHookLength
	{
		[CompilerGenerated]
		get
		{
			return CLuesSMu3QQ;
		}
		[CompilerGenerated]
		set
		{
			CLuesSMu3QQ = value;
		}
	}

	public double EndHookLength
	{
		[CompilerGenerated]
		get
		{
			return DioesWvx2E2;
		}
		[CompilerGenerated]
		set
		{
			DioesWvx2E2 = value;
		}
	}

	public RebarHookType StartHookType
	{
		[CompilerGenerated]
		get
		{
			return a67es8dfnGO;
		}
		[CompilerGenerated]
		set
		{
			a67es8dfnGO = value;
		}
	}

	public RebarHookType EndHookType
	{
		[CompilerGenerated]
		get
		{
			return bRKes5f0Rjj;
		}
		[CompilerGenerated]
		set
		{
			bRKes5f0Rjj = value;
		}
	}

	public HTRebarHookOrientation StartHookOrientation
	{
		[CompilerGenerated]
		get
		{
			return jisesuxTq6a;
		}
		[CompilerGenerated]
		set
		{
			jisesuxTq6a = value;
		}
	}

	public HTRebarHookOrientation EndHookOrientation
	{
		[CompilerGenerated]
		get
		{
			return wXaes1uidpk;
		}
		[CompilerGenerated]
		set
		{
			wXaes1uidpk = value;
		}
	}

	public double LayerOffset
	{
		[CompilerGenerated]
		get
		{
			return bbkes7bZinm;
		}
		[CompilerGenerated]
		set
		{
			bbkes7bZinm = value;
		}
	}

	public bool PlaceAtBottom
	{
		[CompilerGenerated]
		get
		{
			return Gh7esOvIIpg;
		}
		[CompilerGenerated]
		set
		{
			Gh7esOvIIpg = value;
		}
	}

	public bool RequireVariableLength
	{
		[CompilerGenerated]
		get
		{
			return Axtesqam1LP;
		}
		[CompilerGenerated]
		set
		{
			Axtesqam1LP = value;
		}
	}

	internal static bool jWGgroQlH0ijFjy4XUpq()
	{
		return lpfvH1QlsXgyi6K0N7eS == null;
	}
}
