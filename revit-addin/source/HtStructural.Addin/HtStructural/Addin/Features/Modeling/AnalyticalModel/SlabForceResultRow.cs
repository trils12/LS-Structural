using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class SlabForceResultRow
{
	[CompilerGenerated]
	private string g4wNhjHbBil = string.Empty;

	[CompilerGenerated]
	private string UPVNhNyvDZb = string.Empty;

	[CompilerGenerated]
	private string enXNhcXQbmX = "Story 1";

	[CompilerGenerated]
	private double sJXNhTgnwDV;

	[CompilerGenerated]
	private double uqkNh3joXCG;

	[CompilerGenerated]
	private double sl2NhZPIVlp;

	[CompilerGenerated]
	private double F0wNhPZVcID;

	[CompilerGenerated]
	private double cSiNhRJVP2Q;

	[CompilerGenerated]
	private string sL5NhJTZsQe = "UCOMBO1";

	internal static object DwPxES6kvuKhwWslWWJK;

	public string ElementName
	{
		[CompilerGenerated]
		get
		{
			return g4wNhjHbBil;
		}
		[CompilerGenerated]
		set
		{
			g4wNhjHbBil = value;
		}
	}

	public string Section
	{
		[CompilerGenerated]
		get
		{
			return UPVNhNyvDZb;
		}
		[CompilerGenerated]
		set
		{
			UPVNhNyvDZb = value;
		}
	}

	public string Story
	{
		[CompilerGenerated]
		get
		{
			return enXNhcXQbmX;
		}
		[CompilerGenerated]
		set
		{
			enXNhcXQbmX = value;
		}
	}

	public double Mleft
	{
		[CompilerGenerated]
		get
		{
			return sJXNhTgnwDV;
		}
		[CompilerGenerated]
		set
		{
			sJXNhTgnwDV = value;
		}
	}

	public double Mmid
	{
		[CompilerGenerated]
		get
		{
			return uqkNh3joXCG;
		}
		[CompilerGenerated]
		set
		{
			uqkNh3joXCG = value;
		}
	}

	public double Mright
	{
		[CompilerGenerated]
		get
		{
			return sl2NhZPIVlp;
		}
		[CompilerGenerated]
		set
		{
			sl2NhZPIVlp = value;
		}
	}

	public double Vmax
	{
		[CompilerGenerated]
		get
		{
			return F0wNhPZVcID;
		}
		[CompilerGenerated]
		set
		{
			F0wNhPZVcID = value;
		}
	}

	public double N
	{
		[CompilerGenerated]
		get
		{
			return cSiNhRJVP2Q;
		}
		[CompilerGenerated]
		set
		{
			cSiNhRJVP2Q = value;
		}
	}

	public string GoverningCombo
	{
		[CompilerGenerated]
		get
		{
			return sL5NhJTZsQe;
		}
		[CompilerGenerated]
		set
		{
			sL5NhJTZsQe = value;
		}
	}

	public string MleftDisplay => $"{Mleft:F2}";

	public string MmidDisplay => ((Mmid <= 0.0) ? "" : "+") + $"{Mmid:F2}";

	public string MrightDisplay => $"{Mright:F2}";

	public string VmaxDisplay => $"{Vmax:F2}";

	public string NDisplay => $"{N:F2}";

	internal static bool bqqnIl6kBhsAX3Ki8uE5()
	{
		return DwPxES6kvuKhwWslWWJK == null;
	}
}
