using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.HtTank.Core;

public static class TankGeometryCalculator
{
	private static object lRmRAlQTOxSFhWqrpOWP;

	public static double GKIeWjPdagZ(double double_0, double double_1)
	{
		return Math.Ceiling(double_0 / double_1 - 1E-09) * double_1;
	}

	public static TankWaterDemand eUBeWNhKJQI(TankModel tankModel_0)
	{
		double num = (double)tankModel_0.Persons * tankModel_0.FlowPerCapita / 1000.0;
		double num2 = tankModel_0.KDays * num;
		double num3 = (100.0 - tankModel_0.MoistureW2) * 1000.0;
		double num4 = ((num3 <= 0.0) ? 0.0 : (tankModel_0.CoeffA * (double)tankModel_0.Persons * tankModel_0.SludgeDays * (100.0 - tankModel_0.MoistureW1) * tankModel_0.CoeffB * tankModel_0.CoeffC / num3));
		TankWaterDemand tankWaterDemand2 = new TankWaterDemand
		{
			Wn = num2,
			Wc = num4,
			Total = num2 + num4
		};
		tankWaterDemand2.Design = Math.Max(tankWaterDemand2.Total, tankModel_0.MinVolume);
		return tankWaterDemand2;
	}

	public static void swLeWcSTv10(TankModel tankModel_0)
	{
		if (tankModel_0.Kind == TankKind.Septic)
		{
			tankModel_0.InnerHeight = tankModel_0.WaterDepth + tankModel_0.AirGap;
			TankWaterDemand tankWaterDemand2 = eUBeWNhKJQI(tankModel_0);
			tankModel_0.DesignVolume = tankWaterDemand2.Design;
			if (!tankModel_0.LockDimensions)
			{
				double num = (double)(Math.Max(1, tankModel_0.CompartmentRatios.Length) - 1) * tankModel_0.DividerThk;
				double num2 = tankWaterDemand2.Design * 1000000000.0 / tankModel_0.WaterDepth;
				double num3 = ((tankModel_0.LengthWidthRatio <= 0.0) ? 3.0 : tankModel_0.LengthWidthRatio);
				double double_ = Math.Max(Math.Sqrt(num2 / num3), tankModel_0.MinInnerWidth);
				double_ = GKIeWjPdagZ(double_, 50.0);
				double val = GKIeWjPdagZ(num2 / double_ + num, 50.0);
				tankModel_0.InnerWidth = double_;
				tankModel_0.InnerLength = Math.Max(val, tankModel_0.MinInnerLength);
			}
		}
	}

