using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot.Core.Engine;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot;

public class PadFootingDesigner
{
	internal static object Hg3xEVQzYIHFcrZQGcXv;

	public RobotPadFootingResult Design(RobotPadForceSet uls, RobotPadForceSet sls, RobotPadFootingConfig cfg)
	{
		RobotPadFootingResult robotPadFootingResult2 = new RobotPadFootingResult
		{
			NodeId = uls.NodeId,
			Config = cfg
		};
		RobotPadRtcDetailResult robotPadRtcDetailResult = BearingCapacity.gfX9SOhPc72(cfg);
		robotPadFootingResult2.R_kN_m2 = robotPadRtcDetailResult.R_value;
		robotPadFootingResult2.RtcDetail = robotPadRtcDetailResult;
		robotPadFootingResult2.UlsForce = uls;
		robotPadFootingResult2.SlsForce = sls;
		(double, double, double) tuple = PadFootingForceTransformer.Bml9SFeWp5G(sls, cfg);
		robotPadFootingResult2.SumN_SLS = tuple.Item1;
		robotPadFootingResult2.SumMx_SLS = tuple.Item2;
		robotPadFootingResult2.SumMy_SLS = tuple.Item3;
		(double, double, double) tuple2 = PadFootingForceTransformer.Bml9SFeWp5G(uls, cfg);
		robotPadFootingResult2.SumN_ULS = tuple2.Item1;
		robotPadFootingResult2.SumMx_ULS = tuple2.Item2;
		robotPadFootingResult2.SumMy_ULS = tuple2.Item3;
		List<RobotPadCheckResult> first = PadFootingPressureChecker.Ohq9WmS2NfX(robotPadFootingResult2, cfg);
		List<RobotPadCheckResult> second = PadFootingPunchingChecker.c7j9WVSR5We(robotPadFootingResult2, cfg);
		List<RobotPadCheckResult> second2 = PadFootingSlidingChecker.Tca9WMcGZTm(robotPadFootingResult2, cfg, uls);
		List<RobotPadCheckResult> second3 = PadFootingOverturningChecker.zP09SpNmWd9(robotPadFootingResult2, cfg);
		List<RobotPadCheckResult> second4 = PadFootingReinforcementRatioChecker.zeD9WHlBNK3(robotPadFootingResult2, cfg);
		double double_ = robotPadFootingResult2.SumN_SLS / ((!(cfg.Lx_m <= 0.0) && !(cfg.Ly_m <= 0.0)) ? (cfg.Lx_m * cfg.Ly_m) : 1.0);
		robotPadFootingResult2.SettlementLayers = PadFootingSettlementCalculator.uJU9WCYqZPU(cfg, double_);
		List<RobotPadCheckResult> list = new List<RobotPadCheckResult>();
		if (robotPadFootingResult2.SettlementLayers.Count > 0)
		{
			list.Add(new RobotPadCheckResult
			{
				Label = "Độ lún đất nền (S)",
				Formula = "S ≤ [S]",
				Value = robotPadFootingResult2.TotalSettlement_cm,
				Limit = cfg.S_limit_cm,
				Operator = "<=",
				Unit = "cm"
			});
		}
		robotPadFootingResult2.AllChecks = first.Concat(second).Concat(second2).Concat(second3)
			.Concat(second4)
			.Concat(list)
			.ToList();
		return robotPadFootingResult2;
	}

	internal static bool WyFwoVQzdpeAtmHINkyL()
	{
		return Hg3xEVQzYIHFcrZQGcXv == null;
	}
}
