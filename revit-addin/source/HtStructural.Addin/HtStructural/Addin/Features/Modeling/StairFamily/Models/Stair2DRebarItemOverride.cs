using System.Collections.Generic;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.StairFamily.Models;

public sealed class Stair2DRebarItemOverride
{
	private static object fl1oxTrCHymUZANn1D9e;

	[JsonProperty("OverrideKey")]
	public string OverrideKey { get; set; } = string.Empty;

	[JsonProperty("DiameterMm")]
	public int DiameterMm { get; set; }

	[JsonProperty("SpacingMm")]
	public double SpacingMm { get; set; }

	[JsonProperty("CustomPoints")]
	public List<StairPlanPoint> CustomPoints { get; set; } = new List<StairPlanPoint>();

	public Stair2DRebarItemOverride Clone()
	{
		Stair2DRebarItemOverride stair2DRebarItemOverride = new Stair2DRebarItemOverride
		{
			OverrideKey = OverrideKey,
			DiameterMm = DiameterMm,
			SpacingMm = SpacingMm
		};
		if (CustomPoints != null)
		{
			foreach (StairPlanPoint customPoint in CustomPoints)
			{
				if (customPoint != null)
				{
					stair2DRebarItemOverride.CustomPoints.Add(new StairPlanPoint(customPoint.X, customPoint.Y));
				}
			}
		}
		return stair2DRebarItemOverride;
	}

	internal static bool Qe6qAmrCUw1vKTCvXn3V()
	{
		return fl1oxTrCHymUZANn1D9e == null;
	}
}
