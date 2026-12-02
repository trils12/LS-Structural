using System.Collections.Generic;

namespace HtStructural.Addin.Windows;

public class FloorFilterLegendConfig
{
	internal static object oHPuEHhq3bTvrU517nVM;

	public string Name { get; set; } = "Default";

	public bool GroupIgnoreLevel { get; set; }

	public string FilterNameTpl { get; set; } = "{Type} - {Level} - {Offset}mm";

	public string LegendNameTpl { get; set; } = "Legend - Hatch Sàn";

	public double LegendBoxWidth { get; set; } = 150.0;

	public double LegendBoxHeight { get; set; } = 50.0;

	public double LegendBoxSpacing { get; set; } = 50.0;

	public string SelectedTextStyleName { get; set; } = "";

	public double LegendTextDistance { get; set; } = 20.0;

	public int LegendViewScale { get; set; } = 10;

	public bool ApplyActiveView { get; set; } = true;

	public bool ApplyToView { get; set; }

	public string SelectedTargetViewName { get; set; } = "";

	public bool ApplyViewTemplate { get; set; }

	public string SelectedViewTemplateName { get; set; } = "";

	public bool CreateLegend { get; set; } = true;

	public string SelectedLegendViewName { get; set; } = "";

	public List<FloorHatchMappingConfig> Mappings { get; set; } = new List<FloorHatchMappingConfig>();

	internal static bool g7JwTPhqZGMYijfNqKAi()
	{
		return oHPuEHhq3bTvrU517nVM == null;
	}
}
