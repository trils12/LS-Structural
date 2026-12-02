using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine;

public class BoundaryConfinementResult
{
	[CompilerGenerated]
	private bool sqbNesdarEC;

	[CompilerGenerated]
	private double ciYNeHSaGML;

	[CompilerGenerated]
	private double rHTNeUsaFVn;

	[CompilerGenerated]
	private double SjoNeLyDgtC;

	[CompilerGenerated]
	private double fCINeCnMyCx;

	[CompilerGenerated]
	private double sKfNeiW3GeC;

	[CompilerGenerated]
	private double Bg1NeeuNkuc;

	[CompilerGenerated]
	private double mwuNelcHnl7;

	[CompilerGenerated]
	private double imLNeMsLjcX;

	[CompilerGenerated]
	private double p1dNe9pyRSG;

	[CompilerGenerated]
	private double NVNNexat3Ff;

	[CompilerGenerated]
	private double n6JNemsunav;

	[CompilerGenerated]
	private double LoQNejOtFle;

	[CompilerGenerated]
	private double ADgNeNUtx7Q;

	[CompilerGenerated]
	private string M1GNecWKYel = "";

	internal static object u9JsBM6qtHPYD1jnqlAM;

	public bool IsConfinementRequired
	{
		[CompilerGenerated]
		get
		{
			return sqbNesdarEC;
		}
		[CompilerGenerated]
		set
		{
			sqbNesdarEC = value;
		}
	}

	public double NeutralAxisDepthC
	{
		[CompilerGenerated]
		get
		{
			return ciYNeHSaGML;
		}
		[CompilerGenerated]
		set
		{
			ciYNeHSaGML = value;
		}
	}

	public double CriticalC
	{
		[CompilerGenerated]
		get
		{
			return rHTNeUsaFVn;
		}
		[CompilerGenerated]
		set
		{
			rHTNeUsaFVn = value;
		}
	}

	public double MaxConcreteStress
	{
		[CompilerGenerated]
		get
		{
			return SjoNeLyDgtC;
		}
		[CompilerGenerated]
		set
		{
			SjoNeLyDgtC = value;
		}
	}

	public double StressThreshold
	{
		[CompilerGenerated]
		get
		{
			return fCINeCnMyCx;
		}
		[CompilerGenerated]
		set
		{
			fCINeCnMyCx = value;
		}
	}

	public double RequiredBoundaryLength
	{
		[CompilerGenerated]
		get
		{
			return sKfNeiW3GeC;
		}
		[CompilerGenerated]
		set
		{
			sKfNeiW3GeC = value;
		}
	}

	public double ProvidedBoundaryLength
	{
		[CompilerGenerated]
		get
		{
			return Bg1NeeuNkuc;
		}
		[CompilerGenerated]
		set
		{
			Bg1NeeuNkuc = value;
		}
	}

	public bool BoundaryLengthPassed
	{
		get
		{
			if (IsConfinementRequired)
			{
				return ProvidedBoundaryLength + 1E-06 >= RequiredBoundaryLength;
			}
			return true;
		}
	}

	public double MaxStirrupSpacing
	{
		[CompilerGenerated]
		get
		{
			return mwuNelcHnl7;
		}
		[CompilerGenerated]
		set
		{
			mwuNelcHnl7 = value;
		}
	}

	public double ProvidedStirrupSpacing
	{
		[CompilerGenerated]
		get
		{
			return imLNeMsLjcX;
		}
		[CompilerGenerated]
		set
		{
			imLNeMsLjcX = value;
		}
	}

	public bool StirrupSpacingPassed
	{
		get
		{
			if (!IsConfinementRequired)
			{
				return true;
			}
			if (!(ProvidedStirrupSpacing <= 0.0))
			{
				return ProvidedStirrupSpacing <= MaxStirrupSpacing + 1E-06;
			}
			return false;
		}
	}

	public double MinStirrupDia
	{
		[CompilerGenerated]
		get
		{
			return p1dNe9pyRSG;
		}
		[CompilerGenerated]
		set
		{
			p1dNe9pyRSG = value;
		}
	}

	public double ProvidedStirrupDia
	{
		[CompilerGenerated]
		get
		{
			return NVNNexat3Ff;
		}
		[CompilerGenerated]
		set
		{
			NVNNexat3Ff = value;
		}
	}

	public bool StirrupDiaPassed
	{
		get
		{
			if (IsConfinementRequired)
			{
				return ProvidedStirrupDia >= MinStirrupDia - 1E-06;
			}
			return true;
		}
	}

	public double MaxCrosstieSpacing
	{
		[CompilerGenerated]
		get
		{
			return n6JNemsunav;
		}
		[CompilerGenerated]
		set
		{
			n6JNemsunav = value;
		}
	}

	public double MinCrosstieDensity
	{
		[CompilerGenerated]
		get
		{
			return LoQNejOtFle;
		}
		[CompilerGenerated]
		set
		{
			LoQNejOtFle = value;
		}
	}

	public double MinCrosstieDia
	{
		[CompilerGenerated]
		get
		{
			return ADgNeNUtx7Q;
		}
		[CompilerGenerated]
		set
		{
			ADgNeNUtx7Q = value;
		}
	}

	public bool Passed
	{
		get
		{
			if (IsConfinementRequired)
			{
				if (!BoundaryLengthPassed || !StirrupSpacingPassed)
				{
					return false;
				}
				return StirrupDiaPassed;
			}
			return true;
		}
	}

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return M1GNecWKYel;
		}
		[CompilerGenerated]
		set
		{
			M1GNecWKYel = value;
		}
	}

	internal static bool c6UL1Y6qz5ZW3pbt7GRk()
	{
		return u9JsBM6qtHPYD1jnqlAM == null;
	}
}
