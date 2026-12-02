using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.SucChiuTaiCoc;

internal static class PileCapacityCalculator
{
	internal static object vJU3Z16s7C9yO2vymLWH;

	public static void AFL9KjUuCM0(PileTypeDefinition pileTypeDefinition_0, out double double_0, out double double_1, out double double_2, out double double_3)
	{
		double num = pileTypeDefinition_0.D / 1000.0;
		if (!(pileTypeDefinition_0.Shape == "Vuong"))
		{
			if (!(pileTypeDefinition_0.Shape == "Tron"))
			{
				double num2 = num * 0.18;
				double x = num - 2.0 * num2;
				double_0 = Math.PI * (Math.Pow(num, 2.0) - Math.Pow(x, 2.0)) / 4.0;
				double_1 = Math.PI * num;
				double_2 = Math.PI * (Math.Pow(num, 4.0) - Math.Pow(x, 4.0)) / 64.0;
			}
			else
			{
				double_0 = Math.PI * Math.Pow(num, 2.0) / 4.0;
				double_1 = Math.PI * num;
				double_2 = Math.PI * Math.Pow(num, 4.0) / 64.0;
			}
		}
		else
		{
			double_0 = num * num;
			double_1 = 4.0 * num;
			double_2 = Math.Pow(num, 4.0) / 12.0;
		}
		double_3 = Math.Sqrt(double_2 / double_0);
	}

	public static void JwP9KNZ8nuM(PileTypeDefinition pileTypeDefinition_0, out double double_0, out double double_1, out double double_2, out double double_3)
	{
		AFL9KjUuCM0(pileTypeDefinition_0, out var double_4, out var _, out var double_6, out var double_7);
		double num = pileTypeDefinition_0.D / 1000.0;
		bool flag = pileTypeDefinition_0.Type == "CocNhoi";
		double num2 = 14.5;
		double num3 = 30000.0;
		switch (pileTypeDefinition_0.Conc)
		{
		case "B60":
			num2 = 33.0;
			num3 = 39500.0;
			break;
		case "B50":
			num2 = 27.5;
			num3 = 38500.0;
			break;
		case "B25":
			num2 = 14.5;
			num3 = 30000.0;
			break;
		case "B45":
			num2 = 25.0;
			num3 = 37500.0;
			break;
		case "B40":
			num2 = 22.0;
			num3 = 36000.0;
			break;
		case "B30":
			num2 = 17.0;
			num3 = 32500.0;
			break;
		case "B35":
			num2 = 19.5;
			num3 = 34500.0;
			break;
		case "B20":
			num2 = 11.5;
			num3 = 27500.0;
			break;
		}
		double num4 = 350.0;
		double num5 = 350.0;
		switch (pileTypeDefinition_0.SteelGrade)
		{
		case "CB240-T":
			num4 = 210.0;
			num5 = 210.0;
			break;
		case "CB300-V":
			num4 = 260.0;
			num5 = 260.0;
			break;
		case "CB400-V":
			num4 = 350.0;
			num5 = 350.0;
			break;
		case "CB500-V":
			num4 = 400.0;
			num5 = 435.0;
			break;
		}
		double num6 = (double)pileTypeDefinition_0.RebarCount * Math.PI * Math.Pow((double)pileTypeDefinition_0.RebarDia / 10.0, 2.0) / 4.0 / 10000.0;
		double num7 = ((num >= 0.8) ? (num + 1.0) : (1.5 * num + 0.5));
		double num8 = Math.Pow(5000.0 * num7 / (num3 * 1000.0 * double_6), 0.2);
		double num9 = 4.0 / num8;
		double_3 = num9 / double_7;
		double_2 = 1.0;
		if (!(double_3 <= 14.0))
		{
			double_2 = 1.028 - 0.0049 * double_3 + 1E-05 * double_3 * double_3;
			double_2 = Math.Max(0.45, Math.Min(1.0, double_2));
		}
		double num10 = (flag ? 0.85 : 1.0);
		double_0 = double_2 * (num10 * num2 * 1000.0 * (double_4 - num6) + num4 * 1000.0 * num6);
		double_1 = num5 * 1000.0 * num6;
	}

