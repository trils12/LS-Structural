using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public static class PierDemandBuilder
{
	internal static object sbiocD6KVra6saf2V53f;

	public static PierForceDemand CwjNj1ummtF(string string_0, string string_1, string string_2, string string_3, double double_0, double double_1, double double_2, double double_3, double double_4, InteractionDiagramCalculator interactionDiagramCalculator_0, ConcreteGradeInfo e0ZIJmNxrudvLlZGFiu2_0, double double_5, bool bool_0 = false, double double_6 = 3600.0)
	{
		double demandMx_I = double_1;
		double demandMy_I = double_2;
		double num = 1.0;
		if (bool_0 && !(double_5 <= 100.0) && double_0 > 0.0)
		{
			double num2 = Math.Max(50.0, Math.Sqrt(double_5) / Math.Sqrt(12.0));
			double num3 = double_6 * 0.7;
			if (num3 / num2 > 14.0)
			{
				double num4 = double_5 * double_5 / 120.0;
				double num5 = e0ZIJmNxrudvLlZGFiu2_0.Eb * num4 * 0.15;
				double num6 = 9.869604401089358 * num5 / (num3 * num3) / 1000.0;
				if (num6 <= double_0 * 1.05)
				{
					num = 2.5;
				}
				else
				{
					num = 1.0 / (1.0 - double_0 / num6);
					num = Math.Min(2.5, Math.Max(1.0, num));
				}
			}
		}
		double num7 = double_1 * num;
		double num8 = double_2 * num;
		double_1 = num7;
		double_2 = num8;
		PierForceDemand pierForceDemand = new PierForceDemand
		{
			Story = string_0,
			PierLabel = string_1,
			ComboName = string_2,
			Station = string_3,
			DemandN = double_0,
			DemandMx = double_1,
			DemandMy = double_2,
			DemandVx = double_3,
			DemandVy = double_4,
			DemandMx_I = demandMx_I,
			DemandMy_I = demandMy_I,
			DemandMx_II = num7,
			DemandMy_II = num8,
			EtaX = num,
			EtaY = num
		};
		double num9 = Math.Sqrt(double_1 * double_1 + double_2 * double_2);
		double num10 = 0.0;
		if (!(num9 <= 0.0001))
		{
			num10 = Math.Atan2(double_2, double_1) * 180.0 / Math.PI;
			if (num10 < 0.0)
			{
				num10 += 360.0;
			}
		}
		List<InteractionPoint> list = interactionDiagramCalculator_0.t2yNmtSRK92(num10, 35);
		double num11 = double_0 / 1.0;
		double num12 = num9 / 0.25;
		Math.Sqrt(num11 * num11 + num12 * num12);
		double num13 = 1.0;
		double capacityN = 0.0;
		double num14 = 0.0;
		for (int i = 0; i < list.Count - 1; i++)
		{
			InteractionPoint interactionPoint2 = list[i];
			InteractionPoint interactionPoint3 = list[i + 1];
			if (cXkNj73XbV1(0.0, 0.0, num11, num12, interactionPoint2.N / 1.0, interactionPoint2.Mt / 0.25, interactionPoint3.N / 1.0, interactionPoint3.Mt / 0.25, out var double_7, out var double_8) && double_7 > 0.001)
			{
				num13 = double_7;
				capacityN = interactionPoint2.N + double_8 * (interactionPoint3.N - interactionPoint2.N);
				num14 = interactionPoint2.Mt + double_8 * (interactionPoint3.Mt - interactionPoint2.Mt);
				break;
			}
		}
		if (!(num13 > 1E-05))
		{
			pierForceDemand.CapacityFactor = 0.5;
		}
		else
		{
			pierForceDemand.CapacityFactor = 1.0 / num13;
		}
		pierForceDemand.CapacityN = capacityN;
		double num15 = ((num9 <= 0.0001) ? 1.0 : (double_1 / num9));
		double num16 = ((num9 <= 0.0001) ? 0.0 : (double_2 / num9));
		pierForceDemand.CapacityMx = num14 * num15;
		pierForceDemand.CapacityMy = num14 * num16;
		pierForceDemand.PhiDirectionDeg = num10;
		try
		{
			SectionStrainAnalysisResult sectionStrainAnalysisResult2 = interactionDiagramCalculator_0.XQgNji2SALg(double_0, double_1, double_2);
			pierForceDemand.MaxConcreteStrain = sectionStrainAnalysisResult2.MaxConcreteStrain;
			pierForceDemand.MaxSteelStrain = sectionStrainAnalysisResult2.MaxSteelStrain;
			pierForceDemand.EpsBu = sectionStrainAnalysisResult2.EpsBu;
			pierForceDemand.EpsSu = sectionStrainAnalysisResult2.EpsSu;
			pierForceDemand.IsStrainPassed = sectionStrainAnalysisResult2.IsStrainPassed;
			pierForceDemand.NeutralAxisDepthC = sectionStrainAnalysisResult2.DepthC;
		}
		catch
		{
			pierForceDemand.IsStrainPassed = true;
		}
		double fcd = e0ZIJmNxrudvLlZGFiu2_0.Fcd;
		double num17 = Math.Max(0.0, double_0 * 1000.0);
		pierForceDemand.SeismicAxialRatio = ((double_5 <= 0.001) ? 0.0 : (num17 / (fcd * double_5)));
		double num18 = Math.Max(Math.Abs(double_3), Math.Abs(double_4));
		double num19 = 300.0;
		double num20 = Math.Max(100.0, Math.Sqrt(double_5) * 1.5);
		if (!(double_5 <= 1000.0))
		{
			num19 = Math.Max(200.0, double_5 / 2000.0);
			num20 = double_5 / num19 * 0.9;
		}
		double num21 = 1.0;
		if (double_0 <= 0.0)
		{
			if (double_0 < 0.0)
			{
				double num22 = Math.Abs(double_0 * 1000.0) / Math.Max(1.0, 2.0 * e0ZIJmNxrudvLlZGFiu2_0.Rbt * double_5);
				num21 = Math.Max(0.0, 1.0 - num22);
			}
		}
		else
		{
			double num23 = double_0 * 1000.0 / Math.Max(1.0, e0ZIJmNxrudvLlZGFiu2_0.Rb * double_5);
			num21 = Math.Min(1.25, 1.0 + num23);
		}
		double num24 = Math.Max(0.7, 1.0 - 0.01 * e0ZIJmNxrudvLlZGFiu2_0.Rb);
		double val = 0.3 * num21 * num24 * e0ZIJmNxrudvLlZGFiu2_0.Rb * num19 * num20;
		double num25 = 0.5 * num21 * e0ZIJmNxrudvLlZGFiu2_0.Rbt * num19 * num20;
		double num26 = 293.21531433504737 * num20;
		double val2 = Math.Min(val, num25 + num26) / 1000.0;
		pierForceDemand.CapacityQ = Math.Max(10.0, val2);
		pierForceDemand.ShearRatio = num18 / pierForceDemand.CapacityQ;
		return pierForceDemand;
	}

	private static bool cXkNj73XbV1(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, out double double_8, out double double_9)
	{
		double_8 = 0.0;
		double_9 = 0.0;
		double num = double_6 - double_4;
		double num2 = double_7 - double_5;
		double num3 = double_2 * num2 - double_3 * num;
		if (Math.Abs(num3) >= 1E-09)
		{
			double num4 = double_4 - double_0;
			double num5 = double_5 - double_1;
			double_8 = (num4 * num2 - num5 * num) / num3;
			double_9 = (num4 * double_3 - num5 * double_2) / num3;
			if (double_8 < 0.0 || !(double_9 >= 0.0))
			{
				return false;
			}
			return double_9 <= 1.0;
		}
		return false;
	}

	internal static bool NGpeuG6Kn3fjkfhxfa7l()
	{
		return sbiocD6KVra6saf2V53f == null;
	}
}
