using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

internal static class CircularColumnCalculator
{
	public static List<CircularRebarBarPoint> MIkmU0DKC9B(CircularColumnSection circularColumnSection_0)
	{
		List<CircularRebarBarPoint> list = new List<CircularRebarBarPoint>();
		double singleBarArea = circularColumnSection_0.SingleBarArea;
		double rs_circle = circularColumnSection_0.Rs_circle;
		int barCount = circularColumnSection_0.BarCount;
		for (int i = 0; i < barCount; i++)
		{
			double num = Math.PI * 2.0 * (double)i / (double)barCount;
			double di = rs_circle * Math.Cos(num);
			list.Add(new CircularRebarBarPoint
			{
				Theta = num,
				Di = di,
				Area = singleBarArea
			});
		}
		return list;
	}

	public static (double, double) gU1mU2wooCW(double double_0, double double_1, List<CircularRebarBarPoint> list_0, double double_2, double double_3, double double_4, double double_5)
	{
		double num = 2.0 * double_1;
		double num2 = Math.Min(0.85 * double_0, num);
		double num3 = double_1 - num2;
		double num4 = num / 600.0;
		double num5 = 0.0;
		double num6 = 0.0;
		for (int i = 1; i <= 600; i++)
		{
			double num7 = 0.0 - double_1 + ((double)i - 0.5) * num4;
			double num8 = double_1 * double_1 - num7 * num7;
			if (!(num8 >= 0.0))
			{
				num8 = 0.0;
			}
			double num9 = 2.0 * Math.Sqrt(num8) * num4;
			if (!(num7 < num3))
			{
				num5 += double_2 * num9;
				num6 += double_2 * num9 * num7;
			}
		}
		double num10 = 0.0;
		double num11 = 0.0;
		foreach (CircularRebarBarPoint item3 in list_0)
		{
			double di = item3.Di;
			double num12 = ((!(double_0 >= 1E-06)) ? (-1.0) : (0.0035 * (double_0 - double_1 + di) / double_0));
			double num13 = double_3 * num12;
			double num14 = ((!(num13 <= 0.0)) ? Math.Min(num13, double_5) : Math.Max(num13, 0.0 - double_4));
			double num15 = ((di < num3) ? 0.0 : double_2);
			double num16 = (num14 - num15) * item3.Area;
			double num17 = (num14 - num15) * item3.Area * di;
			num10 += num16;
			num11 += num17;
		}
		double item = num5 + num10;
		double item2 = Math.Abs(num6 + num11);
		return (item, item2);
	}

	public static List<InteractionCurvePoint> GjymUfLLiu3(CircularColumnSection circularColumnSection_0)
	{
		ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(circularColumnSection_0.ConcreteGrade);
		RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(circularColumnSection_0.RebarGrade);
		double num = concrete.Rb * circularColumnSection_0.GammaB;
		double rs = b05F6bjIu0jYBC0XB7u3.Rs;
		double rsc = b05F6bjIu0jYBC0XB7u3.Rsc;
		double es = b05F6bjIu0jYBC0XB7u3.Es;
		double r = circularColumnSection_0.R;
		double d = circularColumnSection_0.D;
		List<CircularRebarBarPoint> list_ = MIkmU0DKC9B(circularColumnSection_0);
		double num2 = 0.001 * d;
		double x = 500.0 * d / num2;
		List<InteractionCurvePoint> list = new List<InteractionCurvePoint>();
		for (int i = 0; i < 301; i++)
		{
			var (num3, num4) = gU1mU2wooCW(num2 * Math.Pow(x, (double)i / 300.0), r, list_, num, es, rs, rsc);
			list.Add(new InteractionCurvePoint
			{
				N_kN = num3 / 1000.0,
				M_kNm = num4 / 1000000.0
			});
		}
		double ag = circularColumnSection_0.Ag;
		double totalSteelArea = circularColumnSection_0.TotalSteelArea;
		double num5 = num * (ag - totalSteelArea) + rsc * totalSteelArea;
		double num6 = (0.0 - rs) * totalSteelArea;
		list.Sort((InteractionCurvePoint a, InteractionCurvePoint b) => b.N_kN.CompareTo(a.N_kN));
		List<InteractionCurvePoint> list2 = new List<InteractionCurvePoint>();
		list2.Add(new InteractionCurvePoint
		{
			N_kN = num5 / 1000.0,
			M_kNm = 0.0
		});
		list2.AddRange(list);
		list2.Add(new InteractionCurvePoint
		{
			N_kN = num6 / 1000.0,
			M_kNm = 0.0
		});
		return list2;
	}

