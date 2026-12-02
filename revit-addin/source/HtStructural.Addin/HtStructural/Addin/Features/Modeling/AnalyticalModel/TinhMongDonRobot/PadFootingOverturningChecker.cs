using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot;

public static class PadFootingOverturningChecker
{
	public static List<RobotPadCheckResult> zP09SpNmWd9(RobotPadFootingResult robotPadFootingResult_0, RobotPadFootingConfig robotPadFootingConfig_0)
	{
		double num = robotPadFootingConfig_0.GammaTB * robotPadFootingConfig_0.Df_m * robotPadFootingConfig_0.Af_m2;
		double num2 = (robotPadFootingResult_0.SumN_ULS + num) * robotPadFootingConfig_0.Ly_m / 2.0;
		double num3 = Math.Abs(robotPadFootingResult_0.SumMx_ULS);
		double num4 = ((num3 <= 0.001) ? 999.0 : (num2 / num3));
		double num5 = (robotPadFootingResult_0.SumN_ULS + num) * robotPadFootingConfig_0.Lx_m / 2.0;
		double num6 = Math.Abs(robotPadFootingResult_0.SumMy_ULS);
		double num7 = ((num6 <= 0.001) ? 999.0 : (num5 / num6));
		robotPadFootingResult_0.Mcl_x = num2;
		robotPadFootingResult_0.M_latt_x = num3;
		robotPadFootingResult_0.ki_x = num4;
		robotPadFootingResult_0.Mcl_y = num5;
		robotPadFootingResult_0.M_latt_y = num6;
		robotPadFootingResult_0.ki_y = num7;
		return new List<RobotPadCheckResult>
		{
			new RobotPadCheckResult
			{
				Label = "On dinh lat truc X",
				Formula = "k_x = Mcl_x / M_latt_x ≥ 1.5",
				Value = num4,
				Limit = 1.5,
				Operator = "≥",
				Unit = ""
			},
			new RobotPadCheckResult
			{
				Label = "On dinh lat truc Y",
				Formula = "k_y = Mcl_y / M_latt_y ≥ 1.5",
				Value = num7,
				Limit = 1.5,
				Operator = "≥",
				Unit = ""
			}
		};
	}
}
