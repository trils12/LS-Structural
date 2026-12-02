using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.HtTank.Core;

public static class TankRebarScheduleBuilder
{
	internal static object JWRuTlQTAXiHqbQiYYo2;

	public static List<TankRebarItem> crVeW2o4wk9(TankModel tankModel_0, TankRebarConfig tankRebarConfig_0)
	{
		List<TankRebarItem> list = new List<TankRebarItem>();
		double innerLength = tankModel_0.InnerLength;
		double innerWidth = tankModel_0.InnerWidth;
		double wallThk = tankModel_0.WallThk;
		double num = innerLength + 2.0 * wallThk;
		double num2 = innerWidth + 2.0 * wallThk;
		double double_ = num + 2.0 * tankModel_0.BaseProjection;
		double double_2 = num2 + 2.0 * tankModel_0.BaseProjection;
		int int_ = Math.Max(1, tankModel_0.CompartmentRatios.Length) - 1;
		CkreWfP2QoE(list, tankModel_0, tankRebarConfig_0, double_, double_2);
		if (tankModel_0.IsBrick())
		{
			qileWWx1K3n(list, tankModel_0, tankRebarConfig_0, num, num2);
		}
		else
		{
			yg9eWIJgE63(list, tankModel_0, tankRebarConfig_0, num, num2);
			IUpeWy4ZbCm(list, tankModel_0, tankRebarConfig_0);
			XDKeWSqHMol(list, tankModel_0, tankRebarConfig_0, int_);
		}
		if (!tankModel_0.IsPrecast())
		{
			onZeW83XNML(list, tankModel_0, tankRebarConfig_0, num, num2);
		}
		else
		{
			eGHeW5lgWPR(list, tankModel_0, tankRebarConfig_0);
		}
		for (int i = 0; i < list.Count; i++)
		{
			list[i].Mark = (i + 1).ToString();
		}
		return list;
	}

	public static TankRebarItem Find(IList<TankRebarItem> items, string key)
	{
		foreach (TankRebarItem item in items)
		{
			if (item.Shape == key)
			{
				return item;
			}
		}
		return null;
	}

	private static void CkreWfP2QoE(List<TankRebarItem> list_0, TankModel tankModel_0, TankRebarConfig tankRebarConfig_0, double double_0, double double_1)
	{
		double coverSoil = tankModel_0.CoverSoil;
		if (tankRebarConfig_0.BaseMain.IsEnabled)
		{
			TankRebarSpec baseMain = tankRebarConfig_0.BaseMain;
			double num = Math.Min(tankRebarConfig_0.Hook(baseMain.Dia), Math.Max(0.0, tankModel_0.BaseThk - 2.0 * coverSoil));
			int num2 = Math.Max(1, tankRebarConfig_0.BaseLayers);
			double num3 = double_0 - 2.0 * coverSoil;
			double num4 = double_1 - 2.0 * coverSoil;
			Add(list_0, "BASE_X", "Day", "Thep day phuong dai (" + num2 + " lop)", TankShapeKind.HookBoth, new double[3] { num, num3, num }, baseMain.Dia, baseMain.Spacing, jtMeWuJ0Q3Y(num4, baseMain.Spacing) * num2, 1, num3 + 2.0 * num);
			Add(list_0, "BASE_Y", "Day", "Thep day phuong rong (" + num2 + " lop)", TankShapeKind.HookBoth, new double[3] { num, num4, num }, baseMain.Dia, baseMain.Spacing, jtMeWuJ0Q3Y(num3, baseMain.Spacing) * num2, 1, num4 + 2.0 * num);
		}
		if (tankRebarConfig_0.BaseChair.IsEnabled && tankRebarConfig_0.BaseMain.IsEnabled && tankRebarConfig_0.BaseLayers >= 2)
		{
			TankRebarSpec baseChair = tankRebarConfig_0.BaseChair;
			double num5 = Math.Max(0.0, tankModel_0.BaseThk - tankModel_0.CoverSoil - tankModel_0.CoverInner - (double)(2 * tankRebarConfig_0.BaseMain.Dia));
			int count = (int)Math.Ceiling(double_0 * double_1 / (baseChair.Spacing * baseChair.Spacing));
			Add(list_0, "BASE_CHAIR", "Day", "Ghe ke thep lop tren", TankShapeKind.Chair, new double[3] { num5, tankRebarConfig_0.BaseChairWidth, num5 }, baseChair.Dia, baseChair.Spacing, count, 1, 2.0 * num5 + tankRebarConfig_0.BaseChairWidth);
		}
		if (tankRebarConfig_0.BaseUbar.IsEnabled)
		{
			TankRebarSpec baseUbar = tankRebarConfig_0.BaseUbar;
			double num6 = tankRebarConfig_0.AnchorD * (double)baseUbar.Dia;
			double num7 = Math.Max(0.0, tankModel_0.BaseThk - 2.0 * coverSoil);
			Add(list_0, "BASE_U", "Day", "U bo vien ban day", TankShapeKind.UBar, new double[3] { num6, num7, num6 }, baseUbar.Dia, baseUbar.Spacing, G2leW1L75QB(2.0 * (double_0 + double_1), baseUbar.Spacing), 1, num7 + 2.0 * num6);
		}
	}

