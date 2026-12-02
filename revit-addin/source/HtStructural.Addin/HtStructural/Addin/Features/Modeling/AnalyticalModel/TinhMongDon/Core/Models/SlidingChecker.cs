using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

internal static class SlidingChecker
{
	public static List<CheckResult> NN191Hn2OZd(FootingResult footingResult_0, FootingConfig footingConfig_0, ForceSet forceSet_0)
	{
		double a = footingConfig_0.PhiII_deg * Math.PI / 180.0;
		double num = footingResult_0.SumN_ULS * Math.Tan(a) + footingConfig_0.cII * footingConfig_0.Af_m2;
		double num2 = Math.Max(Math.Abs(forceSet_0.Qx), Math.Abs(forceSet_0.Qy));
		if (num2 < 0.001)
		{
			num2 = 0.001;
		}
		double num3 = num / num2;
		footingResult_0.Hct = num;
		footingResult_0.Hmax = num2;
		footingResult_0.k_sliding = num3;
		return new List<CheckResult>
		{
			new CheckResult
			{
				Label = "On dinh truot",
				Formula = "k = H_ct / H_max ≥ 1.2",
				Substituted = $"({footingResult_0.SumN_ULS:F1}×tan({footingConfig_0.PhiII_deg:F0}°) + {footingConfig_0.cII:F1}×{footingConfig_0.Af_m2:F2}) / {num2:F1} = {num3:F2}",
				Value = num3,
				Limit = 1.2,
				Operator = "≥",
				Unit = ""
			}
		};
	}
}
