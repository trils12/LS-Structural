namespace HtStructural.Addin.Services;

public class ArrangeColumnViewsSettings
{
	private static object CI2hDgwUuBHUernxkNEy;

	public bool AutoSplitExceedingViews { get; set; } = true;

	public string McnPrefix { get; set; } = "MCN";

	public string McdNamePatterns { get; set; } = "CHI TIẾT CỘT {Column}\nCHI TIET COT {Column}\nMCC {Column}\nMCD {Column}";

	public string McnNamePatterns { get; set; } = "{Column} MCN {Level}\nMCN {Column} {Level}\n{Column}_MC_{Level}\n{Column} MC {Level}";

	public bool IsOptionA { get; set; } = true;

	public double SplitOffset { get; set; } = 400.0;

	public double BreakLineExtension { get; set; } = -100.0;

	public bool UseMarkNaming { get; set; }

	public string NamingFormat { get; set; } = "{OriginalName} ĐOẠN {Index}-{Total}";

	public string SelectedBreakLineFamilyName { get; set; } = "";

	public string SelectedMcdViewportTypeName { get; set; } = "";

	public string SelectedMcnViewportTypeName { get; set; } = "";

	public string SelectedTitleBlockName { get; set; } = "";

	public double McdVerticalSpacing { get; set; } = 15.0;

	public double McdHorizontalSpacing { get; set; } = 15.0;

	public double McnHorizontalSpacing { get; set; } = 10.0;

	public double McnToMcdHorizontalSpacing { get; set; } = 15.0;

	public double McnToMcdVerticalSpacing { get; set; } = 10.0;

	public double LabelOffsetX { get; set; } = 15.0;

	public double LabelOffsetY { get; set; } = 5.0;

	public int LabelAlign { get; set; } = 1;

	internal static bool ek2S0uwU1R4fxXKIGqVb()
	{
		return CI2hDgwUuBHUernxkNEy == null;
	}
}