	public static TankGeometry j0VeWTCvHwe(TankModel tankModel_0)
	{
		swLeWcSTv10(tankModel_0);
		TankGeometry tankGeometry = new TankGeometry();
		double innerLength = tankModel_0.InnerLength;
		double innerWidth = tankModel_0.InnerWidth;
		double innerHeight = tankModel_0.InnerHeight;
		double wallThk = tankModel_0.WallThk;
		double baseThk = tankModel_0.BaseThk;
		double roofThk = tankModel_0.RoofThk;
		double baseProjection = tankModel_0.BaseProjection;
		int num = Math.Max(1, tankModel_0.CompartmentRatios.Length);
		int num2 = num - 1;
		tankGeometry.OuterLength = innerLength + 2.0 * wallThk;
		tankGeometry.OuterWidth = innerWidth + 2.0 * wallThk;
		tankGeometry.BaseLength = tankGeometry.OuterLength + 2.0 * baseProjection;
		tankGeometry.BaseWidth = tankGeometry.OuterWidth + 2.0 * baseProjection;
		tankGeometry.TotalHeight = baseThk + innerHeight + roofThk;
		double num3 = innerLength - (double)num2 * tankModel_0.DividerThk;
		double num4 = 0.0;
		double[] compartmentRatios = tankModel_0.CompartmentRatios;
		foreach (double num5 in compartmentRatios)
		{
			num4 += num5;
		}
		if (!(num4 > 0.0))
		{
			num4 = 1.0;
		}
		tankGeometry.EffectiveWaterDepth = ((tankModel_0.Kind != TankKind.Septic) ? Math.Max(0.0, innerHeight - tankModel_0.AirGap) : tankModel_0.WaterDepth);
		for (int j = 0; j < num; j++)
		{
			double num6 = ((tankModel_0.CompartmentRatios.Length != 0) ? tankModel_0.CompartmentRatios[j] : 1.0);
			double num7 = num3 * num6 / num4;
			tankGeometry.CompartmentLengths.Add(num7);
			tankGeometry.CompartmentVolumes.Add(num7 * innerWidth * tankGeometry.EffectiveWaterDepth * 1E-09);
		}
		tankGeometry.InnerVolume = num3 * innerWidth * innerHeight * 1E-09;
		double num8 = 0.0;
		foreach (double compartmentVolume in tankGeometry.CompartmentVolumes)
		{
			num8 += compartmentVolume;
		}
		tankGeometry.UsefulVolume = num8;
		tankGeometry.VolBase = tankGeometry.BaseLength * tankGeometry.BaseWidth * baseThk * 1E-09;
		tankGeometry.VolWall = (tankGeometry.OuterLength * tankGeometry.OuterWidth - innerLength * innerWidth) * innerHeight * 1E-09;
		double num9 = (double)num2 * tankModel_0.DividerOpeningWidth * tankModel_0.DividerOpeningHeight * tankModel_0.DividerThk;
		tankGeometry.VolDivider = ((double)num2 * innerWidth * tankModel_0.DividerThk * innerHeight - num9) * 1E-09;
		int num10 = tankModel_0.ManholesEffective();
		if (tankModel_0.IsPrecast())
		{
			tankModel_0.SlabLayout(out var count, out var width, out var length);
			tankGeometry.SlabCount = count;
			tankGeometry.SlabWidthActual = width;
			tankGeometry.SlabLength = length;
			tankGeometry.VolRoof = (double)count * width * length * roofThk * 1E-09;
		}
		else
		{
			double num11 = (double)num10 * tankModel_0.ManholeSize * tankModel_0.ManholeSize * roofThk;
			double num12 = (double)(num10 * 4) * (tankModel_0.ManholeSize + tankModel_0.ManholeCurbThk) * tankModel_0.ManholeCurbThk * tankModel_0.ManholeCurbHeight;
			tankGeometry.VolCurb = num12 * 1E-09;
			tankGeometry.VolRoof = (tankGeometry.OuterLength * tankGeometry.OuterWidth * roofThk - num11 + num12) * 1E-09;
		}
		tankGeometry.VolHaunch = ((tankModel_0.HaunchSize <= 0.0) ? 0.0 : (0.5 * tankModel_0.HaunchSize * tankModel_0.HaunchSize * 2.0 * (innerLength + innerWidth) * 1E-09));
		tankGeometry.VolLean = (tankGeometry.BaseLength + 2.0 * tankModel_0.LeanExtension) * (tankGeometry.BaseWidth + 2.0 * tankModel_0.LeanExtension) * tankModel_0.LeanThk * 1E-09;
		bool flag = tankModel_0.IsBrick();
		double num13 = tankModel_0.BeamTop() + tankModel_0.BeamBottom();
		double num14 = 2.0 * (innerLength + innerWidth) * innerHeight + 2.0 * (tankGeometry.OuterLength + tankGeometry.OuterWidth) * innerHeight + (double)(num2 * 2) * innerWidth * innerHeight;
		double num15 = (2.0 * (innerLength + innerWidth) + 2.0 * (tankGeometry.OuterLength + tankGeometry.OuterWidth)) * num13;
		double num16 = (tankModel_0.IsPrecast() ? ((double)tankGeometry.SlabCount * (tankGeometry.SlabWidthActual * tankGeometry.SlabLength + 2.0 * (tankGeometry.SlabWidthActual + tankGeometry.SlabLength) * roofThk)) : (innerLength * innerWidth + 2.0 * (tankGeometry.OuterLength + tankGeometry.OuterWidth) * roofThk));
		double num17 = ((!flag) ? num14 : num15) + 2.0 * (tankGeometry.BaseLength + tankGeometry.BaseWidth) * baseThk + num16;
		tankGeometry.FormworkArea = num17 * 1E-06;
		if (flag)
		{
			double volWall = tankGeometry.VolWall;
			double num18 = ((!(innerHeight <= 0.0)) ? (Math.Max(0.0, innerHeight - num13) / innerHeight) : 0.0);
			tankGeometry.VolBeam = volWall * (1.0 - num18);
			tankGeometry.VolBrick = volWall * num18 + tankGeometry.VolDivider + tankGeometry.VolHaunch;
			tankGeometry.VolWall = 0.0;
			tankGeometry.VolDivider = 0.0;
			tankGeometry.VolHaunch = 0.0;
		}
		double num19 = 2.0 * (innerLength + innerWidth) * innerHeight + innerLength * innerWidth;
		tankGeometry.PlasterArea = num19 * 1E-06;
		tankGeometry.WaterproofArea = num19 * 1E-06;
		tankGeometry.PitLength = tankGeometry.BaseLength + 2.0 * (tankModel_0.LeanExtension + tankModel_0.WorkingSpace);
		tankGeometry.PitWidth = tankGeometry.BaseWidth + 2.0 * (tankModel_0.LeanExtension + tankModel_0.WorkingSpace);
		tankGeometry.PitDepth = tankModel_0.LeanThk + tankGeometry.TotalHeight + tankModel_0.GroundToRoof;
		tankGeometry.ExcavationVolume = tankGeometry.PitLength * tankGeometry.PitWidth * tankGeometry.PitDepth * 1E-09;
		VmWeW3I3rAu(tankModel_0, tankGeometry);
		pvjeWZqaXgg(tankModel_0, tankGeometry);
		return tankGeometry;
	}

