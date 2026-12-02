namespace HtStructural.Addin.Features.Rebar.Column.SectionDetail;

public class ColumnSectionDetailSettings
{
	internal static object gOd6j3woplJS78gMYMRN;

	public bool GroupIdenticalColumns { get; set; } = true;

	public bool OnlyColumnsWithRebar { get; set; }

	public int LongitudinalViewScale { get; set; } = 25;

	public int CrossSectionViewScale { get; set; } = 20;

	public double LongitudinalViewDepth { get; set; } = 500.0;

	public double CrossSectionViewDepth { get; set; } = 500.0;

	public double CoverDepth { get; set; } = 25.0;

	public bool IsCreateLongitudinal { get; set; } = true;

	public ColumnLongitudinalDirection LongitudinalDirection { get; set; }

	public string SelectedLongitudinalViewTypeName { get; set; }

	public string SelectedLongitudinalTemplateName { get; set; }

	public string LongitudinalViewNameRule { get; set; } = "CHI TIET COT {Mark}";

	public double LongitudinalTopOffset { get; set; } = 200.0;

	public double LongitudinalBottomOffset { get; set; } = 400.0;

	public double LongitudinalLeftOffset { get; set; } = 500.0;

	public double LongitudinalRightOffset { get; set; } = 500.0;

	public bool IsCreateCrossSection { get; set; } = true;

	public string SelectedCrossSectionViewTypeName { get; set; }

	public string SelectedCrossSectionTemplateName { get; set; }

	public string CrossSectionViewNameRule { get; set; } = "{Mark} MCN {Level}_{Index}";

	public string SelectedMcnViewportTypeName { get; set; }

	public double CrossSectionTopOffset { get; set; } = 500.0;

	public double CrossSectionBottomOffset { get; set; } = 500.0;

	public double CrossSectionLeftOffset { get; set; } = 500.0;

	public double CrossSectionRightOffset { get; set; } = 500.0;

	public double CrossSectionCutOffset { get; set; } = 500.0;

	public bool PlaceOnSheet { get; set; }

	public string SelectedSheetName { get; set; }

	public double ViewSpacing { get; set; } = 50.0;

	public double McnSpacing { get; set; } = 10.0;

	internal static bool hcohoRwotZdUwMS7vODA()
	{
		return gOd6j3woplJS78gMYMRN == null;
	}
}
