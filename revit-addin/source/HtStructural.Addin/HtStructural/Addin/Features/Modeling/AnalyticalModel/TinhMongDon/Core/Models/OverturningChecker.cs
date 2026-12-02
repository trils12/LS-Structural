using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

internal static class OverturningChecker
{
	public static List<CheckResult> tXe9u4ZBj9d(FootingResult footingResult_0, FootingConfig footingConfig_0)
	{
		double num = footingConfig_0.GammaTB * footingConfig_0.Df_m * footingConfig_0.Af_m2;
		double num2 = (footingResult_0.SumN_ULS + num) * footingConfig_0.Ly_m / 2.0;
		double num3 = Math.Abs(footingResult_0.SumMx_ULS);
		double num4 = ((num3 <= 0.001) ? 999.0 : (num2 / num3));
		double num5 = (footingResult_0.SumN_ULS + num) * footingConfig_0.Lx_m / 2.0;
		double num6 = Math.Abs(footingResult_0.SumMy_ULS);
		double num7 = ((num6 <= 0.001) ? 999.0 : (num5 / num6));
		footingResult_0.Mcl_x = num2;
		footingResult_0.M_latt_x = num3;
		footingResult_0.ki_x = num4;
		footingResult_0.Mcl_y = num5;
		footingResult_0.M_latt_y = num6;
		footingResult_0.ki_y = num7;
		return new List<CheckResult>
		{
			new CheckResult
			{
				Label = "On dinh lat truc X",
				Formula = "k_x = Mcl_x / M_latt_x ≥ 1.5",
				Substituted = ((num3 <= 0.001) ? $"{num2:F1} / 0 (Khong co moment lat)" : $"({footingResult_0.SumN_ULS:F1} + {num:F1})×{footingConfig_0.Ly_m:F2}/2 / {num3:F1} = {num4:F2}"),
				Value = num4,
				Limit = 1.5,
				Operator = "≥",
				Unit = ""
			},
			new CheckResult
			{
				Label = "On dinh lat truc Y",
				Formula = "k_y = Mcl_y / M_latt_y ≥ 1.5",
				Substituted = ((num6 <= 0.001) ? $"{num5:F1} / 0 (Khong co moment lat)" : $"({footingResult_0.SumN_ULS:F1} + {num:F1})×{footingConfig_0.Lx_m:F2}/2 / {num6:F1} = {num7:F2}"),
				Value = num7,
				Limit = 1.5,
				Operator = "≥",
				Unit = ""
			}
		};
	}
}
