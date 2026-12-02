using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.StairFamily.Models;

public sealed class Stair2DCustomTagItem
{
	private static object f0NCtDrLKhvrq1boGUp1;

	[JsonProperty("TagKey")]
	public string TagKey { get; set; } = string.Empty;

	[JsonProperty("BlockKey")]
	public string BlockKey { get; set; } = string.Empty;

	[JsonProperty("Mark")]
	public int Mark { get; set; }

	[JsonProperty("SpecText")]
	public string SpecText { get; set; } = string.Empty;

	[JsonProperty("PickPointLocal")]
	public StairPlanPoint PickPointLocal { get; set; } = new StairPlanPoint(0.0, 0.0);

	[JsonProperty("ShelfPointLocal")]
	public StairPlanPoint ShelfPointLocal { get; set; } = new StairPlanPoint(0.0, 0.0);

	[JsonProperty("CircleOnRight")]
	public bool CircleOnRight { get; set; } = true;

	[JsonProperty("IsDotTag")]
	public bool IsDotTag { get; set; }

	public Stair2DCustomTagItem Clone()
	{
		return new Stair2DCustomTagItem
		{
			TagKey = TagKey,
			BlockKey = BlockKey,
			Mark = Mark,
			SpecText = SpecText,
			PickPointLocal = ((PickPointLocal != null) ? new StairPlanPoint(PickPointLocal.X, PickPointLocal.Y) : new StairPlanPoint(0.0, 0.0)),
			ShelfPointLocal = ((ShelfPointLocal != null) ? new StairPlanPoint(ShelfPointLocal.X, ShelfPointLocal.Y) : new StairPlanPoint(0.0, 0.0)),
			CircleOnRight = CircleOnRight,
			IsDotTag = IsDotTag
		};
	}

	internal static bool TZyqcIrLE8d2Vx3LNyjT()
	{
		return f0NCtDrLKhvrq1boGUp1 == null;
	}
}
