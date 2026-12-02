using System.IO;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Models;

public class McdMongBangSettings
{
	internal static object NV5u10hFSbVpvNeraNDq;

	public bool IsAutoStacking { get; set; } = true;

	public double ModelGapPaper { get; set; } = 2.5;

	public double ModelTextHeightPaper { get; set; } = 5.5;

	public double ModelDimGapPaper { get; set; } = 6.5;

	public double ModelDimOffsetPaper { get; set; } = 3.0;

	public double TagElbowLengthPaper { get; set; } = 12.0;

	public double CutLengthPaper { get; set; } = 1.75;

	public double SupportTagOffsetRealMM { get; set; } = 300.0;

	public bool IsCreateDim { get; set; } = true;

	public bool IsCreateTagMainRebar { get; set; } = true;

	public bool IsCreateTagExtraRebar { get; set; } = true;

	public bool IsCreateTagStirrup { get; set; } = true;

	public bool IsCreateSpotElevation { get; set; } = true;

	public bool IsCreateBreakLine { get; set; } = true;

	public string SelectedDimensionTypeName { get; set; }

	public double DimOffsetL1 { get; set; } = 410.0;

	public double DimOffsetL2 { get; set; } = 820.0;

	public double DimOffsetL3 { get; set; } = 1200.0;

	public double FoundationHeightDimOffsetXMM { get; set; } = 600.0;

	public bool SkipMidZoneStirrups { get; set; } = true;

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

	public double SectionRatio1 { get; set; } = 0.25;

	public double SectionRatio2 { get; set; } = 0.5;

	public double SectionRatio3 { get; set; } = 0.75;

	public bool UseSectionDistanceMode { get; set; }

	public double SectionDistanceLeftMM { get; set; } = 500.0;

	public double SectionDistanceRightMM { get; set; } = 500.0;

	public double SectionCropOffsetTop { get; set; } = 150.0;

	public double SectionCropOffsetBottom { get; set; } = 150.0;

	public double SectionCropOffsetSide { get; set; } = 150.0;

	public double SectionFarClipOffset { get; set; } = 250.0;

	public bool IsPlaceOnSheet { get; set; } = true;

	public bool IsAutoDetectSheet { get; set; } = true;

	public string SelectedSheetName { get; set; }

	public string SelectedViewportTypeName { get; set; }

	public double ViewportLabelOffsetMM { get; set; } = 30.0;

	public bool IsCreateMcnWithTag { get; set; }

	public string SelectedMcnConfigName { get; set; } = "MB";

	public bool IsShowSupportSelection { get; set; }

	public bool IsPriorityFoundationSupport { get; set; }

	public static McdMongBangSettings Load(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<McdMongBangSettings>(File.ReadAllText(path)) ?? new McdMongBangSettings();
			}
		}
		catch
		{
		}
		return new McdMongBangSettings();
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

	internal static bool lIeX4shFW14KZQN4CRwk()
	{
		return NV5u10hFSbVpvNeraNDq == null;
	}
}
