using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.StairFamily.Models;

public sealed class Stair2DCustomDimItem
{
	private static object WW855MrLFpjAOj2HTDF0;

	[JsonProperty("DimKey")]
	public string DimKey { get; set; } = string.Empty;

	[JsonProperty("BlockKey")]
	public string BlockKey { get; set; } = string.Empty;

	[JsonProperty("P1Local")]
	public StairPlanPoint P1Local { get; set; } = new StairPlanPoint(0.0, 0.0);

	[JsonProperty("P2Local")]
	public StairPlanPoint P2Local { get; set; } = new StairPlanPoint(0.0, 0.0);

	[JsonProperty("DimLinePointLocal")]
	public StairPlanPoint DimLinePointLocal { get; set; } = new StairPlanPoint(0.0, 0.0);

	[JsonProperty("DimPosLocal")]
	public double DimPosLocal { get; set; }

	[JsonProperty("Orientation")]
	public string Orientation { get; set; } = "H";

	[JsonProperty("LinearScale")]
	public double LinearScale { get; set; } = 1.0;

	public Stair2DCustomDimItem Clone()
	{
		return new Stair2DCustomDimItem
		{
			DimKey = DimKey,
			BlockKey = BlockKey,
			P1Local = ((P1Local != null) ? new StairPlanPoint(P1Local.X, P1Local.Y) : new StairPlanPoint(0.0, 0.0)),
			P2Local = ((P2Local != null) ? new StairPlanPoint(P2Local.X, P2Local.Y) : new StairPlanPoint(0.0, 0.0)),
			DimLinePointLocal = ((DimLinePointLocal != null) ? new StairPlanPoint(DimLinePointLocal.X, DimLinePointLocal.Y) : new StairPlanPoint(0.0, 0.0)),
			DimPosLocal = DimPosLocal,
			Orientation = Orientation,
			LinearScale = LinearScale
		};
	}

	internal static bool IaCTMwrLYxQORorrNkKy()
	{
		return WW855MrLFpjAOj2HTDF0 == null;
	}
}
