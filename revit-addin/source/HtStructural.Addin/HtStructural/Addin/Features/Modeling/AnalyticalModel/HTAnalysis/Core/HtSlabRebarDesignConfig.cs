using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class HtSlabRebarDesignConfig
{
	internal static object LemjDd6ABgFNyq3iVEuH;

	public double CoverTop { get; set; } = 20.0;

	public double CoverBot { get; set; } = 20.0;

	public List<int> SelectedBotDiameters { get; set; } = new List<int> { 8, 10 };

	public List<int> SelectedBotSpacings { get; set; } = new List<int> { 120, 150, 200 };

	public List<int> SelectedTopDiameters { get; set; } = new List<int> { 10, 12 };

	public List<int> SelectedTopSpacings { get; set; } = new List<int> { 100, 120, 150 };

	public int BotDiameter { get; set; } = 10;

	public int BotSpacing { get; set; } = 150;

	public bool AutoBotRebar { get; set; } = true;

	public int TopDiameter { get; set; } = 10;

	public int TopSpacing { get; set; } = 150;

	public bool AutoTopRebar { get; set; } = true;

	public double MinSafetyFactor { get; set; } = 1.05;

	internal static bool AvsgoO6AGMtNB2LxQ14R()
	{
		return LemjDd6ABgFNyq3iVEuH == null;
	}
}
