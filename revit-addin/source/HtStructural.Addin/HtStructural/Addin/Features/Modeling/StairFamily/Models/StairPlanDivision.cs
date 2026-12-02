using System;

namespace HtStructural.Addin.Features.Modeling.StairFamily.Models;

public sealed class StairPlanDivision
{
	internal static object wURIF3rCfZ9XhHEw1124;

	public StairPlanPoint Start { get; set; } = new StairPlanPoint();

	public StairPlanPoint End { get; set; } = new StairPlanPoint();

	public string SourceUniqueId { get; set; } = string.Empty;

	public double? ElevationMm { get; set; }

	public StairPlanPoint MidPoint => new StairPlanPoint((Start.X + End.X) / 2.0, (Start.Y + End.Y) / 2.0);

	public double LengthMm => Math.Sqrt(Math.Pow(End.X - Start.X, 2.0) + Math.Pow(End.Y - Start.Y, 2.0));

	internal static bool OUU7aprCIO0tnrSF5NE9()
	{
		return wURIF3rCfZ9XhHEw1124 == null;
	}
}