	private static void yg9eWIJgE63(List<TankRebarItem> list_0, TankModel tankModel_0, TankRebarConfig tankRebarConfig_0, double double_0, double double_1)
	{
		double innerHeight = tankModel_0.InnerHeight;
		double num = ((!tankModel_0.IsPrecast()) ? tankModel_0.RoofThk : 0.0);
		double num2 = tankModel_0.BaseThk + innerHeight + num - 2.0 * tankModel_0.CoverSoil;
		int num3 = Math.Max(1, tankRebarConfig_0.WallLayers);
		double double_2 = 2.0 * (double_0 - 2.0 * tankModel_0.CoverSoil + (double_1 - 2.0 * tankModel_0.CoverSoil));
		double double_3 = 2.0 * (double_0 - 2.0 * (tankModel_0.WallThk - tankModel_0.CoverInner) + (double_1 - 2.0 * (tankModel_0.WallThk - tankModel_0.CoverInner)));
		if (tankRebarConfig_0.WallVertical.IsEnabled)
		{
			TankRebarSpec wallVertical = tankRebarConfig_0.WallVertical;
			double num4 = tankRebarConfig_0.AnchorD * (double)wallVertical.Dia;
			int count = G2leW1L75QB(double_2, wallVertical.Spacing) + ((num3 >= 2) ? G2leW1L75QB(double_3, wallVertical.Spacing) : 0);
			Add(list_0, "WALL_V", "Thanh", "Thep dung thanh (" + num3 + " lop)", TankShapeKind.HookBoth, new double[3] { num4, num2, num4 }, wallVertical.Dia, wallVertical.Spacing, count, 1, num2 + 2.0 * num4);
		}
		if (tankRebarConfig_0.WallHorizontal.IsEnabled)
		{
			TankRebarSpec wallHorizontal = tankRebarConfig_0.WallHorizontal;
			int num5 = jtMeWuJ0Q3Y(innerHeight, wallHorizontal.Spacing);
			double num6 = double_0 - 2.0 * tankModel_0.CoverSoil;
			double num7 = double_1 - 2.0 * tankModel_0.CoverSoil;
			Add(list_0, "WALL_H", "Thanh", "Thep ngang thanh - vong kin (" + num3 + " lop)", TankShapeKind.Ring, new double[2] { num6, num7 }, wallHorizontal.Dia, wallHorizontal.Spacing, num5 * num3, 1, 2.0 * (num6 + num7) + tankRebarConfig_0.LapD * (double)wallHorizontal.Dia);
		}
		if (tankRebarConfig_0.WallTie.IsEnabled && num3 >= 2)
		{
			TankRebarSpec wallTie = tankRebarConfig_0.WallTie;
			double num8 = ((wallTie.SpacingY <= 0.0) ? wallTie.Spacing : wallTie.SpacingY);
			int count2 = (int)Math.Ceiling(2.0 * (double_0 - tankModel_0.WallThk + (double_1 - tankModel_0.WallThk)) * innerHeight / (wallTie.Spacing * num8));
			double num9 = Math.Max(0.0, tankModel_0.WallThk - tankModel_0.CoverSoil - tankModel_0.CoverInner);
			Add(list_0, "WALL_TIE", "Thanh", "Dai C giang 2 lop", TankShapeKind.Tie, new double[1] { num9 }, wallTie.Dia, wallTie.Spacing, count2, 1, num9 + 2.0 * tankRebarConfig_0.HookD * (double)wallTie.Dia);
		}
	}

