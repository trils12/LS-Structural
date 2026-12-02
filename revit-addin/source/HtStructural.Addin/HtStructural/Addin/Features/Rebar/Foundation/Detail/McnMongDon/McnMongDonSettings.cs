using System.IO;
using System.Text;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongDon;

public class McnMongDonSettings
{
	private static object V4Mk7uQV8H3X4V7E69qZ;

	public int ActiveMainTabIndex { get; set; }

	public int PreviewModeIndex { get; set; }

	public int DrawingScale { get; set; } = 25;

	public bool IncludeRebarSchedule { get; set; }

	public string BottomXDia { get; set; } = "Ø10";

	public double BottomXSpacing { get; set; } = 150.0;

	public double BottomXHookMm { get; set; } = 150.0;

	public string BottomYDia { get; set; } = "Ø10";

	public double BottomYSpacing { get; set; } = 150.0;

	public double BottomYHookMm { get; set; } = 150.0;

	public int ColBarsCountB { get; set; } = 2;

	public int ColBarsCountH { get; set; } = 2;

	public int ColBarCount { get; set; } = 4;

	public string ColBarDia { get; set; } = "Ø18";

	public double ColHookLengthMm { get; set; } = 200.0;

	public bool IsStaggeredColStarter { get; set; } = true;

	public double ColLapFactorD { get; set; } = 40.0;

	public string ColStirrupDia { get; set; } = "Ø6";

	public double ColStirrupSpacing { get; set; } = 150.0;

	public double CoverMm { get; set; } = 50.0;

	public double ColOffsetXMm { get; set; }

	public double ColOffsetYMm { get; set; }

	public double SectionCutOffsetMm { get; set; }

	public double Section22CutOffsetMm { get; set; }

	public double Section11FarClipMm { get; set; } = 900.0;

	public double Section22FarClipMm { get; set; } = 900.0;

	public bool IsSectionHorizontal { get; set; } = true;

	public bool FlipSectionDirection { get; set; }

	public bool FlipSection22Direction { get; set; }

	public double LeanConcreteOffsetMm { get; set; } = 100.0;

	public bool ShowPlanLeanConcreteHatch { get; set; } = true;

	public bool ShowPlanChamferLines { get; set; } = true;

	public bool ShowPlanColumnHatch { get; set; } = true;

	public bool ShowPlanRebarCallouts { get; set; } = true;

	public bool ShowPlanSectionSymbol { get; set; } = true;

	public bool ShowPlanGrids { get; set; } = true;

	public bool ShowPlanDimLayer1 { get; set; } = true;

	public bool ShowPlanDimLayer2 { get; set; } = true;

	public bool ShowPlanDimLayer3 { get; set; } = true;

	public double PlanDimOffsetMm { get; set; } = 220.0;

	public double PlanDimRowStepMm { get; set; } = 140.0;

	public double LeanConcreteThickMm { get; set; } = 100.0;

	public double BaseRectH1Mm { get; set; } = 250.0;

	public double ChamferH2Mm { get; set; } = 250.0;

	public double NeckStepOffsetMm { get; set; } = 50.0;

	public double NeckHeightMm { get; set; } = 550.0;

	public string GroundBeamName { get; set; } = "GC-1";

	public string GroundBeamSizeText { get; set; } = "22x22";

	public double GroundBeamBelowGradeMm { get; set; } = 250.0;

	public double GroundBeamAboveGradeMm { get; set; } = 200.0;

	public double ColumnStubHeightMm { get; set; } = 700.0;

	public bool ShowNaturalGroundLine { get; set; } = true;

	public string NaturalGroundLabel { get; set; } = "MẶT ĐẤT TỰ NHIÊN";

	public string LeanConcreteNoteLabel { get; set; } = "BÊ TÔNG LÓT";

	public bool ShowSectionElevations { get; set; } = true;

	public string ElevationZeroText { get; set; } = "+0.000";

	public string ElevationGroundText { get; set; } = "-0.200";

	public string ElevationNeckTopText { get; set; } = "-1.000";

	public string ElevationFootingBottomText { get; set; } = "-1.500";

	public bool ShowSectionCombLeader { get; set; } = true;

	public bool ShowSection11 { get; set; } = true;

	public bool ShowSection22 { get; set; } = true;

