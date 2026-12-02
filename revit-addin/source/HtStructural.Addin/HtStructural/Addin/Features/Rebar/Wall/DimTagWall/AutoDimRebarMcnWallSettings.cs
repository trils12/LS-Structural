namespace HtStructural.Addin.Features.Rebar.Wall.DimTagWall;

public class AutoDimRebarMcnWallSettings
{
	internal static object yrqjgcwFwwlgocobO5On;

	public bool IsCreateMcnView { get; set; } = true;

	public string SelectedSectionViewTypeName { get; set; } = "";

	public string McnViewNameRule { get; set; } = "{Mark} MCN {Level}";

	public double McnOffsetFromBeamBottom { get; set; } = 300.0;

	public double McnCropViewDepth { get; set; } = 600.0;

	public double McnCropMarginLeftRight { get; set; } = 300.0;

	public double McnCropMarginTop { get; set; } = 200.0;

	public double McnCropMarginBottom { get; set; } = 200.0;

	public string SelectedDimensionTypeName { get; set; } = "BS - Linear 2.0mm F-0.8 Arial";

	public double DimOffsetX { get; set; } = 150.0;

	public double DimOffsetY { get; set; } = 200.0;

	public bool IsTagMainBar { get; set; } = true;

	public string SelectedTagTypeName { get; set; } = "A3_P_Host_SL&DK_BOT";

	public double TagLeaderLength { get; set; } = 300.0;

	public double TagOffsetX { get; set; } = 250.0;

	public double TagOffsetY { get; set; } = 100.0;

	public bool IsTagStirrup { get; set; } = true;

	public string SelectedStirrupTagTypeName { get; set; } = "A3_P_RT_DK&KC_BOT";

	public double StirrupTagOffsetX { get; set; } = 250.0;

	public double StirrupTagOffsetY { get; set; } = -180.0;

	public bool IsTagHook { get; set; } = true;

	public string SelectedHookTagTypeName { get; set; } = "A3_P_RT_DK&KC_BOT";

	public double HookTagOffsetX { get; set; } = 250.0;

	public double HookTagOffsetY { get; set; }

	public bool IsCreateBendingDetail { get; set; } = true;

	public bool IsBendingDetailAbove { get; set; } = true;

	public double BendingDetailOffsetX { get; set; } = 400.0;

	public double BendingDetailOffsetY { get; set; } = 400.0;

	public double BendingDetailScale { get; set; } = 1.0;

	public string SelectedBendingDetailTypeName { get; set; } = "BS_2D_1.8mm";

	public string SelectedDetailLineStyleName { get; set; } = "";

	public string SelectedTextTypeName { get; set; } = "";

	public double BoxOffsetLeftRight { get; set; } = 50.0;

	public double BoxOffsetBottom { get; set; } = 260.0;

	public double BoxOffsetTop { get; set; } = 50.0;

	public bool CleanupTags { get; set; } = true;

	public bool CleanupDimensions { get; set; } = true;

	public bool CleanupBendingDetails { get; set; } = true;

	public bool CleanupTextNotes { get; set; } = true;

	public bool CleanupDetailLines { get; set; } = true;

	internal static bool Hg2G3vwFQwLjfmyNiPbq()
	{
		return yrqjgcwFwwlgocobO5On == null;
	}
}
