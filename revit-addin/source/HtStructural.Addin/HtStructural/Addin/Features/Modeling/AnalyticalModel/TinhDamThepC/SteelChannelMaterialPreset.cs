using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepC;

public class SteelChannelMaterialPreset
{
	[CompilerGenerated]
	private string RxExO5YQi5X = string.Empty;

	[CompilerGenerated]
	private string YpVxOuHSjyg = string.Empty;

	[CompilerGenerated]
	private double tVTxO1VmGDA;

	[CompilerGenerated]
	private double RVkxO7isGnB;

	[CompilerGenerated]
	private double g6LxOOEbSnA;

	[CompilerGenerated]
	private double QYdxOqB00H2;

	[CompilerGenerated]
	private double JxUxOgH87ml;

	private static object GylNQS6cFgYS1seSBEim;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return RxExO5YQi5X;
		}
		[CompilerGenerated]
		set
		{
			RxExO5YQi5X = value;
		}
	}

	public string Standard
	{
		[CompilerGenerated]
		get
		{
			return YpVxOuHSjyg;
		}
		[CompilerGenerated]
		set
		{
			YpVxOuHSjyg = value;
		}
	}

	public double FyMpa
	{
		[CompilerGenerated]
		get
		{
			return tVTxO1VmGDA;
		}
		[CompilerGenerated]
		set
		{
			tVTxO1VmGDA = value;
		}
	}

	public double FuMpa
	{
		[CompilerGenerated]
		get
		{
			return RVkxO7isGnB;
		}
		[CompilerGenerated]
		set
		{
			RVkxO7isGnB = value;
		}
	}

	public double ElasticModulusMpa
	{
		[CompilerGenerated]
		get
		{
			return g6LxOOEbSnA;
		}
		[CompilerGenerated]
		set
		{
			g6LxOOEbSnA = value;
		}
	}

	public double GammaM
	{
		[CompilerGenerated]
		get
		{
			return QYdxOqB00H2;
		}
		[CompilerGenerated]
		set
		{
			QYdxOqB00H2 = value;
		}
	}

	public double GammaC
	{
		[CompilerGenerated]
		get
		{
			return JxUxOgH87ml;
		}
		[CompilerGenerated]
		set
		{
			JxUxOgH87ml = value;
		}
	}

	public string DisplayText
	{
		get
		{
			if (!string.IsNullOrEmpty(Standard))
			{
				return $"{Name} ({Standard} - fy={FyMpa:0} MPa)";
			}
			return Name;
		}
	}

	public override string ToString()
	{
		return DisplayText;
	}

	internal static bool MTbywX6cYXtcJJZSu3Sj()
	{
		return GylNQS6cFgYS1seSBEim == null;
	}
}
