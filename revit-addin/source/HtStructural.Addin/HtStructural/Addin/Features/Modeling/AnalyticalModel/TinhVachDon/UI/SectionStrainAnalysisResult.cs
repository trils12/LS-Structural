using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine.Ktv;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public class SectionStrainAnalysisResult
{
	[CompilerGenerated]
	private double jc6NmWUITah;

	[CompilerGenerated]
	private double naYNm8MKDpe;

	[CompilerGenerated]
	private double gkJNm56osYj;

	[CompilerGenerated]
	private double C9kNmuRJFWw;

	[CompilerGenerated]
	private double ymmNm1Md4Wf;

	[CompilerGenerated]
	private double PeHNm7Aew2f;

	[CompilerGenerated]
	private double UpwNmOCqP7v;

	[CompilerGenerated]
	private double BywNmqr5Ih4;

	[CompilerGenerated]
	private double CsPNmgUId2D = 0.0035;

	[CompilerGenerated]
	private double y68Nmawdlug = 0.025;

	[CompilerGenerated]
	private bool WUCNmKTCL5C = true;

	[CompilerGenerated]
	private bool SLYNmENQWoi = true;

	[CompilerGenerated]
	private int P9nNm45jeoD;

	[CompilerGenerated]
	private string ICdNmojGYnZ = "Hybrid NR-Bisection";

	[CompilerGenerated]
	private double ALuNmkGoY3f;

	[CompilerGenerated]
	private List<(SectionTriangle, double, double)> U34NmAhJ8ZQ = new List<(SectionTriangle, double, double)>();

	[CompilerGenerated]
	private List<(SectionPoint2D, double, double, double, RebarGroupType)> k4SNmFBr1Y5 = new List<(SectionPoint2D, double, double, double, RebarGroupType)>();

	private static object HZIa6d6aoBE4qr1caw8l;

	public double ThetaDeg
	{
		[CompilerGenerated]
		get
		{
			return jc6NmWUITah;
		}
		[CompilerGenerated]
		set
		{
			jc6NmWUITah = value;
		}
	}

	public double DepthC
	{
		[CompilerGenerated]
		get
		{
			return naYNm8MKDpe;
		}
		[CompilerGenerated]
		set
		{
			naYNm8MKDpe = value;
		}
	}

	public double MaxConcreteStrain
	{
		[CompilerGenerated]
		get
		{
			return gkJNm56osYj;
		}
		[CompilerGenerated]
		set
		{
			gkJNm56osYj = value;
		}
	}

	public double MinConcreteStrain
	{
		[CompilerGenerated]
		get
		{
			return C9kNmuRJFWw;
		}
		[CompilerGenerated]
		set
		{
			C9kNmuRJFWw = value;
		}
	}

	public double MaxConcreteStress
	{
		[CompilerGenerated]
		get
		{
			return ymmNm1Md4Wf;
		}
		[CompilerGenerated]
		set
		{
			ymmNm1Md4Wf = value;
		}
	}

	public double MaxSteelTensionStress
	{
		[CompilerGenerated]
		get
		{
			return PeHNm7Aew2f;
		}
		[CompilerGenerated]
		set
		{
			PeHNm7Aew2f = value;
		}
	}

	public double MaxSteelCompressionStress
	{
		[CompilerGenerated]
		get
		{
			return UpwNmOCqP7v;
		}
		[CompilerGenerated]
		set
		{
			UpwNmOCqP7v = value;
		}
	}

	public double MaxSteelStrain
	{
		[CompilerGenerated]
		get
		{
			return BywNmqr5Ih4;
		}
		[CompilerGenerated]
		set
		{
			BywNmqr5Ih4 = value;
		}
	}

	public double EpsBu
	{
		[CompilerGenerated]
		get
		{
			return CsPNmgUId2D;
		}
		[CompilerGenerated]
		set
		{
			CsPNmgUId2D = value;
		}
	}

	public double EpsSu
	{
		[CompilerGenerated]
		get
		{
			return y68Nmawdlug;
		}
		[CompilerGenerated]
		set
		{
			y68Nmawdlug = value;
		}
	}

	public bool IsStrainPassed
	{
		[CompilerGenerated]
		get
		{
			return WUCNmKTCL5C;
		}
		[CompilerGenerated]
		set
		{
			WUCNmKTCL5C = value;
		}
	}

	public bool IsEquilibriumConverged
	{
		[CompilerGenerated]
		get
		{
			return SLYNmENQWoi;
		}
		[CompilerGenerated]
		set
		{
			SLYNmENQWoi = value;
		}
	}

	public int EquilibriumIterations
	{
		[CompilerGenerated]
		get
		{
			return P9nNm45jeoD;
		}
		[CompilerGenerated]
		set
		{
			P9nNm45jeoD = value;
		}
	}

	public string ConvergenceMethod
	{
		[CompilerGenerated]
		get
		{
			return ICdNmojGYnZ;
		}
		[CompilerGenerated]
		set
		{
			ICdNmojGYnZ = value;
		}
	}

	public double EquilibriumForceResidual
	{
		[CompilerGenerated]
		get
		{
			return ALuNmkGoY3f;
		}
		[CompilerGenerated]
		set
		{
			ALuNmkGoY3f = value;
		}
	}

	public List<(SectionTriangle Triangle, double Strain, double Stress)> ConcreteCells
	{
		[CompilerGenerated]
		get
		{
			return U34NmAhJ8ZQ;
		}
		[CompilerGenerated]
		set
		{
			U34NmAhJ8ZQ = value;
		}
	}

	public List<(SectionPoint2D Coord, double Dia, double Strain, double Stress, RebarGroupType Group)> SteelPoints
	{
		[CompilerGenerated]
		get
		{
			return k4SNmFBr1Y5;
		}
		[CompilerGenerated]
		set
		{
			k4SNmFBr1Y5 = value;
		}
	}

	internal static bool GhKZYg6ak1CFuS7vA4yS()
	{
		return HZIa6d6aoBE4qr1caw8l == null;
	}
}
