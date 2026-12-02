using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Management.Lookup;

public static class SectionLookupTables
{
	[CompilerGenerated]
	private static readonly List<RebarInfo> Sg8LRIEMtgU;

	[CompilerGenerated]
	private static readonly List<SteelProfileData> HQnLRystILd;

	internal static object OHFW08wyBrRIqEAJXRna;

	public static List<RebarInfo> Rebars
	{
		[CompilerGenerated]
		get
		{
			return Sg8LRIEMtgU;
		}
	}

	public static List<SteelProfileData> Profiles
	{
		[CompilerGenerated]
		get
		{
			return HQnLRystILd;
		}
	}

	static SectionLookupTables()
	{
		Sg8LRIEMtgU = new List<RebarInfo>
		{
			new RebarInfo
			{
				Diameter = 6,
				Area = 28.27,
				Weight = 0.222
			},
			new RebarInfo
			{
				Diameter = 8,
				Area = 50.27,
				Weight = 0.395
			},
			new RebarInfo
			{
				Diameter = 10,
				Area = 78.54,
				Weight = 0.617
			},
			new RebarInfo
			{
				Diameter = 12,
				Area = 113.1,
				Weight = 0.888
			},
			new RebarInfo
			{
				Diameter = 14,
				Area = 153.94,
				Weight = 1.208
			},
			new RebarInfo
			{
				Diameter = 16,
				Area = 201.06,
				Weight = 1.578
			},
			new RebarInfo
			{
				Diameter = 18,
				Area = 254.47,
				Weight = 2.0
			},
			new RebarInfo
			{
				Diameter = 20,
				Area = 314.16,
				Weight = 2.466
			},
			new RebarInfo
			{
				Diameter = 22,
				Area = 380.13,
				Weight = 2.984
			},
			new RebarInfo
			{
				Diameter = 25,
				Area = 490.87,
				Weight = 3.853
			},
			new RebarInfo
			{
				Diameter = 28,
				Area = 615.75,
				Weight = 4.834
			},
			new RebarInfo
			{
				Diameter = 32,
				Area = 804.25,
				Weight = 6.313
			},
			new RebarInfo
			{
				Diameter = 36,
				Area = 1017.88,
				Weight = 7.99
			},
			new RebarInfo
			{
				Diameter = 40,
				Area = 1256.64,
				Weight = 9.865
			}
		};
		HQnLRystILd = new List<SteelProfileData>
		{
			new SteelProfileData
			{
				Name = "I100",
				Type = "I",
				H = 100.0,
				B = 55.0,
				D = 4.5,
				T = 8.0,
				Area = 12.0,
				Weight = 9.46,
				Ix = 196.0,
				Iy = 17.9,
				Wx = 39.2,
				Wy = 6.5,
				IxRadius = 4.04,
				IyRadius = 1.22
			},
			new SteelProfileData
			{
				Name = "I120",
				Type = "I",
				H = 120.0,
				B = 74.0,
				D = 5.0,
				T = 8.4,
				Area = 14.2,
				Weight = 11.5,
				Ix = 350.0,
				Iy = 27.9,
				Wx = 58.3,
				Wy = 7.54,
				IxRadius = 4.96,
				IyRadius = 1.4
			},
			new SteelProfileData
			{
				Name = "I150",
				Type = "I",
				H = 150.0,
				B = 75.0,
				D = 5.5,
				T = 9.5,
				Area = 21.2,
				Weight = 16.6,
				Ix = 825.0,
				Iy = 56.4,
				Wx = 110.0,
				Wy = 15.0,
				IxRadius = 6.24,
				IyRadius = 1.63
			},
			new SteelProfileData
			{
				Name = "I180",
				Type = "I",
				H = 180.0,
				B = 90.0,
				D = 6.0,
				T = 10.5,
				Area = 28.7,
				Weight = 22.5,
				Ix = 1660.0,
				Iy = 115.0,
				Wx = 184.0,
				Wy = 25.6,
				IxRadius = 7.6,
				IyRadius = 2.0
			},
			new SteelProfileData
			{
				Name = "I200",
				Type = "I",
				H = 200.0,
				B = 100.0,
				D = 7.0,
				T = 11.4,
				Area = 33.5,
				Weight = 26.3,
				Ix = 2370.0,
				Iy = 158.0,
				Wx = 237.0,
				Wy = 31.5,
				IxRadius = 8.41,
				IyRadius = 2.17
			},
			new SteelProfileData
			{
				Name = "I240",
				Type = "I",
				H = 240.0,
				B = 115.0,
				D = 7.5,
				T = 12.5,
				Area = 46.1,
				Weight = 36.2,
				Ix = 4850.0,
				Iy = 318.0,
				Wx = 404.0,
				Wy = 55.3,
				IxRadius = 10.3,
				IyRadius = 2.63
			},
			new SteelProfileData
			{
				Name = "I300",
				Type = "I",
				H = 300.0,
				B = 135.0,
				D = 9.0,
				T = 15.0,
				Area = 62.7,
				Weight = 49.2,
				Ix = 9800.0,
				Iy = 541.0,
				Wx = 653.0,
				Wy = 80.1,
				IxRadius = 12.5,
				IyRadius = 2.94
			},
			new SteelProfileData
			{
				Name = "I360",
				Type = "I",
				H = 360.0,
				B = 145.0,
				D = 10.0,
				T = 16.0,
				Area = 81.9,
				Weight = 64.3,
				Ix = 18100.0,
				Iy = 788.0,
				Wx = 1010.0,
				Wy = 109.0,
				IxRadius = 14.8,
				IyRadius = 3.1
			},
			new SteelProfileData
			{
				Name = "I400",
				Type = "I",
				H = 400.0,
				B = 155.0,
				D = 10.5,
				T = 18.0,
				Area = 98.4,
				Weight = 77.2,
				Ix = 26300.0,
				Iy = 1120.0,
				Wx = 1315.0,
				Wy = 145.0,
				IxRadius = 16.3,
				IyRadius = 3.37
			},
			new SteelProfileData
			{
				Name = "H100x100",
				Type = "H",
				H = 100.0,
				B = 100.0,
				D = 6.0,
				T = 8.0,
				Area = 21.9,
				Weight = 17.2,
				Ix = 383.0,
				Iy = 134.0,
				Wx = 76.6,
				Wy = 26.8,
				IxRadius = 4.18,
				IyRadius = 2.47
			},
			new SteelProfileData
			{
				Name = "H125x125",
				Type = "H",
				H = 125.0,
				B = 125.0,
				D = 6.5,
				T = 9.0,
				Area = 30.3,
				Weight = 23.8,
				Ix = 847.0,
				Iy = 293.0,
				Wx = 136.0,
				Wy = 46.9,
				IxRadius = 5.29,
				IyRadius = 3.11
			},
			new SteelProfileData
			{
				Name = "H150x150",
				Type = "H",
				H = 150.0,
				B = 150.0,
				D = 7.0,
				T = 10.0,
				Area = 40.5,
				Weight = 31.9,
				Ix = 1640.0,
				Iy = 563.0,
				Wx = 219.0,
				Wy = 75.1,
				IxRadius = 6.37,
				IyRadius = 3.73
			},
			new SteelProfileData
			{
				Name = "H200x200",
				Type = "H",
				H = 200.0,
				B = 200.0,
				D = 8.0,
				T = 12.0,
				Area = 63.5,
				Weight = 49.9,
				Ix = 4720.0,
				Iy = 1600.0,
				Wx = 472.0,
				Wy = 160.0,
				IxRadius = 8.62,
				IyRadius = 5.02
			},
			new SteelProfileData
			{
				Name = "H250x250",
				Type = "H",
				H = 250.0,
				B = 250.0,
				D = 9.0,
				T = 14.0,
				Area = 92.2,
				Weight = 72.4,
				Ix = 10800.0,
				Iy = 3650.0,
				Wx = 864.0,
				Wy = 292.0,
				IxRadius = 10.8,
				IyRadius = 6.29
			},
			new SteelProfileData
			{
				Name = "H300x300",
				Type = "H",
				H = 300.0,
				B = 300.0,
				D = 10.0,
				T = 15.0,
				Area = 119.8,
				Weight = 94.0,
				Ix = 20400.0,
				Iy = 6750.0,
				Wx = 1360.0,
				Wy = 450.0,
				IxRadius = 13.0,
				IyRadius = 7.51
			},
			new SteelProfileData
			{
				Name = "H350x350",
				Type = "H",
				H = 350.0,
				B = 350.0,
				D = 12.0,
				T = 19.0,
				Area = 171.9,
				Weight = 135.0,
				Ix = 39800.0,
				Iy = 13600.0,
				Wx = 2280.0,
				Wy = 776.0,
				IxRadius = 15.2,
				IyRadius = 8.84
			},
			new SteelProfileData
			{
				Name = "H400x400",
				Type = "H",
				H = 400.0,
				B = 400.0,
				D = 13.0,
				T = 21.0,
				Area = 218.7,
				Weight = 172.0,
				Ix = 66600.0,
				Iy = 22400.0,
				Wx = 3330.0,
				Wy = 1120.0,
				IxRadius = 17.5,
				IyRadius = 10.1
			},
			new SteelProfileData
			{
				Name = "U50",
				Type = "U",
				H = 50.0,
				B = 32.0,
				D = 4.4,
				T = 7.0,
				Area = 6.16,
				Weight = 4.84,
				Ix = 22.8,
				Iy = 5.61,
				Wx = 9.12,
				Wy = 2.45,
				IxRadius = 1.92,
				IyRadius = 0.95
			},
			new SteelProfileData
			{
				Name = "U80",
				Type = "U",
				H = 80.0,
				B = 40.0,
				D = 4.5,
				T = 7.4,
				Area = 8.98,
				Weight = 7.05,
				Ix = 89.1,
				Iy = 12.8,
				Wx = 22.3,
				Wy = 4.75,
				IxRadius = 3.15,
				IyRadius = 1.19
			},
			new SteelProfileData
			{
				Name = "U100",
				Type = "U",
				H = 100.0,
				B = 46.0,
				D = 4.5,
				T = 7.6,
				Area = 10.9,
				Weight = 8.59,
				Ix = 174.0,
				Iy = 20.4,
				Wx = 34.8,
				Wy = 6.42,
				IxRadius = 4.0,
				IyRadius = 1.37
			},
			new SteelProfileData
			{
				Name = "U120",
				Type = "U",
				H = 120.0,
				B = 52.0,
				D = 4.8,
				T = 7.8,
				Area = 13.3,
				Weight = 10.4,
				Ix = 304.0,
				Iy = 31.2,
				Wx = 50.6,
				Wy = 8.87,
				IxRadius = 4.78,
				IyRadius = 1.53
			},
			new SteelProfileData
			{
				Name = "U140",
				Type = "U",
				H = 140.0,
				B = 58.0,
				D = 4.9,
				T = 8.1,
				Area = 15.6,
				Weight = 12.3,
				Ix = 491.0,
				Iy = 45.4,
				Wx = 70.2,
				Wy = 11.7,
				IxRadius = 5.61,
				IyRadius = 1.7
			},
			new SteelProfileData
			{
				Name = "U160",
				Type = "U",
				H = 160.0,
				B = 64.0,
				D = 5.0,
				T = 8.4,
				Area = 18.1,
				Weight = 14.2,
				Ix = 747.0,
				Iy = 63.3,
				Wx = 93.4,
				Wy = 14.8,
				IxRadius = 6.42,
				IyRadius = 1.87
			},
			new SteelProfileData
			{
				Name = "U180",
				Type = "U",
				H = 180.0,
				B = 70.0,
				D = 5.1,
				T = 8.7,
				Area = 20.7,
				Weight = 16.3,
				Ix = 1090.0,
				Iy = 86.0,
				Wx = 121.0,
				Wy = 18.6,
				IxRadius = 7.24,
				IyRadius = 2.04
			},
			new SteelProfileData
			{
				Name = "U200",
				Type = "U",
				H = 200.0,
				B = 76.0,
				D = 5.2,
				T = 9.0,
				Area = 23.4,
				Weight = 18.4,
				Ix = 1520.0,
				Iy = 113.0,
				Wx = 152.0,
				Wy = 22.8,
				IxRadius = 8.07,
				IyRadius = 2.2
			},
			new SteelProfileData
			{
				Name = "U250",
				Type = "U",
				H = 250.0,
				B = 80.0,
				D = 6.0,
				T = 10.5,
				Area = 30.6,
				Weight = 24.0,
				Ix = 2930.0,
				Iy = 150.0,
				Wx = 234.0,
				Wy = 27.2,
				IxRadius = 9.8,
				IyRadius = 2.21
			},
			new SteelProfileData
			{
				Name = "U300",
				Type = "U",
				H = 300.0,
				B = 85.0,
				D = 7.0,
				T = 11.5,
				Area = 38.7,
				Weight = 30.4,
				Ix = 4980.0,
				Iy = 195.0,
				Wx = 332.0,
				Wy = 33.1,
				IxRadius = 11.3,
				IyRadius = 2.24
			},
			new SteelProfileData
			{
				Name = "L50x5",
				Type = "L",
				H = 50.0,
				B = 50.0,
				D = 5.0,
				T = 5.0,
				Area = 4.8,
				Weight = 3.77,
				Ix = 11.0,
				Iy = 11.0,
				Wx = 3.05,
				Wy = 3.05,
				IxRadius = 1.51,
				IyRadius = 1.51
			},
			new SteelProfileData
			{
				Name = "L63x6",
				Type = "L",
				H = 63.0,
				B = 63.0,
				D = 6.0,
				T = 6.0,
				Area = 7.28,
				Weight = 5.72,
				Ix = 26.7,
				Iy = 26.7,
				Wx = 5.86,
				Wy = 5.86,
				IxRadius = 1.91,
				IyRadius = 1.91
			},
			new SteelProfileData
			{
				Name = "L75x7",
				Type = "L",
				H = 75.0,
				B = 75.0,
				D = 7.0,
				T = 7.0,
				Area = 10.1,
				Weight = 7.96,
				Ix = 52.9,
				Iy = 52.9,
				Wx = 9.89,
				Wy = 9.89,
				IxRadius = 2.29,
				IyRadius = 2.29
			},
			new SteelProfileData
			{
				Name = "L90x8",
				Type = "L",
				H = 90.0,
				B = 90.0,
				D = 8.0,
				T = 8.0,
				Area = 13.9,
				Weight = 10.9,
				Ix = 104.0,
				Iy = 104.0,
				Wx = 16.0,
				Wy = 16.0,
				IxRadius = 2.74,
				IyRadius = 2.74
			},
			new SteelProfileData
			{
				Name = "L100x10",
				Type = "L",
				H = 100.0,
				B = 100.0,
				D = 10.0,
				T = 10.0,
				Area = 19.2,
				Weight = 15.1,
				Ix = 179.0,
				Iy = 179.0,
				Wx = 24.7,
				Wy = 24.7,
				IxRadius = 3.05,
				IyRadius = 3.05
			},
			new SteelProfileData
			{
				Name = "L120x12",
				Type = "L",
				H = 120.0,
				B = 120.0,
				D = 12.0,
				T = 12.0,
				Area = 27.5,
				Weight = 21.6,
				Ix = 369.0,
				Iy = 369.0,
				Wx = 42.9,
				Wy = 42.9,
				IxRadius = 3.66,
				IyRadius = 3.66
			},
			new SteelProfileData
			{
				Name = "L150x15",
				Type = "L",
				H = 150.0,
				B = 150.0,
				D = 15.0,
				T = 15.0,
				Area = 43.0,
				Weight = 33.8,
				Ix = 907.0,
				Iy = 907.0,
				Wx = 84.8,
				Wy = 84.8,
				IxRadius = 4.59,
				IyRadius = 4.59
			},
			new SteelProfileData
			{
				Name = "L200x20",
				Type = "L",
				H = 200.0,
				B = 200.0,
				D = 20.0,
				T = 20.0,
				Area = 77.0,
				Weight = 60.4,
				Ix = 2860.0,
				Iy = 2860.0,
				Wx = 200.0,
				Wy = 200.0,
				IxRadius = 6.1,
				IyRadius = 6.1
			}
		};
	}

	internal static bool MuslSFwyGbJEeAsRCX1e()
	{
		return OHFW08wyBrRIqEAJXRna == null;
	}
}
