namespace HtStructural.Addin.Features.Modeling.SteelStair.Models;

public sealed class SteelStairDrawingSettings
{
	private static object c5EepGQJfsnOZJ4R1PiD;

	public string Paper { get; set; } = "A3";

	public int PlanScale { get; set; } = 50;

	public int SectionScale { get; set; } = 50;

	public int CrossSectionScale { get; set; } = 20;

	public int ElevationScale { get; set; } = 50;

	public int DetailScale { get; set; } = 10;

	public string SheetPrefix { get; set; } = "KC-CT-";

	public string TitleBlockName { get; set; } = string.Empty;

	public bool ViewsOnly { get; set; }

	public bool IncludePlans { get; set; } = true;

	public bool IncludeFlightSections { get; set; } = true;

	public bool IncludeCrossSection { get; set; } = true;

	public bool IncludeElevation { get; set; } = true;

	public bool IncludeDetails { get; set; } = true;

	public bool IncludeBom { get; set; } = true;

	public bool ShowRailingOnPlan { get; set; } = true;

	public bool ShowStepNumbers { get; set; } = true;

	public void GetPaperSize(out double width, out double height)
	{
		string text = (Paper ?? "A3").Trim().ToUpperInvariant();
		if (text == "A1")
		{
			width = 841.0;
			height = 594.0;
		}
		else if (!(text == "A2"))
		{
			width = 420.0;
			height = 297.0;
		}
		else
		{
			width = 594.0;
			height = 420.0;
		}
	}

	public SteelStairDrawingSettings Clone()
	{
		return (SteelStairDrawingSettings)MemberwiseClone();
	}

	internal static bool A6J2lOQJIV2PqyQF984j()
	{
		return c5EepGQJfsnOZJ4R1PiD == null;
	}
}