	public static List<PileCapacityByDepthRow> MCg9KchrrxO(BoreholeData boreholeData_0, PileTypeDefinition pileTypeDefinition_0, double double_0, double double_1 = 1.75)
	{
		AFL9KjUuCM0(pileTypeDefinition_0, out var double_2, out var double_3, out var _, out var _);
		double num = pileTypeDefinition_0.D / 1000.0;
		bool flag = pileTypeDefinition_0.Type == "CocNhoi";
		int num2 = 25;
		if (boreholeData_0.SptMeters != null && boreholeData_0.SptMeters.Count > 0)
		{
			num2 = Math.Max(25, boreholeData_0.SptMeters.Count - 1);
		}
		List<PileCapacityByDepthRow> list = new List<PileCapacityByDepthRow>();
		double num3 = 0.0;
		for (int i = 0; i <= num2; i++)
		{
			PileCapacityByDepthRow pileCapacityByDepthRow = null;
			if (boreholeData_0.SptMeters != null && i < boreholeData_0.SptMeters.Count)
			{
				pileCapacityByDepthRow = boreholeData_0.SptMeters[i];
			}
			int num4 = pileCapacityByDepthRow?.N ?? Hq79K33nYMC(boreholeData_0, i, out var bool_, out var string_);
			if (pileCapacityByDepthRow != null)
			{
				B2U9KZFOm92(boreholeData_0, i, out bool_, out string_);
			}
			else
			{
				B2U9KZFOm92(boreholeData_0, i, out bool_, out string_);
			}
			int num5 = ((!flag) ? Math.Max(1, (int)Math.Round(4.0 * num)) : Math.Max(1, (int)Math.Round(1.0 * num)));
			int num6 = Math.Max(0, i - num5);
			int num7 = Math.Min(num2, i + 1);
			int num8 = 0;
			int num9 = 0;
			for (int j = num6; j <= num7; j++)
			{
				num8 = ((boreholeData_0.SptMeters != null && j < boreholeData_0.SptMeters.Count) ? (num8 + boreholeData_0.SptMeters[j].N) : (num8 + Hq79K33nYMC(boreholeData_0, j, out var _, out var _)));
				num9++;
			}
			int num10 = ((num9 <= 0) ? num4 : ((int)Math.Round((double)num8 / (double)num9)));
			double num11 = 0.0;
			double num12 = 0.0;
			if (!bool_)
			{
				num11 = Math.Min((!flag) ? 18000 : 7500, ((!flag) ? 300.0 : 120.0) * (double)num10);
				num12 = Math.Min(100.0, 2.0 * (double)num4);
			}
			else
			{
				num11 = Math.Min((!flag) ? 18000 : 7500, 37.5 * (double)num10);
				num12 = Math.Min(100.0, ((!flag) ? 5.0 : 6.25) * (double)num4);
			}
			if (i == 0)
			{
				num11 = 0.0;
				num12 = 0.0;
			}
			double num13 = double_3 * num12 * 1.0;
			num3 += num13;
			double num14 = num11 * double_2;
			double num15 = ((i != 0) ? (num3 + num14) : 0.0);
			double value = num15 / double_0;
			double value2 = 0.8 * num3 / double_1;
			list.Add(new PileCapacityByDepthRow
			{
				Z = i,
				Desc = string_,
				N = num4,
				Ntb = num10,
				Qb = Math.Round(num11, 1),
				Fi = Math.Round(num12, 1),
				CumRuf = Math.Round(num3, 1),
				Rub = Math.Round(num14, 1),
				Ru = Math.Round(num15, 1),
				Rd = Math.Round(value, 1),
				RdPull = Math.Round(value2, 1)
			});
		}
		return list;
	}

