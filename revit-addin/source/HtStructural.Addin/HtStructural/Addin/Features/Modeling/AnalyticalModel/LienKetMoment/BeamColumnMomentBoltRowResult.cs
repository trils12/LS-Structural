using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetMoment;

public sealed class BeamColumnMomentBoltRowResult
{
	[CompilerGenerated]
	private string yhFxwh27u1Q;

	[CompilerGenerated]
	private double n5CxwwUXpL1;

	[CompilerGenerated]
	private double bGOxwQdQNmJ;

	[CompilerGenerated]
	private double noqxw6rd60O;

	[CompilerGenerated]
	private double JXyxwrWduq8;

	[CompilerGenerated]
	private double RraxwX1daQX;

	[CompilerGenerated]
	private double aNvxw0CBjTD;

	[CompilerGenerated]
	private bool d1Wxw27fkZa;

	private static object rc7HqF6xm4XL7GQYh6wd;

	public string RowName
	{
		[CompilerGenerated]
		get
		{
			return yhFxwh27u1Q;
		}
		[CompilerGenerated]
		set
		{
			yhFxwh27u1Q = value;
		}
	}

	public string RowIndex => RowName;

	public double DimY
	{
		[CompilerGenerated]
		get
		{
			return n5CxwwUXpL1;
		}
		[CompilerGenerated]
		set
		{
			n5CxwwUXpL1 = value;
		}
	}

	public double DistanceYMm => DimY;

	public double DimYSquared
	{
		[CompilerGenerated]
		get
		{
			return bGOxwQdQNmJ;
		}
		[CompilerGenerated]
		set
		{
			bGOxwQdQNmJ = value;
		}
	}

	public double DistanceYSquared => DimYSquared;

	public double ForceNMKn
	{
		[CompilerGenerated]
		get
		{
			return noqxw6rd60O;
		}
		[CompilerGenerated]
		set
		{
			noqxw6rd60O = value;
		}
	}

	public double ForceFromMomentKn => ForceNMKn;

	public double TotalForceKn
	{
		[CompilerGenerated]
		get
		{
			return JXyxwrWduq8;
		}
		[CompilerGenerated]
		set
		{
			JXyxwrWduq8 = value;
		}
	}

	public double BoltTensionNtKn => TotalForceKn;

	public double CapacityKn
	{
		[CompilerGenerated]
		get
		{
			return RraxwX1daQX;
		}
		[CompilerGenerated]
		set
		{
			RraxwX1daQX = value;
		}
	}

	public double Ratio
	{
		get
		{
			if (!(CapacityKn <= 0.0))
			{
				return TotalForceKn / CapacityKn;
			}
			return 0.0;
		}
	}

	public string RatioText => $"{Ratio * 100.0:F1}%";

	public string RatioPercentText => RatioText;

	public double YModel
	{
		[CompilerGenerated]
		get
		{
			return aNvxw0CBjTD;
		}
		[CompilerGenerated]
		set
		{
			aNvxw0CBjTD = value;
		}
	}

	public bool IsOuterFlange
	{
		[CompilerGenerated]
		get
		{
			return d1Wxw27fkZa;
		}
		[CompilerGenerated]
		set
		{
			d1Wxw27fkZa = value;
		}
	}

	public MomentCheckState State
	{
		get
		{
			if (!(Ratio > 1.0001))
			{
				return MomentCheckState.Pass;
			}
			return MomentCheckState.Fail;
		}
	}

	public string StatusText
	{
		get
		{
			if (State != MomentCheckState.Pass)
			{
				return "KHÔNG ĐẠT";
			}
			return "ĐẠT";
		}
	}

	internal static bool KcOB6v6xjN5KwCrscweW()
	{
		return rc7HqF6xm4XL7GQYh6wd == null;
	}
}