	public static double JC8mUIYSLYl(List<InteractionCurvePoint> list_0, double double_0, double double_1)
	{
		if (list_0 == null || list_0.Count < 2)
		{
			return 0.0;
		}
		double num = Math.Abs(double_1);
		if (num >= 1E-06 || !(Math.Abs(double_0) < 1E-06))
		{
			double num2 = Math.Sqrt(double_0 * double_0 + num * num);
			if (num2 >= 1E-06)
			{
				double num3 = num / num2;
				double num4 = double_0 / num2;
				double num5 = 0.0;
				for (int i = 0; i < list_0.Count - 1; i++)
				{
					double m_kNm = list_0[i].M_kNm;
					double n_kN = list_0[i].N_kN;
					double m_kNm2 = list_0[i + 1].M_kNm;
					double n_kN2 = list_0[i + 1].N_kN;
					double num6 = m_kNm2 - m_kNm;
					double num7 = n_kN2 - n_kN;
					double num8 = num6 * num4 - num7 * num3;
					if (Math.Abs(num8) >= 1E-12)
					{
						double num9 = (n_kN * num3 - m_kNm * num4) / num8;
						double num10 = ((!(Math.Abs(num3) <= 1E-06)) ? ((m_kNm + num9 * num6) / num3) : ((n_kN + num9 * num7) / num4));
						if (num10 > 1E-06 && num9 >= -1E-06 && num9 <= 1.000001)
						{
							num5 = Math.Max(num5, num10);
						}
					}
				}
				InteractionCurvePoint interactionCurvePoint2 = list_0.Last();
				InteractionCurvePoint interactionCurvePoint3 = list_0.First();
				double num11 = interactionCurvePoint3.M_kNm - interactionCurvePoint2.M_kNm;
				double num12 = interactionCurvePoint3.N_kN - interactionCurvePoint2.N_kN;
				double num13 = num11 * num4 - num12 * num3;
				if (!(Math.Abs(num13) <= 1E-12))
				{
					double num14 = (interactionCurvePoint2.N_kN * num3 - interactionCurvePoint2.M_kNm * num4) / num13;
					double num15 = ((Math.Abs(num3) <= 1E-06) ? ((interactionCurvePoint2.N_kN + num14 * num12) / num4) : ((interactionCurvePoint2.M_kNm + num14 * num11) / num3));
					if (num15 > 1E-06 && num14 >= -1E-06 && num14 <= 1.000001)
					{
						num5 = Math.Max(num5, num15);
					}
				}
				return Math.Round(Math.Min((num5 <= 0.0) ? 0.0 : (num5 / num2), 20.0), 3);
			}
			return 20.0;
		}
		return 20.0;
	}

