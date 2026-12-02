using System;
using System.IO;
using System.Text;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.Rebar.Slab.FloorRebar;

public class FloorRebarSettings
{
	private static readonly string SettingsDirectory;

	private static readonly string SettingsFilePath;

	internal static object DSNKR9QibnlJ2rVc2g9J;

	public int SelectedHostModeIndex { get; set; }

	public int SelectedOptionIndex { get; set; }

	public string MainDiameter { get; set; } = "10";

	public double MainSpacing { get; set; } = 150.0;

	public bool UseVaryingConstraints { get; set; }

	public bool DrawDistributionBar { get; set; } = true;

	public string DistDiameter { get; set; } = "8";

	public double DistSpacing { get; set; } = 200.0;

	public double Cover { get; set; } = 25.0;

	public int LayerIndex { get; set; }

	public double RoundingIncrement { get; set; } = 50.0;

	public double TagDistance2Layer { get; set; } = 500.0;

	public double TagOffsetX { get; set; }

	public double TagOffsetY { get; set; }

	public double? TagDistance2Layer_0 { get; set; }

	public double? TagOffsetX_0 { get; set; }

	public double? TagOffsetY_0 { get; set; }

	public double? TagDistance2Layer_1 { get; set; }

	public double? TagOffsetX_1 { get; set; }

	public double? TagOffsetY_1 { get; set; }

	public double? TagDistance2Layer_2 { get; set; }

	public double? TagOffsetX_2 { get; set; }

	public double? TagOffsetY_2 { get; set; }

	public double? TagDistance2Layer_3 { get; set; }

	public double? TagOffsetX_3 { get; set; }

	public double? TagOffsetY_3 { get; set; }

	public string SelectedLineStyle { get; set; } = "";

	public bool IsAutoDimL4Zones { get; set; } = true;

	public double DraftDimOffset { get; set; } = 300.0;

	public string HatDimensionTypeName { get; set; } = "";

	public bool IsSlantedMode { get; set; }

	public bool Is3PointDraftLine { get; set; }

	public double SlantedAxisX_X { get; set; } = 1.0;

	public double SlantedAxisX_Y { get; set; }

	public double SlantedAxisY_X { get; set; }

	public double SlantedAxisY_Y { get; set; } = 1.0;

	public double CoverEnd1Bottom { get; set; } = 25.0;

	public double CoverEnd2Bottom { get; set; } = 25.0;

	public bool IsHook180Bottom { get; set; }

	public bool IsCreateHook1Bottom { get; set; } = true;

	public double HookLength1Bottom { get; set; } = 200.0;

	public bool IsCreateHook2Bottom { get; set; } = true;

	public double HookLength2Bottom { get; set; } = 200.0;

	public double CoverEnd1Top { get; set; } = 25.0;

	public double CoverEnd2Top { get; set; } = 25.0;

	public bool IsHook180Top { get; set; }

	public bool IsCreateHook1Top { get; set; } = true;

	public double HookLength1Top { get; set; } = 200.0;

	public bool IsCreateHook2Top { get; set; } = true;

	public double HookLength2Top { get; set; } = 200.0;

	public bool IsSlabAnchorTop { get; set; }

	public bool BakIsCreateHook1Top { get; set; } = true;

	public bool BakIsCreateHook2Top { get; set; } = true;

	public double BakCoverEnd1Top { get; set; } = 25.0;

	public double BakCoverEnd2Top { get; set; } = 25.0;

	public double BakHookLength1Top { get; set; } = 200.0;

	public double BakHookLength2Top { get; set; } = 200.0;

	public string SlabBottomFamilyName { get; set; } = "HT_ThepSan_LopDuoi";

	public string SlabTopFamilyName { get; set; } = "HT_ThepSan_LopTren";

	public string SlabHatFamilyName { get; set; } = "HT_ThepSan_LopTren";

	public string Slab2LayerFamilyName { get; set; } = "HT_ThepSan_2Lop";

