using System.Collections.Generic;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

namespace HtStructural.Addin.Services;

public class BeamDetailingSettings
{
	internal static object sqfFduwHSZSsudfXEpN3;

	public double ConcreteCover { get; set; } = 25.0;

	public double TopAnchorMultiplier { get; set; } = 40.0;

	public double BottomAnchorMultiplier { get; set; } = 25.0;

	public double LayerSpacing { get; set; } = 40.0;

	public double TopAddEdgeOffset { get; set; } = 40.0;

	public double SupportReinforcementDivisor { get; set; } = 4.0;

	public double MidspanReinforcementDivisor { get; set; } = 6.0;

	public bool ExtendTopAddAtConsol { get; set; }

	public double StirrupOffset { get; set; } = 50.0;

	public double SupportZoneDivisor { get; set; } = 4.0;

	public double SupportRounding { get; set; } = 50.0;

	public string ClosedStirrupHook { get; set; } = "";

	public string OpenStirrupHook { get; set; } = "";

	public string QuickTopMainDiameter { get; set; } = "D16";

	public int QuickTopMainQuantity { get; set; } = 2;

	public string QuickBottomMainDiameter { get; set; } = "D16";

	public int QuickBottomMainQuantity { get; set; } = 2;

	public bool QuickIsTopMainL1 { get; set; } = true;

	public string QuickTopMainL1Diameter { get; set; } = "D20";

	public int QuickTopMainL1Quantity { get; set; } = 4;

	public bool QuickIsTopMainL2 { get; set; }

	public string QuickTopMainL2Diameter { get; set; } = "D20";

	public int QuickTopMainL2Quantity { get; set; } = 4;

	public bool QuickIsTopMainL3 { get; set; }

	public string QuickTopMainL3Diameter { get; set; } = "D20";

	public int QuickTopMainL3Quantity { get; set; } = 4;

	public bool QuickIsBottomMainL1 { get; set; } = true;

	public string QuickBottomMainL1Diameter { get; set; } = "D20";

	public int QuickBottomMainL1Quantity { get; set; } = 4;

	public bool QuickIsBottomMainL2 { get; set; }

	public string QuickBottomMainL2Diameter { get; set; } = "D20";

	public int QuickBottomMainL2Quantity { get; set; } = 4;

	public bool QuickIsBottomMainL3 { get; set; }

	public string QuickBottomMainL3Diameter { get; set; } = "D20";

	public int QuickBottomMainL3Quantity { get; set; } = 4;

	public bool QuickApplyTopMain { get; set; } = true;

	public bool QuickApplyBottomMain { get; set; } = true;

	public bool QuickApplyTopAdd { get; set; } = true;

	public bool QuickApplyBottomAdd { get; set; } = true;

	public bool QuickIsTopAddL1 { get; set; } = true;

	public string QuickTopAddL1Diameter { get; set; } = "D16";

	public int QuickTopAddL1Quantity { get; set; } = 2;

	public bool QuickIsTopAddL2 { get; set; }

	public string QuickTopAddL2Diameter { get; set; } = "D16";

	public int QuickTopAddL2Quantity { get; set; } = 2;

	public bool QuickIsBottomAddL1 { get; set; } = true;

	public string QuickBottomAddL1Diameter { get; set; } = "D16";

	public int QuickBottomAddL1Quantity { get; set; } = 2;

	public bool QuickIsBottomAddL2 { get; set; }

	public string QuickBottomAddL2Diameter { get; set; } = "D16";

	public int QuickBottomAddL2Quantity { get; set; } = 2;

	public string QuickTopAddDiameter { get; set; } = "D16";

	public int QuickTopAddQuantity { get; set; } = 1;

	public string QuickBottomAddDiameter { get; set; } = "D16";

	public int QuickBottomAddQuantity { get; set; } = 1;

	public bool QuickApplyStirrup { get; set; } = true;

	public bool QuickAddRebarLimitMethod { get; set; } = true;

	public double QuickAddRebarLimit { get; set; } = 2000.0;

	public string QuickStirrupDiameter { get; set; } = "D6";

	public string QuickStirrupHook { get; set; }

	public int QuickStirrupDistribution { get; set; } = 1;

	public double QuickStirrupSpacingSupport { get; set; } = 100.0;

	public double QuickStirrupSpacingCenter { get; set; } = 200.0;

	public bool QuickStirrupSmartMethod { get; set; } = true;

	public double QuickStirrupSmartLimit { get; set; } = 2000.0;

	public double QuickStirrupSmartSpacing { get; set; } = 150.0;

	public double MinBendLength { get; set; } = 150.0;

	public bool AnchorAtBeamHeight { get; set; }

	public bool ForceBottomBendHook { get; set; }