	public static CircularColumnCheckItem JPGmUyfGsGf(CircularColumnSection circularColumnSection_0, CircularColumnComboForce circularColumnComboForce_0, List<InteractionCurvePoint> list_0 = null)
	{
		ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(circularColumnSection_0.ConcreteGrade);
		RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(circularColumnSection_0.RebarGrade);
		_ = concrete.Rb;
		_ = circularColumnSection_0.GammaB;
		double eb = concrete.Eb;
		double es = b05F6bjIu0jYBC0XB7u3.Es;
		double d = circularColumnSection_0.D;
		_ = circularColumnSection_0.R;
		double num = 0.0 - circularColumnComboForce_0.P_kN;
		double num2 = Math.Abs(circularColumnComboForce_0.M22_kNm);
		double num3 = Math.Abs(circularColumnComboForce_0.M33_kNm);
		double num4 = num2;
		double num5 = num3;
		double value = Math.Sqrt(num4 * num4 + num5 * num5);
		double num6 = Math.Abs(num);
		double num7 = ((num6 <= 1E-06) ? 9999.0 : (num4 * 1000.0 / num6));
		double num8 = ((num6 <= 1E-06) ? 9999.0 : (num5 * 1000.0 / num6));
		double val = Math.Max(circularColumnSection_0.ColumnHeight / 600.0, d / 30.0);
		val = Math.Max(val, 10.0);
		double val2 = Math.Max(circularColumnSection_0.ColumnHeight / 600.0, d / 30.0);
		val2 = Math.Max(val2, 10.0);
		double num9 = Math.Max(num7, val);
		double num10 = Math.Max(num8, val2);
		double num11 = circularColumnSection_0.Psi * circularColumnSection_0.ColumnHeight;
		double num12 = d / 4.0;
		double num13 = num11 / num12;
		double value2 = num11 / num12;
		double num14 = circularColumnComboForce_0.Ratio_ML;
		if (!(num14 <= 1.0))
		{
			num14 = 1.0;
		}
		if (!(num14 >= 0.0))
		{
			num14 = 0.0;
		}
		double num15 = (circularColumnSection_0.UseCustomPhiL ? circularColumnSection_0.CustomPhiLValue : (1.0 + num14));
		if (!(num15 >= 1.0))
		{
			num15 = 1.0;
		}
		if (!(num15 <= 2.0))
		{
			num15 = 2.0;
		}
		double num16 = num9 / d;
		double num17 = num10 / d;
		if (!(num16 >= 0.15))
		{
			num16 = 0.15;
		}
		if (!(num16 <= 1.5))
		{
			num16 = 1.5;
		}
		if (!(num17 >= 0.15))
		{
			num17 = 0.15;
		}
		if (!(num17 <= 1.5))
		{
			num17 = 1.5;
		}
		double num18 = 0.15 / (num15 * (0.3 + num16));
		double num19 = 0.15 / (num15 * (0.3 + num17));
		double num20 = Math.PI * Math.Pow(d, 4.0) / 64.0;
		List<CircularRebarBarPoint> list = MIkmU0DKC9B(circularColumnSection_0);
		double num21 = 0.0;
		foreach (CircularRebarBarPoint item in list)
		{
			num21 += item.Area * item.Di * item.Di;
		}
		double num22 = num18 * eb * num20 + 0.7 * es * num21;
		double value3 = num22 / 1000000000.0;
		double num23 = num19 * eb * num20 + 0.7 * es * num21;
		double value4 = num23 / 1000000000.0;
		double num24 = ((num11 <= 0.001) ? 1000000000000.0 : (9.869604401089358 * num22 / (num11 * num11))) / 1000.0;
		double num25 = ((num11 <= 0.001) ? 1000000000000.0 : (9.869604401089358 * num23 / (num11 * num11))) / 1000.0;
		double num26 = ((num6 >= 1E-06 && !(num24 <= num6)) ? (1.0 / (1.0 - num6 / num24)) : 10.0);
		if (!(num26 >= 1.0))
		{
			num26 = 1.0;
		}
		double num27 = ((num6 >= 1E-06 && !(num25 <= num6)) ? (1.0 / (1.0 - num6 / num25)) : 10.0);
		if (!(num27 >= 1.0))
		{
			num27 = 1.0;
		}
		double num28;
		double num29;
		if (num6 <= 1E-06)
		{
			num28 = num4;
			num29 = num5;
		}
		else
		{
			num28 = num6 * num9 * num26 / 1000.0;
			num29 = num6 * num10 * num27 / 1000.0;
		}
		double num30 = num6 * Math.Max(0.02 * d, 20.0) / 1000.0;
		double num31 = Math.Sqrt(num28 * num28 + num29 * num29);
		if (!(num31 >= num30) && num6 > 1E-06)
		{
			num31 = num30;
		}
		if (list_0 == null)
		{
			list_0 = GjymUfLLiu3(circularColumnSection_0);
		}
		double fS = JC8mUIYSLYl(list_0, num, num31);
		double num32;
		if (num13 > 17.0)
		{
			if (num13 > 35.0)
			{
				num32 = ((num13 > 83.0) ? 0.25 : 0.2);
			}
			else
			{
				num32 = 0.15;
			}
		}
		else
		{
			num32 = 0.1;
		}
		if (circularColumnSection_0.SeismicMinRatio && num32 < 1.0)
		{
			num32 = 1.0;
		}
		return new CircularColumnCheckItem
		{
			Combo = circularColumnComboForce_0.Combo,
			Station = circularColumnComboForce_0.Station,
			Nz = Math.Round(num, 1),
			Mx_orig = Math.Round(num4, 1),
			My_orig = Math.Round(num5, 1),
			M_total = Math.Round(value, 1),
			E1y = Math.Round(num7, 1),
			E1x = Math.Round(num8, 1),
			Eay = Math.Round(val, 1),
			Eax = Math.Round(val2, 1),
			E0y = Math.Round(num9, 1),
			E0x = Math.Round(num10, 1),
			LambdaX = Math.Round(num13, 1),
			LambdaY = Math.Round(value2, 1),
			I_radius = Math.Round(num12, 1),
			L0 = Math.Round(num11, 0),
			Kbx = Math.Round(num18, 4),
			Kby = Math.Round(num19, 4),
			RatioML = Math.Round(num14, 3),
			Ib = Math.Round(num20 / 1000000.0, 1),
			Is = Math.Round(num21 / 1000000.0, 1),
			D_stiffness_X = Math.Round(value3, 0),
			D_stiffness_Y = Math.Round(value4, 0),
			NcrX = Math.Round(num24, 0),
			NcrY = Math.Round(num25, 0),
			EtaX = Math.Round(num27, 3),
			EtaY = Math.Round(num26, 3),
			Mx_star = Math.Round(num28, 2),
			My_star = Math.Round(num29, 2),
			Mxy_star = Math.Round(num31, 2),
			FS = fS,
			BarCount = circularColumnSection_0.BarCount,
			BarDiameter = circularColumnSection_0.BarDiameter,
			SectionDisplay = $"D{circularColumnSection_0.D:F0}",
			HeightDisplay = circularColumnSection_0.ColumnHeight,
			SteelRatio = Math.Round(circularColumnSection_0.SteelRatio, 2),
			MinSteelRatioLimit = num32
		};
	}

