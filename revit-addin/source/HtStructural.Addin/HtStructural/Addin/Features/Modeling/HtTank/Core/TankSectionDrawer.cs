using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Modeling.HtTank.Core;

public static class TankSectionDrawer
{
	private sealed class Tag
	{
		public double X;

		public double Y;

		public string Mark;

		public string Label;

		private static object uH5iR12uIB9IWhrbqhKx;

		internal static bool LQdPqr2uy6QIWsx0qjLI()
		{
			return uH5iR12uIB9IWhrbqhKx == null;
		}
	}

	private static object XvJLZLQcEgVOawC0ulfg;

	public static DrawingScene u8ceIYw6dqN(TankDesignContext tankDesignContext_0, double double_0)
	{
		return wwoeIpx4VMm(tankDesignContext_0, double_0, bool_0: true);
	}

	public static DrawingScene HDCeIddqem8(TankDesignContext tankDesignContext_0, double double_0)
	{
		return wwoeIpx4VMm(tankDesignContext_0, double_0, bool_0: false);
	}

	public static DrawingScene wwoeIpx4VMm(TankDesignContext tankDesignContext_0, double double_0, bool bool_0)
	{
		//IL_0d6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d93: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0946: Unknown result type (might be due to invalid IL or missing references)
		//IL_095a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_097e: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0921: Unknown result type (might be due to invalid IL or missing references)
		//IL_0932: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aac: Unknown result type (might be due to invalid IL or missing references)
		PaperSceneWriter paperSceneWriter = new PaperSceneWriter(double_0);
		TankModel model = tankDesignContext_0.Model;
		_ = tankDesignContext_0.Config;
		double num = (bool_0 ? model.InnerLength : model.InnerWidth);
		double innerHeight = model.InnerHeight;
		double wallThk = model.WallThk;
		double baseThk = model.BaseThk;
		double roofThk = model.RoofThk;
		double baseProjection = model.BaseProjection;
		double leanExtension = model.LeanExtension;
		double leanThk = model.LeanThk;
		double num2 = model.BeamTop();
		double num3 = model.BeamBottom();
		double num4 = 0.0 - (wallThk + baseProjection);
		double num5 = num + wallThk + baseProjection;
		double effectiveWaterDepth = tankDesignContext_0.Geometry.EffectiveWaterDepth;
		double groundZ = tankDesignContext_0.GroundZ;
		bool flag = model.IsBrick();
		List<Tag> list = new List<Tag>();
		bool flag2 = bool_0 && model.Kind == TankKind.UndergroundWater && model.SumpSize > 0.0 && model.SumpDepth > 0.0;
		double num6 = tankDesignContext_0.SumpX0;
		double sumpSize = model.SumpSize;
		double num7 = ((!flag2) ? 0.0 : model.SumpDepth);
		if (flag2)
		{
			num6 = Math.Max(model.HaunchSize + 50.0, Math.Min(num - sumpSize - Math.Max(50.0, model.HaunchSize), num6));
		}
		double num8 = num6 - baseThk;
		double num9 = Math.Min(num5, num6 + sumpSize + baseThk);
		double num10 = Math.Max(num4, num8 - num7);
		double num11 = Math.Min(num5, num9 + num7);
		if (!flag2)
		{
			paperSceneWriter.Rect(num4 - leanExtension, 0.0 - baseThk - leanThk, num5 + leanExtension, 0.0 - baseThk, "HT_net manh");
			paperSceneWriter.T0DeIeBuif7(num4 - leanExtension, 0.0 - baseThk - leanThk, num5 + leanExtension, 0.0 - baseThk);
			paperSceneWriter.Text((num4 + num5) / 2.0, 0.0 - baseThk - leanThk - paperSceneWriter.P(3.2), "BÊ TÔNG LÓT ĐÁ 4x6 " + model.LeanGrade + " DÀY " + PaperSceneWriter.EMmeICo69Vg(leanThk), PaperSceneWriter.SmallMm);
			paperSceneWriter.Rect(num4, 0.0 - baseThk, num5, 0.0);
		}
		else
		{
			List<Point> list2 = new List<Point>
			{
				new Point(num4, 0.0),
				new Point(num6, 0.0),
				new Point(num6, 0.0 - num7),
				new Point(num6 + sumpSize, 0.0 - num7),
				new Point(num6 + sumpSize, 0.0),
				new Point(num5, 0.0)
			};
			if (num11 < num5 - 1.0)
			{
				list2.Add(new Point(num5, 0.0 - baseThk));
				list2.Add(new Point(num11, 0.0 - baseThk));
			}
			list2.Add(new Point(num9, 0.0 - baseThk - num7));
			list2.Add(new Point(num8, 0.0 - baseThk - num7));
			if (!(num10 <= num4 + 1.0))
			{
				list2.Add(new Point(num10, 0.0 - baseThk));
			}
			list2.Add(new Point(num4, 0.0 - baseThk));
			paperSceneWriter.UaUeIUksIMB(list2, bool_0: true);
			List<Point> list3 = new List<Point>
			{
				new Point(num4 - leanExtension, 0.0 - baseThk),
				new Point(num10, 0.0 - baseThk),
				new Point(num8, 0.0 - baseThk - num7),
				new Point(num9, 0.0 - baseThk - num7)
			};
			if (num11 >= num5 - 1.0)
			{
				list3.Add(new Point(num5 + leanExtension, 0.0 - baseThk - num7));
				list3.Add(new Point(num5 + leanExtension, 0.0 - baseThk - num7 - leanThk));
			}
			else
			{
				list3.Add(new Point(num11, 0.0 - baseThk));
				list3.Add(new Point(num5 + leanExtension, 0.0 - baseThk));
				list3.Add(new Point(num5 + leanExtension, 0.0 - baseThk - leanThk));
				list3.Add(new Point(num11 + leanThk * 0.4, 0.0 - baseThk - leanThk));
			}
			list3.Add(new Point(num9 + leanThk * 0.4, 0.0 - baseThk - num7 - leanThk));
			list3.Add(new Point(num8 - leanThk * 0.4, 0.0 - baseThk - num7 - leanThk));
			list3.Add(new Point(num10 - leanThk * 0.4, 0.0 - baseThk - leanThk));
			list3.Add(new Point(num4 - leanExtension, 0.0 - baseThk - leanThk));
			paperSceneWriter.UaUeIUksIMB(list3, bool_0: true, "HT_net manh");
			paperSceneWriter.T0DeIeBuif7(num4 - leanExtension, 0.0 - baseThk - leanThk, num10 - leanThk * 0.4, 0.0 - baseThk);
			paperSceneWriter.T0DeIeBuif7(num8, 0.0 - baseThk - num7 - leanThk, num9, 0.0 - baseThk - num7);
			if (!(num11 >= num5 - 1.0))
			{
				paperSceneWriter.T0DeIeBuif7(num11 + leanThk * 0.4, 0.0 - baseThk - leanThk, num5 + leanExtension, 0.0 - baseThk);
			}
			paperSceneWriter.Text(num6 + sumpSize / 2.0, 0.0 - num7 + paperSceneWriter.P(2.2), "RỐN BỂ " + PaperSceneWriter.EMmeICo69Vg(sumpSize) + "x" + PaperSceneWriter.EMmeICo69Vg(sumpSize) + "x" + PaperSceneWriter.EMmeICo69Vg(num7), PaperSceneWriter.SmallMm * 0.9);
			paperSceneWriter.Text((num4 - leanExtension + num10) / 2.0, 0.0 - baseThk - leanThk - paperSceneWriter.P(3.2), "BÊ TÔNG LÓT ĐÁ 4x6 " + model.LeanGrade + " DÀY " + PaperSceneWriter.EMmeICo69Vg(leanThk), PaperSceneWriter.SmallMm);
		}
		double[] array = new double[2]
		{
			0.0 - wallThk,
			num
		};
		foreach (double num12 in array)
		{
			double num13 = num12 + wallThk;
			if (flag)
			{
				if (!(num3 <= 0.0))
				{
					j18eItZPFPA(paperSceneWriter, tankDesignContext_0, num12, 0.0, num13, num3, list, num12 >= 0.0);
				}
				paperSceneWriter.Rect(num12, num3, num13, innerHeight - num2);
				paperSceneWriter.mt4eIiFM3lu(num12, num3, num13, innerHeight - num2);
				if (!(num2 <= 0.0))
				{
					j18eItZPFPA(paperSceneWriter, tankDesignContext_0, num12, innerHeight - num2, num13, innerHeight, list, bool_0: false);
				}
			}
			else
			{
				paperSceneWriter.Rect(num12, 0.0, num13, innerHeight);
			}
		}
		if (flag)
		{
			list.Add(new Tag
			{
				X = num + wallThk * 0.5,
				Y = (num3 + innerHeight - num2) * 0.55,
				Mark = "",
				Label = "TƯỜNG GẠCH ĐẶC VXM M75 DÀY " + PaperSceneWriter.EMmeICo69Vg(wallThk)
			});
		}
		if (!flag && model.HaunchSize > 0.0)
		{
			double haunchSize = model.HaunchSize;
			paperSceneWriter.Line(0.0, haunchSize, haunchSize, 0.0);
			paperSceneWriter.Line(num, haunchSize, num - haunchSize, 0.0);
		}
		if (bool_0)
		{
			for (int j = 0; j < tankDesignContext_0.Dividers.Count; j++)
			{
				TankSpan tankSpan2 = tankDesignContext_0.Dividers[j];
				TankOpeningRect tankOpeningRect2 = tankDesignContext_0.Openings[j];
				paperSceneWriter.Rect(tankSpan2.PNweIBFNgKw, 0.0, tankSpan2.X1, innerHeight);
				if (flag)
				{
					paperSceneWriter.mt4eIiFM3lu(tankSpan2.PNweIBFNgKw, 0.0, tankSpan2.X1, innerHeight);
				}
				paperSceneWriter.Rect(tankSpan2.PNweIBFNgKw, tankOpeningRect2.Z0, tankSpan2.X1, tankOpeningRect2.Z1, "HT_net khuat", "DASHED");
				paperSceneWriter.Line(tankSpan2.X1, tankOpeningRect2.V1neI6CrFDT, tankSpan2.X1 + paperSceneWriter.P(4.5), tankOpeningRect2.V1neI6CrFDT + paperSceneWriter.P(3.0), "HT_Link");
				paperSceneWriter.Text(tankSpan2.X1 + paperSceneWriter.P(5.0), tankOpeningRect2.V1neI6CrFDT + paperSceneWriter.P(3.0), "LỖ THÔNG NƯỚC " + PaperSceneWriter.EMmeICo69Vg(tankOpeningRect2.Width) + "x" + PaperSceneWriter.EMmeICo69Vg(tankOpeningRect2.Height), PaperSceneWriter.SmallMm * 0.85, "LEFT");
				if (model.Kind == TankKind.Septic && !(innerHeight - effectiveWaterDepth < 120.0))
				{
					double num14 = Math.Min(100.0, (innerHeight - effectiveWaterDepth) * 0.6);
					double num15 = innerHeight - num14 - 30.0;
					double num16 = innerHeight - 30.0;
					paperSceneWriter.Rect(tankSpan2.PNweIBFNgKw, num15, tankSpan2.X1, num16, "HT_net khuat", "DASHED");
					if (j == 0)
					{
						paperSceneWriter.Line(tankSpan2.X1, (num15 + num16) / 2.0, tankSpan2.X1 + paperSceneWriter.P(4.5), (num15 + num16) / 2.0 + paperSceneWriter.P(2.5), "HT_Link");
						paperSceneWriter.Text(tankSpan2.X1 + paperSceneWriter.P(5.0), (num15 + num16) / 2.0 + paperSceneWriter.P(2.5), "LỖ THÔNG HƠI VÁCH", PaperSceneWriter.SmallMm * 0.85, "LEFT");
					}
				}
			}
		}
		List<double> list4 = new List<double>();
		if (!model.IsPrecast())
		{
			if (!bool_0)
			{
				if (tankDesignContext_0.ManholeCenters.Count > 0)
				{
					list4.Add(model.InnerWidth / 2.0);
				}
			}
			else
			{
				list4.AddRange(tankDesignContext_0.ManholeCenters);
			}
		}
		z3neIz2NonB(paperSceneWriter, tankDesignContext_0, bool_0, num, list4, list);
		paperSceneWriter.F56eIlijSfe(num4 - leanExtension - paperSceneWriter.P(14.0), 0.0 - wallThk, groundZ);
		paperSceneWriter.F56eIlijSfe(num + wallThk, num5 + leanExtension + paperSceneWriter.P(14.0), groundZ);
		paperSceneWriter.Line(0.0, effectiveWaterDepth, num, effectiveWaterDepth, "HT_net manh", "DASHED");
		paperSceneWriter.dgVeI9sQwfQ(num * 0.72, effectiveWaterDepth);
		if (bool_0)
		{
			for (int k = 0; k < tankDesignContext_0.Compartments.Count; k++)
			{
				double y = effectiveWaterDepth * 0.55;
				paperSceneWriter.Text(tankDesignContext_0.Compartments[k].Center, y, tankDesignContext_0.HGBeI2ivPkx(k), PaperSceneWriter.SmallMm);
			}
			K2VeyVkx56h(paperSceneWriter, tankDesignContext_0, num, groundZ, num6, sumpSize, num7);
		}
		else
		{
			paperSceneWriter.Text(num / 2.0, effectiveWaterDepth * 0.55, tankDesignContext_0.HGBeI2ivPkx(0), PaperSceneWriter.SmallMm);
		}
		aMHeynGyZbc(paperSceneWriter, tankDesignContext_0, bool_0, num, num4, num5, flag2, num6, sumpSize, num7, num8, num9, num10, num11, list);
		if (!flag)
		{
			j1IeysZakTv(paperSceneWriter, tankDesignContext_0, bool_0, num, list);
		}
		double num17 = ((!flag2) ? (0.0 - baseThk - leanThk) : (0.0 - baseThk - num7 - leanThk));
		double double_1 = num4 - leanExtension - paperSceneWriter.P(20.0);
		paperSceneWriter.btdeIMRG2fy(double_1, groundZ, tankDesignContext_0.CaFeI0Fn3lP(groundZ) + " (CỐT SÂN HT)", bool_0: false);
		if (Math.Abs(groundZ - (innerHeight + roofThk)) > 1.0)
		{
			paperSceneWriter.btdeIMRG2fy(double_1, innerHeight + roofThk, tankDesignContext_0.CaFeI0Fn3lP(innerHeight + roofThk) + " (MẶT NẮP)", bool_0: false);
		}
		paperSceneWriter.btdeIMRG2fy(double_1, 0.0, tankDesignContext_0.CaFeI0Fn3lP(0.0) + " (ĐÁY BỂ)", bool_0: false);
		paperSceneWriter.btdeIMRG2fy(double_1, 0.0 - baseThk - leanThk, tankDesignContext_0.CaFeI0Fn3lP(0.0 - baseThk - leanThk) + " (CỐT ĐÁY MÓNG)", bool_0: false);
		w1IeyHmj75l(paperSceneWriter, tankDesignContext_0, bool_0, num, num4, num5, num17);
		tLheyUycBst(paperSceneWriter, list, num5 + leanExtension + paperSceneWriter.P(15.0), innerHeight + roofThk + paperSceneWriter.P(6.0));
		string text = ((model.Kind != TankKind.Septic) ? " (BỂ NƯỚC NGẦM)" : " (BỂ TỰ HOẠI)");
		string title = (bool_0 ? "MẶT CẮT 1-1" : "MẶT CẮT 2-2") + text;
		paperSceneWriter.Title(num / 2.0, num17 - paperSceneWriter.P(28.0), title);
		return paperSceneWriter.Scene;
	}

