using System;

namespace HtStructural.Addin.Features.Modeling.StairFamily.Models;

public sealed class StairRawProfileSegment
{
	private static object kfPJiKrC7kN0OZDLpckq;

	public string Id { get; set; } = Guid.NewGuid().ToString("N");

	public string SourceUniqueId { get; set; } = string.Empty;

	public string SourceRunUniqueId { get; set; } = string.Empty;

	public StairRawProfileKind OriginalKind { get; set; }

	public StairRawProfileKind Kind { get; set; }

	public StairPlanPoint Start { get; set; } = new StairPlanPoint();

	public StairPlanPoint End { get; set; } = new StairPlanPoint();

	public double LengthMm => Math.Sqrt(Math.Pow(End.X - Start.X, 2.0) + Math.Pow(End.Y - Start.Y, 2.0));

	internal static bool rlk46erCO7lKEUKlWlil()
	{
		return kfPJiKrC7kN0OZDLpckq == null;
	}
}
