using System;
using System.Collections.Generic;
using System.Windows;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Modeling.HtTank.Core;

public static class TankRebarPlanDrawer
{
	private static object CQ1a2oQcYZrgdXnMJhQD;

	public static DrawingScene mL9eyxEGT7V(TankDesignContext tankDesignContext_0, double double_0)
	{
		return TankSectionDrawer.HDCeIddqem8(tankDesignContext_0, double_0);
	}

	private static void acieymkj5Rl(PaperSceneWriter paperSceneWriter_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, bool bool_0, TankRebarItem tankRebarItem_0, string string_0, double double_6, double double_7)
	{
		if (tankRebarItem_0 != null)
		{
			string style = ((!bool_0) ? "SOLID" : "DASHED");
			paperSceneWriter_0.Line(double_0, double_2, double_1, double_2, "HT_net thay", style);
			paperSceneWriter_0.Line(double_0, double_2, double_0 + paperSceneWriter_0.P(0.8), double_2 + paperSceneWriter_0.P(0.8));
			paperSceneWriter_0.Line(double_1, double_2, double_1 - paperSceneWriter_0.P(0.8), double_2 + paperSceneWriter_0.P(0.8));
			paperSceneWriter_0.Line(double_5, double_3, double_5, double_4, "HT_net manh");
			paperSceneWriter_0.Line(double_5 - paperSceneWriter_0.P(0.8), double_3 - paperSceneWriter_0.P(0.8), double_5 + paperSceneWriter_0.P(0.8), double_3 + paperSceneWriter_0.P(0.8), "HT_net manh");
			paperSceneWriter_0.Line(double_5 - paperSceneWriter_0.P(0.8), double_4 - paperSceneWriter_0.P(0.8), double_5 + paperSceneWriter_0.P(0.8), double_4 + paperSceneWriter_0.P(0.8), "HT_net manh");
			double ax = double_0 + (double_1 - double_0) * 0.84;
			paperSceneWriter_0.RebarTag(ax, double_2, double_6, double_7, tankRebarItem_0.Mark, tankRebarItem_0.Label + string_0);
		}
	}

	private static void YSmeyjeoLX5(PaperSceneWriter paperSceneWriter_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, bool bool_0, TankRebarItem tankRebarItem_0, string string_0, double double_6, double double_7, double double_8 = 0.5)
	{
		if (tankRebarItem_0 != null)
		{
			string style = ((!bool_0) ? "SOLID" : "DASHED");
			paperSceneWriter_0.Line(double_2, double_0, double_2, double_1, "HT_net thay", style);
			paperSceneWriter_0.Line(double_2, double_0, double_2 + paperSceneWriter_0.P(0.8), double_0 + paperSceneWriter_0.P(0.8));
			paperSceneWriter_0.Line(double_2, double_1, double_2 + paperSceneWriter_0.P(0.8), double_1 - paperSceneWriter_0.P(0.8));
			paperSceneWriter_0.Line(double_3, double_5, double_4, double_5, "HT_net manh");
			paperSceneWriter_0.Line(double_3 - paperSceneWriter_0.P(0.8), double_5 - paperSceneWriter_0.P(0.8), double_3 + paperSceneWriter_0.P(0.8), double_5 + paperSceneWriter_0.P(0.8), "HT_net manh");
			paperSceneWriter_0.Line(double_4 - paperSceneWriter_0.P(0.8), double_5 - paperSceneWriter_0.P(0.8), double_4 + paperSceneWriter_0.P(0.8), double_5 + paperSceneWriter_0.P(0.8), "HT_net manh");
			double ay = double_0 + (double_1 - double_0) * double_8;
			paperSceneWriter_0.RebarTag(double_2, ay, double_6, double_7, tankRebarItem_0.Mark, tankRebarItem_0.Label + string_0);
		}
	}

