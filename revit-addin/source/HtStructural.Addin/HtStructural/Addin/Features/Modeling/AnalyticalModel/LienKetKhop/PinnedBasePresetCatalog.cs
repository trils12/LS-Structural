using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetKhop;

public static class PinnedBasePresetCatalog
{
	[CompilerGenerated]
	private static readonly List<PinnedBaseSteelPreset> cF8x8pExBK4;

	[CompilerGenerated]
	private static readonly List<PinnedBaseSectionPreset> jowx8twdOTv;

	[CompilerGenerated]
	private static readonly List<PinnedBaseConcretePreset> A79x8zvHZ8A;

	[CompilerGenerated]
	private static readonly List<PinnedBaseBoltSizePreset> wh4x5VJghfc;

	[CompilerGenerated]
	private static readonly List<PinnedBaseAnchorSteelPreset> a8Yx5ntBn8r;

	[CompilerGenerated]
	private static readonly List<PinnedBaseWeldRodPreset> tDVx5sA2ePA;

	[CompilerGenerated]
	private static readonly List<PinnedBaseOptionItem<PinnedBaseAnchorType>> s1Lx5H2mY0R;

	[CompilerGenerated]
	private static readonly List<PinnedBaseOptionItem<PinnedBaseLoadNature>> PAkx5UeTUYv;

	[CompilerGenerated]
	private static readonly List<PinnedBaseOptionItem<PinnedBaseWeldMethod>> FODx5LfdSS5;

	[CompilerGenerated]
	private static readonly List<PinnedBaseOptionItem<PinnedBaseShearKeyDirection>> x2Ix5CSkw3K;

	private static object ip2aDq6NO9HayHZnmMlW;

	public static List<PinnedBaseSteelPreset> Materials
	{
		[CompilerGenerated]
		get
		{
			return cF8x8pExBK4;
		}
	}

	public static List<PinnedBaseSectionPreset> Sections
	{
		[CompilerGenerated]
		get
		{
			return jowx8twdOTv;
		}
	}

	public static List<PinnedBaseConcretePreset> Concretes
	{
		[CompilerGenerated]
		get
		{
			return A79x8zvHZ8A;
		}
	}

	public static List<PinnedBaseBoltSizePreset> BoltSizes
	{
		[CompilerGenerated]
		get
		{
			return wh4x5VJghfc;
		}
	}

	public static List<PinnedBaseAnchorSteelPreset> AnchorSteels
	{
		[CompilerGenerated]
		get
		{
			return a8Yx5ntBn8r;
		}
	}

	public static List<PinnedBaseWeldRodPreset> WeldRods
	{
		[CompilerGenerated]
		get
		{
			return tDVx5sA2ePA;
		}
	}

	public static List<PinnedBaseOptionItem<PinnedBaseAnchorType>> AnchorTypes
	{
		[CompilerGenerated]
		get
		{
			return s1Lx5H2mY0R;
		}
	}

	public static List<PinnedBaseOptionItem<PinnedBaseLoadNature>> LoadNatures
	{
		[CompilerGenerated]
		get
		{
			return PAkx5UeTUYv;
		}
	}

	public static List<PinnedBaseOptionItem<PinnedBaseWeldMethod>> WeldMethods
	{
		[CompilerGenerated]
		get
		{
			return FODx5LfdSS5;
		}
	}

	public static List<PinnedBaseOptionItem<PinnedBaseShearKeyDirection>> ShearKeyDirections
	{
		[CompilerGenerated]
		get
		{
			return x2Ix5CSkw3K;
		}
	}