	private static void j18eItZPFPA(PaperSceneWriter paperSceneWriter_0, TankDesignContext tankDesignContext_0, double double_0, double double_1, double double_2, double double_3, List<Tag> list_0, bool bool_0)
	{
		TankRebarConfig config = tankDesignContext_0.Config;
		paperSceneWriter_0.Rect(double_0, double_1, double_2, double_3);
		int num = Math.Max(config.BeamMain.Dia, 10);
		int num2 = Math.Max(config.BeamStirrup.Dia, 6);
		paperSceneWriter_0.Rect(double_0 + 25.0, double_1 + 25.0, double_2 - 25.0, double_3 - 25.0);
		double num3 = 25.0 + (double)num2 + (double)num / 2.0;
		paperSceneWriter_0.Dot(double_0 + num3, double_1 + num3, num);
		paperSceneWriter_0.Dot(double_2 - num3, double_1 + num3, num);
		paperSceneWriter_0.Dot(double_0 + num3, double_3 - num3, num);
		paperSceneWriter_0.Dot(double_2 - num3, double_3 - num3, num);
		if (bool_0)
		{
			TankRebarItem tankRebarItem = tankDesignContext_0.Rebar("BEAM_MAIN");
			TankRebarItem tankRebarItem2 = tankDesignContext_0.Rebar("BEAM_STIR");
			if (tankRebarItem != null)
			{
				list_0.Add(new Tag
				{
					X = double_2 - num3,
					Y = double_3 - num3,
					Mark = tankRebarItem.Mark,
					Label = tankRebarItem.Label + " (GIẰNG)"
				});
			}
			if (tankRebarItem2 != null)
			{
				list_0.Add(new Tag
				{
					X = double_2 - 25.0,
					Y = (double_1 + double_3) / 2.0,
					Mark = tankRebarItem2.Mark,
					Label = tankRebarItem2.Label
				});
			}
		}
	}

