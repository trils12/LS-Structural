using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.HtTank.Core;

public static class TankPresetLibrary
{
	private static object WXynjmQT0hsPqH0ghoBL;

	public static IList<string> Codes => new string[6] { "BN-01", "BN-02", "BN-04", "TH-01", "TH-02", "TH-03" };

	public static string VVNeSjcIf7u(string string_0)
	{
		if (fLueSTyk5Py(string_0, "BN-01"))
		{
			return "BN-01 - Bể nước ngầm BTCT (1 ngăn)";
		}
		if (fLueSTyk5Py(string_0, "BN-02"))
		{
			return "BN-02 - Bể nước ngầm BTCT (2 ngăn SH + PCCC)";
		}
		if (!fLueSTyk5Py(string_0, "BN-04"))
		{
			if (fLueSTyk5Py(string_0, "TH-01"))
			{
				return "TH-01 - Bể tự hoại 3 ngăn BTCT";
			}
			if (fLueSTyk5Py(string_0, "TH-02"))
			{
				return "TH-02 - Bể tự hoại 2 ngăn BTCT";
			}
			if (fLueSTyk5Py(string_0, "TH-03"))
			{
				return "TH-03 - Bể tự hoại 3 ngăn xây gạch";
			}
			return string_0 ?? "";
		}
		return "BN-04 - Bể nước ngầm xây gạch";
	}

	public static TankModel dZZeSNYwTCb(string string_0)
	{
		if (fLueSTyk5Py(string_0, "BN-02"))
		{
			return uPOeS3TSkiV();
		}
		if (!fLueSTyk5Py(string_0, "BN-04"))
		{
			if (!fLueSTyk5Py(string_0, "TH-02"))
			{
				if (fLueSTyk5Py(string_0, "TH-03"))
				{
					return y2ZeSDB0Ryc();
				}
				if (!fLueSTyk5Py(string_0, "TH-01"))
				{
					return kOpeSb0NQiR();
				}
				return daoeSBd4PIs();
			}
			return OnWeSJ7EK6b();
		}
		return GKLeSPbgCFI();
	}

	public static TankRebarConfig lnveScPxvPu(string string_0)
	{
		if (!fLueSTyk5Py(string_0, "BN-02"))
		{
			if (!fLueSTyk5Py(string_0, "BN-04"))
			{
				if (!fLueSTyk5Py(string_0, "TH-03"))
				{
					if (fLueSTyk5Py(string_0, "TH-01") || fLueSTyk5Py(string_0, "TH-02"))
					{
						return S68eSGpDgJH();
					}
					return cJreSvwvpwt();
				}
				return BVleSRViyU5();
			}
			return BVleSRViyU5();
		}
		return fpYeSZ4iSaF();
	}

	private static bool fLueSTyk5Py(string string_0, string string_1)
	{
		return string.Equals(string_0, string_1, StringComparison.OrdinalIgnoreCase);
	}

	public static TankModel uPOeS3TSkiV()
	{
		TankModel tankModel = kOpeSb0NQiR();
		tankModel.Code = "BN-02";
		tankModel.Name = "Be nuoc ngam BTCT 2 ngan (sinh hoat + PCCC)";
		tankModel.InnerLength = 3200.0;
		tankModel.InnerWidth = 2000.0;
		tankModel.InnerHeight = 1800.0;
		tankModel.BaseThk = 300.0;
		tankModel.WallThk = 250.0;
		tankModel.RoofThk = 150.0;
		tankModel.CompartmentRatios = new double[2] { 0.5, 0.5 };
		tankModel.DividerThk = 200.0;
		tankModel.DividerOpeningWidth = 300.0;
		tankModel.DividerOpeningHeight = 300.0;
		tankModel.ManholeCount = 2;
		return tankModel;
	}

