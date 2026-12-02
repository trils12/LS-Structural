using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongBang;

public class MongBangLevelItem
{
	[CompilerGenerated]
	private long JlhisOcEQ7l;

	[CompilerGenerated]
	private string Bq9isqRfh2d = string.Empty;

	[CompilerGenerated]
	private double yJPisgOEgSr;

	private static object MfPlpnwtbRe1towsihsm;

	public long LevelIdValue
	{
		[CompilerGenerated]
		get
		{
			return JlhisOcEQ7l;
		}
		[CompilerGenerated]
		set
		{
			JlhisOcEQ7l = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return Bq9isqRfh2d;
		}
		[CompilerGenerated]
		set
		{
			Bq9isqRfh2d = value;
		}
	}

	public double ElevationMm
	{
		[CompilerGenerated]
		get
		{
			return yJPisgOEgSr;
		}
		[CompilerGenerated]
		set
		{
			yJPisgOEgSr = value;
		}
	}

	public override string ToString()
	{
		return $"{Name} ({ElevationMm / 1000.0:+0.000;-0.000;0.000}m)";
	}

	internal static bool pV3Y7Swtv0Y5CWFum7Xq()
	{
		return MfPlpnwtbRe1towsihsm == null;
	}
}
