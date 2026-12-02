namespace HtStructural.Addin.Features.Rebar.Wall.DimTagWall;

public class AutoDimRebarMcdWallSettings
{
	internal static object Wrg2lywFriDkZ1A3wfnA;

	public string SelectedDimensionTypeName { get; set; } = "BS - Linear 2.0mm F-0.8 Arial";

	public bool IsDimStirrupZone { get; set; } = true;

	public double DimStirrupZoneOffsetX { get; set; } = 200.0;

	public bool IsDimLevelToLevel { get; set; } = true;

	public double DimLevelOffsetX { get; set; } = 400.0;

	public bool IsDimContinuousHeight { get; set; } = true;

	public double DimContinuousOffsetX { get; set; } = 200.0;

	public bool IsTagStirrupZone { get; set; } = true;

	public string SelectedStirrupTagTypeName { get; set; } = "A3_P_RT_DK&KC_BOT";

	public double StirrupTagOffsetX { get; set; } = 350.0;

	public double StirrupTagOffsetY { get; set; }

	public bool IsCreateBendingDetail { get; set; } = true;

	public string SelectedBendingDetailTypeName { get; set; } = "BS_2D_1.8mm";

	public double BendingDetailOffsetX { get; set; } = 500.0;

	public double BendingDetailSpacingX { get; set; } = 300.0;

	public double BendingDetailSpacingY { get; set; } = 200.0;

	public string SelectedMainBarTagTypeName { get; set; } = "A3_P_Host_SL&DK_BOT";

	public double MainBarTagOffsetX { get; set; }

	public double MainBarTagOffsetY { get; set; }

	public bool IsDrawBeamSlabLines { get; set; } = true;

	public string SelectedBreakLineFamilyName { get; set; } = "";

	public double BreakLineOffset { get; set; } = 50.0;

	public bool IsDrawRebarEndSymbol { get; set; } = true;

	public double RebarEndSymbolSize { get; set; } = 30.0;

	public bool CleanupTags { get; set; } = true;

	public bool CleanupDimensions { get; set; } = true;

	public bool CleanupBendingDetails { get; set; } = true;

	public bool CleanupTextNotes { get; set; }

	public bool CleanupBreakLines { get; set; } = true;

	internal static bool jpGgL1wFXXZgoR8xPwPm()
	{
		return Wrg2lywFriDkZ1A3wfnA == null;
	}
}
