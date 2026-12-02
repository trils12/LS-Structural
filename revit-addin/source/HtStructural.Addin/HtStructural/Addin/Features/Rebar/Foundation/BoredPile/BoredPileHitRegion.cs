using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Rebar.Foundation.BoredPile;

public sealed class BoredPileHitRegion
{
	[CompilerGenerated]
	private string Y5OCO8ogqG6 = "";

	[CompilerGenerated]
	private double TxcCO5a5Lbb;

	[CompilerGenerated]
	private double o4cCOuHBnLy;

	[CompilerGenerated]
	private double vvGCO1ojyJM;

	[CompilerGenerated]
	private double xFUCO7g5oRs;

	private static object rgDBq8wYtAnGmFWCJrPj;

	public string GroupKey
	{
		[CompilerGenerated]
		get
		{
			return Y5OCO8ogqG6;
		}
		[CompilerGenerated]
		set
		{
			Y5OCO8ogqG6 = value;
		}
	}

	public double Left
	{
		[CompilerGenerated]
		get
		{
			return TxcCO5a5Lbb;
		}
		[CompilerGenerated]
		set
		{
			TxcCO5a5Lbb = value;
		}
	}

	public double Top
	{
		[CompilerGenerated]
		get
		{
			return o4cCOuHBnLy;
		}
		[CompilerGenerated]
		set
		{
			o4cCOuHBnLy = value;
		}
	}

	public double Right
	{
		[CompilerGenerated]
		get
		{
			return vvGCO1ojyJM;
		}
		[CompilerGenerated]
		set
		{
			vvGCO1ojyJM = value;
		}
	}

	public double Bottom
	{
		[CompilerGenerated]
		get
		{
			return xFUCO7g5oRs;
		}
		[CompilerGenerated]
		set
		{
			xFUCO7g5oRs = value;
		}
	}

	public bool Contains(double x, double y, double tolerance)
	{
		if (x < Left - tolerance || !(x <= Right + tolerance) || !(y >= Top - tolerance))
		{
			return false;
		}
		return y <= Bottom + tolerance;
	}

	internal static bool wOIesywYzGq1UWxccd8O()
	{
		return rgDBq8wYtAnGmFWCJrPj == null;
	}
}
