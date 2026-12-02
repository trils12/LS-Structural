using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine;

public sealed class WallShearCheckResult
{
	[CompilerGenerated]
	private double epiNM0D4rRg;

	[CompilerGenerated]
	private double RpWNM2N0cm9;

	[CompilerGenerated]
	private double DyCNMfYdc9i;

	[CompilerGenerated]
	private double TLfNMIpE1rp;

	[CompilerGenerated]
	private double sjVNMyDlLEV;

	[CompilerGenerated]
	private double qhtNMSTVcsO;

	[CompilerGenerated]
	private bool srCNMWbeNOJ;

	[CompilerGenerated]
	private string sCWNM8kyQDe = "";

	[CompilerGenerated]
	private double gKGNM5dKSKc;

	[CompilerGenerated]
	private double H12NMu7c5Kx;

	[CompilerGenerated]
	private double PnlNM1Ou6LH;

	[CompilerGenerated]
	private double wuwNM77sTgt;

	[CompilerGenerated]
	private double qFZNMOYk1cn;

	[CompilerGenerated]
	private double T0sNMqCfTwB;

	[CompilerGenerated]
	private double nh4NMgFlKD2;

	[CompilerGenerated]
	private double qwbNMa6cg7C;

	[CompilerGenerated]
	private bool xiPNMKJVW7F;

	[CompilerGenerated]
	private string hA2NMExq7sY = "";

	[CompilerGenerated]
	private bool Q49NM4ALdP3;

	[CompilerGenerated]
	private bool m1gNMoML03P;

	[CompilerGenerated]
	private bool Np9NMk28eIB;

	[CompilerGenerated]
	private bool tcrNMAnaoGL;

	internal static object gCkmUg6gOeqwY5XJrdYs;

	public double QEd
	{
		[CompilerGenerated]
		get
		{
			return epiNM0D4rRg;
		}
		[CompilerGenerated]
		set
		{
			epiNM0D4rRg = value;
		}
	}

	public double QConcreteBand
	{
		[CompilerGenerated]
		get
		{
			return RpWNM2N0cm9;
		}
		[CompilerGenerated]
		set
		{
			RpWNM2N0cm9 = value;
		}
	}

	public double QConcreteInclined
	{
		[CompilerGenerated]
		get
		{
			return DyCNMfYdc9i;
		}
		[CompilerGenerated]
		set
		{
			DyCNMfYdc9i = value;
		}
	}

	public double QSteel
	{
		[CompilerGenerated]
		get
		{
			return TLfNMIpE1rp;
		}
		[CompilerGenerated]
		set
		{
			TLfNMIpE1rp = value;
		}
	}

	public double QCapacity
	{
		[CompilerGenerated]
		get
		{
			return sjVNMyDlLEV;
		}
		[CompilerGenerated]
		set
		{
			sjVNMyDlLEV = value;
		}
	}

	public double DCR
	{
		[CompilerGenerated]
		get
		{
			return qhtNMSTVcsO;
		}
		[CompilerGenerated]
		set
		{
			qhtNMSTVcsO = value;
		}
	}

	public bool Review
	{
		[CompilerGenerated]
		get
		{
			return srCNMWbeNOJ;
		}
		[CompilerGenerated]
		set
		{
			srCNMWbeNOJ = value;
		}
	}

	public string ReviewNote
	{
		[CompilerGenerated]
		get
		{
			return sCWNM8kyQDe;
		}
		[CompilerGenerated]
		set
		{
			sCWNM8kyQDe = value;
		}
	}

	public double EffectiveDepth
	{
		[CompilerGenerated]
		get
		{
			return gKGNM5dKSKc;
		}
		[CompilerGenerated]
		set
		{
			gKGNM5dKSKc = value;
		}
	}

	public double C
	{
		[CompilerGenerated]
		get
		{
			return H12NMu7c5Kx;
		}
		[CompilerGenerated]
		set
		{
			H12NMu7c5Kx = value;
		}
	}

	public double PhiN
	{
		[CompilerGenerated]
		get
		{
			return PnlNM1Ou6LH;
		}
		[CompilerGenerated]
		set
		{
			PnlNM1Ou6LH = value;
		}
	}

	public double SigmaM
	{
		[CompilerGenerated]
		get
		{
			return wuwNM77sTgt;
		}
		[CompilerGenerated]
		set
		{
			wuwNM77sTgt = value;
		}
	}

	public double SigmaT
	{
		[CompilerGenerated]
		get
		{
			return qFZNMOYk1cn;
		}
		[CompilerGenerated]
		set
		{
			qFZNMOYk1cn = value;
		}
	}

	public double AswPerS
	{
		[CompilerGenerated]
		get
		{
			return T0sNMqCfTwB;
		}
		[CompilerGenerated]
		set
		{
			T0sNMqCfTwB = value;
		}
	}

	public double RequiredAswPerS
	{
		[CompilerGenerated]
		get
		{
			return nh4NMgFlKD2;
		}
		[CompilerGenerated]
		set
		{
			nh4NMgFlKD2 = value;
		}
	}

	public double QCapacityWithoutSteel
	{
		[CompilerGenerated]
		get
		{
			return qwbNMa6cg7C;
		}
		[CompilerGenerated]
		set
		{
			qwbNMa6cg7C = value;
		}
	}

	public bool ConcreteAloneSufficient
	{
		[CompilerGenerated]
		get
		{
			return xiPNMKJVW7F;
		}
		[CompilerGenerated]
		set
		{
			xiPNMKJVW7F = value;
		}
	}

	public string MinimumSteelNote
	{
		[CompilerGenerated]
		get
		{
			return hA2NMExq7sY;
		}
		[CompilerGenerated]
		set
		{
			hA2NMExq7sY = value;
		}
	}

	public bool CapacityPassed => DCR <= 1.000000001;

	public bool MinimumSteelPassed => AswPerS + 1E-09 >= RequiredAswPerS;

	public bool DiameterPassed
	{
		[CompilerGenerated]
		get
		{
			return Q49NM4ALdP3;
		}
		[CompilerGenerated]
		set
		{
			Q49NM4ALdP3 = value;
		}
	}

	public bool SpacingPassed
	{
		[CompilerGenerated]
		get
		{
			return m1gNMoML03P;
		}
		[CompilerGenerated]
		set
		{
			m1gNMoML03P = value;
		}
	}

	public bool SpacingMinPassed
	{
		[CompilerGenerated]
		get
		{
			return Np9NMk28eIB;
		}
		[CompilerGenerated]
		set
		{
			Np9NMk28eIB = value;
		}
	}

	public bool ClearPassed
	{
		[CompilerGenerated]
		get
		{
			return tcrNMAnaoGL;
		}
		[CompilerGenerated]
		set
		{
			tcrNMAnaoGL = value;
		}
	}

	public bool DetailingPassed
	{
		get
		{
			if (!DiameterPassed || !SpacingPassed || !SpacingMinPassed)
			{
				return false;
			}
			return ClearPassed;
		}
	}

	public bool Passed
	{
		get
		{
			if (Review || !CapacityPassed || !MinimumSteelPassed)
			{
				return false;
			}
			return DetailingPassed;
		}
	}

	internal static bool rnUkir6gqlNrh5GJ9Ni1()
	{
		return gCkmUg6gOeqwY5XJrdYs == null;
	}
}
