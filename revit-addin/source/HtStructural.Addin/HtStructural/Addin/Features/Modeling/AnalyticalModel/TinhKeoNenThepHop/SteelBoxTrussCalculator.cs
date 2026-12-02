using System;
using System.Collections.Generic;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepHop;

public static class SteelBoxTrussCalculator
{
	private static readonly double[] Nodes;

	private static readonly double[] z1F9nNerOF7;

	private static readonly double[] vLl9ncVn5YR;

	private static readonly double[] kO59nTKZ3lo;

	private static object zxdqh3QodojNBByjWm3m;

	public static double zTT9njtneuK(double double_3, char char_0 = 'b')
	{
		if (double.IsNaN(double_3) || double.IsInfinity(double_3))
		{
			return 0.001;
		}
		double[] array = char.ToLowerInvariant(char_0) switch
		{
			'c' => kO59nTKZ3lo, 
			'a' => z1F9nNerOF7, 
			_ => vLl9ncVn5YR, 
		};
		if (double_3 > Nodes[0])
		{
			if (double_3 < Nodes[Nodes.Length - 1])
			{
				for (int i = 0; i < Nodes.Length - 1; i++)
				{
					if (!(double_3 < Nodes[i]) && double_3 <= Nodes[i + 1])
					{
						double num = Nodes[i];
						double num2 = Nodes[i + 1];
						double num3 = array[i];
						double num4 = array[i + 1];
						return num3 + (double_3 - num) * (num4 - num3) / (num2 - num);
					}
				}
				return 1.0;
			}
			double num5 = Nodes[Nodes.Length - 1];
			return array[^1] * Math.Pow(num5 / double_3, 2.0);
		}
		return 1.0;
	}