	private static void IUpeWy4ZbCm(List<TankRebarItem> list_0, TankModel tankModel_0, TankRebarConfig tankRebarConfig_0)
	{
		if (tankRebarConfig_0.Haunch.IsEnabled && tankModel_0.HaunchSize > 0.0)
		{
			TankRebarSpec haunch = tankRebarConfig_0.Haunch;
			double num = Math.Round(tankModel_0.HaunchSize * 1.414);
			double num2 = Math.Max(200.0, tankRebarConfig_0.AnchorD * (double)haunch.Dia);
			Add(list_0, "HAUNCH", "Nach", "Thep vat nach 45 do day-thanh", TankShapeKind.HookBoth, new double[3] { num2, num, num2 }, haunch.Dia, haunch.Spacing, G2leW1L75QB(2.0 * (tankModel_0.InnerLength + tankModel_0.InnerWidth), haunch.Spacing), 1, num + 2.0 * num2);
		}
	}

	private static void XDKeWSqHMol(List<TankRebarItem> list_0, TankModel tankModel_0, TankRebarConfig tankRebarConfig_0, int int_0)
	{
		if (int_0 > 0)
		{
			double innerHeight = tankModel_0.InnerHeight;
			double innerWidth = tankModel_0.InnerWidth;
			double num = ((!tankModel_0.IsPrecast()) ? tankModel_0.RoofThk : 0.0);
			double num2 = tankModel_0.BaseThk + innerHeight + num - 2.0 * tankModel_0.CoverSoil;
			if (tankRebarConfig_0.DividerVertical.IsEnabled)
			{
				TankRebarSpec dividerVertical = tankRebarConfig_0.DividerVertical;
				double num3 = tankRebarConfig_0.AnchorD * (double)dividerVertical.Dia;
				Add(list_0, "DIV_V", "Vach ngan", "Thep dung vach ngan", TankShapeKind.HookBoth, new double[3] { num3, num2, num3 }, dividerVertical.Dia, dividerVertical.Spacing, jtMeWuJ0Q3Y(innerWidth, dividerVertical.Spacing) * int_0, int_0, num2 + 2.0 * num3);
			}
			if (tankRebarConfig_0.DividerHorizontal.IsEnabled)
			{
				TankRebarSpec dividerHorizontal = tankRebarConfig_0.DividerHorizontal;
				double num4 = tankRebarConfig_0.AnchorD * (double)dividerHorizontal.Dia;
				Add(list_0, "DIV_H", "Vach ngan", "Thep ngang vach ngan", TankShapeKind.HookBoth, new double[3] { num4, innerWidth, num4 }, dividerHorizontal.Dia, dividerHorizontal.Spacing, jtMeWuJ0Q3Y(innerHeight, dividerHorizontal.Spacing) * int_0, int_0, innerWidth + 2.0 * num4);
			}
		}
	}