	public static DrawingScene gm7eyNw6b2f(TankDesignContext tankDesignContext_0, double double_0)
	{
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		PaperSceneWriter paperSceneWriter = new PaperSceneWriter(double_0);
		TankModel model = tankDesignContext_0.Model;
		TankRebarConfig config = tankDesignContext_0.Config;
		double innerLength = model.InnerLength;
		double innerWidth = model.InnerWidth;
		double wallThk = model.WallThk;
		double baseProjection = model.BaseProjection;
		double coverSoil = model.CoverSoil;
		double num = wallThk + baseProjection;
		double num2 = 0.0 - num;
		double num3 = innerLength + num;
		double num4 = 0.0 - num;
		double num5 = innerWidth + num;
		paperSceneWriter.Rect(num2, num4, num3, num5);
		paperSceneWriter.Rect(0.0 - wallThk, 0.0 - wallThk, innerLength + wallThk, innerWidth + wallThk, "HT_net khuat", "DASHED");
		paperSceneWriter.Rect(0.0, 0.0, innerLength, innerWidth, "HT_net khuat", "DASHED");
		paperSceneWriter.Rect(num2 + coverSoil, num4 + coverSoil, num3 - coverSoil, num5 - coverSoil, "HT_net manh", "DASHED");
		if (model.Kind == TankKind.UndergroundWater && model.SumpSize > 0.0)
		{
			double num6 = Math.Max(model.HaunchSize + 50.0, Math.Min(innerLength - model.SumpSize - Math.Max(50.0, model.HaunchSize), tankDesignContext_0.SumpX0));
			paperSceneWriter.Rect(num6, innerWidth / 2.0 - model.SumpSize / 2.0, num6 + model.SumpSize, innerWidth / 2.0 + model.SumpSize / 2.0, "HT_net khuat", "DASHED");
		}
		TankRebarItem pq4QgSeWP6Rijei2EgZR_ = tankDesignContext_0.Rebar("BASE_X");
		TankRebarItem tankRebarItem_2 = tankDesignContext_0.Rebar("BASE_Y");
		bool flag = config.BaseLayers >= 2;
		double num7 = num3 + paperSceneWriter.P(10.0);
		double num8 = num5 - num4;
		double num9 = num3 - num2;
		if (flag)
		{
			double num10 = num4 + num8 * 0.8;
			double double_1 = num4 + num8 * 0.64;
			acieymkj5Rl(paperSceneWriter, num2 + coverSoil, num3 - coverSoil, num10, num4 + coverSoil, num5 - coverSoil, num2 + num9 * 0.18, bool_0: true, pq4QgSeWP6Rijei2EgZR_, " (LỚP TRÊN)", num7, num10);
			YSmeyjeoLX5(paperSceneWriter, num4 + coverSoil, num5 - coverSoil, num2 + num9 * 0.78, num2 + coverSoil, num3 - coverSoil, num4 + num8 * 0.86, bool_0: true, tankRebarItem_2, " (LỚP TRÊN)", num7, double_1, 0.64);
		}
		double double_2 = num4 + num8 * 0.46;
		double num11 = num4 + num8 * 0.28;
		YSmeyjeoLX5(paperSceneWriter, num4 + coverSoil, num5 - coverSoil, num2 + num9 * 0.62, num2 + coverSoil, num3 - coverSoil, num4 + num8 * 0.16, bool_0: false, tankRebarItem_2, flag ? " (LỚP DƯỚI)" : "", num7, double_2, 0.46);
		acieymkj5Rl(paperSceneWriter, num2 + coverSoil, num3 - coverSoil, num11, num4 + coverSoil, num5 - coverSoil, num2 + num9 * 0.12, bool_0: false, pq4QgSeWP6Rijei2EgZR_, (!flag) ? "" : " (LỚP DƯỚI)", num7, num11);
		TankRebarItem tankRebarItem = tankDesignContext_0.Rebar("BASE_U");
		if (tankRebarItem != null)
		{
			double num12 = num4 + num8 * 0.12;
			paperSceneWriter.UaUeIUksIMB(new Point[4]
			{
				new Point(num3 - coverSoil - 160.0, num12 - 30.0),
				new Point(num3 - coverSoil, num12 - 30.0),
				new Point(num3 - coverSoil, num12 + 30.0),
				new Point(num3 - coverSoil - 160.0, num12 + 30.0)
			}, bool_0: false);
			paperSceneWriter.RebarTag(num3 - coverSoil, num12, num7, num12, tankRebarItem.Mark, tankRebarItem.Label + " (U BO VIỀN)");
		}
		paperSceneWriter.DimH(num2, num4, 0.0 - wallThk, num4, num4 - paperSceneWriter.P(6.0));
		paperSceneWriter.DimH(0.0 - wallThk, num4, innerLength + wallThk, num4, num4 - paperSceneWriter.P(6.0));
		paperSceneWriter.DimH(innerLength + wallThk, num4, num3, num4, num4 - paperSceneWriter.P(6.0));
		paperSceneWriter.DimH(num2, num4, num3, num4, num4 - paperSceneWriter.P(12.0));
		paperSceneWriter.DimV(num2, num4, num2, 0.0 - wallThk, num2 - paperSceneWriter.P(6.0));
		paperSceneWriter.DimV(num2, 0.0 - wallThk, num2, innerWidth + wallThk, num2 - paperSceneWriter.P(6.0));
		paperSceneWriter.DimV(num2, innerWidth + wallThk, num2, num5, num2 - paperSceneWriter.P(6.0));
		paperSceneWriter.DimV(num2, num4, num2, num5, num2 - paperSceneWriter.P(12.0));
		paperSceneWriter.Title((num2 + num3) / 2.0, num4 - paperSceneWriter.P(26.0), "MẶT BẰNG THÉP ĐÁY BỂ");
		return paperSceneWriter.Scene;
	}

	public static DrawingScene Gjxeycsu587(TankDesignContext tankDesignContext_0, double double_0)
	{
		if (!tankDesignContext_0.Model.IsPrecast())
		{
			return QtHeyTAdC3x(tankDesignContext_0, double_0);
		}
		return Vytey3mF8i6(tankDesignContext_0, double_0);
	}

