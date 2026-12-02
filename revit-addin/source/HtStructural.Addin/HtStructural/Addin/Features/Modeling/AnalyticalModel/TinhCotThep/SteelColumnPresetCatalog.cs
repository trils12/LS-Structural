using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotThep;

public static class SteelColumnPresetCatalog
{
	[CompilerGenerated]
	private static readonly List<SteelColumnMaterialPreset> p6SxTWyGWmQ;

	[CompilerGenerated]
	private static readonly List<SteelColumnSectionPreset> MFixT8Nej8n;

	internal static object pTEoMC6e5p8PBXlNnTwn;

	public static List<SteelColumnMaterialPreset> Materials
	{
		[CompilerGenerated]
		get
		{
			return p6SxTWyGWmQ;
		}
	}

	public static List<SteelColumnSectionPreset> Sections
	{
		[CompilerGenerated]
		get
		{
			return MFixT8Nej8n;
		}
	}

	static SteelColumnPresetCatalog()
	{
		p6SxTWyGWmQ = new List<SteelColumnMaterialPreset>
		{
			new SteelColumnMaterialPreset
			{
				Name = "CCT38",
				DisplayText = "CCT38 (fy = 240 MPa, γm = 1.05, γc = 0.95)",
				FyMpa = 240.0,
				ElasticModulusMpa = 206000.0,
				GammaM = 1.05,
				GammaC = 0.95
			},
			new SteelColumnMaterialPreset
			{
				Name = "SS400",
				DisplayText = "SS400 (fy = 235 MPa, γm = 1.05, γc = 0.95)",
				FyMpa = 235.0,
				ElasticModulusMpa = 206000.0,
				GammaM = 1.05,
				GammaC = 0.95
			},
			new SteelColumnMaterialPreset
			{
				Name = "Q235",
				DisplayText = "Q235 (fy = 235 MPa, γm = 1.05, γc = 0.95)",
				FyMpa = 235.0,
				ElasticModulusMpa = 206000.0,
				GammaM = 1.05,
				GammaC = 0.95
			},
			new SteelColumnMaterialPreset
			{
				Name = "Q345",
				DisplayText = "Q345 (fy = 345 MPa, γm = 1.05, γc = 0.95)",
				FyMpa = 345.0,
				ElasticModulusMpa = 206000.0,
				GammaM = 1.05,
				GammaC = 0.95
			},
			new SteelColumnMaterialPreset
			{
				Name = "A36",
				DisplayText = "A36 (fy = 250 MPa, γm = 1.05, γc = 0.95)",
				FyMpa = 250.0,
				ElasticModulusMpa = 206000.0,
				GammaM = 1.05,
				GammaC = 0.95
			},
			new SteelColumnMaterialPreset
			{
				Name = "S235",
				DisplayText = "S235 (fy = 235 MPa, γm = 1.05, γc = 0.95)",
				FyMpa = 235.0,
				ElasticModulusMpa = 206000.0,
				GammaM = 1.05,
				GammaC = 0.95
			},
			new SteelColumnMaterialPreset
			{
				Name = "S275",
				DisplayText = "S275 (fy = 275 MPa, γm = 1.05, γc = 0.95)",
				FyMpa = 275.0,
				ElasticModulusMpa = 206000.0,
				GammaM = 1.05,
				GammaC = 0.95
			},
			new SteelColumnMaterialPreset
			{
				Name = "S355",
				DisplayText = "S355 (fy = 355 MPa, γm = 1.05, γc = 0.95)",
				FyMpa = 355.0,
				ElasticModulusMpa = 206000.0,
				GammaM = 1.05,
				GammaC = 0.95
			},
			new SteelColumnMaterialPreset
			{
				Name = "-- Custom --",
				DisplayText = "-- Tùy chỉnh thông số --",
				FyMpa = 240.0,
				ElasticModulusMpa = 206000.0,
				GammaM = 1.05,
				GammaC = 0.95
			}
		};
		MFixT8Nej8n = new List<SteelColumnSectionPreset>
		{
			new SteelColumnSectionPreset
			{
				Name = "Vát PEB 528~1528x300x10x14",
				DisplayText = "Vát PEB (528~1528) x 300 x 10 x 14 [Check h=1369]",
				HeightBaseMm = 528.0,
				HeightTopMm = 1528.0,
				HeightCheckMm = 1369.0,
				FlangeWidthMm = 300.0,
				WebThicknessMm = 10.0,
				FlangeThicknessMm = 14.0,
				IsTapered = true
			},
			new SteelColumnSectionPreset
			{
				Name = "Vát PEB 400~1000x250x8x12",
				DisplayText = "Vát PEB (400~1000) x 250 x 8 x 12 [Check h=900]",
				HeightBaseMm = 400.0,
				HeightTopMm = 1000.0,
				HeightCheckMm = 900.0,
				FlangeWidthMm = 250.0,
				WebThicknessMm = 8.0,
				FlangeThicknessMm = 12.0,
				IsTapered = true
			},
			new SteelColumnSectionPreset
			{
				Name = "Vát PEB 500~1200x300x10x16",
				DisplayText = "Vát PEB (500~1200) x 300 x 10 x 16 [Check h=1100]",
				HeightBaseMm = 500.0,
				HeightTopMm = 1200.0,
				HeightCheckMm = 1100.0,
				FlangeWidthMm = 300.0,
				WebThicknessMm = 10.0,
				FlangeThicknessMm = 16.0,
				IsTapered = true
			},
			new SteelColumnSectionPreset
			{
				Name = "H200x200x8x12",
				DisplayText = "H200x200x8x12 (H=200, B=200)",
				HeightBaseMm = 200.0,
				HeightTopMm = 200.0,
				HeightCheckMm = 200.0,
				FlangeWidthMm = 200.0,
				WebThicknessMm = 8.0,
				FlangeThicknessMm = 12.0,
				IsTapered = false
			},
			new SteelColumnSectionPreset
			{
				Name = "H250x250x9x14",
				DisplayText = "H250x250x9x14 (H=250, B=250)",
				HeightBaseMm = 250.0,
				HeightTopMm = 250.0,
				HeightCheckMm = 250.0,
				FlangeWidthMm = 250.0,
				WebThicknessMm = 9.0,
				FlangeThicknessMm = 14.0,
				IsTapered = false
			},
			new SteelColumnSectionPreset
			{
				Name = "H300x300x10x15",
				DisplayText = "H300x300x10x15 (H=300, B=300)",
				HeightBaseMm = 300.0,
				HeightTopMm = 300.0,
				HeightCheckMm = 300.0,
				FlangeWidthMm = 300.0,
				WebThicknessMm = 10.0,
				FlangeThicknessMm = 15.0,
				IsTapered = false
			},
			new SteelColumnSectionPreset
			{
				Name = "H350x350x12x19",
				DisplayText = "H350x350x12x19 (H=350, B=350)",
				HeightBaseMm = 350.0,
				HeightTopMm = 350.0,
				HeightCheckMm = 350.0,
				FlangeWidthMm = 350.0,
				WebThicknessMm = 12.0,
				FlangeThicknessMm = 19.0,
				IsTapered = false
			},
			new SteelColumnSectionPreset
			{
				Name = "H400x400x13x21",
				DisplayText = "H400x400x13x21 (H=400, B=400)",
				HeightBaseMm = 400.0,
				HeightTopMm = 400.0,
				HeightCheckMm = 400.0,
				FlangeWidthMm = 400.0,
				WebThicknessMm = 13.0,
				FlangeThicknessMm = 21.0,
				IsTapered = false
			},
			new SteelColumnSectionPreset
			{
				Name = "I300x150x6.5x9",
				DisplayText = "I300x150x6.5x9 (H=300, B=150)",
				ShapeType = SteelColumnShapeType.IShape,
				HeightBaseMm = 300.0,
				HeightTopMm = 300.0,
				HeightCheckMm = 300.0,
				FlangeWidthMm = 150.0,
				WebThicknessMm = 6.5,
				FlangeThicknessMm = 9.0,
				IsTapered = false
			},
			new SteelColumnSectionPreset
			{
				Name = "I400x200x8x13",
				DisplayText = "I400x200x8x13 (H=400, B=200)",
				ShapeType = SteelColumnShapeType.IShape,
				HeightBaseMm = 400.0,
				HeightTopMm = 400.0,
				HeightCheckMm = 400.0,
				FlangeWidthMm = 200.0,
				WebThicknessMm = 8.0,
				FlangeThicknessMm = 13.0,
				IsTapered = false
			},
			new SteelColumnSectionPreset
			{
				Name = "I500x200x10x16",
				DisplayText = "I500x200x10x16 (H=500, B=200)",
				ShapeType = SteelColumnShapeType.IShape,
				HeightBaseMm = 500.0,
				HeightTopMm = 500.0,
				HeightCheckMm = 500.0,
				FlangeWidthMm = 200.0,
				WebThicknessMm = 10.0,
				FlangeThicknessMm = 16.0,
				IsTapered = false
			},
			new SteelColumnSectionPreset
			{
				Name = "BOX 200x200x8",
				DisplayText = "BOX 200x200x8 (H=200, B=200, t=8)",
				ShapeType = SteelColumnShapeType.BoxShape,
				HeightBaseMm = 200.0,
				HeightTopMm = 200.0,
				HeightCheckMm = 200.0,
				FlangeWidthMm = 200.0,
				WebThicknessMm = 8.0,
				FlangeThicknessMm = 8.0,
				IsTapered = false
			},
			new SteelColumnSectionPreset
			{
				Name = "BOX 200x200x8x7",
				DisplayText = "BOX 200x200x8x7 (H=200, B=200, tw=8, tf=7)",
				ShapeType = SteelColumnShapeType.BoxShape,
				HeightBaseMm = 200.0,
				HeightTopMm = 200.0,
				HeightCheckMm = 200.0,
				FlangeWidthMm = 200.0,
				WebThicknessMm = 8.0,
				FlangeThicknessMm = 7.0,
				IsTapered = false
			},
			new SteelColumnSectionPreset
			{
				Name = "BOX 250x150x8",
				DisplayText = "BOX 250x150x8 (H=250, B=150, t=8)",
				ShapeType = SteelColumnShapeType.BoxShape,
				HeightBaseMm = 250.0,
				HeightTopMm = 250.0,
				HeightCheckMm = 250.0,
				FlangeWidthMm = 150.0,
				WebThicknessMm = 8.0,
				FlangeThicknessMm = 8.0,
				IsTapered = false
			},
			new SteelColumnSectionPreset
			{
				Name = "BOX 250x250x10",
				DisplayText = "BOX 250x250x10 (H=250, B=250, t=10)",
				ShapeType = SteelColumnShapeType.BoxShape,
				HeightBaseMm = 250.0,
				HeightTopMm = 250.0,
				HeightCheckMm = 250.0,
				FlangeWidthMm = 250.0,
				WebThicknessMm = 10.0,
				FlangeThicknessMm = 10.0,
				IsTapered = false
			},
			new SteelColumnSectionPreset
			{
				Name = "BOX 300x300x12",
				DisplayText = "BOX 300x300x12 (H=300, B=300, t=12)",
				ShapeType = SteelColumnShapeType.BoxShape,
				HeightBaseMm = 300.0,
				HeightTopMm = 300.0,
				HeightCheckMm = 300.0,
				FlangeWidthMm = 300.0,
				WebThicknessMm = 12.0,
				FlangeThicknessMm = 12.0,
				IsTapered = false
			},
			new SteelColumnSectionPreset
			{
				Name = "BOX 400x400x16",
				DisplayText = "BOX 400x400x16 (H=400, B=400, t=16)",
				ShapeType = SteelColumnShapeType.BoxShape,
				HeightBaseMm = 400.0,
				HeightTopMm = 400.0,
				HeightCheckMm = 400.0,
				FlangeWidthMm = 400.0,
				WebThicknessMm = 16.0,
				FlangeThicknessMm = 16.0,
				IsTapered = false
			},
			new SteelColumnSectionPreset
			{
				Name = "CHS 168.3x6.0",
				DisplayText = "CHS Ø168.3x6.0 (D=168.3, t=6.0)",
				ShapeType = SteelColumnShapeType.PipeShape,
				HeightBaseMm = 168.3,
				HeightTopMm = 168.3,
				HeightCheckMm = 168.3,
				FlangeWidthMm = 168.3,
				WebThicknessMm = 6.0,
				FlangeThicknessMm = 6.0,
				IsTapered = false
			},
			new SteelColumnSectionPreset
			{
				Name = "CHS 219.1x8.0",
				DisplayText = "CHS Ø219.1x8.0 (D=219.1, t=8.0)",
				ShapeType = SteelColumnShapeType.PipeShape,
				HeightBaseMm = 219.1,
				HeightTopMm = 219.1,
				HeightCheckMm = 219.1,
				FlangeWidthMm = 219.1,
				WebThicknessMm = 8.0,
				FlangeThicknessMm = 8.0,
				IsTapered = false
			},
			new SteelColumnSectionPreset
			{
				Name = "CHS 273.0x6.35",
				DisplayText = "CHS Ø273.0x6.35 (D=273.0, t=6.35)",
				ShapeType = SteelColumnShapeType.PipeShape,
				HeightBaseMm = 273.0,
				HeightTopMm = 273.0,
				HeightCheckMm = 273.0,
				FlangeWidthMm = 273.0,
				WebThicknessMm = 6.35,
				FlangeThicknessMm = 6.35,
				IsTapered = false
			},
			new SteelColumnSectionPreset
			{
				Name = "CHS 273.0x8.0",
				DisplayText = "CHS Ø273.0x8.0 (D=273.0, t=8.0)",
				ShapeType = SteelColumnShapeType.PipeShape,
				HeightBaseMm = 273.0,
				HeightTopMm = 273.0,
				HeightCheckMm = 273.0,
				FlangeWidthMm = 273.0,
				WebThicknessMm = 8.0,
				FlangeThicknessMm = 8.0,
				IsTapered = false
			},
			new SteelColumnSectionPreset
			{
				Name = "CHS 325.0x9.5",
				DisplayText = "CHS Ø325.0x9.5 (D=325.0, t=9.5)",
				ShapeType = SteelColumnShapeType.PipeShape,
				HeightBaseMm = 325.0,
				HeightTopMm = 325.0,
				HeightCheckMm = 325.0,
				FlangeWidthMm = 325.0,
				WebThicknessMm = 9.5,
				FlangeThicknessMm = 9.5,
				IsTapered = false
			},
			new SteelColumnSectionPreset
			{
				Name = "CHS 406.4x12.7",
				DisplayText = "CHS Ø406.4x12.7 (D=406.4, t=12.7)",
				ShapeType = SteelColumnShapeType.PipeShape,
				HeightBaseMm = 406.4,
				HeightTopMm = 406.4,
				HeightCheckMm = 406.4,
				FlangeWidthMm = 406.4,
				WebThicknessMm = 12.7,
				FlangeThicknessMm = 12.7,
				IsTapered = false
			},
			new SteelColumnSectionPreset
			{
				Name = "-- Custom --",
				DisplayText = "-- Tự nhập kích thước --",
				ShapeType = SteelColumnShapeType.IShape,
				HeightBaseMm = 500.0,
				HeightTopMm = 500.0,
				HeightCheckMm = 500.0,
				FlangeWidthMm = 300.0,
				WebThicknessMm = 10.0,
				FlangeThicknessMm = 16.0,
				IsTapered = false
			}
		};
	}

	internal static bool aQrWb86eupvCoIurxNSO()
	{
		return pTEoMC6e5p8PBXlNnTwn == null;
	}
}
