using System;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public static class WallShearCalculator
{
	private static object NqtUUe6gaQFIPa5PScnE;

	public static double MX2NMduWStu(double double_0)
	{
		return Math.Max(1.0, 0.8 * double_0);
	}

	public static double p2uNMpBogDo(double double_0, double double_1)
	{
		return Math.Max(1.0, double_0 - 2.0 * double_1);
	}

	public static double SggNMtbZ7Th(double double_0, double double_1, double double_2, double double_3)
	{
		if (double_0 > 0.0)
		{
			if (!(double_1 > 0.0) || double_2 <= 0.0 || !(double_3 > 0.0))
			{
				return double_0;
			}
			return double_0 + (double_2 / double_3 - 1.0) * double_1;
		}
		return double_0;
	}

	public static WallShearCheckResult Evaluate(double qEdN, double axialN, double bMm, double h0Mm, double grossAreaMm2, double rbMpa, double rbtMpa, double rswMpa, double diaMm, double spacingMm, WallShearDesignSettings settings)
	{
		if (!(bMm > 0.0) || h0Mm <= 0.0 || grossAreaMm2 <= 0.0 || spacingMm <= 0.0 || !(diaMm > 0.0))
		{
			throw new ArgumentOutOfRangeException("Kich thuoc tiet dien va thong so thep ngang phai lon hon 0.");
		}
		if (settings != null)
		{
			double num = Math.Abs(qEdN);
			double num2 = Math.Max(0.0, (0.0 - axialN) / grossAreaMm2);
			double num3 = Math.Max(0.0, axialN / grossAreaMm2);
			double num4 = HJON9V2j6fL(num2, num3, rbMpa, rbtMpa);
			if (rswMpa > 0.0)
			{
				int num5 = Math.Max(0, settings.Faces);
				int num6 = Math.Max(0, settings.LegsPerFace);
				double num7 = (double)(num5 * num6) * Math.PI * diaMm * diaMm / 4.0 / spacingMm;
				double num8 = num4 * settings.PhiB1 * rbMpa * bMm * h0Mm;
				(double, double, double, double) tuple = ax5NMznXcqc(settings, rbtMpa, rswMpa, bMm, h0Mm, num4, num7, num8);
				(double, double, double, double) tuple2 = ax5NMznXcqc(settings, rbtMpa, rswMpa, bMm, h0Mm, num4, 0.0, num8);
				bool flag = num <= tuple2.Item1 + 1E-09;
				double num9 = 0.25 * rbtMpa * bMm / rswMpa;
				double requiredAswPerS = (flag ? settings.MinAswPerS : Math.Max(settings.MinAswPerS, num9));
				double num10 = spacingMm - diaMm;
				return new WallShearCheckResult
				{
					QEd = num,
					QConcreteBand = num8,
					QConcreteInclined = tuple.Item3,
					QSteel = tuple.Item4,
					QCapacity = tuple.Item1,
					QCapacityWithoutSteel = tuple2.Item1,
					ConcreteAloneSufficient = flag,
					DCR = ((tuple.Item1 <= 1E-09) ? double.PositiveInfinity : (num / tuple.Item1)),
					C = tuple.Item2,
					PhiN = num4,
					SigmaM = num2,
					SigmaT = num3,
					AswPerS = num7,
					RequiredAswPerS = requiredAswPerS,
					MinimumSteelNote = (flag ? $"Q = {num / 1000.0:F1} kN ≤ khả năng của riêng bê tông {tuple2.Item1 / 1000.0:F1} kN → không bắt buộc cốt ngang theo tính toán" : $"cần cốt ngang theo tính toán → Asw/s ≥ 0,25·Rbt·b/Rsw = {num9:F4} mm²/mm"),
					DiameterPassed = (!(num7 > 0.0) || diaMm + 1E-09 >= settings.DiaMin),
					SpacingPassed = (!(num7 > 0.0) || spacingMm <= settings.SpacingMax + 1E-09),
					SpacingMinPassed = (!(num7 > 0.0) || spacingMm + 1E-09 >= settings.SpacingMin),
					ClearPassed = (!(num7 > 0.0) || num10 + 1E-09 >= settings.ClearMin)
				};
			}
			throw new ArgumentOutOfRangeException("rswMpa", "Rsw phải lớn hơn 0.");
		}
		throw new ArgumentNullException("settings");
	}

	private static (double, double, double, double) ax5NMznXcqc(WallShearDesignSettings wallShearDesignSettings_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6)
	{
		double dMIB4WFImUO = 2.5 * double_0 * double_2 * double_3;
		double SsuB4SxiBf1 = 0.5 * double_0 * double_2 * double_3;
		double num = Math.Max(1E-06, wallShearDesignSettings_0.CMaxFactor) * double_3;
		double num2 = Math.Max(0.0, wallShearDesignSettings_0.CMinFactor) * double_3;
		(double, double, double, double) result = ((num2 > 0.0) ? lK5N9nEQILa(num2) : (Math.Min(double_6, dMIB4WFImUO * double_4), 0.0, dMIB4WFImUO * double_4, 0.0));
		double num3 = ((num2 <= 0.0) ? (num / 200.0) : num2);
		for (int i = 0; i <= 200; i++)
		{
			(double, double, double, double) tuple = lK5N9nEQILa(num3 + (num - num3) * (double)i / 200.0);
			if (!(tuple.Item1 >= result.Item1))
			{
				result = tuple;
			}
		}
		if (double_5 > 0.0 && double_1 > 0.0 && wallShearDesignSettings_0.PhiSw > 0.0)
		{
			double num4 = double_3 * Math.Sqrt(double_4 * wallShearDesignSettings_0.PhiB2 * double_0 * double_2 / (wallShearDesignSettings_0.PhiSw * double_1 * double_5));
			if (num4 > num3 && num4 < num)
			{
				(double, double, double, double) tuple2 = lK5N9nEQILa(num4);
				if (tuple2.Item1 < result.Item1)
				{
					result = tuple2;
				}
			}
		}
		return result;
		(double, double, double, double) lK5N9nEQILa(double num5)
		{
			double val = wallShearDesignSettings_0.PhiB2 * double_0 * double_2 * double_3 * double_3 / num5;
			val = Math.Max(SsuB4SxiBf1, Math.Min(dMIB4WFImUO, val)) * double_4;
			double num6 = wallShearDesignSettings_0.PhiSw * double_1 * double_5 * num5;
			return (Math.Min(double_6, val + num6), num5, val, num6);
		}
	}

	public static double HJON9V2j6fL(double double_0, double double_1, double double_2, double double_3)
	{
		if (double_0 <= 0.0)
		{
			if (double_1 <= 0.0)
			{
				return 1.0;
			}
			return Math.Max(0.0, 1.0 - Math.Min(double_1, double_3) / (2.0 * double_3));
		}
		double num = Math.Min(double_0, double_2);
		if (num <= 0.25 * double_2)
		{
			return 1.0 + num / double_2;
		}
		if (num > 0.75 * double_2)
		{
			return Math.Max(0.0, 5.0 * (1.0 - num / double_2));
		}
		return 1.25;
	}

	internal static bool y3ehD06gKxpVRSp6sGqt()
	{
		return NqtUUe6gaQFIPa5PScnE == null;
	}
}
