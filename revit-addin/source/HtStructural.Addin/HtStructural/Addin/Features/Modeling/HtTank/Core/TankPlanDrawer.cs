using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Modeling.HtTank.Core;

public static class TankPlanDrawer
{
	internal static object ssEhp7QcguQnkKSOqEa2;

	public static DrawingScene UoNeIErKw2u(TankDesignContext tankDesignContext_0, double double_0)
	{
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0739: Unknown result type (might be due to invalid IL or missing references)
		//IL_073e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0769: Unknown result type (might be due to invalid IL or missing references)
		//IL_076e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0799: Unknown result type (might be due to invalid IL or missing references)
		//IL_079e: Unknown result type (might be due to invalid IL or missing references)
		PaperSceneWriter paperSceneWriter = new PaperSceneWriter(double_0);
		TankModel model = tankDesignContext_0.Model;
		double innerLength = model.InnerLength;
		double innerWidth = model.InnerWidth;
		double wallThk = model.WallThk;
		double baseProjection = model.BaseProjection;
		double num = wallThk + baseProjection;
		bool flag = model.IsBrick();
		paperSceneWriter.Rect(0.0 - num, 0.0 - num, innerLength + num, innerWidth + num, "HT_net khuat", "DASHED");
		aA8eI4vxRDy(paperSceneWriter, flag, 0.0 - wallThk, 0.0 - wallThk, innerLength + wallThk, 0.0);
		aA8eI4vxRDy(paperSceneWriter, flag, 0.0 - wallThk, innerWidth, innerLength + wallThk, innerWidth + wallThk);
		aA8eI4vxRDy(paperSceneWriter, flag, 0.0 - wallThk, 0.0, 0.0, innerWidth);
		aA8eI4vxRDy(paperSceneWriter, flag, innerLength, 0.0, innerLength + wallThk, innerWidth);
		if (!flag && model.HaunchSize > 0.0)
		{
			paperSceneWriter.Rect(model.HaunchSize, model.HaunchSize, innerLength - model.HaunchSize, innerWidth - model.HaunchSize, "HT_net manh", "DASHED");
		}
		for (int i = 0; i < tankDesignContext_0.Dividers.Count; i++)
		{
			TankSpan tankSpan2 = tankDesignContext_0.Dividers[i];
			TankOpeningRect tankOpeningRect2 = tankDesignContext_0.Openings[i];
			aA8eI4vxRDy(paperSceneWriter, flag, tankSpan2.PNweIBFNgKw, 0.0, tankSpan2.X1, tankOpeningRect2.Y0);
			aA8eI4vxRDy(paperSceneWriter, flag, tankSpan2.PNweIBFNgKw, tankOpeningRect2.Y1, tankSpan2.X1, innerWidth);
			paperSceneWriter.Line(tankSpan2.PNweIBFNgKw, tankOpeningRect2.Y0, tankSpan2.PNweIBFNgKw, tankOpeningRect2.Y1, "HT_net khuat", "DASHED");
			paperSceneWriter.Line(tankSpan2.X1, tankOpeningRect2.Y0, tankSpan2.X1, tankOpeningRect2.Y1, "HT_net khuat", "DASHED");
			double x = tankSpan2.PNweIBFNgKw - paperSceneWriter.P(4.0);
			double num2 = tankSpan2.X1 + paperSceneWriter.P(4.0);
			double vbieIQAAuc = tankOpeningRect2.vbieIQAAuc9;
			paperSceneWriter.Line(x, vbieIQAAuc, num2, vbieIQAAuc, "HT_Link");
			paperSceneWriter.UaUeIUksIMB(new Point[3]
			{
				new Point(num2, vbieIQAAuc),
				new Point(num2 - paperSceneWriter.P(1.2), vbieIQAAuc + paperSceneWriter.P(0.5)),
				new Point(num2 - paperSceneWriter.P(1.2), vbieIQAAuc - paperSceneWriter.P(0.5))
			}, bool_0: true, "HT_Link", "SOLID", "#C8CCD8");
		}
		if (model.Kind == TankKind.UndergroundWater && model.SumpSize > 0.0)
		{
			double num3 = Math.Max(model.HaunchSize + 50.0, Math.Min(innerLength - model.SumpSize - Math.Max(50.0, model.HaunchSize), tankDesignContext_0.SumpX0));
			double num4 = innerWidth / 2.0 - model.SumpSize / 2.0;
			double maxY = innerWidth / 2.0 + model.SumpSize / 2.0;
			paperSceneWriter.Rect(num3, num4, num3 + model.SumpSize, maxY, "HT_net khuat", "DASHED");
			paperSceneWriter.Text(num3 + model.SumpSize / 2.0, num4 - paperSceneWriter.P(3.0), "RỐN BỂ " + PaperSceneWriter.EMmeICo69Vg(model.SumpSize) + "x" + PaperSceneWriter.EMmeICo69Vg(model.SumpSize), PaperSceneWriter.SmallMm);
			if (!(model.FloorSlopePercent <= 0.0) && num3 > 350.0)
			{
				double num5 = Math.Max(150.0, num3 - 380.0);
				double num6 = num3 - 60.0;
				double num7 = innerWidth * 0.22;
				paperSceneWriter.Line(num5, num7, num6, num7, "HT_net manh");
				paperSceneWriter.UaUeIUksIMB(new Point[3]
				{
					new Point(num6, num7),
					new Point(num6 - paperSceneWriter.P(1.1), num7 + paperSceneWriter.P(0.45)),
					new Point(num6 - paperSceneWriter.P(1.1), num7 - paperSceneWriter.P(0.45))
				}, bool_0: true, "HT_net manh", "SOLID", "#C8CCD8");
				paperSceneWriter.Text((num5 + num6) / 2.0, num7 + paperSceneWriter.P(1.2), "i = " + model.FloorSlopePercent.ToString("0.#", CultureInfo.InvariantCulture) + "%", PaperSceneWriter.SmallMm * 0.85);
			}
		}
		foreach (double manholeCenter in tankDesignContext_0.ManholeCenters)
		{
			double num8 = model.ManholeSize / 2.0;
			paperSceneWriter.Rect(manholeCenter - num8, innerWidth / 2.0 - num8, manholeCenter + num8, innerWidth / 2.0 + num8, "HT_net khuat", "DASHED");
			paperSceneWriter.Line(manholeCenter - num8, innerWidth / 2.0 - num8, manholeCenter + num8, innerWidth / 2.0 + num8, "HT_net manh", "DASHED");
			paperSceneWriter.Line(manholeCenter - num8, innerWidth / 2.0 + num8, manholeCenter + num8, innerWidth / 2.0 - num8, "HT_net manh", "DASHED");
			paperSceneWriter.Text(manholeCenter, innerWidth / 2.0 + num8 + paperSceneWriter.P(1.5), "LỖ THĂM " + PaperSceneWriter.EMmeICo69Vg(model.ManholeSize) + "x" + PaperSceneWriter.EMmeICo69Vg(model.ManholeSize), PaperSceneWriter.SmallMm);
		}
		amjeIosKqAQ(paperSceneWriter, tankDesignContext_0);
		for (int j = 0; j < tankDesignContext_0.Compartments.Count; j++)
		{
			TankSpan tankSpan3 = tankDesignContext_0.Compartments[j];
			double num9 = innerWidth * 0.5 - paperSceneWriter.P(1.0);
			if (tankDesignContext_0.ManholeCenters.Count > 0)
			{
				num9 = innerWidth * 0.5 - model.ManholeSize / 2.0 - paperSceneWriter.P(5.0);
			}
			paperSceneWriter.Text(tankSpan3.Center, num9, tankDesignContext_0.HGBeI2ivPkx(j), PaperSceneWriter.TextMm);
			paperSceneWriter.Text(tankSpan3.Center, num9 - paperSceneWriter.P(4.0), string.Format(CultureInfo.InvariantCulture, "V = {0:0.00} m³", tankDesignContext_0.Geometry.CompartmentVolumes[j]), PaperSceneWriter.SmallMm);
		}
		double num10 = num + paperSceneWriter.P(10.0);
		paperSceneWriter.SectionCut(0.0 - num10, innerWidth / 2.0, innerLength + num10, innerWidth / 2.0, "1", 0.0, 1.0);
		double center = tankDesignContext_0.Compartments[0].Center;
		paperSceneWriter.SectionCut(center, 0.0 - num10, center, innerWidth + num10, "2", -1.0, 0.0);
		VL7eIk9nwo2(paperSceneWriter, tankDesignContext_0, num);
		paperSceneWriter.Title(innerLength / 2.0, 0.0 - num - paperSceneWriter.P(30.0), (model.Kind != TankKind.Septic) ? "MẶT BẰNG BỂ NƯỚC NGẦM" : "MẶT BẰNG BỂ TỰ HOẠI");
		return paperSceneWriter.Scene;
	}

