using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

internal static class PunchingShearChecker
{
	public static List<CheckResult> nH29uA2N5ut(FootingResult footingResult_0, FootingConfig footingConfig_0)
	{
		List<CheckResult> list = new List<CheckResult>();
		double num = 2.0 * (footingConfig_0.bc_m + footingConfig_0.hc_m + 4.0 * footingConfig_0.ho_m);
		double num2 = footingConfig_0.Af_m2 - (footingConfig_0.bc_m + 2.0 * footingConfig_0.ho_m) * (footingConfig_0.hc_m + 2.0 * footingConfig_0.ho_m);
		double num3 = footingResult_0.pmax_ULS * num2;
		double num4 = 0.75 * footingConfig_0.Rbt_MPa * 1000.0 * num * footingConfig_0.ho_m;
		footingResult_0.Nct_TH1 = num3;
		footingResult_0.Nkt_TH1 = num4;
		list.Add(new CheckResult
		{
			Label = "Choc thung TH1",
			Formula = "N_ct1 ≤ N_kt1",
			Substituted = $"{num3:F1} kN ≤ 0.75×{footingConfig_0.Rbt_MPa:F2}×10³×{num:F2}×{footingConfig_0.ho_m:F2} ({num4:F1} kN)",
			Value = num3,
			Limit = num4,
			Operator = "≤",
			Unit = "kN"
		});
		double num5 = footingConfig_0.hc_m + footingConfig_0.ho_m;
		double num6 = footingConfig_0.bc_m + footingConfig_0.ho_m;
		double num7 = 0.75 * footingConfig_0.Rbt_MPa * 1000.0 * num5 * footingConfig_0.ho_m;
		double num8 = 0.75 * footingConfig_0.Rbt_MPa * 1000.0 * num6 * footingConfig_0.ho_m;
		double num9 = footingConfig_0.Lx_m / 2.0 - footingConfig_0.bc_m / 2.0 - footingConfig_0.ho_m;
		double num10 = footingConfig_0.Ly_m / 2.0 - footingConfig_0.hc_m / 2.0 - footingConfig_0.ho_m;
		double num11 = num9 * footingConfig_0.Ly_m;
		double num12 = num10 * footingConfig_0.Lx_m;
		double num13 = footingResult_0.pmax_ULS * num11;
		double num14 = footingResult_0.pmax_ULS * num12;
		double num15 = num13 / num7;
		double num16 = num14 / num8;
		double num17 = 0.0;
		double num18 = 0.0;
		double num19 = 0.0;
		if (num15 <= num16)
		{
			num17 = num14;
			num18 = num8;
			num19 = num6;
		}
		else
		{
			num17 = num13;
			num18 = num7;
			num19 = num5;
		}
		footingResult_0.Nkt_TH2 = num18;
		footingResult_0.Nct_TH2_max = num17;
		double value = num15;
		double value2 = num16;
		footingResult_0.TH2_DC.Add("DA", value);
		footingResult_0.TH2_DC.Add("CD", value2);
		list.Add(new CheckResult
		{
			Label = "Choc thung TH2",
			Formula = "N_ct2_max ≤ N_kt2",
			Substituted = $"{num17:F1} kN ≤ 0.75×{footingConfig_0.Rbt_MPa:F2}×10³×{num19:F2}×{footingConfig_0.ho_m:F2} ({num18:F1} kN)",
			Value = num17,
			Limit = num18,
			Operator = "≤",
			Unit = "kN"
		});
		return list;
	}
}
