using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotThepOngTron;

public sealed class PipeSectionPreset
{
	[CompilerGenerated]
	private string qIh9Lscf1Hl = string.Empty;

	[CompilerGenerated]
	private string FUk9LH78EEm = string.Empty;

	[CompilerGenerated]
	private double EK99LUorrBf;

	[CompilerGenerated]
	private double IwO9LLnZu6G;

	private static object HrscVAQAHl0t3q6VDkBD;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return qIh9Lscf1Hl;
		}
		[CompilerGenerated]
		set
		{
			qIh9Lscf1Hl = value;
		}
	}

	public string Group
	{
		[CompilerGenerated]
		get
		{
			return FUk9LH78EEm;
		}
		[CompilerGenerated]
		set
		{
			FUk9LH78EEm = value;
		}
	}

	public double OuterDiameterMm
	{
		[CompilerGenerated]
		get
		{
			return EK99LUorrBf;
		}
		[CompilerGenerated]
		set
		{
			EK99LUorrBf = value;
		}
	}

	public double WallThicknessMm
	{
		[CompilerGenerated]
		get
		{
			return IwO9LLnZu6G;
		}
		[CompilerGenerated]
		set
		{
			IwO9LLnZu6G = value;
		}
	}

	public string DisplayText => $"{Name} (Ø{OuterDiameterMm:F1}x{WallThicknessMm:F2})";

	internal static bool cRfjdBQAU9P0ynCqr92Z()
	{
		return HrscVAQAHl0t3q6VDkBD == null;
	}
}
