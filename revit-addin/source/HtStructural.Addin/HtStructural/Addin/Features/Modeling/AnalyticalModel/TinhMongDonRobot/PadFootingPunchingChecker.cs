using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot;

public static class PadFootingPunchingChecker
{
	public static List<RobotPadCheckResult> c7j9WVSR5We(RobotPadFootingResult robotPadFootingResult_0, RobotPadFootingConfig robotPadFootingConfig_0)
	{
		List<RobotPadCheckResult> list = new List<RobotPadCheckResult>();
		double num = 2.0 * (robotPadFootingConfig_0.bc_m + robotPadFootingConfig_0.hc_m + 4.0 * robotPadFootingConfig_0.ho_m);
		double num2 = robotPadFootingConfig_0.Af_m2 - (robotPadFootingConfig_0.bc_m + 2.0 * robotPadFootingConfig_0.ho_m) * (robotPadFootingConfig_0.hc_m + 2.0 * robotPadFootingConfig_0.ho_m);
		double num3 = robotPadFootingResult_0.pmax_ULS * num2;
		double num4 = 0.75 * robotPadFootingConfig_0.Rbt_MPa * 1000.0 * num * robotPadFootingConfig_0.ho_m;
		robotPadFootingResult_0.Nct_TH1 = num3;
		robotPadFootingResult_0.Nkt_TH1 = num4;
		list.Add(new RobotPadCheckResult
		{
			Label = "Choc thung TH1",
			Formula = "N_ct1 ≤ N_kt1",
			Value = num3,
			Limit = num4,
			Operator = "≤",
			Unit = "kN"
		});
		double num5 = robotPadFootingConfig_0.hc_m + robotPadFootingConfig_0.ho_m;
		double num6 = robotPadFootingConfig_0.bc_m + robotPadFootingConfig_0.ho_m;
		double num7 = 0.75 * robotPadFootingConfig_0.Rbt_MPa * 1000.0 * num5 * robotPadFootingConfig_0.ho_m;
		double num8 = 0.75 * robotPadFootingConfig_0.Rbt_MPa * 1000.0 * num6 * robotPadFootingConfig_0.ho_m;
		double num9 = robotPadFootingConfig_0.Lx_m / 2.0 - robotPadFootingConfig_0.bc_m / 2.0 - robotPadFootingConfig_0.ho_m;
		double num10 = robotPadFootingConfig_0.Ly_m / 2.0 - robotPadFootingConfig_0.hc_m / 2.0 - robotPadFootingConfig_0.ho_m;
		double num11 = num9 * robotPadFootingConfig_0.Ly_m;
		double num12 = num10 * robotPadFootingConfig_0.Lx_m;
		double num13 = robotPadFootingResult_0.pmax_ULS * num11;
		double num14 = robotPadFootingResult_0.pmax_ULS * num12;
		double num15 = num13 / num7;
		double num16 = num14 / num8;
		double num17 = 0.0;
		double num18 = 0.0;
		if (num15 <= num16)
		{
			num17 = num14;
			num18 = num8;
		}
		else
		{
			num17 = num13;
			num18 = num7;
		}
		robotPadFootingResult_0.Nkt_TH2 = num18;
		robotPadFootingResult_0.Nct_TH2_max = num17;
		double value = num15;
		double value2 = num16;
		robotPadFootingResult_0.TH2_DC.Add("DA", value);
		robotPadFootingResult_0.TH2_DC.Add("CD", value2);
		list.Add(new RobotPadCheckResult
		{
			Label = "Choc thung TH2",
			Formula = "N_ct2_max ≤ N_kt2",
			Value = num17,
			Limit = num18,
			Operator = "≤",
			Unit = "kN"
		});
		return list;
	}
}
