using System;

namespace HtStructural.Addin.Features.Modeling.HtTank.Core;

public sealed class TankModel
{
	internal static object dZodvJQTvPSlccehm8wB;

	public string Code { get; set; } = "";

	public string Name { get; set; } = "";

	public TankKind Kind { get; set; }

	public TankWallMaterial WallMaterial { get; set; }

	public string ConcreteGrade { get; set; } = "B25";

	public string LeanGrade { get; set; } = "M100";

	public string WaterproofGrade { get; set; } = "W6";

	public double InnerLength { get; set; } = 1600.0;

	public double InnerWidth { get; set; } = 1200.0;

	public double InnerHeight { get; set; } = 1400.0;

	public double BaseThk { get; set; } = 250.0;

	public double WallThk { get; set; } = 200.0;

	public double RoofThk { get; set; } = 150.0;

	public double BaseProjection { get; set; } = 200.0;

	public double LeanThk { get; set; } = 100.0;

	public double LeanExtension { get; set; } = 100.0;

	public double WorkingSpace { get; set; } = 500.0;

	public double GroundToRoof { get; set; } = 50.0;

	public double CoverSoil { get; set; } = 40.0;

	public double CoverInner { get; set; } = 30.0;

	public double HaunchSize { get; set; } = 150.0;

	public double SumpSize { get; set; } = 300.0;

	public double SumpDepth { get; set; } = 300.0;

	public double FloorSlopePercent { get; set; } = 1.0;

	public double ManholeSize { get; set; } = 600.0;

	public int ManholeCount { get; set; } = 1;

	public double AirGap { get; set; } = 200.0;

	public TankRoofType RoofType { get; set; }

	public double SlabWidth { get; set; } = 500.0;

	public double SlabGap { get; set; } = 10.0;

	public double SlabBearing { get; set; } = 110.0;

	public double TopBeamHeight { get; set; }

	public double BottomBeamHeight { get; set; }

	public double ManholeCurbHeight { get; set; } = 100.0;

	public double ManholeCurbThk { get; set; } = 100.0;

	public double TeeDip { get; set; } = 400.0;

	public double[] CompartmentRatios { get; set; } = new double[1] { 1.0 };

	public double DividerThk { get; set; } = 150.0;

	public double DividerOpeningWidth { get; set; } = 200.0;

	public double DividerOpeningHeight { get; set; } = 200.0;

	public int Persons { get; set; } = 5;

	public bool LockDimensions { get; set; }

	public double WaterDepth { get; set; } = 1200.0;

	public double LengthWidthRatio { get; set; } = 3.0;

	public double MinInnerWidth { get; set; } = 900.0;

	public double MinInnerLength { get; set; } = 1500.0;

	public double MinVolume { get; set; } = 3.0;

	public double DesignVolume { get; set; }

	public double KDays { get; set; } = 2.0;

	public double FlowPerCapita { get; set; } = 150.0;

	public double CoeffA { get; set; } = 0.45;

	public double SludgeDays { get; set; } = 180.0;

	public double MoistureW1 { get; set; } = 95.0;

	public double MoistureW2 { get; set; } = 90.0;

	public double CoeffB { get; set; } = 0.7;

	public double CoeffC { get; set; } = 1.2;

	public double DistanceToHouse { get; set; } = 4000.0;

	public bool NearWaterSource { get; set; }

	public bool NearSepticTank { get; set; }

	public bool SharedFoundationPit { get; set; }

	public TankModel Clone()
	{
		TankModel tankModel = (TankModel)MemberwiseClone();
		tankModel.CompartmentRatios = (double[])CompartmentRatios.Clone();
		return tankModel;
	}

	public bool IsBrick()
	{
		return WallMaterial == TankWallMaterial.Brick;
	}

	public bool IsPrecast()
	{
		return RoofType == TankRoofType.PrecastSlabs;
	}

	public double BeamTop()
	{
		if (!IsBrick())
		{
			return 0.0;
		}
		return Math.Max(0.0, TopBeamHeight);
	}

	public double BeamBottom()
	{
		if (!IsBrick())
		{
			return 0.0;
		}
		return Math.Max(0.0, BottomBeamHeight);
	}

	public int ManholesEffective()
	{
		if (!IsPrecast())
		{
			return Math.Max(0, ManholeCount);
		}
		return 0;
	}

	public void SlabLayout(out int count, out double width, out double length)
	{
		double num = InnerLength + 2.0 * WallThk;
		double num2 = Math.Max(200.0, SlabWidth);
		count = Math.Max(1, (int)Math.Ceiling((num + SlabGap) / (num2 + SlabGap) - 1E-09));
		width = (num - (double)(count - 1) * SlabGap) / (double)count;
		length = InnerWidth + 2.0 * Math.Min(SlabBearing, WallThk);
	}

	internal static bool lCoqXrQTBY9iZ730Dppf()
	{
		return dZodvJQTvPSlccehm8wB == null;
	}
}
