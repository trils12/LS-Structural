using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepOng;

public sealed class SteelPipeTrussSectionPreset
{
	[CompilerGenerated]
	private string HBBMpkpm7h3 = string.Empty;

	[CompilerGenerated]
	private double eY9MpA1IcfQ;

	[CompilerGenerated]
	private double EoGMpFewAaZ;

	internal static object iTJFfbQoMsyis8rJc9LC;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return HBBMpkpm7h3;
		}
		[CompilerGenerated]
		set
		{
			HBBMpkpm7h3 = value;
		}
	}

	public double OuterDiameterDMm
	{
		[CompilerGenerated]
		get
		{
			return eY9MpA1IcfQ;
		}
		[CompilerGenerated]
		set
		{
			eY9MpA1IcfQ = value;
		}
	}

	public double ThicknessTMm
	{
		[CompilerGenerated]
		get
		{
			return EoGMpFewAaZ;
		}
		[CompilerGenerated]
		set
		{
			EoGMpFewAaZ = value;
		}
	}

	public string DisplayText => $"{Name} (Ø{OuterDiameterDMm:F0}x{ThicknessTMm:F1})";

	internal static bool snF4BMQo9kprYWyRyPX7()
	{
		return iTJFfbQoMsyis8rJc9LC == null;
	}
}