	public static TankRebarConfig fpYeSZ4iSaF()
	{
		TankRebarConfig tankRebarConfig = cJreSvwvpwt();
		tankRebarConfig.BaseMain = new TankRebarSpec(12, 150.0);
		tankRebarConfig.WallVertical = new TankRebarSpec(12, 150.0);
		tankRebarConfig.WallHorizontal = new TankRebarSpec(12, 150.0);
		tankRebarConfig.RoofMain = new TankRebarSpec(12, 150.0);
		tankRebarConfig.DividerVertical = new TankRebarSpec(10, 150.0);
		tankRebarConfig.DividerHorizontal = new TankRebarSpec(10, 150.0);
		return tankRebarConfig;
	}

	public static TankModel GKLeSPbgCFI()
	{
		TankModel tankModel = kOpeSb0NQiR();
		tankModel.Code = "BN-04";
		tankModel.Name = "Be nuoc ngam xay gach (day + nap BTCT)";
		tankModel.ConcreteGrade = "B20";
		tankModel.WallMaterial = TankWallMaterial.Brick;
		tankModel.WallThk = 220.0;
		tankModel.BaseThk = 200.0;
		tankModel.RoofThk = 120.0;
		tankModel.BaseProjection = 100.0;
		tankModel.HaunchSize = 0.0;
		tankModel.SumpSize = 250.0;
		tankModel.SumpDepth = 150.0;
		tankModel.TopBeamHeight = 150.0;
		tankModel.BottomBeamHeight = 150.0;
		return tankModel;
	}

	public static TankRebarConfig BVleSRViyU5()
	{
		return new TankRebarConfig
		{
			BaseMain = new TankRebarSpec(10, 150.0),
			BaseLayers = 2,
			RoofMain = new TankRebarSpec(10, 150.0),
			RoofLayers = 2,
			RoofManholeTrim = new TankRebarSpec(10, 1.0, 0.0, 2),
			BeamMain = new TankRebarSpec(14, 1.0, 0.0, 4),
			BeamStirrup = new TankRebarSpec(6, 200.0),
			SlabMain = new TankRebarSpec(8, 150.0),
			SlabDist = new TankRebarSpec(6, 200.0),
			SlabLift = new TankRebarSpec(6, 1.0, 0.0, 2)
		};
	}

	public static TankModel OnWeSJ7EK6b()
	{
		TankModel tankModel = daoeSBd4PIs();
		tankModel.Code = "TH-02";
		tankModel.Name = "Be tu hoai 2 ngan BTCT";
		tankModel.CompartmentRatios = new double[2]
		{
			2.0 / 3.0,
			1.0 / 3.0
		};
		tankModel.ManholeCount = 2;
		return tankModel;
	}

	public static TankModel y2ZeSDB0Ryc()
	{
		TankModel tankModel = daoeSBd4PIs();
		tankModel.Code = "TH-03";
		tankModel.Name = "Be tu hoai 3 ngan xay gach";
		tankModel.ConcreteGrade = "B20";
		tankModel.WallMaterial = TankWallMaterial.Brick;
		tankModel.WallThk = 220.0;
		tankModel.BaseThk = 150.0;
		tankModel.RoofThk = 80.0;
		tankModel.DividerThk = 110.0;
		tankModel.TopBeamHeight = 150.0;
		tankModel.BottomBeamHeight = 150.0;
		return tankModel;
	}

	public static TankModel kOpeSb0NQiR()
	{
		TankModel tankModel = new TankModel();
		tankModel.Code = "BN-01";
		tankModel.Name = "Be nuoc ngam BTCT 1 ngan";
		tankModel.Kind = TankKind.UndergroundWater;
		tankModel.ConcreteGrade = "B25";
		tankModel.LeanGrade = "M100";
		tankModel.WaterproofGrade = "W6";
		tankModel.InnerLength = 1600.0;
		tankModel.InnerWidth = 1200.0;
		tankModel.InnerHeight = 1400.0;
		tankModel.BaseThk = 250.0;
		tankModel.WallThk = 200.0;
		tankModel.RoofThk = 150.0;
		tankModel.BaseProjection = 200.0;
		tankModel.LeanThk = 100.0;
		tankModel.CoverSoil = 40.0;
		tankModel.CoverInner = 30.0;
		tankModel.HaunchSize = 150.0;
		tankModel.SumpSize = 300.0;
		tankModel.SumpDepth = 300.0;
		tankModel.FloorSlopePercent = 1.0;
		tankModel.ManholeSize = 600.0;
		tankModel.ManholeCount = 1;
		tankModel.AirGap = 200.0;
		tankModel.CompartmentRatios = new double[1] { 1.0 };
		return tankModel;
	}