	public static void M5ymUSQyYE0(CircularColumnSection circularColumnSection_0, List<CircularColumnComboForce> list_0, double double_0 = 1.1, List<double> list_1 = null)
	{
		if (list_1 == null)
		{
			list_1 = new List<double> { 14.0, 16.0, 18.0, 20.0, 22.0, 25.0, 28.0, 32.0 };
		}
		List<int> list = new List<int> { 6, 8, 10, 12, 14, 16, 20, 24, 28, 32 };
		double num = 0.0;
		int barCount = circularColumnSection_0.BarCount;
		double barDiameter = circularColumnSection_0.BarDiameter;
		foreach (double item in list_1)
		{
			foreach (int item2 in list)
			{
				double num2 = (double)item2 * Math.PI * item * item / 4.0;
				double ag = circularColumnSection_0.Ag;
				double num3 = num2 / ag * 100.0;
				double num4 = ((!circularColumnSection_0.SeismicMinRatio) ? 0.2 : 1.0);
				if (num3 < num4 || num3 > 5.0)
				{
					continue;
				}
				CircularColumnSection circularColumnSection_1 = new CircularColumnSection
				{
					D = circularColumnSection_0.D,
					Cover = circularColumnSection_0.Cover,
					StirrupDiameter = circularColumnSection_0.StirrupDiameter,
					SeismicMinRatio = circularColumnSection_0.SeismicMinRatio,
					BarDiameter = item,
					BarCount = item2,
					ColumnHeight = circularColumnSection_0.ColumnHeight,
					Psi = circularColumnSection_0.Psi,
					ConcreteGrade = circularColumnSection_0.ConcreteGrade,
					RebarGrade = circularColumnSection_0.RebarGrade,
					GammaB = circularColumnSection_0.GammaB,
					UseCustomPhiL = circularColumnSection_0.UseCustomPhiL,
					CustomPhiLValue = circularColumnSection_0.CustomPhiLValue
				};
				List<InteractionCurvePoint> list_2 = GjymUfLLiu3(circularColumnSection_1);
				double num5 = double.MaxValue;
				foreach (CircularColumnComboForce item3 in list_0)
				{
					CircularColumnCheckItem circularColumnCheckItem2 = JPGmUyfGsGf(circularColumnSection_1, item3, list_2);
					if (circularColumnCheckItem2.FS < num5)
					{
						num5 = circularColumnCheckItem2.FS;
					}
				}
				if (num5 < double_0)
				{
					if (num5 > num)
					{
						num = num5;
						barCount = item2;
						barDiameter = item;
					}
					continue;
				}
				circularColumnSection_0.BarCount = item2;
				circularColumnSection_0.BarDiameter = item;
				return;
			}
		}
		circularColumnSection_0.BarCount = barCount;
		circularColumnSection_0.BarDiameter = barDiameter;
	}

