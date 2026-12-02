using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.HtTank.Core;
using HtStructural.Addin.Features.Modeling.HtTank.Services;

namespace HtStructural.Addin.Features.Modeling.HtTank;

public static class TankPartBuilder
{
	public static List<TankPartBox> BWaefYgqlen(TankDesignContext tankDesignContext_0)
	{
		TankModel model = tankDesignContext_0.Model;
		List<TankPartBox> list = new List<TankPartBox>();
		double innerLength = model.InnerLength;
		double innerWidth = model.InnerWidth;
		double innerHeight = model.InnerHeight;
		double wallThk = model.WallThk;
		double baseThk = model.BaseThk;
		double roofThk = model.RoofThk;
		double baseProjection = model.BaseProjection;
		double leanExtension = model.LeanExtension;
		double leanThk = model.LeanThk;
		bool flag = model.IsBrick();
		double num = model.BeamBottom();
		double num2 = model.BeamTop();
		Add(list, "Be tong lot", TankPartKind.Lean, brick: false, 0.0 - (wallThk + baseProjection + leanExtension), 0.0 - (wallThk + baseProjection + leanExtension), 0.0 - baseThk - leanThk, innerLength + wallThk + baseProjection + leanExtension, innerWidth + wallThk + baseProjection + leanExtension, 0.0 - baseThk);
		Add(list, "Ban day", TankPartKind.Base, brick: false, 0.0 - (wallThk + baseProjection), 0.0 - (wallThk + baseProjection), 0.0 - baseThk, innerLength + wallThk + baseProjection, innerWidth + wallThk + baseProjection, 0.0);
		if (model.Kind == TankKind.UndergroundWater && model.SumpSize > 0.0 && model.SumpDepth > 0.0)
		{
			double num3 = innerLength - Math.Min(200.0, innerLength * 0.1);
			double num4 = Math.Max(0.0, num3 - model.SumpSize);
			double num5 = (innerWidth - model.SumpSize) / 2.0;
			double num6 = num5 + model.SumpSize;
			Add(list, "Day ron be", TankPartKind.Base, brick: false, num4 - baseThk, num5 - baseThk, 0.0 - model.SumpDepth - baseThk, num3 + baseThk, num6 + baseThk, 0.0 - baseThk);
		}
		List<double[]> list2 = new List<double[]>();
		if (!flag)
		{
			list2.Add(new double[3] { 0.0, innerHeight, 0.0 });
		}
		else
		{
			if (!(num <= 0.0))
			{
				list2.Add(new double[3] { 0.0, num, 1.0 });
			}
			list2.Add(new double[3]
			{
				num,
				innerHeight - num2,
				0.0
			});
			if (num2 > 0.0)
			{
				list2.Add(new double[3]
				{
					innerHeight - num2,
					innerHeight,
					1.0
				});
			}
		}
		foreach (double[] item in list2)
		{
			bool flag2;
			TankPartKind kind = ((!(flag2 = item[2] > 0.5)) ? TankPartKind.Wall : TankPartKind.Beam);
			bool brick = flag && !flag2;
			string text;
			if (flag2)
			{
				text = ((item[0] >= 1.0) ? " (giang dinh)" : " (giang chan)");
			}
			else
			{
				text = "";
			}
			Add(list, "Thanh nam" + text, kind, brick, 0.0 - wallThk, 0.0 - wallThk, item[0], innerLength + wallThk, 0.0, item[1]);
			Add(list, "Thanh bac" + text, kind, brick, 0.0 - wallThk, innerWidth, item[0], innerLength + wallThk, innerWidth + wallThk, item[1]);
			Add(list, "Thanh tay" + text, kind, brick, 0.0 - wallThk, 0.0, item[0], 0.0, innerWidth, item[1]);
			Add(list, "Thanh dong" + text, kind, brick, innerLength, 0.0, item[0], innerLength + wallThk, innerWidth, item[1]);
		}
		for (int i = 0; i < tankDesignContext_0.Dividers.Count; i++)
		{
			TankSpan tankSpan2 = tankDesignContext_0.Dividers[i];
			TankOpeningRect tankOpeningRect2 = tankDesignContext_0.Openings[i];
			string text2 = "Vach ngan " + (i + 1);
			Add(list, text2 + " (a)", TankPartKind.Divider, flag, tankSpan2.PNweIBFNgKw, 0.0, 0.0, tankSpan2.X1, tankOpeningRect2.Y0, innerHeight);
			Add(list, text2 + " (b)", TankPartKind.Divider, flag, tankSpan2.PNweIBFNgKw, tankOpeningRect2.Y1, 0.0, tankSpan2.X1, innerWidth, innerHeight);
			Add(list, text2 + " (duoi cua)", TankPartKind.Divider, flag, tankSpan2.PNweIBFNgKw, tankOpeningRect2.Y0, 0.0, tankSpan2.X1, tankOpeningRect2.Y1, tankOpeningRect2.Z0);
			Add(list, text2 + " (tren cua)", TankPartKind.Divider, flag, tankSpan2.PNweIBFNgKw, tankOpeningRect2.Y0, tankOpeningRect2.Z1, tankSpan2.X1, tankOpeningRect2.Y1, innerHeight);
		}
		double z = innerHeight;
		double num7 = innerHeight + roofThk;
		if (!model.IsPrecast())
		{
			double h = model.ManholeSize / 2.0;
			double manholeCurbThk = model.ManholeCurbThk;
			double manholeCurbHeight = model.ManholeCurbHeight;
			double num8 = innerWidth / 2.0 - h;
			double num9 = innerWidth / 2.0 + h;
			List<double[]> list3 = (from c in tankDesignContext_0.ManholeCenters
				select new double[2]
				{
					c - h,
					c + h
				} into g
				orderby g[0]
				select g).ToList();
			if (list3.Count != 0)
			{
				Add(list, "Nap (nam)", TankPartKind.Roof, brick: false, 0.0 - wallThk, 0.0 - wallThk, z, innerLength + wallThk, num8, num7);
				Add(list, "Nap (bac)", TankPartKind.Roof, brick: false, 0.0 - wallThk, num9, z, innerLength + wallThk, innerWidth + wallThk, num7);
				double x = 0.0 - wallThk;
				int num10 = 1;
				foreach (double[] item2 in list3)
				{
					Add(list, "Nap (giua " + num10 + ")", TankPartKind.Roof, brick: false, x, num8, z, item2[0], num9, num7);
					x = item2[1];
					Add(list, "Go lo tham " + num10 + " (nam)", TankPartKind.Roof, brick: false, item2[0] - manholeCurbThk, num8 - manholeCurbThk, num7, item2[1] + manholeCurbThk, num8, num7 + manholeCurbHeight);
					Add(list, "Go lo tham " + num10 + " (bac)", TankPartKind.Roof, brick: false, item2[0] - manholeCurbThk, num9, num7, item2[1] + manholeCurbThk, num9 + manholeCurbThk, num7 + manholeCurbHeight);
					Add(list, "Go lo tham " + num10 + " (tay)", TankPartKind.Roof, brick: false, item2[0] - manholeCurbThk, num8, num7, item2[0], num9, num7 + manholeCurbHeight);
					Add(list, "Go lo tham " + num10 + " (dong)", TankPartKind.Roof, brick: false, item2[1], num8, num7, item2[1] + manholeCurbThk, num9, num7 + manholeCurbHeight);
					num10++;
				}
				Add(list, "Nap (giua " + num10 + ")", TankPartKind.Roof, brick: false, x, num8, z, innerLength + wallThk, num9, num7);
				return list;
			}
			Add(list, "Nap", TankPartKind.Roof, brick: false, 0.0 - wallThk, 0.0 - wallThk, z, innerLength + wallThk, innerWidth + wallThk, num7);
			return list;
		}
		int num11 = 1;
		foreach (TankSpan slab in tankDesignContext_0.Slabs)
		{
			Add(list, "Tam dan TD1-" + num11++, TankPartKind.Slab, brick: false, slab.PNweIBFNgKw, tankDesignContext_0.SlabY0, z, slab.X1, tankDesignContext_0.SlabY1, num7);
		}
		return list;
	}

	private static void Add(List<TankPartBox> list, string name, TankPartKind kind, bool brick, double x0, double y0, double z0, double x1, double y1, double z1)
	{
		if (x1 - x0 >= 1.0 && !(y1 - y0 < 1.0) && z1 - z0 >= 1.0)
		{
			list.Add(new TankPartBox
			{
				Name = name,
				Kind = kind,
				IsBrick = brick,
				X0 = x0,
				Y0 = y0,
				Z0 = z0,
				X1 = x1,
				Y1 = y1,
				Z1 = z1
			});
		}
	}
}
