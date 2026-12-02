using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine;

public static class SlendernessCalculator
{
	private static object Lqmp2x6gc6RJc0iejqkR;

	public static double m8PNln2MHWK(DiscretizedSection discretizedSection_0, string string_0)
	{
		double[] array = ((!(string_0 == "x")) ? discretizedSection_0.Cx : discretizedSection_0.Cy);
		double[] array2 = ((!(string_0 == "x")) ? discretizedSection_0.CIy : discretizedSection_0.CIx);
		double num = 0.0;
		for (int i = 0; i < discretizedSection_0.Ca.Length; i++)
		{
			num += discretizedSection_0.Ca[i] * array[i] * array[i];
		}
		if (array2 != null && array2.Length == discretizedSection_0.Ca.Length)
		{
			for (int j = 0; j < array2.Length; j++)
			{
				num += array2[j];
			}
		}
		return num;
	}

	public static SlendernessResult nOgNlsYKmOg(DiscretizedSection discretizedSection_0, ConcreteMaterial concreteMaterial_0, double double_0, double double_1, double double_2, string string_0 = "x", double double_3 = 2.0, double double_4 = 200000.0)
	{
		double[] array = ((!(string_0 == "x")) ? discretizedSection_0.Cx : discretizedSection_0.Cy);
		double num = m8PNln2MHWK(discretizedSection_0, string_0);
		double[] second = ((!(string_0 == "x")) ? discretizedSection_0.Sx : discretizedSection_0.Sy);
		double num2 = discretizedSection_0.Sa.Zip(second, (double sa, double l) => sa * l * l).Sum();
		double ag = discretizedSection_0.Ag;
		List<(double, double)> list = discretizedSection_0.Outlines?.SelectMany((List<(double X, double Y)> o) => o).ToList();
		double num4;
		if (list == null || list.Count <= 0)
		{
			double num3 = ((array.Length == 0) ? 0.0 : array.Max((double l) => Math.Abs(l)));
			num4 = 2.0 * num3;
		}
		else
		{
			num4 = ((string_0 == "x") ? (list.Max(((double X, double Y) p) => p.Y) - list.Min(((double X, double Y) p) => p.Y)) : (list.Max(((double X, double Y) p) => p.X) - list.Min(((double X, double Y) p) => p.X)));
		}
		double num5 = ((ag <= 0.0) ? 0.0 : Math.Sqrt(num / ag));
		bool flag;
		double num6;
		if (flag = double_2 > 0.0)
		{
			num6 = ((num5 <= 0.0) ? double.PositiveInfinity : (double_2 / num5));
		}
		else
		{
			num6 = double.NaN;
		}
		double num7 = ((double_0 >= 0.0) ? 0.0 : Math.Abs(double_0));
		SlendernessResult slendernessResult = new SlendernessResult
		{
			I = num,
			Is = num2,
			H = num4,
			RadI = num5,
			Lam = num6,
			PhiL = Math.Min(Math.Max(double_3, 1.0), 2.0),
			Eta = 1.0,
			Ncr = double.PositiveInfinity,
			D = 0.0,
			E0 = 0.0,
			Needed = (flag && num6 > 14.0),
			Note = ""
		};
		if (!flag)
		{
			slendernessResult.Note = "chưa khai báo chiều dài tính toán l0 → không đánh giá được độ mảnh";
			return slendernessResult;
		}
		if (!(num7 <= 0.0))
		{
			if (num6 > 14.0)
			{
				double num8 = Math.Abs(double_1) / num7;
				double num9 = ((num4 <= 0.0) ? 0.15 : Math.Min(Math.Max(num8 / num4, 0.15), 1.5));
				double_3 = Math.Min(Math.Max(double_3, 1.0), 2.0);
				double num10 = 0.15 / (double_3 * (0.3 + num9));
				double num11 = num10 * concreteMaterial_0.Eb * num + 0.7 * double_4 * num2;
				double num12 = 9.869604401089358 * num11 / (double_2 * double_2);
				slendernessResult.E0 = num8;
				slendernessResult.DeltaE = num9;
				slendernessResult.PhiL = double_3;
				slendernessResult.Kb = num10;
				slendernessResult.D = num11;
				slendernessResult.Ncr = num12;
				if (num7 < num12)
				{
					slendernessResult.Eta = 1.0 / (1.0 - num7 / num12);
					slendernessResult.Note = $"l0/i = {num6:F1} > 14 → có xét uốn dọc";
					return slendernessResult;
				}
				slendernessResult.Eta = double.PositiveInfinity;
				slendernessResult.Note = $"N = {num7 / 1000.0:F0} kN ≥ Ncr = {num12 / 1000.0:F0} kN → cấu kiện mất ổn định";
				return slendernessResult;
			}
			slendernessResult.Note = $"l0/i = {num6:F1} ≤ 14 → không cần xét uốn dọc";
			return slendernessResult;
		}
		slendernessResult.Note = "lực dọc kéo hoặc bằng 0 → không xét uốn dọc";
		return slendernessResult;
	}

	public static double sdWNlHQ5hLq(double double_0, double double_1)
	{
		return Math.Max(Math.Max(double_0 / 600.0, double_1 / 30.0), 10.0);
	}

	internal static bool rJ3QRE6gTXZXO4mQV2nQ()
	{
		return Lqmp2x6gc6RJc0iejqkR == null;
	}
}
