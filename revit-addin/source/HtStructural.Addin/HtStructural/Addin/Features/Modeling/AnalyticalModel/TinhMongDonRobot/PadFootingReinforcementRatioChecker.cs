using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot;

public static class PadFootingReinforcementRatioChecker
{
	public static List<RobotPadCheckResult> zeD9WHlBNK3(RobotPadFootingResult robotPadFootingResult_0, RobotPadFootingConfig robotPadFootingConfig_0)
	{
		List<RobotPadCheckResult> list = new List<RobotPadCheckResult>();
		double x = robotPadFootingConfig_0.Lx_m / 2.0 - robotPadFootingConfig_0.bc_m / 2.0;
		double num = robotPadFootingResult_0.pmax_ULS * Math.Pow(x, 2.0) / 2.0;
		double As_req_x = num * 1000000.0 / (0.9 * robotPadFootingConfig_0.Rs_MPa * robotPadFootingConfig_0.ho_m * 1000.0);
		double x2 = robotPadFootingConfig_0.Ly_m / 2.0 - robotPadFootingConfig_0.hc_m / 2.0;
		double num2 = robotPadFootingResult_0.pmax_ULS * Math.Pow(x2, 2.0) / 2.0;
		double As_req_y = num2 * 1000000.0 / (0.9 * robotPadFootingConfig_0.Rs_MPa * robotPadFootingConfig_0.ho_m * 1000.0);
		double val = 1.0 * (robotPadFootingConfig_0.ho_m * 1000.0);
		As_req_x = Math.Max(As_req_x, val);
		As_req_y = Math.Max(As_req_y, val);
		robotPadFootingResult_0.My_design = num;
		robotPadFootingResult_0.Mx_design = num2;
		robotPadFootingResult_0.As_req_x = As_req_x;
		robotPadFootingResult_0.As_req_y = As_req_y;
		List<RobotPadSteelBar> source = (from b in robotPadFootingConfig_0.PreferredBars
			orderby b.Diameter_mm, b.Spacing_mm descending
			select b).ToList();
		RobotPadSteelBar robotPadSteelBar = null;
		RobotPadSteelBar robotPadSteelBar2 = null;
		if (source.Any())
		{
			robotPadSteelBar = source.FirstOrDefault((RobotPadSteelBar b) => b.As_per_m >= As_req_x * b.FS) ?? source.Last();
			robotPadSteelBar2 = source.FirstOrDefault((RobotPadSteelBar b) => b.As_per_m >= As_req_y * b.FS) ?? source.Last();
		}
		robotPadFootingResult_0.Chosen_x = robotPadSteelBar;
		robotPadFootingResult_0.Chosen_y = robotPadSteelBar2;
		if (robotPadSteelBar != null)
		{
			double value = robotPadSteelBar.As_per_m / (1000.0 * robotPadFootingConfig_0.ho_m * 1000.0) * 100.0;
			list.Add(new RobotPadCheckResult
			{
				Label = "Ham luong thep X",
				Formula = "μ_x ≥ μ_min",
				Value = value,
				Limit = 0.1,
				Operator = "≥",
				Unit = "%"
			});
		}
		if (robotPadSteelBar2 != null)
		{
			double value2 = robotPadSteelBar2.As_per_m / (1000.0 * robotPadFootingConfig_0.ho_m * 1000.0) * 100.0;
			list.Add(new RobotPadCheckResult
			{
				Label = "Ham luong thep Y",
				Formula = "μ_y ≥ μ_min",
				Value = value2,
				Limit = 0.1,
				Operator = "≥",
				Unit = "%"
			});
		}
		return list;
	}
}
