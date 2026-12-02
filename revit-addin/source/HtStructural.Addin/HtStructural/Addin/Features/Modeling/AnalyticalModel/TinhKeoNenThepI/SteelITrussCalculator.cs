using System;
using System.Collections.Generic;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepI;

public static class SteelITrussCalculator
{
	private static readonly double[] qDjMai1WQjw;

	private static readonly double[] BnwMaetbtrt;

	private static readonly double[] e2KMal4brqn;

	private static readonly double[] woEMaMVUk8A;

	private static object W6873TQKcNPhe4S7Dpvs;

	public static double ehGMaCcqecw(double double_3, char char_0 = 'c')
	{
		if (double.IsNaN(double_3) || double.IsInfinity(double_3))
		{
			return 0.001;
		}
		double[] array = char.ToLowerInvariant(char_0) switch
		{
			'a' => BnwMaetbtrt, 
			'b' => e2KMal4brqn, 
			_ => woEMaMVUk8A, 
		};
		if (double_3 > qDjMai1WQjw[0])
		{
			if (double_3 < qDjMai1WQjw[qDjMai1WQjw.Length - 1])
			{
				int num = 0;
				while (true)
				{
					if (num < qDjMai1WQjw.Length - 1)
					{
						if (!(double_3 < qDjMai1WQjw[num]) && double_3 <= qDjMai1WQjw[num + 1])
						{
							break;
						}
						num++;
						continue;
					}
					return 1.0;
				}
				double num2 = qDjMai1WQjw[num];
				double num3 = qDjMai1WQjw[num + 1];
				double num4 = array[num];
				double num5 = array[num + 1];
				return num4 + (double_3 - num2) * (num5 - num4) / (num3 - num2);
			}
			double num6 = qDjMai1WQjw[qDjMai1WQjw.Length - 1];
			return array[^1] * Math.Pow(num6 / double_3, 2.0);
		}
		return 1.0;
	}

