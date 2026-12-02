using System;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

internal static class ColumnCheckReportBuilder
{
	internal static object iJZy8g6dq1DppfihH7bq;

	public static void M4kNK5HU9dm(ColumnDesignRow columnDesignRow_0, ColumnInteractionCalculator? engine = null, double double_0 = 14.5, double double_1 = 350.0, double double_2 = 1.05)
	{
		if (columnDesignRow_0 == null)
		{
			return;
		}
		columnDesignRow_0.Checklist.Clear();
		if (engine == null)
		{
			engine = new ColumnInteractionCalculator
			{
				ConcreteRbMpa = double_0,
				SteelRsMpa = double_1,
				GammaB = 0.85
			};
		}
		engine.ubBNKOhIxjv(columnDesignRow_0);
		double num = ((columnDesignRow_0.WidthMm <= 0.0) ? 300.0 : columnDesignRow_0.WidthMm);
		double num2 = ((columnDesignRow_0.DepthMm <= 0.0) ? 300.0 : columnDesignRow_0.DepthMm);
		double num3 = ((columnDesignRow_0.Height <= 0.0) ? 3600.0 : (columnDesignRow_0.Height * 1000.0));
		double num4 = 0.7 * num3;
		(double, double, double) tuple = engine.T4aNKkGgay2(columnDesignRow_0.AxialN, columnDesignRow_0.MomentMy, columnDesignRow_0.MomentMx);
		double num5 = Math.Max(0.01, tuple.Item1);
		columnDesignRow_0.SafetyFactorFS = Math.Round(num5, 2);
		double value = 1.0 / num5;
		columnDesignRow_0.Checklist.Add(new CheckResult
		{
			Label = "Nén uốn xiên không gian ULS",
			Formula = "(M2/M2u)^α + (M3/M3u)^α ≤ 1.0",
			Substituted = $"FS={num5:F2} (Mu={tuple.Item2:F1} kNm; M={tuple.Item3:F1} kNm; N={columnDesignRow_0.AxialN:F0} kN)",
			Value = Math.Round(value, 2),
			Limit = 1.0,
			Operator = "<=",
			Unit = "-"
		});
		double num6 = num2 / Math.Sqrt(12.0);
		double value2 = num4 / num6;
		columnDesignRow_0.Checklist.Add(new CheckResult
		{
			Label = "Độ mảnh phương X (trục 3)",
			Formula = "λ_x = L0x / rx ≤ [λ] = 120 (Mục 8.1 TCVN)",
			Substituted = $"λ_x = {num4:F0} / {num6:F1} = {value2:F1} ≤ 120",
			Value = Math.Round(value2, 1),
			Limit = 120.0,
			Operator = "<=",
			Unit = "-"
		});
		double num7 = num / Math.Sqrt(12.0);
		double value3 = num4 / num7;
		columnDesignRow_0.Checklist.Add(new CheckResult
		{
			Label = "Độ mảnh phương Y (trục 2)",
			Formula = "λ_y = L0y / ry ≤ [λ] = 120 (Mục 8.1 TCVN)",
			Substituted = $"λ_y = {num4:F0} / {num7:F1} = {value3:F1} ≤ 120",
			Value = Math.Round(value3, 1),
			Limit = 120.0,
			Operator = "<=",
			Unit = "-"
		});
		double value4 = Math.Abs(columnDesignRow_0.MomentMy);
		double value5 = engine.dQfNK4iNOF8(columnDesignRow_0.AxialN);
		columnDesignRow_0.Checklist.Add(new CheckResult
		{
			Label = "Kháng uốn trục phụ M2 (trục 2)",
			Formula = "M2_d ≤ M2_u(N) (có xét uốn dọc & lệch tâm)",
			Substituted = $"M2={value4:F1} kNm ≤ M2u={value5:F1} kNm (tại N={columnDesignRow_0.AxialN:F0} kN)",
			Value = Math.Round(value4, 1),
			Limit = Math.Round(value5, 1),
			Operator = "<=",
			Unit = "kNm"
		});
		double value6 = Math.Abs(columnDesignRow_0.MomentMx);
		double value7 = engine.krQNKEaLt2y(columnDesignRow_0.AxialN);
		columnDesignRow_0.Checklist.Add(new CheckResult
		{
			Label = "Kháng uốn trục chính M3 (trục 3)",
			Formula = "M3_d ≤ M3_u(N) (có xét uốn dọc & lệch tâm)",
			Substituted = $"M3={value6:F1} kNm ≤ M3u={value7:F1} kNm (tại N={columnDesignRow_0.AxialN:F0} kN)",
			Value = Math.Round(value6, 1),
			Limit = Math.Round(value7, 1),
			Operator = "<=",
			Unit = "kNm"
		});
		double num8 = Math.Max(columnDesignRow_0.Vmax, Math.Max(Math.Abs(columnDesignRow_0.ShearVx), Math.Abs(columnDesignRow_0.ShearVy)));
		if (!(num8 > 0.0))
		{
			num8 = Math.Max(10.0, 0.05 * Math.Abs(columnDesignRow_0.AxialN));
		}
		double lFQG2nT6D23 = Math.Max(100.0, Math.Min(num, num2) - 40.0);
		double EtUG2Vk9hIX = 170.0;
		double num9 = 0.85;
		double num10 = double_0 * num9;
		double num11 = double_2 * num9;
		double num12 = 1.0 - 0.01 * num10;
		double num13 = 0.315 * num12 * num10 * num * lFQG2nT6D23 / 1000.0;
		bool flag = num8 <= num13;
		columnDesignRow_0.Checklist.Add(new CheckResult
		{
			Label = "Cắt dải nén nghiêng bê tông",
			Formula = "V_max ≤ 0.3·φw1·φb1·Rb·b·h0 (Mục 8.1.3.1)",
			Substituted = (flag ? $"V={num8:F1} kN ≤ Qb,max={num13:F1} kN (Rb={num10:F1} MPa, b={num:F0}, h0={lFQG2nT6D23:F0})" : $"V={num8:F1} kN > Qb,max={num13:F1} kN => BẮT BUỘC TĂNG TIẾT DIỆN CỘT"),
			Value = Math.Round(num8, 1),
			Limit = Math.Round(num13, 1),
			Operator = "<=",
			Unit = "kN"
		});
		double num14 = Math.Min(0.5, 0.1 * (Math.Max(0.0, columnDesignRow_0.AxialN * 1000.0) / (num11 * num * lFQG2nT6D23)));
		double qEZG2sXm8um = 0.75 * num11 * (1.0 + num14) * num * lFQG2nT6D23 / 1000.0;
		double val = 0.5 * num11 * (1.0 + num14) * num * lFQG2nT6D23 / 1000.0;
		double val2 = 2.5 * num11 * num * lFQG2nT6D23 / 1000.0;
		qEZG2sXm8um = Math.Max(val, Math.Min(val2, qEZG2sXm8um));
		int num15 = ((!(Math.Min(num, num2) < 400.0)) ? 4 : 2);
		int num16 = num15;
		double num17 = 8.0;
		int num18 = 100;
		int num19 = 200;
		(int, double, int, int)[] array = new (int, double, int, int)[10]
		{
			(2, 8.0, 100, 200),
			(2, 8.0, 100, 150),
			(2, 8.0, 100, 100),
			(4, 8.0, 100, 200),
			(4, 8.0, 100, 150),
			(4, 8.0, 100, 100),
			(4, 10.0, 100, 200),
			(4, 10.0, 100, 150),
			(4, 10.0, 100, 100),
			(6, 10.0, 100, 100)
		};
		bool flag2 = false;
		(int, double, int, int)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(int, double, int, int) tuple2 = array2[i];
			if (tuple2.Item1 >= num15)
			{
				double num20 = WbcNKuX6Jer(tuple2.Item1, tuple2.Item2, tuple2.Item3);
				double num21 = WbcNKuX6Jer(tuple2.Item1, tuple2.Item2, tuple2.Item4);
				if (num8 <= num20 && num8 <= num21)
				{
					num16 = tuple2.Item1;
					num17 = tuple2.Item2;
					num18 = tuple2.Item3;
					num19 = tuple2.Item4;
					flag2 = true;
					break;
				}
			}
		}
		if (!flag2)
		{
			num16 = 6;
			num17 = 10.0;
			num18 = 100;
			num19 = 100;
		}
		columnDesignRow_0.StirrupBranches = num16;
		columnDesignRow_0.StirrupDiameter = num17;
		columnDesignRow_0.StirrupSpacingSupport = num18;
		columnDesignRow_0.StirrupSpacingSpan = num19;
		if (num16 > 2 || num17 > 8.0 || num19 < 200)
		{
			columnDesignRow_0.StirrupRecommendation = $"Gợi ý: Cần {num16} nhánh đai d{num17:F0} a{num18}/{num19} để thỏa mãn lực cắt V={num8:F1} kN";
			columnDesignRow_0.StirrupAsw = $"{num16} nhánh d{num17:F0} a{num18}/{num19}";
		}
		else
		{
			columnDesignRow_0.StirrupRecommendation = $"Đai cơ sở 2 nhánh d8a100/200 thỏa mãn an toàn chịu cắt (V={num8:F1} kN)";
			columnDesignRow_0.StirrupAsw = "2 nhánh d8 a100/200";
		}
		double num22 = WbcNKuX6Jer(num16, num17, num18);
		bool flag3 = num8 <= num22;
		columnDesignRow_0.Checklist.Add(new CheckResult
		{
			Label = "Cắt cột vùng GỐI (2 đầu cột)",
			Formula = "V_max ≤ Qb(N) + Qsw (Mục 8.1.3 TCVN 5574:2018)",
			Substituted = ((!flag3) ? $"V={num8:F1} kN > Vcap={num22:F1} kN => Gợi ý: Tăng lên {Math.Max(4, num16)} nhánh d{Math.Max(10.0, num17):F0} a{num18}" : $"V={num8:F1} kN ≤ Vcap={num22:F1} kN (Qb={qEZG2sXm8um:F1} kN, {num16}nh d{num17:F0} a{num18})"),
			Value = Math.Round(num8, 1),
			Limit = Math.Round(num22, 1),
			Operator = "<=",
			Unit = "kN"
		});
		double num23 = WbcNKuX6Jer(num16, num17, num19);
		bool flag4 = num8 <= num23;
		columnDesignRow_0.Checklist.Add(new CheckResult
		{
			Label = "Cắt cột vùng NHỊP (thân cột)",
			Formula = "V_max ≤ Qb(N) + Qsw (Mục 8.1.3 TCVN 5574:2018)",
			Substituted = (flag4 ? $"V={num8:F1} kN ≤ Vcap={num23:F1} kN (Qb={qEZG2sXm8um:F1} kN, {num16}nh d{num17:F0} a{num19})" : $"V={num8:F1} kN > Vcap={num23:F1} kN => Gợi ý: Dày đai nhịp a150 hoặc tăng lên 4 nhánh đai"),
			Value = Math.Round(num8, 1),
			Limit = Math.Round(num23, 1),
			Operator = "<=",
			Unit = "kN"
		});
		double num24 = ((columnDesignRow_0.TotalSteelArea <= 0.0) ? (num * num2 * 0.015) : (columnDesignRow_0.TotalSteelArea * 100.0));
		double value8 = num24 / (num * num2) * 100.0;
		columnDesignRow_0.RatioMu = $"{value8:F2}%";
		columnDesignRow_0.Checklist.Add(new CheckResult
		{
			Label = "Hàm lượng cốt thép dọc toàn phần",
			Formula = "μ_min = 0.40% ≤ μ = Ast/(b·h) ≤ μ_max = 4.00%",
			Substituted = $"μ={value8:F2}% (Ast={num24 / 100.0:F2} cm², b·h={num:F0}x{num2:F0} mm)",
			Value = Math.Round(value8, 2),
			Limit = 4.0,
			Operator = "<=",
			Unit = "%"
		});
		double num25 = ((columnDesignRow_0.BarDiameter <= 0.0) ? 18.0 : columnDesignRow_0.BarDiameter);
		double value9 = Math.Min(15.0 * num25, Math.Min(500.0, Math.Min(num, num2)));
		double value10 = num19;
		columnDesignRow_0.Checklist.Add(new CheckResult
		{
			Label = "Khoảng cách cốt thép đai cột s",
			Formula = "s_nhịp ≤ min(15·d, 500 mm, b)",
			Substituted = $"s={value10:F0} mm ≤ s_max=min({15.0 * num25:F0}, 500, {Math.Min(num, num2):F0})={value9:F0} mm ({num16} nhánh)",
			Value = Math.Round(value10, 0),
			Limit = Math.Round(value9, 0),
			Operator = "<=",
			Unit = "mm"
		});
		bool flag5 = true;
		foreach (CheckResult item in columnDesignRow_0.Checklist)
		{
			if (!item.Pass)
			{
				flag5 = false;
				break;
			}
		}
		columnDesignRow_0.Status = (flag5 ? "PASS" : "TĂNG TIẾT DIỆN");
		double WbcNKuX6Jer(int int_0, double num27, int int_1)
		{
			double num26 = Math.PI * num27 * num27 / 4.0;
			double num28 = (double)int_0 * num26 * EtUG2Vk9hIX / (double)int_1 * (2.0 * lFQG2nT6D23) / 1000.0;
			return qEZG2sXm8um + num28;
		}
	}

	internal static bool dwEixr6dgkV1RgCVFF3s()
	{
		return iJZy8g6dq1DppfihH7bq == null;
	}
}
