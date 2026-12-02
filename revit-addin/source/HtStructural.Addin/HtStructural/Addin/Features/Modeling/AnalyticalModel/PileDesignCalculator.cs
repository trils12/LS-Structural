using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongcoc;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

internal static class PileDesignCalculator
{
	private static readonly double[] aXu9AheZZHw;

	private static readonly double[] fwn9Aw0uLKi;

	private static readonly double[][] qiB9AQ3bJhM;

	private static readonly double[] UtU9A6H4pik;

	private static readonly double[] fi39ArSpTka;

	private static readonly double[] nJv9AXkTW1D;

	private static readonly double[] lO09A0oaII2;

	private static readonly double[] rwl9A2rN4ZS;

	private static readonly double[] vKB9AfotJ1w;

	private static readonly double[] zvZ9AI0LJWw;

	private static readonly double[][] SIm9AyAs59M;

	internal static object lTXftS6HahixEQB9WwIo;

	private static double Lwl9A9LRTPW(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			if (!string_0.Contains("CB300"))
			{
				if (!string_0.Contains("CB400"))
				{
					if (!string_0.Contains("CB500"))
					{
						return 350.0;
					}
					return 435.0;
				}
				return 350.0;
			}
			return 260.0;
		}
		return 350.0;
	}

	private static string WAx9AxmGOs3(double double_11, double double_12, IEnumerable<int> ienumerable_0, out double double_13)
	{
		double_13 = 0.0;
		if (double_11 > 0.0)
		{
			List<int> list = ienumerable_0.OrderBy((int d) => d).ToList();
			if (list.Count == 0)
			{
				list = new List<int> { 16, 18, 20, 22, 25 };
			}
			int[] array = new int[3] { 200, 150, 100 };
			foreach (int num2 in array)
			{
				foreach (int item in list)
				{
					double num3 = Math.PI * (double)item * (double)item / 400.0;
					double num4 = (double)num2 / 1000.0;
					double num5 = (double)((int)Math.Ceiling(double_12 / num4) + 1) * num3;
					if (!(num5 < double_11))
					{
						double_13 = num5;
						return $"D{item}a{num2}";
					}
				}
			}
			int num6 = list.Last();
			double num7 = Math.PI * (double)num6 * (double)num6 / 400.0;
			int num8 = (int)Math.Ceiling(double_12 / 0.1) + 1;
			double_13 = (double)num8 * num7;
			return $"D{num6}a{100}";
		}
		return "Cấu tạo";
	}

	public static PileBearingCapacity B4l9AmXPZPf(PileInfo pileInfo_0, List<SoilLayer> list_0)
	{
		PileBearingCapacity pileBearingCapacity = new PileBearingCapacity
		{
			Qb = 0.0,
			QbForce = 0.0,
			QfForce = 0.0,
			Pvl = 0.0
		};
		if (list_0 == null || list_0.Count == 0)
		{
			return pileBearingCapacity;
		}
		double perimeter = pileInfo_0.Perimeter;
		double area = pileInfo_0.Area;
		_ = pileInfo_0.Diameter / 1000.0;
		double length = pileInfo_0.Length;
		double num = 0.0;
		double num2 = 0.0;
		double val = 0.0;
		double val2 = 0.0;
		double num3 = 0.0;
		bool flag = false;
		SoilLayer soilLayer = Ell9ANqXP6Y(list_0, length);
		num3 = soilLayer.SPT;
		flag = soilLayer.IsCohesive;
		double num4 = ((soilLayer.Cu <= 0.0) ? (soilLayer.SPT * 6.25) : soilLayer.Cu);
		double num5 = 1.0;
		switch (pileInfo_0.Type)
		{
		case PileType.CocDaoTha:
			val2 = ((!flag) ? 0.0 : (6.0 * num4));
			val = 10000.0;
			break;
		case PileType.CocNhoi:
			val2 = ((!flag) ? (120.0 * num3) : (6.0 * num4));
			val = 7500.0;
			break;
		case PileType.CocKhoan:
			val2 = 150.0 * num3;
			val = 9000.0;
			break;
		case PileType.CocVit:
			val2 = ((!flag) ? (150.0 * num5 * num3) : (150.0 * num3));
			val = 9000.0 * num5;
			break;
		case PileType.CocDongEp:
			val2 = ((!flag) ? (300.0 * num5 * num3) : (6.0 * num4));
			val = 18000.0;
			break;
		}
		pileBearingCapacity.Qb = Math.Min(val2, val);
		pileBearingCapacity.QbForce = pileBearingCapacity.Qb * area;
		num2 = 0.0;
		foreach (SoilLayer item in list_0)
		{
			if (!(num2 < length))
			{
				break;
			}
			double num6 = num2;
			double num7 = Math.Min(num2 + item.Thickness, length) - num6;
			if (!(num7 > 0.0))
			{
				break;
			}
			double num8 = 0.0;
			double num9 = ((item.Cu <= 0.0) ? (item.SPT * 6.25) : item.Cu);
			if (!item.IsCohesive)
			{
				switch (pileInfo_0.Type)
				{
				case PileType.CocDaoTha:
					num8 = Math.Min(1.5 * item.SPT, 75.0);
					break;
				case PileType.CocNhoi:
					num8 = Math.Min(3.3 * item.SPT, 165.0);
					break;
				case PileType.CocKhoan:
					num8 = Math.Min(2.5 * item.SPT, 125.0);
					break;
				case PileType.CocVit:
					num8 = Math.Min(2.0 * item.SPT, 100.0);
					break;
				case PileType.CocDongEp:
					num8 = Math.Min(2.0 * item.SPT, 100.0);
					break;
				}
			}
			else
			{
				switch (pileInfo_0.Type)
				{
				case PileType.CocDaoTha:
					num8 = Math.Min(0.4 * num9, 50.0);
					break;
				case PileType.CocNhoi:
					num8 = Math.Min(num9, 100.0);
					break;
				case PileType.CocKhoan:
					num8 = Math.Min(num9, 125.0);
					break;
				case PileType.CocVit:
					num8 = Math.Min(0.5 * num9, 62.5);
					break;
				case PileType.CocDongEp:
					num8 = Math.Min(0.8 * num9, 100.0);
					break;
				}
			}
			num += num8 * num7;
			num2 += item.Thickness;
		}
		pileBearingCapacity.QfForce = num * perimeter;
		pileBearingCapacity.Rk = pileBearingCapacity.QbForce + pileBearingCapacity.QfForce;
		return pileBearingCapacity;
	}

	public static PileBearingCapacity UVl9Aj77tEq(PileInfo pileInfo_0, List<SoilLayer> list_0, DesignParameters designParameters_0 = null)
	{
		PileBearingCapacity pileBearingCapacity = new PileBearingCapacity
		{
			Qb = 0.0,
			QbForce = 0.0,
			QfForce = 0.0,
			Pvl = 0.0
		};
		if (list_0 == null || list_0.Count == 0)
		{
			return pileBearingCapacity;
		}
		double perimeter = pileInfo_0.Perimeter;
		double area = pileInfo_0.Area;
		double length = pileInfo_0.Length;
		double num = 0.0;
		SoilLayer soilLayer = Ell9ANqXP6Y(list_0, length);
		double num2 = GiN9AT5xZhN(length, soilLayer.Type, soilLayer.IL);
		double num3 = designParameters_0?.GammaCq ?? 1.0;
		double num4 = designParameters_0?.GammaCf ?? 1.0;
		double num5 = 1.0;
		pileBearingCapacity.Qb = num3 * num2;
		pileBearingCapacity.QbForce = pileBearingCapacity.Qb * area;
		double num6 = 0.0;
		num = 0.0;
		foreach (SoilLayer item in list_0)
		{
			if (num < length)
			{
				double num7 = num;
				double num8 = Math.Min(num + item.Thickness, length);
				double num9 = num8 - num7;
				double num10 = KCV9A3radyN((num7 + num8) / 2.0, item.Type, item.IL);
				num6 += num4 * num10 * num9;
				num += item.Thickness;
				continue;
			}
			break;
		}
		pileBearingCapacity.QfForce = num6 * perimeter;
		pileBearingCapacity.Rk = num5 * (pileBearingCapacity.QbForce + pileBearingCapacity.QfForce);
		return pileBearingCapacity;
	}

	private static SoilLayer Ell9ANqXP6Y(List<SoilLayer> list_0, double double_11)
	{
		double num = 0.0;
		foreach (SoilLayer item in list_0)
		{
			double num2 = num + item.Thickness;
			if (double_11 > num2 + 0.001)
			{
				num = num2;
				continue;
			}
			return item;
		}
		return list_0.Last();
	}

	private static double LLl9AclJiTd(object object_1, object object_2, object object_3, double double_11, double double_12)
	{
		if (double_12 > ((double[])object_2)[0])
		{
			if (double_12 < ((double[])object_2)[^1])
			{
				int num = 0;
				while (true)
				{
					if (num < ((Array)object_2).Length - 1)
					{
						if (!(double_12 < ((double[])object_2)[num]) && double_12 <= ((double[])object_2)[num + 1])
						{
							break;
						}
						num++;
						continue;
					}
					return BUn9AZBw4Bi(object_1, ((object[])object_3)[^1], double_11);
				}
				double num2 = BUn9AZBw4Bi(object_1, ((object[])object_3)[num], double_11);
				double num3 = BUn9AZBw4Bi(object_1, ((object[])object_3)[num + 1], double_11);
				double num4 = (double_12 - ((double[])object_2)[num]) / (((double[])object_2)[num + 1] - ((double[])object_2)[num]);
				return num2 + num4 * (num3 - num2);
			}
			return BUn9AZBw4Bi(object_1, ((object[])object_3)[^1], double_11);
		}
		return BUn9AZBw4Bi(object_1, ((object[])object_3)[0], double_11);
	}

	private static double GiN9AT5xZhN(double double_11, string string_0, double double_12)
	{
		if (string_0 != null)
		{
			int length = string_0.Length;
			if (length == 3)
			{
				if (string_0 == "Sét")
				{
					goto IL_001e;
				}
			}
			else if (length == 7)
			{
				char c = string_0[4];
				if ((uint)c > 109u)
				{
					if (c == 'p')
					{
						if (string_0 == "Sét pha" || string_0 == "Cát pha")
						{
							goto IL_001e;
						}
					}
					else if (c == 't')
					{
						if (string_0 == "Cát thô")
						{
							return BUn9AZBw4Bi(aXu9AheZZHw, fi39ArSpTka, double_11);
						}
					}
					else if (c == 'v' && string_0 == "Cát vừa")
					{
						return BUn9AZBw4Bi(aXu9AheZZHw, nJv9AXkTW1D, double_11);
					}
				}
				else if (c == 'b')
				{
					if (string_0 == "Cát bụi")
					{
						return BUn9AZBw4Bi(aXu9AheZZHw, rwl9A2rN4ZS, double_11);
					}
				}
				else if (c == 'm' && string_0 == "Cát mịn")
				{
					return BUn9AZBw4Bi(aXu9AheZZHw, lO09A0oaII2, double_11);
				}
			}
			else if (length == 11 && string_0 == "Đất sỏi sạn")
			{
				return BUn9AZBw4Bi(aXu9AheZZHw, UtU9A6H4pik, double_11);
			}
		}
		return BUn9AZBw4Bi(aXu9AheZZHw, nJv9AXkTW1D, double_11);
		IL_001e:
		return LLl9AclJiTd(aXu9AheZZHw, fwn9Aw0uLKi, qiB9AQ3bJhM, double_11, double_12);
	}

	private static double KCV9A3radyN(double double_11, string string_0, double double_12)
	{
		if (string_0 != null)
		{
			int length = string_0.Length;
			if (length == 3)
			{
				if (string_0 == "Sét")
				{
					goto IL_001e;
				}
			}
			else if (length == 7)
			{
				char c = string_0[4];
				if ((uint)c > 109u)
				{
					if (c != 'p')
					{
						if (c != 't')
						{
							if (c != 'v' || !(string_0 == "Cát vừa"))
							{
								goto IL_004d;
							}
						}
						else if (!(string_0 == "Cát thô"))
						{
							goto IL_004d;
						}
						goto IL_00d9;
					}
					if (string_0 == "Sét pha" || string_0 == "Cát pha")
					{
						goto IL_001e;
					}
				}
				else if (c != 'b')
				{
					if (c == 'm' && string_0 == "Cát mịn")
					{
						return BUn9AZBw4Bi(vKB9AfotJ1w, SIm9AyAs59M[1], double_11);
					}
				}
				else if (string_0 == "Cát bụi")
				{
					return BUn9AZBw4Bi(vKB9AfotJ1w, SIm9AyAs59M[2], double_11);
				}
			}
			else if (length == 11 && string_0 == "Đất sỏi sạn")
			{
				goto IL_00d9;
			}
		}
		goto IL_004d;
		IL_001e:
		return LLl9AclJiTd(vKB9AfotJ1w, zvZ9AI0LJWw, SIm9AyAs59M, double_11, double_12);
		IL_004d:
		return BUn9AZBw4Bi(vKB9AfotJ1w, SIm9AyAs59M[3], double_11);
		IL_00d9:
		return BUn9AZBw4Bi(vKB9AfotJ1w, SIm9AyAs59M[0], double_11);
	}

	private static double BUn9AZBw4Bi(object object_1, object object_2, double double_11)
	{
		if (double_11 > ((double[])object_1)[0])
		{
			if (double_11 < ((double[])object_1)[^1])
			{
				int num = 0;
				while (true)
				{
					if (num < ((Array)object_1).Length - 1)
					{
						if (double_11 < ((double[])object_1)[num] || !(double_11 <= ((double[])object_1)[num + 1]))
						{
							num++;
							continue;
						}
						break;
					}
					return ((double[])object_2)[^1];
				}
				return ((double[])object_2)[num] + (double_11 - ((double[])object_1)[num]) * (((double[])object_2)[num + 1] - ((double[])object_2)[num]) / (((double[])object_1)[num + 1] - ((double[])object_1)[num]);
			}
			return ((double[])object_2)[^1];
		}
		return ((double[])object_2)[0];
	}

	public static double DZj9AP4pmOa(PileInfo pileInfo_0)
	{
		double area = pileInfo_0.Area;
		double rebarArea = pileInfo_0.RebarArea;
		double num = 14500.0;
		if (!(pileInfo_0.ConcreteGrade == "B20"))
		{
			if (pileInfo_0.ConcreteGrade == "B25")
			{
				num = 14500.0;
			}
			else if (pileInfo_0.ConcreteGrade == "B30")
			{
				num = 17000.0;
			}
			else if (!(pileInfo_0.ConcreteGrade == "B35"))
			{
				if (pileInfo_0.ConcreteGrade == "B40")
				{
					num = 22000.0;
				}
				else if (pileInfo_0.ConcreteGrade == "B45")
				{
					num = 25000.0;
				}
			}
			else
			{
				num = 19500.0;
			}
		}
		else
		{
			num = 11500.0;
		}
		double num2 = 350000.0;
		if (pileInfo_0.RebarGrade.Contains("CB300"))
		{
			num2 = 260000.0;
		}
		else if (pileInfo_0.RebarGrade.Contains("CB400"))
		{
			num2 = 350000.0;
		}
		else if (pileInfo_0.RebarGrade.Contains("CB500"))
		{
			num2 = 400000.0;
		}
		double num3 = ((pileInfo_0.Type != PileType.CocNhoi) ? 1.0 : 0.85);
		double num4 = 1.0;
		return Math.Round(1.0 * (num3 * num * area + num4 * num2 * rebarArea), 1);
	}

	public static FoundationCheckResult xxm9ARA9M9v(FoundationCheckResult foundationCheckResult_0, PileInfo pileInfo_0, PileBearingCapacity pileBearingCapacity_0, DesignParameters designParameters_0, int int_0 = 0, int int_1 = 0, double double_11 = 0.0, bool bool_0 = false, double double_12 = 1.0)
	{
		FoundationCheckResult foundationCheckResult = new FoundationCheckResult
		{
			Label = foundationCheckResult_0.Label,
			EtabsUniqueName = foundationCheckResult_0.EtabsUniqueName,
			EtabsLabel = foundationCheckResult_0.EtabsLabel,
			Combo = foundationCheckResult_0.Combo,
			SubColumns = foundationCheckResult_0.SubColumns,
			ColGroupWidth = foundationCheckResult_0.ColGroupWidth,
			ColGroupHeight = foundationCheckResult_0.ColGroupHeight,
			NdMax = 0.0,
			NdMin = 0.0,
			Efficiency = 0.0,
			IsPass = false
		};
		double val = ((pileBearingCapacity_0.Pvl <= 0.0) ? DZj9AP4pmOa(pileInfo_0) : pileBearingCapacity_0.Pvl);
		double num = Math.Min(pileBearingCapacity_0.Rd * double_12, val);
		foundationCheckResult.WindMultiplier = double_12;
		if (num > 0.0)
		{
			int count = foundationCheckResult.SubColumns.Count;
			if (count == 0)
			{
				foundationCheckResult.Details = "Lỗi: Không có cột nào trong móng.";
				return foundationCheckResult;
			}
			double num2 = 0.0;
			double num3 = 0.0;
			foreach (EtabsColumnReaction subColumn in foundationCheckResult.SubColumns)
			{
				num2 += subColumn.X;
				num3 += subColumn.Y;
			}
			num2 /= (double)count;
			num3 /= (double)count;
			double num4 = 0.0;
			double num5 = 0.0;
			double num6 = 0.0;
			double num7 = 0.0;
			double num8 = 0.0;
			foreach (EtabsColumnReaction subColumn2 in foundationCheckResult.SubColumns)
			{
				num4 += subColumn2.P;
				num7 += subColumn2.V2;
				num8 += subColumn2.V3;
				num5 += subColumn2.M2 - subColumn2.P * (subColumn2.Y - num3);
				num6 += subColumn2.M3 + subColumn2.P * (subColumn2.X - num2);
			}
			double num9 = Math.Abs(num4);
			double num10 = num / designParameters_0.GammaN;
			int num11 = (int)Math.Ceiling(((designParameters_0.MomentFactor <= 0.0) ? 1.2 : designParameters_0.MomentFactor) * num9 / num10);
			if (num11 < 1)
			{
				num11 = 1;
			}
			int num12 = ((int_1 <= 0) ? num11 : int_1);
			int num13 = ((int_1 <= 0) ? 50 : int_1);
			bool flag = false;
			while (num12 <= num13 && !flag)
			{
				FoundationLayout foundationLayout = n8D9AJjc36u(num12, pileInfo_0.Diameter, int_0);
				double spacingA = designParameters_0.SpacingA;
				double edgeMarginC = designParameters_0.EdgeMarginC;
				List<(double, double)> list = new List<(double, double)>();
				List<(double, double)> list2 = null;
				int num14 = int_0;
				if (num14 == 0)
				{
					if (num12 != 1)
					{
						if (num12 != 2 || foundationLayout.Ny != 2 || foundationLayout.Nx != 1)
						{
							if (num12 != 3 || foundationLayout.Ny != 2 || foundationLayout.Nx != 2)
							{
								if (num12 == 4 && foundationLayout.Nx == 2 && foundationLayout.Ny == 2)
								{
									num14 = 6;
								}
								else if (num12 == 5 && foundationLayout.Nx == 2 && foundationLayout.Ny == 2)
								{
									num14 = 7;
								}
							}
							else
							{
								num14 = 4;
							}
						}
						else
						{
							num14 = 2;
						}
					}
					else
					{
						num14 = 1;
					}
				}
				if (num14 < 1 || num14 > 10)
				{
					foreach (var pileCoordinate in foundationLayout.PileCoordinates)
					{
						double item = pileCoordinate.X * (spacingA / 1000.0);
						double item2 = pileCoordinate.Y * (spacingA / 1000.0);
						list.Add((item, item2));
					}
					double double_13 = (edgeMarginC + pileInfo_0.Diameter / 2.0) / 1000.0;
					list2 = PileGroupGeometryHelper.BJImokuAE3s(list, double_13);
				}
				else
				{
					(List<(double, double)>, List<(double, double)>) tuple = PileGroupGeometryHelper.KbmmogWgwym(num14, spacingA / 1000.0, edgeMarginC / 1000.0, pileInfo_0.Diameter / 1000.0);
					list = tuple.Item2;
					(list2, _) = tuple;
				}
				double num15 = ((list.Count <= 0) ? 0.0 : list.Min(((double X, double Y) p) => p.X));
				double num16 = ((list.Count <= 0) ? 0.0 : list.Max(((double X, double Y) p) => p.X));
				double num17 = ((list.Count <= 0) ? 0.0 : list.Min(((double X, double Y) p) => p.Y));
				double num18 = ((list.Count <= 0) ? 0.0 : list.Max(((double X, double Y) p) => p.Y));
				double num19 = (num16 - num15) * 1000.0 + 2.0 * edgeMarginC + pileInfo_0.Diameter;
				double num20 = foundationCheckResult.ColGroupWidth + 2.0 * edgeMarginC;
				if (num19 < num20)
				{
					num19 = num20;
				}
				double num21 = (num18 - num17) * 1000.0 + 2.0 * edgeMarginC + pileInfo_0.Diameter;
				double num22 = foundationCheckResult.ColGroupHeight + 2.0 * edgeMarginC;
				if (!(num21 >= num22))
				{
					num21 = num22;
				}
				if (foundationCheckResult.EtabsLabel != null && foundationCheckResult.EtabsLabel.StartsWith("MG"))
				{
					double num23 = num19 / 2000.0;
					double num24 = num21 / 2000.0;
					list2 = new List<(double, double)>
					{
						(0.0 - num23, 0.0 - num24),
						(num23, 0.0 - num24),
						(num23, num24),
						(0.0 - num23, num24)
					};
				}
				double num25 = num19 / 1000.0 * (num21 / 1000.0);
				if (bool_0)
				{
					for (int num26 = 0; num26 < list.Count; num26++)
					{
						list[num26] = (0.0 - list[num26].Item1, list[num26].Item2);
					}
					for (int num27 = 0; num27 < list2.Count; num27++)
					{
						list2[num27] = (0.0 - list2[num27].Item1, list2[num27].Item2);
					}
				}
				if (!(Math.Abs(double_11) <= 0.1))
				{
					double num28 = double_11 * Math.PI / 180.0;
					double num29 = Math.Cos(num28);
					double num30 = Math.Sin(num28);
					for (int num31 = 0; num31 < list.Count; num31++)
					{
						double item3 = list[num31].Item1 * num29 - list[num31].Item2 * num30;
						double item4 = list[num31].Item1 * num30 + list[num31].Item2 * num29;
						list[num31] = (item3, item4);
					}
					for (int num32 = 0; num32 < list2.Count; num32++)
					{
						double item5 = list2[num32].Item1 * num29 - list2[num32].Item2 * num30;
						double item6 = list2[num32].Item1 * num30 + list2[num32].Item2 * num29;
						list2[num32] = (item5, item6);
					}
				}
				double num33 = 0.0;
				double num34 = 0.0;
				foreach (var item7 in list)
				{
					num34 += item7.Item1 * item7.Item1;
					num33 += item7.Item2 * item7.Item2;
				}
				double foundationOffsetX = (num16 + num15) / 2.0;
				double foundationOffsetY = (num18 + num17) / 2.0;
				double num35 = designParameters_0.GammaConcrete * num25 * designParameters_0.PileCapHeight;
				double num36 = designParameters_0.GammaSoil * num25 * (designParameters_0.DepthFoundation - designParameters_0.PileCapHeight);
				double num37 = num9 + num35 + num36;
				double num38 = Math.Abs(num5) + Math.Abs(num8) * designParameters_0.PileCapHeight;
				double num39 = Math.Abs(num6) + Math.Abs(num7) * designParameters_0.PileCapHeight;
				double num40 = 0.0;
				double num41 = 999999.0;
				foreach (var item8 in list)
				{
					double num42 = num37 / (double)num12 + ((num33 <= 0.0) ? 0.0 : (num38 * Math.Abs(item8.Item2) / num33)) + ((num34 <= 0.0) ? 0.0 : (num39 * Math.Abs(item8.Item1) / num34));
					double num43 = num37 / (double)num12 - ((num33 <= 0.0) ? 0.0 : (num38 * Math.Abs(item8.Item2) / num33)) - ((num34 <= 0.0) ? 0.0 : (num39 * Math.Abs(item8.Item1) / num34));
					if (!(num42 <= num40))
					{
						num40 = num42;
					}
					if (num43 < num41)
					{
						num41 = num43;
					}
				}
				foundationLayout.LengthLd = num19;
				foundationLayout.WidthBd = num21;
				foundationLayout.SpacingA = spacingA;
				foundationLayout.EdgeMarginC = edgeMarginC;
				foundationLayout.PileCoordinates = list;
				foundationLayout.SlabProfile = list2;
				foundationLayout.SlabArea = num25;
				foundationCheckResult.PileCount = num12;
				foundationCheckResult.ReactionP = Math.Round(num9, 1);
				foundationCheckResult.Ld = num19 / 1000.0;
				foundationCheckResult.Bd = num21 / 1000.0;
				foundationCheckResult.SlabArea = num25;
				foundationCheckResult.FoundationOffsetX = foundationOffsetX;
				foundationCheckResult.FoundationOffsetY = foundationOffsetY;
				foundationCheckResult.UserRotation = double_11;
				foundationCheckResult.IsMirrored = bool_0;
				foundationCheckResult.Layout = $"{foundationLayout.Nx}x{foundationLayout.Ny}";
				foundationCheckResult.FoundationLayout = foundationLayout;
				foundationCheckResult.NdMax = Math.Round(num40, 1);
				foundationCheckResult.NdMin = Math.Round(num41, 1);
				foundationCheckResult.Efficiency = ((num40 <= 0.0) ? 99.0 : Math.Round(num10 / num40, 2));
				if (num40 > num10 || !(num41 > 0.0))
				{
					num12++;
					continue;
				}
				flag = true;
				foundationCheckResult.IsPass = true;
				foundationCheckResult.BuildAvailableLayouts(num12, int_0);
				foundationCheckResult.Details = $"═══ CÔNG THỨC THEO TCVN 10304 (Sử dụng Thể tích chuẩn) ═══\n■ Số cọc tối ưu: n = {num12}\n\n■ Tải trọng tính toán (CT 7.6):\n  Diện tích đài thực (đa giác) = {num25:F2} m²\n  Nd = N + γbt×Area×hd + γđ×Area×(df-hd)\n  Nd = {num9:F1} + {num35:F1} + {num36:F1} = {num37:F1} kN\n\n■ Moment tính toán tại đáy đài:\n  Mx,d = ΣM2 + Σ(V3×hd) = {Math.Abs(num5):F1} + {Math.Abs(num8):F1}×{designParameters_0.PileCapHeight:F1} = {num38:F1} kNm\n  My,d = ΣM3 + Σ(V2×hd) = {Math.Abs(num6):F1} + {Math.Abs(num7):F1}×{designParameters_0.PileCapHeight:F1} = {num39:F1} kNm\n\n■ Phản lực đầu cọc (CT 7.7):\n  Ndi = Nd/n ± Mx,d×yi/Σyi² ± My,d×xi/Σxi²\n  Nd,max = {num40:F1} kN\n  Nd,min = {num41:F1} kN\n\n■ Kiểm tra:\n  Nd,max = {num40:F1} ≤ Rd/γn = {num10:F1} kN → ĐẠT ✓\n  Nd,min = {num41:F1} > 0 → Không nhổ cọc ✓\n\n";
				double num44 = designParameters_0.PileCapHeight - 0.1;
				double num45 = 0.0;
				double num46 = 0.0;
				double num47 = 1.0;
				string value = "";
				double value2 = 0.0;
				double num48 = 1.05;
				string text = designParameters_0.CapConcreteGrade ?? "B25";
				if (!text.Contains("B15"))
				{
					if (!text.Contains("B20"))
					{
						if (!text.Contains("B25"))
						{
							if (!text.Contains("B30"))
							{
								if (!text.Contains("B35"))
								{
									if (text.Contains("B40"))
									{
										num48 = 1.4;
									}
									else if (!text.Contains("B45"))
									{
										if (text.Contains("B50"))
										{
											num48 = 1.6;
										}
									}
									else
									{
										num48 = 1.5;
									}
								}
								else
								{
									num48 = 1.3;
								}
							}
							else
							{
								num48 = 1.15;
							}
						}
						else
						{
							num48 = 1.05;
						}
					}
					else
					{
						num48 = 0.9;
					}
				}
				else
				{
					num48 = 0.75;
				}
				double num49 = num48 * 1000.0;
				foreach (EtabsColumnReaction subColumn3 in foundationCheckResult.SubColumns)
				{
					double num50 = subColumn3.ColWidth / 1000.0;
					double num51 = subColumn3.ColHeight / 1000.0;
					double num52 = 2.0 * (num50 + num51) + 4.0 * num44;
					double num53 = num49 * num52 * num44;
					double num54 = subColumn3.X - num2;
					double num55 = subColumn3.Y - num3;
					double num56 = 0.0;
					foreach (var item9 in list)
					{
						double num57 = Math.Max(0.0, Math.Abs(item9.Item1 - num54) - num50 / 2.0);
						double num58 = Math.Max(0.0, Math.Abs(item9.Item2 - num55) - num51 / 2.0);
						if (!(num57 <= num44) || num58 > num44 || Math.Sqrt(num57 * num57 + num58 * num58) > num44)
						{
							double num59 = num37 / (double)num12 + ((num33 <= 0.0) ? 0.0 : (num38 * Math.Abs(item9.Item2) / num33)) + ((num34 <= 0.0) ? 0.0 : (num39 * Math.Abs(item9.Item1) / num34));
							num56 += num59;
						}
					}
					if (num56 / num53 > num45)
					{
						num45 = num56 / num53;
						num46 = num56;
						num47 = num53;
						value = subColumn3.Label;
						value2 = num52;
					}
				}
				foundationCheckResult.Details += $"■ Kiểm tra Chọc thủng đài móng (TCVN 5574:2018):\n  Vật liệu đài: {text} (Rbt = {num48} MPa), h0 = {num44:F2} m\n  Cột nguy hiểm nhất: {value}\n  Chu vi trung bình tháp chọc thủng bm = {value2:F2} m\n  Sức kháng Pb,ch = Rbt × bm × h0 = {num47:F1} kN\n  Lực gây chọc thủng ngoài tháp Pch = {num46:F1} kN\n  Pch = {num46:F1} {((num46 > num47) ? ">" : "≤")} Pb,ch = {num47:F1} kN → {((num46 > num47) ? "KHÔNG ĐẠT ❌" : "ĐẠT ✓")}\n";
				foundationCheckResult.PunchingStatus = ((num46 > num47) ? "KHÔNG ĐẠT" : "ĐẠT");
				foundationCheckResult.Fs = ((num40 <= 0.0) ? 99.9 : (num10 / num40));
				double num60 = 0.0;
				double num61 = 0.0;
				double num62 = 0.0;
				double num63 = 0.0;
				double num64 = 0.0;
				double num65 = 0.0;
				double num66 = 0.0;
				double num67 = foundationCheckResult.ColGroupWidth / 1000.0;
				double num68 = foundationCheckResult.ColGroupHeight / 1000.0;
				foreach (var item10 in list)
				{
					double num69 = num37 / (double)num12 + ((num33 <= 0.0) ? 0.0 : (num38 * item10.Item2 / num33)) + ((num34 <= 0.0) ? 0.0 : (num39 * item10.Item1 / num34));
					if (item10.Item1 <= num67 / 2.0)
					{
						if (item10.Item1 < (0.0 - num67) / 2.0)
						{
							num63 += num69 * (Math.Abs(item10.Item1) - num67 / 2.0);
						}
					}
					else
					{
						num62 += num69 * (item10.Item1 - num67 / 2.0);
					}
					if (!(item10.Item2 > num68 / 2.0))
					{
						if (!(item10.Item2 >= (0.0 - num68) / 2.0))
						{
							num61 += num69 * (Math.Abs(item10.Item2) - num68 / 2.0);
						}
					}
					else
					{
						num60 += num69 * (item10.Item2 - num68 / 2.0);
					}
					if (Math.Abs(item10.Item1) + Math.Abs(item10.Item2) > num64 + num65)
					{
						num64 = Math.Abs(item10.Item1);
						num65 = Math.Abs(item10.Item2);
						num66 = num69;
					}
				}
				double num70 = Math.Max(num60, num61);
				double num71 = Math.Max(num62, num63);
				double num72 = 14.5;
				if (!text.Contains("B15"))
				{
					if (text.Contains("B20"))
					{
						num72 = 11.5;
					}
					else if (text.Contains("B25"))
					{
						num72 = 14.5;
					}
					else if (!text.Contains("B30"))
					{
						if (text.Contains("B35"))
						{
							num72 = 19.5;
						}
						else if (!text.Contains("B40"))
						{
							if (!text.Contains("B45"))
							{
								if (text.Contains("B50"))
								{
									num72 = 27.5;
								}
							}
							else
							{
								num72 = 25.0;
							}
						}
						else
						{
							num72 = 22.0;
						}
					}
					else
					{
						num72 = 17.0;
					}
				}
				else
				{
					num72 = 8.5;
				}
				double num73 = num72 * 1000.0;
				double num74 = Lwl9A9LRTPW(designParameters_0.CapRebarGrade) * 1000.0;
				double num75 = num71 / (num73 * (num21 / 1000.0) * num44 * num44);
				double num76 = 0.5 * (1.0 + Math.Sqrt(Math.Max(0.0, 1.0 - 2.0 * num75)));
				if (!(num75 <= 0.39))
				{
					num76 = 0.5 * (1.0 + Math.Sqrt(Math.Max(0.0, 0.21999999999999997)));
				}
				double num77 = num71 / (num74 * num76 * num44) * 10000.0;
				double num78 = num70 / (num73 * (num19 / 1000.0) * num44 * num44);
				double num79 = 0.5 * (1.0 + Math.Sqrt(Math.Max(0.0, 1.0 - 2.0 * num78)));
				if (!(num78 <= 0.39))
				{
					num79 = 0.5 * (1.0 + Math.Sqrt(Math.Max(0.0, 0.21999999999999997)));
				}
				double num80 = num70 / (num74 * num79 * num44) * 10000.0;
				foundationCheckResult.MomentX = num71;
				foundationCheckResult.MomentY = num70;
				foundationCheckResult.AsX = num77;
				foundationCheckResult.AsY = num80;
				List<int> ienumerable_ = ((designParameters_0.AllowedRebarDiameters != null) ? (from f in designParameters_0.AllowedRebarDiameters
					where f.IsChecked
					select int.Parse(f.Name.Replace("D", ""))).ToList() : new List<int>());
				foundationCheckResult.RebarX = WAx9AxmGOs3(num77, num21 / 1000.0, ienumerable_, out var double_14);
				foundationCheckResult.RebarY = WAx9AxmGOs3(num80, num19 / 1000.0, ienumerable_, out double_14);
				foundationCheckResult.Details += $"\n■ TÍNH TOÁN CỐT THÉP ĐÀI MÓNG (BƯỚC 5):\n  Bê tông {text} (Rb = {num72} MPa); Thép {designParameters_0.CapRebarGrade} (Rs = {num74 / 1000.0} MPa)\n  Mặt cắt: Bđ={num21:F2}m, Lđ={num19:F2}m, h0={num44:F2}m\n\n  Thép phương X (Vuông góc mép Y):\n    M_face = {num71:F1} kNm, αm = {num75:F4}, ζ = {num76:F3}\n    As_tt = {num77:F2} cm² → Thép chọn = {foundationCheckResult.RebarX}\n\n  Thép phương Y (Vuông góc mép X):\n    M_face = {num70:F1} kNm, αm = {num78:F4}, ζ = {num79:F3}\n    As_tt = {num80:F2} cm² → Thép chọn = {foundationCheckResult.RebarY}\n";
				double val2 = num64 - num67 / 2.0 - pileInfo_0.Diameter / 2000.0;
				double val3 = num65 - num68 / 2.0 - pileInfo_0.Diameter / 2000.0;
				double num81 = Math.Max(val2, val3);
				if (!(num81 > 0.05))
				{
					num81 = 0.05;
				}
				double num82 = num44 / num81;
				if (!(num82 >= 1.0))
				{
					num82 = 1.0;
				}
				double num83 = num67 / 2.0;
				double num84 = num68 / 2.0;
				double num85 = num49 * num44 * (num83 + num84 + num82 * (num67 / 2.0 + num68 / 2.0));
				foundationCheckResult.Details += $"\n■ Kiểm tra Chọc thủng Cọc góc (Bước 3 - Mở Rộng):\n  Công thức: P ≤ Rbt × h0 × [b1 + c2 + α × (b + c1)]\n  P góc max = {num66:F1} kN\n  h0/c = {num44:F2}/{num81:F2} => α = {num82:F2}\n  Sức kháng chọc thủng góc Pb,ch = {num85:F1} kN\n  P = {num66:F1} {((num66 > num85) ? ">" : "≤")} Pb,ch = {num85:F1} kN → {((num66 > num85) ? "KHÔNG ĐẠT ❌" : "ĐẠT ✓")}\n";
				double num86 = Math.Max(0.1, num64 - num67 / 2.0);
				double num87 = num44 / num86;
				if (!(num87 >= 0.5))
				{
					num87 = 0.5;
				}
				if (!(num87 <= 2.0))
				{
					num87 = 2.0;
				}
				double num88 = num87 * (num21 / 1000.0) * num44 * num49;
				double num89 = 0.0;
				double num90 = 0.0;
				foreach (var item11 in list)
				{
					double val4 = num37 / (double)num12 + ((num33 <= 0.0) ? 0.0 : (num38 * item11.Item2 / num33)) + ((num34 <= 0.0) ? 0.0 : (num39 * item11.Item1 / num34));
					if (item11.Item1 <= num67 / 2.0)
					{
						if (item11.Item1 < (0.0 - num67) / 2.0)
						{
							num90 += Math.Max(0.0, val4);
						}
					}
					else
					{
						num89 += Math.Max(0.0, val4);
					}
				}
				double num91 = Math.Max(num89, num90);
				double num92 = Math.Max(0.1, num65 - num68 / 2.0);
				double num93 = num44 / num92;
				if (!(num93 >= 0.5))
				{
					num93 = 0.5;
				}
				if (!(num93 <= 2.0))
				{
					num93 = 2.0;
				}
				double num94 = num93 * (num19 / 1000.0) * num44 * num49;
				double num95 = 0.0;
				double num96 = 0.0;
				foreach (var item12 in list)
				{
					double val5 = num37 / (double)num12 + ((num33 <= 0.0) ? 0.0 : (num38 * item12.Item2 / num33)) + ((num34 <= 0.0) ? 0.0 : (num39 * item12.Item1 / num34));
					if (item12.Item2 <= num68 / 2.0)
					{
						if (item12.Item2 < (0.0 - num68) / 2.0)
						{
							num96 += Math.Max(0.0, val5);
						}
					}
					else
					{
						num95 += Math.Max(0.0, val5);
					}
				}
				double num97 = Math.Max(num95, num96);
				bool flag2 = num91 <= num88;
				bool flag3 = num97 <= num94;
				foundationCheckResult.Pux = Math.Round(num91, 1);
				foundationCheckResult.Qbtx = Math.Round(num88, 1);
				foundationCheckResult.Puy = Math.Round(num97, 1);
				foundationCheckResult.Qbty = Math.Round(num94, 1);
				foundationCheckResult.BeamShearStatus = ((!(flag2 & flag3)) ? "KHÔNG ĐẠT" : "ĐẠT");
				foundationCheckResult.Details += $"\n■ Kiểm tra Cắt trên Tiết diện Nghiêng (TCVN 5574:2018):\n  Phương X: Pux = {num91:F1} kN {((!flag2) ? ">" : "≤")} Qbt,x = {num88:F1} kN (βx={num87:F2}) → {(flag2 ? "ĐẠT ✓" : "KHÔNG ĐẠT ❌")}\n  Phương Y: Puy = {num97:F1} kN {((!flag3) ? ">" : "≤")} Qbt,y = {num94:F1} kN (βy={num93:F2}) → {((!flag3) ? "KHÔNG ĐẠT ❌" : "ĐẠT ✓")}\n";
				double num98 = 0.001 * (num21 / 1000.0) * num44 * 10000.0;
				double num99 = 0.001 * (num19 / 1000.0) * num44 * 10000.0;
				if (!(num98 >= 6.0))
				{
					num98 = 6.0;
				}
				if (!(num99 >= 6.0))
				{
					num99 = 6.0;
				}
				List<int> ienumerable_2 = new List<int> { 12, 14, 16 };
				foundationCheckResult.AsTopX = num98;
				foundationCheckResult.AsTopY = num99;
				foundationCheckResult.RebarTopX = WAx9AxmGOs3(num98, num21 / 1000.0, ienumerable_2, out double_14);
				foundationCheckResult.RebarTopY = WAx9AxmGOs3(num99, num19 / 1000.0, ienumerable_2, out double_14);
				foundationCheckResult.Details += $"\n■ Cốt Thép Lớp Trên Đài Móng (Cấu tạo & Chống nứt mặt trên):\n  Phương X: As,req = {num98:F2} cm² → Thép chọn = {foundationCheckResult.RebarTopX}\n  Phương Y: As,req = {num99:F2} cm² → Thép chọn = {foundationCheckResult.RebarTopY}\n";
				double num100 = num19 / 1000.0 * (num21 / 1000.0) * designParameters_0.PileCapHeight;
				foundationCheckResult.CapVolume = Math.Round(num100, 2);
				double num101 = jjf9AGcOoCT(foundationCheckResult.RebarX, num19 / 1000.0, num21 / 1000.0);
				double num102 = jjf9AGcOoCT(foundationCheckResult.RebarY, num21 / 1000.0, num19 / 1000.0);
				double num103 = jjf9AGcOoCT(foundationCheckResult.RebarTopX, num19 / 1000.0, num21 / 1000.0);
				double num104 = jjf9AGcOoCT(foundationCheckResult.RebarTopY, num21 / 1000.0, num19 / 1000.0);
				double num105 = (num101 + num102 + num103 + num104) * 0.1;
				double num106 = num101 + num102 + num103 + num104 + num105;
				foundationCheckResult.TotalSteelWeight = Math.Round(num106, 1);
				double num107 = ((num100 <= 0.0) ? 0.0 : (num106 / num100));
				foundationCheckResult.SteelRatioKgM3 = Math.Round(num107, 1);
				foundationCheckResult.Details += $"\n■ Tiên Lượng Vật Liệu & Hàm Lượng Cốt Thép:\n  Thể tích bê tông đài V = {num100:F2} m³\n  Tổng khối lượng cốt thép W_thép = {num106:F1} kg\n  Hàm lượng cốt thép μg = W/V = {num107:F1} kg/m³ → {((!(num107 < 40.0) && !(num107 > 120.0)) ? "HỢP LÝ (40-120 kg/m³) ✓" : "CẦN TỐI ƯU")}\n";
				double val6 = Math.Sqrt(num7 * num7 + num8 * num8);
				double num108 = Math.Min(num19 / 1000.0, num21 / 1000.0);
				double num109 = ((designParameters_0.GammaSoil <= 0.0) ? 18.0 : designParameters_0.GammaSoil);
				double num110 = Math.Tan(Math.PI * 13.0 / 72.0);
				double num111 = 0.7 * num110 * Math.Sqrt(Math.Max(0.0, val6) / (num109 * num108));
				if (double.IsNaN(num111) || !(num111 >= 0.5))
				{
					num111 = 0.5;
				}
				double depthFoundation = designParameters_0.DepthFoundation;
				bool flag4 = depthFoundation >= num111;
				foundationCheckResult.Hmin = Math.Round(num111, 2);
				foundationCheckResult.IsHminPass = flag4;
				foundationCheckResult.Details += $"\n■ Kiểm tra Chiều Sâu Chôn Đài Tối Thiểu (Hmin):\n  Hmin = 0.7 × tan(45° - φ/2) × √(Q0 / (γ × B)) = {num111:F2} m\n  Hchôn = {depthFoundation:F2} m {((!flag4) ? "<" : "≥")} Hmin = {num111:F2} m → {((!flag4) ? "KHÔNG ĐẠT ❌" : "ĐẠT ✓")}\n";
			}
			if (!flag)
			{
				foundationCheckResult.PileCount = num12 - 1;
				foundationCheckResult.IsPass = false;
				foundationCheckResult.Details = "Không thể bố trí. Vượt quá 50 cọc hoặc lệch tâm khổng lồ gây nhổ cọc.";
			}
			return foundationCheckResult;
		}
		foundationCheckResult.Details = "Lỗi: Rd = 0.";
		return foundationCheckResult;
	}

	private static FoundationLayout n8D9AJjc36u(int int_0, double double_11, int int_1 = 0)
	{
		FoundationLayout foundationLayout = new FoundationLayout();
		if (int_0 != 2 || int_1 != 201)
		{
			if (int_0 != 2 || int_1 != 202)
			{
				if (int_0 != 3 || int_1 != 301)
				{
					if (int_0 != 3 || int_1 != 302)
					{
						if (int_0 != 3 || int_1 != 4)
						{
							if (int_0 != 3 || int_1 != 5)
							{
								if (int_0 != 4 || int_1 != 8)
								{
									switch (int_0)
									{
									case 9:
									{
										foundationLayout.Nx = 3;
										foundationLayout.Ny = 3;
										for (int num10 = -1; num10 <= 1; num10++)
										{
											for (int num11 = -1; num11 <= 1; num11++)
											{
												foundationLayout.PileCoordinates.Add((num11, num10));
											}
										}
										break;
									}
									case 6:
										foundationLayout.Nx = 3;
										foundationLayout.Ny = 2;
										foundationLayout.PileCoordinates.Add((-1.0, -0.5));
										foundationLayout.PileCoordinates.Add((0.0, -0.5));
										foundationLayout.PileCoordinates.Add((1.0, -0.5));
										foundationLayout.PileCoordinates.Add((-1.0, 0.5));
										foundationLayout.PileCoordinates.Add((0.0, 0.5));
										foundationLayout.PileCoordinates.Add((1.0, 0.5));
										break;
									case 1:
										foundationLayout.Nx = 1;
										foundationLayout.Ny = 1;
										foundationLayout.PileCoordinates.Add((0.0, 0.0));
										break;
									case 3:
										foundationLayout.Nx = 2;
										foundationLayout.Ny = 2;
										foundationLayout.PileCoordinates.Add((-1.0 / (2.0 * Math.Sqrt(3.0)), 0.5));
										foundationLayout.PileCoordinates.Add((-1.0 / (2.0 * Math.Sqrt(3.0)), -0.5));
										foundationLayout.PileCoordinates.Add((1.0 / Math.Sqrt(3.0), 0.0));
										break;
									case 8:
										foundationLayout.Nx = 3;
										foundationLayout.Ny = 3;
										foundationLayout.PileCoordinates.Add((-1.0, -1.0));
										foundationLayout.PileCoordinates.Add((0.0, -1.0));
										foundationLayout.PileCoordinates.Add((1.0, -1.0));
										foundationLayout.PileCoordinates.Add((-1.0, 0.0));
										foundationLayout.PileCoordinates.Add((1.0, 0.0));
										foundationLayout.PileCoordinates.Add((-1.0, 1.0));
										foundationLayout.PileCoordinates.Add((0.0, 1.0));
										foundationLayout.PileCoordinates.Add((1.0, 1.0));
										break;
									case 4:
										foundationLayout.Nx = 2;
										foundationLayout.Ny = 2;
										foundationLayout.PileCoordinates.Add((-0.5, -0.5));
										foundationLayout.PileCoordinates.Add((0.5, -0.5));
										foundationLayout.PileCoordinates.Add((-0.5, 0.5));
										foundationLayout.PileCoordinates.Add((0.5, 0.5));
										break;
									case 5:
										foundationLayout.Nx = 2;
										foundationLayout.Ny = 2;
										foundationLayout.PileCoordinates.Add((-0.5, -0.5));
										foundationLayout.PileCoordinates.Add((0.5, -0.5));
										foundationLayout.PileCoordinates.Add((-0.5, 0.5));
										foundationLayout.PileCoordinates.Add((0.5, 0.5));
										foundationLayout.PileCoordinates.Add((0.0, 0.0));
										break;
									default:
									{
										int num = (int)Math.Ceiling(Math.Sqrt(int_0));
										int num2 = (int)Math.Ceiling((double)int_0 / (double)num);
										foundationLayout.Nx = num;
										foundationLayout.Ny = num2;
										double num3 = (double)(-(num - 1)) / 2.0;
										double num4 = (double)(-(num2 - 1)) / 2.0;
										for (int i = 0; i < num2; i++)
										{
											for (int j = 0; j < num; j++)
											{
												foundationLayout.PileCoordinates.Add((num3 + (double)j, num4 + (double)i));
											}
										}
										while (foundationLayout.PileCoordinates.Count > int_0)
										{
											double num5 = -1.0;
											int index = 0;
											for (int k = 0; k < foundationLayout.PileCoordinates.Count; k++)
											{
												(double, double) tuple = foundationLayout.PileCoordinates[k];
												double num6 = tuple.Item1 * tuple.Item1 + tuple.Item2 * tuple.Item2;
												if (num6 > num5)
												{
													num5 = num6;
													index = k;
												}
											}
											foundationLayout.PileCoordinates.RemoveAt(index);
										}
										double num7 = foundationLayout.PileCoordinates.Average(((double X, double Y) p) => p.X);
										double num8 = foundationLayout.PileCoordinates.Average(((double X, double Y) p) => p.Y);
										if (Math.Abs(num7) > 0.01 || Math.Abs(num8) > 0.01)
										{
											for (int num9 = 0; num9 < foundationLayout.PileCoordinates.Count; num9++)
											{
												foundationLayout.PileCoordinates[num9] = (Math.Round(foundationLayout.PileCoordinates[num9].X - num7, 4), Math.Round(foundationLayout.PileCoordinates[num9].Y - num8, 4));
											}
										}
										break;
									}
									case 2:
										foundationLayout.Nx = 2;
										foundationLayout.Ny = 1;
										foundationLayout.PileCoordinates.Add((-0.5, 0.0));
										foundationLayout.PileCoordinates.Add((0.5, 0.0));
										break;
									case 7:
										foundationLayout.Nx = 3;
										foundationLayout.Ny = 3;
										foundationLayout.PileCoordinates.Add((-0.5, -1.0));
										foundationLayout.PileCoordinates.Add((0.5, -1.0));
										foundationLayout.PileCoordinates.Add((-1.0, 0.0));
										foundationLayout.PileCoordinates.Add((0.0, 0.0));
										foundationLayout.PileCoordinates.Add((1.0, 0.0));
										foundationLayout.PileCoordinates.Add((-0.5, 1.0));
										foundationLayout.PileCoordinates.Add((0.5, 1.0));
										break;
									}
									return foundationLayout;
								}
								foundationLayout.Nx = 2;
								foundationLayout.Ny = 3;
								foundationLayout.PileCoordinates.Add((-0.5, 1.0));
								foundationLayout.PileCoordinates.Add((-0.5, 0.0));
								foundationLayout.PileCoordinates.Add((-0.5, -1.0));
								foundationLayout.PileCoordinates.Add((0.5, 0.0));
								return foundationLayout;
							}
							foundationLayout.Nx = 2;
							foundationLayout.Ny = 2;
							foundationLayout.PileCoordinates.Add((-0.5, 0.5));
							foundationLayout.PileCoordinates.Add((-0.5, -0.5));
							foundationLayout.PileCoordinates.Add((0.5, -0.5));
							return foundationLayout;
						}
						foundationLayout.Nx = 2;
						foundationLayout.Ny = 2;
						foundationLayout.PileCoordinates.Add((-1.0 / (2.0 * Math.Sqrt(3.0)), 0.5));
						foundationLayout.PileCoordinates.Add((-1.0 / (2.0 * Math.Sqrt(3.0)), -0.5));
						foundationLayout.PileCoordinates.Add((1.0 / Math.Sqrt(3.0), 0.0));
						return foundationLayout;
					}
					foundationLayout.Nx = 3;
					foundationLayout.Ny = 1;
					foundationLayout.PileCoordinates.Add((-1.0, 0.0));
					foundationLayout.PileCoordinates.Add((0.0, 0.0));
					foundationLayout.PileCoordinates.Add((1.0, 0.0));
					return foundationLayout;
				}
				foundationLayout.Nx = 1;
				foundationLayout.Ny = 3;
				foundationLayout.PileCoordinates.Add((0.0, 1.0));
				foundationLayout.PileCoordinates.Add((0.0, 0.0));
				foundationLayout.PileCoordinates.Add((0.0, -1.0));
				return foundationLayout;
			}
			foundationLayout.Nx = 2;
			foundationLayout.Ny = 1;
			foundationLayout.PileCoordinates.Add((-0.5, 0.0));
			foundationLayout.PileCoordinates.Add((0.5, 0.0));
			return foundationLayout;
		}
		foundationLayout.Nx = 1;
		foundationLayout.Ny = 2;
		foundationLayout.PileCoordinates.Add((0.0, 0.5));
		foundationLayout.PileCoordinates.Add((0.0, -0.5));
		return foundationLayout;
	}

	public static List<PileSegmentResult> HBb9ADcF1Gu(PileInfo pileInfo_0, List<SoilLayer> list_0, List<SptDataPoint> list_1, out PileBearingCapacity pileBearingCapacity_0)
	{
		pileBearingCapacity_0 = new PileBearingCapacity
		{
			Qb = 0.0,
			QbForce = 0.0,
			QfForce = 0.0,
			Pvl = 0.0
		};
		List<PileSegmentResult> list = new List<PileSegmentResult>();
		if (list_0 == null || list_0.Count == 0)
		{
			return list;
		}
		_ = pileInfo_0.Diameter / 1000.0;
		double length = pileInfo_0.Length;
		double area = pileInfo_0.Area;
		double perimeter = pileInfo_0.Perimeter;
		double etaFactor = pileInfo_0.EtaFactor;
		int num = (int)Math.Round(pileInfo_0.TopElevation);
		int fTODF6crLCT = num + (int)Math.Round(length);
		int val = ((list_1 != null && list_1.Count > 0) ? ((int)Math.Ceiling(list_1.Max((SptDataPoint s) => s.Depth))) : (fTODF6crLCT + 2));
		int num2 = Math.Max(fTODF6crLCT + 2, val);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int num3 = 0; num3 <= num2; num3++)
		{
			double a = ((list_1 != null && list_1.Count >= 2) ? cGZ9AvTVn8Q(list_1, num3) : q4P9AbLQnc7(list_0, num3));
			dictionary[num3] = (int)Math.Round(a);
		}
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		for (int num4 = 0; num4 <= num2; num4++)
		{
			int num5 = ((!dictionary.ContainsKey(num4 - 1)) ? dictionary[num4] : dictionary[num4 - 1]);
			int num6 = dictionary[num4];
			int num7 = ((!dictionary.ContainsKey(num4 + 1)) ? dictionary[num4] : dictionary[num4 + 1]);
			dictionary2[num4] = (int)Math.Round((double)(num5 + num6 + num7) / 3.0);
		}
		double num8 = 0.0;
		int num9 = num2 - num;
		for (int num10 = 0; num10 < num9; num10++)
		{
			int num11 = num + num10 + 1;
			double num12 = 1.0;
			double num13 = 0.0;
			SoilLayer soilLayer = list_0.Last();
			int layerIndex = list_0.Count;
			for (int num14 = 0; num14 < list_0.Count; num14++)
			{
				double num15 = num13 + list_0[num14].Thickness;
				if ((double)num11 < num13 || !((double)num11 < num15 + 0.01))
				{
					num13 += list_0[num14].Thickness;
					continue;
				}
				soilLayer = list_0[num14];
				layerIndex = num14 + 1;
				break;
			}
			int num16 = (dictionary.ContainsKey(num11) ? dictionary[num11] : 0);
			int num17 = ((!dictionary2.ContainsKey(num11)) ? num16 : dictionary2[num11]);
			double num18 = 0.0;
			double num19 = ((soilLayer.Cu <= 0.0) ? ((double)num16 * 6.25) : soilLayer.Cu);
			if (!soilLayer.IsCohesive)
			{
				switch (pileInfo_0.Type)
				{
				case PileType.CocDaoTha:
					num18 = Math.Round(Math.Min(1.5 * (double)num16, 75.0));
					break;
				case PileType.CocDongEp:
					num18 = Math.Round(Math.Min(2.0 * (double)num16, 100.0));
					break;
				case PileType.CocNhoi:
					num18 = Math.Round(Math.Min(3.3 * (double)num16, 165.0));
					break;
				case PileType.CocKhoan:
					num18 = Math.Round(Math.Min(2.5 * (double)num16, 125.0));
					break;
				case PileType.CocVit:
					num18 = Math.Round(Math.Min(2.0 * (double)num16, 100.0));
					break;
				}
			}
			else
			{
				switch (pileInfo_0.Type)
				{
				case PileType.CocDaoTha:
					num18 = Math.Round(Math.Min(0.4 * num19, 50.0));
					break;
				case PileType.CocDongEp:
					num18 = Math.Round(Math.Min(0.8 * num19, 100.0));
					break;
				case PileType.CocNhoi:
					num18 = Math.Round(Math.Min(num19, 100.0));
					break;
				case PileType.CocKhoan:
					num18 = Math.Round(Math.Min(num19, 125.0));
					break;
				case PileType.CocVit:
					num18 = Math.Round(Math.Min(0.5 * num19, 62.5));
					break;
				}
			}
			num8 += num18 * num12 * perimeter;
			double num20 = ((soilLayer.Cu <= 0.0) ? ((double)num17 * 6.25) : soilLayer.Cu);
			double num21 = 0.0;
			switch (pileInfo_0.Type)
			{
			case PileType.CocDaoTha:
				num21 = ((!soilLayer.IsCohesive) ? 0.0 : (6.0 * num20));
				num21 = Math.Min(num21, 10000.0);
				break;
			case PileType.CocDongEp:
				num21 = ((!soilLayer.IsCohesive) ? (300.0 * etaFactor * (double)num17) : (6.0 * num20));
				num21 = Math.Min(num21, 18000.0);
				break;
			case PileType.CocNhoi:
				num21 = ((!soilLayer.IsCohesive) ? ((double)(120 * num17)) : (6.0 * num20));
				num21 = Math.Min(num21, 7500.0);
				break;
			case PileType.CocKhoan:
				num21 = 150 * num17;
				num21 = Math.Min(num21, 9000.0);
				break;
			case PileType.CocVit:
				num21 = 150.0 * etaFactor * (double)num17;
				num21 = Math.Min(num21, 9000.0 * etaFactor);
				break;
			}
			double num22 = num21 * area;
			double value = num22 + num8;
			list.Add(new PileSegmentResult
			{
				Depth = num11,
				LayerIndex = layerIndex,
				SoilTypeName = soilLayer.Type.ToString(),
				IsCohesive = soilLayer.IsCohesive,
				N_tb = num17,
				Li = num12,
				Qb = Math.Round(num21, 0),
				RkbCum = Math.Round(num22, 0),
				Fi = num18,
				RkfCum = Math.Round(num8, 0),
				RkCum = Math.Round(value, 0),
				Remark = ((num11 == num + 1) ? "▼ Đỉnh cọc" : ((num11 != fTODF6crLCT) ? "" : "▲ Mũi cọc"))
			});
		}
		PileSegmentResult pileSegmentResult = list.FirstOrDefault((PileSegmentResult r) => (int)r.Depth == fTODF6crLCT);
		if (pileSegmentResult == null)
		{
			if (list.Count > 0)
			{
				PileSegmentResult pileSegmentResult2 = list.Last();
				pileBearingCapacity_0.Qb = pileSegmentResult2.Qb;
				pileBearingCapacity_0.QbForce = pileSegmentResult2.RkbCum;
				pileBearingCapacity_0.QfForce = pileSegmentResult2.RkfCum;
				pileBearingCapacity_0.Rk = pileSegmentResult2.RkCum;
			}
		}
		else
		{
			pileBearingCapacity_0.Qb = pileSegmentResult.Qb;
			pileBearingCapacity_0.QbForce = pileSegmentResult.RkbCum;
			pileBearingCapacity_0.QfForce = pileSegmentResult.RkfCum;
			pileBearingCapacity_0.Rk = pileSegmentResult.RkCum;
		}
		return list;
	}

	private static double q4P9AbLQnc7(List<SoilLayer> list_0, double double_11)
	{
		double num = 0.0;
		foreach (SoilLayer item in list_0)
		{
			double num2 = num + item.Thickness;
			if (double_11 < num || !(double_11 < num2))
			{
				num += item.Thickness;
				continue;
			}
			return item.SPT;
		}
		return list_0.Last().SPT;
	}

	public static double cGZ9AvTVn8Q(List<SptDataPoint> list_0, double double_11)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return 0.0;
		}
		List<SptDataPoint> list = list_0.OrderBy((SptDataPoint p) => p.Depth).ToList();
		if (double_11 > list.First().Depth)
		{
			if (double_11 < list.Last().Depth)
			{
				for (int num = 0; num < list.Count - 1; num++)
				{
					if (!(double_11 < list[num].Depth) && double_11 <= list[num + 1].Depth)
					{
						double num2 = list[num + 1].Depth - list[num].Depth;
						if (num2 >= 0.001)
						{
							double num3 = (double_11 - list[num].Depth) / num2;
							return list[num].SptValue + num3 * (list[num + 1].SptValue - list[num].SptValue);
						}
						return list[num].SptValue;
					}
				}
				return list.Last().SptValue;
			}
			return list.Last().SptValue;
		}
		return list.First().SptValue;
	}

	private static double gly9ABbPvyw(List<SptDataPoint> list_0, double double_11, double double_12)
	{
		double num = double_11 + double_12;
		double num2 = double_11 - 4.0 * double_12;
		if (!(num2 >= 0.0))
		{
			num2 = 0.0;
		}
		int num3 = 10;
		double num4 = (num - num2) / 10.0;
		double num5 = 0.0;
		for (int i = 0; i <= num3; i++)
		{
			double double_13 = num2 + (double)i * num4;
			num5 += cGZ9AvTVn8Q(list_0, double_13);
		}
		return num5 / (double)(num3 + 1);
	}

	static PileDesignCalculator()
	{
		aXu9AheZZHw = new double[11]
		{
			3.0, 4.0, 5.0, 7.0, 10.0, 15.0, 20.0, 25.0, 30.0, 35.0,
			40.0
		};
		fwn9Aw0uLKi = new double[7] { 0.0, 0.1, 0.2, 0.3, 0.4, 0.5, 0.6 };
		qiB9AQ3bJhM = new double[7][]
		{
			new double[11]
			{
				7500.0, 8300.0, 8800.0, 9700.0, 10500.0, 11700.0, 12600.0, 13400.0, 14200.0, 15000.0,
				15800.0
			},
			new double[11]
			{
				4000.0, 5100.0, 6200.0, 6900.0, 7300.0, 7500.0, 8500.0, 9000.0, 9500.0, 10000.0,
				10500.0
			},
			new double[11]
			{
				3000.0, 3800.0, 4000.0, 4300.0, 5000.0, 5600.0, 6200.0, 6800.0, 7400.0, 8000.0,
				8600.0
			},
			new double[11]
			{
				2000.0, 2500.0, 2800.0, 3300.0, 3500.0, 4000.0, 4500.0, 5200.0, 5600.0, 6000.0,
				6400.0
			},
			new double[11]
			{
				1200.0, 1600.0, 2000.0, 2200.0, 2600.0, 2900.0, 3200.0, 3500.0, 3800.0, 4100.0,
				4400.0
			},
			new double[11]
			{
				1100.0, 1250.0, 1300.0, 1400.0, 1500.0, 1650.0, 1800.0, 1950.0, 2100.0, 2250.0,
				2400.0
			},
			new double[11]
			{
				600.0, 700.0, 800.0, 850.0, 900.0, 1000.0, 1100.0, 1200.0, 1300.0, 1400.0,
				1500.0
			}
		};
		UtU9A6H4pik = new double[11]
		{
			7500.0, 8300.0, 8800.0, 9700.0, 10500.0, 11700.0, 12600.0, 13400.0, 14200.0, 15000.0,
			15800.0
		};
		fi39ArSpTka = new double[11]
		{
			6600.0, 6800.0, 7000.0, 7300.0, 7700.0, 8200.0, 8500.0, 9000.0, 9500.0, 10000.0,
			10500.0
		};
		nJv9AXkTW1D = new double[11]
		{
			3000.0, 3800.0, 4000.0, 4300.0, 5000.0, 5600.0, 6200.0, 6800.0, 7400.0, 8000.0,
			8600.0
		};
		lO09A0oaII2 = new double[11]
		{
			3100.0, 3200.0, 3400.0, 3700.0, 4000.0, 4400.0, 4800.0, 5200.0, 5600.0, 6000.0,
			6400.0
		};
		rwl9A2rN4ZS = new double[11]
		{
			2000.0, 2100.0, 2200.0, 2400.0, 2600.0, 2900.0, 3200.0, 3500.0, 3800.0, 4100.0,
			4400.0
		};
		vKB9AfotJ1w = new double[14]
		{
			1.0, 2.0, 3.0, 4.0, 5.0, 6.0, 8.0, 10.0, 15.0, 20.0,
			25.0, 30.0, 35.0, 40.0
		};
		zvZ9AI0LJWw = new double[9] { 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9, 1.0 };
		SIm9AyAs59M = new double[9][]
		{
			new double[14]
			{
				35.0, 42.0, 48.0, 53.0, 56.0, 58.0, 62.0, 65.0, 72.0, 79.0,
				86.0, 93.0, 100.0, 107.0
			},
			new double[14]
			{
				23.0, 30.0, 35.0, 38.0, 40.0, 42.0, 44.0, 46.0, 51.0, 56.0,
				61.0, 66.0, 70.0, 74.0
			},
			new double[14]
			{
				15.0, 21.0, 25.0, 27.0, 29.0, 31.0, 33.0, 34.0, 38.0, 41.0,
				44.0, 47.0, 50.0, 53.0
			},
			new double[14]
			{
				12.0, 17.0, 20.0, 22.0, 24.0, 25.0, 26.0, 27.0, 28.0, 30.0,
				32.0, 34.0, 36.0, 38.0
			},
			new double[14]
			{
				8.0, 12.0, 14.0, 16.0, 17.0, 18.0, 19.0, 19.0, 20.0, 20.0,
				20.0, 21.0, 22.0, 23.0
			},
			new double[14]
			{
				4.0, 7.0, 8.0, 9.0, 10.0, 10.0, 10.0, 10.0, 11.0, 12.0,
				12.0, 12.0, 13.0, 14.0
			},
			new double[14]
			{
				4.0, 5.0, 7.0, 8.0, 8.0, 8.0, 8.0, 8.0, 8.0, 8.0,
				8.0, 9.0, 9.0, 10.0
			},
			new double[14]
			{
				3.0, 4.0, 6.0, 7.0, 7.0, 7.0, 7.0, 7.0, 7.0, 7.0,
				7.0, 8.0, 8.0, 9.0
			},
			new double[14]
			{
				2.0, 4.0, 5.0, 5.0, 6.0, 6.0, 6.0, 6.0, 6.0, 6.0,
				6.0, 7.0, 7.0, 8.0
			}
		};
	}

	[CompilerGenerated]
	internal static double jjf9AGcOoCT(string string_0, double double_11, double double_12)
	{
		if (string.IsNullOrEmpty(string_0) || !string_0.Contains("D"))
		{
			return 0.0;
		}
		try
		{
			string[] array = string_0.Split('a');
			int num = int.Parse(array[0].Replace("D", ""));
			int num2 = ((array.Length <= 1) ? 150 : int.Parse(array[1]));
			double num3 = (double)(num * num) / 162.0;
			int num4 = (int)Math.Ceiling(double_12 / ((double)num2 / 1000.0)) + 1;
			double num5 = double_11 + 0.5;
			return (double)num4 * num5 * num3;
		}
		catch
		{
			return 0.0;
		}
	}

	internal static bool PR6efX6HKXxeZtYnb1PT()
	{
		return lTXftS6HahixEQB9WwIo == null;
	}
}