	private static void aA8eI4vxRDy(PaperSceneWriter paperSceneWriter_0, bool bool_0, double double_0, double double_1, double double_2, double double_3)
	{
		if (double_2 - double_0 >= 1.0 && !(double_3 - double_1 < 1.0))
		{
			paperSceneWriter_0.Rect(double_0, double_1, double_2, double_3);
			if (bool_0)
			{
				paperSceneWriter_0.mt4eIiFM3lu(double_0, double_1, double_2, double_3);
			}
		}
	}

	private static void amjeIosKqAQ(PaperSceneWriter paperSceneWriter_0, TankDesignContext tankDesignContext_0)
	{
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		TankModel model = tankDesignContext_0.Model;
		double innerLength = model.InnerLength;
		double innerWidth = model.InnerWidth;
		double wallThk = model.WallThk;
		bool flag = model.Kind == TankKind.Septic;
		int num = 0;
		int num2 = 0;
		foreach (TankPipeFitting pipe in tankDesignContext_0.Geometry.Pipes)
		{
			double num3 = pipe.Diameter / 2.0;
			if (!(pipe.Side == "V"))
			{
				if (!(pipe.Side == "S"))
				{
					bool flag2;
					int num4 = ((flag2 = pipe.Side == "L") ? num++ : num2++);
					double num5 = ((!flag) ? (innerWidth * (0.3 + 0.4 * (double)num4)) : (innerWidth * 0.5));
					if (flag && !flag2)
					{
						num5 = innerWidth * 0.5;
					}
					double num6 = (flag2 ? (0.0 - wallThk - 400.0) : (innerLength + wallThk + 400.0));
					double num7 = ((!flag2) ? (innerLength - 80.0 - 2.0 * num3) : (80.0 + 2.0 * num3));
					paperSceneWriter_0.Line(num6, num5 - num3, num7, num5 - num3);
					paperSceneWriter_0.Line(num6, num5 + num3, num7, num5 + num3);
					paperSceneWriter_0.Line(num6, num5 - num3, num6, num5 + num3);
					if (flag)
					{
						double cx = (flag2 ? (80.0 + num3) : (innerLength - 80.0 - num3));
						paperSceneWriter_0.Circle(cx, num5, num3);
						paperSceneWriter_0.Line(num7, num5 - num3, num7, num5 + num3);
					}
					string text = pipe.Name.ToUpperInvariant() + " PVC D" + pipe.Diameter.ToString("0");
					paperSceneWriter_0.Text((!flag2) ? (num6 + paperSceneWriter_0.P(1.0)) : (num6 - paperSceneWriter_0.P(1.0)), num5 + num3 + paperSceneWriter_0.P(1.5) + (double)num4 * paperSceneWriter_0.P(4.0), text, PaperSceneWriter.SmallMm, flag2 ? "RIGHT" : "LEFT");
				}
				else
				{
					double num8 = Math.Max(model.HaunchSize + 50.0, Math.Min(innerLength - model.SumpSize - Math.Max(50.0, model.HaunchSize), tankDesignContext_0.SumpX0));
					double num9 = ((!(model.SumpSize <= 0.0)) ? (num8 + model.SumpSize * 0.5) : (innerLength - 250.0));
					double num10 = innerWidth * 0.5;
					paperSceneWriter_0.Circle(num9, num10, num3 * 1.6, "HT_net manh");
					paperSceneWriter_0.Circle(num9, num10, num3);
					paperSceneWriter_0.BtueILcaoiO(new Point[3]
					{
						new Point(num9 + num3, num10 + num3),
						new Point(num9 + paperSceneWriter_0.P(6.0), innerWidth + wallThk + paperSceneWriter_0.P(4.0)),
						new Point(num9 + paperSceneWriter_0.P(8.5), innerWidth + wallThk + paperSceneWriter_0.P(4.0))
					});
					paperSceneWriter_0.Text(num9 + paperSceneWriter_0.P(9.0), innerWidth + wallThk + paperSceneWriter_0.P(4.0) - paperSceneWriter_0.P(PaperSceneWriter.SmallMm * 0.4), pipe.Name.ToUpperInvariant() + " PVC D" + pipe.Diameter.ToString("0"), PaperSceneWriter.SmallMm, "LEFT");
				}
			}
			else
			{
				double num11 = tankDesignContext_0.Compartments[0].PNweIBFNgKw + 140.0 + num3;
				double num12 = innerWidth - 140.0 - num3;
				paperSceneWriter_0.Circle(num11, num12, num3);
				paperSceneWriter_0.Circle(num11, num12, num3 * 0.6, "HT_net manh");
				paperSceneWriter_0.BtueILcaoiO(new Point[3]
				{
					new Point(num11 + num3 * 0.7, num12 + num3 * 0.7),
					new Point(num11 + paperSceneWriter_0.P(6.0), innerWidth + wallThk + paperSceneWriter_0.P(4.0)),
					new Point(num11 + paperSceneWriter_0.P(8.5), innerWidth + wallThk + paperSceneWriter_0.P(4.0))
				});
				paperSceneWriter_0.Text(num11 + paperSceneWriter_0.P(9.0), innerWidth + wallThk + paperSceneWriter_0.P(4.0) - paperSceneWriter_0.P(PaperSceneWriter.SmallMm * 0.4), "ỐNG THÔNG HƠI PVC D" + pipe.Diameter.ToString("0"), PaperSceneWriter.SmallMm, "LEFT");
			}
		}
	}