	private static void z3neIz2NonB(PaperSceneWriter paperSceneWriter_0, TankDesignContext tankDesignContext_0, bool bool_0, double double_0, List<double> list_0, List<Tag> list_1)
	{
		//IL_063b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0640: Unknown result type (might be due to invalid IL or missing references)
		//IL_065f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0664: Unknown result type (might be due to invalid IL or missing references)
		//IL_0683: Unknown result type (might be due to invalid IL or missing references)
		//IL_0688: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a5: Unknown result type (might be due to invalid IL or missing references)
		TankModel model = tankDesignContext_0.Model;
		TankRebarConfig config = tankDesignContext_0.Config;
		double innerHeight = model.InnerHeight;
		double wallThk = model.WallThk;
		double roofThk = model.RoofThk;
		double num = innerHeight;
		double num2 = innerHeight + roofThk;
		if (!model.IsPrecast())
		{
			double kE2JiTxE6Xb = model.ManholeSize;
			double manholeCurbThk = model.ManholeCurbThk;
			double manholeCurbHeight = model.ManholeCurbHeight;
			List<double[]> list = (from g in list_0
				select new double[2]
				{
					g - kE2JiTxE6Xb / 2.0,
					g + kE2JiTxE6Xb / 2.0
				} into g
				orderby g[0]
				select g).ToList();
			double num3 = 0.0 - wallThk;
			List<double[]> list2 = new List<double[]>();
			foreach (double[] item in list)
			{
				list2.Add(new double[2]
				{
					num3,
					item[0] - manholeCurbThk
				});
				num3 = item[1] + manholeCurbThk;
			}
			list2.Add(new double[2]
			{
				num3,
				double_0 + wallThk
			});
			foreach (double[] item2 in list2)
			{
				paperSceneWriter_0.Rect(item2[0], num, item2[1], num2);
			}
			foreach (double[] item3 in list)
			{
				paperSceneWriter_0.Rect(item3[0] - manholeCurbThk, num, item3[0], num2 + manholeCurbHeight);
				paperSceneWriter_0.Rect(item3[1], num, item3[1] + manholeCurbThk, num2 + manholeCurbHeight);
				paperSceneWriter_0.Rect(item3[0] - manholeCurbThk * 0.5, num2 + manholeCurbHeight, item3[1] + manholeCurbThk * 0.5, num2 + manholeCurbHeight + 40.0, "HT_net manh");
				paperSceneWriter_0.Text((item3[0] + item3[1]) / 2.0, num2 + manholeCurbHeight + 40.0 + paperSceneWriter_0.P(1.5), "NẮP THĂM " + PaperSceneWriter.EMmeICo69Vg(kE2JiTxE6Xb) + "x" + PaperSceneWriter.EMmeICo69Vg(kE2JiTxE6Xb), PaperSceneWriter.SmallMm);
			}
			TankRebarItem tankRebarItem = tankDesignContext_0.Rebar((!bool_0) ? "ROOF_Y" : "ROOF_X");
			TankRebarItem tankRebarItem2 = tankDesignContext_0.Rebar((!bool_0) ? "ROOF_X" : "ROOF_Y");
			TankRebarItem tankRebarItem3 = tankDesignContext_0.Rebar("ROOF_TRIM");
			double coverSoil = model.CoverSoil;
			double coverInner = model.CoverInner;
			double num4 = num2 - coverSoil - 6.0;
			double num5 = num + coverInner + 6.0;
			if (tankRebarItem != null)
			{
				int dia = tankRebarItem.Dia;
				double num6 = ((tankRebarItem.Segs.Length == 0) ? 0.0 : tankRebarItem.Segs[0]);
				int num7 = Math.Max(1, config.RoofLayers);
				num4 = num2 - coverSoil - (double)dia / 2.0;
				num5 = num + coverInner + (double)dia / 2.0;
				foreach (double[] item4 in list2)
				{
					double num8 = item4[0] + coverSoil;
					double num9 = item4[1] - coverSoil;
					if (num9 - num8 < 50.0)
					{
						continue;
					}
					if (num7 >= 2)
					{
						paperSceneWriter_0.lumeIx0ZMS1(num8, num9, num4, 0.0 - num6);
					}
					paperSceneWriter_0.lumeIx0ZMS1(num8, num9, (num7 < 2) ? ((num + num2) / 2.0) : num5, num6);
					if (tankRebarItem2 != null)
					{
						if (num7 >= 2)
						{
							paperSceneWriter_0.qPpeIj2yV8x(num8, num9, num4 - (double)(dia + tankRebarItem2.Dia) / 2.0, tankRebarItem2.Spacing, tankRebarItem2.Dia);
						}
						paperSceneWriter_0.qPpeIj2yV8x(num8, num9, num5 + (double)(dia + tankRebarItem2.Dia) / 2.0, tankRebarItem2.Spacing, tankRebarItem2.Dia);
					}
				}
				double[] array = list2[list2.Count - 1];
				double x = Math.Max(array[0] + 60.0, array[1] - 120.0);
				list_1.Add(new Tag
				{
					X = x,
					Y = num4,
					Mark = tankRebarItem.Mark,
					Label = tankRebarItem.Label + ((num7 < 2) ? "" : " (2 LỚP)")
				});
			}
			if (tankRebarItem3 != null && list.Count > 0)
			{
				foreach (double[] item5 in list)
				{
					double[] array2 = new double[2]
					{
						item5[0] - manholeCurbThk - 45.0,
						item5[1] + manholeCurbThk + 45.0
					};
					foreach (double x2 in array2)
					{
						paperSceneWriter_0.Dot(x2, num2 - coverSoil - (double)tankRebarItem3.Dia * 1.2, tankRebarItem3.Dia);
						paperSceneWriter_0.Dot(x2, num + coverInner + (double)tankRebarItem3.Dia * 1.2, tankRebarItem3.Dia);
					}
				}
				double[] array3 = list[list.Count - 1];
				double y = (num4 + num5) * 0.5;
				list_1.Add(new Tag
				{
					X = array3[1] + manholeCurbThk + 45.0,
					Y = y,
					Mark = tankRebarItem3.Mark,
					Label = tankRebarItem3.CountPerUnit / 4 + "Ø" + tankRebarItem3.Dia + " GIA CƯỜNG LỖ"
				});
			}
			if (tankRebarItem2 != null && tankRebarItem != null)
			{
				double[] array4 = list2[list2.Count - 1];
				double x3 = Math.Max(array4[0] + 50.0, array4[1] - 80.0);
				double y2 = num5 + (double)(tankRebarItem.Dia + tankRebarItem2.Dia) / 2.0;
				list_1.Add(new Tag
				{
					X = x3,
					Y = y2,
					Mark = tankRebarItem2.Mark,
					Label = tankRebarItem2.Label
				});
			}
			return;
		}
		double slabCover = config.SlabCover;
		TankRebarItem tankRebarItem4 = tankDesignContext_0.Rebar("SLAB_MAIN");
		TankRebarItem tankRebarItem5 = tankDesignContext_0.Rebar("SLAB_DIST");
		int num11 = tankRebarItem4?.Dia ?? 8;
		int num12 = tankRebarItem5?.Dia ?? 6;
		double num13 = num + slabCover + (double)num11 / 2.0;
		double num14 = num13 + (double)(num11 + num12) / 2.0;
		if (!bool_0)
		{
			paperSceneWriter_0.Rect(tankDesignContext_0.SlabY0, num, tankDesignContext_0.SlabY1, num2);
			double double_1 = ((tankRebarItem4 != null && tankRebarItem4.Segs.Length != 0) ? tankRebarItem4.Segs[0] : 0.0);
			if (tankRebarItem4 != null)
			{
				paperSceneWriter_0.lumeIx0ZMS1(tankDesignContext_0.SlabY0 + slabCover, tankDesignContext_0.SlabY1 - slabCover, num13, double_1);
			}
			if (tankRebarItem5 != null)
			{
				paperSceneWriter_0.qPpeIj2yV8x(tankDesignContext_0.SlabY0 + slabCover, tankDesignContext_0.SlabY1 - slabCover, num14, tankRebarItem5.Spacing, num12);
			}
			TankRebarItem tankRebarItem6 = tankDesignContext_0.Rebar("SLAB_LIFT");
			if (tankRebarItem6 != null)
			{
				double num15 = tankDesignContext_0.SlabY1 - tankDesignContext_0.SlabY0;
				double[] array2 = new double[2] { 0.22, 0.78 };
				foreach (double num16 in array2)
				{
					double num17 = tankDesignContext_0.SlabY0 + num15 * num16;
					paperSceneWriter_0.UaUeIUksIMB(new Point[4]
					{
						new Point(num17 - 40.0, num + slabCover),
						new Point(num17 - 40.0, num2 + 50.0),
						new Point(num17 + 40.0, num2 + 50.0),
						new Point(num17 + 40.0, num + slabCover)
					}, bool_0: false);
				}
				list_1.Add(new Tag
				{
					X = tankDesignContext_0.SlabY0 + num15 * 0.78 + 40.0,
					Y = num2 + 40.0,
					Mark = tankRebarItem6.Mark,
					Label = tankRebarItem6.Label + " (MÓC CẨU)"
				});
			}
			if (tankRebarItem4 != null)
			{
				list_1.Add(new Tag
				{
					X = double_0 * 0.6,
					Y = num13,
					Mark = tankRebarItem4.Mark,
					Label = tankRebarItem4.Label
				});
			}
			if (tankRebarItem5 != null)
			{
				list_1.Add(new Tag
				{
					X = double_0 * 0.3,
					Y = num14,
					Mark = tankRebarItem5.Mark,
					Label = tankRebarItem5.Label
				});
			}
			return;
		}
		foreach (TankSpan slab in tankDesignContext_0.Slabs)
		{
			paperSceneWriter_0.Rect(slab.PNweIBFNgKw, num, slab.X1, num2);
			if (tankRebarItem5 != null)
			{
				paperSceneWriter_0.Line(slab.PNweIBFNgKw + slabCover, num14, slab.X1 - slabCover, num14);
			}
			if (tankRebarItem4 != null)
			{
				paperSceneWriter_0.qPpeIj2yV8x(slab.PNweIBFNgKw + slabCover, slab.X1 - slabCover, num13, tankRebarItem4.Spacing, num11);
			}
		}
		paperSceneWriter_0.Text(double_0 / 2.0, num2 + paperSceneWriter_0.P(2.0), "TẤM ĐAN BTCT ĐÚC SẴN TĐ1 (" + tankDesignContext_0.Slabs.Count + " TẤM)", PaperSceneWriter.SmallMm);
		if (tankDesignContext_0.Slabs.Count > 0)
		{
			TankSpan tankSpan2 = tankDesignContext_0.Slabs[tankDesignContext_0.Slabs.Count - 1];
			if (tankRebarItem4 != null)
			{
				list_1.Add(new Tag
				{
					X = tankSpan2.Center,
					Y = num13,
					Mark = tankRebarItem4.Mark,
					Label = tankRebarItem4.Label
				});
			}
			if (tankRebarItem5 != null)
			{
				list_1.Add(new Tag
				{
					X = tankSpan2.X1 - slabCover - 30.0,
					Y = num14,
					Mark = tankRebarItem5.Mark,
					Label = tankRebarItem5.Label
				});
			}
		}
	}