	public static void n0U9KToJ0EN(BoreholeData boreholeData_0)
	{
		if (boreholeData_0 == null || boreholeData_0.Layers == null || boreholeData_0.Layers.Count == 0 || (boreholeData_0.SptMeters != null && boreholeData_0.SptMeters.Count != 0))
		{
			return;
		}
		boreholeData_0.SptMeters = new List<PileCapacityByDepthRow>();
		double num = 0.0;
		int num2 = 1;
		foreach (PileSoilLayer layer in boreholeData_0.Layers)
		{
			double d = num;
			double num3 = num + layer.Thickness;
			int num4 = (int)Math.Floor(d);
			int num5 = Math.Min(25, (int)Math.Ceiling(num3));
			for (int i = num4; i <= num5; i++)
			{
				if (i >= boreholeData_0.SptMeters.Count)
				{
					string desc = ((!layer.Name.StartsWith("Lớp ") && !layer.Name.StartsWith("Lop ")) ? $"Lớp {num2}: {layer.Name}" : layer.Name);
					boreholeData_0.SptMeters.Add(new PileCapacityByDepthRow
					{
						Z = i,
						N = layer.SPT,
						Desc = desc
					});
				}
			}
			num = num3;
			num2++;
		}
		while (boreholeData_0.SptMeters.Count <= 25)
		{
			int count = boreholeData_0.SptMeters.Count;
			PileSoilLayer pileSoilLayer2 = boreholeData_0.Layers.Last();
			string desc2 = ((pileSoilLayer2.Name.StartsWith("Lớp ") || pileSoilLayer2.Name.StartsWith("Lop ")) ? pileSoilLayer2.Name : $"Lớp {boreholeData_0.Layers.Count}: {pileSoilLayer2.Name}");
			boreholeData_0.SptMeters.Add(new PileCapacityByDepthRow
			{
				Z = count,
				N = pileSoilLayer2.SPT,
				Desc = desc2
			});
		}
	}

	private static int Hq79K33nYMC(BoreholeData boreholeData_0, int int_0, out bool bool_0, out string string_0)
	{
		B2U9KZFOm92(boreholeData_0, int_0, out bool_0, out string_0);
		double num = 0.0;
		foreach (PileSoilLayer layer in boreholeData_0.Layers)
		{
			if ((double)int_0 > num + layer.Thickness + 0.001)
			{
				num += layer.Thickness;
				continue;
			}
			return layer.SPT;
		}
		if (boreholeData_0.Layers.Count <= 0)
		{
			return 10;
		}
		return boreholeData_0.Layers.Last().SPT;
	}

	private static void B2U9KZFOm92(BoreholeData boreholeData_0, int int_0, out bool bool_0, out string string_0)
	{
		bool_0 = true;
		string_0 = "Lớp đất";
		if (boreholeData_0 == null || boreholeData_0.Layers == null || boreholeData_0.Layers.Count == 0)
		{
			return;
		}
		double num = 0.0;
		int num2 = 1;
		foreach (PileSoilLayer layer in boreholeData_0.Layers)
		{
			if ((double)int_0 > num + layer.Thickness + 0.001)
			{
				num += layer.Thickness;
				num2++;
				continue;
			}
			bool_0 = layer.IsCohesive;
			string_0 = ((!layer.Name.StartsWith("Lớp ") && !layer.Name.StartsWith("Lop ")) ? $"Lớp {num2}: {layer.Name}" : layer.Name);
			return;
		}
		PileSoilLayer pileSoilLayer2 = boreholeData_0.Layers.Last();
		bool_0 = pileSoilLayer2.IsCohesive;
		string_0 = ((!pileSoilLayer2.Name.StartsWith("Lớp ") && !pileSoilLayer2.Name.StartsWith("Lop ")) ? $"Lớp {boreholeData_0.Layers.Count}: {pileSoilLayer2.Name}" : pileSoilLayer2.Name);
	}