	public static SteelITrussCheckResult Calculate(SteelITrussInput input)
	{
		if (input != null)
		{
			SteelITrussCheckResult steelITrussCheckResult2 = new SteelITrussCheckResult();
			List<SteelITrussCheckSummaryItem> list = new List<SteelITrussCheckSummaryItem>();
			if (double.IsNaN(input.AxialForceNKn) || double.IsInfinity(input.AxialForceNKn) || !(input.HeightHMm > 0.0) || input.FlangeWidthBMm <= 0.0 || input.WebThicknessTwMm <= 0.0 || input.FlangeThicknessTfMm <= 0.0)
			{
				steelITrussCheckResult2.OverallState = SteelITrussCheckState.Fail;
				steelITrussCheckResult2.MaxRatio = 999.0;
				steelITrussCheckResult2.MaxRatioCheckName = "Dữ liệu không hợp lệ (NaN hoặc kích thước <= 0)";
				return steelITrussCheckResult2;
			}
			double fyMpa = input.FyMpa;
			double value = ((input.GammaM <= 0.0) ? 1.05 : input.GammaM);
			double fydMpa = input.FydMpa;
			double num = ((input.ElasticModulusMpa <= 0.0) ? 206000.0 : input.ElasticModulusMpa);
			double num2 = ((input.GammaC <= 0.0) ? 0.9 : input.GammaC);
			double num3 = fydMpa * num2;
			double num4 = ((input.HeightHMm <= 0.0) ? 268.0 : input.HeightHMm);
			double num5 = ((!(input.FlangeWidthBMm <= 0.0)) ? input.FlangeWidthBMm : 212.0);
			double num6 = ((input.WebThicknessTwMm <= 0.0) ? 5.0 : input.WebThicknessTwMm);
			double num7 = ((input.FlangeThicknessTfMm <= 0.0) ? 10.0 : input.FlangeThicknessTfMm);
			double num8 = num4 - 2.0 * num7;
			if (!(num8 > 0.0))
			{
				num8 = num4 * 0.5;
			}
			double num9 = (num5 - num6) / 2.0;
			if (!(num9 > 0.0))
			{
				num9 = num5 * 0.5;
			}
			double num10 = (2.0 * num5 * num7 + num8 * num6) / 100.0;
			if (num10 <= 0.0)
			{
				num10 = 0.01;
			}
			double num11 = (num6 * Math.Pow(num8, 3.0) / 12.0 + 2.0 * (num5 * Math.Pow(num7, 3.0) / 12.0 + num5 * num7 * Math.Pow(num8 / 2.0 + num7 / 2.0, 2.0))) / 10000.0;
			double num12 = (num8 * Math.Pow(num6, 3.0) / 12.0 + 2.0 * (num7 * Math.Pow(num5, 3.0) / 12.0)) / 10000.0;
			double num13 = Math.Sqrt(Math.Max(0.0001, num11 / num10));
			double num14 = Math.Sqrt(Math.Max(0.0001, num12 / num10));
			steelITrussCheckResult2.Props.HeightHMm = num4;
			steelITrussCheckResult2.Props.FlangeWidthBMm = num5;
			steelITrussCheckResult2.Props.WebThicknessTwMm = num6;
			steelITrussCheckResult2.Props.FlangeThicknessTfMm = num7;
			steelITrussCheckResult2.Props.WebHeightHwMm = num8;
			steelITrussCheckResult2.Props.BefMm = num9;
			steelITrussCheckResult2.Props.GrossAreaCm2 = Math.Round(num10, 2);
			steelITrussCheckResult2.Props.IxCm4 = Math.Round(num11, 2);
			steelITrussCheckResult2.Props.IyCm4 = Math.Round(num12, 2);
			steelITrussCheckResult2.Props.RadiusIxCm = Math.Round(num13, 2);
			steelITrussCheckResult2.Props.RadiusIyCm = Math.Round(num14, 2);
			double num15 = ((input.LengthM <= 0.0) ? 1.0 : input.LengthM);
			double num16 = ((input.MuX <= 0.0) ? 1.0 : input.MuX);
			double num17 = ((input.MuY <= 0.0) ? 1.0 : input.MuY);
			double num18 = num16 * num15;
			double num19 = num17 * num15;
			steelITrussCheckResult2.LengthXM = Math.Round(num18, 2);
			steelITrussCheckResult2.LengthYM = Math.Round(num19, 2);
			double num20 = num18 * 100.0 / num13;
			double num21 = num19 * 100.0 / num14;
			double num22 = Math.Max(num20, num21);
			steelITrussCheckResult2.LamX = Math.Round(num20, 2);
			steelITrussCheckResult2.LamY = Math.Round(num21, 2);
			steelITrussCheckResult2.LamMax = Math.Round(num22, 2);
			double num23 = num20 * Math.Sqrt(fydMpa / num);
			double num24 = num21 * Math.Sqrt(fydMpa / num);
			double num25 = Math.Max(num23, num24);
			steelITrussCheckResult2.LamBarX = Math.Round(num23, 3);
			steelITrussCheckResult2.LamBarY = Math.Round(num24, 3);
			steelITrussCheckResult2.LamBarMax = Math.Round(num25, 3);
			double axialForceNKn = input.AxialForceNKn;
			double num26 = 0.0;
			string text = string.Empty;
			bool flag = true;
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(47, 1, stringBuilder2);
			handler.AppendLiteral("=== KẾT QUẢ KIỂM TOÁN CẤU KIỆN THÉP CHỮ I: ");
			handler.AppendFormatted(input.SectionName);
			handler.AppendLiteral(" ===");
			stringBuilder3.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(43, 3, stringBuilder2);
			handler.AppendLiteral("Thanh số: ");
			handler.AppendFormatted(input.MemberLabel);
			handler.AppendLiteral(" | Vị trí: ");
			handler.AppendFormatted(input.StationM, "F2");
			handler.AppendLiteral(" m | Chiều dài: L = ");
			handler.AppendFormatted(num15, "F2");
			handler.AppendLiteral(" m");
			stringBuilder4.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(60, 5, stringBuilder2);
			handler.AppendLiteral("Kích thước: H = ");
			handler.AppendFormatted(num4, "F0");
			handler.AppendLiteral(" mm, B = ");
			handler.AppendFormatted(num5, "F0");
			handler.AppendLiteral(" mm, tw = ");
			handler.AppendFormatted(num6, "F1");
			handler.AppendLiteral(" mm, tf = ");
			handler.AppendFormatted(num7, "F1");
			handler.AppendLiteral(" mm => A = ");
			handler.AppendFormatted(num10, "F2");
			handler.AppendLiteral(" cm²");
			stringBuilder5.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(38, 2, stringBuilder2);
			handler.AppendLiteral("Bán kính quán tính: ix = ");
			handler.AppendFormatted(num13, "F2");
			handler.AppendLiteral(" cm, iy = ");
			handler.AppendFormatted(num14, "F2");
			handler.AppendLiteral(" cm");
			stringBuilder6.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(51, 4, stringBuilder2);
			handler.AppendLiteral("Chiều dài tính toán: L0x = ");
			handler.AppendFormatted(num18, "F2");
			handler.AppendLiteral(" m (μx=");
			handler.AppendFormatted(num16);
			handler.AppendLiteral("), L0y = ");
			handler.AppendFormatted(num19, "F2");
			handler.AppendLiteral(" m (μy=");
			handler.AppendFormatted(num17);
			handler.AppendLiteral(")");
			stringBuilder7.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(32, 3, stringBuilder2);
			handler.AppendLiteral("Độ mảnh: λx = ");
			handler.AppendFormatted(num20, "F2");
			handler.AppendLiteral(", λy = ");
			handler.AppendFormatted(num21, "F2");
			handler.AppendLiteral(" => λmax = ");
			handler.AppendFormatted(num22, "F2");
			stringBuilder8.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(39, 2, stringBuilder2);
			handler.AppendLiteral("Nội lực ULS: Tổ hợp = ");
			handler.AppendFormatted(input.ComboName);
			handler.AppendLiteral(", Lực dọc N = ");
			handler.AppendFormatted(axialForceNKn, "F2");
			handler.AppendLiteral(" kN");
			stringBuilder9.AppendLine(ref handler);
			List<SteelITrussCheckItem> list2 = new List<SteelITrussCheckItem>();
			List<SteelITrussCalcStep> list3 = new List<SteelITrussCalcStep>();
			if (axialForceNKn <= 0.0)
			{
				if (axialForceNKn >= 0.0)
				{
					double num27 = (steelITrussCheckResult2.LamLimit = ((input.LamLimitTens <= 0.0) ? 400.0 : input.LamLimitTens));
					steelITrussCheckResult2.PhiMin = 1.0;
					steelITrussCheckResult2.StressMpa = 0.0;
					steelITrussCheckResult2.StressLimitMpa = num3;
					steelITrussCheckResult2.FsRatio = 0.0;
					steelITrussCheckResult2.IsLocalStable = true;
					double num29 = ((num27 <= 0.0) ? 999.0 : (num22 / num27));
					SteelITrussCheckItem steelITrussCheckItem2 = new SteelITrussCheckItem
					{
						Index = 1,
						Name = "Độ mảnh giới hạn (N = 0)",
						Symbol = "λmax (Kiểm tra λmax ≤ [λu])",
						Formula = "λmax = max(λx, λy) ≤ [λu]",
						Substitution = $"max({num20:F1}, {num21:F1}) = {num22:F1} ≤ [λu] = {num27:F0}",
						Demand = $"{num22:F1}",
						Capacity = $"[λu] = {num27:F0}",
						Unit = "—",
						Ratio = num29,
						State = ((num22 > num27) ? SteelITrussCheckState.Fail : SteelITrussCheckState.Pass),
						Clause = "TCVN 5575:2024 (Bảng 34)"
					};
					list2.Add(steelITrussCheckItem2);
					list.Add(new SteelITrussCheckSummaryItem
					{
						Index = 1,
						Name = steelITrussCheckItem2.Name,
						ValueText = $"λmax = {num22:F1}",
						LimitText = $"[λu] = {num27:F0}",
						Ratio = num29,
						State = steelITrussCheckItem2.State,
						Note = "Cấu kiện không có lực dọc"
					});
					if (!(num22 <= num27))
					{
						flag = false;
					}
					num26 = num29;
					text = "Độ mảnh";
					stringBuilder.AppendLine("-> TRẠNG THÁI: CẤU KIỆN KHÔNG CÓ NỘI LỰC (N = 0)");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder10 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(44, 3, stringBuilder2);
					handler.AppendLiteral("  + Kiểm tra độ mảnh: λmax = ");
					handler.AppendFormatted(num22, "F1");
					handler.AppendLiteral(" <= [λu] = ");
					handler.AppendFormatted(num27, "F0");
					handler.AppendLiteral(" => ");
					handler.AppendFormatted((num22 > num27) ? "KHÔNG ĐẠT" : "ĐẠT");
					stringBuilder10.AppendLine(ref handler);
				}
				else
				{
					double num30 = (steelITrussCheckResult2.LamLimit = ((!(input.LamLimitComp <= 0.0)) ? input.LamLimitComp : 200.0));
					double num32 = Math.Abs(axialForceNKn);
					char c = ((input.StabilityCurveX != '\0') ? input.StabilityCurveX : 'b');
					char c2 = ((input.StabilityCurveY != '\0') ? input.StabilityCurveY : 'c');
					double num33 = ehGMaCcqecw(num23, c);
					double num34 = ehGMaCcqecw(num24, c2);
					steelITrussCheckResult2.PhiX = Math.Round(num33, 3);
					steelITrussCheckResult2.PhiY = Math.Round(num34, 3);
					double num35;
					string text2;
					if (num21 < num20)
					{
						num35 = num33;
						text2 = $"x-x (Trục mạnh, Curve {c})";
					}
					else
					{
						num35 = num34;
						text2 = $"y-y (Trục yếu, Curve {c2})";
					}
					steelITrussCheckResult2.PhiMin = Math.Round(num35, 3);
					steelITrussCheckResult2.GoverningAxis = text2;
					double num36 = num32 * 1000.0 / (num10 * 100.0);
					double num37 = ((num3 <= 0.0) ? 999.0 : (num36 / num3));
					double num38 = num32 * 1000.0 / (num35 * num10 * 100.0);
					double num39 = ((num3 <= 0.0) ? 999.0 : (num38 / num3));
					steelITrussCheckResult2.StressMpa = Math.Round(num38, 2);
					steelITrussCheckResult2.StressLimitMpa = Math.Round(num3, 2);
					steelITrussCheckResult2.FsRatio = Math.Round(num39, 2);
					double num40 = ((num30 <= 0.0) ? 999.0 : (num22 / num30));
					double num41 = Math.Max(0.8, num25);
					double num42 = num8 / num6 * Math.Sqrt(fydMpa / num);
					double num43;
					if (num41 > 2.0)
					{
						num43 = 1.2 + 0.35 * num41;
						if (!(num43 <= 2.3))
						{
							num43 = 2.3;
						}
					}
					else
					{
						num43 = 1.3 + 0.15 * num41;
					}
					double num44 = ((num43 <= 0.0) ? 999.0 : (num42 / num43));
					steelITrussCheckResult2.LamBarW = Math.Round(num42, 3);
					steelITrussCheckResult2.LamBarUw = Math.Round(num43, 3);
					steelITrussCheckResult2.RatioWeb = Math.Round(num44, 3);
					double num45 = Math.Min(4.0, Math.Max(0.8, num25));
					double num46 = num9 / num7 * Math.Sqrt(fydMpa / num);
					double num47 = 0.36 + 0.1 * num45;
					double num48 = ((num47 <= 0.0) ? 999.0 : (num46 / num47));
					steelITrussCheckResult2.LamBarF = Math.Round(num46, 3);
					steelITrussCheckResult2.LamBarUf = Math.Round(num47, 3);
					steelITrussCheckResult2.RatioFlange = Math.Round(num48, 3);
					bool isLocalStable = !(num44 > 1.0) && num48 <= 1.0;
					steelITrussCheckResult2.IsLocalStable = isLocalStable;
					SteelITrussCheckItem steelITrussCheckItem3 = new SteelITrussCheckItem
					{
						Index = 1,
						Name = "Độ bền chịu nén tiết diện",
						Symbol = "σ (Kiểm tra σ ≤ fyd·γc)",
						Formula = "σ = N / An ≤ fyd · γc",
						Substitution = $"{num32:F1} · 10³ / {num10 * 100.0:F0} = {num36:F2} MPa ≤ [f] = fyd·γc = {fydMpa:F2}·{num2:F2} = {num3:F2} MPa",
						Demand = $"{num36:F2}",
						Capacity = $"[f] = {num3:F2}",
						Unit = "MPa",
						Ratio = num37,
						State = ((num37 > 1.0) ? SteelITrussCheckState.Fail : SteelITrussCheckState.Pass),
						Clause = "TCVN 5575:2024 (Mục 7.2)"
					};
					list2.Add(steelITrussCheckItem3);
					if (!(num37 <= num26))
					{
						num26 = num37;
						text = "Độ bền nén";
					}
					if (!(num37 <= 1.0))
					{
						flag = false;
					}
					SteelITrussCheckItem steelITrussCheckItem4 = new SteelITrussCheckItem
					{
						Index = 2,
						Name = "Ổn định tổng thể uốn dọc (ULS)",
						Symbol = "σ_stab (Kiểm tra σ_stab ≤ fyd·γc)",
						Formula = "σ = N / (φmin · A) ≤ fyd · γc",
						Substitution = $"{num32:F1} · 10³ / ({num35:F3} · {num10 * 100.0:F0}) = {num38:F2} MPa ≤ [f] = fyd·γc = {fydMpa:F2}·{num2:F2} = {num3:F2} MPa",
						Demand = $"{num38:F2}",
						Capacity = $"[f] = {num3:F2}",
						Unit = "MPa",
						Ratio = num39,
						State = ((num39 > 1.0) ? SteelITrussCheckState.Fail : SteelITrussCheckState.Pass),
						Clause = "TCVN 5575:2024 (Trục " + text2 + ")"
					};
					list2.Add(steelITrussCheckItem4);
					if (!(num39 <= num26))
					{
						num26 = num39;
						text = "Ổn định uốn dọc";
					}
					if (!(num39 <= 1.0))
					{
						flag = false;
					}
					SteelITrussCheckItem steelITrussCheckItem5 = new SteelITrussCheckItem
					{
						Index = 3,
						Name = "Độ mảnh giới hạn thanh nén (SLS)",
						Symbol = "λmax (Kiểm tra λmax ≤ [λu])",
						Formula = "λmax = max(λx, λy) ≤ [λu]",
						Substitution = $"max({num20:F1}, {num21:F1}) = {num22:F1} ≤ [λu] = {num30:F0}",
						Demand = $"{num22:F1}",
						Capacity = $"[λu] = {num30:F0}",
						Unit = "—",
						Ratio = num40,
						State = ((num22 > num30) ? SteelITrussCheckState.Fail : SteelITrussCheckState.Pass),
						Clause = "TCVN 5575:2024 (Bảng 33)"
					};
					list2.Add(steelITrussCheckItem5);
					if (!(num40 <= num26))
					{
						num26 = num40;
						text = "Độ mảnh nén";
					}
					if (!(num22 <= num30))
					{
						flag = false;
					}
					string value2 = ((num25 > 2.0) ? $"1.20 + 0.35·{num25:F3}" : $"1.30 + 0.15·{num25:F3}");
					SteelITrussCheckItem steelITrussCheckItem6 = new SteelITrussCheckItem
					{
						Index = 4,
						Name = "Ổn định cục bộ bản bụng dầm chữ I",
						Symbol = "λ\u0304w (Kiểm tra λ\u0304w ≤ λ\u0304uw)",
						Formula = "λ\u0304w = (hw/tw)·√(fyd/E) ≤ λ\u0304uw",
						Substitution = $"({num8:F0}/{num6:F1}) · √({fydMpa:F1}/{num:F0}) = {num42:F3} ≤ [λ\u0304uw] = {value2} = {num43:F3}",
						Demand = $"{num42:F3}",
						Capacity = $"[λ\u0304uw] = {num43:F3}",
						Unit = "—",
						Ratio = num44,
						State = ((num44 > 1.0) ? SteelITrussCheckState.Fail : SteelITrussCheckState.Pass),
						Clause = "TCVN 5575:2024 (Bảng 9 / Điều 7.3.2)"
					};
					list2.Add(steelITrussCheckItem6);
					if (!(num44 <= num26))
					{
						num26 = num44;
						text = "Cục bộ bản bụng";
					}
					if (!(num44 <= 1.0))
					{
						flag = false;
					}
					SteelITrussCheckItem steelITrussCheckItem7 = new SteelITrussCheckItem
					{
						Index = 5,
						Name = "Ổn định cục bộ bản cánh vươn tự do",
						Symbol = "λ\u0304f (Kiểm tra λ\u0304f ≤ λ\u0304uf)",
						Formula = "λ\u0304f = (bef/tf)·√(fyd/E) ≤ λ\u0304uf = 0.36 + 0.10·λ\u0304",
						Substitution = $"({num9:F1}/{num7:F1}) · √({fydMpa:F1}/{num:F0}) = {num46:F3} ≤ [λ\u0304uf] = 0.36 + 0.10·{num45:F3} = {num47:F3} (0.44 ≤ λ\u0304uf ≤ 0.76)",
						Demand = $"{num46:F3}",
						Capacity = $"[λ\u0304uf] = {num47:F3}",
						Unit = "—",
						Ratio = num48,
						State = ((num48 > 1.0) ? SteelITrussCheckState.Fail : SteelITrussCheckState.Pass),
						Clause = "TCVN 5575:2024 (Bảng 10 Mục 1 / Điều 7.3.8)"
					};
					list2.Add(steelITrussCheckItem7);
					if (!(num48 <= num26))
					{
						num26 = num48;
						text = "Cục bộ bản cánh";
					}
					if (!(num48 <= 1.0))
					{
						flag = false;
					}
					list.Add(new SteelITrussCheckSummaryItem
					{
						Index = 1,
						Name = steelITrussCheckItem3.Name,
						ValueText = $"σ = {num36:F2} MPa",
						LimitText = $"[f] = {num3:F2} MPa",
						Ratio = num37,
						State = steelITrussCheckItem3.State,
						Note = "Độ bền nén thuần túy"
					});
					list.Add(new SteelITrussCheckSummaryItem
					{
						Index = 2,
						Name = steelITrussCheckItem4.Name,
						ValueText = $"σ = {num38:F2} MPa",
						LimitText = $"[f] = {num3:F2} MPa",
						Ratio = num39,
						State = steelITrussCheckItem4.State,
						Note = $"φmin = {num35:F3} (Trục {text2})"
					});
					list.Add(new SteelITrussCheckSummaryItem
					{
						Index = 3,
						Name = steelITrussCheckItem5.Name,
						ValueText = $"λmax = {num22:F1}",
						LimitText = $"[λu] = {num30:F0}",
						Ratio = num40,
						State = steelITrussCheckItem5.State,
						Note = "TCVN 5575:2024 Bảng 33"
					});
					list.Add(new SteelITrussCheckSummaryItem
					{
						Index = 4,
						Name = steelITrussCheckItem6.Name,
						ValueText = $"λ\u0304w = {num42:F3}",
						LimitText = $"λ\u0304uw = {num43:F3}",
						Ratio = num44,
						State = steelITrussCheckItem6.State,
						Note = "Bản bụng dầm"
					});
					list.Add(new SteelITrussCheckSummaryItem
					{
						Index = 5,
						Name = steelITrussCheckItem7.Name,
						ValueText = $"λ\u0304f = {num46:F3}",
						LimitText = $"λ\u0304uf = {num47:F3}",
						Ratio = num48,
						State = steelITrussCheckItem7.State,
						Note = "Bản cánh dầm"
					});
					stringBuilder.AppendLine("-> TRẠNG THÁI: NÉN ĐÚNG TÂM (N < 0)");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder11 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(43, 4, stringBuilder2);
					handler.AppendLiteral("  + Độ bền nén: σ = ");
					handler.AppendFormatted(num36, "F2");
					handler.AppendLiteral(" MPa / ");
					handler.AppendFormatted(num3, "F2");
					handler.AppendLiteral(" MPa => FS = ");
					handler.AppendFormatted(num37, "F2");
					handler.AppendLiteral(" (");
					handler.AppendFormatted((num37 > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
					handler.AppendLiteral(")");
					stringBuilder11.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder12 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(56, 5, stringBuilder2);
					handler.AppendLiteral("  + Ổn định uốn dọc (trục ");
					handler.AppendFormatted(text2);
					handler.AppendLiteral("): σ = ");
					handler.AppendFormatted(num38, "F2");
					handler.AppendLiteral(" MPa / ");
					handler.AppendFormatted(num3, "F2");
					handler.AppendLiteral(" MPa => FS = ");
					handler.AppendFormatted(num39, "F2");
					handler.AppendLiteral(" (");
					handler.AppendFormatted((num39 > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
					handler.AppendLiteral(")");
					stringBuilder12.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder13 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(31, 3, stringBuilder2);
					handler.AppendLiteral("  + Độ mảnh nén: λmax = ");
					handler.AppendFormatted(num22, "F1");
					handler.AppendLiteral(" / ");
					handler.AppendFormatted(num30, "F0");
					handler.AppendLiteral(" => ");
					handler.AppendFormatted((num22 > num30) ? "KHÔNG ĐẠT" : "ĐẠT");
					stringBuilder13.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder14 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(38, 3, stringBuilder2);
					handler.AppendLiteral("  + Ổn định cục bộ bụng: λ\u0304w = ");
					handler.AppendFormatted(num42, "F3");
					handler.AppendLiteral(" / ");
					handler.AppendFormatted(num43, "F3");
					handler.AppendLiteral(" => ");
					handler.AppendFormatted((num44 > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
					stringBuilder14.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder15 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(38, 3, stringBuilder2);
					handler.AppendLiteral("  + Ổn định cục bộ cánh: λ\u0304f = ");
					handler.AppendFormatted(num46, "F3");
					handler.AppendLiteral(" / ");
					handler.AppendFormatted(num47, "F3");
					handler.AppendLiteral(" => ");
					handler.AppendFormatted((num48 > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
					stringBuilder15.AppendLine(ref handler);
				}
			}
			else
			{
				double num49 = (steelITrussCheckResult2.LamLimit = ((input.LamLimitTens <= 0.0) ? 400.0 : input.LamLimitTens));
				steelITrussCheckResult2.PhiMin = 1.0;
				steelITrussCheckResult2.GoverningAxis = "Miễn uốn dọc (Kéo đúng tâm)";
				double num51 = axialForceNKn * 1000.0 / (num10 * 100.0);
				double num52 = ((num3 <= 0.0) ? 999.0 : (num51 / num3));
				steelITrussCheckResult2.StressMpa = Math.Round(num51, 2);
				steelITrussCheckResult2.StressLimitMpa = Math.Round(num3, 2);
				steelITrussCheckResult2.FsRatio = Math.Round(num52, 2);
				steelITrussCheckResult2.IsLocalStable = true;
				SteelITrussCheckItem steelITrussCheckItem8 = new SteelITrussCheckItem
				{
					Index = 1,
					Name = "Độ bền chịu kéo đúng tâm",
					Symbol = "σ (Kiểm tra σ ≤ fyd·γc)",
					Formula = "σ = N / An ≤ fyd · γc",
					Substitution = $"{axialForceNKn:F2} · 10³ / {num10 * 100.0:F0} = {num51:F2} MPa ≤ [f] = fyd·γc = {fydMpa:F2}·{num2:F2} = {num3:F2} MPa",
					Demand = $"{num51:F2}",
					Capacity = $"[f] = {num3:F2}",
					Unit = "MPa",
					Ratio = num52,
					State = ((num52 > 1.0) ? SteelITrussCheckState.Fail : SteelITrussCheckState.Pass),
					Clause = "TCVN 5575:2024 (Điều 7.1.1.1)"
				};
				list2.Add(steelITrussCheckItem8);
				if (!(num52 <= num26))
				{
					num26 = num52;
					text = "Độ bền kéo";
				}
				if (!(num52 <= 1.0))
				{
					flag = false;
				}
				double num53 = ((num49 <= 0.0) ? 999.0 : (num22 / num49));
				SteelITrussCheckItem steelITrussCheckItem9 = new SteelITrussCheckItem
				{
					Index = 2,
					Name = "Độ mảnh giới hạn thanh kéo",
					Symbol = "λmax (Kiểm tra λmax ≤ [λu])",
					Formula = "λmax = max(λx, λy) ≤ [λu]",
					Substitution = $"max({num20:F1}, {num21:F1}) = {num22:F1} ≤ [λu] = {num49:F0}",
					Demand = $"{num22:F1}",
					Capacity = $"[λu] = {num49:F0}",
					Unit = "—",
					Ratio = num53,
					State = ((num22 > num49) ? SteelITrussCheckState.Fail : SteelITrussCheckState.Pass),
					Clause = "TCVN 5575:2024 (Bảng 34)"
				};
				list2.Add(steelITrussCheckItem9);
				if (!(num53 <= num26))
				{
					num26 = num53;
					text = "Độ mảnh kéo";
				}
				if (num22 > num49)
				{
					flag = false;
				}
				SteelITrussCheckItem item = new SteelITrussCheckItem
				{
					Index = 3,
					Name = "Ổn định tổng thể uốn dọc",
					Symbol = "σ (Kiểm tra uốn dọc)",
					Formula = "Miễn kiểm tra khi thanh chịu kéo đúng tâm",
					Substitution = "Thanh chịu lực kéo đúng tâm (N > 0), không xảy ra hiện tượng uốn dọc.",
					Demand = "—",
					Capacity = "—",
					Unit = "—",
					Ratio = 0.0,
					State = SteelITrussCheckState.NotRequired,
					Clause = "TCVN 5575:2024 (Mục 7.3)"
				};
				list2.Add(item);
				SteelITrussCheckItem item2 = new SteelITrussCheckItem
				{
					Index = 4,
					Name = "Ổn định cục bộ bản bụng dầm",
					Symbol = "λ\u0304w (Kiểm tra oằn bản bụng)",
					Formula = "Miễn kiểm tra khi thanh chịu kéo đúng tâm",
					Substitution = "Không xuất hiện ứng suất nén trong tiết diện nên không xảy ra mất ổn định cục bộ bản bụng.",
					Demand = "—",
					Capacity = "—",
					Unit = "—",
					Ratio = 0.0,
					State = SteelITrussCheckState.NotRequired,
					Clause = "TCVN 5575:2024 (Bảng 9)"
				};
				list2.Add(item2);
				SteelITrussCheckItem item3 = new SteelITrussCheckItem
				{
					Index = 5,
					Name = "Ổn định cục bộ bản cánh vươn tự do",
					Symbol = "λ\u0304f (Kiểm tra oằn bản cánh)",
					Formula = "Miễn kiểm tra khi thanh chịu kéo đúng tâm",
					Substitution = "Không xuất hiện ứng suất nén trong tiết diện nên không xảy ra mất ổn định cục bộ bản cánh.",
					Demand = "—",
					Capacity = "—",
					Unit = "—",
					Ratio = 0.0,
					State = SteelITrussCheckState.NotRequired,
					Clause = "TCVN 5575:2024 (Bảng 10)"
				};
				list2.Add(item3);
				list.Add(new SteelITrussCheckSummaryItem
				{
					Index = 1,
					Name = steelITrussCheckItem8.Name,
					ValueText = $"σ = {num51:F2} MPa",
					LimitText = $"fyd·γc = {num3:F2} MPa",
					Ratio = num52,
					State = steelITrussCheckItem8.State,
					Note = "FS = N / (A·fyd·γc)"
				});
				list.Add(new SteelITrussCheckSummaryItem
				{
					Index = 2,
					Name = steelITrussCheckItem9.Name,
					ValueText = $"λmax = {num22:F1}",
					LimitText = $"[λu] = {num49:F0}",
					Ratio = num53,
					State = steelITrussCheckItem9.State,
					Note = "TCVN 5575:2024 Bảng 34 (kéo)"
				});
				stringBuilder.AppendLine("-> TRẠNG THÁI: KÉO ĐÚNG TÂM (N > 0)");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder16 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(43, 4, stringBuilder2);
				handler.AppendLiteral("  + Độ bền kéo: σ = ");
				handler.AppendFormatted(num51, "F2");
				handler.AppendLiteral(" MPa / ");
				handler.AppendFormatted(num3, "F2");
				handler.AppendLiteral(" MPa => FS = ");
				handler.AppendFormatted(num52, "F2");
				handler.AppendLiteral(" (");
				handler.AppendFormatted((num52 > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
				handler.AppendLiteral(")");
				stringBuilder16.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder17 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(27, 3, stringBuilder2);
				handler.AppendLiteral("  + Độ mảnh: λmax = ");
				handler.AppendFormatted(num22, "F1");
				handler.AppendLiteral(" / ");
				handler.AppendFormatted(num49, "F0");
				handler.AppendLiteral(" => ");
				handler.AppendFormatted((num22 > num49) ? "KHÔNG ĐẠT" : "ĐẠT");
				stringBuilder17.AppendLine(ref handler);
			}
			SteelITrussCalcStep item4 = new SteelITrussCalcStep
			{
				Index = "1",
				Title = "Đặc trưng hình học tiết diện & Độ mảnh cấu kiện",
				Clause = "Mục 7.1 & Mục 7.4 TCVN 5575:2024",
				Formula = "A = 2·b·tf + hw·tw;   Ix = tw·hw³/12 + 2·[b·tf³/12 + b·tf·(hw/2 + tf/2)²];   Iy = hw·tw³/12 + 2·tf·b³/12\nix = √(Ix/A);   iy = √(Iy/A);   λx = L0x/ix;   λy = L0y/iy;   λmax = max(λx, λy)",
				Substitution = $"Kích thước: H = {num4:F0} mm, B = {num5:F0} mm, tw = {num6:F1} mm, tf = {num7:F1} mm, hw = {num8:F0} mm\nDiện tích: A = {num10:F2} cm²; Mô men quán tính: Ix = {num11:F1} cm⁴, Iy = {num12:F1} cm⁴\nBán kính quán tính: ix = {num13:F2} cm, iy = {num14:F2} cm\nChiều dài tính toán: L0x = {num18:F2} m (μx={num16:F2}), L0y = {num19:F2} m (μy={num17:F2})\nĐộ mảnh: λx = {num20:F2}, λy = {num21:F2} → λmax = {num22:F2}",
				Evaluation = $"Độ mảnh lớn nhất: λmax = {num22:F2} ≤ Giới hạn [λu] = {steelITrussCheckResult2.LamLimit:F0}",
				State = ((num22 > steelITrussCheckResult2.LamLimit) ? SteelITrussCheckState.Fail : SteelITrussCheckState.Pass),
				Note = "Tiết diện chữ I uốn quanh trục yếu y-y (song song bụng) thường có độ mảnh lớn hơn nhiều so với trục mạnh x-x."
			};
			list3.Add(item4);
			SteelITrussCalcStep item5 = new SteelITrussCalcStep
			{
				Index = "2",
				Title = "Chỉ tiêu vật liệu thép & Cường độ tính toán",
				Clause = "Bảng 1, Bảng 3 & Bảng 4 TCVN 5575:2024",
				Formula = "fyd = fy / γm;   [f] = fyd · γc;   E = 206,000 MPa",
				Substitution = $"Mác thép: fy = {fyMpa:F1} MPa, fu = {input.FuMpa:F1} MPa\nHệ số độ tin cậy vật liệu: γm = {value:F2} → fyd = {fydMpa:F2} MPa\nHệ số điều kiện làm việc: γc = {num2:F2} → [f] = {num3:F2} MPa\nMô đun đàn hồi: E = {num:F0} MPa",
				Evaluation = $"Cường độ tính toán chịu nén/kéo: [f] = {num3:F2} MPa",
				State = SteelITrussCheckState.Pass,
				Note = "Cường độ tiêu chuẩn fy và hệ số độ tin cậy γm xác định theo mác thép tiêu chuẩn và bề dày bản cánh tf."
			};
			list3.Add(item5);
			string text3;
			if (axialForceNKn <= 0.0)
			{
				text3 = ((!(axialForceNKn < 0.0)) ? "KHÔNG CÓ LỰC DỌC" : "NÉN ĐÚNG TÂM");
			}
			else
			{
				text3 = "KÉO ĐÚNG TÂM";
			}
			SteelITrussCalcStep item6 = new SteelITrussCalcStep
			{
				Index = "3",
				Title = "Nội lực tính toán & Phân loại trạng thái chịu lực",
				Clause = "TCVN 2737:2023 & TCVN 5575:2024",
				Formula = "Tổ hợp ULS: N = N_calc (kN)",
				Substitution = $"Tổ hợp tải trọng: {input.ComboName}\nLực dọc trục ULS: N = {axialForceNKn:F2} kN\nPhân loại trạng thái: {text3}",
				Evaluation = "Cấu kiện làm việc ở trạng thái: " + text3,
				State = SteelITrussCheckState.Pass,
				Note = "Lực dọc dương (N > 0) là kéo đúng tâm; lực dọc âm (N < 0) là nén đúng tâm."
			};
			list3.Add(item6);
			if (axialForceNKn <= 0.0)
			{
				if (!(axialForceNKn >= 0.0))
				{
					double num54 = Math.Abs(axialForceNKn);
					double num55 = num54 * 1000.0 / (num10 * 100.0);
					double num56 = ((!(num3 <= 0.0)) ? (num55 / num3) : 999.0);
					SteelITrussCalcStep item7 = new SteelITrussCalcStep
					{
						Index = "4",
						Title = "Kiểm tra độ bền chịu nén tiết diện (ULS)",
						Clause = "Mục 7.2 TCVN 5575:2024",
						Formula = "σ = N / An ≤ fyd · γc",
						Substitution = $"N = {num54:F1} kN = {num54 * 1000.0:F0} N; An = A = {num10 * 100.0:F0} mm²\nσ = {num54 * 1000.0:F0} / {num10 * 100.0:F0} = {num55:F2} MPa\n[f] = fyd · γc = {fydMpa:F2} · {num2:F2} = {num3:F2} MPa",
						Evaluation = $"Tỷ số ứng suất bền: σ = {num55:F2} MPa ≤ [f] = {num3:F2} MPa (FS = {num56:P1}) → {((num56 > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT")}",
						State = ((num56 > 1.0) ? SteelITrussCheckState.Fail : SteelITrussCheckState.Pass),
						Note = "Kiểm tra bền nén thuần túy của tiết diện khi bỏ qua hiện tượng uốn dọc."
					};
					list3.Add(item7);
					double num57 = num54 * 1000.0 / (steelITrussCheckResult2.PhiMin * num10 * 100.0);
					double num58 = ((!(num3 <= 0.0)) ? (num57 / num3) : 999.0);
					SteelITrussCalcStep item8 = new SteelITrussCalcStep
					{
						Index = "5",
						Title = "Kiểm tra ổn định tổng thể uốn dọc nén (TCVN 5575:2024)",
						Clause = "Mục 7.3 & Bảng D.1 (Trục " + steelITrussCheckResult2.GoverningAxis + ")",
						Formula = "λ\u0304x = λx·√(fyd/E);   λ\u0304y = λy·√(fyd/E);   φx = Tra(λ\u0304x, curve b);   φy = Tra(λ\u0304y, curve c)\nφmin = min(φx, φy);   σ_stab = N / (φmin · A) ≤ fyd · γc",
						Substitution = $"Độ mảnh quy ước: λ\u0304x = {num23:F3}, λ\u0304y = {num24:F3}\nHệ số uốn dọc trục mạnh x-x (Curve {input.StabilityCurveX}): φx = {steelITrussCheckResult2.PhiX:F3}\nHệ số uốn dọc trục yếu y-y (Curve {input.StabilityCurveY}): φy = {steelITrussCheckResult2.PhiY:F3}\nHệ số uốn dọc khống chế: φmin = {steelITrussCheckResult2.PhiMin:F3} (Trục {steelITrussCheckResult2.GoverningAxis})\nỨng suất ổn định: σ_stab = {num54 * 1000.0:F0} / ({steelITrussCheckResult2.PhiMin:F3} · {num10 * 100.0:F0}) = {num57:F2} MPa\nCường độ giới hạn: [f] = fyd · γc = {fydMpa:F2} · {num2:F2} = {num3:F2} MPa",
						Evaluation = $"Tỷ số huy động ổn định: σ_stab = {num57:F2} MPa ≤ [f] = {num3:F2} MPa (FS = {num58:P1}) → {((num58 > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT")}",
						State = ((num58 > 1.0) ? SteelITrussCheckState.Fail : SteelITrussCheckState.Pass),
						Note = "LƯU Ý KỸ THUẬT: Với cấu kiện chữ I tổ hợp hàn, uốn dọc quanh trục yếu y-y bắt buộc áp dụng đường cong c (Bảng D.1) do ảnh hưởng của ứng suất dư hàn ở mép cánh. File tính cũ áp dụng sai đường cong b làm giảm độ an toàn công trình."
					};
					list3.Add(item8);
					SteelITrussCalcStep item9 = new SteelITrussCalcStep
					{
						Index = "6",
						Title = "Kiểm tra ổn định cục bộ bản bụng dầm chữ I",
						Clause = "Bảng 9 / Điều 7.3.2 TCVN 5575:2024",
						Formula = "λ\u0304w = (hw/tw)·√(fyd/E) ≤ λ\u0304uw;   Khi λ\u0304max ≤ 2.0: λ\u0304uw = 1.30 + 0.15·λ\u0304max;   Khi λ\u0304max > 2.0: λ\u0304uw = 1.20 + 0.35·λ\u0304max (≤ 2.30)",
						Substitution = $"Chiều cao thông thủy bụng: hw = {num8:F0} mm, Bề dày: tw = {num6:F1} mm → hw/tw = {num8 / num6:F1}\nĐộ mảnh quy ước bản bụng: λ\u0304w = ({num8:F0}/{num6:F1}) · √({fydMpa:F1}/{num:F0}) = {steelITrussCheckResult2.LamBarW:F3}\nGiới hạn độ mảnh dẻo bụng (với λ\u0304max = {num25:F3}): [λ\u0304uw] = {steelITrussCheckResult2.LamBarUw:F3}",
						Evaluation = $"Kiểm tra: λ\u0304w = {steelITrussCheckResult2.LamBarW:F3} ≤ [λ\u0304uw] = {steelITrussCheckResult2.LamBarUw:F3} (Tỷ số {steelITrussCheckResult2.RatioWeb:P1}) → {((steelITrussCheckResult2.RatioWeb > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT")}",
						State = ((steelITrussCheckResult2.RatioWeb > 1.0) ? SteelITrussCheckState.Fail : SteelITrussCheckState.Pass),
						Note = "Khi độ mảnh quy ước bản bụng thỏa mãn λ\u0304w ≤ λ\u0304uw, bản bụng không bị oằn mất ổn định cục bộ trước khi mất ổn định tổng thể."
					};
					list3.Add(item9);
					double value3 = Math.Min(4.0, Math.Max(0.8, num25));
					SteelITrussCalcStep item10 = new SteelITrussCalcStep
					{
						Index = "7",
						Title = "Kiểm tra ổn định cục bộ bản cánh vươn tự do",
						Clause = "Bảng 10 Mục 1 / Điều 7.3.8 TCVN 5575:2024",
						Formula = "bef = (b - tw)/2;   λ\u0304f = (bef/tf)·√(fyd/E) ≤ λ\u0304uf = 0.36 + 0.10·λ\u0304max (với 0.8 ≤ λ\u0304 ≤ 4.0)",
						Substitution = $"Phần vươn cánh tự do: bef = ({num5:F0} - {num6:F1})/2 = {num9:F1} mm, Chiều dày cánh: tf = {num7:F1} mm\nĐộ mảnh quy ước bản cánh: λ\u0304f = ({num9:F1}/{num7:F1}) · √({fydMpa:F1}/{num:F0}) = {steelITrussCheckResult2.LamBarF:F3}\nGiới hạn độ mảnh dẻo cánh (với λ\u0304max = {num25:F3}): [λ\u0304uf] = 0.36 + 0.10·{value3:F3} = {steelITrussCheckResult2.LamBarUf:F3} (khống chế 0.44 ≤ [λ\u0304uf] ≤ 0.76)",
						Evaluation = $"Kiểm tra: λ\u0304f = {steelITrussCheckResult2.LamBarF:F3} ≤ [λ\u0304uf] = {steelITrussCheckResult2.LamBarUf:F3} (Tỷ số {steelITrussCheckResult2.RatioFlange:P1}) → {((steelITrussCheckResult2.RatioFlange > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT")}",
						State = ((steelITrussCheckResult2.RatioFlange > 1.0) ? SteelITrussCheckState.Fail : SteelITrussCheckState.Pass),
						Note = "Bản cánh vươn tự do của tiết diện chữ I tổ hợp hàn được khống chế theo Bảng 10 Mục 1 TCVN 5575:2024."
					};
					list3.Add(item10);
					double num59 = ((input.LamLimitComp <= 0.0) ? 200.0 : input.LamLimitComp);
					SteelITrussCalcStep item11 = new SteelITrussCalcStep
					{
						Index = "8",
						Title = "Kiểm tra độ mảnh giới hạn thanh nén (SLS)",
						Clause = "Bảng 33 TCVN 5575:2024",
						Formula = "λmax = max(λx, λy) ≤ [λu]",
						Substitution = $"λx = {num20:F1}, λy = {num21:F1} → λmax = {num22:F1}\nĐộ mảnh giới hạn cho phép: [λu] = {num59:F0}",
						Evaluation = $"λmax = {num22:F1} ≤ {num59:F0} (Tỷ số {num22 / num59:P1}) → {((num22 > num59) ? "KHÔNG ĐẠT" : "ĐẠT")}",
						State = ((num22 > num59) ? SteelITrussCheckState.Fail : SteelITrussCheckState.Pass),
						Note = "Khống chế độ mảnh thanh nén chính để tránh rung lắc và đảm bảo tính năng sử dụng bình thường."
					};
					list3.Add(item11);
				}
			}
			else
			{
				double num60 = axialForceNKn * 1000.0 / (num10 * 100.0);
				double num61 = ((num3 <= 0.0) ? 999.0 : (num60 / num3));
				SteelITrussCalcStep item12 = new SteelITrussCalcStep
				{
					Index = "4",
					Title = "Kiểm tra độ bền chịu kéo đúng tâm",
					Clause = "Điều 7.1.1.1 TCVN 5575:2024",
					Formula = "σ = N / An ≤ fyd · γc",
					Substitution = $"N = {axialForceNKn:F2} kN = {axialForceNKn * 1000.0:F0} N; An = A = {num10 * 100.0:F0} mm²\nσ = {axialForceNKn * 1000.0:F0} / {num10 * 100.0:F0} = {num60:F2} MPa\n[f] = fyd · γc = {fydMpa:F2} · {num2:F2} = {num3:F2} MPa",
					Evaluation = $"Tỷ số ứng suất: σ = {num60:F2} MPa ≤ [f] = {num3:F2} MPa (FS = {num61:P1}) → {((num61 > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT")}",
					State = ((num61 > 1.0) ? SteelITrussCheckState.Fail : SteelITrussCheckState.Pass),
					Note = "Với liên kết hàn không giảm yếu lỗ bu lông, diện tích thực An lấy bằng diện tích nguyên A."
				};
				list3.Add(item12);
				double num62 = ((input.LamLimitTens <= 0.0) ? 400.0 : input.LamLimitTens);
				SteelITrussCalcStep item13 = new SteelITrussCalcStep
				{
					Index = "5",
					Title = "Kiểm tra độ mảnh giới hạn thanh kéo",
					Clause = "Bảng 34 TCVN 5575:2024",
					Formula = "λmax = max(λx, λy) ≤ [λu]",
					Substitution = $"λx = {num20:F1}, λy = {num21:F1} → λmax = {num22:F1}\nĐộ mảnh giới hạn cho phép: [λu] = {num62:F0}",
					Evaluation = $"λmax = {num22:F1} ≤ [λu] = {num62:F0} (Tỷ số {num22 / num62:P1}) → {((num22 > num62) ? "KHÔNG ĐẠT" : "ĐẠT")}",
					State = ((num22 > num62) ? SteelITrussCheckState.Fail : SteelITrussCheckState.Pass),
					Note = "Khống chế độ mảnh thanh kéo nhằm đảm bảo độ cứng vững khi chế tạo, vận chuyển và lắp dựng."
				};
				list3.Add(item13);
			}
			steelITrussCheckResult2.OverallState = ((!flag) ? SteelITrussCheckState.Fail : SteelITrussCheckState.Pass);
			steelITrussCheckResult2.MaxRatio = Math.Round(num26, 2);
			steelITrussCheckResult2.MaxRatioCheckName = text;
			steelITrussCheckResult2.CheckItems = list;
			steelITrussCheckResult2.Checks = list2;
			steelITrussCheckResult2.ExplanationSteps = list3;
			StringBuilder stringBuilder18 = new StringBuilder();
			stringBuilder18.AppendLine("================================================================================");
			stringBuilder18.AppendLine(" BÁO CÁO THUYẾT MINH KIỂM TOÁN CẤU KIỆN THÉP CHỮ I CHỊU KÉO / NÉN ĐÚNG TÂM");
			stringBuilder18.AppendLine(" TIÊU CHUẨN THIẾT KẾ KẾT CẤU THÉP: TCVN 5575:2024");
			stringBuilder18.AppendLine("================================================================================");
			stringBuilder2 = stringBuilder18;
			StringBuilder stringBuilder19 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(35, 6, stringBuilder2);
			handler.AppendLiteral("Cấu kiện: ");
			handler.AppendFormatted(input.MemberLabel);
			handler.AppendLiteral(" | Tiết diện: ");
			handler.AppendFormatted(input.SectionName);
			handler.AppendLiteral(" (H=");
			handler.AppendFormatted(num4, "F0");
			handler.AppendLiteral("x");
			handler.AppendFormatted(num5, "F0");
			handler.AppendLiteral("x");
			handler.AppendFormatted(num6, "F1");
			handler.AppendLiteral("x");
			handler.AppendFormatted(num7, "F1");
			handler.AppendLiteral(" mm)");
			stringBuilder19.AppendLine(ref handler);
			stringBuilder2 = stringBuilder18;
			StringBuilder stringBuilder20 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(47, 4, stringBuilder2);
			handler.AppendLiteral("Vị trí: ");
			handler.AppendFormatted(input.StationM, "F2");
			handler.AppendLiteral(" m | Chiều dài: L = ");
			handler.AppendFormatted(num15, "F2");
			handler.AppendLiteral(" m (L0x=");
			handler.AppendFormatted(num18, "F2");
			handler.AppendLiteral(" m, L0y=");
			handler.AppendFormatted(num19, "F2");
			handler.AppendLiteral(" m)");
			stringBuilder20.AppendLine(ref handler);
			stringBuilder2 = stringBuilder18;
			StringBuilder stringBuilder21 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(43, 3, stringBuilder2);
			handler.AppendLiteral("Mác thép: fy = ");
			handler.AppendFormatted(fyMpa, "F1");
			handler.AppendLiteral(" MPa, fyd = ");
			handler.AppendFormatted(fydMpa, "F2");
			handler.AppendLiteral(" MPa, [f] = ");
			handler.AppendFormatted(num3, "F2");
			handler.AppendLiteral(" MPa");
			stringBuilder21.AppendLine(ref handler);
			stringBuilder2 = stringBuilder18;
			StringBuilder stringBuilder22 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(54, 3, stringBuilder2);
			handler.AppendLiteral("Nội lực ULS: Tổ hợp = ");
			handler.AppendFormatted(input.ComboName);
			handler.AppendLiteral(", Lực dọc N = ");
			handler.AppendFormatted(axialForceNKn, "F2");
			handler.AppendLiteral(" kN (Trạng thái: ");
			handler.AppendFormatted(text3);
			handler.AppendLiteral(")");
			stringBuilder22.AppendLine(ref handler);
			stringBuilder18.AppendLine("--------------------------------------------------------------------------------");
			stringBuilder18.AppendLine("CHI TIẾT CÁC BƯỚC KIỂM TOÁN:");
			foreach (SteelITrussCalcStep item14 in list3)
			{
				stringBuilder2 = stringBuilder18;
				StringBuilder stringBuilder23 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(6, 3, stringBuilder2);
				handler.AppendLiteral("[");
				handler.AppendFormatted(item14.Index);
				handler.AppendLiteral("] ");
				handler.AppendFormatted(item14.Title);
				handler.AppendLiteral(" (");
				handler.AppendFormatted(item14.Clause);
				handler.AppendLiteral(")");
				stringBuilder23.AppendLine(ref handler);
				stringBuilder2 = stringBuilder18;
				StringBuilder stringBuilder24 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(15, 1, stringBuilder2);
				handler.AppendLiteral("  + Công thức: ");
				handler.AppendFormatted(item14.Formula);
				stringBuilder24.AppendLine(ref handler);
				stringBuilder2 = stringBuilder18;
				StringBuilder stringBuilder25 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
				handler.AppendLiteral("  + Thay số: ");
				handler.AppendFormatted(item14.Substitution.Replace("\n", "\n  + "));
				stringBuilder25.AppendLine(ref handler);
				stringBuilder2 = stringBuilder18;
				StringBuilder stringBuilder26 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(17, 2, stringBuilder2);
				handler.AppendLiteral("  + Đánh giá: ");
				handler.AppendFormatted(item14.Evaluation);
				handler.AppendLiteral(" [");
				handler.AppendFormatted(item14.StateBadgeText);
				handler.AppendLiteral("]");
				stringBuilder26.AppendLine(ref handler);
				if (!string.IsNullOrEmpty(item14.Note))
				{
					stringBuilder2 = stringBuilder18;
					StringBuilder stringBuilder27 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
					handler.AppendLiteral("  + Ghi chú: ");
					handler.AppendFormatted(item14.Note);
					stringBuilder27.AppendLine(ref handler);
				}
				stringBuilder18.AppendLine();
			}
			stringBuilder18.AppendLine("================================================================================");
			stringBuilder2 = stringBuilder18;
			StringBuilder stringBuilder28 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(53, 1, stringBuilder2);
			handler.AppendLiteral("KẾT LUẬN CHUNG: CẤU KIỆN ");
			handler.AppendFormatted(flag ? "ĐẠT" : "KHÔNG ĐẠT");
			handler.AppendLiteral(" YÊU CẦU THEO TCVN 5575:2024");
			stringBuilder28.AppendLine(ref handler);
			stringBuilder2 = stringBuilder18;
			StringBuilder stringBuilder29 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(34, 2, stringBuilder2);
			handler.AppendLiteral("Tỷ số huy động nguy hiểm nhất: ");
			handler.AppendFormatted(text);
			handler.AppendLiteral(" = ");
			handler.AppendFormatted(num26, "P1");
			stringBuilder29.AppendLine(ref handler);
			stringBuilder18.AppendLine("================================================================================");
			steelITrussCheckResult2.FullExplanationText = stringBuilder18.ToString();
			steelITrussCheckResult2.DetailReport = stringBuilder.ToString();
			return steelITrussCheckResult2;
		}
		throw new ArgumentNullException("input");
	}