	private static void K2VeyVkx56h(PaperSceneWriter paperSceneWriter_0, TankDesignContext tankDesignContext_0, double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0562: Unknown result type (might be due to invalid IL or missing references)
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		TankModel model = tankDesignContext_0.Model;
		double wallThk = model.WallThk;
		double innerHeight = model.InnerHeight;
		_ = model.RoofThk;
		double effectiveWaterDepth = tankDesignContext_0.Geometry.EffectiveWaterDepth;
		bool flag = model.Kind == TankKind.Septic;
		foreach (TankPipeFitting pipe in tankDesignContext_0.Geometry.Pipes)
		{
			double num = pipe.Diameter / 2.0;
			string text = pipe.Name.ToUpperInvariant() + " PVC D" + pipe.Diameter.ToString("0");
			if (pipe.Side == "V")
			{
				double num2 = tankDesignContext_0.Compartments[0].PNweIBFNgKw + 140.0 + num;
				if (flag)
				{
					double num3 = double_1 + 380.0;
					paperSceneWriter_0.Line(num2 - num, innerHeight, num2 - num, num3);
					paperSceneWriter_0.Line(num2 + num, innerHeight, num2 + num, num3);
					paperSceneWriter_0.Line(num2 - num - 35.0, num3 + 45.0, num2 + num + 35.0, num3 + 45.0);
					paperSceneWriter_0.Line(num2 - num, num3, num2 - num - 35.0, num3 + 45.0);
					paperSceneWriter_0.Line(num2 + num, num3, num2 + num + 35.0, num3 + 45.0);
					paperSceneWriter_0.Text(num2 + num + paperSceneWriter_0.P(1.5), num3 - paperSceneWriter_0.P(1.0), "ỐNG THÔNG HƠI PVC D" + pipe.Diameter.ToString("0"), PaperSceneWriter.SmallMm, "LEFT");
				}
				else
				{
					double num4 = double_1 + 260.0;
					double num5 = 110.0;
					paperSceneWriter_0.Line(num2 - num, innerHeight, num2 - num, num4);
					paperSceneWriter_0.Line(num2 + num, innerHeight, num2 + num, num4 - 2.0 * num);
					paperSceneWriter_0.Line(num2 - num, num4, num2 + num5 + num, num4);
					paperSceneWriter_0.Line(num2 + num, num4 - 2.0 * num, num2 + num5 - num, num4 - 2.0 * num);
					paperSceneWriter_0.Line(num2 + num5 - num, num4 - 2.0 * num, num2 + num5 - num, num4 - 110.0);
					paperSceneWriter_0.Line(num2 + num5 + num, num4, num2 + num5 + num, num4 - 110.0);
					paperSceneWriter_0.Line(num2 + num5 - num - 10.0, num4 - 110.0, num2 + num5 + num + 10.0, num4 - 110.0, "HT_net manh");
					paperSceneWriter_0.Text(num2 + num5 + num + paperSceneWriter_0.P(1.5), num4 - paperSceneWriter_0.P(2.0), "ỐNG THÔNG HƠI CHỮ U PVC D" + pipe.Diameter.ToString("0"), PaperSceneWriter.SmallMm, "LEFT");
				}
			}
			else if (!(pipe.Side == "S"))
			{
				bool flag2 = pipe.Side == "L";
				double elevation = pipe.Elevation;
				double num6 = (flag2 ? (0.0 - wallThk - 300.0) : (double_0 + wallThk + 260.0));
				double num7 = ((!flag2) ? (double_0 - 100.0) : 100.0);
				paperSceneWriter_0.Line(num6, elevation - num, num7, elevation - num);
				paperSceneWriter_0.Line(num6, elevation + num, num7, elevation + num);
				paperSceneWriter_0.Line(num6, elevation - num, num6, elevation + num);
				if (flag)
				{
					double num8 = ((!flag2) ? (num7 - 2.0 * num) : num7);
					double num9 = num8 + 2.0 * num;
					double num10 = Math.Min(innerHeight - 40.0, elevation + num + 140.0);
					double num11 = Math.Max(150.0, effectiveWaterDepth - model.TeeDip);
					paperSceneWriter_0.Line(num8, num10, num8, elevation + num);
					paperSceneWriter_0.Line(num8, elevation - num, num8, num11);
					paperSceneWriter_0.Line(num9, num10, num9, num11);
					paperSceneWriter_0.Line(num8, num10, num9, num10, "HT_net manh");
					paperSceneWriter_0.Line(num8, num11, num9, num11, "HT_net manh");
				}
				else if (!flag2)
				{
					paperSceneWriter_0.Line(num7, elevation - num, num7, elevation + num);
				}
				else
				{
					paperSceneWriter_0.Line(num7, elevation - num, num7, elevation + num);
					double num12 = num7 + 140.0;
					double num13 = 35.0;
					paperSceneWriter_0.Line(num7, elevation, num12, effectiveWaterDepth, "HT_net manh");
					paperSceneWriter_0.Circle(num12 + num13, effectiveWaterDepth, num13, "HT_net manh");
				}
				paperSceneWriter_0.Text((!flag2) ? (num7 - paperSceneWriter_0.P(1.0)) : num6, elevation + num + paperSceneWriter_0.P(1.2), text, PaperSceneWriter.SmallMm * 0.9, (!flag2) ? "RIGHT" : "LEFT");
			}
			else
			{
				double num14 = ((model.SumpSize > 0.0 && !(double_4 <= 0.0)) ? (double_2 + double_3 * 0.5) : (double_0 - 250.0));
				double num15 = ((!(model.SumpSize <= 0.0) && !(double_4 <= 0.0)) ? (0.0 - double_4 + 80.0) : 120.0);
				double y = double_1 + 120.0;
				paperSceneWriter_0.Line(num14 - num, num15 + 50.0, num14 - num, y);
				paperSceneWriter_0.Line(num14 + num, num15 + 50.0, num14 + num, y);
				paperSceneWriter_0.Rect(num14 - num * 1.6, num15, num14 + num * 1.6, num15 + 50.0);
				paperSceneWriter_0.Line(num14 - num * 1.6, num15 + 25.0, num14 + num * 1.6, num15 + 25.0, "HT_net manh");
				paperSceneWriter_0.BtueILcaoiO(new Point[2]
				{
					new Point(num14 + num, effectiveWaterDepth * 0.35),
					new Point(num14 + paperSceneWriter_0.P(5.0), effectiveWaterDepth * 0.35 + paperSceneWriter_0.P(3.0))
				});
				paperSceneWriter_0.Text(num14 + paperSceneWriter_0.P(5.5), effectiveWaterDepth * 0.35 + paperSceneWriter_0.P(3.0), text, PaperSceneWriter.SmallMm * 0.9, "LEFT");
			}
		}
		if (flag)
		{
			paperSceneWriter_0.Text(double_0 / 2.0, Math.Max(120.0, effectiveWaterDepth - model.TeeDip) - paperSceneWriter_0.P(4.0), "CÚT CHỮ T NGẬP " + PaperSceneWriter.EMmeICo69Vg(model.TeeDip) + " DƯỚI MẶT NƯỚC", PaperSceneWriter.SmallMm * 0.9);
		}
	}

