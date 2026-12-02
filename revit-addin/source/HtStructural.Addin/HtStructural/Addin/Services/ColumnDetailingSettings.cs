using System.Collections.Generic;
using HtStructural.Addin.Models;

namespace HtStructural.Addin.Services;

public class ColumnDetailingSettings
{
	private static object vt9wgVwUiCAEUR1EUZAm;

	public double ConcreteCover { get; set; } = 25.0;

	public double LapLengthMultiplier { get; set; } = 40.0;

	public double StirrupOffset { get; set; } = 50.0;

	public double SupportZoneDivisor { get; set; } = 4.0;

	public double CutRebarLapMultiplier { get; set; } = 30.0;

	public double CutRebarBendMultiplier { get; set; } = 30.0;

	public double SectionOffsetThreshold { get; set; } = 51.0;

	public double TopAnchorLength { get; set; } = 300.0;

	public double DowelHorizontalBend { get; set; } = 400.0;

	public bool ReverseFoundationDowelBend { get; set; }

	public bool SeparateFoundationDowels { get; set; }

	public bool EnableFoundationDowelStirrup { get; set; }

	public FoundationDowelStirrupMode FoundationDowelStirrupMode { get; set; }

	public int FoundationDowelStirrupCount { get; set; } = 3;

	public double FoundationDowelStirrupSpacing { get; set; } = 300.0;

	public double SpliceGap { get; set; } = 100.0;

	public bool UseSpliceGapAuto { get; set; }

	public bool IsAutoLoadConfig { get; set; }

	public bool EnableSoleSplicing { get; set; } = true;

	public bool EnableAutoPartition { get; set; } = true;

	public string SelectedLevelParameter { get; set; } = "Comments";

	public string SelectedQuantityParameter { get; set; } = "";

	public string VerticalNamingRule { get; set; } = "CHI TIẾT CỘT {mark}";

	public string HorizontalNamingRule { get; set; } = "{mark}_MCN";

	public double DrawingCropOffsetMm { get; set; } = 200.0;

	public double DrawingDimOffsetMm { get; set; } = 150.0;

	public string SelectedAutoMcdConfig { get; set; } = "Default";

	public string SelectedAutoMcnConfig { get; set; } = "Default";

	public string ConfigFolderPath { get; set; } = "";

	public string StructuralHookCLink { get; set; } = "";

	public string StructuralHookClosed { get; set; } = "";

	public bool EnableBeamJointStirrups { get; set; }

	public bool EnableSpliceCrank { get; set; }

	public double SpliceCrankOffsetMultiplier { get; set; } = 1.0;

	public double SpliceCrankSlope { get; set; } = 6.0;

	public bool GroupRebarPerColumn { get; set; }

	public List<ColumnRebarSideRule> RebarSideRules { get; set; } = new List<ColumnRebarSideRule>();

	public ColumnDetailingSettings()
	{
		RebarSideRules = new List<ColumnRebarSideRule>
		{
			new ColumnRebarSideRule
			{
				MaxSideValue = 300.0,
				RebarCount = 2,
				Diameter = "D16"
			},
			new ColumnRebarSideRule
			{
				MaxSideValue = 500.0,
				RebarCount = 3,
				Diameter = "D18"
			},
			new ColumnRebarSideRule
			{
				MaxSideValue = 700.0,
				RebarCount = 4,
				Diameter = "D20"
			},
			new ColumnRebarSideRule
			{
				MaxSideValue = 9999.0,
				RebarCount = 5,
				Diameter = "D22"
			}
		};
	}

	internal static bool s7p4DBwUeMZMoEynXmnF()
	{
		return vt9wgVwUiCAEUR1EUZAm == null;
	}
}
