namespace HtStructural.Addin.Features.Modeling.HtSteel.Core;

public sealed class HtWallOpening
{
	internal static object B8DkebQ5BKrbFsID4LZn;

	public string Id { get; set; } = string.Empty;

	public string Kind { get; set; } = "RollerShutter";

	public string GridRef { get; set; } = string.Empty;

	public double OffsetMm { get; set; } = 500.0;

	public double WidthMm { get; set; } = 4000.0;

	public double HeightMm { get; set; } = 4500.0;

	public double SillMm { get; set; }

	public double HoodMm { get; set; } = 600.0;

	public HtISection? JambSection { get; set; }

	public HtISection? HeaderSection { get; set; }

	internal static bool p4tfJGQ5GFPnDACyP4uW()
	{
		return B8DkebQ5BKrbFsID4LZn == null;
	}
}
