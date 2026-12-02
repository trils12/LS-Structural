using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine;

public sealed class StrainEquilibriumResult
{
	[CompilerGenerated]
	private bool SC2NlGahD5f;

	[CompilerGenerated]
	private int tMgNlhI2iWH;

	[CompilerGenerated]
	private double xflNlwpBGGT = double.PositiveInfinity;

	[CompilerGenerated]
	private double fwZNlQV3eGa;

	[CompilerGenerated]
	private double FmYNl6ScxCf;

	[CompilerGenerated]
	private double LgENlrvgcTB;

	[CompilerGenerated]
	private double e1jNlX2arKq;

	[CompilerGenerated]
	private double sloNl0NM3Au;

	[CompilerGenerated]
	private double zqnNl2JSZjD;

	[CompilerGenerated]
	private double E15NlflHHDY;

	[CompilerGenerated]
	private string kMYNlI0WlOF = "Chưa giải cân bằng biến dạng.";

	[CompilerGenerated]
	private double[] X53Nlyf2pqJ;

	[CompilerGenerated]
	private double[] odXNlSpK4TR;

	[CompilerGenerated]
	private double[] N1hNlWr7JGR;

	[CompilerGenerated]
	private double[] nmoNl8Bpfdu;

	[CompilerGenerated]
	private double[] oSaNl5HZWSO;

	private static object gYjliK6gvKdA0WODwFmi;

	public bool Converged
	{
		[CompilerGenerated]
		get
		{
			return SC2NlGahD5f;
		}
		[CompilerGenerated]
		set
		{
			SC2NlGahD5f = value;
		}
	}

	public int Iterations
	{
		[CompilerGenerated]
		get
		{
			return tMgNlhI2iWH;
		}
		[CompilerGenerated]
		set
		{
			tMgNlhI2iWH = value;
		}
	}

	public double Residual
	{
		[CompilerGenerated]
		get
		{
			return xflNlwpBGGT;
		}
		[CompilerGenerated]
		set
		{
			xflNlwpBGGT = value;
		}
	}

	public double Epsilon0
	{
		[CompilerGenerated]
		get
		{
			return fwZNlQV3eGa;
		}
		[CompilerGenerated]
		set
		{
			fwZNlQV3eGa = value;
		}
	}

	public double KappaX
	{
		[CompilerGenerated]
		get
		{
			return FmYNl6ScxCf;
		}
		[CompilerGenerated]
		set
		{
			FmYNl6ScxCf = value;
		}
	}

	public double KappaY
	{
		[CompilerGenerated]
		get
		{
			return LgENlrvgcTB;
		}
		[CompilerGenerated]
		set
		{
			LgENlrvgcTB = value;
		}
	}

	public double ConcreteMax
	{
		[CompilerGenerated]
		get
		{
			return e1jNlX2arKq;
		}
		[CompilerGenerated]
		set
		{
			e1jNlX2arKq = value;
		}
	}

	public double ConcreteLimit
	{
		[CompilerGenerated]
		get
		{
			return sloNl0NM3Au;
		}
		[CompilerGenerated]
		set
		{
			sloNl0NM3Au = value;
		}
	}

	public double SteelMax
	{
		[CompilerGenerated]
		get
		{
			return zqnNl2JSZjD;
		}
		[CompilerGenerated]
		set
		{
			zqnNl2JSZjD = value;
		}
	}

	public double SteelLimit
	{
		[CompilerGenerated]
		get
		{
			return E15NlflHHDY;
		}
		[CompilerGenerated]
		set
		{
			E15NlflHHDY = value;
		}
	}

	public double ConcreteUR
	{
		get
		{
			if (!Converged)
			{
				return double.PositiveInfinity;
			}
			return ConcreteMax / ConcreteLimit;
		}
	}

	public double SteelUR
	{
		get
		{
			if (Converged)
			{
				return SteelMax / SteelLimit;
			}
			return double.PositiveInfinity;
		}
	}

	public bool Passed
	{
		get
		{
			if (!Converged || ConcreteUR > 1.000001)
			{
				return false;
			}
			return SteelUR <= 1.000001;
		}
	}

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return kMYNlI0WlOF;
		}
		[CompilerGenerated]
		set
		{
			kMYNlI0WlOF = value;
		}
	}

	public double[] InternalForces
	{
		[CompilerGenerated]
		get
		{
			return X53Nlyf2pqJ;
		}
		[CompilerGenerated]
		set
		{
			X53Nlyf2pqJ = value;
		}
	}

	public double[] ConcreteStrains
	{
		[CompilerGenerated]
		get
		{
			return odXNlSpK4TR;
		}
		[CompilerGenerated]
		set
		{
			odXNlSpK4TR = value;
		}
	}

	public double[] ConcreteStresses
	{
		[CompilerGenerated]
		get
		{
			return N1hNlWr7JGR;
		}
		[CompilerGenerated]
		set
		{
			N1hNlWr7JGR = value;
		}
	}

	public double[] SteelStrains
	{
		[CompilerGenerated]
		get
		{
			return nmoNl8Bpfdu;
		}
		[CompilerGenerated]
		set
		{
			nmoNl8Bpfdu = value;
		}
	}

	public double[] SteelStresses
	{
		[CompilerGenerated]
		get
		{
			return oSaNl5HZWSO;
		}
		[CompilerGenerated]
		set
		{
			oSaNl5HZWSO = value;
		}
	}

	internal static bool VbMVMr6gBCyUdkFAtKDv()
	{
		return gYjliK6gvKdA0WODwFmi == null;
	}
}
