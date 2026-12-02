using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Engine;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

internal class FootingDesigner
{
	internal static object SKNy0k6n2kFqDHwMEnm7;

	public FootingResult Design(ForceSet uls, ForceSet sls, FootingConfig cfg)
	{
		FootingResult footingResult = new FootingResult
		{
			NodeId = uls.NodeId,
			Config = cfg
		};
		RtcDetailResult rtcDetailResult = BearingCapacity.NEZ9uSYZne5(cfg);
		footingResult.R_kN_m2 = rtcDetailResult.R_value;
		footingResult.RtcDetail = rtcDetailResult;
		footingResult.UlsForce = uls;
		footingResult.SlsForce = sls;
		(double, double, double) tuple = FootingForceTransformer.dlP9uapEoJF(sls, cfg);
		footingResult.SumN_SLS = tuple.Item1;
		footingResult.SumMx_SLS = tuple.Item2;
		footingResult.SumMy_SLS = tuple.Item3;
		(double, double, double) tuple2 = FootingForceTransformer.dlP9uapEoJF(uls, cfg);
		footingResult.SumN_ULS = tuple2.Item1;
		footingResult.SumMx_ULS = tuple2.Item2;
		footingResult.SumMy_ULS = tuple2.Item3;
		List<CheckResult> first = SoilPressureChecker.b2v91CcbsTM(footingResult, cfg);
		List<CheckResult> second = PunchingShearChecker.nH29uA2N5ut(footingResult, cfg);
		List<CheckResult> second2 = SlidingChecker.NN191Hn2OZd(footingResult, cfg, uls);
		List<CheckResult> second3 = OverturningChecker.tXe9u4ZBj9d(footingResult, cfg);
		List<CheckResult> second4 = ReinforcementRatioChecker.xQC9udRSTEX(footingResult, cfg);
		double double_ = footingResult.SumN_SLS / ((!(cfg.Lx_m <= 0.0) && !(cfg.Ly_m <= 0.0)) ? (cfg.Lx_m * cfg.Ly_m) : 1.0);
		footingResult.SettlementLayers = SettlementCalculator.VEk9uzj4AQD(cfg, double_);
		List<CheckResult> list = new List<CheckResult>();
		if (footingResult.SettlementLayers.Count > 0)
		{
			list.Add(new CheckResult
			{
				Label = "Độ lún đất nền (S)",
				Formula = "S ≤ [S]",
				Substituted = $"{footingResult.TotalSettlement_cm:F2} cm ≤ {cfg.S_limit_cm:F2} cm",
				Value = footingResult.TotalSettlement_cm,
				Limit = cfg.S_limit_cm,
				Operator = "<=",
				Unit = "cm"
			});
		}
		footingResult.AllChecks = first.Concat(second).Concat(second2).Concat(second3)
			.Concat(second4)
			.Concat(list)
			.ToList();
		return footingResult;
	}

	internal static bool WEh2JJ6nfS3Z8Mls8m1O()
	{
		return SKNy0k6n2kFqDHwMEnm7 == null;
	}
}