	private static void aMHeynGyZbc(PaperSceneWriter paperSceneWriter_0, TankDesignContext tankDesignContext_0, bool bool_0, double double_0, double double_1, double double_2, bool bool_1, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8, double double_9, List<Tag> list_0)
	{
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0607: Unknown result type (might be due to invalid IL or missing references)
		//IL_060c: Unknown result type (might be due to invalid IL or missing references)
		//IL_061a: Unknown result type (might be due to invalid IL or missing references)
		//IL_061f: Unknown result type (might be due to invalid IL or missing references)
		//IL_064b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Unknown result type (might be due to invalid IL or missing references)
		//IL_065b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		//IL_066b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0670: Unknown result type (might be due to invalid IL or missing references)
		//IL_067e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0683: Unknown result type (might be due to invalid IL or missing references)
		//IL_079a: Unknown result type (might be due to invalid IL or missing references)
		//IL_079f: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_080e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0813: Unknown result type (might be due to invalid IL or missing references)
		//IL_0835: Unknown result type (might be due to invalid IL or missing references)
		//IL_083a: Unknown result type (might be due to invalid IL or missing references)
		TankModel model = tankDesignContext_0.Model;
		TankRebarConfig config = tankDesignContext_0.Config;
		TankRebarItem tankRebarItem = tankDesignContext_0.Rebar("BASE_X");
		TankRebarItem tankRebarItem2 = tankDesignContext_0.Rebar("BASE_Y");
		if (tankRebarItem == null || tankRebarItem2 == null)
		{
			return;
		}
		double baseThk = model.BaseThk;
		double coverSoil = model.CoverSoil;
		double coverInner = model.CoverInner;
		int dia = tankRebarItem.Dia;
		double num = ((tankRebarItem.Segs.Length == 0) ? 0.0 : tankRebarItem.Segs[0]);
		double num2 = double_1 + coverSoil;
		double num3 = double_2 - coverSoil;
		int num4 = Math.Max(1, config.BaseLayers);
		double num5 = 0.0 - baseThk + coverSoil + (double)dia / 2.0;
		double num6 = 0.0 - coverInner - (double)dia / 2.0;
		TankRebarItem tankRebarItem3 = ((!bool_0) ? tankRebarItem2 : tankRebarItem);
		TankRebarItem tankRebarItem4 = ((!bool_0) ? tankRebarItem : tankRebarItem2);
		if (!bool_1 || num4 < 2)
		{
			if (num4 >= 2)
			{
				if (!bool_0)
				{
					paperSceneWriter_0.qPpeIj2yV8x(num2, num3, num5, tankRebarItem4.Spacing, dia);
					paperSceneWriter_0.lumeIx0ZMS1(num2, num3, num5 + (double)dia, num);
					paperSceneWriter_0.qPpeIj2yV8x(num2, num3, num6, tankRebarItem4.Spacing, dia);
					paperSceneWriter_0.lumeIx0ZMS1(num2, num3, num6 - (double)dia, 0.0 - num);
				}
				else
				{
					paperSceneWriter_0.lumeIx0ZMS1(num2, num3, num5, num);
					paperSceneWriter_0.qPpeIj2yV8x(num2, num3, num5 + (double)dia, tankRebarItem4.Spacing, dia);
					paperSceneWriter_0.lumeIx0ZMS1(num2, num3, num6, 0.0 - num);
					paperSceneWriter_0.qPpeIj2yV8x(num2, num3, num6 - (double)dia, tankRebarItem4.Spacing, dia);
				}
			}
			else
			{
				double num7 = (0.0 - baseThk) / 2.0;
				paperSceneWriter_0.lumeIx0ZMS1(num2, num3, num7, num);
				paperSceneWriter_0.qPpeIj2yV8x(num2, num3, num7 + (double)dia, tankRebarItem4.Spacing, dia);
			}
		}
		else
		{
			double num8 = double_3 - coverInner;
			double num9 = double_3 + double_4 + coverInner;
			double num10 = 0.0 - double_5 - coverInner - (double)dia / 2.0;
			double num11 = 0.0 - baseThk - double_5 + coverSoil + (double)dia / 2.0;
			paperSceneWriter_0.UaUeIUksIMB(new Point[8]
			{
				new Point(num2, num6 - num),
				new Point(num2, num6),
				new Point(num8, num6),
				new Point(num8, num10),
				new Point(num9, num10),
				new Point(num9, num6),
				new Point(num3, num6),
				new Point(num3, num6 - num)
			}, bool_0: false);
			List<Point> list = new List<Point>
			{
				new Point(num2, num5 + num),
				new Point(num2, num5),
				new Point(double_8 + coverSoil * 0.5, num5),
				new Point(double_6 + coverSoil * 0.5, num11),
				new Point(double_7 - coverSoil * 0.5, num11)
			};
			if (double_9 >= double_2 - 1.0)
			{
				list.Add(new Point(num3, num11));
				list.Add(new Point(num3, num11 + num));
			}
			else
			{
				list.Add(new Point(double_9 - coverSoil * 0.5, num5));
				list.Add(new Point(num3, num5));
				list.Add(new Point(num3, num5 + num));
			}
			paperSceneWriter_0.UaUeIUksIMB(list, bool_0: false);
			paperSceneWriter_0.qPpeIj2yV8x(num2 + (double)dia, double_8, num5 + (double)dia, tankRebarItem4.Spacing, dia);
			paperSceneWriter_0.qPpeIj2yV8x(num2 + (double)dia, num8 - (double)dia, num6 - (double)dia, tankRebarItem4.Spacing, dia);
			paperSceneWriter_0.qPpeIj2yV8x(double_6 + (double)dia, double_7 - (double)dia, num11 + (double)dia, tankRebarItem4.Spacing, dia);
			paperSceneWriter_0.qPpeIj2yV8x(double_3 + (double)dia, double_3 + double_4 - (double)dia, num10 - (double)dia, tankRebarItem4.Spacing, dia);
			if (!(num9 + (double)dia >= num3 - (double)dia))
			{
				paperSceneWriter_0.qPpeIj2yV8x(num9 + (double)dia, num3 - (double)dia, num6 - (double)dia, tankRebarItem4.Spacing, dia);
			}
			if (double_9 + (double)dia < num3 - (double)dia)
			{
				paperSceneWriter_0.qPpeIj2yV8x(double_9 + (double)dia, num3 - (double)dia, num5 + (double)dia, tankRebarItem4.Spacing, dia);
			}
		}
		TankRebarItem tankRebarItem5 = tankDesignContext_0.Rebar("BASE_U");
		if (tankRebarItem5 != null && num4 >= 2)
		{
			double num12 = Math.Min(180.0, model.BaseProjection + model.WallThk * 0.5);
			double num13 = num5 + (double)dia * 0.5;
			double num14 = num6 - (double)dia * 0.5;
			paperSceneWriter_0.UaUeIUksIMB(new Point[4]
			{
				new Point(num2 + num12, num14),
				new Point(num2, num14),
				new Point(num2, num13),
				new Point(num2 + num12, num13)
			}, bool_0: false);
			paperSceneWriter_0.UaUeIUksIMB(new Point[4]
			{
				new Point(num3 - num12, num14),
				new Point(num3, num14),
				new Point(num3, num13),
				new Point(num3 - num12, num13)
			}, bool_0: false);
			list_0.Add(new Tag
			{
				X = num3,
				Y = (num13 + num14) * 0.5 + 15.0,
				Mark = tankRebarItem5.Mark,
				Label = tankRebarItem5.Label + " (U BO VIỀN)"
			});
		}
		TankRebarItem tankRebarItem6 = tankDesignContext_0.Rebar("BASE_CHAIR");
		if (tankRebarItem6 != null && num4 >= 2)
		{
			double num15 = ((!bool_1) ? (double_0 * 0.65) : Math.Max(num2 + 220.0, double_3 * 0.55));
			double num16 = ((tankRebarItem6.Segs.Length == 0) ? 100.0 : tankRebarItem6.Segs[0]);
			double num17 = ((tankRebarItem6.Segs.Length <= 1) ? 200.0 : tankRebarItem6.Segs[1]);
			double num18 = num5 + (double)dia;
			double num19 = Math.Min(num6 - (double)dia, num18 + num16);
			paperSceneWriter_0.UaUeIUksIMB(new Point[6]
			{
				new Point(num15 - num17 / 2.0 - 50.0, num18),
				new Point(num15 - num17 / 2.0, num18),
				new Point(num15 - num17 / 2.0, num19),
				new Point(num15 + num17 / 2.0, num19),
				new Point(num15 + num17 / 2.0, num18),
				new Point(num15 + num17 / 2.0 + 50.0, num18)
			}, bool_0: false);
			double x = double_0 + model.WallThk * 0.5;
			list_0.Add(new Tag
			{
				X = x,
				Y = (num18 + num19) * 0.5 - 5.0,
				Mark = tankRebarItem6.Mark,
				Label = tankRebarItem6.Label + " (GHẾ KÊ)"
			});
		}
		double num20 = ((bool_1 && !(double_9 < double_2 - 1.0)) ? (0.0 - baseThk - double_5 + coverSoil + (double)dia / 2.0) : num5);
		double y = num20 + (double)dia;
		double y2 = num20;
		list_0.Add(new Tag
		{
			X = num3 - 90.0,
			Y = y,
			Mark = tankRebarItem4.Mark,
			Label = tankRebarItem4.Label
		});
		list_0.Add(new Tag
		{
			X = num3 - 40.0,
			Y = y2,
			Mark = tankRebarItem3.Mark,
			Label = tankRebarItem3.Label + ((num4 < 2) ? "" : " (2 LỚP)")
		});
	}

