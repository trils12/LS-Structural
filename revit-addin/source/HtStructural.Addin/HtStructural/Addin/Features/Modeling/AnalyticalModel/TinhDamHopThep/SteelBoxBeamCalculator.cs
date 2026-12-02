using System;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamHopThep;

public static class SteelBoxBeamCalculator
{
	internal static object g4pJRX6TR8bxuG0grE9U;

	public static SteelBoxBeamCheckResult Calculate(SteelBoxBeamInput input)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		SteelBoxBeamCheckResult steelBoxBeamCheckResult2 = new SteelBoxBeamCheckResult();
		double num = input.FyMpa / Math.Max(0.01, input.GammaM);
		double num2 = 0.58 * num;
		double num3 = num * input.GammaC;
		double num4 = num2 * input.GammaC;
		steelBoxBeamCheckResult2.FydMpa = num;
		steelBoxBeamCheckResult2.FvdMpa = num2;
		double num5 = Math.Max(10.0, input.HeightMm);
		double num6 = Math.Max(10.0, input.WidthMm);
		double num7 = Math.Max(1.0, input.FlangeThicknessMm);
		double num8 = Math.Max(1.0, input.WebThicknessMm);
		double num9 = Math.Max(1.0, num5 - 2.0 * num7);
		double num10 = Math.Max(1.0, num6 - 2.0 * num8);
		double num11 = num6 * num5 - num10 * num9;
		double num12 = (num6 * Math.Pow(num5, 3.0) - num10 * Math.Pow(num9, 3.0)) / 12.0;
		double num13 = (num5 * Math.Pow(num6, 3.0) - num9 * Math.Pow(num10, 3.0)) / 12.0;
		double num14 = num12 / (num5 / 2.0);
		double num15 = num13 / (num6 / 2.0);
		double num16 = num5 / 2.0 - num7 / 2.0;
		double num17 = num6 * num7;
		double num18 = (num5 / 2.0 - num7) / 2.0;
		double num19 = 2.0 * (num5 / 2.0 - num7) * num8;
		double num20 = num17 * num16 + num19 * num18;
		steelBoxBeamCheckResult2.HefMm = num9;
		steelBoxBeamCheckResult2.BefMm = num10;
		steelBoxBeamCheckResult2.AreaGrossMm2 = num11;
		steelBoxBeamCheckResult2.IxMm4 = num12;
		steelBoxBeamCheckResult2.IyMm4 = num13;
		steelBoxBeamCheckResult2.WxMm3 = num14;
		steelBoxBeamCheckResult2.WyMm3 = num15;
		steelBoxBeamCheckResult2.SxMm3 = num20;
		double num21 = Math.Abs(input.ShearForceKn) * 1000.0;
		double num22 = num21 * num20 / (2.0 * num12 * num8);
		double num23 = num22 / Math.Max(0.001, num4);
		steelBoxBeamCheckResult2.TauMpa = num22;
		steelBoxBeamCheckResult2.Checks.Add(new SteelBoxBeamCheckItem
		{
			Index = "1.1",
			Name = "Độ bền chịu cắt ULS",
			Symbol = "τ",
			Formula = "Vy · Sx / (2 · Ix · tw)",
			Substitution = $"({num21:F0} · {num20:F0}) / (2 · {num12:F0} · {num8:F1}) = {num22:F2} MPa ≤ [fv] = fvd·γc = {num2:F2}·{input.GammaC:F2} = {num4:F2} MPa",
			Demand = $"{num22:F2}",
			Capacity = $"[fv] = {num4:F2}",
			CompareText = $"{num22:F2} ≤ {num4:F2}",
			Unit = "MPa",
			Clause = "Điều 8.1.2",
			Ratio = num23,
			State = ((num23 > 1.0) ? SteelBoxCheckState.Fail : SteelBoxCheckState.Pass),
			Note = "Ứng suất tiếp lớn nhất qua 2 vách đứng song song của dầm hộp."
		});
		double num24 = 2.0 * num9 * num8;
		double num25 = num6 * num7;
		double num26 = ((!(num24 <= 0.0)) ? (num25 / num24) : 0.5);
		double num27;
		if (num26 <= 0.5)
		{
			num27 = 1.4;
		}
		else if (num26 < 2.0)
		{
			num27 = ((!(num26 > 1.0)) ? (1.4 + (num26 - 0.5) * -0.11999999999999988 / 0.5) : (1.28 + (num26 - 1.0) * -0.10000000000000009 / 1.0));
		}
		else
		{
			num27 = 1.18;
		}
		double num28 = 1.47;
		double num29;
		if (!(num22 <= 0.5 * num2))
		{
			if (num22 > 0.9 * num2)
			{
				num29 = 0.0;
			}
			else
			{
				double num30 = 1.0 - 3.27 * Math.Pow(num22 / Math.Max(0.01, num), 2.0);
				num29 = ((num30 <= 0.0) ? 0.0 : Math.Sqrt(num30));
			}
		}
		else
		{
			num29 = 1.0;
		}
		double num31 = Math.Max(0.01, num29 * num27);
		steelBoxBeamCheckResult2.AlphaF = num26;
		steelBoxBeamCheckResult2.Cx = num27;
		steelBoxBeamCheckResult2.Cy = num28;
		steelBoxBeamCheckResult2.Beta = num29;
		steelBoxBeamCheckResult2.CxTau = num31;
		double num32 = Math.Abs(input.AxialForceKn) * 1000.0;
		double num33 = Math.Abs(input.MajorMomentKnm) * 1000000.0;
		double num34 = Math.Abs(input.MinorMomentKnm) * 1000000.0;
		double num35 = num32 / num11 + num33 / num14 + num34 / num15;
		double num36 = num35 / Math.Max(0.001, num3);
		steelBoxBeamCheckResult2.SigmaElasticMpa = num35;
		steelBoxBeamCheckResult2.Checks.Add(new SteelBoxBeamCheckItem
		{
			Index = "2.1",
			Name = "Độ bền đàn hồi Cấp 1 (Tham khảo)",
			Symbol = "σ_el",
			Formula = "N/A + Mx/Wx + My/Wy",
			Substitution = $"{num32:F0}/{num11:F0} + {num33:F0}/{num14:F0} + {num34:F0}/{num15:F0} = {num35:F2} MPa ≤ [f] = fyd·γc = {num:F2}·{input.GammaC:F2} = {num3:F2} MPa",
			Demand = $"{num35:F2}",
			Capacity = $"[f] = {num3:F2}",
			CompareText = $"{num35:F2} ≤ {num3:F2}",
			Unit = "MPa",
			Clause = "Điều 8.1.1",
			Ratio = num36,
			State = ((num36 > 1.0) ? SteelBoxCheckState.Fail : SteelBoxCheckState.Pass),
			Note = "Kiểm tra theo lý thuyết đàn hồi không xét khớp dẻo."
		});
		double num37 = num32 / num11 + num33 / (num31 * num14) + num34 / (num28 * num15);
		double num38 = num37 / Math.Max(0.001, num3);
		steelBoxBeamCheckResult2.SigmaPlasticMpa = num37;
		steelBoxBeamCheckResult2.Checks.Add(new SteelBoxBeamCheckItem
		{
			Index = "2.2",
			Name = "Độ bền đàn dẻo Cấp 2",
			Symbol = "σ_pl",
			Formula = "N/A + Mx/(cxτ · Wx) + My/(cy · Wy)",
			Substitution = $"{num32:F0}/{num11:F0} + {num33:F0}/({num31:F3}·{num14:F0}) + {num34:F0}/({num28:F3}·{num15:F0}) = {num37:F2} MPa ≤ [f] = fyd·γc = {num:F2}·{input.GammaC:F2} = {num3:F2} MPa",
			Demand = $"{num37:F2}",
			Capacity = $"[f] = {num3:F2}",
			CompareText = $"{num37:F2} ≤ {num3:F2}",
			Unit = "MPa",
			Clause = "Điều 8.4.3 & Bảng E.1",
			Ratio = num38,
			State = ((num38 > 1.0) ? SteelBoxCheckState.Fail : SteelBoxCheckState.Pass),
			Note = $"αf = {num26:F3}, cx = {num27:F3}, cy = {num28:F3}, β = {num29:F3} → cxτ = {num31:F3}"
		});
		double num39 = Math.Max(100.0, input.EffectiveLengthM * 1000.0);
		double num40 = num39 / num6 * Math.Sqrt(num / Math.Max(1.0, input.ElasticModulusMpa));
		double num41 = num6 / num7;
		double num42 = num5 / num6;
		double num43 = 0.35 + 0.0032 * num41 + (0.76 - 0.02 * num41) * num42;
		double num44 = num40 / Math.Max(0.001, num43);
		steelBoxBeamCheckResult2.LambdaBarB = num40;
		steelBoxBeamCheckResult2.LambdaBarUb = num43;
		steelBoxBeamCheckResult2.Checks.Add(new SteelBoxBeamCheckItem
		{
			Index = "3.1",
			Name = "Ổn định tổng thể dầm hộp ngoài MP",
			Symbol = "λ\u0304_b",
			Formula = "(Ly/B) · √(fyd/E)",
			Substitution = $"({num39:F0}/{num6:F1}) · √({num:F1}/{input.ElasticModulusMpa:F0}) = {num40:F3} ≤ [λ\u0304_ub] = 0.35 + 0.0032·({num41:F1}) + (0.76 - 0.02·({num41:F1}))·({num42:F2}) = {num43:F3}",
			Demand = $"{num40:F3}",
			Capacity = $"[λ\u0304_ub] = {num43:F3}",
			CompareText = $"{num40:F3} ≤ {num43:F3}",
			Unit = "—",
			Clause = "Bảng 12",
			Ratio = num44,
			State = ((num44 > 1.0) ? SteelBoxCheckState.Fail : SteelBoxCheckState.Pass),
			Note = $"Giới hạn λ\u0304_ub = 0.35 + 0.0032·(B/tf) + (0.76 - 0.02·(B/tf))·(H/B) = {num43:F3}"
		});
		double num45 = num9 / num8 * Math.Sqrt(num / Math.Max(1.0, input.ElasticModulusMpa));
		double num46 = 3.2;
		double num47 = num45 / num46;
		steelBoxBeamCheckResult2.LambdaBarW = num45;
		steelBoxBeamCheckResult2.LambdaBarUw = num46;
		steelBoxBeamCheckResult2.Checks.Add(new SteelBoxBeamCheckItem
		{
			Index = "4.1",
			Name = "Ổn định cục bộ bản bụng",
			Symbol = "λ\u0304_w",
			Formula = "(hef/tw) · √(fyd/E)",
			Substitution = $"({num9:F1}/{num8:F1}) · √({num:F1}/{input.ElasticModulusMpa:F0}) = {num45:F3} ≤ [λ\u0304_uw] = {num46:F2}",
			Demand = $"{num45:F3}",
			Capacity = $"[λ\u0304_uw] = {num46:F2}",
			CompareText = $"{num45:F3} ≤ {num46:F2}",
			Unit = "—",
			Clause = "Điều 8.5.8",
			Ratio = num47,
			State = ((num47 > 1.0) ? SteelBoxCheckState.Fail : SteelBoxCheckState.Pass),
			Note = $"Giới hạn độ mảnh bản bụng dầm hộp dẻo λ\u0304_uw = {num46:F2}"
		});
		double num48 = num10 / num7 * Math.Sqrt(num / Math.Max(1.0, input.ElasticModulusMpa));
		double num49 = 0.675 + 0.15 * num45;
		double num50 = num48 / Math.Max(0.001, num49);
		steelBoxBeamCheckResult2.LambdaBarF = num48;
		steelBoxBeamCheckResult2.LambdaBarUf = num49;
		steelBoxBeamCheckResult2.Checks.Add(new SteelBoxBeamCheckItem
		{
			Index = "5.1",
			Name = "Ổn định cục bộ bản cánh nén",
			Symbol = "λ\u0304_f",
			Formula = "(bef/tf) · √(fyd/E)",
			Substitution = $"({num10:F1}/{num7:F1}) · √({num:F1}/{input.ElasticModulusMpa:F0}) = {num48:F3} ≤ [λ\u0304_uf] = 0.675 + 0.15·{num45:F2} = {num49:F3}",
			Demand = $"{num48:F3}",
			Capacity = $"[λ\u0304_uf] = {num49:F3}",
			CompareText = $"{num48:F3} ≤ {num49:F3}",
			Unit = "—",
			Clause = "Điều 8.5.19",
			Ratio = num50,
			State = ((num50 > 1.0) ? SteelBoxCheckState.Fail : SteelBoxCheckState.Pass),
			Note = $"Giới hạn λ\u0304_uf = 0.675 + 0.15·λ\u0304_w = {num49:F3}"
		});
		double num51 = 0.0;
		bool flag = false;
		int[] array = new int[5] { 0, 2, 3, 4, 5 };
		foreach (int num52 in array)
		{
			if (num52 < steelBoxBeamCheckResult2.Checks.Count)
			{
				SteelBoxBeamCheckItem steelBoxBeamCheckItem2 = steelBoxBeamCheckResult2.Checks[num52];
				if (steelBoxBeamCheckItem2.Ratio.HasValue && !(steelBoxBeamCheckItem2.Ratio.Value <= num51))
				{
					num51 = steelBoxBeamCheckItem2.Ratio.Value;
				}
				if (steelBoxBeamCheckItem2.State == SteelBoxCheckState.Fail)
				{
					flag = true;
				}
			}
		}
		steelBoxBeamCheckResult2.MaxRatio = num51;
		steelBoxBeamCheckResult2.OverallState = (flag ? SteelBoxCheckState.Fail : SteelBoxCheckState.Pass);
		steelBoxBeamCheckResult2.SummaryText = $"Max Ratio = {num51 * 100.0:F1}% (Cấp 2 ULS Strength: {num38 * 100.0:F1}%, LTB: {num44 * 100.0:F1}%, Shear: {num23 * 100.0:F1}%)";
		steelBoxBeamCheckResult2.FullExplanationMarkdown = PisxgBNP0pb(input, steelBoxBeamCheckResult2);
		FshxgvtOWr4(input, steelBoxBeamCheckResult2);
		return steelBoxBeamCheckResult2;
	}

	private static void FshxgvtOWr4(object object_1, SteelBoxBeamCheckResult steelBoxBeamCheckResult_0)
	{
		steelBoxBeamCheckResult_0.ExplanationSteps.Clear();
		int num = 1;
		foreach (SteelBoxBeamCheckItem check in steelBoxBeamCheckResult_0.Checks)
		{
			SteelBoxBeamCalcStep item = new SteelBoxBeamCalcStep
			{
				Index = $"{num++}",
				Title = check.Name,
				Clause = check.Clause,
				Formula = check.Symbol + " = " + check.Formula,
				Substitution = check.Substitution,
				Evaluation = $"{check.CompareText} {check.Unit} → {check.StatusText} (Tỷ số = {check.RatioPercentText})",
				State = check.State,
				Note = check.Note
			};
			steelBoxBeamCheckResult_0.ExplanationSteps.Add(item);
		}
	}

	private static string PisxgBNP0pb(SteelBoxBeamInput steelBoxBeamInput_0, SteelBoxBeamCheckResult steelBoxBeamCheckResult_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(52, 4, stringBuilder2);
		handler.AppendLiteral("# THUYẾT MINH KIỂM TOÁN DẦM THÉP HỘP CẤP 2 (BOX ");
		handler.AppendFormatted(steelBoxBeamInput_0.HeightMm, "0");
		handler.AppendLiteral("x");
		handler.AppendFormatted(steelBoxBeamInput_0.WidthMm, "0");
		handler.AppendLiteral("x");
		handler.AppendFormatted(steelBoxBeamInput_0.WebThicknessMm, "0.##");
		handler.AppendLiteral("x");
		handler.AppendFormatted(steelBoxBeamInput_0.FlangeThicknessMm, "0.##");
		handler.AppendLiteral(")");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder.AppendLine("### THEO TIÊU CHUẨN QUỐC GIA TCVN 5575:2024");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("---");
		stringBuilder.AppendLine("## PHẦN A: THÔNG SỐ ĐẦU VÀO VÀ ĐẶC TRƯNG HÌNH HỌC");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("### I. THÔNG SỐ KÍCH THƯỚC TIẾT DIỆN");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(48, 1, stringBuilder2);
		handler.AppendLiteral("- **H** (Chiều cao tiết diện): $H = ");
		handler.AppendFormatted(steelBoxBeamInput_0.HeightMm, "F1");
		handler.AppendLiteral(" \\text{ mm}$");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(49, 1, stringBuilder2);
		handler.AppendLiteral("- **B** (Chiều rộng tiết diện): $B = ");
		handler.AppendFormatted(steelBoxBeamInput_0.WidthMm, "F1");
		handler.AppendLiteral(" \\text{ mm}$");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(53, 1, stringBuilder2);
		handler.AppendLiteral("- **$t_f$** (Chiều dày bản cánh): $t_f = ");
		handler.AppendFormatted(steelBoxBeamInput_0.FlangeThicknessMm, "F1");
		handler.AppendLiteral(" \\text{ mm}$");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(53, 1, stringBuilder2);
		handler.AppendLiteral("- **$t_w$** (Chiều dày bản bụng): $t_w = ");
		handler.AppendFormatted(steelBoxBeamInput_0.WebThicknessMm, "F1");
		handler.AppendLiteral(" \\text{ mm}$");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(56, 2, stringBuilder2);
		handler.AppendLiteral("- **L** (Chiều dài nhịp): $L = ");
		handler.AppendFormatted(steelBoxBeamInput_0.SpanM * 1000.0, "F1");
		handler.AppendLiteral(" \\text{ mm} = ");
		handler.AppendFormatted(steelBoxBeamInput_0.SpanM, "F2");
		handler.AppendLiteral(" \\text{ m}$");
		stringBuilder8.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(82, 2, stringBuilder2);
		handler.AppendLiteral("- **$L_y$** (Chiều dài unbraced ngoài mặt phẳng): $L_y = ");
		handler.AppendFormatted(steelBoxBeamInput_0.EffectiveLengthM * 1000.0, "F1");
		handler.AppendLiteral(" \\text{ mm} = ");
		handler.AppendFormatted(steelBoxBeamInput_0.EffectiveLengthM, "F2");
		handler.AppendLiteral(" \\text{ m}$");
		stringBuilder9.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("### II. THÔNG SỐ VẬT LIỆU (MÁC THÉP " + steelBoxBeamInput_0.MaterialPresetName + ")");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(48, 1, stringBuilder2);
		handler.AppendLiteral("- Giới hạn chảy tiêu chuẩn: $f_y = ");
		handler.AppendFormatted(steelBoxBeamInput_0.FyMpa, "F1");
		handler.AppendLiteral(" \\text{ MPa}$");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(39, 1, stringBuilder2);
		handler.AppendLiteral("- Hệ số tin cậy vật liệu: $\\gamma_m = ");
		handler.AppendFormatted(steelBoxBeamInput_0.GammaM, "F2");
		handler.AppendLiteral("$");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(70, 1, stringBuilder2);
		handler.AppendLiteral("- Cường độ tính toán uốn-nén: $f_{yd} = f_y / \\gamma_m = ");
		handler.AppendFormatted(steelBoxBeamCheckResult_0.FydMpa, "F2");
		handler.AppendLiteral(" \\text{ MPa}$");
		stringBuilder12.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder13 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(74, 1, stringBuilder2);
		handler.AppendLiteral("- Cường độ tính toán chịu cắt: $f_{vd} = 0.58 \\cdot f_{yd} = ");
		handler.AppendFormatted(steelBoxBeamCheckResult_0.FvdMpa, "F2");
		handler.AppendLiteral(" \\text{ MPa}$");
		stringBuilder13.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder14 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
		handler.AppendLiteral("- Mô-đun đàn hồi: $E = ");
		handler.AppendFormatted(steelBoxBeamInput_0.ElasticModulusMpa, "F0");
		handler.AppendLiteral(" \\text{ MPa}$");
		stringBuilder14.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder15 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(41, 1, stringBuilder2);
		handler.AppendLiteral("- Hệ số điều kiện làm việc: $\\gamma_c = ");
		handler.AppendFormatted(steelBoxBeamInput_0.GammaC, "F2");
		handler.AppendLiteral("$");
		stringBuilder15.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("### III. NỘI LỰC TÍNH TOÁN (ULS)");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder16 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(32, 1, stringBuilder2);
		handler.AppendLiteral("- Lực dọc nén: $N = ");
		handler.AppendFormatted(steelBoxBeamInput_0.AxialForceKn, "F2");
		handler.AppendLiteral(" \\text{ kN}$");
		stringBuilder16.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder17 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(30, 1, stringBuilder2);
		handler.AppendLiteral("- Lực cắt: $V_y = ");
		handler.AppendFormatted(steelBoxBeamInput_0.ShearForceKn, "F2");
		handler.AppendLiteral(" \\text{ kN}$");
		stringBuilder17.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder18 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(45, 1, stringBuilder2);
		handler.AppendLiteral("- Mô-men uốn trục mạnh: $M_x = ");
		handler.AppendFormatted(steelBoxBeamInput_0.MajorMomentKnm, "F2");
		handler.AppendLiteral(" \\text{ kN.m}$");
		stringBuilder18.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder19 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(44, 1, stringBuilder2);
		handler.AppendLiteral("- Mô-men uốn trục yếu: $M_y = ");
		handler.AppendFormatted(steelBoxBeamInput_0.MinorMomentKnm, "F2");
		handler.AppendLiteral(" \\text{ kN.m}$");
		stringBuilder19.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("### IV. ĐẶC TRƯNG HÌNH HỌC TIẾT DIỆN (GROSS)");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder20 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(67, 2, stringBuilder2);
		handler.AppendLiteral("1. Diện tích tiết diện: $A_{gross} = ");
		handler.AppendFormatted(steelBoxBeamCheckResult_0.AreaGrossMm2, "F2");
		handler.AppendLiteral(" \\text{ mm}^2 = ");
		handler.AppendFormatted(steelBoxBeamCheckResult_0.AreaGrossMm2 / 100.0, "F2");
		handler.AppendLiteral(" \\text{ cm}^2$");
		stringBuilder20.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder21 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(68, 2, stringBuilder2);
		handler.AppendLiteral("2. Mô-men quán tính trục mạnh: $I_x = ");
		handler.AppendFormatted(steelBoxBeamCheckResult_0.IxMm4, "F2");
		handler.AppendLiteral(" \\text{ mm}^4 = ");
		handler.AppendFormatted(steelBoxBeamCheckResult_0.IxMm4 / 10000.0, "F2");
		handler.AppendLiteral(" \\text{ cm}^4$");
		stringBuilder21.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder22 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(67, 2, stringBuilder2);
		handler.AppendLiteral("3. Mô-men quán tính trục yếu: $I_y = ");
		handler.AppendFormatted(steelBoxBeamCheckResult_0.IyMm4, "F2");
		handler.AppendLiteral(" \\text{ mm}^4 = ");
		handler.AppendFormatted(steelBoxBeamCheckResult_0.IyMm4 / 10000.0, "F2");
		handler.AppendLiteral(" \\text{ cm}^4$");
		stringBuilder22.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder23 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(66, 2, stringBuilder2);
		handler.AppendLiteral("4. Mô-men kháng uốn thớ nén: $W_x = ");
		handler.AppendFormatted(steelBoxBeamCheckResult_0.WxMm3, "F2");
		handler.AppendLiteral(" \\text{ mm}^3 = ");
		handler.AppendFormatted(steelBoxBeamCheckResult_0.WxMm3 / 1000.0, "F2");
		handler.AppendLiteral(" \\text{ cm}^3$");
		stringBuilder23.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder24 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(67, 2, stringBuilder2);
		handler.AppendLiteral("5. Mô-men kháng uốn trục yếu: $W_y = ");
		handler.AppendFormatted(steelBoxBeamCheckResult_0.WyMm3, "F2");
		handler.AppendLiteral(" \\text{ mm}^3 = ");
		handler.AppendFormatted(steelBoxBeamCheckResult_0.WyMm3 / 1000.0, "F2");
		handler.AppendLiteral(" \\text{ cm}^3$");
		stringBuilder24.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder25 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(71, 2, stringBuilder2);
		handler.AppendLiteral("6. Mô-men tĩnh của nửa tiết diện: $S_x = ");
		handler.AppendFormatted(steelBoxBeamCheckResult_0.SxMm3, "F2");
		handler.AppendLiteral(" \\text{ mm}^3 = ");
		handler.AppendFormatted(steelBoxBeamCheckResult_0.SxMm3 / 1000.0, "F2");
		handler.AppendLiteral(" \\text{ cm}^3$");
		stringBuilder25.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("---");
		stringBuilder.AppendLine("## PHẦN B: KIỂM TOÁN CÁC ĐIỀU KIỆN THEO TCVN 5575:2024");
		stringBuilder.AppendLine();
		foreach (SteelBoxBeamCheckItem check in steelBoxBeamCheckResult_0.Checks)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder26 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(4, 1, stringBuilder2);
			handler.AppendLiteral("### ");
			handler.AppendFormatted(check.Name);
			stringBuilder26.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder27 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(18, 1, stringBuilder2);
			handler.AppendLiteral("- **Tiêu chuẩn**: ");
			handler.AppendFormatted(check.StandardClause);
			stringBuilder27.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder28 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(19, 1, stringBuilder2);
			handler.AppendLiteral("- **Công thức**: `");
			handler.AppendFormatted(check.Formula);
			handler.AppendLiteral("`");
			stringBuilder28.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder29 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(75, 2, stringBuilder2);
			handler.AppendLiteral("- **Giá trị tính toán (Demand)**: `");
			handler.AppendFormatted(check.Demand);
			handler.AppendLiteral("` | **Khả năng chịu lực (Capacity)**: `");
			handler.AppendFormatted(check.Capacity);
			handler.AppendLiteral("`");
			stringBuilder29.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder30 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(34, 2, stringBuilder2);
			handler.AppendLiteral("- **Tỷ số huy động**: **");
			handler.AppendFormatted(check.Ratio.HasValue ? $"{check.Ratio.Value * 100.0:F2}%" : "—");
			handler.AppendLiteral("** -> **");
			handler.AppendFormatted(check.StateText);
			handler.AppendLiteral("**");
			stringBuilder30.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder31 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
			handler.AppendLiteral("- *Ghi chú*: ");
			handler.AppendFormatted(check.Description);
			stringBuilder31.AppendLine(ref handler);
			stringBuilder.AppendLine();
		}
		stringBuilder.AppendLine("---");
		stringBuilder.AppendLine("## KẾT LUẬN CHUNG");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder32 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(40, 1, stringBuilder2);
		handler.AppendLiteral("- Tỷ số huy động cực hạn lớn nhất: **");
		handler.AppendFormatted(steelBoxBeamCheckResult_0.MaxRatio * 100.0, "F1");
		handler.AppendLiteral("%**");
		stringBuilder32.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder33 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
		handler.AppendLiteral("- Trạng thái tổng kết cấu kiện: **");
		handler.AppendFormatted(steelBoxBeamCheckResult_0.OverallText);
		handler.AppendLiteral("**");
		stringBuilder33.AppendLine(ref handler);
		if (steelBoxBeamCheckResult_0.OverallState == SteelBoxCheckState.Pass)
		{
			stringBuilder.AppendLine("=> Tiết diện dầm hộp đảm bảo đầy đủ các điều kiện bền và ổn định theo TCVN 5575:2024.");
		}
		else
		{
			stringBuilder.AppendLine("=> Tiết diện dầm hộp KHÔNG ĐẠT yêu cầu chịu lực. Đề xuất phương án tăng chiều cao hoặc chiều dày thành hộp.");
		}
		return stringBuilder.ToString();
	}

	internal static bool Tc1uwi6TJDKvGRM3wvPj()
	{
		return g4pJRX6TR8bxuG0grE9U == null;
	}
}
