using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

internal static class ColumnCapacityCalculator
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public double HO5vsQ6ANWi;

		public double CgTvs6pPhss;

		public double mlJvsrqF9Y9;

		public double nUsvsXsKvcO;

		public double ObZvs0DZxaO;

		public double HgKvs2QqVGk;

		public int fwvvsfmKq9n;

		private static _003C_003Ec__DisplayClass9_0 bv8cGrIVvmeuLnCYjQF5;

		internal double me9vshMrwLs(int nBr, double dBr, int sStep)
		{
			double num = Math.PI * dBr * dBr / 4.0;
			double num2 = (double)nBr * num * HO5vsQ6ANWi / (double)sStep;
			double val = Math.Sqrt(CgTvs6pPhss / Math.Max(1E-06, 0.75 * num2));
			double num3 = Math.Max(mlJvsrqF9Y9, Math.Min(2.0 * mlJvsrqF9Y9, val));
			double num4 = Math.Max(nUsvsXsKvcO, Math.Min(ObZvs0DZxaO, CgTvs6pPhss / num3 / 1000.0));
			double num5 = ((num2 < HgKvs2QqVGk) ? 0.0 : (0.75 * num2 * num3 / 1000.0));
			return num4 + num5;
		}

		internal bool Y0lvsw3vXJS((int branches, double diam, int sSupport, int sSpan) c)
		{
			return c.branches >= fwvvsfmKq9n;
		}

		internal static bool xFYf7sIVBvN0D5Nrs8nF()
		{
			return bv8cGrIVvmeuLnCYjQF5 == null;
		}
	}

	public static List<RebarBarPoint> ImUmj0XqUO0(RectColumnSection rectColumnSection_0, bool bool_0)
	{
		List<RebarBarPoint> list = new List<RebarBarPoint>();
		double singleBarArea = rectColumnSection_0.SingleBarArea;
		double num = rectColumnSection_0.Cover + rectColumnSection_0.BarDiameter / 2.0;
		_ = rectColumnSection_0.Cx / 2.0;
		_ = rectColumnSection_0.Cy / 2.0;
		if (!bool_0)
		{
			double cx = rectColumnSection_0.Cx;
			double cy = rectColumnSection_0.Cy;
			int nx = rectColumnSection_0.Nx;
			int ny = rectColumnSection_0.Ny;
			for (int i = 0; i < nx; i++)
			{
				double num2 = ((nx > 1) ? (num + (double)i * (cx - 2.0 * num) / (double)(nx - 1)) : (cx / 2.0));
				double di = num2;
				double yi = cx / 2.0 - num2;
				if (i == 0 || i == nx - 1)
				{
					for (int j = 0; j < ny; j++)
					{
						double xi = ((ny > 1) ? (0.0 - cy / 2.0 + num + (double)j * (cy - 2.0 * num) / (double)(ny - 1)) : 0.0);
						list.Add(new RebarBarPoint
						{
							Di = di,
							Yi = yi,
							Xi = xi,
							Area = singleBarArea
						});
					}
				}
				else
				{
					double xi2 = 0.0 - cy / 2.0 + num;
					double xi3 = cy / 2.0 - num;
					list.Add(new RebarBarPoint
					{
						Di = di,
						Yi = yi,
						Xi = xi2,
						Area = singleBarArea
					});
					list.Add(new RebarBarPoint
					{
						Di = di,
						Yi = yi,
						Xi = xi3,
						Area = singleBarArea
					});
				}
			}
		}
		else
		{
			double cy2 = rectColumnSection_0.Cy;
			double cx2 = rectColumnSection_0.Cx;
			int ny2 = rectColumnSection_0.Ny;
			int nx2 = rectColumnSection_0.Nx;
			for (int k = 0; k < ny2; k++)
			{
				double num3 = ((ny2 > 1) ? (num + (double)k * (cy2 - 2.0 * num) / (double)(ny2 - 1)) : (cy2 / 2.0));
				double di2 = num3;
				double yi2 = cy2 / 2.0 - num3;
				if (k == 0 || k == ny2 - 1)
				{
					for (int l = 0; l < nx2; l++)
					{
						double xi4 = ((nx2 > 1) ? (0.0 - cx2 / 2.0 + num + (double)l * (cx2 - 2.0 * num) / (double)(nx2 - 1)) : 0.0);
						list.Add(new RebarBarPoint
						{
							Di = di2,
							Yi = yi2,
							Xi = xi4,
							Area = singleBarArea
						});
					}
				}
				else
				{
					double xi5 = 0.0 - cx2 / 2.0 + num;
					double xi6 = cx2 / 2.0 - num;
					list.Add(new RebarBarPoint
					{
						Di = di2,
						Yi = yi2,
						Xi = xi5,
						Area = singleBarArea
					});
					list.Add(new RebarBarPoint
					{
						Di = di2,
						Yi = yi2,
						Xi = xi6,
						Area = singleBarArea
					});
				}
			}
		}
		return list;
	}

	public static (double, double) imRmj2X1qyd(double double_0, List<RebarBarPoint> list_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7)
	{
		double num = ((!(double_0 > 0.0)) ? 0.0 : Math.Min(double_4 * double_0, double_3));
		double num2 = double_1 * double_2 * num;
		double num3 = double_1 * double_2 * num * (double_3 / 2.0 - num / 2.0);
		double num4 = 0.0;
		double num5 = 0.0;
		foreach (RebarBarPoint item3 in list_0)
		{
			double num6 = ((!(Math.Abs(double_0) >= 1E-06)) ? (-0.0035) : (0.0035 * (double_0 - item3.Di) / double_0));
			double val = double_5 * num6;
			val = Math.Max(0.0 - double_6, Math.Min(double_7, val));
			num4 += val * item3.Area;
			num5 += val * item3.Area * item3.Yi;
		}
		double item = (num2 + num4) / 1000.0;
		double item2 = Math.Abs(num3 + num5) / 1000000.0;
		return (item, item2);
	}

	public static List<InteractionCurvePoint> wG6mjfblYxh(RectColumnSection rectColumnSection_0, bool bool_0)
	{
		return ColumnInteractionSurface.Get(rectColumnSection_0).FJ9mjO970vf(bool_0 ? 1 : 0, (!bool_0) ? 1 : 0);
	}

	public static double TcfmjIEh5ot(List<InteractionCurvePoint> list_0, double double_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return 0.0;
		}
		double num = list_0.Max((InteractionCurvePoint p) => p.N_kN);
		double num2 = list_0.Min((InteractionCurvePoint p) => p.N_kN);
		if (!(double_0 <= num + 0.001) || !(double_0 >= num2 - 0.001))
		{
			return 0.0;
		}
		double num3 = 0.0;
		for (int num4 = 0; num4 < list_0.Count - 1; num4++)
		{
			double n_kN = list_0[num4].N_kN;
			double m_kNm = list_0[num4].M_kNm;
			double n_kN2 = list_0[num4 + 1].N_kN;
			double m_kNm2 = list_0[num4 + 1].M_kNm;
			if ((!(double_0 > n_kN) && !(double_0 < n_kN2)) || (!(double_0 < n_kN) && double_0 <= n_kN2))
			{
				if (Math.Abs(n_kN - n_kN2) >= 1E-06)
				{
					double val = m_kNm + (m_kNm2 - m_kNm) * (double_0 - n_kN) / (n_kN2 - n_kN);
					num3 = Math.Max(num3, val);
				}
				else
				{
					num3 = Math.Max(num3, Math.Max(m_kNm, m_kNm2));
				}
			}
		}
		return num3;
	}

	public static List<InteractionCurvePoint> fwOmjyPP9iy(List<InteractionCurvePoint> list_0, List<InteractionCurvePoint> list_1, double double_0, double double_1, double double_2, double double_3 = 1.5)
	{
		if (!(list_0 is ColumnInteractionSurface.V4V7fVvsIZDXsK6pYsgJ v4V7fVvsIZDXsK6pYsgJ))
		{
			List<InteractionCurvePoint> list = new List<InteractionCurvePoint>();
			if (list_0 == null || list_0.Count == 0 || list_1 == null || list_1.Count == 0)
			{
				return list;
			}
			if (double_2 >= 1E-06)
			{
				double num = Math.Abs(double_0 / double_2);
				double num2 = Math.Abs(double_1 / double_2);
				{
					foreach (InteractionCurvePoint item in list_0)
					{
						double n_kN = item.N_kN;
						double m_kNm = item.M_kNm;
						double num3 = TcfmjIEh5ot(list_1, n_kN);
						double m_kNm2 = 0.0;
						if (!(m_kNm <= 1E-06) && num3 > 1E-06)
						{
							double x = num / m_kNm;
							double x2 = num2 / num3;
							m_kNm2 = Math.Pow(Math.Pow(x, double_3) + Math.Pow(x2, double_3), -1.0 / double_3);
						}
						list.Add(new InteractionCurvePoint
						{
							N_kN = n_kN,
							M_kNm = m_kNm2
						});
					}
					return list;
				}
			}
			{
				foreach (InteractionCurvePoint item2 in list_0)
				{
					list.Add(new InteractionCurvePoint
					{
						N_kN = item2.N_kN,
						M_kNm = item2.M_kNm
					});
				}
				return list;
			}
		}
		return v4V7fVvsIZDXsK6pYsgJ.SurfaceModel.FJ9mjO970vf(double_0, double_1);
	}

	public static double C7ymjSxXpWF(List<InteractionCurvePoint> list_0, double double_0, double double_1)
	{
		if (list_0 == null || list_0.Count < 2)
		{
			return 0.0;
		}
		if (Math.Abs(double_1) >= 1E-06 || !(Math.Abs(double_0) < 1E-06))
		{
			double num = Math.Sqrt(double_0 * double_0 + double_1 * double_1);
			if (num >= 1E-06)
			{
				double num2 = double_1 / num;
				double num3 = double_0 / num;
				double num4 = 0.0;
				for (int i = 0; i < list_0.Count - 1; i++)
				{
					double m_kNm = list_0[i].M_kNm;
					double n_kN = list_0[i].N_kN;
					double m_kNm2 = list_0[i + 1].M_kNm;
					double n_kN2 = list_0[i + 1].N_kN;
					double num5 = m_kNm2 - m_kNm;
					double num6 = n_kN2 - n_kN;
					double num7 = num5 * num3 - num6 * num2;
					if (Math.Abs(num7) >= 1E-12)
					{
						double num8 = (n_kN * num2 - m_kNm * num3) / num7;
						double num9 = ((!(Math.Abs(num2) <= 1E-06)) ? ((m_kNm + num8 * num5) / num2) : ((n_kN + num8 * num6) / num3));
						if (num9 > 1E-06 && num8 >= -1E-06 && num8 <= 1.000001)
						{
							num4 = Math.Max(num4, num9);
						}
					}
				}
				InteractionCurvePoint interactionCurvePoint2 = list_0.Last();
				InteractionCurvePoint interactionCurvePoint3 = list_0.First();
				double num10 = interactionCurvePoint3.M_kNm - interactionCurvePoint2.M_kNm;
				double num11 = interactionCurvePoint3.N_kN - interactionCurvePoint2.N_kN;
				double num12 = num10 * num3 - num11 * num2;
				if (!(Math.Abs(num12) <= 1E-12))
				{
					double num13 = (interactionCurvePoint2.N_kN * num2 - interactionCurvePoint2.M_kNm * num3) / num12;
					double num14 = ((Math.Abs(num2) <= 1E-06) ? ((interactionCurvePoint2.N_kN + num13 * num11) / num3) : ((interactionCurvePoint2.M_kNm + num13 * num10) / num2));
					if (num14 > 1E-06 && num13 >= -1E-06 && num13 <= 1.000001)
					{
						num4 = Math.Max(num4, num14);
					}
				}
				if (!(num4 <= 0.0))
				{
					return num4 / num;
				}
				return 0.0;
			}
			return 99.0;
		}
		return 99.0;
	}

	public static double ESUmjWSM7a3(List<RebarBarPoint> list_0)
	{
		double num = 0.0;
		foreach (RebarBarPoint item in list_0)
		{
			num += item.Area * item.Yi * item.Yi;
		}
		return num;
	}

	public static ColumnCheckResult NVFmj8w4jIp(RectColumnSection rectColumnSection_0, ColumnComboForce columnComboForce_0, IEnumerable<double> ienumerable_0 = null, IEnumerable<(int, int)> ienumerable_1 = null)
	{
		List<InteractionCurvePoint> list_ = wG6mjfblYxh(rectColumnSection_0, bool_0: true);
		List<InteractionCurvePoint> list_2 = wG6mjfblYxh(rectColumnSection_0, bool_0: false);
		return d5umj5y594B(rectColumnSection_0, columnComboForce_0, list_, list_2, ienumerable_0, ienumerable_1);
	}

	public static ColumnCheckResult d5umj5y594B(RectColumnSection rectColumnSection_0, ColumnComboForce columnComboForce_0, List<InteractionCurvePoint> list_0, List<InteractionCurvePoint> list_1, IEnumerable<double> ienumerable_0 = null, IEnumerable<(int, int)> ienumerable_1 = null)
	{
		_003C_003Ec__DisplayClass9_0 CS_0024_003C_003E8__locals26 = new _003C_003Ec__DisplayClass9_0();
		ColumnInteractionSurface.Validate(rectColumnSection_0);
		if (new double[8] { columnComboForce_0.P_kN, columnComboForce_0.M22_kNm, columnComboForce_0.M33_kNm, columnComboForce_0.Ratio_ML_X, columnComboForce_0.Ratio_ML_Y, rectColumnSection_0.ColumnHeight, rectColumnSection_0.PsiX, rectColumnSection_0.PsiY }.Any((double v) => double.IsNaN(v) || double.IsInfinity(v)) || rectColumnSection_0.ColumnHeight <= 0.0 || rectColumnSection_0.PsiX <= 0.0 || rectColumnSection_0.PsiY <= 0.0 || columnComboForce_0.Ratio_ML_X < 0.0 || !(columnComboForce_0.Ratio_ML_Y >= 0.0))
		{
			return new ColumnCheckResult
			{
				Combo = columnComboForce_0.Combo,
				Station = columnComboForce_0.Station,
				FS = 0.0,
				CalculationIssue = "Nội lực, chiều dài tính toán hoặc tỷ lệ tải dài hạn không hợp lệ."
			};
		}
		ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(rectColumnSection_0.ConcreteGrade);
		RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(rectColumnSection_0.RebarGrade);
		double value = concrete.Rb * rectColumnSection_0.GammaB;
		double eb = concrete.Eb;
		double es = b05F6bjIu0jYBC0XB7u3.Es;
		double num = 0.0 - columnComboForce_0.P_kN;
		double num2 = Math.Abs(columnComboForce_0.M22_kNm);
		double num3 = Math.Abs(columnComboForce_0.M33_kNm);
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		double ncr_x = 0.0;
		double dx_val = 0.0;
		double num7 = 0.0;
		double num8 = 0.0;
		double num9 = 0.0;
		double ncr_y = 0.0;
		double dy_val = 0.0;
		double kb_x = 0.11;
		double kb_y = 0.11;
		double value2 = 0.0;
		double value3 = 0.0;
		double value4 = 0.0;
		double value5 = 0.0;
		double num10 = Math.Max(1.0, rectColumnSection_0.CustomPhiLValue);
		double num11 = ((!rectColumnSection_0.UseCustomPhiL) ? Math.Min(2.0, 1.0 + columnComboForce_0.Ratio_ML_X) : Math.Min(num10, 1.0 + (num10 - 1.0) * columnComboForce_0.Ratio_ML_X));
		double num12 = ((!rectColumnSection_0.UseCustomPhiL) ? Math.Min(2.0, 1.0 + columnComboForce_0.Ratio_ML_Y) : Math.Min(num10, 1.0 + (num10 - 1.0) * columnComboForce_0.Ratio_ML_Y));
		string text = "";
		double num13 = rectColumnSection_0.PsiX * rectColumnSection_0.ColumnHeight;
		double num14 = rectColumnSection_0.Cy / Math.Sqrt(12.0);
		double num15 = ((num14 <= 0.0) ? 0.0 : (num13 / num14));
		double num16 = rectColumnSection_0.PsiY * rectColumnSection_0.ColumnHeight;
		double num17 = rectColumnSection_0.Cx / Math.Sqrt(12.0);
		double num18 = ((num17 <= 0.0) ? 0.0 : (num16 / num17));
		double num19 = num2;
		double num20 = 1.0;
		if (!(num <= 0.001))
		{
			double num21 = num13;
			double num22 = rectColumnSection_0.Cx * Math.Pow(rectColumnSection_0.Cy, 3.0) / 12.0;
			value2 = num22 / 1000000.0;
			double num23 = ESUmjWSM7a3(ImUmj0XqUO0(rectColumnSection_0, bool_0: true));
			value4 = num23 / 1000000.0;
			num4 = num2 * 1000000.0 / (num * 1000.0);
			num5 = Math.Max(rectColumnSection_0.ColumnHeight / 600.0, rectColumnSection_0.Cy / 30.0);
			num5 = Math.Max(num5, 10.0);
			num6 = Math.Max(num4, num5);
			double num24 = num11;
			double num25 = num6 / rectColumnSection_0.Cy;
			if (!(num25 >= 0.15))
			{
				num25 = 0.15;
			}
			if (!(num25 <= 1.5))
			{
				num25 = 1.5;
			}
			double num26 = (kb_x = 0.15 / (num24 * (0.3 + num25)));
			double num27 = 0.7;
			double num28 = num26 * eb * num22 + num27 * es * num23;
			dx_val = num28 / 1000000000.0;
			double num29 = 9.869604401089358 * num28 / (num21 * num21) / 1000.0;
			ncr_x = num29;
			if (num >= num29)
			{
				text = "Không đạt ổn định: N ≥ Ncr,x; không áp dụng hệ số khuếch đại.";
				num20 = 1.0;
			}
			else
			{
				num20 = 1.0 / (1.0 - num / num29);
				num20 = Math.Max(1.0, num20);
			}
			num19 = num * num20 * num6 / 1000.0;
		}
		double num30 = num3;
		double num31 = 1.0;
		if (!(num <= 0.001))
		{
			double num32 = num16;
			double num33 = rectColumnSection_0.Cy * Math.Pow(rectColumnSection_0.Cx, 3.0) / 12.0;
			value3 = num33 / 1000000.0;
			double num34 = ESUmjWSM7a3(ImUmj0XqUO0(rectColumnSection_0, bool_0: false));
			value5 = num34 / 1000000.0;
			num7 = num3 * 1000000.0 / (num * 1000.0);
			num8 = Math.Max(rectColumnSection_0.ColumnHeight / 600.0, rectColumnSection_0.Cx / 30.0);
			num8 = Math.Max(num8, 10.0);
			num9 = Math.Max(num7, num8);
			double num35 = num12;
			double num36 = num9 / rectColumnSection_0.Cx;
			if (!(num36 >= 0.15))
			{
				num36 = 0.15;
			}
			if (!(num36 <= 1.5))
			{
				num36 = 1.5;
			}
			double num37 = (kb_y = 0.15 / (num35 * (0.3 + num36)));
			double num38 = 0.7;
			double num39 = num37 * eb * num33 + num38 * es * num34;
			dy_val = num39 / 1000000000.0;
			double num40 = 9.869604401089358 * num39 / (num32 * num32) / 1000.0;
			ncr_y = num40;
			if (num >= num40)
			{
				text = text + ((text.Length <= 0) ? "" : " ") + "Không đạt ổn định: N ≥ Ncr,y; không áp dụng hệ số khuếch đại.";
				num31 = 1.0;
			}
			else
			{
				num31 = 1.0 / (1.0 - num / num40);
				num31 = Math.Max(1.0, num31);
			}
			num30 = num * num31 * num9 / 1000.0;
		}
		double num41 = Math.Sqrt(num19 * num19 + num30 * num30);
		double value6 = 0.0;
		if (!(num41 <= 1E-06))
		{
			double x = ((rectColumnSection_0.Cy <= 0.0) ? 0.0 : (num19 / rectColumnSection_0.Cy));
			value6 = Math.Atan2((rectColumnSection_0.Cx <= 0.0) ? 0.0 : (num30 / rectColumnSection_0.Cx), x) * 180.0 / Math.PI;
		}
		double num42 = ((text.Length != 0) ? 0.0 : ColumnInteractionSurface.Get(rectColumnSection_0).Factor(num, num19, num30));
		double num43 = Math.Abs(columnComboForce_0.V2_kN);
		double num44 = Math.Abs(columnComboForce_0.V3_kN);
		double num45 = Math.Max(num43, num44);
		double num46;
		double num47;
		if (num43 <= num44 + 1E-06)
		{
			if (num44 <= num43 + 1E-06)
			{
				num46 = Math.Min(rectColumnSection_0.Cx, rectColumnSection_0.Cy);
				num47 = Math.Max(rectColumnSection_0.Cx, rectColumnSection_0.Cy);
			}
			else
			{
				num46 = rectColumnSection_0.Cx;
				num47 = rectColumnSection_0.Cy;
			}
		}
		else
		{
			num46 = rectColumnSection_0.Cy;
			num47 = rectColumnSection_0.Cx;
		}
		CS_0024_003C_003E8__locals26.mlJvsrqF9Y9 = Math.Max(100.0, num47 - rectColumnSection_0.Cover - rectColumnSection_0.BarDiameter / 2.0);
		RebarProperties b05F6bjIu0jYBC0XB7u4 = MaterialPropertyTables.yBfjIkkTI0I(rectColumnSection_0.StirrupGrade);
		CS_0024_003C_003E8__locals26.HO5vsQ6ANWi = ((b05F6bjIu0jYBC0XB7u4.Rsw <= 0.0) ? 170.0 : b05F6bjIu0jYBC0XB7u4.Rsw);
		double gammaB = rectColumnSection_0.GammaB;
		double num48 = concrete.Rb * gammaB;
		double num49 = concrete.Rbt * gammaB;
		double num50 = 1.0 - 0.01 * num48;
		double num51 = 0.315 * num50 * num48 * num46 * CS_0024_003C_003E8__locals26.mlJvsrqF9Y9 / 1000.0;
		bool flag = num45 <= num51;
		double num52 = Math.Min(0.5, 0.1 * (Math.Max(0.0, num * 1000.0) / (num49 * num46 * CS_0024_003C_003E8__locals26.mlJvsrqF9Y9)));
		CS_0024_003C_003E8__locals26.CgTvs6pPhss = 1.5 * num49 * (1.0 + num52) * num46 * CS_0024_003C_003E8__locals26.mlJvsrqF9Y9 * CS_0024_003C_003E8__locals26.mlJvsrqF9Y9;
		CS_0024_003C_003E8__locals26.nUsvsXsKvcO = 0.5 * num49 * (1.0 + num52) * num46 * CS_0024_003C_003E8__locals26.mlJvsrqF9Y9 / 1000.0;
		CS_0024_003C_003E8__locals26.ObZvs0DZxaO = 2.5 * num49 * num46 * CS_0024_003C_003E8__locals26.mlJvsrqF9Y9 / 1000.0;
		double value7 = Math.Max(CS_0024_003C_003E8__locals26.nUsvsXsKvcO, Math.Min(CS_0024_003C_003E8__locals26.ObZvs0DZxaO, 0.75 * num49 * (1.0 + num52) * num46 * CS_0024_003C_003E8__locals26.mlJvsrqF9Y9 / 1000.0));
		CS_0024_003C_003E8__locals26.fwvvsfmKq9n = ((Math.Min(rectColumnSection_0.Cx, rectColumnSection_0.Cy) < 400.0) ? 2 : 4);
		CS_0024_003C_003E8__locals26.HgKvs2QqVGk = 0.25 * num49 * num46;
		List<double> list = ((ienumerable_0 != null && ienumerable_0.Any()) ? (from d in ienumerable_0.Where((double d) => d >= 4.0).Distinct()
			orderby d
			select d).ToList() : new List<double> { 8.0, 10.0 });
		List<(int, int)> list2 = ((ienumerable_1 != null && ienumerable_1.Any()) ? ienumerable_1.Where(((int sSup, int sSpan) s) => s.sSup > 0 && s.sSpan > 0).Distinct().ToList() : new List<(int, int)>
		{
			(100, 200),
			(100, 150),
			(120, 200),
			(150, 200),
			(100, 100),
			(150, 150)
		});
		int[] array = ((CS_0024_003C_003E8__locals26.fwvvsfmKq9n <= 2) ? new int[3] { 2, 4, 6 } : new int[3] { 4, 6, 8 });
		List<(int, double, int, int)> list3 = new List<(int, double, int, int)>();
		int[] array2 = array;
		foreach (int item in array2)
		{
			foreach (double item2 in list)
			{
				foreach (var item3 in list2)
				{
					list3.Add((item, item2, item3.Item1, item3.Item2));
				}
			}
		}
		list3 = list3.OrderBy(((int branches, double diam, int sSupport, int sSpan) c) => (double)c.branches * c.diam * c.diam / (double)c.sSpan).ThenBy(((int branches, double diam, int sSupport, int sSpan) c) => c.branches).ThenBy(((int branches, double diam, int sSupport, int sSpan) c) => c.diam)
			.ToList();
		int num54 = CS_0024_003C_003E8__locals26.fwvvsfmKq9n;
		double num55 = list.First();
		int num56 = list2.First().Item1;
		int num57 = list2.First().Item2;
		bool flag2 = false;
		if (num45 > 1E-06)
		{
			foreach (var item4 in list3)
			{
				if (item4.Item1 >= CS_0024_003C_003E8__locals26.fwvvsfmKq9n)
				{
					double num58 = CS_0024_003C_003E8__locals26.me9vshMrwLs(item4.Item1, item4.Item2, item4.Item3);
					double num59 = CS_0024_003C_003E8__locals26.me9vshMrwLs(item4.Item1, item4.Item2, item4.Item4);
					if (num45 <= num58 && !(num45 > num59))
					{
						num54 = item4.Item1;
						num55 = item4.Item2;
						num56 = item4.Item3;
						num57 = item4.Item4;
						flag2 = true;
						break;
					}
				}
			}
		}
		else
		{
			(int, double, int, int) tuple = list3.FirstOrDefault(((int branches, double diam, int sSupport, int sSpan) c) => c.branches >= CS_0024_003C_003E8__locals26.fwvvsfmKq9n);
			if (tuple.Item1 >= CS_0024_003C_003E8__locals26.fwvvsfmKq9n)
			{
				(num54, num55, num56, num57) = tuple;
			}
			flag2 = true;
		}
		if (!flag2 && list3.Count > 0)
		{
			(num54, num55, num56, num57) = list3.Last();
		}
		double num60 = CS_0024_003C_003E8__locals26.me9vshMrwLs(num54, num55, num56);
		double num61 = CS_0024_003C_003E8__locals26.me9vshMrwLs(num54, num55, num57);
		bool flag3 = num45 <= num60;
		bool flag4 = num45 <= num61;
		string stirrupRecommendation = ((num45 > 1E-06) ? $"Đai đề xuất {num54} nhánh d{num55:F0} a{num56}/{num57} (V={num45:F1} kN)" : $"Cấu tạo {num54} nhánh d{num55:F0} a{num56}/{num57} (V=0.0 kN)");
		string stirrupAsw = $"{num54}d{num55:F0} a{num56}/{num57}";
		ObservableCollection<CheckResult> observableCollection = new ObservableCollection<CheckResult>();
		bool flag5 = string.IsNullOrEmpty(text) && !double.IsNaN(num42) && !double.IsInfinity(num42) && num42 >= 1.0;
		double num62 = Math.Round((num42 <= 0.0) ? 99.0 : (1.0 / num42), 2);
		if (flag5 || !(num62 <= 1.0))
		{
			if (flag5 && num62 > 1.0)
			{
				num62 = 1.0;
			}
		}
		else
		{
			num62 = 1.01;
		}
		observableCollection.Add(new CheckResult
		{
			Label = "Nén uốn xiên không gian ULS",
			Formula = "FS ≥ 1.0 (Mô hình biến dạng phi tuyến N-Mx-My)",
			Substituted = $"FS={num42:F2} (N={num:F0} kN; Mx*={num19:F1} kNm; My*={num30:F1} kNm)",
			Value = num62,
			Limit = 1.0,
			Operator = "<=",
			Unit = "-"
		});
		observableCollection.Add(new CheckResult
		{
			Label = "Độ mảnh phương X (trục 3)",
			Formula = "λ_x = L0x / rx ≤ [λ] = 120 (Mục 8.1 TCVN)",
			Substituted = ((num15 > 120.0001) ? $"λ_x = {num13:F0} / {num14:F1} = {num15:F1} > 120 (KHÔNG ĐẠT)" : $"λ_x = {num13:F0} / {num14:F1} = {num15:F1} ≤ 120"),
			Value = Math.Round(num15, 1),
			Limit = 120.0,
			Operator = "<=",
			Unit = "-"
		});
		observableCollection.Add(new CheckResult
		{
			Label = "Độ mảnh phương Y (trục 2)",
			Formula = "λ_y = L0y / ry ≤ [λ] = 120 (Mục 8.1 TCVN)",
			Substituted = ((num18 > 120.0001) ? $"λ_y = {num16:F0} / {num17:F1} = {num18:F1} > 120 (KHÔNG ĐẠT)" : $"λ_y = {num16:F0} / {num17:F1} = {num18:F1} ≤ 120"),
			Value = Math.Round(num18, 1),
			Limit = 120.0,
			Operator = "<=",
			Unit = "-"
		});
		double value8 = TcfmjIEh5ot(list_0, num);
		observableCollection.Add(new CheckResult
		{
			Label = "Kháng uốn trục phụ M2 (uốn quanh Cy)",
			Formula = "Mx* ≤ Mux(N)",
			Substituted = $"Mx*={num19:F1} kNm ≤ Mux={value8:F1} kNm (tại N={num:F0} kN)",
			Value = Math.Round(num19, 1),
			Limit = Math.Round(value8, 1),
			Operator = "<=",
			Unit = "kNm"
		});
		double value9 = TcfmjIEh5ot(list_1, num);
		observableCollection.Add(new CheckResult
		{
			Label = "Kháng uốn trục chính M3 (uốn quanh Cx)",
			Formula = "My* ≤ Muy(N)",
			Substituted = $"My*={num30:F1} kNm ≤ Muy={value9:F1} kNm (tại N={num:F0} kN)",
			Value = Math.Round(num30, 1),
			Limit = Math.Round(value9, 1),
			Operator = "<=",
			Unit = "kNm"
		});
		observableCollection.Add(new CheckResult
		{
			Label = "Cắt dải nén nghiêng bê tông",
			Formula = "V_max ≤ 0.3·φw1·φb1·Rb·b·h0 (Mục 8.1.3.1)",
			Substituted = ((!flag) ? $"V={num45:F1} kN > Qb,max={num51:F1} kN => CẦN TĂNG TIẾT DIỆN" : $"V={num45:F1} kN ≤ Qb,max={num51:F1} kN (Rb={num48:F1} MPa, b={num46:F0}, h0={CS_0024_003C_003E8__locals26.mlJvsrqF9Y9:F0})"),
			Value = Math.Round(num45, 1),
			Limit = Math.Round(num51, 1),
			Operator = "<=",
			Unit = "kN"
		});
		observableCollection.Add(new CheckResult
		{
			Label = "Cắt cột vùng GỐI (2 đầu cột)",
			Formula = "V_max ≤ Qb(N) + Qsw (Mục 8.1.3 TCVN 5574:2018)",
			Substituted = ((!flag3) ? $"V={num45:F1} kN > Vcap={num60:F1} kN => Tăng lên {Math.Max(4, num54)}nh d{Math.Max(10.0, num55):F0} a{num56}" : $"V={num45:F1} kN ≤ Vcap={num60:F1} kN (Qb={value7:F1} kN, {num54}nh d{num55:F0} a{num56})"),
			Value = Math.Round(num45, 1),
			Limit = Math.Round(num60, 1),
			Operator = "<=",
			Unit = "kN"
		});
		observableCollection.Add(new CheckResult
		{
			Label = "Cắt cột vùng NHỊP (thân cột)",
			Formula = "V_max ≤ Qb(N) + Qsw (Mục 8.1.3 TCVN 5574:2018)",
			Substituted = ((!flag4) ? $"V={num45:F1} kN > Vcap={num61:F1} kN => Dày đai nhịp a150 hoặc tăng 4 nhánh" : $"V={num45:F1} kN ≤ Vcap={num61:F1} kN (Qb={value7:F1} kN, {num54}nh d{num55:F0} a{num57})"),
			Value = Math.Round(num45, 1),
			Limit = Math.Round(num61, 1),
			Operator = "<=",
			Unit = "kN"
		});
		observableCollection.Add(new CheckResult
		{
			Label = "Hàm lượng cốt thép dọc toàn phần",
			Formula = "0.40% ≤ μ = Ast/(b·h) ≤ 4.00%",
			Substituted = $"μ={rectColumnSection_0.SteelRatio:F2}% (Ast={rectColumnSection_0.TotalSteelArea / 100.0:F2} cm², b·h={rectColumnSection_0.Cx:F0}x{rectColumnSection_0.Cy:F0} mm)",
			Value = Math.Round(rectColumnSection_0.SteelRatio, 2),
			Limit = 4.0,
			Operator = "<=",
			Unit = "%"
		});
		return new ColumnCheckResult
		{
			Combo = columnComboForce_0.Combo,
			Station = columnComboForce_0.Station,
			Nz = Math.Round(num, 1),
			Mx_star = Math.Round(num19, 1),
			My_star = Math.Round(num30, 1),
			Mxy_star = Math.Round(num41, 1),
			Eta_y = num20,
			Eta_x = num31,
			Theta = Math.Round(value6, 1),
			FS = num42,
			CalculationIssue = text,
			HasCalcSnapshot = true,
			CalcConcreteGrade = rectColumnSection_0.ConcreteGrade,
			CalcRebarGrade = rectColumnSection_0.RebarGrade,
			CalcStirrupGrade = rectColumnSection_0.StirrupGrade,
			CalcGammaB = rectColumnSection_0.GammaB,
			CalcCover = rectColumnSection_0.Cover,
			CalcPsiX = rectColumnSection_0.PsiX,
			CalcPsiY = rectColumnSection_0.PsiY,
			CalcUseCustomPhiL = rectColumnSection_0.UseCustomPhiL,
			CalcPhiL_X = num11,
			CalcPhiL_Y = num12,
			CalculationInputsSummary = $"{rectColumnSection_0.ConcreteGrade}; Rb tra bảng = {concrete.Rb:F3} MPa; γb = {rectColumnSection_0.GammaB:F3}; Rb dùng tính = {value:F3} MPa.\n{rectColumnSection_0.RebarGrade}; c = {rectColumnSection_0.Cover:F1} mm đến ngoài thép dọc; a = c + Ø/2 = {rectColumnSection_0.Cover + rectColumnSection_0.BarDiameter / 2.0:F1} mm đến tim thép.",
			VDemand_kN = Math.Round(num45, 1),
			QbMax_kN = Math.Round(num51, 1),
			PassWebCrush = flag,
			QbN_kN = Math.Round(value7, 1),
			VCapSupport_kN = Math.Round(num60, 1),
			PassShearSupport = flag3,
			VCapSpan_kN = Math.Round(num61, 1),
			PassShearSpan = flag4,
			StirrupBranches = num54,
			StirrupDiameter = num55,
			StirrupSpacingSupport = num56,
			StirrupSpacingSpan = num57,
			StirrupRecommendation = stirrupRecommendation,
			StirrupAsw = stirrupAsw,
			Checklist = observableCollection,
			Mx_orig = Math.Round(num2, 1),
			My_orig = Math.Round(num3, 1),
			E1x = Math.Round(num4, 1),
			E0y_rand = Math.Round(num5, 1),
			E0x = Math.Round(num6, 1),
			Lambda_x = Math.Round(num15, 1),
			Ix_radius = Math.Round(num14, 1),
			Ncr_x = ncr_x,
			Dx_val = dx_val,
			L0x = Math.Round(num13, 0),
			Kb_x = kb_x,
			RatioML_x = columnComboForce_0.Ratio_ML_X,
			Ib_x = Math.Round(value2, 1),
			Is_x = Math.Round(value4, 1),
			E1y = Math.Round(num7, 1),
			E0x_rand = Math.Round(num8, 1),
			E0y = Math.Round(num9, 1),
			Lambda_y = Math.Round(num18, 1),
			Iy_radius = Math.Round(num17, 1),
			Ncr_y = ncr_y,
			Dy_val = dy_val,
			L0y = Math.Round(num16, 0),
			Kb_y = kb_y,
			RatioML_y = columnComboForce_0.Ratio_ML_Y,
			Ib_y = Math.Round(value3, 1),
			Is_y = Math.Round(value5, 1)
		};
	}

	public static double bfLmjuoDIVl(List<InteractionCurvePoint> list_0, List<InteractionCurvePoint> list_1, double double_0, double double_1, double double_2, double double_3 = 1.5)
	{
		if (!(list_0 is ColumnInteractionSurface.V4V7fVvsIZDXsK6pYsgJ v4V7fVvsIZDXsK6pYsgJ))
		{
			if (Math.Abs(double_1) >= 1E-06 || !(Math.Abs(double_2) < 1E-06) || !(Math.Abs(double_0) < 1E-06))
			{
				double num = Math.Min(list_0.Max((InteractionCurvePoint p) => p.N_kN), list_1.Max((InteractionCurvePoint p) => p.N_kN));
				double num2 = Math.Max(list_0.Min((InteractionCurvePoint p) => p.N_kN), list_1.Min((InteractionCurvePoint p) => p.N_kN));
				if (!(double_0 <= num) || !(double_0 >= num2))
				{
					return 0.0;
				}
				double_1 = Math.Abs(double_1);
				double_2 = Math.Abs(double_2);
				if (double_1 >= 1E-06 || !(double_2 < 1E-06))
				{
					double num3 = 0.0;
					double num4 = 100.0;
					double num5 = TcfmjIEh5ot(list_0, num4 * double_0);
					double num6 = TcfmjIEh5ot(list_1, num4 * double_0);
					double num7 = (((!(double_1 <= 1E-06) && !(num5 > 1E-06)) || (!(double_2 <= 1E-06) && num6 <= 1E-06)) ? double.PositiveInfinity : 0.0);
					if (!(num5 <= 1E-06))
					{
						num7 += Math.Pow(num4 * double_1 / num5, double_3);
					}
					if (!(num6 <= 1E-06))
					{
						num7 += Math.Pow(num4 * double_2 / num6, double_3);
					}
					if (num7 > 1.0 || (num5 <= 1E-06 && !(num6 > 1E-06)))
					{
						for (int num8 = 0; num8 < 40; num8++)
						{
							double num9 = (num3 + num4) / 2.0;
							double num10 = num9 * double_0;
							if (!(num10 <= num) || !(num10 >= num2))
							{
								num4 = num9;
								continue;
							}
							double num11 = TcfmjIEh5ot(list_0, num10);
							double num12 = TcfmjIEh5ot(list_1, num10);
							if ((double_1 <= 1E-06 || num11 > 1E-06) && (double_2 <= 1E-06 || !(num12 <= 1E-06)))
							{
								double num13 = 0.0;
								if (!(num11 <= 1E-06))
								{
									num13 += Math.Pow(num9 * double_1 / num11, double_3);
								}
								if (!(num12 <= 1E-06))
								{
									num13 += Math.Pow(num9 * double_2 / num12, double_3);
								}
								if (num13 <= 1.0)
								{
									num3 = num9;
								}
								else
								{
									num4 = num9;
								}
							}
							else
							{
								num4 = num9;
							}
						}
						return num3;
					}
					return 99.0;
				}
				return Math.Min(99.0, (double_0 <= 0.0) ? (num2 / double_0) : (num / double_0));
			}
			return 99.0;
		}
		return v4V7fVvsIZDXsK6pYsgJ.SurfaceModel.Factor(double_0, double_1, double_2);
	}
}