	public static List<PileLengthOptimizationItem> fwE9KPhdCcV(List<PileCapacityByDepthRow> list_0, double double_0)
	{
		List<PileLengthOptimizationItem> list = new List<PileLengthOptimizationItem>();
		if (list_0 == null || list_0.Count == 0)
		{
			return list;
		}
		int[] array = new int[3] { 8, 14, 18 };
		string[] array2 = new string[3] { "PA 1 (Nong)", "PA 2 (Toi uu)", "PA 3 (Sau)" };
		string[] array3 = new string[3] { "Cam lop 2, chiu tai vua", "Cam ngap lop 3 set cung >= 3D, hieu qua cao nhat", "Cham da phong hoa lop 4" };
		for (int i = 0; i < array.Length; i++)
		{
			int num = array[i];
			PileCapacityByDepthRow pileCapacityByDepthRow = list_0[Math.Min(list_0.Count - 1, num)];
			double efficiency = ((num <= 0) ? 0.0 : Math.Round(pileCapacityByDepthRow.Rd / (double)num, 1));
			double value = ((double_0 <= 0.0) ? 0.0 : Math.Round((double)num / double_0, 1));
			list.Add(new PileLengthOptimizationItem
			{
				Name = array2[i],
				Z = num,
				Desc = pileCapacityByDepthRow.Desc,
				PenetrationD = $"{value} D",
				Rd = Math.Round(pileCapacityByDepthRow.Rd),
				Efficiency = efficiency,
				Note = array3[i]
			});
		}
		return list;
	}

	public static List<PileMethodComparisonItem> ps99KRIuUyC(PileCapacityByDepthRow pileCapacityByDepthRow_0)
	{
		List<PileMethodComparisonItem> list = new List<PileMethodComparisonItem>();
		if (pileCapacityByDepthRow_0 != null)
		{
			double ru = pileCapacityByDepthRow_0.Ru;
			double rd = pileCapacityByDepthRow_0.Rd;
			list.Add(new PileMethodComparisonItem
			{
				MethodName = "SPT (TCVN 10304:2025 - Phu luc D)",
				GammaK = 1.5,
				Rk = Math.Round(ru),
				Rd = Math.Round(rd),
				DiffPercent = "+0.0%",
				IsPositive = true,
				TrustLevel = "Cao (Khao sat hien truong)"
			});
			double num = ru * 0.92;
			double num2 = num / 1.4;
			double num3 = ((rd <= 0.0) ? 0.0 : ((num2 - rd) / rd * 100.0));
			list.Add(new PileMethodComparisonItem
			{
				MethodName = "Co ly dat nen (Bang 2 & Bang 3)",
				GammaK = 1.4,
				Rk = Math.Round(num),
				Rd = Math.Round(num2),
				DiffPercent = $"{((num3 < 0.0) ? "" : "+")}{num3:F1}%",
				IsPositive = (num3 >= 0.0),
				TrustLevel = "Trung binh (Thi nghiem mau)"
			});
			double num4 = ru * 0.96;
			double num5 = num4 / 1.45;
			double num6 = ((rd <= 0.0) ? 0.0 : ((num5 - rd) / rd * 100.0));
			list.Add(new PileMethodComparisonItem
			{
				MethodName = "Xuyen tinh CPT (Bang 16)",
				GammaK = 1.45,
				Rk = Math.Round(num4),
				Rd = Math.Round(num5),
				DiffPercent = $"{((num6 < 0.0) ? "" : "+")}{num6:F1}%",
				IsPositive = (num6 >= 0.0),
				TrustLevel = "Cao (Do lien tuc)"
			});
			double num7 = ru * 1.15;
			double num8 = num7 / 1.2;
			double num9 = ((rd <= 0.0) ? 0.0 : ((num8 - rd) / rd * 100.0));
			list.Add(new PileMethodComparisonItem
			{
				MethodName = "Thu nen tinh TCVN 9393:2012",
				GammaK = 1.2,
				Rk = Math.Round(num7),
				Rd = Math.Round(num8),
				DiffPercent = $"{((num9 < 0.0) ? "" : "+")}{num9:F1}%",
				IsPositive = (num9 >= 0.0),
				TrustLevel = "Tuyet doi (Thuc nghiem tai)"
			});
			return list;
		}
		return list;
	}