	public bool ShowSectionAA { get; set; } = true;

	public double ColumnSectionAACutOffsetMm { get; set; } = 450.0;

	public double SectionDimOffsetMm { get; set; } = 220.0;

	public double SectionDimRowStepMm { get; set; } = 140.0;

	public string SelectedDimTypeName { get; set; } = "BS - Linear 2.0mm F-0.8 Arial";

	public double DimOffsetHeight { get; set; } = 250.0;

	public double DimOffsetBottom { get; set; } = 300.0;

	public bool IsCreateDimHeight { get; set; } = true;

	public bool IsCreateDimBottom { get; set; } = true;

	public bool IsCreateSpotElevation { get; set; } = true;

	public string SelectedSpotElevationTypeName { get; set; } = "BS-2-Cao độ mặt đứng";

	public double ElevationOffsetX { get; set; } = 300.0;

	public bool IsTagTopRebar { get; set; } = true;

	public bool IsTagBottomRebar { get; set; } = true;

	public bool IsTagSideRebar { get; set; } = true;

	public bool IsTagVerticalRebar { get; set; } = true;

	public string SelectedMainTagTypeName { get; set; } = "A3_P_RT_DK&KC_BOT";

	public string SelectedSideTagTypeName { get; set; } = "A3_P_RT_SL&DK_BOT";

	public string SelectedVerticalTagTypeName { get; set; } = "A3_P_RT_SL&DK_BOT";

	public double TagOffsetX { get; set; } = 250.0;

	public double TagStepY { get; set; } = 100.0;

	public double TagTopParallelOffsetY { get; set; } = 100.0;

	public double TagTopDotOffsetY { get; set; } = -80.0;

	public double TagBotParallelOffsetY { get; set; } = 100.0;

	public double TagBotDotOffsetY { get; set; } = -80.0;

	public double TagSideOffsetY { get; set; }

	public double TagVerticalOffsetY { get; set; }

	public double TagVerticalOffsetX { get; set; } = 200.0;

	public string TopLayerComment { get; set; } = "Thép lớp trên";

	public string BottomLayerComment { get; set; } = "Thép lớp dưới";

	public string SideHorizontalLayerComment { get; set; } = "Thép hông ngang";

	public string SideVerticalLayerComment { get; set; } = "Thép hông đứng";

	public string ConstructionLayerComment { get; set; } = "Thép cấu tạo";

	public bool IsCreateBreakLine { get; set; } = true;

	public string BreakLineFamilyName { get; set; } = "@BS-Break Line _Nhieu ty le";

	public string BreakLineFamilyTypeName { get; set; }

	public double BreakLineColumnOffset { get; set; } = 100.0;

	public double BreakLineBeamOffset { get; set; } = 100.0;

	public string SelectedFoundationTypeName { get; set; }

	public string SelectedRevitPlanFamilyTypeName { get; set; } = "";

	public string SelectedRevitSectionFamilyTypeName { get; set; } = "";

	public string SelectedRevitColumnSectionFamilyTypeName { get; set; } = "";

	public string SelectedRevitPlanViewTemplateName { get; set; } = "<Không áp dụng>";

	public string SelectedRevitSectionViewTemplateName { get; set; } = "<Không áp dụng>";

	public string SelectedRevitColumnSectionViewTemplateName { get; set; } = "";

	public string SelectedBdTypeName { get; set; } = "";

	public double PlanBdOffsetFromEdgeMm { get; set; } = 150.0;

	public bool CleanupTags { get; set; } = true;

	public bool CleanupDimensions { get; set; } = true;

	public bool CleanupDetailLines { get; set; } = true;

	public bool CleanupDetailComponents { get; set; } = true;

	public static McnMongDonSettings Load(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<McnMongDonSettings>(File.ReadAllText(path, Encoding.UTF8)) ?? new McnMongDonSettings();
			}
		}
		catch
		{
		}
		return new McnMongDonSettings();
	}

	public void Save(string path)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(path);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string contents = JsonSerializerHelper.McUnYeWLV6q(this);
			File.WriteAllText(path, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch
		{
		}
	}

	internal static bool z12nibQV5tTitaVmmg4H()
	{
		return V4Mk7uQV8H3X4V7E69qZ == null;
	}
}
