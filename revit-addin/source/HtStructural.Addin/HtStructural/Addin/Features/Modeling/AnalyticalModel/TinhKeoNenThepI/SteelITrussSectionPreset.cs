using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepI;

public sealed class SteelITrussSectionPreset
{
	[CompilerGenerated]
	private string O2fMacXfBEb = string.Empty;

	[CompilerGenerated]
	private double YcrMaTLTq2b;

	[CompilerGenerated]
	private double cpnMa3CsFOl;

	[CompilerGenerated]
	private double djZMaZuqLLN;

	[CompilerGenerated]
	private double brOMaPaR0Kt;

	internal static object VaajkPQKvL2hqDwUu4Bb;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return O2fMacXfBEb;
		}
		[CompilerGenerated]
		set
		{
			O2fMacXfBEb = value;
		}
	}

	public double HeightHMm
	{
		[CompilerGenerated]
		get
		{
			return YcrMaTLTq2b;
		}
		[CompilerGenerated]
		set
		{
			YcrMaTLTq2b = value;
		}
	}

	public double FlangeWidthBMm
	{
		[CompilerGenerated]
		get
		{
			return cpnMa3CsFOl;
		}
		[CompilerGenerated]
		set
		{
			cpnMa3CsFOl = value;
		}
	}

	public double WebThicknessTwMm
	{
		[CompilerGenerated]
		get
		{
			return djZMaZuqLLN;
		}
		[CompilerGenerated]
		set
		{
			djZMaZuqLLN = value;
		}
	}

	public double FlangeThicknessTfMm
	{
		[CompilerGenerated]
		get
		{
			return brOMaPaR0Kt;
		}
		[CompilerGenerated]
		set
		{
			brOMaPaR0Kt = value;
		}
	}

	public string DisplayText => $"{Name} (I {HeightHMm:F0}x{FlangeWidthBMm:F0}x{WebThicknessTwMm:F1}x{FlangeThicknessTfMm:F1})";

	internal static bool smJCCYQKBVVLb2JxIu8k()
	{
		return VaajkPQKvL2hqDwUu4Bb == null;
	}
}
