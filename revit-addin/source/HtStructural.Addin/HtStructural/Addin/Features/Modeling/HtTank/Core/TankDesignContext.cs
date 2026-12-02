using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Modeling.HtTank.Core;

public sealed class TankDesignContext
{
	[CompilerGenerated]
	private readonly TankModel MwreIITLXO7;

	[CompilerGenerated]
	private readonly TankRebarConfig JkZeIy3kDtN;

	[CompilerGenerated]
	private readonly TankGeometry Y0ueIS0MpSw;

	[CompilerGenerated]
	private readonly List<TankRebarItem> gj5eIW3IUPf;

	[CompilerGenerated]
	private readonly TankQuantitySummary w3HeI8V9aAV;

	[CompilerGenerated]
	private readonly List<TankSpan> OfPeI5YxZBI = new List<TankSpan>();

	[CompilerGenerated]
	private readonly List<TankSpan> kuOeIuAHLmo = new List<TankSpan>();

	[CompilerGenerated]
	private readonly List<TankOpeningRect> NRGeI1Khcy8 = new List<TankOpeningRect>();

	[CompilerGenerated]
	private readonly List<double> RH5eI7rPLCt = new List<double>();

	[CompilerGenerated]
	private readonly List<TankSpan> CYkeIOSRgTZ = new List<TankSpan>();

	[CompilerGenerated]
	private double kqjeIqoioBm;

	[CompilerGenerated]
	private double zH0eIg112KR;

	internal static object c30BFTQc7iRD0bQA5J2U;

	public TankModel Model
	{
		[CompilerGenerated]
		get
		{
			return MwreIITLXO7;
		}
	}

	public TankRebarConfig Config
	{
		[CompilerGenerated]
		get
		{
			return JkZeIy3kDtN;
		}
	}

	public TankGeometry Geometry
	{
		[CompilerGenerated]
		get
		{
			return Y0ueIS0MpSw;
		}
	}

	public List<TankRebarItem> Items
	{
		[CompilerGenerated]
		get
		{
			return gj5eIW3IUPf;
		}
	}

	public TankQuantitySummary Quantity
	{
		[CompilerGenerated]
		get
		{
			return w3HeI8V9aAV;
		}
	}

	public List<TankSpan> Compartments
	{
		[CompilerGenerated]
		get
		{
			return OfPeI5YxZBI;
		}
	}

	public List<TankSpan> Dividers
	{
		[CompilerGenerated]
		get
		{
			return kuOeIuAHLmo;
		}
	}

	public List<TankOpeningRect> Openings
	{
		[CompilerGenerated]
		get
		{
			return NRGeI1Khcy8;
		}
	}

	public List<double> ManholeCenters
	{
		[CompilerGenerated]
		get
		{
			return RH5eI7rPLCt;
		}
	}

	public List<TankSpan> Slabs
	{
		[CompilerGenerated]
		get
		{
			return CYkeIOSRgTZ;
		}
	}

	public double SlabY0
	{
		[CompilerGenerated]
		get
		{
			return kqjeIqoioBm;
		}
		[CompilerGenerated]
		private set
		{
			kqjeIqoioBm = value;
		}
	}

	public double SlabY1
	{
		[CompilerGenerated]
		get
		{
			return zH0eIg112KR;
		}
		[CompilerGenerated]
		private set
		{
			zH0eIg112KR = value;
		}
	}

	public double GroundZ => Model.InnerHeight + Model.RoofThk + Model.GroundToRoof;

	public double SumpX0 => Model.InnerLength - 100.0 - Model.SumpSize;

