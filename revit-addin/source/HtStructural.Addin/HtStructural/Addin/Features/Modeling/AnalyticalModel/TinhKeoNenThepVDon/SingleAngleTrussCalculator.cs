using System;
using System.Collections.Generic;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepVDon;

public static class SingleAngleTrussCalculator
{
	private static readonly double[] Nodes;

	private static readonly double[] TuQM44usGGt;

	private static object SbqEVEQE9tAmZkQfPkks;

	public static double XpFM4EWALO4(double double_1)
	{
		if (double.IsNaN(double_1) || double.IsInfinity(double_1))
		{
			return 0.001;
		}
		if (double_1 > Nodes[0])
		{
			if (!(double_1 >= Nodes[Nodes.Length - 1]))
			{
				for (int i = 0; i < Nodes.Length - 1; i++)
				{
					if (!(double_1 < Nodes[i]) && double_1 <= Nodes[i + 1])
					{
						double num = Nodes[i];
						double num2 = Nodes[i + 1];
						double num3 = TuQM44usGGt[i];
						double num4 = TuQM44usGGt[i + 1];
						return num3 + (double_1 - num) * (num4 - num3) / (num2 - num);
					}
				}
				return 0.984;
			}
			double num5 = Nodes[Nodes.Length - 1];
			return TuQM44usGGt[TuQM44usGGt.Length - 1] * Math.Pow(num5 / double_1, 2.0);
		}
		return 0.984;
	}

