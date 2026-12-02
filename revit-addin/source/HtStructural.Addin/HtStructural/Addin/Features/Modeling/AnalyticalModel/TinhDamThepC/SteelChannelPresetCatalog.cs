using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepC;

public static class SteelChannelPresetCatalog
{
	[CompilerGenerated]
	private static readonly List<SteelChannelMaterialPreset> gooxqCaKXFP;

	[CompilerGenerated]
	private static readonly List<ChannelSectionPreset> f59xqiHa4vT;

	private static object Djc1ar6TVje2SyPyeIa4;

	public static List<SteelChannelMaterialPreset> Materials
	{
		[CompilerGenerated]
		get
		{
			return gooxqCaKXFP;
		}
	}

	public static List<ChannelSectionPreset> Sections
	{
		[CompilerGenerated]
		get
		{
			return f59xqiHa4vT;
		}
	}

	static SteelChannelPresetCatalog()
	{
		gooxqCaKXFP = new List<SteelChannelMaterialPreset>
		{
			new SteelChannelMaterialPreset
			{
				Name = "CCT38",
				Standard = "TCVN 1651 / TCVN 5575",
				FyMpa = 240.0,
				FuMpa = 380.0,
				ElasticModulusMpa = 206000.0,
				GammaM = 1.05,
				GammaC = 0.9
			},
			new SteelChannelMaterialPreset
			{
				Name = "SS400",
				Standard = "JIS G 3101 / TCVN",
				FyMpa = 235.0,
				FuMpa = 400.0,
				ElasticModulusMpa = 206000.0,
				GammaM = 1.05,
				GammaC = 0.9
			},
			new SteelChannelMaterialPreset
			{
				Name = "Q235",
				Standard = "GB/T 700 / TCVN",
				FyMpa = 235.0,
				FuMpa = 370.0,
				ElasticModulusMpa = 206000.0,
				GammaM = 1.05,
				GammaC = 0.9
			},
			new SteelChannelMaterialPreset
			{
				Name = "Q345",
				Standard = "GB/T 1591",
				FyMpa = 345.0,
				FuMpa = 470.0,
				ElasticModulusMpa = 206000.0,
				GammaM = 1.05,
				GammaC = 0.9
			},
			new SteelChannelMaterialPreset
			{
				Name = "Q355",
				Standard = "GB/T 1591",
				FyMpa = 355.0,
				FuMpa = 490.0,
				ElasticModulusMpa = 206000.0,
				GammaM = 1.05,
				GammaC = 0.9
			},
			new SteelChannelMaterialPreset
			{
				Name = "A36",
				Standard = "ASTM A36",
				FyMpa = 250.0,
				FuMpa = 400.0,
				ElasticModulusMpa = 200000.0,
				GammaM = 1.05,
				GammaC = 0.9
			},
			new SteelChannelMaterialPreset
			{
				Name = "S235",
				Standard = "EN 10025-2",
				FyMpa = 235.0,
				FuMpa = 360.0,
				ElasticModulusMpa = 210000.0,
				GammaM = 1.05,
				GammaC = 0.9
			},
			new SteelChannelMaterialPreset
			{
				Name = "S275",
				Standard = "EN 10025-2",
				FyMpa = 275.0,
				FuMpa = 430.0,
				ElasticModulusMpa = 210000.0,
				GammaM = 1.05,
				GammaC = 0.9
			},
			new SteelChannelMaterialPreset
			{
				Name = "S355",
				Standard = "EN 10025-2",
				FyMpa = 355.0,
				FuMpa = 510.0,
				ElasticModulusMpa = 210000.0,
				GammaM = 1.05,
				GammaC = 0.9
			},
			new SteelChannelMaterialPreset
			{
				Name = "-- Tùy chỉnh (nhập tay) --",
				Standard = "",
				FyMpa = 240.0,
				FuMpa = 400.0,
				ElasticModulusMpa = 206000.0,
				GammaM = 1.05,
				GammaC = 0.9
			}
		};
		f59xqiHa4vT = new List<ChannelSectionPreset>
		{
			new ChannelSectionPreset
			{
				Name = "-- Tùy chỉnh (nhập tay) --",
				Group = "Tùy chỉnh",
				SectionKind = SteelChannelBeamSectionKind.Rolled,
				HeightMm = 200.0,
				FlangeWidthMm = 80.0,
				WebThicknessMm = 7.5,
				FlangeThicknessMm = 11.0
			},
			new ChannelSectionPreset
			{
				Name = "C200x65x10x10",
				Group = "Thép C chuẩn",
				SectionKind = SteelChannelBeamSectionKind.Rolled,
				HeightMm = 200.0,
				FlangeWidthMm = 65.0,
				WebThicknessMm = 10.0,
				FlangeThicknessMm = 10.0,
				AreaCm2 = 31.0,
				WeightKgM = 24.3,
				CyCm = 2.0,
				IxCm4 = 1660.0,
				IyCm4 = 105.7,
				WxCm3 = 166.0,
				WyCm3 = 22.8,
				SxCm3 = 111.3
			},
			new ChannelSectionPreset
			{
				Name = "C75x40x5x7",
				Group = "Thép C cán nóng",
				SectionKind = SteelChannelBeamSectionKind.Rolled,
				HeightMm = 75.0,
				FlangeWidthMm = 40.0,
				WebThicknessMm = 5.0,
				FlangeThicknessMm = 7.0,
				AreaCm2 = 8.818,
				WeightKgM = 6.92,
				CyCm = 1.28,
				IxCm4 = 75.3,
				IyCm4 = 12.2,
				WxCm3 = 20.1,
				WyCm3 = 4.47,
				SxCm3 = 12.5
			},
			new ChannelSectionPreset
			{
				Name = "C100x50x5x7.5",
				Group = "Thép C cán nóng",
				SectionKind = SteelChannelBeamSectionKind.Rolled,
				HeightMm = 100.0,
				FlangeWidthMm = 50.0,
				WebThicknessMm = 5.0,
				FlangeThicknessMm = 7.5,
				AreaCm2 = 11.92,
				WeightKgM = 9.36,
				CyCm = 1.54,
				IxCm4 = 188.0,
				IyCm4 = 26.0,
				WxCm3 = 37.6,
				WyCm3 = 7.52,
				SxCm3 = 23.5
			},
			new ChannelSectionPreset
			{
				Name = "C125x65x6x8",
				Group = "Thép C cán nóng",
				SectionKind = SteelChannelBeamSectionKind.Rolled,
				HeightMm = 125.0,
				FlangeWidthMm = 65.0,
				WebThicknessMm = 6.0,
				FlangeThicknessMm = 8.0,
				AreaCm2 = 17.11,
				WeightKgM = 13.4,
				CyCm = 1.9,
				IxCm4 = 424.0,
				IyCm4 = 61.8,
				WxCm3 = 67.8,
				WyCm3 = 13.4,
				SxCm3 = 42.0
			},
			new ChannelSectionPreset
			{
				Name = "C150x75x6.5x10",
				Group = "Thép C cán nóng",
				SectionKind = SteelChannelBeamSectionKind.Rolled,
				HeightMm = 150.0,
				FlangeWidthMm = 75.0,
				WebThicknessMm = 6.5,
				FlangeThicknessMm = 10.0,
				AreaCm2 = 23.71,
				WeightKgM = 18.6,
				CyCm = 2.28,
				IxCm4 = 861.0,
				IyCm4 = 117.0,
				WxCm3 = 115.0,
				WyCm3 = 22.4,
				SxCm3 = 71.0
			},
			new ChannelSectionPreset
			{
				Name = "C150x75x9x12.5",
				Group = "Thép C cán nóng",
				SectionKind = SteelChannelBeamSectionKind.Rolled,
				HeightMm = 150.0,
				FlangeWidthMm = 75.0,
				WebThicknessMm = 9.0,
				FlangeThicknessMm = 12.5,
				AreaCm2 = 30.59,
				WeightKgM = 24.0,
				CyCm = 2.31,
				IxCm4 = 1050.0,
				IyCm4 = 147.0,
				WxCm3 = 140.0,
				WyCm3 = 28.3,
				SxCm3 = 88.0
			},
			new ChannelSectionPreset
			{
				Name = "C180x75x7x10.5",
				Group = "Thép C cán nóng",
				SectionKind = SteelChannelBeamSectionKind.Rolled,
				HeightMm = 180.0,
				FlangeWidthMm = 75.0,
				WebThicknessMm = 7.0,
				FlangeThicknessMm = 10.5,
				AreaCm2 = 27.2,
				WeightKgM = 21.4,
				CyCm = 2.13,
				IxCm4 = 1380.0,
				IyCm4 = 131.0,
				WxCm3 = 153.0,
				WyCm3 = 24.3,
				SxCm3 = 96.0
			},
			new ChannelSectionPreset
			{
				Name = "C200x80x7.5x11",
				Group = "Thép C cán nóng",
				SectionKind = SteelChannelBeamSectionKind.Rolled,
				HeightMm = 200.0,
				FlangeWidthMm = 80.0,
				WebThicknessMm = 7.5,
				FlangeThicknessMm = 11.0,
				AreaCm2 = 31.33,
				WeightKgM = 24.6,
				CyCm = 2.21,
				IxCm4 = 1950.0,
				IyCm4 = 168.0,
				WxCm3 = 195.0,
				WyCm3 = 29.1,
				SxCm3 = 124.0
			},
			new ChannelSectionPreset
			{
				Name = "C200x90x8x13.5",
				Group = "Thép C cán nóng",
				SectionKind = SteelChannelBeamSectionKind.Rolled,
				HeightMm = 200.0,
				FlangeWidthMm = 90.0,
				WebThicknessMm = 8.0,
				FlangeThicknessMm = 13.5,
				AreaCm2 = 38.65,
				WeightKgM = 30.3,
				CyCm = 2.74,
				IxCm4 = 2490.0,
				IyCm4 = 277.0,
				WxCm3 = 249.0,
				WyCm3 = 44.2,
				SxCm3 = 158.0
			},
			new ChannelSectionPreset
			{
				Name = "C250x90x9x13",
				Group = "Thép C cán nóng",
				SectionKind = SteelChannelBeamSectionKind.Rolled,
				HeightMm = 250.0,
				FlangeWidthMm = 90.0,
				WebThicknessMm = 9.0,
				FlangeThicknessMm = 13.0,
				AreaCm2 = 44.07,
				WeightKgM = 34.6,
				CyCm = 2.4,
				IxCm4 = 4180.0,
				IyCm4 = 294.0,
				WxCm3 = 334.0,
				WyCm3 = 44.5,
				SxCm3 = 215.0
			},
			new ChannelSectionPreset
			{
				Name = "C250x90x11x14.5",
				Group = "Thép C cán nóng",
				SectionKind = SteelChannelBeamSectionKind.Rolled,
				HeightMm = 250.0,
				FlangeWidthMm = 90.0,
				WebThicknessMm = 11.0,
				FlangeThicknessMm = 14.5,
				AreaCm2 = 51.17,
				WeightKgM = 40.2,
				CyCm = 2.4,
				IxCm4 = 4680.0,
				IyCm4 = 329.0,
				WxCm3 = 374.0,
				WyCm3 = 49.9,
				SxCm3 = 243.0
			},
			new ChannelSectionPreset
			{
				Name = "C300x90x9x13",
				Group = "Thép C cán nóng",
				SectionKind = SteelChannelBeamSectionKind.Rolled,
				HeightMm = 300.0,
				FlangeWidthMm = 90.0,
				WebThicknessMm = 9.0,
				FlangeThicknessMm = 13.0,
				AreaCm2 = 48.57,
				WeightKgM = 38.1,
				CyCm = 2.22,
				IxCm4 = 6440.0,
				IyCm4 = 309.0,
				WxCm3 = 429.0,
				WyCm3 = 45.7,
				SxCm3 = 280.0
			},
			new ChannelSectionPreset
			{
				Name = "C300x90x10x15.5",
				Group = "Thép C cán nóng",
				SectionKind = SteelChannelBeamSectionKind.Rolled,
				HeightMm = 300.0,
				FlangeWidthMm = 90.0,
				WebThicknessMm = 10.0,
				FlangeThicknessMm = 15.5,
				AreaCm2 = 55.74,
				WeightKgM = 43.8,
				CyCm = 2.34,
				IxCm4 = 7410.0,
				IyCm4 = 360.0,
				WxCm3 = 494.0,
				WyCm3 = 54.1,
				SxCm3 = 322.0
			},
			new ChannelSectionPreset
			{
				Name = "C300x90x12x16",
				Group = "Thép C cán nóng",
				SectionKind = SteelChannelBeamSectionKind.Rolled,
				HeightMm = 300.0,
				FlangeWidthMm = 90.0,
				WebThicknessMm = 12.0,
				FlangeThicknessMm = 16.0,
				AreaCm2 = 61.9,
				WeightKgM = 48.6,
				CyCm = 2.28,
				IxCm4 = 7870.0,
				IyCm4 = 379.0,
				WxCm3 = 525.0,
				WyCm3 = 56.4,
				SxCm3 = 346.0
			},
			new ChannelSectionPreset
			{
				Name = "C380x100x10.5x16",
				Group = "Thép C cán nóng",
				SectionKind = SteelChannelBeamSectionKind.Rolled,
				HeightMm = 380.0,
				FlangeWidthMm = 100.0,
				WebThicknessMm = 10.5,
				FlangeThicknessMm = 16.0,
				AreaCm2 = 69.39,
				WeightKgM = 54.5,
				CyCm = 2.41,
				IxCm4 = 14500.0,
				IyCm4 = 535.0,
				WxCm3 = 763.0,
				WyCm3 = 70.5,
				SxCm3 = 502.0
			},
			new ChannelSectionPreset
			{
				Name = "C380x100x13x16.5",
				Group = "Thép C cán nóng",
				SectionKind = SteelChannelBeamSectionKind.Rolled,
				HeightMm = 380.0,
				FlangeWidthMm = 100.0,
				WebThicknessMm = 13.0,
				FlangeThicknessMm = 16.5,
				AreaCm2 = 78.96,
				WeightKgM = 62.0,
				CyCm = 2.33,
				IxCm4 = 15600.0,
				IyCm4 = 565.0,
				WxCm3 = 823.0,
				WyCm3 = 73.6,
				SxCm3 = 545.0
			},
			new ChannelSectionPreset
			{
				Name = "C380x100x13x20",
				Group = "Thép C cán nóng",
				SectionKind = SteelChannelBeamSectionKind.Rolled,
				HeightMm = 380.0,
				FlangeWidthMm = 100.0,
				WebThicknessMm = 13.0,
				FlangeThicknessMm = 20.0,
				AreaCm2 = 85.71,
				WeightKgM = 67.3,
				CyCm = 2.54,
				IxCm4 = 17600.0,
				IyCm4 = 655.0,
				WxCm3 = 926.0,
				WyCm3 = 87.8,
				SxCm3 = 615.0
			}
		};
	}

	internal static bool tpqddj6Tng3ojR2RsNic()
	{
		return Djc1ar6TVje2SyPyeIa4 == null;
	}
}