	private static void j1IeysZakTv(PaperSceneWriter paperSceneWriter_0, TankDesignContext tankDesignContext_0, bool bool_0, double double_0, List<Tag> list_0)
	{
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0619: Unknown result type (might be due to invalid IL or missing references)
		//IL_061e: Unknown result type (might be due to invalid IL or missing references)
		//IL_062b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0630: Unknown result type (might be due to invalid IL or missing references)
		//IL_063d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0642: Unknown result type (might be due to invalid IL or missing references)
		//IL_0652: Unknown result type (might be due to invalid IL or missing references)
		//IL_0657: Unknown result type (might be due to invalid IL or missing references)
		TankModel model = tankDesignContext_0.Model;
		TankRebarConfig config = tankDesignContext_0.Config;
		TankRebarItem tankRebarItem = tankDesignContext_0.Rebar("WALL_V");
		TankRebarItem tankRebarItem2 = tankDesignContext_0.Rebar("WALL_H");
		double innerHeight = model.InnerHeight;
		double wallThk = model.WallThk;
		double baseThk = model.BaseThk;
		double roofThk = model.RoofThk;
		double coverSoil = model.CoverSoil;
		double coverInner = model.CoverInner;
		int num = Math.Max(1, config.WallLayers);
		if (bool_0)
		{
			TankRebarItem tankRebarItem3 = tankDesignContext_0.Rebar("DIV_V");
			TankRebarItem tankRebarItem4 = tankDesignContext_0.Rebar("DIV_H");
			double double_1 = ((!model.IsPrecast()) ? (innerHeight + roofThk - coverSoil - 20.0) : (innerHeight - coverSoil));
			foreach (TankSpan divider in tankDesignContext_0.Dividers)
			{
				if (tankRebarItem3 != null)
				{
					double num2 = Math.Min(120, tankRebarItem3.Dia * 10);
					paperSceneWriter_0.J3OeImt5ZwO(divider.Center, 0.0 - baseThk + coverSoil + 30.0, double_1, num2, (!model.IsPrecast()) ? num2 : 0.0);
				}
				if (tankRebarItem4 != null)
				{
					paperSceneWriter_0.gISeINrWilK(divider.Center + (double)(tankRebarItem3?.Dia ?? 8), 50.0, innerHeight - 50.0, tankRebarItem4.Spacing, tankRebarItem4.Dia);
				}
			}
			if (tankDesignContext_0.Dividers.Count > 0 && tankRebarItem3 != null)
			{
				list_0.Add(new Tag
				{
					X = tankDesignContext_0.Dividers[tankDesignContext_0.Dividers.Count - 1].Center,
					Y = innerHeight * 0.84,
					Mark = tankRebarItem3.Mark,
					Label = tankRebarItem3.Label + " (VÁCH NGĂN)"
				});
			}
		}
		if (tankRebarItem != null)
		{
			int dia = tankRebarItem.Dia;
			double num3 = Math.Min((tankRebarItem.Segs.Length == 0) ? 150.0 : tankRebarItem.Segs[0], wallThk - coverSoil - coverInner);
			double num4 = 0.0 - baseThk + coverSoil + (double)(2 * dia);
			double num5 = ((!model.IsPrecast()) ? (innerHeight + roofThk - coverSoil - (double)(2 * dia)) : (innerHeight - coverSoil - (double)dia));
			bool[] array = new bool[2] { true, false };
			foreach (bool b in array)
			{
				double num6 = ((!b) ? (double_0 + wallThk - coverSoil - (double)dia / 2.0) : (0.0 - wallThk + coverSoil + (double)dia / 2.0));
				double num7 = ((!b) ? (double_0 + coverInner + (double)dia / 2.0) : (0.0 - coverInner - (double)dia / 2.0));
				double num8 = (b ? 1 : (-1));
				paperSceneWriter_0.J3OeImt5ZwO(num6, num4, num5, num8 * num3, num8 * num3);
				if (num >= 2)
				{
					paperSceneWriter_0.J3OeImt5ZwO(num7, num4 + (double)dia, num5 - (double)dia, num8 * num3, num8 * num3);
				}
				if (tankRebarItem2 != null)
				{
					paperSceneWriter_0.gISeINrWilK(num6 + num8 * (double)(dia + tankRebarItem2.Dia) / 2.0, 50.0, innerHeight - 50.0, tankRebarItem2.Spacing, tankRebarItem2.Dia);
					if (num >= 2)
					{
						paperSceneWriter_0.gISeINrWilK(num7 - num8 * (double)(dia + tankRebarItem2.Dia) / 2.0, 50.0, innerHeight - 50.0, tankRebarItem2.Spacing, tankRebarItem2.Dia);
					}
				}
			}
			double num9 = double_0 + wallThk - coverSoil - (double)dia / 2.0;
			list_0.Add(new Tag
			{
				X = num9,
				Y = innerHeight * 0.7,
				Mark = tankRebarItem.Mark,
				Label = tankRebarItem.Label + ((num < 2) ? "" : " (2 LỚP)")
			});
			if (tankRebarItem2 != null)
			{
				list_0.Add(new Tag
				{
					X = num9 - (double)(dia + tankRebarItem2.Dia) / 2.0,
					Y = innerHeight * 0.52,
					Mark = tankRebarItem2.Mark,
					Label = tankRebarItem2.Label
				});
			}
		}
		TankRebarItem tankRebarItem5 = tankDesignContext_0.Rebar("WALL_TIE");
		if (tankRebarItem5 != null && num >= 2)
		{
			double num10 = innerHeight * 0.34;
			paperSceneWriter_0.Line(double_0 + coverInner, num10, double_0 + wallThk - coverSoil, num10);
			list_0.Add(new Tag
			{
				X = double_0 + wallThk / 2.0,
				Y = num10,
				Mark = tankRebarItem5.Mark,
				Label = tankRebarItem5.Label + " (ĐAI C)"
			});
		}
		TankRebarItem tankRebarItem6 = tankDesignContext_0.Rebar("HAUNCH");
		if (tankRebarItem6 != null && model.HaunchSize > 0.0)
		{
			double haunchSize = model.HaunchSize;
			double num11 = Math.Min(180.0, haunchSize);
			double num12 = 0.0 - coverInner - (double)tankRebarItem6.Dia;
			double num13 = coverInner + (double)tankRebarItem6.Dia;
			paperSceneWriter_0.UaUeIUksIMB(new Point[4]
			{
				new Point(0.0 - num13, haunchSize + num11),
				new Point(0.0 - num13, haunchSize),
				new Point(haunchSize, num12),
				new Point(haunchSize + num11, num12)
			}, bool_0: false);
			paperSceneWriter_0.UaUeIUksIMB(new Point[4]
			{
				new Point(double_0 + num13, haunchSize + num11),
				new Point(double_0 + num13, haunchSize),
				new Point(double_0 - haunchSize, num12),
				new Point(double_0 - haunchSize - num11, num12)
			}, bool_0: false);
			list_0.Add(new Tag
			{
				X = double_0 - haunchSize * 0.45,
				Y = haunchSize * 0.45,
				Mark = tankRebarItem6.Mark,
				Label = tankRebarItem6.Label + " (THÉP NÁCH)"
			});
		}
	}