	private static DrawingScene QtHeyTAdC3x(TankDesignContext tankDesignContext_0, double double_0)
	{
		PaperSceneWriter paperSceneWriter = new PaperSceneWriter(double_0);
		TankModel model = tankDesignContext_0.Model;
		TankRebarConfig config = tankDesignContext_0.Config;
		double innerLength = model.InnerLength;
		double innerWidth = model.InnerWidth;
		double wallThk = model.WallThk;
		double coverSoil = model.CoverSoil;
		double num = 0.0 - wallThk;
		double num2 = innerLength + wallThk;
		double num3 = 0.0 - wallThk;
		double num4 = innerWidth + wallThk;
		paperSceneWriter.Rect(num, num3, num2, num4);
		paperSceneWriter.Rect(0.0, 0.0, innerLength, innerWidth, "HT_net khuat", "DASHED");
		double manholeSize = model.ManholeSize;
		double manholeCurbThk = model.ManholeCurbThk;
		foreach (double manholeCenter in tankDesignContext_0.ManholeCenters)
		{
			paperSceneWriter.Rect(manholeCenter - manholeSize / 2.0, innerWidth / 2.0 - manholeSize / 2.0, manholeCenter + manholeSize / 2.0, innerWidth / 2.0 + manholeSize / 2.0);
			paperSceneWriter.Rect(manholeCenter - manholeSize / 2.0 - manholeCurbThk, innerWidth / 2.0 - manholeSize / 2.0 - manholeCurbThk, manholeCenter + manholeSize / 2.0 + manholeCurbThk, innerWidth / 2.0 + manholeSize / 2.0 + manholeCurbThk);
			paperSceneWriter.Text(manholeCenter, innerWidth / 2.0 - paperSceneWriter.P(1.0), "LỖ THĂM", PaperSceneWriter.SmallMm);
		}
		TankRebarItem pq4QgSeWP6Rijei2EgZR_ = tankDesignContext_0.Rebar("ROOF_X");
		TankRebarItem tankRebarItem_2 = tankDesignContext_0.Rebar("ROOF_Y");
		TankRebarItem tankRebarItem = tankDesignContext_0.Rebar("ROOF_TRIM");
		bool flag = config.RoofLayers >= 2;
		double num5 = num2 + paperSceneWriter.P(10.0);
		double num6 = num4 - num3;
		double num7 = num2 - num;
		if (flag)
		{
			double num8 = num3 + num6 * 0.88;
			double double_1 = num3 + num6 * 0.72;
			acieymkj5Rl(paperSceneWriter, num + coverSoil, num2 - coverSoil, num8, num3 + coverSoil, num4 - coverSoil, num + num7 * 0.06, bool_0: true, pq4QgSeWP6Rijei2EgZR_, " (LỚP TRÊN)", num5, num8);
			YSmeyjeoLX5(paperSceneWriter, num3 + coverSoil, num4 - coverSoil, num + num7 * 0.94, num + coverSoil, num2 - coverSoil, num3 + num6 * 0.92, bool_0: true, tankRebarItem_2, " (LỚP TRÊN)", num5, double_1, 0.72);
		}
		if (tankRebarItem != null && tankDesignContext_0.ManholeCenters.Count > 0)
		{
			double num9 = Math.Min(tankRebarItem.LengthEach / 2.0, (num2 - num) * 0.45);
			foreach (double manholeCenter2 in tankDesignContext_0.ManholeCenters)
			{
				double num10 = manholeSize / 2.0 + manholeCurbThk + 45.0;
				paperSceneWriter.Line(manholeCenter2 - num9, innerWidth / 2.0 - num10, manholeCenter2 + num9, innerWidth / 2.0 - num10);
				paperSceneWriter.Line(manholeCenter2 - num9, innerWidth / 2.0 + num10, manholeCenter2 + num9, innerWidth / 2.0 + num10);
				paperSceneWriter.Line(manholeCenter2 - num10, innerWidth / 2.0 - num9, manholeCenter2 - num10, innerWidth / 2.0 + num9);
				paperSceneWriter.Line(manholeCenter2 + num10, innerWidth / 2.0 - num9, manholeCenter2 + num10, innerWidth / 2.0 + num9);
			}
			double num11 = tankDesignContext_0.ManholeCenters[tankDesignContext_0.ManholeCenters.Count - 1];
			double ay = innerWidth / 2.0 + manholeSize / 2.0 + manholeCurbThk + 45.0;
			paperSceneWriter.RebarTag(num11 + num9 * 0.65, ay, num5, num3 + num6 * 0.54, tankRebarItem.Mark, tankRebarItem.CountPerUnit / 4 + "Ø" + tankRebarItem.Dia + " MỖI CẠNH LỖ");
		}
		double double_2 = num3 + num6 * 0.34;
		double num12 = num3 + num6 * 0.15;
		YSmeyjeoLX5(paperSceneWriter, num3 + coverSoil, num4 - coverSoil, num + num7 * 0.88, num + coverSoil, num2 - coverSoil, num3 + num6 * 0.08, bool_0: false, tankRebarItem_2, (!flag) ? "" : " (LỚP DƯỚI)", num5, double_2, 0.34);
		acieymkj5Rl(paperSceneWriter, num + coverSoil, num2 - coverSoil, num12, num3 + coverSoil, num4 - coverSoil, num + num7 * 0.12, bool_0: false, pq4QgSeWP6Rijei2EgZR_, (!flag) ? "" : " (LỚP DƯỚI)", num5, num12);
		paperSceneWriter.DimH(num, num3, num2, num3, num3 - paperSceneWriter.P(7.0));
		paperSceneWriter.DimV(num, num3, num, num4, num - paperSceneWriter.P(7.0));
		paperSceneWriter.Title((num + num2) / 2.0, num3 - paperSceneWriter.P(22.0), "MẶT BẰNG THÉP NẮP BỂ");
		return paperSceneWriter.Scene;
	}

