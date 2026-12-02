using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

internal static class SoilPressureChecker
{
	public static List<CheckResult> b2v91CcbsTM(FootingResult footingResult_0, FootingConfig footingConfig_0)
	{
		double num = footingConfig_0.GammaTB * footingConfig_0.Df_m;
		double num2 = footingResult_0.SumN_SLS / footingConfig_0.Af_m2;
		double num3 = num2 + num;
		double num4 = num2 + Math.Abs(footingResult_0.SumMx_SLS) / footingConfig_0.Wx_m3 + Math.Abs(footingResult_0.SumMy_SLS) / footingConfig_0.Wy_m3 + num;
		double num5 = num2 - Math.Abs(footingResult_0.SumMx_SLS) / footingConfig_0.Wx_m3 - Math.Abs(footingResult_0.SumMy_SLS) / footingConfig_0.Wy_m3 + num;
		footingResult_0.ptb = num3;
		footingResult_0.pmax = num4;
		footingResult_0.pmin = num5;
		double num6 = num;
		double num7 = footingResult_0.SumN_ULS / footingConfig_0.Af_m2;
		footingResult_0.pmax_ULS = num7 + Math.Abs(footingResult_0.SumMx_ULS) / footingConfig_0.Wx_m3 + Math.Abs(footingResult_0.SumMy_ULS) / footingConfig_0.Wy_m3 + num6;
		return new List<CheckResult>
		{
			new CheckResult
			{
				Label = "p_tb ≤ R",
				Formula = "p_tb = N/Af + γ_tb×Df ≤ R",
				Substituted = $"{footingResult_0.SumN_SLS:F1}/({footingConfig_0.Lx_m:F2}×{footingConfig_0.Ly_m:F2}) + {footingConfig_0.GammaTB:F1}×{footingConfig_0.Df_m:F2} = {num3:F1}",
				Value = num3,
				Limit = footingResult_0.R_kN_m2,
				Operator = "≤",
				Unit = "kN/m2"
			},
			new CheckResult
			{
				Label = "p_max ≤ 1.2R",
				Formula = "p_max = N/Af + |Mx|/Wx + |My|/Wy + γ_tb×Df ≤ 1.2R",
				Substituted = $"{num2:F1} + {Math.Abs(footingResult_0.SumMx_SLS):F1}/{footingConfig_0.Wx_m3:F2} + {Math.Abs(footingResult_0.SumMy_SLS):F1}/{footingConfig_0.Wy_m3:F2} + {num:F1} = {num4:F1}",
				Value = num4,
				Limit = 1.2 * footingResult_0.R_kN_m2,
				Operator = "≤",
				Unit = "kN/m2"
			},
			new CheckResult
			{
				Label = "p_min ≥ 0",
				Formula = "p_min = N/Af - |Mx|/Wx - |My|/Wy + γ_tb×Df ≥ 0",
				Substituted = $"{num2:F1} - {Math.Abs(footingResult_0.SumMx_SLS):F1}/{footingConfig_0.Wx_m3:F2} - {Math.Abs(footingResult_0.SumMy_SLS):F1}/{footingConfig_0.Wy_m3:F2} + {num:F1} = {num5:F1}",
				Value = num5,
				Limit = 0.0,
				Operator = "≥",
				Unit = "kN/m2"
			}
		};
	}
}
