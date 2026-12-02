using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetMoment;

public sealed class BeamColumnMomentBoltSizePreset
{
	[CompilerGenerated]
	private string SUsxwm08TZc;

	[CompilerGenerated]
	private double Lu2xwjk9mX5;

	[CompilerGenerated]
	private double F1HxwNhiocq;

	[CompilerGenerated]
	private double NfBxwcqW6LI;

	[CompilerGenerated]
	private double h4sxwTsr511;

	[CompilerGenerated]
	private double UZ4xw3yjflC;

	[CompilerGenerated]
	private double sN7xwZERx2h;

	[CompilerGenerated]
	private double rXKxwPLnbOs;

	internal static object DKVy1J6xUenFPufq0GHq;

	public string SizeName
	{
		[CompilerGenerated]
		get
		{
			return SUsxwm08TZc;
		}
		[CompilerGenerated]
		set
		{
			SUsxwm08TZc = value;
		}
	}

	public double DiameterMm
	{
		[CompilerGenerated]
		get
		{
			return Lu2xwjk9mX5;
		}
		[CompilerGenerated]
		set
		{
			Lu2xwjk9mX5 = value;
		}
	}

	public double GrossAreaMm2
	{
		[CompilerGenerated]
		get
		{
			return F1HxwNhiocq;
		}
		[CompilerGenerated]
		set
		{
			F1HxwNhiocq = value;
		}
	}

	public double NetAreaMm2
	{
		[CompilerGenerated]
		get
		{
			return NfBxwcqW6LI;
		}
		[CompilerGenerated]
		set
		{
			NfBxwcqW6LI = value;
		}
	}

	public double DefaultFMm
	{
		[CompilerGenerated]
		get
		{
			return h4sxwTsr511;
		}
		[CompilerGenerated]
		set
		{
			h4sxwTsr511 = value;
		}
	}

	public double DefaultBMm
	{
		[CompilerGenerated]
		get
		{
			return UZ4xw3yjflC;
		}
		[CompilerGenerated]
		set
		{
			UZ4xw3yjflC = value;
		}
	}

	public double DefaultCMm
	{
		[CompilerGenerated]
		get
		{
			return sN7xwZERx2h;
		}
		[CompilerGenerated]
		set
		{
			sN7xwZERx2h = value;
		}
	}

	public double DefaultPMm
	{
		[CompilerGenerated]
		get
		{
			return rXKxwPLnbOs;
		}
		[CompilerGenerated]
		set
		{
			rXKxwPLnbOs = value;
		}
	}

	public string DisplayText => $"{SizeName} (d={DiameterMm:0.#}mm, Abn={NetAreaMm2:0.#}mm²)";

	internal static bool uETY5x6xLEOYPFnigGxN()
	{
		return DKVy1J6xUenFPufq0GHq == null;
	}
}