	private static DrawingScene Vytey3mF8i6(TankDesignContext tankDesignContext_0, double double_0)
	{
		PaperSceneWriter paperSceneWriter = new PaperSceneWriter(double_0);
		TankModel model = tankDesignContext_0.Model;
		double innerLength = model.InnerLength;
		double innerWidth = model.InnerWidth;
		double wallThk = model.WallThk;
		paperSceneWriter.Rect(0.0 - wallThk, 0.0 - wallThk, innerLength + wallThk, innerWidth + wallThk, "HT_net khuat", "DASHED");
		paperSceneWriter.Rect(0.0, 0.0, innerLength, innerWidth, "HT_net khuat", "DASHED");
		foreach (TankSpan divider in tankDesignContext_0.Dividers)
		{
			paperSceneWriter.Rect(divider.PNweIBFNgKw, 0.0, divider.X1, innerWidth, "HT_net khuat", "DASHED");
		}
		foreach (TankSpan slab in tankDesignContext_0.Slabs)
		{
			paperSceneWriter.Rect(slab.PNweIBFNgKw, tankDesignContext_0.SlabY0, slab.X1, tankDesignContext_0.SlabY1);
			paperSceneWriter.Text(slab.Center, innerWidth / 2.0 - paperSceneWriter.P(1.2), "TĐ1", PaperSceneWriter.TextMm);
			double num = tankDesignContext_0.SlabY1 - tankDesignContext_0.SlabY0;
			if (tankDesignContext_0.Rebar("SLAB_LIFT") != null)
			{
				double[] array = new double[2] { 0.22, 0.78 };
				foreach (double num2 in array)
				{
					paperSceneWriter.Circle(slab.Center, tankDesignContext_0.SlabY0 + num * num2, paperSceneWriter.P(0.7), "HT_net manh");
				}
			}
		}
		double num3 = Math.Min(0.0 - wallThk, tankDesignContext_0.SlabY0);
		List<double> list = new List<double>();
		foreach (TankSpan slab2 in tankDesignContext_0.Slabs)
		{
			list.Add(slab2.PNweIBFNgKw);
			list.Add(slab2.X1);
		}
		for (int j = 0; j + 1 < list.Count; j++)
		{
			paperSceneWriter.DimH(list[j], num3, list[j + 1], num3, num3 - paperSceneWriter.P(7.0));
		}
		paperSceneWriter.DimH(0.0 - wallThk, num3, innerLength + wallThk, num3, num3 - paperSceneWriter.P(13.0));
		double num4 = 0.0 - wallThk;
		paperSceneWriter.DimV(num4, tankDesignContext_0.SlabY0, num4, tankDesignContext_0.SlabY1, num4 - paperSceneWriter.P(7.0));
		paperSceneWriter.DimV(num4, 0.0 - wallThk, num4, innerWidth + wallThk, num4 - paperSceneWriter.P(13.0));
		paperSceneWriter.Text(innerLength / 2.0, innerWidth + wallThk + paperSceneWriter.P(4.0), tankDesignContext_0.Slabs.Count + " TẤM ĐAN TĐ1 - KHE GIỮA CÁC TẤM " + PaperSceneWriter.EMmeICo69Vg(model.SlabGap) + ", TRÁT KÍN SAU LẮP", PaperSceneWriter.SmallMm);
		paperSceneWriter.Title(innerLength / 2.0, num3 - paperSceneWriter.P(28.0), "MẶT BẰNG BỐ TRÍ TẤM ĐAN");
		return paperSceneWriter.Scene;
	}

	public static List<TankDrawingView> qC3eyZHwttG(TankDesignContext tankDesignContext_0)
	{
		List<TankDrawingView> list = new List<TankDrawingView>();
		TankModel model = tankDesignContext_0.Model;
		if (!model.IsBrick() && model.Kind == TankKind.UndergroundWater)
		{
			list.Add(new TankDrawingView
			{
				Name = "Chi tiet mach ngung - nach be",
				Scene = DZweyPMOgnS(tankDesignContext_0, 10.0),
				Scale = 10.0
			});
		}
		if (model.Kind == TankKind.Septic)
		{
			list.Add(new TankDrawingView
			{
				Name = "Chi tiet ong cut T",
				Scene = LjReyRfofJP(tankDesignContext_0, 10.0),
				Scale = 10.0
			});
		}
		if (model.IsPrecast())
		{
			list.Add(new TankDrawingView
			{
				Name = "Chi tiet tam dan",
				Scene = HMueyJcLrOX(tankDesignContext_0, 10.0),
				Scale = 10.0
			});
		}
		if (model.IsBrick() && (!(model.BeamTop() <= 0.0) || model.BeamBottom() > 0.0))
		{
			list.Add(new TankDrawingView
			{
				Name = "Mat cat giang",
				Scene = t0qeyDtJAQh(tankDesignContext_0, 10.0),
				Scale = 10.0
			});
		}
		if (!model.IsPrecast() && tankDesignContext_0.ManholeCenters.Count > 0)
		{
			list.Add(new TankDrawingView
			{
				Name = "Chi tiet lo tham",
				Scene = k6AeybOC2R0(tankDesignContext_0, 10.0),
				Scale = 10.0
			});
		}
		return list;
	}