	public double BottomBendLength { get; set; } = 200.0;

	public int AnchorMatrixDefaultVersion { get; set; }

	public bool TopColExtend { get; set; }

	public bool TopColHook { get; set; }

	public bool TopColStraight { get; set; } = true;

	public bool TopWallExtend { get; set; }

	public bool TopWallHook { get; set; }

	public bool TopWallStraight { get; set; } = true;

	public bool TopBeamExtend { get; set; }

	public bool TopBeamHook { get; set; }

	public bool TopBeamStraight { get; set; } = true;

	public bool TopFoundExtend { get; set; }

	public bool TopFoundHook { get; set; }

	public bool TopFoundStraight { get; set; } = true;

	public bool BotColExtend { get; set; }

	public bool BotColHook { get; set; }

	public bool BotColStraight { get; set; } = true;

	public bool BotWallExtend { get; set; }

	public bool BotWallHook { get; set; }

	public bool BotWallStraight { get; set; } = true;

	public bool BotBeamExtend { get; set; }

	public bool BotBeamHook { get; set; }

	public bool BotBeamStraight { get; set; } = true;

	public bool BotFoundExtend { get; set; }

	public bool BotFoundHook { get; set; }

	public bool BotFoundStraight { get; set; } = true;

	public bool AddColExtend { get; set; }

	public bool AddColHook { get; set; }

	public bool AddColStraight { get; set; } = true;

	public bool AddWallExtend { get; set; }

	public bool AddWallHook { get; set; }

	public bool AddWallStraight { get; set; } = true;

	public bool AddBeamExtend { get; set; }

	public bool AddBeamHook { get; set; }

	public bool AddBeamStraight { get; set; } = true;

	public bool AddFoundExtend { get; set; }

	public bool AddFoundHook { get; set; }

	public bool AddFoundStraight { get; set; } = true;

	public double CustomOuterLengthMm { get; set; }

	public bool IsSpanReversed { get; set; }

	public bool EnableHangerStirrups { get; set; } = true;

	public int HangerStirrupCount { get; set; } = 5;

	public double HangerStirrupSpacing { get; set; } = 50.0;

	public double HangerStirrupOffset { get; set; } = 50.0;

	public bool EnableDiagonalBars { get; set; } = true;

	public double DiagonalBarAngle { get; set; } = 45.0;

	public double DiagonalBarBottomMultiplier { get; set; } = 30.0;

	public double DiagonalBarTopMultiplier { get; set; } = 35.0;

	public string DirectionXText { get; set; } = "X";

	public string DirectionYText { get; set; } = "Y";

	public string DirectionOtherText { get; set; } = "Other";

	public string SelectedDirectionParameter { get; set; } = "HT_REBAR_DIRECTION";

	public string ConfigFolderPath { get; set; } = "";

	public string QuickLayoutConfigFolderPath { get; set; } = "";

	public bool GroupRebar { get; set; }

	public string GroupRebarPrefix { get; set; } = "Rebar";

	public string GroupRebarPattern { get; set; } = "{Prefix}_{Level}_{Mark}";

	public List<StoryMapItem> StoryMappings { get; set; } = new List<StoryMapItem>();

	public void EnsureAnchorMatrixDefaultVersion()
	{
		if (AnchorMatrixDefaultVersion < 2)
		{
			AnchorMatrixDefaultVersion = 2;
			ResetAnchorMatrixToAutoLa();
		}
	}

	public void ResetAnchorMatrixToAutoLa()
	{
		TopColExtend = false;
		TopColHook = false;
		TopColStraight = true;
		TopWallExtend = false;
		TopWallHook = false;
		TopWallStraight = true;
		TopBeamExtend = false;
		TopBeamHook = false;
		TopBeamStraight = true;
		TopFoundExtend = false;
		TopFoundHook = false;
		TopFoundStraight = true;
		BotColExtend = false;
		BotColHook = false;
		BotColStraight = true;
		BotWallExtend = false;
		BotWallHook = false;
		BotWallStraight = true;
		BotBeamExtend = false;
		BotBeamHook = false;
		BotBeamStraight = true;
		BotFoundExtend = false;
		BotFoundHook = false;
		BotFoundStraight = true;
		AddColExtend = false;
		AddColHook = false;
		AddColStraight = true;
		AddWallExtend = false;
		AddWallHook = false;
		AddWallStraight = true;
		AddBeamExtend = false;
		AddBeamHook = false;
		AddBeamStraight = true;
		AddFoundExtend = false;
		AddFoundHook = false;
		AddFoundStraight = true;
	}

	internal static bool iktakmwHWKBoFmQpqZTo()
	{
		return sqfFduwHSZSsudfXEpN3 == null;
	}
}
