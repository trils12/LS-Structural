using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepGocKep;

public sealed class DoubleAngleSectionPreset
{
	[CompilerGenerated]
	private string JTFMFRhxnfn = string.Empty;

	[CompilerGenerated]
	private double J8ZMFJxHTTC;

	[CompilerGenerated]
	private double iuPMFDwSd4K;

	[CompilerGenerated]
	private double vx0MFbyVHFR;

	[CompilerGenerated]
	private double fN3MFv372Ws = 10.0;

	private static object SJWe6XQ4NQcdiFVcNY4k;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return JTFMFRhxnfn;
		}
		[CompilerGenerated]
		set
		{
			JTFMFRhxnfn = value;
		}
	}

	public double LegBMm
	{
		[CompilerGenerated]
		get
		{
			return J8ZMFJxHTTC;
		}
		[CompilerGenerated]
		set
		{
			J8ZMFJxHTTC = value;
		}
	}

	public double LegHMm
	{
		[CompilerGenerated]
		get
		{
			return iuPMFDwSd4K;
		}
		[CompilerGenerated]
		set
		{
			iuPMFDwSd4K = value;
		}
	}

	public double ThicknessTMm
	{
		[CompilerGenerated]
		get
		{
			return vx0MFbyVHFR;
		}
		[CompilerGenerated]
		set
		{
			vx0MFbyVHFR = value;
		}
	}

	public double GussetDeltaMm
	{
		[CompilerGenerated]
		get
		{
			return fN3MFv372Ws;
		}
		[CompilerGenerated]
		set
		{
			fN3MFv372Ws = value;
		}
	}

	public string DisplayText => $"{Name} (2L {LegBMm:F0}x{LegHMm:F0}x{ThicknessTMm:F1}x{GussetDeltaMm:F0})";

	internal static bool SaEmfDQ4cYU1mHXb2Wev()
	{
		return SJWe6XQ4NQcdiFVcNY4k == null;
	}
}