	public string WallFamilyName { get; set; } = "";

	public string Wall2FaceFamilyName { get; set; } = "";

	public string SlopedSlabFamilyName { get; set; } = "";

	public string SlopedSlab2LayerFamilyName { get; set; } = "";

	public string SlabRebarTagTypeName { get; set; } = "";

	public string SlabRebarTagFamilyName { get; set; } = "";

	public bool IsAutoTag { get; set; } = true;

	public bool UseBendingDetail2D { get; set; }

	public string BendingDetailTypeName { get; set; } = "";

	public string SpreadRegionFamilyName { get; set; } = "HT_ThepSan_RaiThep";

	public double BendingDetailTwoLayerSpacing { get; set; } = 500.0;

	public bool OverrideBendingDetailGraphics { get; set; } = true;

	public string BendingDetailBottomColor { get; set; } = "#00AEEF";

	public string BendingDetailTopColor { get; set; } = "#FF5A5F";

	public string BendingDetailHatColor { get; set; } = "#FF9800";

	public string BendingDetailBottomLinePattern { get; set; } = "";

	public string BendingDetailTopLinePattern { get; set; } = "";

	public string BendingDetailHatLinePattern { get; set; } = "";

	public static FloorRebarSettings Load()
	{
		try
		{
			if (File.Exists(SettingsFilePath))
			{
				FloorRebarSettings? obj = JsonSerializerHelper.cGBnYC0I6N9<FloorRebarSettings>(File.ReadAllText(SettingsFilePath, Encoding.UTF8)) ?? new FloorRebarSettings();
				obj.InitializeNulls();
				return obj;
			}
		}
		catch
		{
		}
		FloorRebarSettings floorRebarSettings = new FloorRebarSettings();
		floorRebarSettings.InitializeNulls();
		return floorRebarSettings;
	}

	private void InitializeNulls()
	{
		if (!TagDistance2Layer_0.HasValue)
		{
			TagDistance2Layer_0 = TagDistance2Layer;
		}
		if (!TagOffsetX_0.HasValue)
		{
			TagOffsetX_0 = TagOffsetX;
		}
		if (!TagOffsetY_0.HasValue)
		{
			TagOffsetY_0 = TagOffsetY;
		}
		if (!TagDistance2Layer_1.HasValue)
		{
			TagDistance2Layer_1 = TagDistance2Layer;
		}
		if (!TagOffsetX_1.HasValue)
		{
			TagOffsetX_1 = TagOffsetX;
		}
		if (!TagOffsetY_1.HasValue)
		{
			TagOffsetY_1 = TagOffsetY;
		}
		if (!TagDistance2Layer_2.HasValue)
		{
			TagDistance2Layer_2 = TagDistance2Layer;
		}
		if (!TagOffsetX_2.HasValue)
		{
			TagOffsetX_2 = TagOffsetX;
		}
		if (!TagOffsetY_2.HasValue)
		{
			TagOffsetY_2 = TagOffsetY;
		}
		if (!TagDistance2Layer_3.HasValue)
		{
			TagDistance2Layer_3 = TagDistance2Layer;
		}
		if (!TagOffsetX_3.HasValue)
		{
			TagOffsetX_3 = TagOffsetX;
		}
		if (!TagOffsetY_3.HasValue)
		{
			TagOffsetY_3 = TagOffsetY;
		}
	}

	public void Save()
	{
		try
		{
			Directory.CreateDirectory(SettingsDirectory);
			string contents = JsonSerializerHelper.McUnYeWLV6q(this);
			File.WriteAllText(SettingsFilePath, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch
		{
		}
	}

	static FloorRebarSettings()
	{
		SettingsDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Settings");
		SettingsFilePath = Path.Combine(SettingsDirectory, "FloorRebarSettings.json");
	}

	internal static bool dmxQCNQiveqIYwnfYq2O()
	{
		return DSNKR9QibnlJ2rVc2g9J == null;
	}
}