	private static void VmWeW3I3rAu(TankModel tankModel_0, TankGeometry tankGeometry_0)
	{
		double effectiveWaterDepth = tankGeometry_0.EffectiveWaterDepth;
		if (tankModel_0.Kind != TankKind.Septic)
		{
			tankGeometry_0.Pipes.Add(new TankPipeFitting
			{
				Name = "Ống cấp (van phao)",
				Diameter = 34.0,
				Elevation = tankModel_0.InnerHeight - 100.0,
				Side = "L",
				Note = "Co van phao tu dong"
			});
			tankGeometry_0.Pipes.Add(new TankPipeFitting
			{
				Name = "Ống tràn",
				Diameter = 42.0,
				Elevation = effectiveWaterDepth,
				Side = "R",
				Note = "Tai muc nuoc tran"
			});
			tankGeometry_0.Pipes.Add(new TankPipeFitting
			{
				Name = "Ống hút (rọ bơm)",
				Diameter = 42.0,
				Elevation = 0.0 - Math.Max(0.0, tankModel_0.SumpDepth) + 100.0,
				Side = "S",
				Note = "Tha dung xuong ron be"
			});
			tankGeometry_0.Pipes.Add(new TankPipeFitting
			{
				Name = "Ống thông hơi",
				Diameter = 60.0,
				Elevation = tankModel_0.InnerHeight + tankModel_0.RoofThk,
				Side = "V",
				Note = "Chu U nguoc co luoi chan"
			});
		}
		else
		{
			tankGeometry_0.Pipes.Add(new TankPipeFitting
			{
				Name = "Ống vào (cút T)",
				Diameter = 110.0,
				Elevation = effectiveWaterDepth + 80.0,
				Side = "L",
				Note = "Cut T ngap 400 duoi mat nuoc"
			});
			tankGeometry_0.Pipes.Add(new TankPipeFitting
			{
				Name = "Ống ra (cút T)",
				Diameter = 110.0,
				Elevation = effectiveWaterDepth,
				Side = "R",
				Note = "Thap hon ong vao 80, cut T ngap 400"
			});
			tankGeometry_0.Pipes.Add(new TankPipeFitting
			{
				Name = "Ống thông hơi",
				Diameter = 60.0,
				Elevation = tankModel_0.InnerHeight + tankModel_0.RoofThk,
				Side = "V",
				Note = "Cao hon mai >= 700"
			});
		}
	}

