using System.Collections.Generic;

namespace HtStructural.Addin.Services.DraftingExport;

public class ShopScheduleRowCacheEntry
{
	internal static object X0lhsrwiUOokN86oxtT0;

	public string CompName { get; set; } = "";

	public string StoryName { get; set; } = "";

	public string OriginBarMark { get; set; } = "";

	public string BarMark { get; set; } = "";

	public string ShapeCode { get; set; } = "01";

	public int DiaMm { get; set; }

	public double LengthMm { get; set; }

	public int NumComps { get; set; } = 1;

	public int CountPerComp { get; set; } = 1;

	public string L1Text { get; set; } = "";

	public string L2Text { get; set; } = "";

	public string L3Text { get; set; } = "";

	public string L4Text { get; set; } = "";

	public string L5Text { get; set; } = "";

	public string GocText { get; set; } = "";

	public bool IsSelected { get; set; } = true;

	public List<double> CustomSegmentLengthsMm { get; set; } = new List<double>();

	public List<double> CustomPreviewCoords { get; set; } = new List<double>();

	internal static bool ePnqWmwiLinpuxDqowB4()
	{
		return X0lhsrwiUOokN86oxtT0 == null;
	}
}