	private static void qileWWx1K3n(List<TankRebarItem> list_0, TankModel tankModel_0, TankRebarConfig tankRebarConfig_0, double double_0, double double_1)
	{
		int num = ((tankModel_0.BeamTop() > 0.0) ? 1 : 0) + ((tankModel_0.BeamBottom() > 0.0) ? 1 : 0);
		if (num != 0)
		{
			double num2 = 2.0 * (double_0 - tankModel_0.WallThk + (double_1 - tankModel_0.WallThk));
			if (tankRebarConfig_0.BeamMain.Dia > 0 && tankRebarConfig_0.BeamMain.Count > 0)
			{
				TankRebarSpec beamMain = tankRebarConfig_0.BeamMain;
				int num3 = Math.Max(1, (int)Math.Ceiling(num2 / 11700.0));
				double lengthMm = num2 + (double)num3 * tankRebarConfig_0.LapD * (double)beamMain.Dia;
				Add(list_0, "BEAM_MAIN", "Giang tuong", "Thep doc giang (vong kin, noi " + num3 + " cho)", TankShapeKind.Ring, new double[2]
				{
					double_0 - tankModel_0.WallThk,
					double_1 - tankModel_0.WallThk
				}, beamMain.Dia, 0.0, beamMain.Count * num, num, lengthMm);
			}
			if (tankRebarConfig_0.BeamStirrup.IsEnabled)
			{
				TankRebarSpec beamStirrup = tankRebarConfig_0.BeamStirrup;
				double num4 = Math.Max(tankModel_0.BeamTop(), tankModel_0.BeamBottom());
				double num5 = Math.Max(0.0, tankModel_0.WallThk - 50.0);
				double num6 = Math.Max(0.0, num4 - 50.0);
				Add(list_0, "BEAM_STIR", "Giang tuong", "Dai giang", TankShapeKind.Stirrup, new double[2] { num5, num6 }, beamStirrup.Dia, beamStirrup.Spacing, G2leW1L75QB(num2, beamStirrup.Spacing) * num, num, 2.0 * (num5 + num6) + 2.0 * Math.Max(75.0, tankRebarConfig_0.HookD * (double)beamStirrup.Dia));
			}
		}
	}

	private static void onZeW83XNML(List<TankRebarItem> list_0, TankModel tankModel_0, TankRebarConfig tankRebarConfig_0, double double_0, double double_1)
	{
		double coverSoil = tankModel_0.CoverSoil;
		if (tankRebarConfig_0.RoofMain.IsEnabled)
		{
			TankRebarSpec roofMain = tankRebarConfig_0.RoofMain;
			double num = Math.Min(tankRebarConfig_0.Hook(roofMain.Dia), Math.Max(0.0, tankModel_0.RoofThk - 2.0 * coverSoil));
			int num2 = Math.Max(1, tankRebarConfig_0.RoofLayers);
			double num3 = double_0 - 2.0 * coverSoil;
			double num4 = double_1 - 2.0 * coverSoil;
			Add(list_0, "ROOF_X", "Nap", "Thep nap phuong dai (" + num2 + " lop)", TankShapeKind.HookBoth, new double[3] { num, num3, num }, roofMain.Dia, roofMain.Spacing, jtMeWuJ0Q3Y(num4, roofMain.Spacing) * num2, 1, num3 + 2.0 * num);
			Add(list_0, "ROOF_Y", "Nap", "Thep nap phuong rong (" + num2 + " lop)", TankShapeKind.HookBoth, new double[3] { num, num4, num }, roofMain.Dia, roofMain.Spacing, jtMeWuJ0Q3Y(num3, roofMain.Spacing) * num2, 1, num4 + 2.0 * num);
		}
		int num5 = tankModel_0.ManholesEffective();
		if (tankRebarConfig_0.RoofManholeTrim.Dia > 0 && tankRebarConfig_0.RoofManholeTrim.Count > 0 && num5 > 0)
		{
			TankRebarSpec roofManholeTrim = tankRebarConfig_0.RoofManholeTrim;
			double num6 = tankModel_0.ManholeSize + 2.0 * tankRebarConfig_0.LapD * (double)roofManholeTrim.Dia;
			Add(list_0, "ROOF_TRIM", "Nap", "Gia cuong lo tham", TankShapeKind.Straight, new double[1] { num6 }, roofManholeTrim.Dia, 0.0, num5 * 4 * roofManholeTrim.Count, num5, num6);
		}
	}