	static SteelITrussCalculator()
	{
		qDjMai1WQjw = new double[43]
		{
			0.4, 0.6, 0.8, 1.0, 1.2, 1.4, 1.6, 1.8, 2.0, 2.2,
			2.4, 2.6, 2.8, 3.0, 3.2, 3.4, 3.6, 3.8, 4.0, 4.2,
			4.4, 4.6, 4.8, 5.0, 5.2, 5.4, 5.6, 5.8, 6.0, 6.2,
			6.4, 6.6, 6.8, 7.0, 7.2, 7.4, 7.6, 7.8, 8.0, 8.5,
			9.0, 9.5, 10.0
		};
		BnwMaetbtrt = new double[43]
		{
			1.0, 0.994, 0.981, 0.968, 0.953, 0.938, 0.92, 0.9, 0.877, 0.851,
			0.821, 0.786, 0.747, 0.704, 0.66, 0.616, 0.572, 0.531, 0.492, 0.456,
			0.423, 0.392, 0.365, 0.34, 0.317, 0.297, 0.278, 0.261, 0.245, 0.23,
			0.217, 0.205, 0.194, 0.184, 0.174, 0.165, 0.157, 0.15, 0.143, 0.127,
			0.114, 0.103, 0.093
		};
		e2KMal4brqn = new double[43]
		{
			1.0, 0.986, 0.967, 0.948, 0.927, 0.905, 0.881, 0.855, 0.826, 0.794,
			0.76, 0.723, 0.683, 0.643, 0.602, 0.562, 0.524, 0.487, 0.453, 0.422,
			0.393, 0.366, 0.341, 0.319, 0.299, 0.28, 0.263, 0.247, 0.233, 0.219,
			0.207, 0.196, 0.186, 0.176, 0.167, 0.159, 0.151, 0.144, 0.138, 0.123,
			0.11, 0.1, 0.09
		};
		woEMaMVUk8A = new double[43]
		{
			0.984, 0.956, 0.929, 0.901, 0.872, 0.842, 0.811, 0.778, 0.744, 0.709,
			0.672, 0.635, 0.598, 0.562, 0.527, 0.493, 0.46, 0.43, 0.402, 0.375,
			0.351, 0.329, 0.308, 0.289, 0.271, 0.255, 0.241, 0.227, 0.214, 0.203,
			0.192, 0.182, 0.173, 0.164, 0.156, 0.149, 0.142, 0.135, 0.129, 0.116,
			0.105, 0.095, 0.086
		};
	}

	internal static bool Nr90V0QKTR4tW4FbBRup()
	{
		return W6873TQKcNPhe4S7Dpvs == null;
	}
}