	private static void pvjeWZqaXgg(TankModel tankModel_0, TankGeometry tankGeometry_0)
	{
		List<string> warnings = tankGeometry_0.Warnings;
		if (tankModel_0.Kind != TankKind.Septic)
		{
			if (tankModel_0.NearSepticTank)
			{
				warnings.Add("Be nuoc gan be tu hoai: can tang khoang cach hoac chong tham kep.");
			}
			if (tankModel_0.SharedFoundationPit)
			{
				warnings.Add("Be nuoc chung khoang mong voi cong trinh: can xu ly lun lech va chong tham.");
			}
			if (!(tankModel_0.SumpSize <= 0.0) && tankModel_0.SumpSize < 250.0)
			{
				warnings.Add("Ron be < 250x250.");
			}
			if (!(tankModel_0.SumpDepth <= 600.0))
			{
				warnings.Add("Ron be sau > 600 mm: nen giam do sau ron.");
			}
			if (!(tankModel_0.RoofThk >= 150.0))
			{
				warnings.Add("Nap be day < 150.");
			}
		}
		else
		{
			if (tankGeometry_0.UsefulVolume < 2.8)
			{
				warnings.Add("Dung tich be tu hoai < 2,8 m3 (khuyen nghi >= 3 m3).");
			}
			if (!(tankModel_0.InnerWidth < 700.0))
			{
				if (!(tankModel_0.InnerWidth >= 900.0))
				{
					warnings.Add("Be rong < 0,9 m (khuyen nghi >= 0,9 m).");
				}
			}
			else
			{
				warnings.Add("Be rong < 0,7 m (khuyen nghi >= 0,9 m).");
			}
			if (!(tankModel_0.InnerLength >= 1500.0))
			{
				warnings.Add("Be dai < 1,5 m.");
			}
			if (!(tankModel_0.WaterDepth >= 750.0) || tankModel_0.WaterDepth > 1800.0)
			{
				warnings.Add("Chieu sau nuoc ngoai khoang 0,75 - 1,8 m.");
			}
			if (!(tankModel_0.AirGap >= 200.0))
			{
				warnings.Add("Khoang khi < 0,2 m.");
			}
			if (!(tankModel_0.DistanceToHouse >= 3000.0) || tankModel_0.DistanceToHouse > 5000.0)
			{
				warnings.Add("Be nen cach nha 3 - 5 m.");
			}
			if (tankModel_0.NearWaterSource)
			{
				warnings.Add("Be tu hoai gan be nuoc/gieng: can doi vi tri hoac chong tham.");
			}
			if (tankModel_0.CompartmentRatios.Length != 3 && tankModel_0.CompartmentRatios.Length != 2)
			{
				warnings.Add("So ngan nen la 2 hoac 3.");
			}
		}
		double num = tankModel_0.InnerHeight + tankModel_0.BaseThk + tankModel_0.RoofThk;
		if (!(num <= 2000.0) && tankModel_0.WallThk < 250.0)
		{
			warnings.Add("Be sau > 2 m: nen dung thanh day >= 250.");
		}
		if (!(tankModel_0.WallThk >= 200.0) && tankModel_0.Kind == TankKind.UndergroundWater)
		{
			warnings.Add("Thanh be nuoc ngam day < 200.");
		}
		if (tankModel_0.ManholesEffective() < 1 && !tankModel_0.IsPrecast())
		{
			warnings.Add("Chua co lo tham.");
		}
		if (tankModel_0.IsPrecast() && !(tankModel_0.SlabWidth <= 700.0))
		{
			warnings.Add("Tam dan rong > 700: nang, kho lap dat thu cong.");
		}
		if (tankModel_0.IsBrick() && tankModel_0.TopBeamHeight <= 0.0)
		{
			warnings.Add("Tuong gach nen co giang BTCT dinh tuong de do nap.");
		}
		if (tankModel_0.WallMaterial == TankWallMaterial.Brick)
		{
			if (!(tankModel_0.WallThk >= 200.0))
			{
				warnings.Add("Tuong gach day < 200: nen xay 220 va dai bo tru/giang be tong.");
			}
			if (num > 2000.0)
			{
				warnings.Add("Be xay gach sau > 2 m: nen chuyen sang thanh BTCT.");
			}
		}
	}

	internal static bool xb3FDHQTqUOJwp3NdwHU()
	{
		return lRmRAlQTOxSFhWqrpOWP == null;
	}
}