	private static void eGHeW5lgWPR(List<TankRebarItem> list_0, TankModel tankModel_0, TankRebarConfig tankRebarConfig_0)
	{
		tankModel_0.SlabLayout(out var count, out var width, out var length);
		double slabCover = tankRebarConfig_0.SlabCover;
		double roofThk = tankModel_0.RoofThk;
		if (tankRebarConfig_0.SlabMain.IsEnabled)
		{
			TankRebarSpec slabMain = tankRebarConfig_0.SlabMain;
			double num = Math.Min(tankRebarConfig_0.Hook(slabMain.Dia), Math.Max(0.0, roofThk - 2.0 * slabCover));
			double num2 = length - 2.0 * slabCover;
			Add(list_0, "SLAB_MAIN", "Tam dan", "Thep chiu luc tam dan", TankShapeKind.HookBoth, new double[3] { num, num2, num }, slabMain.Dia, slabMain.Spacing, jtMeWuJ0Q3Y(width - 2.0 * slabCover, slabMain.Spacing) * count, count, num2 + 2.0 * num);
		}
		if (tankRebarConfig_0.SlabDist.IsEnabled)
		{
			TankRebarSpec slabDist = tankRebarConfig_0.SlabDist;
			double num3 = width - 2.0 * slabCover;
			Add(list_0, "SLAB_DIST", "Tam dan", "Thep phan bo tam dan", TankShapeKind.Straight, new double[1] { num3 }, slabDist.Dia, slabDist.Spacing, jtMeWuJ0Q3Y(length - 2.0 * slabCover, slabDist.Spacing) * count, count, num3);
		}
		if (tankRebarConfig_0.SlabLift.Dia > 0 && tankRebarConfig_0.SlabLift.Count > 0)
		{
			TankRebarSpec slabLift = tankRebarConfig_0.SlabLift;
			double num4 = 100.0;
			double num5 = roofThk - slabCover + 50.0;
			double num6 = 80.0;
			Add(list_0, "SLAB_LIFT", "Tam dan", "Moc cau tam dan", TankShapeKind.LiftHook, new double[3] { num4, num5, num6 }, slabLift.Dia, 0.0, slabLift.Count * count, count, 200.0 + 2.0 * num5 + num6);
		}
	}

	private static void Add(List<TankRebarItem> list, string key, string element, string desc, TankShapeKind kind, double[] segs, int dia, double spacing, int count, int units, double lengthMm)
	{
		if (count > 0 && lengthMm > 0.0)
		{
			list.Add(new TankRebarItem
			{
				Element = element,
				Description = desc,
				Shape = key,
				ShapeKind = kind,
				Segs = segs,
				Dia = dia,
				Spacing = spacing,
				Count = count,
				Units = Math.Max(1, units),
				LengthEach = Math.Round(lengthMm / 10.0) * 10.0
			});
		}
	}

	public static int jtMeWuJ0Q3Y(double double_0, double double_1)
	{
		if (!(double_0 > 0.0) || !(double_1 > 0.0))
		{
			return 0;
		}
		return (int)Math.Floor(double_0 / double_1 + 1E-09) + 1;
	}

	public static int G2leW1L75QB(double double_0, double double_1)
	{
		if (!(double_0 > 0.0) || !(double_1 > 0.0))
		{
			return 0;
		}
		return (int)Math.Ceiling(double_0 / double_1 - 1E-09);
	}

	internal static bool YbyYAAQTF6at3VM0qaxX()
	{
		return JWRuTlQTAXiHqbQiYYo2 == null;
	}
}
