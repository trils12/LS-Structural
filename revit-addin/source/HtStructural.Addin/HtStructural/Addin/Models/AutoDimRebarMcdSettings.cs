using System.Collections.Generic;
using System.IO;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Models;

public class AutoDimRebarMcdSettings
{
	internal static object QS68m1h4seamC7YfAXro;

	public string SelectedDimensionTypeName { get; set; }

	public double DimOffsetL1 { get; set; } = 410.0;

	public double DimOffsetL2 { get; set; } = 820.0;

	public double DimOffsetL3 { get; set; } = 1200.0;

	public double BeamHeightDimOffsetXMM { get; set; } = 600.0;

	public bool SkipMidZoneStirrups { get; set; } = true;

	public bool IsCreateDim { get; set; } = true;

	public bool IsCreateTagMainRebar { get; set; } = true;

	public bool IsCreateTagExtraRebar { get; set; } = true;

	public bool IsCreateTagStirrup { get; set; } = true;

	public bool IsCreateBreakLine { get; set; } = true;

	public bool IsCreateSpotElevation { get; set; } = true;

	public bool IsUseManualGeometry { get; set; }

	public string SelectedTagTypeName { get; set; }

	public string SelectedTagTypeName_Right { get; set; }

	public string SelectedStirrupTagTypeName { get; set; }

	public double TagOffsetX_Left { get; set; } = 800.0;

	public double TagOffsetX_Mid { get; set; } = 150.0;

	public double TagOffsetX_Right { get; set; } = -800.0;

	public double SideBarTagOffsetY { get; set; } = 50.0;

	public double TagShoulderLength { get; set; } = 300.0;

	public double StirrupTagOffsetX { get; set; }

	public double StirrupTagOffsetY { get; set; } = 350.0;

	public double MainTopOffsetY { get; set; } = 200.0;

	public double MainBottomOffsetY { get; set; } = 200.0;

	public double ExtraTopOffsetY { get; set; } = 280.0;

	public double ExtraBottomOffsetY { get; set; } = 280.0;

	public double SameLayerExtraTopOffsetY { get; set; } = 350.0;

	public double SameLayerExtraBottomOffsetY { get; set; } = 350.0;

	public string SelectedBreakLineTypeName { get; set; }

	public double BreakLineOffsetMM { get; set; } = 200.0;

	public string SelectedSpotElevationTypeName { get; set; }

	public double SpotElevationOffsetXMM { get; set; } = -500.0;

	public bool IsCreateRebarEndSymbol { get; set; } = true;

	public double RebarEndLineLengthMM { get; set; } = 50.0;

	public string SelectedRebarEndLineStyleName { get; set; }

	public string SelectedSectionTypeName { get; set; }

	public bool IsCompareGeometry { get; set; } = true;

	public bool IsCompareMainRebar { get; set; } = true;

	public bool IsCompareExtraRebar { get; set; } = true;

	public bool IsCompareStirrup { get; set; } = true;

	public bool IsCompareRebarNumber { get; set; } = true;

	public bool IsForceAllSections { get; set; } = true;

	public double SectionRatio1 { get; set; } = 0.12;

	public double SectionRatio2 { get; set; } = 0.5;

	public double SectionRatio3 { get; set; } = 0.88;

	public bool IsMcnUseColumnSpan { get; set; } = true;

	public bool IsMcnUseFoundationSpan { get; set; }

	public bool UseSectionDistanceMode { get; set; }

	public double SectionDistanceLeftMM { get; set; } = 350.0;

	public double SectionDistanceRightMM { get; set; } = 350.0;

	public double SectionCropOffsetTop { get; set; } = 600.0;

	public double SectionCropOffsetBottom { get; set; } = 600.0;

	public double SectionCropOffsetSide { get; set; } = 600.0;

	public double SectionFarClipOffset { get; set; } = 500.0;

	public bool IsPlaceOnSheet { get; set; } = true;

	public bool IsAutoDetectSheet { get; set; } = true;

	public string SelectedSheetName { get; set; }

	public string SelectedViewportTypeName { get; set; }

	public string SelectedMcdViewportTypeName { get; set; }

	public double ViewportLabelOffsetMM { get; set; } = 30.0;

	public string SelectedMcdViewTypeName { get; set; }

	public string SelectedMcdViewTemplateName { get; set; } = "<None>";

	public string SelectedMcnViewTemplateName { get; set; } = "<None>";

	public string McdNamingRule { get; set; } = "CHI TIẾT DẦM {Mark}";

	public bool IsCreateMcnWithTag { get; set; }

	public string SelectedMcnDimensionTypeName { get; set; }

	public string SelectedMcnTagTypeName { get; set; }

	public string SelectedSingleRebarTagTypeName { get; set; }

	public string SelectedMcnStirrupTagTypeName { get; set; }

	public string SelectedLeftStirrupTagTypeName { get; set; }

	public string SelectedMultiRebarTagTypeName { get; set; }

	public string SelectedMcnBreakLineTypeName { get; set; }

	public string SelectedMcnSpotElevationTypeName { get; set; }

	public double McnBreakLineOffsetMM { get; set; } = 50.0;

	public bool IsCreateMcnDim { get; set; } = true;

	public bool IsCreateMcnMainTag { get; set; } = true;

	public bool IsCreateMcnStirrupTag { get; set; } = true;

	public bool IsCreateMcnSideTag { get; set; } = true;

	public bool IsCreateMcnSpotElevation { get; set; } = true;

	public bool IsCreateMcnBreakLine { get; set; } = true;

	public double McnDimOffsetYMM { get; set; } = 250.0;

	public double McnMainTagOffsetXMM { get; set; } = 250.0;

	public double McnStirrupTagOffsetXMM { get; set; } = 250.0;

	public double McnSideTagOffsetYMM { get; set; } = 200.0;

	public double McnSpotElevOffsetXMM { get; set; } = 150.0;

	public double McnSpotElevOffsetYMM { get; set; } = 150.0;

	public double McnBreakLineOffsetXMM { get; set; } = 100.0;

	public double McnBreakLineOffsetYMM { get; set; } = 100.0;

	public double TagOffsetMM { get; set; } = 250.0;

	public double TagHeightMM { get; set; } = 5.5;

	public double TagPaddingMM { get; set; } = 1.0;

	public double MaxDeviationMM { get; set; } = 12.0;

	public double RebarOffsetFactor { get; set; } = 1.5;

	public double OuterTagGapMM { get; set; } = 50.0;

	public double DimTagOffsetMM { get; set; } = 5.0;

	public double OuterTagSpacingMM { get; set; } = 4.0;

	public string SelectedMcnConfigName { get; set; } = "Default";

	public bool IsShowSupportSelection { get; set; }

	public bool IsPriorityFoundationSupport { get; set; }

	public bool IsSupportColumn { get; set; } = true;

	public bool IsSupportFoundation { get; set; } = true;

	public bool IsSupportBeam { get; set; } = true;

	public List<string> SelectedFoundationTypes { get; set; } = new List<string>();

	public static AutoDimRebarMcdSettings Load(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<AutoDimRebarMcdSettings>(File.ReadAllText(path)) ?? new AutoDimRebarMcdSettings();
			}
		}
		catch
		{
		}
		return new AutoDimRebarMcdSettings();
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
			File.WriteAllText(path, contents);
		}
		catch
		{
		}
	}

	internal static bool GhGVt4h4HtAd2ed4pOhi()
	{
		return QS68m1h4seamC7YfAXro == null;
	}
}
