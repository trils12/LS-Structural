namespace HtStructural.Addin.Windows;

public class FloorFilterLegendSettings
{
	private static object I8J6rXhqR2bnp2itMLeI;

	public double LegendBoxWidth { get; set; } = 150.0;

	public double LegendBoxHeight { get; set; } = 50.0;

	public double LegendBoxSpacing { get; set; } = 50.0;

	public double LegendTextDistance { get; set; } = 10.0;

	public int LegendViewScale { get; set; } = 1;

	public bool GroupIgnoreLevel { get; set; }

	public string FilterNameTpl { get; set; } = "{Type} - {Level} - {Offset}mm";

	public string LegendNameTpl { get; set; } = "Legend - Hatch Sàn";

	public string SelectedTextStyleName { get; set; } = "";

	internal static bool HEV2w2hqJ3st1iLeA9pe()
	{
		return I8J6rXhqR2bnp2itMLeI == null;
	}
}
