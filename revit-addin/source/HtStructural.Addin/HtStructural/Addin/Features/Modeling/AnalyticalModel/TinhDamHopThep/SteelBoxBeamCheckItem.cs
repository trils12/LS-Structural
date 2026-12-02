using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamHopThep;

public class SteelBoxBeamCheckItem
{
	[CompilerGenerated]
	private string r8axgYpjIeu = string.Empty;

	[CompilerGenerated]
	private string PrhxgdUlc28 = string.Empty;

	[CompilerGenerated]
	private string uYFxgpyV1Zd = string.Empty;

	[CompilerGenerated]
	private string T92xgtHbm3L = string.Empty;

	[CompilerGenerated]
	private string myCxgzthSeh = string.Empty;

	[CompilerGenerated]
	private string OXJxaVD3Fxi = string.Empty;

	[CompilerGenerated]
	private string VQ1xanOP6vb = string.Empty;

	[CompilerGenerated]
	private string GNIxasmc6gg = string.Empty;

	[CompilerGenerated]
	private string TXbxaHsoofe = "MPa";

	[CompilerGenerated]
	private string CwExaUmqbU1 = string.Empty;

	[CompilerGenerated]
	private double? zi6xaL4Gc2w;

	[CompilerGenerated]
	private SteelBoxCheckState H0ZxaCjLy1N;

	[CompilerGenerated]
	private string Y2axaitRxY1 = string.Empty;

	[CompilerGenerated]
	private string V95xaeC5prd = string.Empty;

	private static object LCZr9C6Tf2DULHDQfT5D;

	public string Index
	{
		[CompilerGenerated]
		get
		{
			return r8axgYpjIeu;
		}
		[CompilerGenerated]
		set
		{
			r8axgYpjIeu = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return PrhxgdUlc28;
		}
		[CompilerGenerated]
		set
		{
			PrhxgdUlc28 = value;
		}
	}

	public string Symbol
	{
		[CompilerGenerated]
		get
		{
			return uYFxgpyV1Zd;
		}
		[CompilerGenerated]
		set
		{
			uYFxgpyV1Zd = value;
		}
	}

	public string Formula
	{
		[CompilerGenerated]
		get
		{
			return T92xgtHbm3L;
		}
		[CompilerGenerated]
		set
		{
			T92xgtHbm3L = value;
		}
	}

	public string Substitution
	{
		[CompilerGenerated]
		get
		{
			return myCxgzthSeh;
		}
		[CompilerGenerated]
		set
		{
			myCxgzthSeh = value;
		}
	}

	public string Demand
	{
		[CompilerGenerated]
		get
		{
			return OXJxaVD3Fxi;
		}
		[CompilerGenerated]
		set
		{
			OXJxaVD3Fxi = value;
		}
	}

	public string Capacity
	{
		[CompilerGenerated]
		get
		{
			return VQ1xanOP6vb;
		}
		[CompilerGenerated]
		set
		{
			VQ1xanOP6vb = value;
		}
	}

	public string CompareText
	{
		[CompilerGenerated]
		get
		{
			return GNIxasmc6gg;
		}
		[CompilerGenerated]
		set
		{
			GNIxasmc6gg = value;
		}
	}

	public string Unit
	{
		[CompilerGenerated]
		get
		{
			return TXbxaHsoofe;
		}
		[CompilerGenerated]
		set
		{
			TXbxaHsoofe = value;
		}
	}

	public string Clause
	{
		[CompilerGenerated]
		get
		{
			return CwExaUmqbU1;
		}
		[CompilerGenerated]
		set
		{
			CwExaUmqbU1 = value;
		}
	}

	public string StandardClause
	{
		get
		{
			return Clause;
		}
		set
		{
			Clause = value;
		}
	}

	public double? Ratio
	{
		[CompilerGenerated]
		get
		{
			return zi6xaL4Gc2w;
		}
		[CompilerGenerated]
		set
		{
			zi6xaL4Gc2w = value;
		}
	}

	public SteelBoxCheckState State
	{
		[CompilerGenerated]
		get
		{
			return H0ZxaCjLy1N;
		}
		[CompilerGenerated]
		set
		{
			H0ZxaCjLy1N = value;
		}
	}

	public string Description
	{
		[CompilerGenerated]
		get
		{
			return Y2axaitRxY1;
		}
		[CompilerGenerated]
		set
		{
			Y2axaitRxY1 = value;
		}
	}

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return V95xaeC5prd;
		}
		[CompilerGenerated]
		set
		{
			V95xaeC5prd = value;
		}
	}

	public string RatioPercentText
	{
		get
		{
			if (!Ratio.HasValue)
			{
				return "—";
			}
			return $"{Ratio.Value * 100.0:F1}%";
		}
	}

	public string StatusText
	{
		get
		{
			if (State != SteelBoxCheckState.Pass)
			{
				if (State == SteelBoxCheckState.Fail)
				{
					return "KHÔNG ĐẠT";
				}
				if (State == SteelBoxCheckState.Warning)
				{
					return "CẦN XEM XÉT";
				}
				if (State != SteelBoxCheckState.NotRequired)
				{
					return "CHƯA KIỂM TRA";
				}
				return "MIỄN KIỂM TRA";
			}
			return "ĐẠT";
		}
	}

	public string StateText => StatusText;

	internal static bool ea7D4f6TIVc1e4DZAZeu()
	{
		return LCZr9C6Tf2DULHDQfT5D == null;
	}
}
