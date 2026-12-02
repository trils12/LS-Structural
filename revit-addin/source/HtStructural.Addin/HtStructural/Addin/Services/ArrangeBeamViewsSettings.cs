namespace HtStructural.Addin.Services;

public class ArrangeBeamViewsSettings
{
	internal static object eWjvsFwUIKdMOdn2x1U3;

	public bool AutoSplitExceedingViews { get; set; } = true;

	public string McnPrefix { get; set; } = "MCN";

	public bool IsOptionA { get; set; } = true;

	public double SplitOffset { get; set; } = 400.0;

	public double BreakLineExtension { get; set; } = -100.0;

	public bool UseMarkNaming { get; set; }

	public string NamingFormat { get; set; } = "{OriginalName} ĐOẠN {Index}-{Total}";

	public string SelectedBreakLineFamilyName { get; set; } = "";

	public string SelectedTitleBlockName { get; set; } = "";

	public string SelectedMcdViewportTypeName { get; set; } = "";

	public string SelectedMcnViewportTypeName { get; set; } = "";

	public double McdVerticalSpacing { get; set; } = 15.0;

	public double McdHorizontalSpacing { get; set; } = 15.0;

	public double McnHorizontalSpacing { get; set; } = 10.0;

	public double McnRowVerticalSpacing { get; set; } = 10.0;

	public double McnToMcdHorizontalSpacing { get; set; } = 15.0;

	public double McnToMcdVerticalSpacing { get; set; } = 10.0;

	public double LabelOffsetX { get; set; } = 15.0;

	public double LabelOffsetY { get; set; } = 5.0;

	public double McdLabelOffsetY { get; set; } = 5.0;

	public double McnLabelOffsetY { get; set; } = 5.0;

	public int LabelAlign { get; set; } = 1;

	internal static bool sCqHUNwUyjwvt4DBH5uq()
	{
		return eWjvsFwUIKdMOdn2x1U3 == null;
	}
}