	private static void VL7eIk9nwo2(PaperSceneWriter paperSceneWriter_0, TankDesignContext tankDesignContext_0, double double_0)
	{
		TankModel model = tankDesignContext_0.Model;
		double innerLength = model.InnerLength;
		double innerWidth = model.InnerWidth;
		double wallThk = model.WallThk;
		double num = 0.0 - double_0;
		double posY = 0.0 - double_0 - paperSceneWriter_0.P(7.0);
		double posY2 = 0.0 - double_0 - paperSceneWriter_0.P(13.0);
		double posY3 = 0.0 - double_0 - paperSceneWriter_0.P(19.0);
		List<double> list = new List<double>
		{
			0.0 - wallThk,
			0.0
		};
		for (int i = 0; i < tankDesignContext_0.Compartments.Count; i++)
		{
			list.Add(tankDesignContext_0.Compartments[i].X1);
			if (i < tankDesignContext_0.Dividers.Count)
			{
				list.Add(tankDesignContext_0.Dividers[i].X1);
			}
		}
		list.Add(innerLength + wallThk);
		for (int j = 0; j + 1 < list.Count; j++)
		{
			paperSceneWriter_0.DimH(list[j], num, list[j + 1], num, posY);
		}
		paperSceneWriter_0.DimH(0.0 - wallThk, num, innerLength + wallThk, num, posY2);
		paperSceneWriter_0.DimH(0.0 - double_0, num, innerLength + double_0, num, posY3);
		double num2 = 0.0 - double_0;
		double posX = 0.0 - double_0 - paperSceneWriter_0.P(7.0);
		double posX2 = 0.0 - double_0 - paperSceneWriter_0.P(13.0);
		double posX3 = 0.0 - double_0 - paperSceneWriter_0.P(19.0);
		paperSceneWriter_0.DimV(num2, 0.0 - wallThk, num2, 0.0, posX);
		paperSceneWriter_0.DimV(num2, 0.0, num2, innerWidth, posX);
		paperSceneWriter_0.DimV(num2, innerWidth, num2, innerWidth + wallThk, posX);
		paperSceneWriter_0.DimV(num2, 0.0 - wallThk, num2, innerWidth + wallThk, posX2);
		paperSceneWriter_0.DimV(num2, 0.0 - double_0, num2, innerWidth + double_0, posX3);
		double num3 = innerLength + double_0;
		for (int k = 0; k < tankDesignContext_0.Openings.Count; k++)
		{
			TankOpeningRect tankOpeningRect2 = tankDesignContext_0.Openings[k];
			double posX4 = num3 + paperSceneWriter_0.P(7.0 + 6.0 * (double)k);
			paperSceneWriter_0.DimV(num3, 0.0, num3, tankOpeningRect2.Y0, posX4);
			paperSceneWriter_0.DimV(num3, tankOpeningRect2.Y0, num3, tankOpeningRect2.Y1, posX4);
			paperSceneWriter_0.DimV(num3, tankOpeningRect2.Y1, num3, innerWidth, posX4);
		}
	}

	internal static bool ylIYjXQcaJSd1T5RrfRG()
	{
		return ssEhp7QcguQnkKSOqEa2 == null;
	}
}
