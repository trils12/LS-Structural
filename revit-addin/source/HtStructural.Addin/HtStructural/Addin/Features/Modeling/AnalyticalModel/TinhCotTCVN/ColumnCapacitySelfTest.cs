using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

internal static class ColumnCapacitySelfTest
{
	private static int K7getJ4urN;

	private static object GPXT58hIPvIGH2nO92cG;

	private static void Check(bool ok, string name)
	{
		if (!ok)
		{
			throw new Exception("FAIL: " + name);
		}
		K7getJ4urN++;
		Console.WriteLine("PASS: " + name);
	}

	private static void Near(double actual, double expected, double rel, object name)
	{
		Check(Math.Abs(actual - expected) <= rel * Math.Max(1.0, Math.Abs(expected)), (string)name + " actual=" + actual.ToString("G8") + " expected=" + expected.ToString("G8"));
	}

	private static void Main()
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		RectColumnSection rectColumnSection2 = new RectColumnSection
		{
			Cx = 400.0,
			Cy = 600.0,
			Nx = 3,
			Ny = 4,
			BarDiameter = 20.0,
			Cover = 30.0,
			GammaB = 0.9,
			ColumnHeight = 3000.0,
			PsiX = 1.0,
			PsiY = 1.0
		};
		ColumnInteractionSurface j5kt7Hmj119bCv5eodp3 = ColumnInteractionSurface.Get(rectColumnSection2);
		ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(rectColumnSection2.ConcreteGrade);
		RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(rectColumnSection2.RebarGrade);
		double num = b05F6bjIu0jYBC0XB7u3.Rs * rectColumnSection2.TotalSteelArea / 1000.0;
		double num2 = (concrete.Rb * rectColumnSection2.GammaB * (rectColumnSection2.Cx * rectColumnSection2.Cy - rectColumnSection2.TotalSteelArea) + Math.Min(b05F6bjIu0jYBC0XB7u3.Rsc, b05F6bjIu0jYBC0XB7u3.Es * 0.002) * rectColumnSection2.TotalSteelArea) / 1000.0;
		Near(j5kt7Hmj119bCv5eodp3.Factor((0.0 - num) / 2.0, 0.0, 0.0), 2.0, 1E-07, "Pure tension analytical capacity");
		Near(j5kt7Hmj119bCv5eodp3.Factor(num2 / 2.0, 0.0, 0.0), 2.0, 1E-07, "Pure compression analytical capacity");
		ColumnCheckResult columnCheckResult = ColumnCapacityCalculator.NVFmj8w4jIp(rectColumnSection2, new ColumnComboForce
		{
			P_kN = num * 1.1
		});
		Check(!(columnCheckResult.Nz >= 0.0) && !columnCheckResult.IsPass && columnCheckResult.FS < 1.0, "ETABS tension cannot become compression");
		Check(columnCheckResult.Eta_x == 1.0 && columnCheckResult.Eta_y == 1.0, "No compression magnification in tension");
		List<InteractionCurvePoint> list = ColumnCapacityCalculator.wG6mjfblYxh(rectColumnSection2, bool_0: true);
		List<InteractionCurvePoint> list_ = ColumnCapacityCalculator.wG6mjfblYxh(rectColumnSection2, bool_0: false);
		Near(list.Max((InteractionCurvePoint p) => p.N_kN), num2, 1E-07, "Diagram compression endpoint");
		Near(list.Min((InteractionCurvePoint p) => p.N_kN), 0.0 - num, 1E-07, "Diagram tension endpoint");
		double[] array = new double[2] { 100.0, 250.0 };
		for (int num3 = 0; num3 < array.Length; num3++)
		{
			double num4 = array[num3];
			double num5 = concrete.Rb * rectColumnSection2.GammaB;
			double num6 = num4 * 0.0015 / 0.0035;
			double num7 = num4 - num6;
			double num8 = num5 * rectColumnSection2.Cx * (num7 + num6 / 2.0);
			double num9 = num8 * rectColumnSection2.Cy / 2.0 - num5 * rectColumnSection2.Cx * (num7 * num7 / 2.0 + num6 / 2.0 * (num7 + num6 / 3.0));
			foreach (RebarBarPoint item in ColumnCapacityCalculator.ImUmj0XqUO0(rectColumnSection2, bool_0: true))
			{
				double num10 = 0.0035 * (num4 - item.Di) / num4;
				double num11 = Math.Max(0.0 - b05F6bjIu0jYBC0XB7u3.Rs, Math.Min(b05F6bjIu0jYBC0XB7u3.Rsc, b05F6bjIu0jYBC0XB7u3.Es * num10));
				double num12 = num5 * Math.Max(0.0, Math.Min(1.0, num10 / 0.0015));
				double num13 = (num11 - num12) * item.Area;
				num8 += num13;
				num9 += num13 * item.Yi;
			}
			Near(j5kt7Hmj119bCv5eodp3.Factor(num8 / 1000.0, num9 / 1000000.0, 0.0), 1.0, 0.01, "Analytical bilinear stress block x=" + num4);
		}
		(double, double, double)[] array2 = new (double, double, double)[4]
		{
			(0.0, 90.0, 0.0),
			(500.0, 90.0, 50.0),
			(-300.0, 50.0, 30.0),
			(1800.0, 15.0, 20.0)
		};
		for (int num3 = 0; num3 < array2.Length; num3++)
		{
			(double, double, double) tuple = array2[num3];
			double num14 = j5kt7Hmj119bCv5eodp3.Factor(tuple.Item1, tuple.Item2, tuple.Item3);
			Near(j5kt7Hmj119bCv5eodp3.Factor(tuple.Item1, 0.0 - tuple.Item2, 0.0 - tuple.Item3), num14, 1E-06, "Moment sign symmetry");
			Near(j5kt7Hmj119bCv5eodp3.Factor(tuple.Item1 * 2.0, tuple.Item2 * 2.0, tuple.Item3 * 2.0), num14 / 2.0, 1E-06, "Radial scaling");
			Near(ColumnCapacityCalculator.C7ymjSxXpWF(ColumnCapacityCalculator.fwOmjyPP9iy(list, list_, tuple.Item2, tuple.Item3, Math.Sqrt(tuple.Item2 * tuple.Item2 + tuple.Item3 * tuple.Item3)), tuple.Item1, Math.Sqrt(tuple.Item2 * tuple.Item2 + tuple.Item3 * tuple.Item3)), num14, 0.0002, "Displayed slice agrees with 3D solver");
		}
		Near(ColumnInteractionSurface.Get(new RectColumnSection
		{
			Cx = rectColumnSection2.Cy,
			Cy = rectColumnSection2.Cx,
			Nx = rectColumnSection2.Ny,
			Ny = rectColumnSection2.Nx,
			BarDiameter = rectColumnSection2.BarDiameter,
			Cover = rectColumnSection2.Cover,
			GammaB = rectColumnSection2.GammaB
		}).Factor(500.0, 50.0, 90.0), j5kt7Hmj119bCv5eodp3.Factor(500.0, 90.0, 50.0), 1E-05, "Rectangular section rotated 90 degrees");
		rectColumnSection2.ColumnHeight = 100000.0;
		ColumnCheckResult columnCheckResult2 = ColumnCapacityCalculator.NVFmj8w4jIp(rectColumnSection2, new ColumnComboForce
		{
			P_kN = -1000.0
		});
		Check(!columnCheckResult2.IsPass && columnCheckResult2.FS == 0.0 && columnCheckResult2.CalculationIssue.Contains("Ncr"), "N above Ncr fails explicitly");
		rectColumnSection2.ColumnHeight = 0.0;
		Check(!ColumnCapacityCalculator.NVFmj8w4jIp(rectColumnSection2, new ColumnComboForce
		{
			P_kN = -100.0
		}).IsPass, "Zero length rejected");
		rectColumnSection2.ColumnHeight = 3000.0;
		Check(!ColumnCapacityCalculator.NVFmj8w4jIp(rectColumnSection2, new ColumnComboForce
		{
			P_kN = double.NaN
		}).IsPass, "NaN load rejected");
		Check(!new ColumnCheckResult
		{
			FS = 0.996
		}.IsPass, "No rounding across pass boundary");
		Check(!new ColumnCheckResult
		{
			FS = double.PositiveInfinity
		}.IsPass, "Infinite FS rejected");
		ColumnCheckResult columnCheckResult3 = new ColumnCheckResult
		{
			FS = 2.0,
			Ncr_x = 12345.0,
			CalculationIssue = "old"
		};
		columnCheckResult3.UpdateCalculation(columnCheckResult2);
		Check(columnCheckResult3.FS == 0.0 && columnCheckResult3.Ncr_x == columnCheckResult2.Ncr_x && columnCheckResult3.CalculationIssue == columnCheckResult2.CalculationIssue, "Recalculation updates stability and reason together");
		columnCheckResult3.UpdateCalculation(columnCheckResult);
		Check(!(columnCheckResult3.Nz >= 0.0) && columnCheckResult3.CalculationIssue == "" && columnCheckResult3.Ncr_x == 0.0, "Changing load clears stale compression results");
		ColumnInteractionSurface j5kt7Hmj119bCv5eodp4 = new ColumnInteractionSurface(rectColumnSection2, 48, 144, 241);
		array2 = new (double, double, double)[4]
		{
			(0.0, 90.0, 0.0),
			(500.0, 90.0, 50.0),
			(-300.0, 50.0, 30.0),
			(1800.0, 15.0, 20.0)
		};
		for (int num3 = 0; num3 < array2.Length; num3++)
		{
			(double, double, double) tuple2 = array2[num3];
			Near(j5kt7Hmj119bCv5eodp3.Factor(tuple2.Item1, tuple2.Item2, tuple2.Item3), j5kt7Hmj119bCv5eodp4.Factor(tuple2.Item1, tuple2.Item2, tuple2.Item3), 0.02, "Mesh and angular refinement within 2 percent");
		}
		Console.WriteLine("PASS: " + K7getJ4urN + " checks, " + stopwatch.Elapsed.TotalSeconds.ToString("F2") + " s");
		ColumnReportSelfTest.Gr0lsfAVbd();
	}

	internal static bool NBTYV7hIRYWPWVSITdRq()
	{
		return GPXT58hIPvIGH2nO92cG == null;
	}
}
