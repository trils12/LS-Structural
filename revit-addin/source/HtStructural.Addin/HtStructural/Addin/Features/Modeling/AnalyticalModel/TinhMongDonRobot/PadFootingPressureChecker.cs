using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot;

public static class PadFootingPressureChecker
{
	public static List<RobotPadCheckResult> Ohq9WmS2NfX(RobotPadFootingResult robotPadFootingResult_0, RobotPadFootingConfig robotPadFootingConfig_0)
	{
		double num = robotPadFootingConfig_0.GammaTB * robotPadFootingConfig_0.Df_m;
		double num2 = robotPadFootingResult_0.SumN_SLS / robotPadFootingConfig_0.Af_m2;
		double num3 = num2 + num;
		double num4 = num2 + Math.Abs(robotPadFootingResult_0.SumMx_SLS) / robotPadFootingConfig_0.Wx_m3 + Math.Abs(robotPadFootingResult_0.SumMy_SLS) / robotPadFootingConfig_0.Wy_m3 + num;
		double num5 = num2 - Math.Abs(robotPadFootingResult_0.SumMx_SLS) / robotPadFootingConfig_0.Wx_m3 - Math.Abs(robotPadFootingResult_0.SumMy_SLS) / robotPadFootingConfig_0.Wy_m3 + num;
		robotPadFootingResult_0.ptb = num3;
		robotPadFootingResult_0.pmax = num4;
		robotPadFootingResult_0.pmin = num5;
		double num6 = num;
		double num7 = robotPadFootingResult_0.SumN_ULS / robotPadFootingConfig_0.Af_m2;
		robotPadFootingResult_0.pmax_ULS = num7 + Math.Abs(robotPadFootingResult_0.SumMx_ULS) / robotPadFootingConfig_0.Wx_m3 + Math.Abs(robotPadFootingResult_0.SumMy_ULS) / robotPadFootingConfig_0.Wy_m3 + num6;
		return new List<RobotPadCheckResult>
		{
			new RobotPadCheckResult
			{
				Label = "p_tb ≤ R",
				Formula = "p_tb = N/Af + γ_tb×Df ≤ R",
				Value = num3,
				Limit = robotPadFootingResult_0.R_kN_m2,
				Operator = "≤",
				Unit = "kN/m2"
			},
			new RobotPadCheckResult
			{
				Label = "p_max ≤ 1.2R",
				Formula = "p_max = N/Af + |Mx|/Wx + |My|/Wy + γ_tb×Df ≤ 1.2R",
				Value = num4,
				Limit = 1.2 * robotPadFootingResult_0.R_kN_m2,
				Operator = "≤",
				Unit = "kN/m2"
			},
			new RobotPadCheckResult
			{
				Label = "p_min ≥ 0",
				Formula = "p_min = N/Af - |Mx|/Wx - |My|/Wy + γ_tb×Df ≥ 0",
				Value = num5,
				Limit = 0.0,
				Operator = "≥",
				Unit = "kN/m2"
			}
		};
	}
}