	static PinnedBasePresetCatalog()
	{
		cF8x8pExBK4 = new List<PinnedBaseSteelPreset>
		{
			new PinnedBaseSteelPreset
			{
				Name = "CCT34",
				DisplayText = "CCT34 (fy = 220, fu = 340 MPa)",
				FyMpa = 220.0,
				FuMpa = 340.0
			},
			new PinnedBaseSteelPreset
			{
				Name = "CCT38",
				DisplayText = "CCT38 (fy = 240, fu = 380 MPa)",
				FyMpa = 240.0,
				FuMpa = 380.0
			},
			new PinnedBaseSteelPreset
			{
				Name = "SS400",
				DisplayText = "SS400 (fy = 235, fu = 400 MPa)",
				FyMpa = 235.0,
				FuMpa = 400.0
			},
			new PinnedBaseSteelPreset
			{
				Name = "Q235",
				DisplayText = "Q235 (fy = 235, fu = 375 MPa)",
				FyMpa = 235.0,
				FuMpa = 375.0
			},
			new PinnedBaseSteelPreset
			{
				Name = "Q345",
				DisplayText = "Q345 (fy = 345, fu = 470 MPa)",
				FyMpa = 345.0,
				FuMpa = 470.0
			},
			new PinnedBaseSteelPreset
			{
				Name = "SM490",
				DisplayText = "SM490 (fy = 325, fu = 490 MPa)",
				FyMpa = 325.0,
				FuMpa = 490.0
			},
			new PinnedBaseSteelPreset
			{
				Name = "A36",
				DisplayText = "A36 (fy = 250, fu = 400 MPa)",
				FyMpa = 250.0,
				FuMpa = 400.0
			},
			new PinnedBaseSteelPreset
			{
				Name = "A572-Gr50",
				DisplayText = "A572 Gr.50 (fy = 345, fu = 450 MPa)",
				FyMpa = 345.0,
				FuMpa = 450.0
			},
			new PinnedBaseSteelPreset
			{
				Name = "-- Custom --",
				DisplayText = "-- Tùy chỉnh thông số --",
				FyMpa = 240.0,
				FuMpa = 380.0
			}
		};
		jowx8twdOTv = new List<PinnedBaseSectionPreset>
		{
			new PinnedBaseSectionPreset
			{
				Name = "H318x248x5x10",
				DisplayText = "H318x248x5x10 (mẫu CT1)",
				HeightMm = 318.0,
				FlangeWidthMm = 248.0,
				WebThicknessMm = 5.0,
				FlangeThicknessMm = 10.0
			},
			new PinnedBaseSectionPreset
			{
				Name = "H388x184x5x8",
				DisplayText = "H388x184x5x8 (mẫu CT1-310)",
				HeightMm = 388.0,
				FlangeWidthMm = 184.0,
				WebThicknessMm = 5.0,
				FlangeThicknessMm = 8.0
			},
			new PinnedBaseSectionPreset
			{
				Name = "H200x200x8x12",
				DisplayText = "H200x200x8x12",
				HeightMm = 200.0,
				FlangeWidthMm = 200.0,
				WebThicknessMm = 8.0,
				FlangeThicknessMm = 12.0
			},
			new PinnedBaseSectionPreset
			{
				Name = "H250x250x9x14",
				DisplayText = "H250x250x9x14",
				HeightMm = 250.0,
				FlangeWidthMm = 250.0,
				WebThicknessMm = 9.0,
				FlangeThicknessMm = 14.0
			},
			new PinnedBaseSectionPreset
			{
				Name = "H300x300x10x15",
				DisplayText = "H300x300x10x15",
				HeightMm = 300.0,
				FlangeWidthMm = 300.0,
				WebThicknessMm = 10.0,
				FlangeThicknessMm = 15.0
			},
			new PinnedBaseSectionPreset
			{
				Name = "H350x350x12x19",
				DisplayText = "H350x350x12x19",
				HeightMm = 350.0,
				FlangeWidthMm = 350.0,
				WebThicknessMm = 12.0,
				FlangeThicknessMm = 19.0
			},
			new PinnedBaseSectionPreset
			{
				Name = "H400x400x13x21",
				DisplayText = "H400x400x13x21",
				HeightMm = 400.0,
				FlangeWidthMm = 400.0,
				WebThicknessMm = 13.0,
				FlangeThicknessMm = 21.0
			},
			new PinnedBaseSectionPreset
			{
				Name = "I300x150x6.5x9",
				DisplayText = "I300x150x6.5x9",
				HeightMm = 300.0,
				FlangeWidthMm = 150.0,
				WebThicknessMm = 6.5,
				FlangeThicknessMm = 9.0
			},
			new PinnedBaseSectionPreset
			{
				Name = "I400x200x8x13",
				DisplayText = "I400x200x8x13",
				HeightMm = 400.0,
				FlangeWidthMm = 200.0,
				WebThicknessMm = 8.0,
				FlangeThicknessMm = 13.0
			},
			new PinnedBaseSectionPreset
			{
				Name = "I500x200x10x16",
				DisplayText = "I500x200x10x16",
				HeightMm = 500.0,
				FlangeWidthMm = 200.0,
				WebThicknessMm = 10.0,
				FlangeThicknessMm = 16.0
			},
			new PinnedBaseSectionPreset
			{
				Name = "-- Custom --",
				DisplayText = "-- Nhập tay kích thước --",
				HeightMm = 300.0,
				FlangeWidthMm = 200.0,
				WebThicknessMm = 8.0,
				FlangeThicknessMm = 12.0
			}
		};
		A79x8zvHZ8A = new List<PinnedBaseConcretePreset>
		{
			new PinnedBaseConcretePreset
			{
				Name = "B12.5",
				DisplayText = "B12.5 (Rb = 7.5, Rbt = 0.66 MPa)",
				RbMpa = 7.5,
				RbtMpa = 0.66
			},
			new PinnedBaseConcretePreset
			{
				Name = "B15",
				DisplayText = "B15 (Rb = 8.5, Rbt = 0.75 MPa)",
				RbMpa = 8.5,
				RbtMpa = 0.75
			},
			new PinnedBaseConcretePreset
			{
				Name = "B20",
				DisplayText = "B20 (Rb = 11.5, Rbt = 0.90 MPa)",
				RbMpa = 11.5,
				RbtMpa = 0.9
			},
			new PinnedBaseConcretePreset
			{
				Name = "B22.5",
				DisplayText = "B22.5 (Rb = 13.0, Rbt = 0.975 MPa)",
				RbMpa = 13.0,
				RbtMpa = 0.975
			},
			new PinnedBaseConcretePreset
			{
				Name = "B25",
				DisplayText = "B25 (Rb = 14.5, Rbt = 1.05 MPa)",
				RbMpa = 14.5,
				RbtMpa = 1.05
			},
			new PinnedBaseConcretePreset
			{
				Name = "B30",
				DisplayText = "B30 (Rb = 17.0, Rbt = 1.15 MPa)",
				RbMpa = 17.0,
				RbtMpa = 1.15
			},
			new PinnedBaseConcretePreset
			{
				Name = "B35",
				DisplayText = "B35 (Rb = 19.5, Rbt = 1.30 MPa)",
				RbMpa = 19.5,
				RbtMpa = 1.3
			},
			new PinnedBaseConcretePreset
			{
				Name = "B40",
				DisplayText = "B40 (Rb = 22.0, Rbt = 1.40 MPa)",
				RbMpa = 22.0,
				RbtMpa = 1.4
			},
			new PinnedBaseConcretePreset
			{
				Name = "-- Custom --",
				DisplayText = "-- Tùy chỉnh Rb, Rbt --",
				RbMpa = 13.0,
				RbtMpa = 0.975
			}
		};
		wh4x5VJghfc = new List<PinnedBaseBoltSizePreset>
		{
			new PinnedBaseBoltSizePreset
			{
				Name = "M12",
				DiameterMm = 12.0,
				AsaMm2 = 84.3
			},
			new PinnedBaseBoltSizePreset
			{
				Name = "M16",
				DiameterMm = 16.0,
				AsaMm2 = 157.0
			},
			new PinnedBaseBoltSizePreset
			{
				Name = "M20",
				DiameterMm = 20.0,
				AsaMm2 = 245.0
			},
			new PinnedBaseBoltSizePreset
			{
				Name = "M22",
				DiameterMm = 22.0,
				AsaMm2 = 303.0
			},
			new PinnedBaseBoltSizePreset
			{
				Name = "M24",
				DiameterMm = 24.0,
				AsaMm2 = 353.0
			},
			new PinnedBaseBoltSizePreset
			{
				Name = "M27",
				DiameterMm = 27.0,
				AsaMm2 = 459.0
			},
			new PinnedBaseBoltSizePreset
			{
				Name = "M30",
				DiameterMm = 30.0,
				AsaMm2 = 561.0
			},
			new PinnedBaseBoltSizePreset
			{
				Name = "M36",
				DiameterMm = 36.0,
				AsaMm2 = 817.0
			},
			new PinnedBaseBoltSizePreset
			{
				Name = "M42",
				DiameterMm = 42.0,
				AsaMm2 = 1121.0
			},
			new PinnedBaseBoltSizePreset
			{
				Name = "M48",
				DiameterMm = 48.0,
				AsaMm2 = 1473.0
			}
		};
		a8Yx5ntBn8r = new List<PinnedBaseAnchorSteelPreset>
		{
			new PinnedBaseAnchorSteelPreset
			{
				Name = "4.6",
				DisplayText = "Cấp 4.6 (fy = 240 MPa → fba = 192)",
				FyMpa = 240.0
			},
			new PinnedBaseAnchorSteelPreset
			{
				Name = "5.6",
				DisplayText = "Cấp 5.6 (fy = 300 MPa → fba = 240)",
				FyMpa = 300.0
			},
			new PinnedBaseAnchorSteelPreset
			{
				Name = "6.6",
				DisplayText = "Cấp 6.6 (fy = 360 MPa → fba = 288)",
				FyMpa = 360.0
			},
			new PinnedBaseAnchorSteelPreset
			{
				Name = "8.8",
				DisplayText = "Cấp 8.8 (fy = 640 MPa → fba = 512)",
				FyMpa = 640.0
			},
			new PinnedBaseAnchorSteelPreset
			{
				Name = "S235C",
				DisplayText = "S235C (fy = 235 MPa → fba = 188)",
				FyMpa = 235.0
			},
			new PinnedBaseAnchorSteelPreset
			{
				Name = "CCT38",
				DisplayText = "CCT38 (fy = 240 MPa → fba = 192)",
				FyMpa = 240.0
			},
			new PinnedBaseAnchorSteelPreset
			{
				Name = "CB300-V",
				DisplayText = "CB300-V (fy = 300 MPa → fba = 240)",
				FyMpa = 300.0
			},
			new PinnedBaseAnchorSteelPreset
			{
				Name = "CB400-V",
				DisplayText = "CB400-V (fy = 400 MPa → fba = 320)",
				FyMpa = 400.0
			},
			new PinnedBaseAnchorSteelPreset
			{
				Name = "-- Custom --",
				DisplayText = "-- Tùy chỉnh fy --",
				FyMpa = 300.0
			}
		};
		tDVx5sA2ePA = new List<PinnedBaseWeldRodPreset>
		{
			new PinnedBaseWeldRodPreset
			{
				Name = "N42",
				DisplayText = "N42 / E42 (fwun = 410 MPa → fwf = 180)",
				FwunMpa = 410.0
			},
			new PinnedBaseWeldRodPreset
			{
				Name = "N46",
				DisplayText = "N46 / E46 (fwun = 450 MPa → fwf = 198)",
				FwunMpa = 450.0
			},
			new PinnedBaseWeldRodPreset
			{
				Name = "N50",
				DisplayText = "N50 / E50 (fwun = 490 MPa → fwf = 215)",
				FwunMpa = 490.0
			},
			new PinnedBaseWeldRodPreset
			{
				Name = "N60",
				DisplayText = "N60 / E60 (fwun = 590 MPa → fwf = 240)",
				FwunMpa = 590.0
			},
			new PinnedBaseWeldRodPreset
			{
				Name = "-- Custom --",
				DisplayText = "-- Tùy chỉnh fwun --",
				FwunMpa = 410.0
			}
		};
		s1Lx5H2mY0R = new List<PinnedBaseOptionItem<PinnedBaseAnchorType>>
		{
			new PinnedBaseOptionItem<PinnedBaseAnchorType>
			{
				Value = PinnedBaseAnchorType.LShaped,
				DisplayName = "Chữ L (H = 25db)"
			},
			new PinnedBaseOptionItem<PinnedBaseAnchorType>
			{
				Value = PinnedBaseAnchorType.PlateFixed,
				DisplayName = "Bản neo, không tháo (H = 15db)"
			},
			new PinnedBaseOptionItem<PinnedBaseAnchorType>
			{
				Value = PinnedBaseAnchorType.PlateRemovable,
				DisplayName = "Bản neo, tháo được (H = 30db)"
			},
			new PinnedBaseOptionItem<PinnedBaseAnchorType>
			{
				Value = PinnedBaseAnchorType.Straight,
				DisplayName = "Thẳng, lỗ khoan (H = 10db)"
			},
			new PinnedBaseOptionItem<PinnedBaseAnchorType>
			{
				Value = PinnedBaseAnchorType.Cone,
				DisplayName = "Đầu côn (H = 10db)"
			}
		};
		PAkx5UeTUYv = new List<PinnedBaseOptionItem<PinnedBaseLoadNature>>
		{
			new PinnedBaseOptionItem<PinnedBaseLoadNature>
			{
				Value = PinnedBaseLoadNature.Static,
				DisplayName = "Tải tĩnh (k0 = 1.05, F = 0.75P)"
			},
			new PinnedBaseOptionItem<PinnedBaseLoadNature>
			{
				Value = PinnedBaseLoadNature.Dynamic,
				DisplayName = "Tải động (k0 = 1.35, F = 1.10P)"
			},
			new PinnedBaseOptionItem<PinnedBaseLoadNature>
			{
				Value = PinnedBaseLoadNature.TallWind,
				DisplayName = "Công trình cao, gió chủ đạo (k0 = 1.18)"
			}
		};
		FODx5LfdSS5 = new List<PinnedBaseOptionItem<PinnedBaseWeldMethod>>
		{
			new PinnedBaseOptionItem<PinnedBaseWeldMethod>
			{
				Value = PinnedBaseWeldMethod.Manual,
				DisplayName = "Hàn tay / cơ giới d < 1.4 (βf = 0.7, βs = 1.0)"
			},
			new PinnedBaseOptionItem<PinnedBaseWeldMethod>
			{
				Value = PinnedBaseWeldMethod.AutoSmallWire,
				DisplayName = "Tự động / cơ giới d = 1.4÷2 (Bảng 42)"
			},
			new PinnedBaseOptionItem<PinnedBaseWeldMethod>
			{
				Value = PinnedBaseWeldMethod.AutoLargeWire,
				DisplayName = "Tự động d = 3÷5, vị trí bằng (Bảng 42)"
			}
		};
		x2Ix5CSkw3K = new List<PinnedBaseOptionItem<PinnedBaseShearKeyDirection>>
		{
			new PinnedBaseOptionItem<PinnedBaseShearKeyDirection>
			{
				Value = PinnedBaseShearKeyDirection.Cross,
				DisplayName = "Chữ thập (chịu Vx và Vy)"
			},
			new PinnedBaseOptionItem<PinnedBaseShearKeyDirection>
			{
				Value = PinnedBaseShearKeyDirection.ResistX,
				DisplayName = "Một bản, chịu Vx"
			},
			new PinnedBaseOptionItem<PinnedBaseShearKeyDirection>
			{
				Value = PinnedBaseShearKeyDirection.ResistY,
				DisplayName = "Một bản, chịu Vy"
			}
		};
	}

	internal static bool x2nx0q6NqI3uyPI8X3K8()
	{
		return ip2aDq6NO9HayHZnmMlW == null;
	}
}