	public static DrawingScene DZweyPMOgnS(TankDesignContext tankDesignContext_0, double double_0)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_077c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0793: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_071b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0720: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		PaperSceneWriter paperSceneWriter = new PaperSceneWriter(double_0);
		TankModel model = tankDesignContext_0.Model;
		double wallThk = model.WallThk;
		double baseThk = model.BaseThk;
		double baseProjection = model.BaseProjection;
		double haunchSize = model.HaunchSize;
		double coverSoil = model.CoverSoil;
		double coverInner = model.CoverInner;
		double num = Math.Max(450.0, haunchSize + 280.0);
		double num2 = Math.Max(450.0, haunchSize + 280.0);
		List<Point> list = new List<Point>
		{
			new Point(0.0 - wallThk - baseProjection, 0.0 - baseThk),
			new Point(num2, 0.0 - baseThk),
			new Point(num2, 0.0)
		};
		if (haunchSize <= 0.0)
		{
			list.Add(new Point(0.0, 0.0));
		}
		else
		{
			list.Add(new Point(haunchSize, 0.0));
			list.Add(new Point(0.0, haunchSize));
		}
		list.Add(new Point(0.0, num));
		list.Add(new Point(0.0 - wallThk, num));
		list.Add(new Point(0.0 - wallThk, 0.0));
		list.Add(new Point(0.0 - wallThk - baseProjection, 0.0));
		paperSceneWriter.UaUeIUksIMB(list, bool_0: true);
		double num3 = Math.Min(num - 80.0, Math.Max(haunchSize + 80.0, 250.0));
		paperSceneWriter.Line(0.0 - wallThk, num3, 0.0, num3, "HT_net khuat", "DASHED");
		paperSceneWriter.Rect((0.0 - wallThk) * 0.5 - 6.0, num3 - 70.0, (0.0 - wallThk) * 0.5 + 6.0, num3 + 70.0);
		paperSceneWriter.Circle((0.0 - wallThk) * 0.5, num3, 10.0);
		TankRebarItem tankRebarItem = tankDesignContext_0.Rebar("WALL_V");
		TankRebarItem tankRebarItem2 = tankDesignContext_0.Rebar("HAUNCH");
		TankRebarItem tankRebarItem3 = tankDesignContext_0.Rebar("BASE_X");
		TankRebarItem tankRebarItem4 = tankDesignContext_0.Rebar("BASE_U");
		double num4 = 0.0 - wallThk + coverSoil + 6.0;
		double num5 = 0.0 - coverInner - 6.0;
		double num6 = 0.0 - baseThk + coverSoil + 6.0;
		double num7 = 0.0 - coverInner - 6.0;
		paperSceneWriter.UaUeIUksIMB(new Point[3]
		{
			new Point(num4 + 140.0, num6 + 10.0),
			new Point(num4, num6 + 10.0),
			new Point(num4, num - 20.0)
		}, bool_0: false);
		paperSceneWriter.UaUeIUksIMB(new Point[3]
		{
			new Point(num5 + 140.0, num6 + 20.0),
			new Point(num5, num6 + 20.0),
			new Point(num5, num - 20.0)
		}, bool_0: false);
		paperSceneWriter.Line(0.0 - wallThk - baseProjection + coverSoil, num6, num2 - 20.0, num6);
		paperSceneWriter.Line(0.0 - wallThk - baseProjection + coverSoil, num7, num2 - 20.0, num7);
		if (tankRebarItem4 != null)
		{
			paperSceneWriter.UaUeIUksIMB(new Point[4]
			{
				new Point(0.0 - wallThk - baseProjection + coverSoil + 140.0, num7 - 6.0),
				new Point(0.0 - wallThk - baseProjection + coverSoil, num7 - 6.0),
				new Point(0.0 - wallThk - baseProjection + coverSoil, num6 + 6.0),
				new Point(0.0 - wallThk - baseProjection + coverSoil + 140.0, num6 + 6.0)
			}, bool_0: false);
		}
		if (!(haunchSize <= 0.0))
		{
			paperSceneWriter.UaUeIUksIMB(new Point[4]
			{
				new Point(num5 - 6.0, haunchSize + 140.0),
				new Point(num5 - 6.0, haunchSize),
				new Point(haunchSize, num7 - 6.0),
				new Point(haunchSize + 140.0, num7 - 6.0)
			}, bool_0: false);
		}
		double num8 = num2 + paperSceneWriter.P(10.0);
		paperSceneWriter.BtueILcaoiO(new Point[3]
		{
			new Point((0.0 - wallThk) * 0.5, num3 + 40.0),
			new Point(num8 - paperSceneWriter.P(3.0), num3 + 40.0),
			new Point(num8, num3 + 40.0)
		});
		paperSceneWriter.Text(num8 + paperSceneWriter.P(1.0), num3 + 40.0 - paperSceneWriter.P(PaperSceneWriter.SmallMm * 0.4), "BĂNG CẢN NƯỚC WATERSTOP PVC V200", PaperSceneWriter.SmallMm, "LEFT");
		if (tankRebarItem != null)
		{
			paperSceneWriter.RebarTag(num5, num - 60.0, num8, num - 40.0, tankRebarItem.Mark, tankRebarItem.Label);
		}
		if (tankRebarItem2 != null && haunchSize > 0.0)
		{
			paperSceneWriter.RebarTag(haunchSize * 0.5, haunchSize * 0.5, num8, haunchSize * 0.5, tankRebarItem2.Mark, tankRebarItem2.Label + " (THÉP NÁCH 45°)");
		}
		if (tankRebarItem3 != null)
		{
			paperSceneWriter.RebarTag(num2 - 60.0, num6, num8, num6, tankRebarItem3.Mark, tankRebarItem3.Label);
		}
		paperSceneWriter.DimH(0.0 - wallThk - baseProjection, 0.0 - baseThk, 0.0 - wallThk, 0.0 - baseThk, 0.0 - baseThk - paperSceneWriter.P(5.0));
		paperSceneWriter.DimH(0.0 - wallThk, 0.0 - baseThk, 0.0, 0.0 - baseThk, 0.0 - baseThk - paperSceneWriter.P(5.0));
		if (haunchSize > 0.0)
		{
			paperSceneWriter.DimH(0.0, 0.0 - baseThk, haunchSize, 0.0 - baseThk, 0.0 - baseThk - paperSceneWriter.P(5.0));
		}
		paperSceneWriter.DimV(0.0 - wallThk - baseProjection, 0.0 - baseThk, 0.0 - wallThk - baseProjection, 0.0, 0.0 - wallThk - baseProjection - paperSceneWriter.P(5.0));
		paperSceneWriter.DimV(0.0 - wallThk - baseProjection, 0.0, 0.0 - wallThk - baseProjection, num3, 0.0 - wallThk - baseProjection - paperSceneWriter.P(5.0));
		paperSceneWriter.Title((num2 - wallThk - baseProjection) / 2.0, 0.0 - baseThk - paperSceneWriter.P(16.0), "CHI TIẾT MẠCH NGỪNG & NÁCH BỂ NƯỚC", "CHỐNG THẤM WATERSTOP PVC");
		return paperSceneWriter.Scene;
	}

	public static DrawingScene LjReyRfofJP(TankDesignContext tankDesignContext_0, double double_0)
	{
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		PaperSceneWriter paperSceneWriter = new PaperSceneWriter(double_0);
		TankModel model = tankDesignContext_0.Model;
		double wallThk = model.WallThk;
		double num = 110.0;
		double num2 = 55.0;
		double num3 = Math.Min(400.0, model.TeeDip);
		double num4 = 160.0;
		paperSceneWriter.Rect(0.0 - wallThk, 0.0 - num3 - 100.0, 0.0, 320.0);
		if (model.IsBrick())
		{
			paperSceneWriter.mt4eIiFM3lu(0.0 - wallThk, 0.0 - num3 - 100.0, 0.0, num4 + 160.0);
		}
		paperSceneWriter.Line(0.0, 0.0, 320.0, 0.0, "HT_net manh", "DASHED");
		paperSceneWriter.dgVeI9sQwfQ(260.0, 0.0);
		double num5 = 40.0;
		paperSceneWriter.Line(0.0 - wallThk - 160.0, num5 - num2, 100.0, num5 - num2);
		paperSceneWriter.Line(0.0 - wallThk - 160.0, num5 + num2, 100.0, num5 + num2);
		paperSceneWriter.Line(100.0, num4, 100.0, num5 + num2);
		paperSceneWriter.Line(100.0, num5 - num2, 100.0, 0.0 - num3);
		paperSceneWriter.Line(100.0 + num, num4, 100.0 + num, 0.0 - num3);
		paperSceneWriter.Line(100.0, num4, 100.0 + num, num4, "HT_net manh");
		paperSceneWriter.Line(100.0, 0.0 - num3, 100.0 + num, 0.0 - num3, "HT_net manh");
		double num6 = 340.0;
		paperSceneWriter.BtueILcaoiO(new Point[3]
		{
			new Point(100.0 + num, num4 - 30.0),
			new Point(num6 - paperSceneWriter.P(3.0), num4 - 10.0),
			new Point(num6, num4 - 10.0)
		});
		paperSceneWriter.Text(num6 + paperSceneWriter.P(1.0), num4 - 10.0 - paperSceneWriter.P(PaperSceneWriter.SmallMm * 0.4), "ĐẦU TRÊN NHÔ KHỎI MẶT NƯỚC 160 (THÔNG TẮC)", PaperSceneWriter.SmallMm, "LEFT");
		paperSceneWriter.BtueILcaoiO(new Point[3]
		{
			new Point(100.0 + num, (0.0 - num3) * 0.6),
			new Point(num6 - paperSceneWriter.P(3.0), (0.0 - num3) * 0.6),
			new Point(num6, (0.0 - num3) * 0.6)
		});
		paperSceneWriter.Text(num6 + paperSceneWriter.P(1.0), (0.0 - num3) * 0.6 - paperSceneWriter.P(PaperSceneWriter.SmallMm * 0.4), "CÚT T PVC D110 NGẬP SÂU " + PaperSceneWriter.EMmeICo69Vg(num3) + " CHẮN VÁNG BÙN", PaperSceneWriter.SmallMm, "LEFT");
		paperSceneWriter.DimV(0.0 - wallThk - 160.0, 0.0 - num3, 0.0 - wallThk - 160.0, 0.0, 0.0 - wallThk - 160.0 - paperSceneWriter.P(5.0));
		paperSceneWriter.DimV(0.0 - wallThk - 160.0, 0.0, 0.0 - wallThk - 160.0, num4, 0.0 - wallThk - 160.0 - paperSceneWriter.P(5.0));
		paperSceneWriter.Title(80.0, 0.0 - num3 - 100.0 - paperSceneWriter.P(14.0), "CHI TIẾT ỐNG CÚT CHỮ T BỂ TỰ HOẠI", "PVC D110 QUA THÀNH BỂ");
		return paperSceneWriter.Scene;
	}

	public static DrawingScene HMueyJcLrOX(TankDesignContext tankDesignContext_0, double double_0)
	{
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		PaperSceneWriter paperSceneWriter = new PaperSceneWriter(double_0);
		TankModel model = tankDesignContext_0.Model;
		TankRebarConfig config = tankDesignContext_0.Config;
		double num = tankDesignContext_0.SlabY1 - tankDesignContext_0.SlabY0;
		double num2 = ((tankDesignContext_0.Slabs.Count <= 0) ? model.SlabWidth : tankDesignContext_0.Slabs[0].Length);
		double roofThk = model.RoofThk;
		double slabCover = config.SlabCover;
		TankRebarItem tankRebarItem = tankDesignContext_0.Rebar("SLAB_MAIN");
		TankRebarItem tankRebarItem2 = tankDesignContext_0.Rebar("SLAB_DIST");
		TankRebarItem tankRebarItem3 = tankDesignContext_0.Rebar("SLAB_LIFT");
		paperSceneWriter.Rect(0.0, 0.0, num, num2);
		double tx = num + paperSceneWriter.P(6.0);
		if (tankRebarItem != null)
		{
			paperSceneWriter.Line(slabCover, num2 * 0.35, num - slabCover, num2 * 0.35);
			paperSceneWriter.Line(num * 0.15, slabCover, num * 0.15, num2 - slabCover, "HT_net manh");
			paperSceneWriter.RebarTag(num * 0.45, num2 * 0.35, tx, num2 - paperSceneWriter.P(2.0), tankRebarItem.Mark, tankRebarItem.CountPerUnit + "Ø" + tankRebarItem.Dia);
		}
		if (tankRebarItem2 != null)
		{
			paperSceneWriter.Line(num * 0.7, slabCover, num * 0.7, num2 - slabCover);
			paperSceneWriter.Line(slabCover, num2 * 0.85, num - slabCover, num2 * 0.85, "HT_net manh");
			paperSceneWriter.RebarTag(num * 0.7, num2 * 0.6, tx, num2 - paperSceneWriter.P(8.0), tankRebarItem2.Mark, tankRebarItem2.Label);
		}
		if (tankRebarItem3 != null)
		{
			double[] array = new double[2] { 0.22, 0.78 };
			foreach (double num3 in array)
			{
				paperSceneWriter.Circle(num * num3, num2 / 2.0, 40.0);
			}
		}
		paperSceneWriter.DimH(0.0, 0.0, num, 0.0, 0.0 - paperSceneWriter.P(6.0));
		paperSceneWriter.DimV(0.0, 0.0, 0.0, num2, 0.0 - paperSceneWriter.P(6.0));
		paperSceneWriter.SectionCut(num * 0.5, 0.0 - paperSceneWriter.P(2.0), num * 0.5, num2 + paperSceneWriter.P(2.0), "3", 1.0, 0.0);
		double num4 = 0.0 - paperSceneWriter.P(30.0) - roofThk;
		paperSceneWriter.Rect(0.0, num4, num, num4 + roofThk);
		if (tankRebarItem != null)
		{
			double double_1 = ((tankRebarItem.Segs.Length != 0) ? tankRebarItem.Segs[0] : 0.0);
			paperSceneWriter.lumeIx0ZMS1(slabCover, num - slabCover, num4 + slabCover + (double)tankRebarItem.Dia / 2.0, double_1);
		}
		if (tankRebarItem2 != null)
		{
			paperSceneWriter.qPpeIj2yV8x(slabCover, num - slabCover, num4 + slabCover + (double)(tankRebarItem?.Dia ?? 8) + (double)tankRebarItem2.Dia / 2.0, tankRebarItem2.Spacing, tankRebarItem2.Dia);
		}
		if (tankRebarItem3 != null)
		{
			double[] array = new double[2] { 0.22, 0.78 };
			foreach (double num5 in array)
			{
				double num6 = num * num5;
				paperSceneWriter.UaUeIUksIMB(new Point[6]
				{
					new Point(num6 - 100.0, num4 + slabCover),
					new Point(num6 - 40.0, num4 + slabCover),
					new Point(num6 - 40.0, num4 + roofThk + 50.0),
					new Point(num6 + 40.0, num4 + roofThk + 50.0),
					new Point(num6 + 40.0, num4 + slabCover),
					new Point(num6 + 100.0, num4 + slabCover)
				}, bool_0: false);
			}
			paperSceneWriter.RebarTag(num * 0.78 + 40.0, num4 + roofThk + 30.0, tx, num4 + roofThk + paperSceneWriter.P(4.0), tankRebarItem3.Mark, tankRebarItem3.CountPerUnit + "Ø" + tankRebarItem3.Dia + " MÓC CẨU");
		}
		paperSceneWriter.DimH(0.0, num4, num, num4, num4 - paperSceneWriter.P(6.0));
		paperSceneWriter.DimV(num, num4, num, num4 + roofThk, num + paperSceneWriter.P(4.0));
		paperSceneWriter.Text(num / 2.0, num4 - paperSceneWriter.P(12.0), "MẶT CẮT 3-3", PaperSceneWriter.TextMm, "CENTER", 0.0, "HT_Name", underline: true);
		paperSceneWriter.Title(num / 2.0, num4 - paperSceneWriter.P(20.0), "CHI TIẾT TẤM ĐAN TĐ1 (SL: " + tankDesignContext_0.Slabs.Count + " TẤM)", model.ConcreteGrade + " DÀY " + PaperSceneWriter.EMmeICo69Vg(roofThk));
		return paperSceneWriter.Scene;
	}

	public static DrawingScene t0qeyDtJAQh(TankDesignContext tankDesignContext_0, double double_0)
	{
		PaperSceneWriter paperSceneWriter = new PaperSceneWriter(double_0);
		TankModel model = tankDesignContext_0.Model;
		double wallThk = model.WallThk;
		double num = Math.Max(model.BeamTop(), model.BeamBottom());
		TankRebarItem tankRebarItem = tankDesignContext_0.Rebar("BEAM_MAIN");
		TankRebarItem tankRebarItem2 = tankDesignContext_0.Rebar("BEAM_STIR");
		int num2 = tankRebarItem?.Dia ?? 14;
		int num3 = tankRebarItem2?.Dia ?? 6;
		paperSceneWriter.Rect(0.0, 0.0, wallThk, num);
		paperSceneWriter.Rect(25.0, 25.0, wallThk - 25.0, num - 25.0);
		paperSceneWriter.Line(25.0, num - 25.0, 70.0, num - 25.0 - 45.0);
		paperSceneWriter.Line(33.0, num - 25.0, 78.0, num - 25.0 - 45.0);
		double num4 = 25.0 + (double)num3 + (double)num2 / 2.0;
		paperSceneWriter.Dot(num4, num4, num2);
		paperSceneWriter.Dot(wallThk - num4, num4, num2);
		paperSceneWriter.Dot(num4, num - num4, num2);
		paperSceneWriter.Dot(wallThk - num4, num - num4, num2);
		double tx = wallThk + paperSceneWriter.P(8.0);
		if (tankRebarItem != null)
		{
			paperSceneWriter.RebarTag(wallThk - num4, num - num4, tx, num + paperSceneWriter.P(2.0), tankRebarItem.Mark, tankRebarItem.Label);
		}
		if (tankRebarItem2 != null)
		{
			paperSceneWriter.RebarTag(wallThk - 25.0, num / 2.0, tx, num / 2.0 - paperSceneWriter.P(4.0), tankRebarItem2.Mark, tankRebarItem2.Label);
		}
		paperSceneWriter.DimH(0.0, 0.0, wallThk, 0.0, 0.0 - paperSceneWriter.P(5.0));
		paperSceneWriter.DimV(0.0, 0.0, 0.0, num, 0.0 - paperSceneWriter.P(5.0));
		paperSceneWriter.Title(wallThk / 2.0, 0.0 - paperSceneWriter.P(16.0), "MẶT CẮT GIẰNG 4-4", "GIẰNG ĐỈNH + CHÂN TƯỜNG");
		return paperSceneWriter.Scene;
	}

	public static DrawingScene k6AeybOC2R0(TankDesignContext tankDesignContext_0, double double_0)
	{
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		PaperSceneWriter paperSceneWriter = new PaperSceneWriter(double_0);
		TankModel model = tankDesignContext_0.Model;
		double roofThk = model.RoofThk;
		double manholeCurbThk = model.ManholeCurbThk;
		double manholeCurbHeight = model.ManholeCurbHeight;
		double coverSoil = model.CoverSoil;
		double coverInner = model.CoverInner;
		double num = Math.Min(model.ManholeSize / 2.0, 350.0);
		TankRebarItem tankRebarItem = tankDesignContext_0.Rebar("ROOF_X");
		TankRebarItem tankRebarItem2 = tankDesignContext_0.Rebar("ROOF_TRIM");
		paperSceneWriter.Rect(-600.0, 0.0, 0.0 - manholeCurbThk, roofThk);
		paperSceneWriter.Rect(0.0 - manholeCurbThk, 0.0, 0.0, roofThk + manholeCurbHeight);
		paperSceneWriter.Line(-600.0, -40.0, -600.0, roofThk + 40.0, "HT_net manh");
		paperSceneWriter.Rect((0.0 - manholeCurbThk) / 2.0, roofThk + manholeCurbHeight, num, roofThk + manholeCurbHeight + 40.0, "HT_net manh");
		paperSceneWriter.Text(num / 2.0, roofThk + manholeCurbHeight + 40.0 + paperSceneWriter.P(1.5), "NẮP ĐAN BTCT / GANG DÀY 40", PaperSceneWriter.SmallMm);
		double tx = num + paperSceneWriter.P(10.0);
		if (tankRebarItem != null)
		{
			int dia = tankRebarItem.Dia;
			double num2 = roofThk - coverSoil - (double)dia / 2.0;
			double num3 = coverInner + (double)dia / 2.0;
			paperSceneWriter.UaUeIUksIMB(new Point[3]
			{
				new Point(-600.0, num2),
				new Point(0.0 - coverSoil, num2),
				new Point(0.0 - coverSoil, roofThk + manholeCurbHeight - coverSoil)
			}, bool_0: false);
			paperSceneWriter.UaUeIUksIMB(new Point[3]
			{
				new Point(-600.0, num3),
				new Point(0.0 - coverSoil - 10.0, num3),
				new Point(0.0 - coverSoil - 10.0, roofThk + manholeCurbHeight - coverSoil - 10.0)
			}, bool_0: false);
			paperSceneWriter.RebarTag(-350.0, num2, tx, roofThk + manholeCurbHeight, tankRebarItem.Mark, tankRebarItem.Label + " (BẺ LÊN GỜ)");
		}
		if (tankRebarItem2 != null)
		{
			double num4 = 0.0 - manholeCurbThk - 50.0;
			paperSceneWriter.Dot(num4, roofThk - coverSoil - (double)tankRebarItem2.Dia, tankRebarItem2.Dia);
			paperSceneWriter.Dot(num4, coverInner + (double)tankRebarItem2.Dia, tankRebarItem2.Dia);
			paperSceneWriter.RebarTag(num4, coverInner + (double)tankRebarItem2.Dia, tx, roofThk / 2.0, tankRebarItem2.Mark, tankRebarItem2.CountPerUnit / 4 + "Ø" + tankRebarItem2.Dia + " GIA CƯỜNG");
		}
		paperSceneWriter.DimH(0.0 - manholeCurbThk, 0.0, 0.0, 0.0, 0.0 - paperSceneWriter.P(5.0));
		paperSceneWriter.DimH(0.0, 0.0, num, 0.0, 0.0 - paperSceneWriter.P(5.0), "LỖ " + PaperSceneWriter.EMmeICo69Vg(model.ManholeSize));
		paperSceneWriter.DimV(-600.0, 0.0, -600.0, roofThk, -600.0 - paperSceneWriter.P(5.0));
		paperSceneWriter.DimV(-600.0, roofThk, -600.0, roofThk + manholeCurbHeight, -600.0 - paperSceneWriter.P(5.0));
		paperSceneWriter.Title(-150.0, 0.0 - paperSceneWriter.P(16.0), "CHI TIẾT LỖ THĂM NẮP BỂ");
		return paperSceneWriter.Scene;
	}

	internal static bool wQ7CulQcdQZAdK4xnYAv()
	{
		return CQ1a2oQcYZrgdXnMJhQD == null;
	}
}