	private static void w1IeyHmj75l(PaperSceneWriter paperSceneWriter_0, TankDesignContext tankDesignContext_0, bool bool_0, double double_0, double double_1, double double_2, double double_3)
	{
		TankModel model = tankDesignContext_0.Model;
		double innerHeight = model.InnerHeight;
		double wallThk = model.WallThk;
		double baseThk = model.BaseThk;
		double roofThk = model.RoofThk;
		double leanThk = model.LeanThk;
		double leanExtension = model.LeanExtension;
		List<double> list = new List<double>
		{
			double_1,
			0.0 - wallThk,
			0.0
		};
		if (!bool_0)
		{
			list.Add(double_0);
		}
		else
		{
			for (int i = 0; i < tankDesignContext_0.Compartments.Count; i++)
			{
				list.Add(tankDesignContext_0.Compartments[i].X1);
				if (i < tankDesignContext_0.Dividers.Count)
				{
					list.Add(tankDesignContext_0.Dividers[i].X1);
				}
			}
		}
		list.Add(double_0 + wallThk);
		list.Add(double_2);
		for (int j = 0; j + 1 < list.Count; j++)
		{
			paperSceneWriter_0.DimH(list[j], double_3, list[j + 1], double_3, double_3 - paperSceneWriter_0.P(7.0));
		}
		paperSceneWriter_0.DimH(double_1, double_3, double_2, double_3, double_3 - paperSceneWriter_0.P(13.0));
		double num = double_1 - leanExtension;
		List<double> list2 = new List<double>
		{
			0.0 - baseThk - leanThk,
			0.0 - baseThk,
			0.0
		};
		if (model.BeamBottom() > 0.0)
		{
			list2.Add(model.BeamBottom());
		}
		if (model.BeamTop() > 0.0)
		{
			list2.Add(innerHeight - model.BeamTop());
		}
		list2.Add(innerHeight);
		list2.Add(innerHeight + roofThk);
		if (!(tankDesignContext_0.GroundZ - (innerHeight + roofThk) <= 1.0))
		{
			list2.Add(tankDesignContext_0.GroundZ);
		}
		for (int k = 0; k + 1 < list2.Count; k++)
		{
			paperSceneWriter_0.DimV(num, list2[k], num, list2[k + 1], num - paperSceneWriter_0.P(6.0));
		}
		paperSceneWriter_0.DimV(num, 0.0 - baseThk - leanThk, num, tankDesignContext_0.GroundZ, num - paperSceneWriter_0.P(12.0));
		double num2 = double_2 + leanExtension;
		paperSceneWriter_0.DimV(num2, 0.0, num2, tankDesignContext_0.Geometry.EffectiveWaterDepth, num2 + paperSceneWriter_0.P(6.0));
	}

