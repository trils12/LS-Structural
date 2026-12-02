using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetFinPlate;

public static class FinPlateBoltCalculator
{
	private static object ix2Csk6MpOuHqBxJy2uQ;

	public static bool QrGxvI2omEJ(double double_0)
	{
		if (double.IsNaN(double_0))
		{
			return false;
		}
		return !double.IsInfinity(double_0);
	}

	public static List<FinPlateBoltResult> At4xvy5EJj0(FinPlateInput finPlateInput_0)
	{
		List<FinPlateBoltResult> list = new List<FinPlateBoltResult>();
		if (finPlateInput_0.Rows < 1 || finPlateInput_0.Rows > 12 || finPlateInput_0.Columns < 1 || finPlateInput_0.Columns > 4)
		{
			return list;
		}
		for (int i = 0; i < finPlateInput_0.Rows; i++)
		{
			for (int j = 0; j < finPlateInput_0.Columns; j++)
			{
				list.Add(new FinPlateBoltResult
				{
					Id = list.Count + 1,
					X = finPlateInput_0.PlateB - finPlateInput_0.EdgeRight - (double)j * finPlateInput_0.Gauge,
					Y = finPlateInput_0.PlateH / 2.0 - finPlateInput_0.EdgeTop - (double)i * finPlateInput_0.Pitch
				});
			}
		}
		double num = list.Average((FinPlateBoltResult b) => b.X);
		double num2 = list.Average((FinPlateBoltResult b) => b.Y);
		foreach (FinPlateBoltResult item in list)
		{
			item.Dx = item.X - num;
			item.Dy = item.Y - num2;
		}
		return list;
	}

	public static double lFBxvSdLIZP(FinPlateCombo finPlateCombo_0, FinPlateInput finPlateInput_0, double double_0, double double_1)
	{
		return finPlateCombo_0.M + ((finPlateInput_0.LoadX - double_0) * finPlateCombo_0.V - (finPlateInput_0.LoadY - double_1) * finPlateCombo_0.N) / 1000.0;
	}

	public static Tuple<double, double, double> pOTxvW9BERl(double double_0, double double_1, IEnumerable<double> ienumerable_0, double double_2)
	{
		double num = double_0 * double_1;
		double num2 = 0.0;
		double num3 = double_1 * double_0 * double_0 * double_0 / 12.0;
		foreach (double item2 in ienumerable_0)
		{
			double num4 = double_2 * double_1;
			num -= num4;
			num2 -= num4 * item2;
			num3 -= double_1 * Math.Pow(double_2, 3.0) / 12.0 + num4 * item2 * item2;
		}
		if (num > 0.0)
		{
			double num5 = num2 / num;
			double item = num3 - num * num5 * num5;
			return Tuple.Create(num, item, num5);
		}
		return Tuple.Create(0.0, 0.0, 0.0);
	}

	internal static bool NVtFt86MtNYMcBfigTM4()
	{
		return ix2Csk6MpOuHqBxJy2uQ == null;
	}
}
