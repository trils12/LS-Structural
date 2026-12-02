using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepHop;

public sealed class SteelBoxTrussSectionPreset
{
	[CompilerGenerated]
	private string cfY9nD2ioUd = string.Empty;

	[CompilerGenerated]
	private double ANR9nbZB0Ru;

	[CompilerGenerated]
	private double R8P9nv2Rkjj;

	[CompilerGenerated]
	private double RSb9nBkXBrU;

	internal static object jSrovAQkL2MDpPRe8udr;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return cfY9nD2ioUd;
		}
		[CompilerGenerated]
		set
		{
			cfY9nD2ioUd = value;
		}
	}

	public double WidthBMm
	{
		[CompilerGenerated]
		get
		{
			return ANR9nbZB0Ru;
		}
		[CompilerGenerated]
		set
		{
			ANR9nbZB0Ru = value;
		}
	}

	public double HeightHMm
	{
		[CompilerGenerated]
		get
		{
			return R8P9nv2Rkjj;
		}
		[CompilerGenerated]
		set
		{
			R8P9nv2Rkjj = value;
		}
	}

	public double ThicknessTMm
	{
		[CompilerGenerated]
		get
		{
			return RSb9nBkXBrU;
		}
		[CompilerGenerated]
		set
		{
			RSb9nBkXBrU = value;
		}
	}

	public string DisplayText => $"{Name} ({WidthBMm:F0}x{HeightHMm:F0}x{ThicknessTMm:F1})";

	internal static bool FI3cYeQkChTitg1jhPhi()
	{
		return jSrovAQkL2MDpPRe8udr == null;
	}
}