	private static void tLheyUycBst(PaperSceneWriter paperSceneWriter_0, List<Tag> list_0, double double_0, double double_1)
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		double num = paperSceneWriter_0.P(6.0);
		double val = double_1;
		foreach (Tag item in from a in list_0
			orderby a.Y descending, a.X descending
			select a)
		{
			val = Math.Min(val, item.Y + num * 0.25);
			if (!string.IsNullOrEmpty(item.Mark))
			{
				paperSceneWriter_0.RebarTag(item.X, item.Y, double_0, val, item.Mark, item.Label);
			}
			else
			{
				double num2 = paperSceneWriter_0.P(3.0);
				paperSceneWriter_0.Circle(item.X, item.Y, paperSceneWriter_0.P(0.45), "HT_Link", "#C8CCD8");
				paperSceneWriter_0.BtueILcaoiO(new Point[3]
				{
					new Point(item.X, item.Y),
					new Point(double_0 - num2, val),
					new Point(double_0 + paperSceneWriter_0.P(2.0), val)
				});
				paperSceneWriter_0.Text(double_0 + paperSceneWriter_0.P(2.5), val - paperSceneWriter_0.P(PaperSceneWriter.SmallMm * 0.45), item.Label, PaperSceneWriter.SmallMm, "LEFT");
			}
			val -= num;
		}
	}

	internal static bool ryAuFdQc4xwrslAkyjS7()
	{
		return XvJLZLQcEgVOawC0ulfg == null;
	}
}