	public static (double, double, double, double, double, double) eVMmUWDl6E3(CircularColumnSection circularColumnSection_0, List<InteractionCurvePoint> list_0)
	{
		ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(circularColumnSection_0.ConcreteGrade);
		RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(circularColumnSection_0.RebarGrade);
		double num = concrete.Rb * circularColumnSection_0.GammaB;
		double rs = b05F6bjIu0jYBC0XB7u3.Rs;
		double rsc = b05F6bjIu0jYBC0XB7u3.Rsc;
		double es = b05F6bjIu0jYBC0XB7u3.Es;
		_ = circularColumnSection_0.D;
		double r = circularColumnSection_0.R;
		double item = (num * (circularColumnSection_0.Ag - circularColumnSection_0.TotalSteelArea) + rsc * circularColumnSection_0.TotalSteelArea) / 1000.0;
		double item2 = (0.0 - rs) * circularColumnSection_0.TotalSteelArea / 1000.0;
		double d = circularColumnSection_0.D0;
		double num2 = rs / es;
		double item3 = 0.8 / (1.0 + num2 / 0.0035);
		double double_ = d * 0.0035 / (0.0035 + num2);
		List<CircularRebarBarPoint> list_1 = MIkmU0DKC9B(circularColumnSection_0);
		(double, double) tuple = gU1mU2wooCW(double_, r, list_1, num, es, rs, rsc);
		double item4 = tuple.Item1;
		double item5 = tuple.Item2;
		double item6 = item4 / 1000.0;
		double item7 = item5 / 1000000.0;
		double item8 = 0.0;
		if (list_0 != null && list_0.Count > 2)
		{
			for (int i = 0; i < list_0.Count - 1; i++)
			{
				if (!(list_0[i].N_kN * list_0[i + 1].N_kN > 0.0) && Math.Abs(list_0[i + 1].N_kN - list_0[i].N_kN) > 1E-09)
				{
					double num3 = (0.0 - list_0[i].N_kN) / (list_0[i + 1].N_kN - list_0[i].N_kN);
					item8 = list_0[i].M_kNm + num3 * (list_0[i + 1].M_kNm - list_0[i].M_kNm);
					break;
				}
			}
		}
		return (item, item2, item8, item6, item7, item3);
	}

