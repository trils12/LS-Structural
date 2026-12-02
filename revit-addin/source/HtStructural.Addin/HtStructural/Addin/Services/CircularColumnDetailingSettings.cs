namespace HtStructural.Addin.Services;

public class CircularColumnDetailingSettings
{
	private static object trE0cowHgKucNUbf0ost;

	public string ConfigFolderPath { get; set; } = "";

	public bool IsAutoLoadConfig { get; set; }

	public double Cover { get; set; } = 25.0;

	public double LapLengthMultiplier { get; set; } = 40.0;

	public double StirrupOffset { get; set; } = 50.0;

	public bool EnableBeamJointStirrups { get; set; }

	public bool IncludeBeamJointStirrups { get; set; }

	public double SupportZoneDivisor { get; set; } = 4.0;

	public int StirrupZoneRounding { get; set; } = 50;

	public double FoundationHeight { get; set; } = 700.0;

	public double DowelHorizontalBend { get; set; } = 300.0;

	public bool ReverseFoundationDowelBend { get; set; }

	public bool SeparateFoundationDowels { get; set; }

	public double TopAnchorLength { get; set; } = 300.0;

	public double CutRebarLapMultiplier { get; set; } = 30.0;

	public double CutRebarBendMultiplier { get; set; } = 12.0;

	public double SectionOffsetThreshold { get; set; } = 51.0;

	public bool EnableSoleSplicing { get; set; }

	public double SpliceGap { get; set; } = 1000.0;

	public bool UseSpliceGapAuto { get; set; } = true;

	public bool EnableSpliceCrank { get; set; }

	public bool GroupRebarPerColumn { get; set; }

	public double SpliceCrankOffsetMultiplier { get; set; } = 1.0;

	public double SpliceCrankSlope { get; set; } = 6.0;

	public int SpiralBaseFinishingTurns { get; set; } = 1;

	public int SpiralTopFinishingTurns { get; set; } = 1;

	public bool UseSpiralStirrups { get; set; }

	public string CircularStirrupShapeName { get; set; } = "";

	public string SpiralStirrupShapeName { get; set; } = "";

	public bool EnableAutoPartition { get; set; } = true;

	public string SelectedLevelParameter { get; set; } = "Comments";

	public string SelectedQuantityParameter { get; set; } = "Comments";

	public string SelectedLayerParameter { get; set; } = "Partition";

	public string ConcreteGrade { get; set; } = "B25";

	public string MainSteelGrade { get; set; } = "CB400-V";

	public string StirrupSteelGrade { get; set; } = "CB300-T";

	public double McdScale { get; set; }

	public double McnScale { get; set; } = 20.0;

	public bool ShowTitleBlock { get; set; } = true;

	public bool ShowMcd { get; set; } = true;

	public bool ShowMcn { get; set; } = true;

	public bool ShowExplodedBars { get; set; } = true;

	public bool ShowSchedule { get; set; } = true;

	public bool ShowConcreteBoq { get; set; } = true;

	public bool ShowLinkArrows { get; set; } = true;

	public bool MergeIdenticalStoryMcns { get; set; }

	public int RoundingStepMm { get; set; } = 10;

	public bool DrawRepresentativeOnly { get; set; }

	internal static bool Dytko6wHauo2cw6T6Zrn()
	{
		return trE0cowHgKucNUbf0ost == null;
	}
}
