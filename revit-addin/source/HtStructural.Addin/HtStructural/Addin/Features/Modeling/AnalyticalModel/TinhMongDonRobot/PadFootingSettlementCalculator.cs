using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot;

public static class PadFootingSettlementCalculator
{
	internal static object NYCdIm6VMZtJO3Owl2em;

	public static List<RobotPadSettlementLayerRow> uJU9WCYqZPU(RobotPadFootingConfig robotPadFootingConfig_0, double double_0)
	{
		List<RobotPadSettlementLayerRow> list = new List<RobotPadSettlementLayerRow>();
		if (robotPadFootingConfig_0.SoilProfile == null || robotPadFootingConfig_0.SoilProfile.Count == 0 || !(double_0 > 0.0))
		{
			return list;
		}
		double num = Math.Min(robotPadFootingConfig_0.Lx_m, robotPadFootingConfig_0.Ly_m);
		double num2 = Math.Max(robotPadFootingConfig_0.Lx_m, robotPadFootingConfig_0.Ly_m);
		if (!(num > 0.0) || !(num2 > 0.0))
		{
			return list;
		}
		double num3 = 0.8;
		double num4 = robotPadFootingConfig_0.GammaTB * robotPadFootingConfig_0.Df_m;
		double num5 = double_0 - num4;
		if (num5 > 0.0)
		{
			double num6 = 0.0;
			double num7 = num4;
			double num8 = num / 4.0;
			if (num8 > 0.0)
			{
				int num9 = 0;
				robotPadFootingConfig_0.SoilProfile.Sum((RobotPadSoilLayer s) => s.BottomDepth_m);
				int num10 = 0;
				while (true)
				{
					double num11 = num6 + num8 / 2.0;
					double num12 = num6 + num8;
					for (; num10 < robotPadFootingConfig_0.SoilProfile.Count && num11 > robotPadFootingConfig_0.SoilProfile[num10].BottomDepth_m - robotPadFootingConfig_0.Df_m; num10++)
					{
						_ = robotPadFootingConfig_0.SoilProfile[num10].BottomDepth_m;
						_ = robotPadFootingConfig_0.Df_m;
					}
					RobotPadSoilLayer robotPadSoilLayer = ((num10 >= robotPadFootingConfig_0.SoilProfile.Count) ? robotPadFootingConfig_0.SoilProfile.Last() : robotPadFootingConfig_0.SoilProfile[num10]);
					double gamma_kN_m = robotPadSoilLayer.Gamma_kN_m3;
					double e_kN_m = robotPadSoilLayer.E_kN_m2;
					double double_1 = 2.0 * num11 / num;
					double num13 = PtH9WiScKnf(num2 / num, double_1) * num5;
					double num14 = ((!(num5 <= 0.0) && !(e_kN_m <= 0.0)) ? (num13 * num8 * num3 / e_kN_m) : 0.0);
					double num15 = num7 + gamma_kN_m * num8;
					double num16 = PtH9WiScKnf(num2 / num, 2.0 * num12 / num);
					double num17 = num16 * num5;
					list.Add(new RobotPadSettlementLayerRow
					{
						LayerId = num9,
						z_m = num12,
						TwoZ_B = 2.0 * num12 / num,
						K0 = num16,
						SigmaBt_kN_m2 = num15,
						SigmaGl_kN_m2 = num17,
						S_i_cm = num14 * 100.0,
						E_i_kN_m2 = e_kN_m,
						Hi_m = num8,
						Gamma_i_kN_m3 = gamma_kN_m
					});
					if ((!(num17 > 0.2 * num15) && num9 >= 2) || num9 > 100)
					{
						break;
					}
					num6 = num12;
					num7 = num15;
					num9++;
				}
				return list;
			}
			return list;
		}
		return list;
	}

	private static double PtH9WiScKnf(double double_0, double double_1)
	{
		if (double_1 != 0.0)
		{
			double num = double_1 * double_1;
			double num2 = double_0 * double_0;
			double num3 = Math.Sqrt(1.0 + num2 + num);
			double num4 = Math.Sqrt(num2 + num) * Math.Sqrt(1.0 + num);
			double num5 = 2.0 / Math.PI * (double_0 * double_1 / num3 * ((1.0 + num2 + 2.0 * num) / ((1.0 + num) * (num2 + num))));
			double num6 = 2.0 / Math.PI * Math.Asin(double_0 / num4);
			return num5 + num6;
		}
		return 1.0;
	}

	internal static bool jKUHe36V9xl3ggiKgEt2()
	{
		return NYCdIm6VMZtJO3Owl2em == null;
	}
}
