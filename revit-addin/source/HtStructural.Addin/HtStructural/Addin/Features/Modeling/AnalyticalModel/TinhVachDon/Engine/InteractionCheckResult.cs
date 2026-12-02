using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine;

public class InteractionCheckResult
{
	[CompilerGenerated]
	private double HqBNLXYdBTa;

	[CompilerGenerated]
	private double opBNL0iwD1W;

	[CompilerGenerated]
	private double[] V8vNL2mdx8B;

	[CompilerGenerated]
	private double[] sr4NLfisfOt;

	[CompilerGenerated]
	private int cCbNLIvxQgn;

	[CompilerGenerated]
	private double GYgNLyVqdXG;

	[CompilerGenerated]
	private double aBvNLSZDGk5;

	[CompilerGenerated]
	private double[] cgrNLWbEFAy;

	[CompilerGenerated]
	private double[] BUWNL8LJp2i;

	[CompilerGenerated]
	private double[] viWNL5PU6i4;

	[CompilerGenerated]
	private string BcONLuqV1fD = "";

	[CompilerGenerated]
	private bool YVQNL1DANjT;

	[CompilerGenerated]
	private StrainEquilibriumResult lU1NL766Lth;

	internal static object z3D1kt6qlgONnMvxhppF;

	public double DCR
	{
		[CompilerGenerated]
		get
		{
			return HqBNLXYdBTa;
		}
		[CompilerGenerated]
		set
		{
			HqBNLXYdBTa = value;
		}
	}

	public double T
	{
		[CompilerGenerated]
		get
		{
			return opBNL0iwD1W;
		}
		[CompilerGenerated]
		set
		{
			opBNL0iwD1W = value;
		}
	}

	public double[] Capacity
	{
		[CompilerGenerated]
		get
		{
			return V8vNL2mdx8B;
		}
		[CompilerGenerated]
		set
		{
			V8vNL2mdx8B = value;
		}
	}

	public double[] Demand
	{
		[CompilerGenerated]
		get
		{
			return sr4NLfisfOt;
		}
		[CompilerGenerated]
		set
		{
			sr4NLfisfOt = value;
		}
	}

	public int NHits
	{
		[CompilerGenerated]
		get
		{
			return cCbNLIvxQgn;
		}
		[CompilerGenerated]
		set
		{
			cCbNLIvxQgn = value;
		}
	}

	public double Beta
	{
		[CompilerGenerated]
		get
		{
			return GYgNLyVqdXG;
		}
		[CompilerGenerated]
		set
		{
			GYgNLyVqdXG = value;
		}
	}

	public double Phi
	{
		[CompilerGenerated]
		get
		{
			return aBvNLSZDGk5;
		}
		[CompilerGenerated]
		set
		{
			aBvNLSZDGk5 = value;
		}
	}

	public double[] VertexBetas
	{
		[CompilerGenerated]
		get
		{
			return cgrNLWbEFAy;
		}
		[CompilerGenerated]
		set
		{
			cgrNLWbEFAy = value;
		}
	}

	public double[] VertexPhis
	{
		[CompilerGenerated]
		get
		{
			return BUWNL8LJp2i;
		}
		[CompilerGenerated]
		set
		{
			BUWNL8LJp2i = value;
		}
	}

	public double[] BarycentricWeights
	{
		[CompilerGenerated]
		get
		{
			return viWNL5PU6i4;
		}
		[CompilerGenerated]
		set
		{
			viWNL5PU6i4 = value;
		}
	}

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return BcONLuqV1fD;
		}
		[CompilerGenerated]
		set
		{
			BcONLuqV1fD = value;
		}
	}

	public bool FixedAxialForce
	{
		[CompilerGenerated]
		get
		{
			return YVQNL1DANjT;
		}
		[CompilerGenerated]
		set
		{
			YVQNL1DANjT = value;
		}
	}

	public StrainEquilibriumResult Strain
	{
		[CompilerGenerated]
		get
		{
			return lU1NL766Lth;
		}
		[CompilerGenerated]
		set
		{
			lU1NL766Lth = value;
		}
	}

	public bool Reviewed
	{
		get
		{
			if (!FixedAxialForce)
			{
				return true;
			}
			if (Strain == null)
			{
				return false;
			}
			return Strain.Converged;
		}
	}

	public bool SectionPassed
	{
		get
		{
			if (!Passed)
			{
				return false;
			}
			if (FixedAxialForce)
			{
				if (Strain == null)
				{
					return false;
				}
				return Strain.Passed;
			}
			if (Strain != null)
			{
				return Strain.Passed;
			}
			return true;
		}
	}

	public bool Passed => DCR <= 1.0;

	internal static bool MN6W4C6qMYcZinerrH37()
	{
		return z3D1kt6qlgONnMvxhppF == null;
	}
}