	public static SingleAngleTrussCheckResult Calculate(SingleAngleTrussInput input)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		SingleAngleTrussCheckResult singleAngleTrussCheckResult = new SingleAngleTrussCheckResult();
		List<SingleAngleCheckSummaryItem> list = new List<SingleAngleCheckSummaryItem>();
		if (!double.IsNaN(input.AxialForceNKn) && !double.IsInfinity(input.AxialForceNKn) && !(input.LegBMm <= 0.0) && input.ThicknessTMm > 0.0)
		{
			double fyMpa = input.FyMpa;
			double value = ((input.GammaM <= 0.0) ? 1.05 : input.GammaM);
			double fydMpa = input.FydMpa;
			double num = ((input.ElasticModulusMpa <= 0.0) ? 206000.0 : input.ElasticModulusMpa);
			double num2 = ((input.GammaC <= 0.0) ? 0.75 : input.GammaC);
			double num3 = fydMpa * num2;
			double num4 = ((input.LegBMm <= 0.0) ? 100.0 : input.LegBMm);
			double num5 = ((input.ThicknessTMm <= 0.0) ? 8.0 : input.ThicknessTMm);
			double num6 = (2.0 * num4 - num5) * num5 / 100.0;
			if (!(num6 > 0.0))
			{
				num6 = 0.01;
			}
			double num7 = num4 * num5;
			double num8 = (num4 - num5) * num5;
			double num9 = num4 / 2.0;
			double num10 = num5 / 2.0;
			double num11 = (num7 * num9 + num8 * num10) / (num7 + num8);
			double num12 = (num5 * Math.Pow(num4, 3.0) / 12.0 + num7 * Math.Pow(num9 - num11, 2.0) + ((num4 - num5) * Math.Pow(num5, 3.0) / 12.0 + num8 * Math.Pow(num10 - num11, 2.0))) / 10000.0;
			double num13 = Math.Sqrt(Math.Max(0.0001, num12 / num6));
			double num14 = num13 / 1.56;
			singleAngleTrussCheckResult.Props.LegBMm = num4;
			singleAngleTrussCheckResult.Props.ThicknessTMm = num5;
			singleAngleTrussCheckResult.Props.GrossAreaCm2 = Math.Round(num6, 2);
			singleAngleTrussCheckResult.Props.IxCm4 = Math.Round(num12, 2);
			singleAngleTrussCheckResult.Props.IyCm4 = Math.Round(num12, 2);
			singleAngleTrussCheckResult.Props.RadiusIxCm = Math.Round(num13, 2);
			singleAngleTrussCheckResult.Props.RadiusIyCm = Math.Round(num13, 2);
			singleAngleTrussCheckResult.Props.RadiusIMinCm = Math.Round(num14, 2);
			singleAngleTrussCheckResult.Props.YBarMm = Math.Round(num11, 1);
			double num15 = ((input.LengthM <= 0.0) ? 1.0 : input.LengthM);
			double num16 = ((input.Mu <= 0.0) ? 1.0 : input.Mu);
			double num17 = num16 * num15;
			singleAngleTrussCheckResult.Length0M = Math.Round(num17, 2);
			double value2 = num17 * 100.0 / num13;
			double num18 = num17 * 100.0 / num14;
			double num19 = num18;
			singleAngleTrussCheckResult.LamX = Math.Round(value2, 1);
			singleAngleTrussCheckResult.LamY = Math.Round(value2, 1);
			singleAngleTrussCheckResult.LamMin = Math.Round(num18, 1);
			singleAngleTrussCheckResult.LamMax = Math.Round(num19, 1);
			double axialForceNKn = input.AxialForceNKn;
			double num20 = 0.0;
			string text = string.Empty;
			bool flag = true;
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(47, 1, stringBuilder2);
			handler.AppendLiteral("=== KẾT QUẢ KIỂM TOÁN CẤU KIỆN THÉP V ĐƠN: ");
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
			handler = new StringBuilder.AppendInterpolatedStringHandler(55, 3, stringBuilder2);
			handler.AppendLiteral("Kích thước: Cánh b = ");
			handler.AppendFormatted(num4, "F0");
			handler.AppendLiteral(" mm, Chiều dày t = ");
			handler.AppendFormatted(num5, "F1");
			handler.AppendLiteral(" mm => A = ");
			handler.AppendFormatted(num6, "F2");
			handler.AppendLiteral(" cm²");
			stringBuilder5.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(50, 2, stringBuilder2);
			handler.AppendLiteral("Bán kính quán tính: ix = iy = ");
			handler.AppendFormatted(num13, "F2");
			handler.AppendLiteral(" cm, imin(u-u) = ");
			handler.AppendFormatted(num14, "F2");
			handler.AppendLiteral(" cm");
			stringBuilder6.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(33, 2, stringBuilder2);
			handler.AppendLiteral("Chiều dài tính toán: L0 = ");
			handler.AppendFormatted(num17, "F2");
			handler.AppendLiteral(" m (μ=");
			handler.AppendFormatted(num16);
			handler.AppendLiteral(")");
			stringBuilder7.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(39, 3, stringBuilder2);
			handler.AppendLiteral("Độ mảnh: λx = ");
			handler.AppendFormatted(value2, "F1");
			handler.AppendLiteral(", λmin(u-u) = ");
			handler.AppendFormatted(num18, "F1");
			handler.AppendLiteral(" => λmax = ");
			handler.AppendFormatted(num19, "F1");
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
			List<SingleAngleCheckItem> list2 = new List<SingleAngleCheckItem>();
			List<SingleAngleCalcStep> list3 = new List<SingleAngleCalcStep>();
			StringBuilder stringBuilder10 = new StringBuilder();
			if (!(axialForceNKn <= 0.0))
			{
				double num21 = (singleAngleTrussCheckResult.LamLimit = ((input.LamLimitTens <= 0.0) ? 400.0 : input.LamLimitTens));
				singleAngleTrussCheckResult.Phi = 1.0;
				double num23 = axialForceNKn * 1000.0 / (num6 * 100.0);
				double num24 = ((num3 <= 0.0) ? 999.0 : (num23 / num3));
				singleAngleTrussCheckResult.StressMpa = Math.Round(num23, 2);
				singleAngleTrussCheckResult.StressLimitMpa = Math.Round(num3, 2);
				singleAngleTrussCheckResult.FsRatio = Math.Round(num24, 2);
				singleAngleTrussCheckResult.IsLocalStable = true;
				SingleAngleCheckItem singleAngleCheckItem2 = new SingleAngleCheckItem
				{
					Index = 1,
					Name = "Độ bền chịu kéo đúng tâm",
					Symbol = "σ (Kiểm tra σ ≤ fyd·γc)",
					Formula = "σ = N / An ≤ fyd · γc",
					Substitution = $"{axialForceNKn * 1000.0:F1} / {num6 * 100.0:F1} = {num23:F2} MPa ≤ [f] = fyd·γc = {fydMpa:F2}·{num2:F2} = {num3:F2} MPa",
					Demand = $"{num23:F2}",
					Capacity = $"[f] = {num3:F2}",
					Unit = "MPa",
					Ratio = num24,
					State = ((num24 > 1.0) ? SingleAngleTrussCheckState.Fail : SingleAngleTrussCheckState.Pass),
					Clause = "TCVN 5575:2024 (7.2.1, CT 1)"
				};
				list2.Add(singleAngleCheckItem2);
				if (!(num24 <= num20))
				{
					num20 = num24;
					text = "Độ bền kéo";
				}
				if (!(num24 <= 1.0))
				{
					flag = false;
				}
				double num25 = ((num21 <= 0.0) ? 999.0 : (num19 / num21));
				SingleAngleCheckItem singleAngleCheckItem3 = new SingleAngleCheckItem
				{
					Index = 2,
					Name = "Độ mảnh giới hạn thanh kéo",
					Symbol = "λmax (Kiểm tra λmax ≤ [λu])",
					Formula = "λmax = max(λx, λmin) ≤ [λu]",
					Substitution = $"max({value2:F1}, {num18:F1}) = {num19:F1} ≤ [λu] = {num21:F0}",
					Demand = $"{num19:F1}",
					Capacity = $"[λu] = {num21:F0}",
					Unit = "—",
					Ratio = num25,
					State = ((num19 > num21) ? SingleAngleTrussCheckState.Fail : SingleAngleTrussCheckState.Pass),
					Clause = "TCVN 5575:2024 (Bảng 34)"
				};
				list2.Add(singleAngleCheckItem3);
				if (!(num25 <= num20))
				{
					num20 = num25;
					text = "Độ mảnh kéo";
				}
				if (!(num19 <= num21))
				{
					flag = false;
				}
				SingleAngleCheckItem item = new SingleAngleCheckItem
				{
					Index = 3,
					Name = "Ổn định tổng thể uốn dọc",
					Symbol = "σ (Kiểm tra uốn dọc trục u-u)",
					Formula = "Miễn kiểm tra khi thanh chịu kéo đúng tâm",
					Substitution = "Thanh thép V đơn chịu lực kéo đúng tâm (N > 0), không xảy ra hiện tượng uốn dọc.",
					Demand = "—",
					Capacity = "—",
					Unit = "—",
					Ratio = 0.0,
					State = SingleAngleTrussCheckState.NotRequired,
					Clause = "TCVN 5575:2024 (Mục 7.3)"
				};
				list2.Add(item);
				SingleAngleCheckItem item2 = new SingleAngleCheckItem
				{
					Index = 4,
					Name = "Ổn định cục bộ bản cánh vươn tự do",
					Symbol = "λ\u0304_f (Kiểm tra ổn định bản cánh)",
					Formula = "Miễn kiểm tra khi thanh chịu kéo đúng tâm",
					Substitution = "Không xuất hiện ứng suất nén trong tiết diện nên không xảy ra mất ổn định cục bộ bản cánh.",
					Demand = "—",
					Capacity = "—",
					Unit = "—",
					Ratio = 0.0,
					State = SingleAngleTrussCheckState.NotRequired,
					Clause = "TCVN 5575:2024 (Điều 7.3.9)"
				};
				list2.Add(item2);
				list.Add(new SingleAngleCheckSummaryItem
				{
					Index = 1,
					Name = singleAngleCheckItem2.Name,
					ValueText = $"σ = {num23:F2} MPa",
					LimitText = $"fyd·γc = {num3:F2} MPa",
					Ratio = num24,
					State = singleAngleCheckItem2.State,
					Note = "FS = N / (A·fyd·γc)"
				});
				list.Add(new SingleAngleCheckSummaryItem
				{
					Index = 2,
					Name = singleAngleCheckItem3.Name,
					ValueText = $"λmax = {num19:F1}",
					LimitText = $"[λu] = {num21:F0}",
					Ratio = num25,
					State = singleAngleCheckItem3.State,
					Note = "TCVN 5575:2024 Bảng 34 (kéo)"
				});
				stringBuilder.AppendLine("-> TRẠNG THÁI: KÉO ĐÚNG TÂM (N > 0)");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder11 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(59, 4, stringBuilder2);
				handler.AppendLiteral("  + Kiểm tra độ bền kéo: σ = ");
				handler.AppendFormatted(num23, "F2");
				handler.AppendLiteral(" MPa <= [σ] = ");
				handler.AppendFormatted(num3, "F2");
				handler.AppendLiteral(" MPa => FS = ");
				handler.AppendFormatted(num24, "F2");
				handler.AppendLiteral(" (");
				handler.AppendFormatted((num24 > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
				handler.AppendLiteral(")");
				stringBuilder11.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder12 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(44, 3, stringBuilder2);
				handler.AppendLiteral("  + Kiểm tra độ mảnh: λmax = ");
				handler.AppendFormatted(num19, "F1");
				handler.AppendLiteral(" <= [λu] = ");
				handler.AppendFormatted(num21, "F0");
				handler.AppendLiteral(" => ");
				handler.AppendFormatted((num19 > num21) ? "KHÔNG ĐẠT" : "ĐẠT");
				stringBuilder12.AppendLine(ref handler);
			}
			else if (axialForceNKn >= 0.0)
			{
				double num26 = (singleAngleTrussCheckResult.LamLimit = 400.0);
				singleAngleTrussCheckResult.Phi = 1.0;
				singleAngleTrussCheckResult.StressMpa = 0.0;
				singleAngleTrussCheckResult.StressLimitMpa = Math.Round(num3, 2);
				singleAngleTrussCheckResult.FsRatio = 0.0;
				singleAngleTrussCheckResult.IsLocalStable = true;
				double num28 = num19 / num26;
				SingleAngleCheckItem singleAngleCheckItem4 = new SingleAngleCheckItem
				{
					Index = 1,
					Name = "Độ mảnh giới hạn (N = 0)",
					Symbol = "λmax (Kiểm tra λmax ≤ [λu])",
					Formula = "λmax = max(λx, λmin) ≤ [λu]",
					Substitution = $"max({value2:F1}, {num18:F1}) = {num19:F1} ≤ [λu] = {num26:F0}",
					Demand = $"{num19:F1}",
					Capacity = $"[λu] = {num26:F0}",
					Unit = "—",
					Ratio = num28,
					State = ((num19 > num26) ? SingleAngleTrussCheckState.Fail : SingleAngleTrussCheckState.Pass),
					Clause = "TCVN 5575:2024 (Bảng 34)"
				};
				list2.Add(singleAngleCheckItem4);
				list.Add(new SingleAngleCheckSummaryItem
				{
					Index = 1,
					Name = singleAngleCheckItem4.Name,
					ValueText = $"λmax = {num19:F1}",
					LimitText = $"[λu] = {num26:F0}",
					Ratio = num28,
					State = singleAngleCheckItem4.State,
					Note = "Cấu kiện không có lực dọc"
				});
				if (num19 > num26)
				{
					flag = false;
				}
				num20 = num28;
				text = "Độ mảnh";
				stringBuilder.AppendLine("-> TRẠNG THÁI: CẤU KIỆN KHÔNG CÓ NỘI LỰC (N = 0)");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder13 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(44, 3, stringBuilder2);
				handler.AppendLiteral("  + Kiểm tra độ mảnh: λmax = ");
				handler.AppendFormatted(num19, "F1");
				handler.AppendLiteral(" <= [λu] = ");
				handler.AppendFormatted(num26, "F0");
				handler.AppendLiteral(" => ");
				handler.AppendFormatted((num19 > num26) ? "KHÔNG ĐẠT" : "ĐẠT");
				stringBuilder13.AppendLine(ref handler);
			}
			else
			{
				double num29 = (singleAngleTrussCheckResult.LamLimit = ((!(input.LamLimitComp <= 0.0)) ? input.LamLimitComp : 150.0));
				double num31 = Math.Abs(axialForceNKn);
				double num32 = num19 * Math.Sqrt(fydMpa / num);
				double num33 = XpFM4EWALO4(num32);
				singleAngleTrussCheckResult.LamBar = Math.Round(num32, 3);
				singleAngleTrussCheckResult.Phi = Math.Round(num33, 3);
				double num34 = num31 * 1000.0 / (num6 * 100.0);
				double num35 = ((num3 <= 0.0) ? 999.0 : (num34 / num3));
				double num36 = num31 * 1000.0 / (num33 * num6 * 100.0);
				double num37 = ((num3 <= 0.0) ? 999.0 : (num36 / num3));
				singleAngleTrussCheckResult.StressMpa = Math.Round(num36, 2);
				singleAngleTrussCheckResult.StressLimitMpa = Math.Round(num3, 2);
				singleAngleTrussCheckResult.FsRatio = Math.Round(num37, 2);
				SingleAngleCheckItem singleAngleCheckItem5 = new SingleAngleCheckItem
				{
					Index = 1,
					Name = "Độ bền chịu nén đúng tâm",
					Symbol = "σ (Kiểm tra σ ≤ fyd·γc)",
					Formula = "σ = |N| / An ≤ fyd · γc",
					Substitution = $"{num31 * 1000.0:F1} / {num6 * 100.0:F1} = {num34:F2} MPa ≤ [f] = fyd·γc = {fydMpa:F2}·{num2:F2} = {num3:F2} MPa",
					Demand = $"{num34:F2}",
					Capacity = $"[f] = {num3:F2}",
					Unit = "MPa",
					Ratio = num35,
					State = ((num35 > 1.0) ? SingleAngleTrussCheckState.Fail : SingleAngleTrussCheckState.Pass),
					Clause = "TCVN 5575:2024 (7.2.1, CT 1)"
				};
				list2.Add(singleAngleCheckItem5);
				if (!(num35 <= num20))
				{
					num20 = num35;
					text = "Độ bền nén";
				}
				if (singleAngleCheckItem5.State == SingleAngleTrussCheckState.Fail)
				{
					flag = false;
				}
				SingleAngleCheckItem singleAngleCheckItem6 = new SingleAngleCheckItem
				{
					Index = 2,
					Name = $"Ổn định uốn dọc trục yếu u-u (đường cong {input.StabilityCurve})",
					Symbol = "σstab (Kiểm tra σstab ≤ fyd·γc)",
					Formula = "σstab = |N| / (φ · A) ≤ fyd · γc",
					Substitution = $"{num31 * 1000.0:F1} / ({num33:F3} · {num6 * 100.0:F1}) = {num36:F2} MPa ≤ [f] = fyd·γc = {fydMpa:F2}·{num2:F2} = {num3:F2} MPa (λ\u0304={num32:F3}, φ={num33:F3})",
					Demand = $"{num36:F2}",
					Capacity = $"[f] = {num3:F2}",
					Unit = "MPa",
					Ratio = num37,
					State = ((num37 > 1.0) ? SingleAngleTrussCheckState.Fail : SingleAngleTrussCheckState.Pass),
					Clause = "TCVN 5575:2024 (7.3.1 & Bảng D.1)"
				};
				list2.Add(singleAngleCheckItem6);
				if (!(num37 <= num20))
				{
					num20 = num37;
					text = "Ổn định uốn dọc";
				}
				if (num37 > 1.0)
				{
					flag = false;
				}
				double num38 = ((num29 <= 0.0) ? 999.0 : (num19 / num29));
				SingleAngleCheckItem singleAngleCheckItem7 = new SingleAngleCheckItem
				{
					Index = 3,
					Name = "Độ mảnh giới hạn thanh nén",
					Symbol = "λmax (Kiểm tra λmax ≤ [λu])",
					Formula = "λmax = max(λx, λmin) ≤ [λu]",
					Substitution = $"max({value2:F1}, {num18:F1}) = {num19:F1} ≤ [λu] = {num29:F0}",
					Demand = $"{num19:F1}",
					Capacity = $"[λu] = {num29:F0}",
					Unit = "—",
					Ratio = num38,
					State = ((num19 > num29) ? SingleAngleTrussCheckState.Fail : SingleAngleTrussCheckState.Pass),
					Clause = "TCVN 5575:2024 (Bảng 33/34)"
				};
				list2.Add(singleAngleCheckItem7);
				if (!(num38 <= num20))
				{
					num20 = num38;
					text = "Độ mảnh nén";
				}
				if (!(num19 <= num29))
				{
					flag = false;
				}
				double num39 = num4 - num5;
				double num40 = num39 / num5 * Math.Sqrt(fydMpa / num);
				double num41 = Math.Min(4.0, Math.Max(0.8, num32));
				double num42 = 0.36 + 0.1 * num41;
				singleAngleTrussCheckResult.LamBarF = Math.Round(num40, 3);
				singleAngleTrussCheckResult.LamBarUf = Math.Round(num42, 3);
				bool flag2 = (singleAngleTrussCheckResult.IsLocalStable = num40 <= num42);
				double num43 = ((num42 <= 0.0) ? 999.0 : (num40 / num42));
				SingleAngleCheckItem singleAngleCheckItem8 = new SingleAngleCheckItem
				{
					Index = 4,
					Name = "Ổn định cục bộ bản cánh vươn tự do",
					Symbol = "λ\u0304_f (Kiểm tra λ\u0304_f ≤ λ\u0304_uf)",
					Formula = "λ\u0304_f = (bef / t) · √(fyd / E) ≤ λ\u0304_uf = 0.36 + 0.10·λ\u0304",
					Substitution = $"bef = {num39:F1} mm, t = {num5:F1} mm → λ\u0304_f = {num40:F3} ≤ [λ\u0304_uf] = 0.36 + 0.10·{num41:F3} = {num42:F3} (0.44 ≤ λ\u0304_uf ≤ 0.76)",
					Demand = $"{num40:F3}",
					Capacity = $"[λ\u0304_uf] = {num42:F3}",
					Unit = "—",
					Ratio = num43,
					State = ((!flag2) ? SingleAngleTrussCheckState.Fail : SingleAngleTrussCheckState.Pass),
					Clause = "TCVN 5575:2024 (Điều 7.3.9 & Bảng 10 Mục 1)"
				};
				list2.Add(singleAngleCheckItem8);
				if (!(num43 <= num20))
				{
					num20 = num43;
					text = "Cục bộ bản cánh";
				}
				if (!flag2)
				{
					flag = false;
				}
				list.Add(new SingleAngleCheckSummaryItem
				{
					Index = 1,
					Name = singleAngleCheckItem6.Name,
					ValueText = $"σ = {num36:F2} MPa",
					LimitText = $"fyd·γc = {num3:F2} MPa",
					Ratio = num37,
					State = singleAngleCheckItem6.State,
					Note = $"λ_bar = {num32:F3}, φ = {num33:F3}"
				});
				list.Add(new SingleAngleCheckSummaryItem
				{
					Index = 2,
					Name = singleAngleCheckItem7.Name,
					ValueText = $"λmax = {num19:F1}",
					LimitText = $"[λu] = {num29:F0}",
					Ratio = num38,
					State = singleAngleCheckItem7.State,
					Note = "TCVN 5575:2024 Bảng 34 (thanh bụng giàn)"
				});
				list.Add(new SingleAngleCheckSummaryItem
				{
					Index = 3,
					Name = singleAngleCheckItem8.Name,
					ValueText = $"λ_bar_f = {num40:F3}",
					LimitText = $"λ_bar_uf = {num42:F3}",
					Ratio = num43,
					State = singleAngleCheckItem8.State,
					Note = "λ_bar_uf = 0.36 + 0.10·λ_bar"
				});
				stringBuilder.AppendLine("-> TRẠNG THÁI: NÉN ĐÚNG TÂM (N < 0)");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder14 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(64, 4, stringBuilder2);
				handler.AppendLiteral("  + Kiểm tra ổn định uốn dọc: σ = ");
				handler.AppendFormatted(num36, "F2");
				handler.AppendLiteral(" MPa <= [σ] = ");
				handler.AppendFormatted(num3, "F2");
				handler.AppendLiteral(" MPa => FS = ");
				handler.AppendFormatted(num37, "F2");
				handler.AppendLiteral(" (");
				handler.AppendFormatted((num37 > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
				handler.AppendLiteral(")");
				stringBuilder14.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder15 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(50, 2, stringBuilder2);
				handler.AppendLiteral("  + Độ mảnh quy ước λ_bar = ");
				handler.AppendFormatted(num32, "F3");
				handler.AppendLiteral(" => Hệ số uốn dọc φ = ");
				handler.AppendFormatted(num33, "F3");
				stringBuilder15.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder16 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(44, 3, stringBuilder2);
				handler.AppendLiteral("  + Kiểm tra độ mảnh: λmax = ");
				handler.AppendFormatted(num19, "F1");
				handler.AppendLiteral(" <= [λu] = ");
				handler.AppendFormatted(num29, "F0");
				handler.AppendLiteral(" => ");
				handler.AppendFormatted((num19 > num29) ? "KHÔNG ĐẠT" : "ĐẠT");
				stringBuilder16.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder17 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(56, 3, stringBuilder2);
				handler.AppendLiteral("  + Ổn định cục bộ cánh: λ_bar_f = ");
				handler.AppendFormatted(num40, "F3");
				handler.AppendLiteral(" <= [λ_bar_uf] = ");
				handler.AppendFormatted(num42, "F3");
				handler.AppendLiteral(" => ");
				handler.AppendFormatted(flag2 ? "ĐẠT" : "KHÔNG ĐẠT");
				stringBuilder17.AppendLine(ref handler);
			}
			SingleAngleCalcStep item3 = new SingleAngleCalcStep
			{
				Index = "1",
				Title = "Đặc trưng hình học tiết diện & Độ mảnh cấu kiện",
				Clause = "Mục 7.1 & Mục 7.4 TCVN 5575:2024",
				Formula = "A = (2b - t)·t;   Ix = Iy;   imin ≈ ix / 1.56 (trục u-u);   λx = μ·L/ix;   λmin = μ·L/imin;   λmax = max(λx, λmin)",
				Substitution = $"Kích thước: Cánh b = {num4:F0} mm, Chiều dày t = {num5:F1} mm, Trọng tâm y0 = {num11:F1} mm\nDiện tích: A = {num6:F2} cm²; Mô men quán tính: Ix = Iy = {num12:F1} cm⁴\nBán kính quán tính: ix = iy = {num13:F2} cm, imin(trục u-u) = {num14:F2} cm\nChiều dài tính toán: L0 = {num17:F2} m (μ={num16:F2})\nĐộ mảnh: λx = {value2:F1}, λmin = {num18:F1} → λmax = {num19:F1}",
				Evaluation = $"Độ mảnh lớn nhất: λmax = {num19:F1} ≤ Giới hạn [λu] = {singleAngleTrussCheckResult.LamLimit:F0}",
				State = ((num19 > singleAngleTrussCheckResult.LamLimit) ? SingleAngleTrussCheckState.Fail : SingleAngleTrussCheckState.Pass),
				Note = "Đối với thép góc đơn đều cạnh, trục chính quán tính yếu nhất là trục u-u (nghiêng 45° so với cánh) có imin ≈ ix/1.56."
			};
			list3.Add(item3);
			SingleAngleCalcStep item4 = new SingleAngleCalcStep
			{
				Index = "2",
				Title = "Chỉ tiêu vật liệu thép & Cường độ tính toán",
				Clause = "Bảng 1, Bảng 3 & Bảng 4 TCVN 5575:2024",
				Formula = "fyd = fy / γm;   [f] = fyd · γc;   E = 206,000 MPa",
				Substitution = $"Mác thép: fy = {fyMpa:F1} MPa, fu = {input.FuMpa:F1} MPa\nHệ số độ tin cậy vật liệu: γm = {value:F2} → fyd = {fydMpa:F2} MPa\nHệ số điều kiện làm việc: γc = {num2:F2} → [f] = {num3:F2} MPa\nMô đun đàn hồi: E = {num:F0} MPa",
				Evaluation = $"Cường độ tính toán: [f] = {num3:F2} MPa",
				State = SingleAngleTrussCheckState.Pass,
				Note = "Với thanh giàn thép góc đơn liên kết một cánh bằng bu lông hoặc hàn, TCVN quy định γc = 0.75 để xét lệch tâm cục bộ."
			};
			list3.Add(item4);
			string text2;
			if (axialForceNKn <= 0.0)
			{
				text2 = ((!(axialForceNKn >= 0.0)) ? "NÉN ĐÚNG TÂM" : "KHÔNG CÓ LỰC DỌC");
			}
			else
			{
				text2 = "KÉO ĐÚNG TÂM";
			}
			SingleAngleCalcStep item5 = new SingleAngleCalcStep
			{
				Index = "3",
				Title = "Nội lực tính toán & Phân loại trạng thái chịu lực",
				Clause = "TCVN 2737:2023 & TCVN 5575:2024",
				Formula = "Tổ hợp ULS: N = N_calc (kN)",
				Substitution = $"Tổ hợp tải trọng: {input.ComboName}\nLực dọc trục: N = {axialForceNKn:F2} kN ({Math.Abs(axialForceNKn):F2} kN)\nPhân loại: Trạng thái {text2}",
				Evaluation = "Cấu kiện làm việc ở trạng thái: " + text2,
				State = SingleAngleTrussCheckState.Pass,
				Note = ((axialForceNKn >= 0.0) ? "Cấu kiện chịu kéo kiểm tra bền kéo và độ mảnh giới hạn." : "Cấu kiện chịu nén cần kiểm tra đồng thời bền, ổn định uốn dọc trục u-u và ổn định cục bộ bản cánh.")
			};
			list3.Add(item5);
			if (axialForceNKn <= 0.0)
			{
				if (!(axialForceNKn >= 0.0))
				{
					SingleAngleCalcStep item6 = new SingleAngleCalcStep
					{
						Index = "4",
						Title = "Kiểm tra ổn định tổng thể uốn dọc (đường cong c)",
						Clause = "Điều 7.3.1 & Bảng D.1 TCVN 5575:2024",
						Formula = "σstab = |N| / (φ · A) ≤ fyd · γc;   λ\u0304 = λmax · √(fyd / E)",
						Substitution = $"Độ mảnh quy ước: λ\u0304 = {num19:F1} · √({fydMpa:F2} / {num:F0}) = {singleAngleTrussCheckResult.LamBar:F3}\nHệ số uốn dọc tra Bảng D.1 (đường cong c): φ = {singleAngleTrussCheckResult.Phi:F3}\nỨng suất uốn dọc: σstab = {Math.Abs(axialForceNKn) * 1000.0:F1} / ({singleAngleTrussCheckResult.Phi:F3} · {num6 * 100.0:F1}) = {singleAngleTrussCheckResult.StressMpa:F2} MPa\nCường độ chịu nén tính toán: [f] = fyd · γc = {fydMpa:F2} · {num2:F2} = {singleAngleTrussCheckResult.StressLimitMpa:F2} MPa\nHệ số an toàn: FS = {singleAngleTrussCheckResult.FsRatio:F2} (tận dụng {singleAngleTrussCheckResult.FsRatio * 100.0:F1}%)",
						Evaluation = $"Khả năng ổn định uốn dọc: σstab = {singleAngleTrussCheckResult.StressMpa:F2} MPa ≤ [f] = {singleAngleTrussCheckResult.StressLimitMpa:F2} MPa → {((singleAngleTrussCheckResult.FsRatio > 1.0) ? "KHÔNG ĐẠT - NGUY CƠ MẤT ỔN ĐỊNH DỌC" : "ĐẠT AN TOÀN")}",
						State = ((singleAngleTrussCheckResult.FsRatio > 1.0) ? SingleAngleTrussCheckState.Fail : SingleAngleTrussCheckState.Pass),
						Note = "Thép V đơn chịu nén uốn dọc quanh trục chính yếu nhất u-u, hệ số uốn dọc φ được nội suy chính xác từ Bảng D.1 đường cong c."
					};
					list3.Add(item6);
					SingleAngleCalcStep item7 = new SingleAngleCalcStep
					{
						Index = "5",
						Title = "Kiểm tra độ mảnh giới hạn thanh nén",
						Clause = "Bảng 33 & Bảng 34 TCVN 5575:2024",
						Formula = "λmax = max(λx, λmin) ≤ [λu]",
						Substitution = $"Độ mảnh phương x: λx = {value2:F1}\nĐộ mảnh phương u-u: λmin = {num18:F1}\nĐộ mảnh lớn nhất: λmax = {num19:F1} ≤ Giới hạn [λu] = {singleAngleTrussCheckResult.LamLimit:F0}",
						Evaluation = $"Kiểm tra độ mảnh: λmax = {num19:F1} ≤ [λu] = {singleAngleTrussCheckResult.LamLimit:F0} (Ratio = {num19 / singleAngleTrussCheckResult.LamLimit:F2}) → {((num19 > singleAngleTrussCheckResult.LamLimit) ? "KHÔNG ĐẠT" : "ĐẠT AN TOÀN")}",
						State = ((num19 > singleAngleTrussCheckResult.LamLimit) ? SingleAngleTrussCheckState.Fail : SingleAngleTrussCheckState.Pass),
						Note = "Độ mảnh giới hạn thanh bụng giàn nén [λu] = 150 (theo Bảng 34)."
					};
					list3.Add(item7);
					double value3 = num4 - num5;
					double value4 = Math.Min(4.0, Math.Max(0.8, singleAngleTrussCheckResult.LamBar));
					SingleAngleCalcStep item8 = new SingleAngleCalcStep
					{
						Index = "6",
						Title = "Kiểm tra ổn định cục bộ bản cánh vươn tự do",
						Clause = "Điều 7.3.9 & Bảng 10 Mục 1 TCVN 5575:2024",
						Formula = "λ\u0304_f = (bef / t) · √(fyd / E) ≤ λ\u0304_uf = 0.36 + 0.10·λ\u0304  (với 0.8 ≤ λ\u0304 ≤ 4.0)",
						Substitution = $"Chiều rộng vươn tự do: bef = b - t = {num4:F0} - {num5:F1} = {value3:F1} mm, Chiều dày t = {num5:F1} mm\nĐộ mảnh cục bộ cánh: λ\u0304_f = ({value3:F1} / {num5:F1}) · √({fydMpa:F2} / {num:F0}) = {singleAngleTrussCheckResult.LamBarF:F3}\nĐộ mảnh cục bộ giới hạn: [λ\u0304_uf] = 0.36 + 0.10·{value4:F3} = {singleAngleTrussCheckResult.LamBarUf:F3} (khống chế 0.44 ≤ [λ\u0304_uf] ≤ 0.76)\nTỷ số kiểm tra: Ratio = {singleAngleTrussCheckResult.LamBarF / singleAngleTrussCheckResult.LamBarUf:F2} ({singleAngleTrussCheckResult.LamBarF / singleAngleTrussCheckResult.LamBarUf * 100.0:F1}%)",
						Evaluation = $"Trạng thái ổn định cục bộ: λ\u0304_f = {singleAngleTrussCheckResult.LamBarF:F3} ≤ [λ\u0304_uf] = {singleAngleTrussCheckResult.LamBarUf:F3} → {(singleAngleTrussCheckResult.IsLocalStable ? "ĐẠT - BẢN CÁNH KHÔNG BỊ VÊNH CỤC BỘ" : "KHÔNG ĐẠT - NGUY CƠ PHỒNG DÍNH BẢN CÁNH")}",
						State = ((!singleAngleTrussCheckResult.IsLocalStable) ? SingleAngleTrussCheckState.Fail : SingleAngleTrussCheckState.Pass),
						Note = "Khi độ mảnh quy ước của cánh λ\u0304_f ≤ λ\u0304_uf, bản cánh đủ độ cứng chống mất ổn định cục bộ dưới tác dụng của ứng suất nén."
					};
					list3.Add(item8);
				}
			}
			else
			{
				SingleAngleCalcStep item9 = new SingleAngleCalcStep
				{
					Index = "4",
					Title = "Kiểm tra khả năng chịu kéo đúng tâm",
					Clause = "Điều 7.2.1 (Công thức 1) TCVN 5575:2024",
					Formula = "σ = N / An ≤ fyd · γc",
					Substitution = $"Ứng suất kéo: σ = {axialForceNKn * 1000.0:F1} / ({num6 * 100.0:F1}) = {singleAngleTrussCheckResult.StressMpa:F2} MPa\nCường độ chịu kéo tính toán: [f] = fyd · γc = {fydMpa:F2} · {num2:F2} = {singleAngleTrussCheckResult.StressLimitMpa:F2} MPa\nHệ số an toàn: FS = {singleAngleTrussCheckResult.FsRatio:F2} (tận dụng {singleAngleTrussCheckResult.FsRatio * 100.0:F1}%)",
					Evaluation = $"Khả năng chịu kéo: σ = {singleAngleTrussCheckResult.StressMpa:F2} MPa ≤ [f] = {singleAngleTrussCheckResult.StressLimitMpa:F2} MPa → {((singleAngleTrussCheckResult.FsRatio > 1.0) ? "KHÔNG ĐẠT - VƯỢT QUÁ KHẢ NĂNG CHỊU LỰC" : "ĐẠT AN TOÀN")}",
					State = ((singleAngleTrussCheckResult.FsRatio > 1.0) ? SingleAngleTrussCheckState.Fail : SingleAngleTrussCheckState.Pass),
					Note = "Cấu kiện kéo đúng tâm làm việc theo diện tích thực An (giả thiết liên kết hàn không giảm yếu tiết diện)."
				};
				list3.Add(item9);
				SingleAngleCalcStep item10 = new SingleAngleCalcStep
				{
					Index = "5",
					Title = "Kiểm tra độ mảnh giới hạn thanh kéo",
					Clause = "Bảng 34 TCVN 5575:2024",
					Formula = "λmax = max(λx, λmin) ≤ [λu]",
					Substitution = $"Độ mảnh phương x: λx = {value2:F1}\nĐộ mảnh phương u-u: λmin = {num18:F1}\nĐộ mảnh lớn nhất: λmax = {num19:F1} ≤ Giới hạn [λu] = {singleAngleTrussCheckResult.LamLimit:F0}",
					Evaluation = $"Kiểm tra độ mảnh: λmax = {num19:F1} ≤ [λu] = {singleAngleTrussCheckResult.LamLimit:F0} (Ratio = {num19 / singleAngleTrussCheckResult.LamLimit:F2}) → {((num19 > singleAngleTrussCheckResult.LamLimit) ? "KHÔNG ĐẠT" : "ĐẠT AN TOÀN")}",
					State = ((num19 > singleAngleTrussCheckResult.LamLimit) ? SingleAngleTrussCheckState.Fail : SingleAngleTrussCheckState.Pass),
					Note = "Độ mảnh thanh kéo giàn khống chế nhằm tránh hiện tượng chùng, võng và rung động động học."
				};
				list3.Add(item10);
			}
			SingleAngleCalcStep item11 = new SingleAngleCalcStep
			{
				Index = (list3.Count + 1).ToString(),
				Title = "Đánh giá tổng thể & Kết luận khả năng chịu lực",
				Clause = "TCVN 5575:2024",
				Formula = "Max Ratio = max(FS_bền, FS_ổn_định, FS_độ_mảnh, FS_cục_bộ) ≤ 1.00",
				Substitution = $"Hệ số nguy hiểm nhất: {text} với Ratio = {num20:F2} ({num20 * 100.0:F1}%)\nTổng số tiêu chí kiểm toán: {list2.Count} điều kiện\nKết luận chung: {((!flag) ? "KẾT CẤU KHÔNG ĐẠT - CẦN TĂNG TIẾT DIỆN HOẶC GIẢM CHIỀU DÀI TÍNH TOÁN" : "KẾT CẤU ĐẠT YÊU CẦU CHỊU LỰC AN TOÀN")}",
				Evaluation = (flag ? "ĐẠT TIÊU CHUẨN TCVN 5575:2024" : "KHÔNG ĐẠT YÊU CẦU"),
				State = ((!flag) ? SingleAngleTrussCheckState.Fail : SingleAngleTrussCheckState.Pass),
				Note = "Kết quả đã xét toàn bộ các hệ số tin cậy γm và hệ số điều kiện làm việc γc."
			};
			list3.Add(item11);
			stringBuilder10.AppendLine("================================================================================");
			stringBuilder10.AppendLine(" THUYẾT MINH TÍNH TOÁN KÉO / NÉN ĐÚNG TÂM THÉP V ĐƠN — TCVN 5575:2024");
			stringBuilder2 = stringBuilder10;
			StringBuilder stringBuilder18 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(30, 3, stringBuilder2);
			handler.AppendLiteral(" Cấu kiện: ");
			handler.AppendFormatted(input.SectionName);
			handler.AppendLiteral(" | Thanh: ");
			handler.AppendFormatted(input.MemberLabel);
			handler.AppendLiteral(" | L = ");
			handler.AppendFormatted(num15, "F2");
			handler.AppendLiteral(" m");
			stringBuilder18.AppendLine(ref handler);
			stringBuilder10.AppendLine("================================================================================");
			stringBuilder10.AppendLine();
			foreach (SingleAngleCalcStep item12 in list3)
			{
				stringBuilder2 = stringBuilder10;
				StringBuilder stringBuilder19 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(6, 3, stringBuilder2);
				handler.AppendLiteral("[");
				handler.AppendFormatted(item12.Index);
				handler.AppendLiteral("] ");
				handler.AppendFormatted(item12.Title);
				handler.AppendLiteral(" (");
				handler.AppendFormatted(item12.Clause);
				handler.AppendLiteral(")");
				stringBuilder19.AppendLine(ref handler);
				stringBuilder2 = stringBuilder10;
				StringBuilder stringBuilder20 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
				handler.AppendLiteral("  - Công thức : ");
				handler.AppendFormatted(item12.Formula);
				stringBuilder20.AppendLine(ref handler);
				stringBuilder2 = stringBuilder10;
				StringBuilder stringBuilder21 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
				handler.AppendLiteral("  - Tính toán : ");
				handler.AppendFormatted(item12.Substitution.Replace("\n", "\n                "));
				stringBuilder21.AppendLine(ref handler);
				stringBuilder2 = stringBuilder10;
				StringBuilder stringBuilder22 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(20, 2, stringBuilder2);
				handler.AppendLiteral("  - Đánh giá  : ");
				handler.AppendFormatted(item12.Evaluation);
				handler.AppendLiteral("  [");
				handler.AppendFormatted(item12.StateBadgeText);
				handler.AppendLiteral("]");
				stringBuilder22.AppendLine(ref handler);
				if (!string.IsNullOrWhiteSpace(item12.Note))
				{
					stringBuilder2 = stringBuilder10;
					StringBuilder stringBuilder23 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
					handler.AppendLiteral("  - Ghi chú   : ");
					handler.AppendFormatted(item12.Note);
					stringBuilder23.AppendLine(ref handler);
				}
				stringBuilder10.AppendLine();
			}
			stringBuilder2 = stringBuilder10;
			StringBuilder stringBuilder24 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(26, 2, stringBuilder2);
			handler.AppendLiteral("KẾT LUẬN: ");
			handler.AppendFormatted((!flag) ? "KHÔNG ĐẠT" : "ĐẠT");
			handler.AppendLiteral(" (Max Ratio = ");
			handler.AppendFormatted(num20 * 100.0, "F1");
			handler.AppendLiteral("%)");
			stringBuilder24.AppendLine(ref handler);
			singleAngleTrussCheckResult.OverallState = ((!flag) ? SingleAngleTrussCheckState.Fail : SingleAngleTrussCheckState.Pass);
			singleAngleTrussCheckResult.MaxRatio = Math.Round(num20, 2);
			singleAngleTrussCheckResult.MaxRatioCheckName = text;
			singleAngleTrussCheckResult.CheckItems = list;
			singleAngleTrussCheckResult.Checks = list2;
			singleAngleTrussCheckResult.ExplanationSteps = list3;
			singleAngleTrussCheckResult.FullExplanationText = stringBuilder10.ToString();
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder25 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(38, 3, stringBuilder2);
			handler.AppendLiteral("=> KẾT LUẬN CHUNG: ");
			handler.AppendFormatted(singleAngleTrussCheckResult.OverallText);
			handler.AppendLiteral(" (Max FS = ");
			handler.AppendFormatted(singleAngleTrussCheckResult.MaxRatio, "F2");
			handler.AppendLiteral(" tại [");
			handler.AppendFormatted(singleAngleTrussCheckResult.MaxRatioCheckName);
			handler.AppendLiteral("])");
			stringBuilder25.AppendLine(ref handler);
			singleAngleTrussCheckResult.DetailReport = stringBuilder.ToString();
			return singleAngleTrussCheckResult;
		}
		singleAngleTrussCheckResult.OverallState = SingleAngleTrussCheckState.Fail;
		singleAngleTrussCheckResult.MaxRatio = 999.0;
		singleAngleTrussCheckResult.MaxRatioCheckName = "Dữ liệu không hợp lệ (NaN hoặc kích thước <= 0)";
		singleAngleTrussCheckResult.DetailReport = "Lỗi: Dữ liệu đầu vào chứa giá trị không hợp lệ (NaN hoặc kích thước <= 0)";
		return singleAngleTrussCheckResult;
	}

	static SingleAngleTrussCalculator()
	{
		Nodes = new double[43]
		{
			0.4, 0.6, 0.8, 1.0, 1.2, 1.4, 1.6, 1.8, 2.0, 2.2,
			2.4, 2.6, 2.8, 3.0, 3.2, 3.4, 3.6, 3.8, 4.0, 4.2,
			4.4, 4.6, 4.8, 5.0, 5.2, 5.4, 5.6, 5.8, 6.0, 6.2,
			6.4, 6.6, 6.8, 7.0, 7.2, 7.4, 7.6, 7.8, 8.0, 8.5,
			9.0, 9.5, 10.0
		};
		TuQM44usGGt = new double[43]
		{
			0.984, 0.956, 0.929, 0.901, 0.872, 0.842, 0.811, 0.778, 0.744, 0.709,
			0.672, 0.635, 0.598, 0.562, 0.527, 0.493, 0.46, 0.43, 0.402, 0.375,
			0.351, 0.329, 0.308, 0.289, 0.271, 0.255, 0.241, 0.227, 0.214, 0.203,
			0.192, 0.182, 0.173, 0.164, 0.156, 0.149, 0.142, 0.135, 0.129, 0.116,
			0.105, 0.095, 0.086
		};
	}

	internal static bool CVPacVQExjSXGqlaRhJE()
	{
		return SbqEVEQE9tAmZkQfPkks == null;
	}
}
