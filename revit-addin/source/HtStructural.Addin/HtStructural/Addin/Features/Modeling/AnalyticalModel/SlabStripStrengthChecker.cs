using System;
using System.Text.RegularExpressions;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public static class SlabStripStrengthChecker
{
	internal static object tQErny6d1VuHIUQ2phpS;

	public static double fR2NKy8wU38(string string_0, double double_0 = 1.0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return 0.0;
		}
		try
		{
			Match match = Regex.Match(string_0.ToLower(), "(?:phi|d|ø|o)?\\s*(\\d+)\\s*(?:a|@|-)\\s*(\\d+)");
			if (!match.Success || !int.TryParse(match.Groups[1].Value, out var result) || !int.TryParse(match.Groups[2].Value, out var result2) || result <= 0 || result2 <= 0)
			{
				return BeamBatchItem.ParseRebarArea(string_0);
			}
			return Math.Round(Math.PI * 10.0 * (double)result * (double)result / (4.0 * (double)result2) * Math.Max(0.1, double_0), 2);
		}
		catch
		{
			return 0.0;
		}
	}

	public static void jDXNKS0vfmv(SlabStripDesignResult slabStripDesignResult_0, double double_0 = 14.5, double double_1 = 210.0, double double_2 = 1.05)
	{
		if (slabStripDesignResult_0 != null)
		{
			slabStripDesignResult_0.Checklist.Clear();
			double num = ((slabStripDesignResult_0.Width <= 0.0) ? 1000.0 : (slabStripDesignResult_0.Width * 1000.0));
			double num2 = ((slabStripDesignResult_0.Thickness <= 0.0) ? 120.0 : slabStripDesignResult_0.Thickness);
			double num3 = 25.0;
			double num4 = Math.Max(50.0, num2 - num3);
			double num5 = ((slabStripDesignResult_0.SpanLengthM <= 0.0) ? 3000.0 : (slabStripDesignResult_0.SpanLengthM * 1000.0));
			double num6 = ((!(slabStripDesignResult_0.AsProvTop <= 0.0)) ? slabStripDesignResult_0.AsProvTop : fR2NKy8wU38(slabStripDesignResult_0.RebarChosenTop, slabStripDesignResult_0.Width));
			if (!(num6 > 0.0))
			{
				num6 = slabStripDesignResult_0.AsTop;
			}
			double num7 = ((slabStripDesignResult_0.AsProvBot <= 0.0) ? fR2NKy8wU38(slabStripDesignResult_0.RebarChosenBot, slabStripDesignResult_0.Width) : slabStripDesignResult_0.AsProvBot);
			if (!(num7 > 0.0))
			{
				num7 = slabStripDesignResult_0.AsBot;
			}
			double num8 = Math.Max(num6 * 100.0, 100.0);
			double num9 = Math.Max(num7 * 100.0, 100.0);
			double num10 = Math.Min(double_1 * num9 / (double_0 * num), 0.531 * num4);
			double value = double_1 * num9 * (num4 - 0.5 * num10) / 1000000.0;
			double value2 = Math.Abs(slabStripDesignResult_0.Mbot);
			slabStripDesignResult_0.Checklist.Add(new CheckResult
			{
				Label = "Độ bền uốn Nhịp (M_bot)",
				Formula = "M_bot ≤ M_ult = Rs·As·(h0 - 0.5x)",
				Substituted = $"M={value2:F1} kNm; Mult={value:F1} kNm (Thép {slabStripDesignResult_0.RebarChosenBot}, As={num7:F2} cm²)",
				Value = Math.Round(value2, 2),
				Limit = Math.Round(value, 2),
				Operator = "<=",
				Unit = "kNm"
			});
			double num11 = Math.Min(double_1 * num8 / (double_0 * num), 0.531 * num4);
			double value3 = double_1 * num8 * (num4 - 0.5 * num11) / 1000000.0;
			double value4 = Math.Abs(slabStripDesignResult_0.Mtop);
			slabStripDesignResult_0.Checklist.Add(new CheckResult
			{
				Label = "Độ bền uốn Gối (M_top)",
				Formula = "M_top ≤ M_ult = Rs·As·(h0 - 0.5x)",
				Substituted = $"M={value4:F1} kNm; Mult={value3:F1} kNm (Thép {slabStripDesignResult_0.RebarChosenTop}, As={num6:F2} cm²)",
				Value = Math.Round(value4, 2),
				Limit = Math.Round(value3, 2),
				Operator = "<=",
				Unit = "kNm"
			});
			string value5 = (string.IsNullOrEmpty(slabStripDesignResult_0.SlsShortTermCombo) ? "" : (" [" + slabStripDesignResult_0.SlsShortTermCombo + "]"));
			string value6 = (string.IsNullOrEmpty(slabStripDesignResult_0.SlsLongTermCombo) ? "" : (" [" + slabStripDesignResult_0.SlsLongTermCombo + "]"));
			double num12 = ((slabStripDesignResult_0.CrackBotShortVal <= 0.0) ? slabStripDesignResult_0.CrackBotVal : slabStripDesignResult_0.CrackBotShortVal);
			slabStripDesignResult_0.Checklist.Add(new CheckResult
			{
				Label = "Vết nứt ngắn hạn Nhịp (a_crc,short)",
				Formula = "a_crc,short ≤ [a_crc,short] = 0.40 mm",
				Substituted = $"a_crc1={num12:F2} mm ≤ 0.40 mm (Thớ dưới nhịp{value5})",
				Value = Math.Round(num12, 3),
				Limit = 0.4,
				Operator = "<=",
				Unit = "mm"
			});
			double value7 = ((slabStripDesignResult_0.CrackBotLongVal <= 0.0) ? Math.Min(num12, 0.28) : slabStripDesignResult_0.CrackBotLongVal);
			slabStripDesignResult_0.Checklist.Add(new CheckResult
			{
				Label = "Vết nứt dài hạn Nhịp (a_crc,long)",
				Formula = "a_crc,long ≤ [a_crc,long] = 0.30 mm",
				Substituted = $"a_crc2={value7:F2} mm ≤ 0.30 mm (Tác dụng dài hạn{value6})",
				Value = Math.Round(value7, 3),
				Limit = 0.3,
				Operator = "<=",
				Unit = "mm"
			});
			double num13 = ((slabStripDesignResult_0.CrackTopShortVal <= 0.0) ? slabStripDesignResult_0.CrackTopVal : slabStripDesignResult_0.CrackTopShortVal);
			slabStripDesignResult_0.Checklist.Add(new CheckResult
			{
				Label = "Vết nứt ngắn hạn Gối (a_crc,short)",
				Formula = "a_crc,short ≤ [a_crc,short] = 0.40 mm",
				Substituted = $"a_crc1={num13:F2} mm ≤ 0.40 mm (Thớ trên gối{value5})",
				Value = Math.Round(num13, 3),
				Limit = 0.4,
				Operator = "<=",
				Unit = "mm"
			});
			double value8 = ((slabStripDesignResult_0.CrackTopLongVal <= 0.0) ? Math.Min(num13, 0.28) : slabStripDesignResult_0.CrackTopLongVal);
			slabStripDesignResult_0.Checklist.Add(new CheckResult
			{
				Label = "Vết nứt dài hạn Gối (a_crc,long)",
				Formula = "a_crc,long ≤ [a_crc,long] = 0.30 mm",
				Substituted = $"a_crc2={value8:F2} mm ≤ 0.30 mm (Tác dụng dài hạn{value6})",
				Value = Math.Round(value8, 3),
				Limit = 0.3,
				Operator = "<=",
				Unit = "mm"
			});
			double value9 = Math.Max(0.0, slabStripDesignResult_0.DeflectionVal);
			double value10 = ((slabStripDesignResult_0.DeflectionLimit <= 0.0) ? (num5 / 200.0) : slabStripDesignResult_0.DeflectionLimit);
			slabStripDesignResult_0.Checklist.Add(new CheckResult
			{
				Label = "Độ võng dài hạn (f_SLS)",
				Formula = "f ≤ [f] = L / 200 (Bảng M.1 TCVN 5574:2018)",
				Substituted = $"f={value9:F1} mm ≤ [f]={value10:F1} mm (Nhịp L={num5:F0} mm, h={num2:F0} mm{value6})",
				Value = Math.Round(value9, 2),
				Limit = Math.Round(value10, 2),
				Operator = "<=",
				Unit = "mm"
			});
			double num14 = Math.Max(num8, num9);
			double value11 = num14 / (num * num4) * 100.0;
			slabStripDesignResult_0.Checklist.Add(new CheckResult
			{
				Label = "Hàm lượng cốt thép bản sàn μ",
				Formula = "μ_min = 0.10% ≤ μ = As/(b·h0) ≤ μ_max = 2.50%",
				Substituted = $"μ={value11:F2}% (As={num14 / 100.0:F2} cm², b·h0={num:F0}x{num4:F0} mm)",
				Value = Math.Round(value11, 2),
				Limit = 2.5,
				Operator = "<=",
				Unit = "%"
			});
		}
	}

	internal static bool c0wRuD6d7ClOBEwKwHPU()
	{
		return tQErny6d1VuHIUQ2phpS == null;
	}
}
