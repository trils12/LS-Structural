using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotThepOngTron;

public static class SteelPipePresetCatalog
{
	[CompilerGenerated]
	private static readonly List<PipeSectionPreset> ydc9iLuNHmJ;

	[CompilerGenerated]
	private static readonly List<SteelPipeMaterialPreset> QvZ9iC6s47O;

	private static object NpoVqKQAQco1OdAlDtlO;

	public static List<PipeSectionPreset> SectionPresets
	{
		[CompilerGenerated]
		get
		{
			return ydc9iLuNHmJ;
		}
	}

	public static List<SteelPipeMaterialPreset> MaterialPresets
	{
		[CompilerGenerated]
		get
		{
			return QvZ9iC6s47O;
		}
	}

	static SteelPipePresetCatalog()
	{
		ydc9iLuNHmJ = new List<PipeSectionPreset>
		{
			new PipeSectionPreset
			{
				Name = "CHS Ø273x6.35",
				Group = "Ống tròn chuẩn thuyết minh",
				OuterDiameterMm = 273.0,
				WallThicknessMm = 6.35
			},
			new PipeSectionPreset
			{
				Name = "CHS Ø76x3.2",
				Group = "Ống thép nhỏ (D < 150)",
				OuterDiameterMm = 76.3,
				WallThicknessMm = 3.2
			},
			new PipeSectionPreset
			{
				Name = "CHS Ø89x3.5",
				Group = "Ống thép nhỏ (D < 150)",
				OuterDiameterMm = 88.9,
				WallThicknessMm = 3.5
			},
			new PipeSectionPreset
			{
				Name = "CHS Ø114x4.0",
				Group = "Ống thép nhỏ (D < 150)",
				OuterDiameterMm = 114.3,
				WallThicknessMm = 4.0
			},
			new PipeSectionPreset
			{
				Name = "CHS Ø141x4.5",
				Group = "Ống thép nhỏ (D < 150)",
				OuterDiameterMm = 141.3,
				WallThicknessMm = 4.5
			},
			new PipeSectionPreset
			{
				Name = "CHS Ø168x4.5",
				Group = "Ống thép trung bình (150 ≤ D ≤ 300)",
				OuterDiameterMm = 168.3,
				WallThicknessMm = 4.5
			},
			new PipeSectionPreset
			{
				Name = "CHS Ø168x6.0",
				Group = "Ống thép trung bình (150 ≤ D ≤ 300)",
				OuterDiameterMm = 168.3,
				WallThicknessMm = 6.0
			},
			new PipeSectionPreset
			{
				Name = "CHS Ø219x6.0",
				Group = "Ống thép trung bình (150 ≤ D ≤ 300)",
				OuterDiameterMm = 219.1,
				WallThicknessMm = 6.0
			},
			new PipeSectionPreset
			{
				Name = "CHS Ø219x8.0",
				Group = "Ống thép trung bình (150 ≤ D ≤ 300)",
				OuterDiameterMm = 219.1,
				WallThicknessMm = 8.0
			},
			new PipeSectionPreset
			{
				Name = "CHS Ø273x8.0",
				Group = "Ống thép trung bình (150 ≤ D ≤ 300)",
				OuterDiameterMm = 273.0,
				WallThicknessMm = 8.0
			},
			new PipeSectionPreset
			{
				Name = "CHS Ø273x9.27",
				Group = "Ống thép trung bình (150 ≤ D ≤ 300)",
				OuterDiameterMm = 273.0,
				WallThicknessMm = 9.27
			},
			new PipeSectionPreset
			{
				Name = "CHS Ø325x6.35",
				Group = "Ống thép lớn (D > 300)",
				OuterDiameterMm = 325.0,
				WallThicknessMm = 6.35
			},
			new PipeSectionPreset
			{
				Name = "CHS Ø325x8.0",
				Group = "Ống thép lớn (D > 300)",
				OuterDiameterMm = 325.0,
				WallThicknessMm = 8.0
			},
			new PipeSectionPreset
			{
				Name = "CHS Ø325x9.52",
				Group = "Ống thép lớn (D > 300)",
				OuterDiameterMm = 325.0,
				WallThicknessMm = 9.52
			},
			new PipeSectionPreset
			{
				Name = "CHS Ø355x8.0",
				Group = "Ống thép lớn (D > 300)",
				OuterDiameterMm = 355.6,
				WallThicknessMm = 8.0
			},
			new PipeSectionPreset
			{
				Name = "CHS Ø406x9.52",
				Group = "Ống thép lớn (D > 300)",
				OuterDiameterMm = 406.4,
				WallThicknessMm = 9.52
			},
			new PipeSectionPreset
			{
				Name = "CHS Ø457x9.52",
				Group = "Ống thép lớn (D > 300)",
				OuterDiameterMm = 457.0,
				WallThicknessMm = 9.52
			},
			new PipeSectionPreset
			{
				Name = "CHS Ø508x9.52",
				Group = "Ống thép lớn (D > 300)",
				OuterDiameterMm = 508.0,
				WallThicknessMm = 9.52
			},
			new PipeSectionPreset
			{
				Name = "CHS Ø610x12.7",
				Group = "Ống thép lớn (D > 300)",
				OuterDiameterMm = 610.0,
				WallThicknessMm = 12.7
			}
		};
		QvZ9iC6s47O = new List<SteelPipeMaterialPreset>
		{
			new SteelPipeMaterialPreset
			{
				Name = "SS400",
				DisplayText = "SS400 (fy = 245 MPa, ym = 1.05, yc = 0.95)",
				FyMpa = 245.0,
				GammaM = 1.05,
				GammaC = 0.95
			},
			new SteelPipeMaterialPreset
			{
				Name = "Q235",
				DisplayText = "Q235 (fy = 235 MPa, ym = 1.05, yc = 0.95)",
				FyMpa = 235.0,
				GammaM = 1.05,
				GammaC = 0.95
			},
			new SteelPipeMaterialPreset
			{
				Name = "Q345",
				DisplayText = "Q345 (fy = 345 MPa, ym = 1.05, yc = 0.95)",
				FyMpa = 345.0,
				GammaM = 1.05,
				GammaC = 0.95
			},
			new SteelPipeMaterialPreset
			{
				Name = "Q355",
				DisplayText = "Q355 (fy = 355 MPa, ym = 1.05, yc = 0.95)",
				FyMpa = 355.0,
				GammaM = 1.05,
				GammaC = 0.95
			},
			new SteelPipeMaterialPreset
			{
				Name = "CCT38",
				DisplayText = "CCT38 (fy = 240 MPa, ym = 1.05, yc = 0.95)",
				FyMpa = 240.0,
				GammaM = 1.05,
				GammaC = 0.95
			},
			new SteelPipeMaterialPreset
			{
				Name = "A36",
				DisplayText = "A36 (fy = 250 MPa, ym = 1.05, yc = 0.95)",
				FyMpa = 250.0,
				GammaM = 1.05,
				GammaC = 0.95
			},
			new SteelPipeMaterialPreset
			{
				Name = "A572 Gr50",
				DisplayText = "A572 Gr50 (fy = 345 MPa, ym = 1.05, yc = 0.95)",
				FyMpa = 345.0,
				GammaM = 1.05,
				GammaC = 0.95
			}
		};
	}

	internal static bool OFLpQHQA6EOJfIYq2o6N()
	{
		return NpoVqKQAQco1OdAlDtlO == null;
	}
}
