using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot;

public static class PadFootingSlidingChecker
{
	public static List<RobotPadCheckResult> Tca9WMcGZTm(RobotPadFootingResult robotPadFootingResult_0, RobotPadFootingConfig robotPadFootingConfig_0, RobotPadForceSet robotPadForceSet_0)
	{
		double a = robotPadFootingConfig_0.PhiII_deg * Math.PI / 180.0;
		double num = robotPadFootingResult_0.SumN_ULS * Math.Tan(a) + robotPadFootingConfig_0.cII * robotPadFootingConfig_0.Af_m2;
		double num2 = Math.Max(Math.Abs(robotPadForceSet_0.Qx), Math.Abs(robotPadForceSet_0.Qy));
		if (num2 < 0.001)
		{
			num2 = 0.001;
		}
		double num3 = num / num2;
		robotPadFootingResult_0.Hct = num;
		robotPadFootingResult_0.Hmax = num2;
		robotPadFootingResult_0.k_sliding = num3;
		return new List<RobotPadCheckResult>
		{
			new RobotPadCheckResult
			{
				Label = "On dinh truot",
				Formula = "k = H_ct / H_max ≥ 1.2",
				Value = num3,
				Limit = 1.2,
				Operator = "≥",
				Unit = ""
			}
		};
	}
}
