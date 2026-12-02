using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThep;

public static class SteelBeamPresetCatalog
{
	[CompilerGenerated]
	private static readonly List<SteelBeamMaterialPreset> vr2xY7RaBsW;

	[CompilerGenerated]
	private static readonly List<SteelBeamSectionPreset> YYgxYO5cGGF;

	private static object EvmaIN6Zo3ftT1HF1otr;

	public static List<SteelBeamMaterialPreset> Materials
	{
		[CompilerGenerated]
		get
		{
			return vr2xY7RaBsW;
		}
	}

	public static List<SteelBeamSectionPreset> Sections
	{
		[CompilerGenerated]
		get
		{
			return YYgxYO5cGGF;
		}
	}

	static SteelBeamPresetCatalog()
	{
		vr2xY7RaBsW = new List<SteelBeamMaterialPreset>
		{
			new SteelBeamMaterialPreset
			{
				Name = "SS400",
				Standard = "JIS G 3101 / TCVN",
				FyMpa = 235.0,
				FuMpa = 400.0,
				ElasticModulusMpa = 206000.0,
				GammaM = 1.05,
				GammaC = 1.0
			},
			new SteelBeamMaterialPreset
			{
				Name = "Q235",
				Standard = "GB/T 700 / TCVN",
				FyMpa = 235.0,
				FuMpa = 370.0,
				ElasticModulusMpa = 206000.0,
				GammaM = 1.05,
				GammaC = 1.0
			},
			new SteelBeamMaterialPreset
			{
				Name = "Q345",
				Standard = "GB/T 1591",
				FyMpa = 345.0,
				FuMpa = 470.0,
				ElasticModulusMpa = 206000.0,
				GammaM = 1.05,
				GammaC = 1.0
			},
			new SteelBeamMaterialPreset
			{
				Name = "Q355",
				Standard = "GB/T 1591",
				FyMpa = 355.0,
				FuMpa = 490.0,
				ElasticModulusMpa = 206000.0,
				GammaM = 1.05,
				GammaC = 1.0
			},
			new SteelBeamMaterialPreset
			{
				Name = "A36",
				Standard = "ASTM A36",
				FyMpa = 250.0,
				FuMpa = 400.0,
				ElasticModulusMpa = 200000.0,
				GammaM = 1.05,
				GammaC = 1.0
			},
			new SteelBeamMaterialPreset
			{
				Name = "A572 Gr.50",
				Standard = "ASTM A572",
				FyMpa = 345.0,
				FuMpa = 450.0,
				ElasticModulusMpa = 200000.0,
				GammaM = 1.05,
				GammaC = 1.0
			},
			new SteelBeamMaterialPreset
			{
				Name = "SM490",
				Standard = "JIS G 3106",
				FyMpa = 315.0,
				FuMpa = 490.0,
				ElasticModulusMpa = 206000.0,
				GammaM = 1.05,
				GammaC = 1.0
			},
			new SteelBeamMaterialPreset
			{
				Name = "S235",
				Standard = "EN 10025-2",
				FyMpa = 235.0,
				FuMpa = 360.0,
				ElasticModulusMpa = 210000.0,
				GammaM = 1.05,
				GammaC = 1.0
			},
			new SteelBeamMaterialPreset
			{
				Name = "S275",
				Standard = "EN 10025-2",
				FyMpa = 275.0,
				FuMpa = 430.0,
				ElasticModulusMpa = 210000.0,
				GammaM = 1.05,
				GammaC = 1.0
			},
			new SteelBeamMaterialPreset
			{
				Name = "S355",
				Standard = "EN 10025-2",
				FyMpa = 355.0,
				FuMpa = 510.0,
				ElasticModulusMpa = 210000.0,
				GammaM = 1.05,
				GammaC = 1.0
			},
			new SteelBeamMaterialPreset
			{
				Name = "-- Tuy chinh (nhap tay) --",
				Standard = "",
				FyMpa = 235.0,
				FuMpa = 400.0,
				ElasticModulusMpa = 206000.0,
				GammaM = 1.05,
				GammaC = 1.0
			}
		};
		YYgxYO5cGGF = new List<SteelBeamSectionPreset>
		{
			new SteelBeamSectionPreset
			{
				Name = "-- Tuy chinh (nhap tay) --",
				Group = "Tuy chinh",
				SectionKind = SteelBeamSectionKind.Welded,
				HeightMm = 500.0,
				FlangeWidthMm = 200.0,
				WebThicknessMm = 8.0,
				FlangeThicknessMm = 12.0
			},
			new SteelBeamSectionPreset
			{
				Name = "H 100x100x6x8",
				Group = "Thep H (JIS)",
				SectionKind = SteelBeamSectionKind.Rolled,
				HeightMm = 100.0,
				FlangeWidthMm = 100.0,
				WebThicknessMm = 6.0,
				FlangeThicknessMm = 8.0
			},
			new SteelBeamSectionPreset
			{
				Name = "H 125x125x6.5x9",
				Group = "Thep H (JIS)",
				SectionKind = SteelBeamSectionKind.Rolled,
				HeightMm = 125.0,
				FlangeWidthMm = 125.0,
				WebThicknessMm = 6.5,
				FlangeThicknessMm = 9.0
			},
			new SteelBeamSectionPreset
			{
				Name = "H 150x75x5x7",
				Group = "Thep H (JIS)",
				SectionKind = SteelBeamSectionKind.Rolled,
				HeightMm = 150.0,
				FlangeWidthMm = 75.0,
				WebThicknessMm = 5.0,
				FlangeThicknessMm = 7.0
			},
			new SteelBeamSectionPreset
			{
				Name = "H 150x150x7x10",
				Group = "Thep H (JIS)",
				SectionKind = SteelBeamSectionKind.Rolled,
				HeightMm = 150.0,
				FlangeWidthMm = 150.0,
				WebThicknessMm = 7.0,
				FlangeThicknessMm = 10.0
			},
			new SteelBeamSectionPreset
			{
				Name = "H 175x175x7.5x11",
				Group = "Thep H (JIS)",
				SectionKind = SteelBeamSectionKind.Rolled,
				HeightMm = 175.0,
				FlangeWidthMm = 175.0,
				WebThicknessMm = 7.5,
				FlangeThicknessMm = 11.0
			},
			new SteelBeamSectionPreset
			{
				Name = "H 200x100x5.5x8",
				Group = "Thep H (JIS)",
				SectionKind = SteelBeamSectionKind.Rolled,
				HeightMm = 200.0,
				FlangeWidthMm = 100.0,
				WebThicknessMm = 5.5,
				FlangeThicknessMm = 8.0
			},
			new SteelBeamSectionPreset
			{
				Name = "H 200x200x8x12",
				Group = "Thep H (JIS)",
				SectionKind = SteelBeamSectionKind.Rolled,
				HeightMm = 200.0,
				FlangeWidthMm = 200.0,
				WebThicknessMm = 8.0,
				FlangeThicknessMm = 12.0
			},
			new SteelBeamSectionPreset
			{
				Name = "H 250x125x6x9",
				Group = "Thep H (JIS)",
				SectionKind = SteelBeamSectionKind.Rolled,
				HeightMm = 250.0,
				FlangeWidthMm = 125.0,
				WebThicknessMm = 6.0,
				FlangeThicknessMm = 9.0
			},
			new SteelBeamSectionPreset
			{
				Name = "H 250x250x9x14",
				Group = "Thep H (JIS)",
				SectionKind = SteelBeamSectionKind.Rolled,
				HeightMm = 250.0,
				FlangeWidthMm = 250.0,
				WebThicknessMm = 9.0,
				FlangeThicknessMm = 14.0
			},
			new SteelBeamSectionPreset
			{
				Name = "H 300x150x6.5x9",
				Group = "Thep H (JIS)",
				SectionKind = SteelBeamSectionKind.Rolled,
				HeightMm = 300.0,
				FlangeWidthMm = 150.0,
				WebThicknessMm = 6.5,
				FlangeThicknessMm = 9.0
			},
			new SteelBeamSectionPreset
			{
				Name = "H 300x300x10x15",
				Group = "Thep H (JIS)",
				SectionKind = SteelBeamSectionKind.Rolled,
				HeightMm = 300.0,
				FlangeWidthMm = 300.0,
				WebThicknessMm = 10.0,
				FlangeThicknessMm = 15.0
			},
			new SteelBeamSectionPreset
			{
				Name = "H 350x175x7x11",
				Group = "Thep H (JIS)",
				SectionKind = SteelBeamSectionKind.Rolled,
				HeightMm = 350.0,
				FlangeWidthMm = 175.0,
				WebThicknessMm = 7.0,
				FlangeThicknessMm = 11.0
			},
			new SteelBeamSectionPreset
			{
				Name = "H 350x350x12x19",
				Group = "Thep H (JIS)",
				SectionKind = SteelBeamSectionKind.Rolled,
				HeightMm = 350.0,
				FlangeWidthMm = 350.0,
				WebThicknessMm = 12.0,
				FlangeThicknessMm = 19.0
			},
			new SteelBeamSectionPreset
			{
				Name = "H 400x200x8x13",
				Group = "Thep H (JIS)",
				SectionKind = SteelBeamSectionKind.Rolled,
				HeightMm = 400.0,
				FlangeWidthMm = 200.0,
				WebThicknessMm = 8.0,
				FlangeThicknessMm = 13.0
			},
			new SteelBeamSectionPreset
			{
				Name = "H 400x400x13x21",
				Group = "Thep H (JIS)",
				SectionKind = SteelBeamSectionKind.Rolled,
				HeightMm = 400.0,
				FlangeWidthMm = 400.0,
				WebThicknessMm = 13.0,
				FlangeThicknessMm = 21.0
			},
			new SteelBeamSectionPreset
			{
				Name = "H 450x200x9x14",
				Group = "Thep H (JIS)",
				SectionKind = SteelBeamSectionKind.Rolled,
				HeightMm = 450.0,
				FlangeWidthMm = 200.0,
				WebThicknessMm = 9.0,
				FlangeThicknessMm = 14.0
			},
			new SteelBeamSectionPreset
			{
				Name = "H 500x200x10x16",
				Group = "Thep H (JIS)",
				SectionKind = SteelBeamSectionKind.Rolled,
				HeightMm = 500.0,
				FlangeWidthMm = 200.0,
				WebThicknessMm = 10.0,
				FlangeThicknessMm = 16.0
			},
			new SteelBeamSectionPreset
			{
				Name = "H 600x200x11x17",
				Group = "Thep H (JIS)",
				SectionKind = SteelBeamSectionKind.Rolled,
				HeightMm = 600.0,
				FlangeWidthMm = 200.0,
				WebThicknessMm = 11.0,
				FlangeThicknessMm = 17.0
			},
			new SteelBeamSectionPreset
			{
				Name = "I 100x55x4.5x8",
				Group = "Thep I (TCVN)",
				SectionKind = SteelBeamSectionKind.Rolled,
				HeightMm = 100.0,
				FlangeWidthMm = 55.0,
				WebThicknessMm = 4.5,
				FlangeThicknessMm = 8.0
			},
			new SteelBeamSectionPreset
			{
				Name = "I 120x74x5x8.4",
				Group = "Thep I (TCVN)",
				SectionKind = SteelBeamSectionKind.Rolled,
				HeightMm = 120.0,
				FlangeWidthMm = 74.0,
				WebThicknessMm = 5.0,
				FlangeThicknessMm = 8.4
			},
			new SteelBeamSectionPreset
			{
				Name = "I 150x75x5.5x9.5",
				Group = "Thep I (TCVN)",
				SectionKind = SteelBeamSectionKind.Rolled,
				HeightMm = 150.0,
				FlangeWidthMm = 75.0,
				WebThicknessMm = 5.5,
				FlangeThicknessMm = 9.5
			},
			new SteelBeamSectionPreset
			{
				Name = "I 180x90x6x10.5",
				Group = "Thep I (TCVN)",
				SectionKind = SteelBeamSectionKind.Rolled,
				HeightMm = 180.0,
				FlangeWidthMm = 90.0,
				WebThicknessMm = 6.0,
				FlangeThicknessMm = 10.5
			},
			new SteelBeamSectionPreset
			{
				Name = "I 200x100x5.5x8",
				Group = "Thep I (TCVN)",
				SectionKind = SteelBeamSectionKind.Rolled,
				HeightMm = 200.0,
				FlangeWidthMm = 100.0,
				WebThicknessMm = 5.5,
				FlangeThicknessMm = 8.0
			},
			new SteelBeamSectionPreset
			{
				Name = "I 250x125x6x9",
				Group = "Thep I (TCVN)",
				SectionKind = SteelBeamSectionKind.Rolled,
				HeightMm = 250.0,
				FlangeWidthMm = 125.0,
				WebThicknessMm = 6.0,
				FlangeThicknessMm = 9.0
			},
			new SteelBeamSectionPreset
			{
				Name = "I 300x150x6.5x9",
				Group = "Thep I (TCVN)",
				SectionKind = SteelBeamSectionKind.Rolled,
				HeightMm = 300.0,
				FlangeWidthMm = 150.0,
				WebThicknessMm = 6.5,
				FlangeThicknessMm = 9.0
			},
			new SteelBeamSectionPreset
			{
				Name = "I 350x150x6.5x9",
				Group = "Thep I (TCVN)",
				SectionKind = SteelBeamSectionKind.Rolled,
				HeightMm = 350.0,
				FlangeWidthMm = 150.0,
				WebThicknessMm = 6.5,
				FlangeThicknessMm = 9.0
			},
			new SteelBeamSectionPreset
			{
				Name = "I 400x150x8x13",
				Group = "Thep I (TCVN)",
				SectionKind = SteelBeamSectionKind.Rolled,
				HeightMm = 400.0,
				FlangeWidthMm = 150.0,
				WebThicknessMm = 8.0,
				FlangeThicknessMm = 13.0
			},
			new SteelBeamSectionPreset
			{
				Name = "I 500x180x10x16",
				Group = "Thep I (TCVN)",
				SectionKind = SteelBeamSectionKind.Rolled,
				HeightMm = 500.0,
				FlangeWidthMm = 180.0,
				WebThicknessMm = 10.0,
				FlangeThicknessMm = 16.0
			},
			new SteelBeamSectionPreset
			{
				Name = "BH 300x150x6x8",
				Group = "Dam to hop (PEB)",
				SectionKind = SteelBeamSectionKind.Welded,
				HeightMm = 300.0,
				FlangeWidthMm = 150.0,
				WebThicknessMm = 6.0,
				FlangeThicknessMm = 8.0
			},
			new SteelBeamSectionPreset
			{
				Name = "BH 400x200x6x10",
				Group = "Dam to hop (PEB)",
				SectionKind = SteelBeamSectionKind.Welded,
				HeightMm = 400.0,
				FlangeWidthMm = 200.0,
				WebThicknessMm = 6.0,
				FlangeThicknessMm = 10.0
			},
			new SteelBeamSectionPreset
			{
				Name = "BH 500x200x8x12",
				Group = "Dam to hop (PEB)",
				SectionKind = SteelBeamSectionKind.Welded,
				HeightMm = 500.0,
				FlangeWidthMm = 200.0,
				WebThicknessMm = 8.0,
				FlangeThicknessMm = 12.0
			},
			new SteelBeamSectionPreset
			{
				Name = "BH 600x200x8x12",
				Group = "Dam to hop (PEB)",
				SectionKind = SteelBeamSectionKind.Welded,
				HeightMm = 600.0,
				FlangeWidthMm = 200.0,
				WebThicknessMm = 8.0,
				FlangeThicknessMm = 12.0
			},
			new SteelBeamSectionPreset
			{
				Name = "BH 600x250x10x14",
				Group = "Dam to hop (PEB)",
				SectionKind = SteelBeamSectionKind.Welded,
				HeightMm = 600.0,
				FlangeWidthMm = 250.0,
				WebThicknessMm = 10.0,
				FlangeThicknessMm = 14.0
			},
			new SteelBeamSectionPreset
			{
				Name = "BH 700x250x10x16",
				Group = "Dam to hop (PEB)",
				SectionKind = SteelBeamSectionKind.Welded,
				HeightMm = 700.0,
				FlangeWidthMm = 250.0,
				WebThicknessMm = 10.0,
				FlangeThicknessMm = 16.0
			},
			new SteelBeamSectionPreset
			{
				Name = "BH 800x300x12x18",
				Group = "Dam to hop (PEB)",
				SectionKind = SteelBeamSectionKind.Welded,
				HeightMm = 800.0,
				FlangeWidthMm = 300.0,
				WebThicknessMm = 12.0,
				FlangeThicknessMm = 18.0
			}
		};
	}

	internal static bool OH0Pl16ZkfMVkE3YWXll()
	{
		return EvmaIN6Zo3ftT1HF1otr == null;
	}
}