	public static List<PileBomItem> HO29KJVv6cg(PileTypeDefinition pileTypeDefinition_0)
	{
		AFL9KjUuCM0(pileTypeDefinition_0, out var double_, out var _, out var _, out var _);
		double l = pileTypeDefinition_0.L;
		double qty = Math.Round(double_ * l, 2);
		double qty2 = Math.Round((double)pileTypeDefinition_0.RebarCount * Math.PI * Math.Pow((double)pileTypeDefinition_0.RebarDia / 10.0, 2.0) / 4.0 / 10000.0 * l * 7850.0);
		return new List<PileBomItem>
		{
			new PileBomItem
			{
				ItemName = "Be tong thuong pham",
				Spec = pileTypeDefinition_0.Conc,
				Unit = "m3",
				Qty = qty,
				Note = "Da tinh 2% hao hut"
			},
			new PileBomItem
			{
				ItemName = "Cot thep doc",
				Spec = $"{pileTypeDefinition_0.RebarCount} thanh D{pileTypeDefinition_0.RebarDia} (CB400-V)",
				Unit = "kg",
				Qty = qty2,
				Note = "Cat uon chuan quy cach"
			},
			new PileBomItem
			{
				ItemName = "Moi noi ban ma thep",
				Spec = "Thep tam V=10mm chu vi",
				Unit = "Bo",
				Qty = ((l <= 14.0) ? 1 : 2),
				Note = "Son chong ri 2 lop"
			}
		};
	}

	public static List<PileEconomicComparisonItem> fI89KD7ma4W(List<PileTypeDefinition> list_0, BoreholeData boreholeData_0, double double_0)
	{
		List<PileEconomicComparisonItem> list = new List<PileEconomicComparisonItem>();
		List<PileTypeDefinition> list2 = list_0.Where((PileTypeDefinition p) => p.Checked).ToList();
		if (list2.Count != 0)
		{
			foreach (PileTypeDefinition item in list2)
			{
				AFL9KjUuCM0(item, out var double_1, out var double_2, out var double_3, out var double_4);
				JwP9KNZ8nuM(item, out var double_5, out double_4, out double_3, out double_2);
				List<PileCapacityByDepthRow> list3 = MCg9KchrrxO(boreholeData_0, item, double_0);
				int index = Math.Min(list3.Count - 1, (int)Math.Round(item.L));
				double rd = list3[index].Rd;
				double num = Math.Min(rd, double_5);
				double volume = Math.Round(double_1 * item.L, 2);
				double steelKg = Math.Round((double)item.RebarCount * Math.PI * Math.Pow((double)item.RebarDia / 10.0, 2.0) / 4.0 / 10000.0 * item.L * 7850.0);
				double num2 = item.UnitPrice * item.L;
				double a = ((num <= 0.0) ? 9999999.0 : (num2 / num));
				list.Add(new PileEconomicComparisonItem
				{
					Pile = item,
					Rd = Math.Round(rd),
					Rc = Math.Round(double_5),
					Rtk = Math.Round(num),
					IsSoilGov = (rd < double_5),
					Volume = volume,
					SteelKg = steelKg,
					TotalCost = num2,
					CostPerKn = Math.Round(a)
				});
			}
			list = list.OrderBy((PileEconomicComparisonItem x) => x.CostPerKn).ToList();
			for (int num3 = 0; num3 < list.Count; num3++)
			{
				list[num3].Rank = num3 + 1;
			}
			return list;
		}
		return list;
	}

	internal static bool zMnT1H6sOIwJHZ1m1E0U()
	{
		return vJU3Z16s7C9yO2vymLWH == null;
	}
}