	public static SteelBoxTrussCheckResult Calculate(SteelBoxTrussInput input)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		SteelBoxTrussCheckResult steelBoxTrussCheckResult2 = new SteelBoxTrussCheckResult();
		List<SteelBoxTrussCheckSummaryItem> list = new List<SteelBoxTrussCheckSummaryItem>();
		if (!double.IsNaN(input.AxialForceNKn) && !double.IsInfinity(input.AxialForceNKn) && !(input.WidthBMm <= 0.0) && !(input.HeightHMm <= 0.0) && !(input.ThicknessTMm <= 0.0))
		{
			double fyMpa = input.FyMpa;
			double value = ((!(input.GammaM <= 0.0)) ? input.GammaM : 1.05);
			double fydMpa = input.FydMpa;
			double num = ((input.ElasticModulusMpa <= 0.0) ? 206000.0 : input.ElasticModulusMpa);
			double num2 = ((input.GammaC <= 0.0) ? 0.9 : input.GammaC);
			double num3 = fydMpa * num2;
			double num4 = ((input.WidthBMm <= 0.0) ? 40.0 : input.WidthBMm);
			double num5 = ((!(input.HeightHMm <= 0.0)) ? input.HeightHMm : 40.0);
			double num6 = ((input.ThicknessTMm <= 0.0) ? 1.8 : input.ThicknessTMm);
			double num7 = num5 - 2.0 * num6;
			double num8 = num4 - 2.0 * num6;
			if (!(num7 > 0.0))
			{
				num7 = num5 * 0.5;
			}
			if (!(num8 > 0.0))
			{
				num8 = num4 * 0.5;
			}
			double num9 = (num4 * num5 - num8 * num7) / 100.0;
			if (num9 <= 0.0)
			{
				num9 = 0.01;
			}
			double num10 = (num4 * Math.Pow(num5, 3.0) - num8 * Math.Pow(num7, 3.0)) / 12.0 / 10000.0;
			double num11 = (num5 * Math.Pow(num4, 3.0) - num7 * Math.Pow(num8, 3.0)) / 12.0 / 10000.0;
			double num12 = Math.Sqrt(Math.Max(0.0001, num10 / num9));
			double num13 = Math.Sqrt(Math.Max(0.0001, num11 / num9));
			steelBoxTrussCheckResult2.Props.WidthBMm = num4;
			steelBoxTrussCheckResult2.Props.HeightHMm = num5;
			steelBoxTrussCheckResult2.Props.ThicknessTMm = num6;
			steelBoxTrussCheckResult2.Props.HefMm = num7;
			steelBoxTrussCheckResult2.Props.BefMm = num8;
			steelBoxTrussCheckResult2.Props.GrossAreaCm2 = Math.Round(num9, 2);
			steelBoxTrussCheckResult2.Props.IxCm4 = Math.Round(num10, 2);
			steelBoxTrussCheckResult2.Props.IyCm4 = Math.Round(num11, 2);
			steelBoxTrussCheckResult2.Props.RadiusIxCm = Math.Round(num12, 2);
			steelBoxTrussCheckResult2.Props.RadiusIyCm = Math.Round(num13, 2);
			double num14 = ((input.LengthM <= 0.0) ? 1.0 : input.LengthM);
			double num15 = ((input.MuX <= 0.0) ? 1.0 : input.MuX);
			double num16 = ((input.MuY <= 0.0) ? 1.0 : input.MuY);
			double num17 = num15 * num14;
			double num18 = num16 * num14;
			steelBoxTrussCheckResult2.LengthXM = Math.Round(num17, 2);
			steelBoxTrussCheckResult2.LengthYM = Math.Round(num18, 2);
			double num19 = num17 * 100.0 / num12;
			double num20 = num18 * 100.0 / num13;
			double num21 = Math.Max(num19, num20);
			steelBoxTrussCheckResult2.LamX = Math.Round(num19, 1);
			steelBoxTrussCheckResult2.LamY = Math.Round(num20, 1);
			steelBoxTrussCheckResult2.LamMax = Math.Round(num21, 1);
			double axialForceNKn = input.AxialForceNKn;
			double num22 = 0.0;
			string value2 = string.Empty;
			bool flag = true;
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(45, 1, stringBuilder2);
			handler.AppendLiteral("=== KẾT QUẢ KIỂM TOÁN CẤU KIỆN THÉP HỘP: ");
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
			handler.AppendFormatted(num14, "F2");
			handler.AppendLiteral(" m");
			stringBuilder4.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(49, 4, stringBuilder2);
			handler.AppendLiteral("Kích thước: B = ");
			handler.AppendFormatted(num4, "F0");
			handler.AppendLiteral(" mm, H = ");
			handler.AppendFormatted(num5, "F0");
			handler.AppendLiteral(" mm, t = ");
			handler.AppendFormatted(num6, "F1");
			handler.AppendLiteral(" mm => A = ");
			handler.AppendFormatted(num9, "F2");
			handler.AppendLiteral(" cm²");
			stringBuilder5.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(38, 2, stringBuilder2);
			handler.AppendLiteral("Bán kính quán tính: ix = ");
			handler.AppendFormatted(num12, "F2");
			handler.AppendLiteral(" cm, iy = ");
			handler.AppendFormatted(num13, "F2");
			handler.AppendLiteral(" cm");
			stringBuilder6.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(49, 4, stringBuilder2);
			handler.AppendLiteral("Chiều dài tính toán: Lx = ");
			handler.AppendFormatted(num17, "F2");
			handler.AppendLiteral(" m (μx=");
			handler.AppendFormatted(num15);
			handler.AppendLiteral("), Ly = ");
			handler.AppendFormatted(num18, "F2");
			handler.AppendLiteral(" m (μy=");
			handler.AppendFormatted(num16);
			handler.AppendLiteral(")");
			stringBuilder7.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(32, 3, stringBuilder2);
			handler.AppendLiteral("Độ mảnh: λx = ");
			handler.AppendFormatted(num19, "F1");
			handler.AppendLiteral(", λy = ");
			handler.AppendFormatted(num20, "F1");
			handler.AppendLiteral(" => λmax = ");
			handler.AppendFormatted(num21, "F1");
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
			List<SteelBoxTrussCheckItem> list2 = new List<SteelBoxTrussCheckItem>();
			List<SteelBoxTrussCalcStep> list3 = new List<SteelBoxTrussCalcStep>();
			StringBuilder stringBuilder10 = new StringBuilder();
			if (axialForceNKn <= 0.0)
			{
				if (axialForceNKn >= 0.0)
				{
					steelBoxTrussCheckResult2.LamLimit = 400.0;
					steelBoxTrussCheckResult2.Phi = 1.0;
					steelBoxTrussCheckResult2.StressMpa = 0.0;
					steelBoxTrussCheckResult2.StressLimitMpa = Math.Round(num3, 2);
					steelBoxTrussCheckResult2.FsRatio = 0.0;
					steelBoxTrussCheckResult2.IsLocalStable = true;
					double num23 = num21 / steelBoxTrussCheckResult2.LamLimit;
					flag = num23 <= 1.0;
					SteelBoxTrussCheckItem steelBoxTrussCheckItem2 = new SteelBoxTrussCheckItem
					{
						Index = 1,
						Name = "Độ mảnh giới hạn (N = 0)",
						Symbol = "λmax (Kiểm tra λmax ≤ [λu])",
						Formula = "λmax = max(λx, λy) ≤ [λu]",
						Substitution = $"max({num19:F1}, {num20:F1}) = {num21:F1} ≤ [λu] = {steelBoxTrussCheckResult2.LamLimit:F0}",
						Demand = $"{num21:F1}",
						Capacity = $"[λu] = {steelBoxTrussCheckResult2.LamLimit:F0}",
						Unit = "—",
						Ratio = num23,
						State = ((!flag) ? SteelBoxTrussCheckState.Fail : SteelBoxTrussCheckState.Pass),
						Clause = "TCVN 5575:2024 (Bảng 34)"
					};
					list2.Add(steelBoxTrussCheckItem2);
					list.Add(new SteelBoxTrussCheckSummaryItem
					{
						Index = 1,
						Name = steelBoxTrussCheckItem2.Name,
						ValueText = $"λmax = {num21:F1}",
						LimitText = $"[λu] = {steelBoxTrussCheckResult2.LamLimit:F0}",
						Ratio = num23,
						State = steelBoxTrussCheckItem2.State
					});
				}
				else
				{
					double num24 = (steelBoxTrussCheckResult2.LamLimit = ((!(input.LamLimitComp <= 0.0)) ? input.LamLimitComp : 200.0));
					double num26 = Math.Abs(axialForceNKn);
					double num27 = num21 * Math.Sqrt(fydMpa / num);
					double num28 = zTT9njtneuK(num27, input.StabilityCurve);
					steelBoxTrussCheckResult2.LamBar = Math.Round(num27, 3);
					steelBoxTrussCheckResult2.Phi = Math.Round(num28, 3);
					double num29 = num26 * 1000.0 / (num9 * 100.0);
					double num30 = num29 / num3;
					double num31 = num26 * 1000.0 / (num28 * num9 * 100.0);
					double num32 = num31 / num3;
					steelBoxTrussCheckResult2.StressMpa = Math.Round(num31, 2);
					steelBoxTrussCheckResult2.StressLimitMpa = Math.Round(num3, 2);
					steelBoxTrussCheckResult2.FsRatio = Math.Round(num32, 2);
					SteelBoxTrussCheckItem steelBoxTrussCheckItem3 = new SteelBoxTrussCheckItem
					{
						Index = 1,
						Name = "Độ bền chịu nén đúng tâm",
						Symbol = "σ (Kiểm tra σ ≤ fyd·γc)",
						Formula = "σ = |N| / An ≤ fyd · γc",
						Substitution = $"{num26 * 1000.0:F1} / {num9 * 100.0:F1} = {num29:F2} MPa ≤ [f] = fyd·γc = {fydMpa:F2}·{num2:F2} = {num3:F2} MPa",
						Demand = $"{num29:F2}",
						Capacity = $"[f] = {num3:F2}",
						Unit = "MPa",
						Ratio = num30,
						State = ((num30 > 1.0) ? SteelBoxTrussCheckState.Fail : SteelBoxTrussCheckState.Pass),
						Clause = "TCVN 5575:2024 (7.2.1, CT 1)"
					};
					list2.Add(steelBoxTrussCheckItem3);
					if (!(num30 <= num22))
					{
						num22 = num30;
						value2 = "Độ bền nén";
					}
					if (steelBoxTrussCheckItem3.State == SteelBoxTrussCheckState.Fail)
					{
						flag = false;
					}
					SteelBoxTrussCheckItem steelBoxTrussCheckItem4 = new SteelBoxTrussCheckItem
					{
						Index = 2,
						Name = $"Ổn định uốn dọc (đường cong {input.StabilityCurve})",
						Symbol = "σstab (Kiểm tra σstab ≤ fyd·γc)",
						Formula = "σstab = |N| / (φ · A) ≤ fyd · γc",
						Substitution = $"{num26 * 1000.0:F1} / ({num28:F3} · {num9 * 100.0:F1}) = {num31:F2} MPa ≤ [f] = fyd·γc = {fydMpa:F2}·{num2:F2} = {num3:F2} MPa (λ\u0304={num27:F3}, φ={num28:F3})",
						Demand = $"{num31:F2}",
						Capacity = $"[f] = {num3:F2}",
						Unit = "MPa",
						Ratio = num32,
						State = ((num32 > 1.0) ? SteelBoxTrussCheckState.Fail : SteelBoxTrussCheckState.Pass),
						Clause = "TCVN 5575:2024 (7.3.1 & Bảng D.1)"
					};
					list2.Add(steelBoxTrussCheckItem4);
					if (!(num32 <= num22))
					{
						num22 = num32;
						value2 = "Ổn định nén";
					}
					if (steelBoxTrussCheckItem4.State == SteelBoxTrussCheckState.Fail)
					{
						flag = false;
					}
					double num33 = num21 / num24;
					SteelBoxTrussCheckItem steelBoxTrussCheckItem5 = new SteelBoxTrussCheckItem
					{
						Index = 3,
						Name = "Độ mảnh giới hạn thanh nén",
						Symbol = "λmax (Kiểm tra λmax ≤ [λu])",
						Formula = "λmax = max(λx, λy) ≤ [λu]",
						Substitution = $"max({num19:F1}, {num20:F1}) = {num21:F1} ≤ [λu] = {num24:F0}",
						Demand = $"{num21:F1}",
						Capacity = $"[λu] = {num24:F0}",
						Unit = "—",
						Ratio = num33,
						State = ((num33 > 1.0) ? SteelBoxTrussCheckState.Fail : SteelBoxTrussCheckState.Pass),
						Clause = "TCVN 5575:2024 (Bảng 33)"
					};
					list2.Add(steelBoxTrussCheckItem5);
					if (!(num33 <= num22))
					{
						num22 = num33;
						value2 = "Độ mảnh nén";
					}
					if (steelBoxTrussCheckItem5.State == SteelBoxTrussCheckState.Fail)
					{
						flag = false;
					}
					double num34 = Math.Max(0.8, num27);
					double num35 = Math.Min(2.3, 1.2 + 0.35 * num34);
					double num36 = num35;
					double num37 = num7 / num6 * Math.Sqrt(fydMpa / num);
					double num38 = num8 / num6 * Math.Sqrt(fydMpa / num);
					steelBoxTrussCheckResult2.LamBarW = Math.Round(num37, 3);
					steelBoxTrussCheckResult2.LamBarUw = Math.Round(num35, 3);
					steelBoxTrussCheckResult2.LamBarF = Math.Round(num38, 3);
					steelBoxTrussCheckResult2.LamBarUf = Math.Round(num36, 3);
					double num39 = num37 / num35;
					double num40 = num38 / num36;
					bool isLocalStable = !(num39 > 1.0) && num40 <= 1.0;
					steelBoxTrussCheckResult2.IsLocalStable = isLocalStable;
					SteelBoxTrussCheckItem steelBoxTrussCheckItem6 = new SteelBoxTrussCheckItem
					{
						Index = 4,
						Name = "Ổn định cục bộ bản vách",
						Symbol = "λ\u0304w (Kiểm tra λ\u0304w ≤ [λ\u0304uw])",
						Formula = "λ\u0304w = (hef / t) · √(fyd / E) ≤ [λ\u0304uw] = 1.20 + 0.35·λ\u0304 ≤ 2.30",
						Substitution = $"({num7:F1} / {num6:F1}) · √({fydMpa:F1} / {num:F0}) = {num37:F3} ≤ [λ\u0304uw] = 1.20 + 0.35·{num34:F3} = {num35:F3} (hef = {num7:F0} mm)",
						Demand = $"{num37:F3}",
						Capacity = $"[λ\u0304uw] = {num35:F3}",
						Unit = "—",
						Ratio = num39,
						State = ((num39 > 1.0) ? SteelBoxTrussCheckState.Fail : SteelBoxTrussCheckState.Pass),
						Clause = "TCVN 5575:2024 (Điều 7.3.8 & Bảng 9 Mục 2)"
					};
					list2.Add(steelBoxTrussCheckItem6);
					if (!(num39 <= num22))
					{
						num22 = num39;
						value2 = "Cục bộ vách";
					}
					if (steelBoxTrussCheckItem6.State == SteelBoxTrussCheckState.Fail)
					{
						flag = false;
					}
					SteelBoxTrussCheckItem steelBoxTrussCheckItem7 = new SteelBoxTrussCheckItem
					{
						Index = 5,
						Name = "Ổn định cục bộ bản cánh",
						Symbol = "λ\u0304f (Kiểm tra λ\u0304f ≤ [λ\u0304uf])",
						Formula = "λ\u0304f = (bef / t) · √(fyd / E) ≤ [λ\u0304uf] = 1.20 + 0.35·λ\u0304 ≤ 2.30",
						Substitution = $"({num8:F1} / {num6:F1}) · √({fydMpa:F1} / {num:F0}) = {num38:F3} ≤ [λ\u0304uf] = 1.20 + 0.35·{num34:F3} = {num36:F3} (bef = {num8:F0} mm)",
						Demand = $"{num38:F3}",
						Capacity = $"[λ\u0304uf] = {num36:F3}",
						Unit = "—",
						Ratio = num40,
						State = ((num40 > 1.0) ? SteelBoxTrussCheckState.Fail : SteelBoxTrussCheckState.Pass),
						Clause = "TCVN 5575:2024 (Điều 7.3.8 & Bảng 9 Mục 2)"
					};
					list2.Add(steelBoxTrussCheckItem7);
					if (!(num40 <= num22))
					{
						num22 = num40;
						value2 = "Cục bộ cánh";
					}
					if (steelBoxTrussCheckItem7.State == SteelBoxTrussCheckState.Fail)
					{
						flag = false;
					}
					list.Add(new SteelBoxTrussCheckSummaryItem
					{
						Index = 1,
						Name = steelBoxTrussCheckItem4.Name,
						ValueText = $"σstab = {num31:F2} MPa (φ={num28:F3})",
						LimitText = $"fyd·γc = {num3:F2} MPa",
						Ratio = num32,
						State = steelBoxTrussCheckItem4.State,
						Note = "FS = |N| / (φ·A·fyd·γc)"
					});
					list.Add(new SteelBoxTrussCheckSummaryItem
					{
						Index = 2,
						Name = steelBoxTrussCheckItem5.Name,
						ValueText = $"λmax = {num21:F1}",
						LimitText = $"[λu] = {num24:F0}",
						Ratio = num33,
						State = steelBoxTrussCheckItem5.State,
						Note = "λmax = max(λx, λy) ≤ [λu]"
					});
					list.Add(new SteelBoxTrussCheckSummaryItem
					{
						Index = 3,
						Name = steelBoxTrussCheckItem6.Name,
						ValueText = $"λ\u0304w = {num37:F3}",
						LimitText = $"[λ\u0304uw] = {num35:F3}",
						Ratio = num39,
						State = steelBoxTrussCheckItem6.State,
						Note = "hef/t·√(fyd/E) ≤ [λ\u0304uw]"
					});
					list.Add(new SteelBoxTrussCheckSummaryItem
					{
						Index = 4,
						Name = steelBoxTrussCheckItem7.Name,
						ValueText = $"λ\u0304f = {num38:F3}",
						LimitText = $"[λ\u0304uf] = {num36:F3}",
						Ratio = num40,
						State = steelBoxTrussCheckItem7.State,
						Note = "bef/t·√(fyd/E) ≤ [λ\u0304uf]"
					});
					stringBuilder.AppendLine("-> TRẠNG THÁI: NÉN ĐÚNG TÂM (N < 0)");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder11 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(52, 4, stringBuilder2);
					handler.AppendLiteral("  + Ổn định uốn dọc: σstab = ");
					handler.AppendFormatted(num31, "F2");
					handler.AppendLiteral(" MPa / ");
					handler.AppendFormatted(num3, "F2");
					handler.AppendLiteral(" MPa => FS = ");
					handler.AppendFormatted(num32, "F2");
					handler.AppendLiteral(" (");
					handler.AppendFormatted((num32 > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
					handler.AppendLiteral(")");
					stringBuilder11.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder12 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(27, 3, stringBuilder2);
					handler.AppendLiteral("  + Độ mảnh: λmax = ");
					handler.AppendFormatted(num21, "F1");
					handler.AppendLiteral(" / ");
					handler.AppendFormatted(num24, "F0");
					handler.AppendLiteral(" => ");
					handler.AppendFormatted((num33 > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
					stringBuilder12.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder13 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(38, 3, stringBuilder2);
					handler.AppendLiteral("  + Ổn định cục bộ vách: λ\u0304w = ");
					handler.AppendFormatted(num37, "F3");
					handler.AppendLiteral(" / ");
					handler.AppendFormatted(num35, "F3");
					handler.AppendLiteral(" => ");
					handler.AppendFormatted((num39 > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
					stringBuilder13.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder14 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(38, 3, stringBuilder2);
					handler.AppendLiteral("  + Ổn định cục bộ cánh: λ\u0304f = ");
					handler.AppendFormatted(num38, "F3");
					handler.AppendLiteral(" / ");
					handler.AppendFormatted(num36, "F3");
					handler.AppendLiteral(" => ");
					handler.AppendFormatted((num40 > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
					stringBuilder14.AppendLine(ref handler);
				}
			}
			else
			{
				double num41 = (steelBoxTrussCheckResult2.LamLimit = ((input.LamLimitTens <= 0.0) ? 400.0 : input.LamLimitTens));
				steelBoxTrussCheckResult2.Phi = 1.0;
				double num43 = axialForceNKn * 1000.0 / (num9 * 100.0);
				double num44 = num43 / num3;
				steelBoxTrussCheckResult2.StressMpa = Math.Round(num43, 2);
				steelBoxTrussCheckResult2.StressLimitMpa = Math.Round(num3, 2);
				steelBoxTrussCheckResult2.FsRatio = Math.Round(num44, 2);
				steelBoxTrussCheckResult2.IsLocalStable = true;
				SteelBoxTrussCheckItem steelBoxTrussCheckItem8 = new SteelBoxTrussCheckItem
				{
					Index = 1,
					Name = "Độ bền kéo đúng tâm",
					Symbol = "σ (Kiểm tra σ ≤ fyd·γc)",
					Formula = "σ = N / An ≤ fyd · γc",
					Substitution = $"{axialForceNKn * 1000.0:F1} / {num9 * 100.0:F1} = {num43:F2} MPa ≤ [f] = fyd·γc = {fydMpa:F2}·{num2:F2} = {num3:F2} MPa",
					Demand = $"{num43:F2}",
					Capacity = $"[f] = {num3:F2}",
					Unit = "MPa",
					Ratio = num44,
					State = ((num44 > 1.0) ? SteelBoxTrussCheckState.Fail : SteelBoxTrussCheckState.Pass),
					Clause = "TCVN 5575:2024 (7.2.1, CT 1)"
				};
				list2.Add(steelBoxTrussCheckItem8);
				if (num44 > num22)
				{
					num22 = num44;
					value2 = "Độ bền kéo";
				}
				if (steelBoxTrussCheckItem8.State == SteelBoxTrussCheckState.Fail)
				{
					flag = false;
				}
				double num45 = num21 / num41;
				SteelBoxTrussCheckItem steelBoxTrussCheckItem9 = new SteelBoxTrussCheckItem
				{
					Index = 2,
					Name = "Độ mảnh giới hạn thanh kéo",
					Symbol = "λmax (Kiểm tra λmax ≤ [λu])",
					Formula = "λmax = max(λx, λy) ≤ [λu]",
					Substitution = $"max({num19:F1}, {num20:F1}) = {num21:F1} ≤ [λu] = {num41:F0}",
					Demand = $"{num21:F1}",
					Capacity = $"[λu] = {num41:F0}",
					Unit = "—",
					Ratio = num45,
					State = ((num45 > 1.0) ? SteelBoxTrussCheckState.Fail : SteelBoxTrussCheckState.Pass),
					Clause = "TCVN 5575:2024 (Bảng 34)"
				};
				list2.Add(steelBoxTrussCheckItem9);
				if (num45 > num22)
				{
					num22 = num45;
					value2 = "Độ mảnh kéo";
				}
				if (steelBoxTrussCheckItem9.State == SteelBoxTrussCheckState.Fail)
				{
					flag = false;
				}
				SteelBoxTrussCheckItem item = new SteelBoxTrussCheckItem
				{
					Index = 3,
					Name = "Ổn định tổng thể uốn dọc",
					Symbol = "σ (Kiểm tra uốn dọc)",
					Formula = "Miễn kiểm tra khi thanh chịu kéo đúng tâm",
					Substitution = "Thanh giàn chịu lực kéo đúng tâm (N > 0), không xảy ra uốn dọc.",
					Demand = "—",
					Capacity = "—",
					Unit = "—",
					Ratio = 0.0,
					State = SteelBoxTrussCheckState.NotRequired,
					Clause = "TCVN 5575:2024 (Mục 7.3)"
				};
				list2.Add(item);
				SteelBoxTrussCheckItem item2 = new SteelBoxTrussCheckItem
				{
					Index = 4,
					Name = "Ổn định cục bộ bản vách & cánh",
					Symbol = "λ\u0304w, λ\u0304f (Kiểm tra oằn cục bộ)",
					Formula = "Miễn kiểm tra khi thanh chịu kéo đúng tâm",
					Substitution = "Không xuất hiện ứng suất nén trong tiết diện nên không xảy ra mất ổn định cục bộ.",
					Demand = "—",
					Capacity = "—",
					Unit = "—",
					Ratio = 0.0,
					State = SteelBoxTrussCheckState.NotRequired,
					Clause = "TCVN 5575:2024 (Bảng 9)"
				};
				list2.Add(item2);
				list.Add(new SteelBoxTrussCheckSummaryItem
				{
					Index = 1,
					Name = steelBoxTrussCheckItem8.Name,
					ValueText = $"σ = {num43:F2} MPa",
					LimitText = $"fyd·γc = {num3:F2} MPa",
					Ratio = num44,
					State = steelBoxTrussCheckItem8.State,
					Note = "FS = N / (A·fyd·γc)"
				});
				list.Add(new SteelBoxTrussCheckSummaryItem
				{
					Index = 2,
					Name = steelBoxTrussCheckItem9.Name,
					ValueText = $"λmax = {num21:F1}",
					LimitText = $"[λu] = {num41:F0}",
					Ratio = num45,
					State = steelBoxTrussCheckItem9.State,
					Note = "λmax = max(λx, λy) ≤ [λu]"
				});
				stringBuilder.AppendLine("-> TRẠNG THÁI: KÉO ĐÚNG TÂM (N > 0)");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder15 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(43, 4, stringBuilder2);
				handler.AppendLiteral("  + Độ bền kéo: σ = ");
				handler.AppendFormatted(num43, "F2");
				handler.AppendLiteral(" MPa / ");
				handler.AppendFormatted(num3, "F2");
				handler.AppendLiteral(" MPa => FS = ");
				handler.AppendFormatted(num44, "F2");
				handler.AppendLiteral(" (");
				handler.AppendFormatted((num44 > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
				handler.AppendLiteral(")");
				stringBuilder15.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder16 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(27, 3, stringBuilder2);
				handler.AppendLiteral("  + Độ mảnh: λmax = ");
				handler.AppendFormatted(num21, "F1");
				handler.AppendLiteral(" / ");
				handler.AppendFormatted(num41, "F0");
				handler.AppendLiteral(" => ");
				handler.AppendFormatted((num45 > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
				stringBuilder16.AppendLine(ref handler);
			}
			SteelBoxTrussCalcStep item3 = new SteelBoxTrussCalcStep
			{
				Index = "1",
				Title = "Đặc trưng hình học tiết diện & Độ mảnh cấu kiện",
				Clause = "Mục 7.1 & Mục 7.4 TCVN 5575:2024",
				Formula = "A = 2t(B+H-2t);   ix = √(Ix/A);   iy = √(Iy/A);   λx = μx·L/ix;   λy = μy·L/iy;   λmax = max(λx, λy)",
				Substitution = $"Kích thước: B = {num4:F0} mm, H = {num5:F0} mm, t = {num6:F1} mm, hef = {num7:F0} mm, bef = {num8:F0} mm\nDiện tích: A = {num9:F2} cm²; Quán tính: Ix = {steelBoxTrussCheckResult2.Props.IxCm4:F1} cm⁴, Iy = {steelBoxTrussCheckResult2.Props.IyCm4:F1} cm⁴\nBán kính quán tính: ix = {num12:F2} cm, iy = {num13:F2} cm\nChiều dài tính toán: Lx = {num17:F2} m (μx={num15:F2}), Ly = {num18:F2} m (μy={num16:F2})\nĐộ mảnh: λx = {num19:F1}, λy = {num20:F1} → λmax = {num21:F1}",
				Evaluation = $"Độ mảnh lớn nhất: λmax = {num21:F1} ≤ Giới hạn [λu] = {steelBoxTrussCheckResult2.LamLimit:F0}",
				State = ((num21 > steelBoxTrussCheckResult2.LamLimit) ? SteelBoxTrussCheckState.Fail : SteelBoxTrussCheckState.Pass),
				Note = "Chiều dài tính toán xét hệ số liên kết nút giàn μx, μy theo sơ đồ khung kết cấu."
			};
			list3.Add(item3);
			SteelBoxTrussCalcStep item4 = new SteelBoxTrussCalcStep
			{
				Index = "2",
				Title = "Chỉ tiêu vật liệu thép & Cường độ tính toán",
				Clause = "Bảng 1, Bảng 3 & Bảng 4 TCVN 5575:2024",
				Formula = "fyd = fy / γm;   [f] = fyd · γc;   E = 206,000 MPa",
				Substitution = $"Mác thép: fy = {fyMpa:F1} MPa, fu = {input.FuMpa:F1} MPa\nHệ số độ tin cậy vật liệu: γm = {value:F2} → fyd = {fydMpa:F2} MPa\nHệ số điều kiện làm việc: γc = {num2:F2} → [f] = {num3:F2} MPa\nMô đun đàn hồi: E = {num:F0} MPa",
				Evaluation = $"Cường độ tính toán chịu nén/kéo giới hạn: [f] = {num3:F2} MPa",
				State = SteelBoxTrussCheckState.Pass,
				Note = "Giá trị cường độ tiêu chuẩn fy lấy theo chiều dày t của bản thành theo tiêu chuẩn chế tạo."
			};
			list3.Add(item4);
			if (axialForceNKn <= 0.0)
			{
				if (!(axialForceNKn >= 0.0))
				{
					double num46 = Math.Abs(axialForceNKn);
					double num47 = num46 * 1000.0 / (num9 * 100.0);
					SteelBoxTrussCalcStep item5 = new SteelBoxTrussCalcStep
					{
						Index = "3",
						Title = "Kiểm tra độ bền chịu nén đúng tâm",
						Clause = "Điều 7.2.1 (Công thức 1) TCVN 5575:2024",
						Formula = "σ = |N| / An ≤ fyd · γc",
						Substitution = $"Lực nén tính toán: N = {axialForceNKn:F2} kN (|N| = {num46:F2} kN, Tổ hợp: {input.ComboName})\nDiện tích tiết diện: A = {num9:F2} cm²\nỨng suất nén thuần túy: σ = ({num46:F2} · 10³) / ({num9 * 100.0:F1}) = {num47:F2} MPa\nCường độ giới hạn: [f] = fyd · γc = {fydMpa:F2} · {num2:F2} = {num3:F2} MPa",
						Evaluation = $"Tỷ số ứng suất nén thuần túy: σ = {num47:F2} MPa ≤ [f] = {num3:F2} MPa (Ratio = {num47 / num3 * 100.0:F1}%) → {((num47 > num3) ? "KHÔNG ĐẠT" : "ĐẠT")}",
						State = ((num47 > num3) ? SteelBoxTrussCheckState.Fail : SteelBoxTrussCheckState.Pass),
						Note = "Kiểm tra bền thuần túy khi không xét uốn dọc theo Điều 7.2.1."
					};
					list3.Add(item5);
					SteelBoxTrussCalcStep item6 = new SteelBoxTrussCalcStep
					{
						Index = "4",
						Title = "Kiểm tra ổn định tổng thể uốn dọc (Nén đúng tâm)",
						Clause = "Điều 7.3.1 & Phụ lục D (Bảng D.1) TCVN 5575:2024",
						Formula = "σstab = |N| / (φ · A) ≤ fyd · γc;   λ\u0304 = λmax · √(fyd / E)",
						Substitution = $"Độ mảnh quy ước: λ\u0304 = {num21:F1} · √({fydMpa:F1} / {num:F0}) = {steelBoxTrussCheckResult2.LamBar:F3}\nĐường cong ổn định: {input.StabilityCurve} → Hệ số uốn dọc: φ = {steelBoxTrussCheckResult2.Phi:F3}\nỨng suất uốn dọc: σstab = ({num46:F2} · 10³) / ({steelBoxTrussCheckResult2.Phi:F3} · {num9 * 100.0:F1}) = {steelBoxTrussCheckResult2.StressMpa:F2} MPa\nGiới hạn cho phép: [f] = fyd · γc = {fydMpa:F2} · {num2:F2} = {num3:F2} MPa",
						Evaluation = $"Tỷ số ổn định uốn dọc: σstab = {steelBoxTrussCheckResult2.StressMpa:F2} MPa ≤ [f] = {num3:F2} MPa (FS = {steelBoxTrussCheckResult2.FsRatio * 100.0:F1}%) → {((steelBoxTrussCheckResult2.FsRatio > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT AN TOÀN")}",
						State = ((steelBoxTrussCheckResult2.FsRatio > 1.0) ? SteelBoxTrussCheckState.Fail : SteelBoxTrussCheckState.Pass),
						Note = "Hệ số φ nội suy chính xác theo Bảng D.1 tương ứng với đường cong ổn định thực tế."
					};
					list3.Add(item6);
					SteelBoxTrussCalcStep item7 = new SteelBoxTrussCalcStep
					{
						Index = "5",
						Title = "Kiểm tra độ mảnh giới hạn thanh nén",
						Clause = "Điều 7.4.1 & Bảng 33 TCVN 5575:2024",
						Formula = "λmax = max(λx, λy) ≤ [λu]",
						Substitution = $"Độ mảnh phương x: λx = {num19:F1}\nĐộ mảnh phương y: λy = {num20:F1}\nĐộ mảnh lớn nhất: λmax = {num21:F1} ≤ Độ mảnh giới hạn [λu] = {steelBoxTrussCheckResult2.LamLimit:F0}",
						Evaluation = $"Tỷ số độ mảnh: λmax = {num21:F1} ≤ [λu] = {steelBoxTrussCheckResult2.LamLimit:F0} ({num21 / steelBoxTrussCheckResult2.LamLimit * 100.0:F1}%) → {((num21 > steelBoxTrussCheckResult2.LamLimit) ? "KHÔNG ĐẠT" : "ĐẠT AN TOÀN")}",
						State = ((num21 > steelBoxTrussCheckResult2.LamLimit) ? SteelBoxTrussCheckState.Fail : SteelBoxTrussCheckState.Pass),
						Note = "Độ mảnh giới hạn thanh nén giàn [λu] = 180~200 theo quy định Bảng 33."
					};
					list3.Add(item7);
					SteelBoxTrussCalcStep item8 = new SteelBoxTrussCalcStep
					{
						Index = "6",
						Title = "Kiểm tra ổn định cục bộ bản vách & bản cánh thép hộp",
						Clause = "Điều 7.3.8 & Bảng 9 (Mục 2) TCVN 5575:2024",
						Formula = "Bản vách: λ\u0304w = (hef / t) · √(fyd / E) ≤ [λ\u0304uw] = 1.20 + 0.35·λ\u0304 ≤ 2.30;   Bản cánh: λ\u0304f = (bef / t) · √(fyd / E) ≤ [λ\u0304uf]",
						Substitution = $"Bản vách: hef = {num7:F0} mm, t = {num6:F1} mm → λ\u0304w = {steelBoxTrussCheckResult2.LamBarW:F3} ≤ [λ\u0304uw] = {steelBoxTrussCheckResult2.LamBarUw:F3} (Ratio = {steelBoxTrussCheckResult2.LamBarW / steelBoxTrussCheckResult2.LamBarUw:F2})\nBản cánh: bef = {num8:F0} mm, t = {num6:F1} mm → λ\u0304f = {steelBoxTrussCheckResult2.LamBarF:F3} ≤ [λ\u0304uf] = {steelBoxTrussCheckResult2.LamBarUf:F3} (Ratio = {steelBoxTrussCheckResult2.LamBarF / steelBoxTrussCheckResult2.LamBarUf:F2})\nQuy chuẩn: [λ\u0304u] tính theo bản vách tựa hai cạnh chịu nén đúng tâm: [λ\u0304uw] = 1.20 + 0.35·{Math.Max(0.8, steelBoxTrussCheckResult2.LamBar):F3} = {steelBoxTrussCheckResult2.LamBarUw:F3}",
						Evaluation = $"Bản vách: {steelBoxTrussCheckResult2.LamBarW:F3} ≤ [λ\u0304uw] = {steelBoxTrussCheckResult2.LamBarUw:F3} | Bản cánh: {steelBoxTrussCheckResult2.LamBarF:F3} ≤ [λ\u0304uf] = {steelBoxTrussCheckResult2.LamBarUf:F3} → {((!steelBoxTrussCheckResult2.IsLocalStable) ? "KHÔNG ĐẠT (OẰN CỤC BỘ)" : "ĐẠT CẢ 2 BẢN")}",
						State = ((!steelBoxTrussCheckResult2.IsLocalStable) ? SteelBoxTrussCheckState.Fail : SteelBoxTrussCheckState.Pass),
						Note = "Bản thành hộp tựa hai cạnh song song theo Bảng 9 Mục 2 có giới hạn [λ\u0304uw] = 1.20 + 0.35·λ\u0304 (khống chế 1.48 ≤ [λ\u0304uw] ≤ 2.30)."
					};
					list3.Add(item8);
				}
			}
			else
			{
				SteelBoxTrussCalcStep item9 = new SteelBoxTrussCalcStep
				{
					Index = "3",
					Title = "Kiểm tra độ bền chịu kéo đúng tâm",
					Clause = "Điều 7.2.1 (Công thức 1) TCVN 5575:2024",
					Formula = "σ = N / An ≤ fyd · γc",
					Substitution = $"Lực kéo tính toán: N = {axialForceNKn:F2} kN (Tổ hợp: {input.ComboName})\nDiện tích thực: An ≈ A = {num9:F2} cm² = {num9 * 100.0:F1} mm²\nỨng suất kéo: σ = ({axialForceNKn:F2} · 10³) / ({num9 * 100.0:F1}) = {steelBoxTrussCheckResult2.StressMpa:F2} MPa\nKhả năng chịu kéo: [f] = fyd · γc = {fydMpa:F2} · {num2:F2} = {num3:F2} MPa",
					Evaluation = $"Tỷ số ứng suất: σ = {steelBoxTrussCheckResult2.StressMpa:F2} MPa ≤ [f] = {num3:F2} MPa (FS = {steelBoxTrussCheckResult2.FsRatio * 100.0:F1}%) → {((steelBoxTrussCheckResult2.FsRatio > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT AN TOÀN")}",
					State = ((steelBoxTrussCheckResult2.FsRatio > 1.0) ? SteelBoxTrussCheckState.Fail : SteelBoxTrussCheckState.Pass),
					Note = "Với liên kết hàn, diện tích thực An lấy bằng diện tích nguyên A của thanh thép hộp."
				};
				list3.Add(item9);
			}
			SteelBoxTrussCalcStep item10 = new SteelBoxTrussCalcStep
			{
				Index = (list3.Count + 1).ToString(),
				Title = "Đánh giá tổng thể & Kết luận khả năng chịu lực",
				Clause = "TCVN 5575:2024",
				Formula = "Max Ratio = max(FS_bền, FS_ổn_định, FS_độ_mảnh, FS_cục_bộ) ≤ 1.00",
				Substitution = $"Hệ số nguy hiểm nhất: {value2} với Ratio = {num22:F2} ({num22 * 100.0:F1}%)\nTổng số tiêu chí kiểm toán: {list2.Count} điều kiện\nKết luận chung: {(flag ? "KẾT CẤU ĐẠT YÊU CẦU CHỊU LỰC AN TOÀN" : "KẾT CẤU KHÔNG ĐẠT - CẦN TĂNG TIẾT DIỆN HOẶC GIẢM CHIỀU DÀI TÍNH TOÁN")}",
				Evaluation = ((!flag) ? "KHÔNG ĐẠT YÊU CẦU" : "ĐẠT TIÊU CHUẨN TCVN 5575:2024"),
				State = ((!flag) ? SteelBoxTrussCheckState.Fail : SteelBoxTrussCheckState.Pass),
				Note = "Kết quả đã xét toàn bộ các hệ số tin cậy γm và hệ số điều kiện làm việc γc."
			};
			list3.Add(item10);
			stringBuilder10.AppendLine("================================================================================");
			stringBuilder10.AppendLine(" THUYẾT MINH TÍNH TOÁN KÉO / NÉN ĐÚNG TÂM THÉP HỘP — TCVN 5575:2024");
			stringBuilder2 = stringBuilder10;
			StringBuilder stringBuilder17 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(30, 3, stringBuilder2);
			handler.AppendLiteral(" Cấu kiện: ");
			handler.AppendFormatted(input.SectionName);
			handler.AppendLiteral(" | Thanh: ");
			handler.AppendFormatted(input.MemberLabel);
			handler.AppendLiteral(" | L = ");
			handler.AppendFormatted(num14, "F2");
			handler.AppendLiteral(" m");
			stringBuilder17.AppendLine(ref handler);
			stringBuilder10.AppendLine("================================================================================");
			stringBuilder10.AppendLine();
			foreach (SteelBoxTrussCalcStep item11 in list3)
			{
				stringBuilder2 = stringBuilder10;
				StringBuilder stringBuilder18 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(6, 3, stringBuilder2);
				handler.AppendLiteral("[");
				handler.AppendFormatted(item11.Index);
				handler.AppendLiteral("] ");
				handler.AppendFormatted(item11.Title);
				handler.AppendLiteral(" (");
				handler.AppendFormatted(item11.Clause);
				handler.AppendLiteral(")");
				stringBuilder18.AppendLine(ref handler);
				stringBuilder2 = stringBuilder10;
				StringBuilder stringBuilder19 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
				handler.AppendLiteral("  - Công thức : ");
				handler.AppendFormatted(item11.Formula);
				stringBuilder19.AppendLine(ref handler);
				stringBuilder2 = stringBuilder10;
				StringBuilder stringBuilder20 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
				handler.AppendLiteral("  - Tính toán : ");
				handler.AppendFormatted(item11.Substitution.Replace("\n", "\n                "));
				stringBuilder20.AppendLine(ref handler);
				stringBuilder2 = stringBuilder10;
				StringBuilder stringBuilder21 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(20, 2, stringBuilder2);
				handler.AppendLiteral("  - Đánh giá  : ");
				handler.AppendFormatted(item11.Evaluation);
				handler.AppendLiteral("  [");
				handler.AppendFormatted(item11.StateBadgeText);
				handler.AppendLiteral("]");
				stringBuilder21.AppendLine(ref handler);
				if (!string.IsNullOrWhiteSpace(item11.Note))
				{
					stringBuilder2 = stringBuilder10;
					StringBuilder stringBuilder22 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
					handler.AppendLiteral("  - Ghi chú   : ");
					handler.AppendFormatted(item11.Note);
					stringBuilder22.AppendLine(ref handler);
				}
				stringBuilder10.AppendLine();
			}
			stringBuilder2 = stringBuilder10;
			StringBuilder stringBuilder23 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(26, 2, stringBuilder2);
			handler.AppendLiteral("KẾT LUẬN: ");
			handler.AppendFormatted(flag ? "ĐẠT" : "KHÔNG ĐẠT");
			handler.AppendLiteral(" (Max Ratio = ");
			handler.AppendFormatted(num22 * 100.0, "F1");
			handler.AppendLiteral("%)");
			stringBuilder23.AppendLine(ref handler);
			steelBoxTrussCheckResult2.OverallState = ((!flag) ? SteelBoxTrussCheckState.Fail : SteelBoxTrussCheckState.Pass);
			steelBoxTrussCheckResult2.MaxRatio = Math.Round(num22, 2);
			steelBoxTrussCheckResult2.MaxRatioCheckName = $"{value2} ({num22 * 100.0:F1}%)";
			steelBoxTrussCheckResult2.CheckItems = list;
			steelBoxTrussCheckResult2.Checks = list2;
			steelBoxTrussCheckResult2.ExplanationSteps = list3;
			steelBoxTrussCheckResult2.FullExplanationText = stringBuilder10.ToString();
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder24 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
			handler.AppendLiteral("=> KẾT LUẬN: ");
			handler.AppendFormatted(steelBoxTrussCheckResult2.OverallText);
			stringBuilder24.AppendLine(ref handler);
			steelBoxTrussCheckResult2.DetailReport = stringBuilder.ToString();
			return steelBoxTrussCheckResult2;
		}
		steelBoxTrussCheckResult2.OverallState = SteelBoxTrussCheckState.Fail;
		steelBoxTrussCheckResult2.MaxRatio = 999.0;
		steelBoxTrussCheckResult2.MaxRatioCheckName = "Dữ liệu không hợp lệ (NaN hoặc kích thước <= 0)";
		steelBoxTrussCheckResult2.DetailReport = "Lỗi: Dữ liệu đầu vào chứa giá trị không hợp lệ (NaN hoặc kích thước <= 0)";
		return steelBoxTrussCheckResult2;
	}

	static SteelBoxTrussCalculator()
	{
		Nodes = new double[43]
		{
			0.4, 0.6, 0.8, 1.0, 1.2, 1.4, 1.6, 1.8, 2.0, 2.2,
			2.4, 2.6, 2.8, 3.0, 3.2, 3.4, 3.6, 3.8, 4.0, 4.2,
			4.4, 4.6, 4.8, 5.0, 5.2, 5.4, 5.6, 5.8, 6.0, 6.2,
			6.4, 6.6, 6.8, 7.0, 7.2, 7.4, 7.6, 7.8, 8.0, 8.5,
			9.0, 9.5, 10.0
		};
		z1F9nNerOF7 = new double[43]
		{
			1.0, 0.994, 0.981, 0.968, 0.953, 0.938, 0.92, 0.9, 0.877, 0.851,
			0.821, 0.786, 0.747, 0.704, 0.66, 0.616, 0.572, 0.531, 0.492, 0.456,
			0.423, 0.392, 0.365, 0.34, 0.317, 0.297, 0.278, 0.261, 0.245, 0.23,
			0.217, 0.205, 0.194, 0.184, 0.174, 0.165, 0.157, 0.15, 0.143, 0.127,
			0.114, 0.103, 0.093
		};
		vLl9ncVn5YR = new double[43]
		{
			1.0, 0.986, 0.967, 0.948, 0.927, 0.905, 0.881, 0.855, 0.826, 0.794,
			0.76, 0.723, 0.683, 0.643, 0.602, 0.562, 0.524, 0.487, 0.453, 0.422,
			0.393, 0.366, 0.341, 0.319, 0.299, 0.28, 0.263, 0.247, 0.233, 0.219,
			0.207, 0.196, 0.186, 0.176, 0.167, 0.159, 0.151, 0.144, 0.138, 0.123,
			0.11, 0.1, 0.09
		};
		kO59nTKZ3lo = new double[43]
		{
			0.984, 0.956, 0.929, 0.901, 0.872, 0.842, 0.811, 0.778, 0.744, 0.709,
			0.672, 0.635, 0.598, 0.562, 0.527, 0.493, 0.46, 0.43, 0.402, 0.375,
			0.351, 0.329, 0.308, 0.289, 0.271, 0.255, 0.241, 0.227, 0.214, 0.203,
			0.192, 0.182, 0.173, 0.164, 0.156, 0.149, 0.142, 0.135, 0.129, 0.116,
			0.105, 0.095, 0.086
		};
	}

	internal static bool zioI5uQopeSmArvPldE6()
	{
		return zxdqh3QodojNBByjWm3m == null;
	}
}
