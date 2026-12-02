using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

internal static class ReinforcementRatioChecker
{
	public static List<CheckResult> xQC9udRSTEX(FootingResult footingResult_0, FootingConfig footingConfig_0)
	{
		List<CheckResult> list = new List<CheckResult>();
		double x = footingConfig_0.Lx_m / 2.0 - footingConfig_0.bc_m / 2.0;
		double num = footingResult_0.pmax_ULS * Math.Pow(x, 2.0) / 2.0;
		double As_req_x = num * 1000000.0 / (0.9 * footingConfig_0.Rs_MPa * footingConfig_0.ho_m * 1000.0);
		double x2 = footingConfig_0.Ly_m / 2.0 - footingConfig_0.hc_m / 2.0;
		double num2 = footingResult_0.pmax_ULS * Math.Pow(x2, 2.0) / 2.0;
		double As_req_y = num2 * 1000000.0 / (0.9 * footingConfig_0.Rs_MPa * footingConfig_0.ho_m * 1000.0);
		double val = 1.0 * (footingConfig_0.ho_m * 1000.0);
		As_req_x = Math.Max(As_req_x, val);
		As_req_y = Math.Max(As_req_y, val);
		footingResult_0.My_design = num;
		footingResult_0.Mx_design = num2;
		footingResult_0.As_req_x = As_req_x;
		footingResult_0.As_req_y = As_req_y;
		List<SteelBar> source = (from b in footingConfig_0.PreferredBars
			orderby b.Diameter_mm, b.Spacing_mm descending
			select b).ToList();
		SteelBar steelBar = null;
		SteelBar steelBar2 = null;
		if (source.Any())
		{
			steelBar = source.FirstOrDefault((SteelBar b) => b.As_per_m >= As_req_x * b.FS) ?? source.Last();
			steelBar2 = source.FirstOrDefault((SteelBar b) => b.As_per_m >= As_req_y * b.FS) ?? source.Last();
		}
		footingResult_0.Chosen_x = steelBar;
		footingResult_0.Chosen_y = steelBar2;
		if (steelBar != null)
		{
			double value = steelBar.As_per_m / (1000.0 * footingConfig_0.ho_m * 1000.0) * 100.0;
			list.Add(new CheckResult
			{
				Label = "Ham luong thep X",
				Formula = "μ_x ≥ μ_min",
				Substituted = $"{steelBar.Name} (As={steelBar.As_per_m:F0}mm²/m) / (1000×{footingConfig_0.ho_m * 1000.0:F0}) = {value:F2}%",
				Value = value,
				Limit = 0.1,
				Operator = "≥",
				Unit = "%"
			});
		}
		if (steelBar2 != null)
		{
			double value2 = steelBar2.As_per_m / (1000.0 * footingConfig_0.ho_m * 1000.0) * 100.0;
			list.Add(new CheckResult
			{
				Label = "Ham luong thep Y",
				Formula = "μ_y ≥ μ_min",
				Substituted = $"{steelBar2.Name} (As={steelBar2.As_per_m:F0}mm²/m) / (1000×{footingConfig_0.ho_m * 1000.0:F0}) = {value2:F2}%",
				Value = value2,
				Limit = 0.1,
				Operator = "≥",
				Unit = "%"
			});
		}
		return list;
	}
}