	public TankDesignContext(TankModel tankModel_1, TankRebarConfig tankRebarConfig_1)
	{
		MwreIITLXO7 = tankModel_1;
		JkZeIy3kDtN = tankRebarConfig_1;
		Y0ueIS0MpSw = TankGeometryCalculator.j0VeWTCvHwe(tankModel_1);
		gj5eIW3IUPf = TankRebarScheduleBuilder.crVeW2o4wk9(tankModel_1, tankRebarConfig_1);
		w3HeI8V9aAV = TankQuantityCalculator.BU2eWtBrxUv(tankModel_1, Geometry, Items);
		double num = 0.0;
		int count = Geometry.CompartmentLengths.Count;
		for (int i = 0; i < count; i++)
		{
			double num2 = Geometry.CompartmentLengths[i];
			Compartments.Add(new TankSpan
			{
				PNweIBFNgKw = num,
				X1 = num + num2
			});
			num += num2;
			if (i < count - 1)
			{
				Dividers.Add(new TankSpan
				{
					PNweIBFNgKw = num,
					X1 = num + tankModel_1.DividerThk
				});
				num += tankModel_1.DividerThk;
			}
		}
		double effectiveWaterDepth = Geometry.EffectiveWaterDepth;
		double innerWidth = tankModel_1.InnerWidth;
		for (int j = 0; j < Dividers.Count; j++)
		{
			double width = Math.Min(tankModel_1.DividerOpeningWidth, innerWidth * 0.4);
			double height = Math.Min(tankModel_1.DividerOpeningHeight, effectiveWaterDepth * 0.4);
			bool flag;
			double vbieIQAAuc = ((!(flag = j % 2 == 0)) ? (innerWidth * 0.75) : (innerWidth * 0.25));
			double v1neI6CrFDT = ((Dividers.Count == 1) ? (effectiveWaterDepth * 0.5) : (flag ? (effectiveWaterDepth * 0.6) : (effectiveWaterDepth * 0.4)));
			Openings.Add(new TankOpeningRect
			{
				Gy2eIw9Wga3 = j,
				vbieIQAAuc9 = vbieIQAAuc,
				V1neI6CrFDT = v1neI6CrFDT,
				Width = width,
				Height = height
			});
		}
		for (int k = 0; k < tankModel_1.ManholesEffective(); k++)
		{
			ManholeCenters.Add(Compartments[k % Compartments.Count].Center);
		}
		if (tankModel_1.IsPrecast())
		{
			tankModel_1.SlabLayout(out var count2, out var width2, out var _);
			double num3 = 0.0 - tankModel_1.WallThk;
			for (int l = 0; l < count2; l++)
			{
				Slabs.Add(new TankSpan
				{
					PNweIBFNgKw = num3,
					X1 = num3 + width2
				});
				num3 += width2 + tankModel_1.SlabGap;
			}
			double num4 = Math.Min(tankModel_1.SlabBearing, tankModel_1.WallThk);
			SlabY0 = 0.0 - num4;
			SlabY1 = innerWidth + num4;
		}
	}

	public double Abs(double z)
	{
		return z - GroundZ;
	}

	public string CaFeI0Fn3lP(double double_1)
	{
		return PaperSceneWriter.Level(Abs(double_1));
	}

	public TankRebarItem Rebar(string key)
	{
		return TankRebarScheduleBuilder.Find(Items, key);
	}

	public string HGBeI2ivPkx(int int_0)
	{
		if (Model.Kind == TankKind.Septic)
		{
			if (Compartments.Count == 3)
			{
				return (new string[3] { "NGĂN CHỨA", "NGĂN LẮNG", "NGĂN LỌC" })[int_0];
			}
			if (Compartments.Count == 2)
			{
				return (new string[2] { "NGĂN CHỨA", "NGĂN LẮNG" })[int_0];
			}
		}
		if (Compartments.Count != 1)
		{
			if (Model.Kind != TankKind.UndergroundWater || Compartments.Count != 2)
			{
				return "NGĂN " + (int_0 + 1);
			}
			return (new string[2] { "NGĂN SINH HOẠT", "NGĂN PCCC" })[int_0];
		}
		return "BỂ CHỨA NƯỚC";
	}

	public double hfAeIfVwT1A()
	{
		double num = Math.Max(Geometry.BaseLength, Geometry.TotalHeight + Model.GroundToRoof + 1500.0);
		double[] array = new double[9] { 10.0, 15.0, 20.0, 25.0, 30.0, 40.0, 50.0, 75.0, 100.0 };
		int num2 = 0;
		double num3;
		while (true)
		{
			if (num2 < array.Length)
			{
				num3 = array[num2];
				if (!(num / num3 > 170.0))
				{
					break;
				}
				num2++;
				continue;
			}
			return 100.0;
		}
		return num3;
	}

	internal static bool OqM4g2QcOsSmq5psxd9x()
	{
		return c30BFTQc7iRD0bQA5J2U == null;
	}
}
