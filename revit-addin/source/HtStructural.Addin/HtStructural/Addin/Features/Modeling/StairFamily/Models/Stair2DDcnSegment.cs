using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.StairFamily.Models;

public sealed class Stair2DDcnSegment
{
	internal static object WOJLtxrCx6Aeh1fQUBbJ;

	[JsonProperty("HorizontalLengthMm")]
	public double HorizontalLengthMm { get; set; } = 1200.0;

	[JsonProperty("ElevationDeltaMm")]
	public double ElevationDeltaMm { get; set; }

	[JsonProperty("WidthMm")]
	public double WidthMm { get; set; } = 200.0;

	[JsonProperty("HeightMm")]
	public double HeightMm { get; set; } = 300.0;

	public Stair2DDcnSegment()
	{
	}

	public Stair2DDcnSegment(double horizontalLengthMm, double elevationDeltaMm, double widthMm = 200.0, double heightMm = 300.0)
	{
		HorizontalLengthMm = horizontalLengthMm;
		ElevationDeltaMm = elevationDeltaMm;
		WidthMm = widthMm;
		HeightMm = heightMm;
	}

	public Stair2DDcnSegment Clone()
	{
		return new Stair2DDcnSegment
		{
			HorizontalLengthMm = HorizontalLengthMm,
			ElevationDeltaMm = ElevationDeltaMm,
			WidthMm = WidthMm,
			HeightMm = HeightMm
		};
	}

	internal static bool WeeVlLrCmiFWNa2u74l9()
	{
		return WOJLtxrCx6Aeh1fQUBbJ == null;
	}
}