	public static TankRebarConfig cJreSvwvpwt()
	{
		return new TankRebarConfig
		{
			BaseMain = new TankRebarSpec(12, 150.0),
			BaseLayers = 2,
			BaseChair = new TankRebarSpec(10, 1000.0),
			BaseUbar = new TankRebarSpec(10, 150.0),
			WallVertical = new TankRebarSpec(12, 150.0),
			WallHorizontal = new TankRebarSpec(10, 150.0),
			WallLayers = 2,
			WallTie = new TankRebarSpec(6, 450.0, 450.0),
			Haunch = new TankRebarSpec(10, 150.0),
			RoofMain = new TankRebarSpec(10, 150.0),
			RoofLayers = 2,
			RoofManholeTrim = new TankRebarSpec(12, 1.0, 0.0, 2)
		};
	}

	public static TankModel daoeSBd4PIs()
	{
		TankModel tankModel = new TankModel();
		tankModel.Code = "TH-01";
		tankModel.Name = "Be tu hoai 3 ngan BTCT";
		tankModel.Kind = TankKind.Septic;
		tankModel.ConcreteGrade = "B20";
		tankModel.LeanGrade = "M100";
		tankModel.WaterproofGrade = "W6";
		tankModel.BaseThk = 200.0;
		tankModel.WallThk = 200.0;
		tankModel.RoofThk = 80.0;
		tankModel.RoofType = TankRoofType.PrecastSlabs;
		tankModel.SlabWidth = 500.0;
		tankModel.BaseProjection = 100.0;
		tankModel.LeanThk = 100.0;
		tankModel.CoverSoil = 40.0;
		tankModel.CoverInner = 30.0;
		tankModel.HaunchSize = 0.0;
		tankModel.SumpSize = 0.0;
		tankModel.SumpDepth = 0.0;
		tankModel.FloorSlopePercent = 0.0;
		tankModel.ManholeSize = 600.0;
		tankModel.ManholeCount = 3;
		tankModel.AirGap = 200.0;
		tankModel.WaterDepth = 1200.0;
		tankModel.Persons = 5;
		tankModel.LockDimensions = false;
		tankModel.CompartmentRatios = new double[3] { 0.5, 0.25, 0.25 };
		tankModel.DividerThk = 150.0;
		tankModel.DividerOpeningWidth = 200.0;
		tankModel.DividerOpeningHeight = 200.0;
		tankModel.DistanceToHouse = 4000.0;
		return tankModel;
	}

	public static TankRebarConfig S68eSGpDgJH()
	{
		return new TankRebarConfig
		{
			BaseMain = new TankRebarSpec(10, 200.0),
			BaseLayers = 2,
			WallVertical = new TankRebarSpec(10, 200.0),
			WallHorizontal = new TankRebarSpec(10, 200.0),
			WallLayers = 2,
			DividerVertical = new TankRebarSpec(8, 200.0),
			DividerHorizontal = new TankRebarSpec(8, 200.0),
			RoofMain = new TankRebarSpec(10, 150.0),
			RoofLayers = 2,
			RoofManholeTrim = new TankRebarSpec(12, 1.0, 0.0, 2),
			SlabMain = new TankRebarSpec(8, 150.0),
			SlabDist = new TankRebarSpec(6, 200.0),
			SlabLift = new TankRebarSpec(6, 1.0, 0.0, 2)
		};
	}

	internal static bool d2j0CZQT2pp7e0QAfMg4()
	{
		return WXynjmQT0hsPqH0ghoBL == null;
	}
}