	public static void YmvmU8CoQ8s(CircularColumnSection circularColumnSection_0, List<CircularColumnComboForce> list_0, double double_0, List<int> list_1, double double_1 = 5.0)
	{
		if (!kATmU54ypcO(circularColumnSection_0, list_0, double_0, list_1, double_1, out var int_, out var int_2, out var double_2))
		{
			if (!kATmU54ypcO(circularColumnSection_0, list_0, double_0, list_1, double_1, out int_, out int_2, out double_2, bool_0: true))
			{
				if (int_ > 0 && int_2 > 0)
				{
					circularColumnSection_0.BarDiameter = int_;
					circularColumnSection_0.BarCount = int_2;
				}
			}
			else
			{
				circularColumnSection_0.BarDiameter = int_;
				circularColumnSection_0.BarCount = int_2;
			}
		}
		else
		{
			circularColumnSection_0.BarDiameter = int_;
			circularColumnSection_0.BarCount = int_2;
		}
	}

	private static bool kATmU54ypcO(CircularColumnSection circularColumnSection_0, List<CircularColumnComboForce> list_0, double double_0, List<int> list_1, double double_1, out int int_0, out int int_1, out double double_2, bool bool_0 = false)
	{
		int_0 = 0;
		int_1 = 0;
		double_2 = 0.0;
		if (list_0 == null || list_0.Count == 0 || list_1 == null || list_1.Count == 0)
		{
			return false;
		}
		int num = 0;
		int num2 = 0;
		double num3 = -1.0;
		double barDiameter = circularColumnSection_0.BarDiameter;
		int barCount = circularColumnSection_0.BarCount;
		double cover = circularColumnSection_0.Cover;
		double d = circularColumnSection_0.D;
		foreach (int item in list_1)
		{
			double num4 = d / 2.0 - cover - circularColumnSection_0.StirrupDiameter - (double)item / 2.0;
			int num5 = (int)Math.Floor(Math.PI * 2.0 * num4 / ((double)item + 50.0));
			if (num5 < 6)
			{
				continue;
			}
			int num6 = Math.Min(num5, 40);
			for (int i = 6; i <= num6; i += 2)
			{
				circularColumnSection_0.BarDiameter = item;
				circularColumnSection_0.BarCount = i;
				double steelRatio = circularColumnSection_0.SteelRatio;
				if (!bool_0 && steelRatio > double_1)
				{
					continue;
				}
				double num7 = ((!circularColumnSection_0.SeismicMinRatio) ? 0.5 : 1.0);
				if (!(steelRatio >= num7))
				{
					continue;
				}
				bool flag = true;
				double num8 = double.MaxValue;
				List<InteractionCurvePoint> list_2 = GjymUfLLiu3(circularColumnSection_0);
				foreach (CircularColumnComboForce item2 in list_0)
				{
					CircularColumnCheckItem circularColumnCheckItem2 = JPGmUyfGsGf(circularColumnSection_0, item2, list_2);
					if (!(circularColumnCheckItem2.FS >= num8))
					{
						num8 = circularColumnCheckItem2.FS;
					}
					if (!circularColumnCheckItem2.IsPass || circularColumnCheckItem2.FS < double_0)
					{
						flag = false;
					}
				}
				if (!flag)
				{
					if (num8 > num3)
					{
						num3 = num8;
						num = item;
						num2 = i;
					}
					continue;
				}
				int_0 = item;
				int_1 = i;
				double_2 = num8;
				circularColumnSection_0.BarDiameter = barDiameter;
				circularColumnSection_0.BarCount = barCount;
				return true;
			}
		}
		if (num3 > 0.0)
		{
			int_0 = num;
			int_1 = num2;
			double_2 = num3;
		}
		circularColumnSection_0.BarDiameter = barDiameter;
		circularColumnSection_0.BarCount = barCount;
		return false;
	}
}
