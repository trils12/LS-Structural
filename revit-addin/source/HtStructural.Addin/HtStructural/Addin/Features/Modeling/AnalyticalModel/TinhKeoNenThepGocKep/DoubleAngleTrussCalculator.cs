using System;
using System.Collections.Generic;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepGocKep;

public static class DoubleAngleTrussCalculator
{
	private static readonly double[] Nodes;

	private static readonly double[] s6cMFNQ8iSk;

	internal static object VWTmmIQ4CRKpn1m3w5K9;

	public static double VRwMFj8N3YB(double double_1)
	{
		if (double.IsNaN(double_1) || double.IsInfinity(double_1))
		{
			return 0.001;
		}
		if (double_1 > Nodes[0])
		{
			if (double_1 < Nodes[Nodes.Length - 1])
			{
				int num = 0;
				while (true)
				{
					if (num < Nodes.Length - 1)
					{
						if (!(double_1 < Nodes[num]) && double_1 <= Nodes[num + 1])
						{
							break;
						}
						num++;
						continue;
					}
					return 1.0;
				}
				double num2 = Nodes[num];
				double num3 = Nodes[num + 1];
				double num4 = s6cMFNQ8iSk[num];
				double num5 = s6cMFNQ8iSk[num + 1];
				return num4 + (double_1 - num2) * (num5 - num4) / (num3 - num2);
			}
			double num6 = Nodes[Nodes.Length - 1];
			return s6cMFNQ8iSk[s6cMFNQ8iSk.Length - 1] * Math.Pow(num6 / double_1, 2.0);
		}
		return 1.0;
	}

	public static DoubleAngleTrussCheckResult Calculate(DoubleAngleTrussInput input)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		DoubleAngleTrussCheckResult doubleAngleTrussCheckResult = new DoubleAngleTrussCheckResult();
		List<DoubleAngleCheckSummaryItem> list = new List<DoubleAngleCheckSummaryItem>();
		if (!double.IsNaN(input.AxialForceNKn) && !double.IsInfinity(input.AxialForceNKn) && !(input.LegBMm <= 0.0) && !(input.LegHMm <= 0.0) && input.ThicknessTMm > 0.0)
		{
			double fyMpa = input.FyMpa;
			double value = ((!(input.GammaM <= 0.0)) ? input.GammaM : 1.05);
			double fydMpa = input.FydMpa;
			double num = ((input.ElasticModulusMpa <= 0.0) ? 206000.0 : input.ElasticModulusMpa);
			double num2 = ((input.GammaC <= 0.0) ? 0.9 : input.GammaC);
			double num3 = fydMpa * num2;
			double num4 = ((input.LegBMm <= 0.0) ? 120.0 : input.LegBMm);
			double num5 = ((input.LegHMm <= 0.0) ? 80.0 : input.LegHMm);
			double num6 = ((!(input.ThicknessTMm <= 0.0)) ? input.ThicknessTMm : 8.0);
			double num7 = ((input.GussetDeltaMm < 0.0) ? 10.0 : input.GussetDeltaMm);
			double num8 = (num4 + num5 - num6) * num6;
			double num9 = num5 * num6;
			double num10 = (num4 - num6) * num6;
			double num11 = num6 / 2.0;
			double num12 = (num4 + num6) / 2.0;
			double num13 = num5 / 2.0;
			double num14 = num6 / 2.0;
			double num15 = (num9 * num11 + num10 * num12) / num8;
			double num16 = (num9 * num13 + num10 * num14) / num8;
			double num17 = num6 * Math.Pow(num5, 3.0) / 12.0 + num9 * Math.Pow(num13 - num16, 2.0) + ((num4 - num6) * Math.Pow(num6, 3.0) / 12.0 + num10 * Math.Pow(num14 - num16, 2.0));
			double num18 = 2.0 * num17 / 10000.0;
			double num19 = num5 * Math.Pow(num6, 3.0) / 12.0 + num9 * Math.Pow(num11 - num15, 2.0) + (num6 * Math.Pow(num4 - num6, 3.0) / 12.0 + num10 * Math.Pow(num12 - num15, 2.0));
			double x = num7 / 2.0 + num15;
			double num20 = 2.0 * (num19 + num8 * Math.Pow(x, 2.0)) / 10000.0;
			double num21 = 2.0 * num8 / 100.0;
			double num22 = Math.Sqrt(Math.Max(0.0001, num18 / num21));
			double num23 = Math.Sqrt(Math.Max(0.0001, num20 / num21));
			doubleAngleTrussCheckResult.Props.LegBMm = num4;
			doubleAngleTrussCheckResult.Props.LegHMm = num5;
			doubleAngleTrussCheckResult.Props.ThicknessTMm = num6;
			doubleAngleTrussCheckResult.Props.GussetDeltaMm = num7;
			doubleAngleTrussCheckResult.Props.GrossAreaCm2 = Math.Round(num21, 2);
			doubleAngleTrussCheckResult.Props.IxCm4 = Math.Round(num18, 2);
			doubleAngleTrussCheckResult.Props.IyCm4 = Math.Round(num20, 2);
			doubleAngleTrussCheckResult.Props.RadiusIxCm = Math.Round(num22, 2);
			doubleAngleTrussCheckResult.Props.RadiusIyCm = Math.Round(num23, 2);
			doubleAngleTrussCheckResult.Props.XBarMm = Math.Round(num15, 1);
			doubleAngleTrussCheckResult.Props.YBarMm = Math.Round(num16, 1);
			double num24 = ((input.LengthM <= 0.0) ? 2.0 : input.LengthM);
			double num25 = ((input.MuX <= 0.0) ? 1.0 : input.MuX);
			double num26 = ((input.MuY <= 0.0) ? 1.0 : input.MuY);
			double num27 = num25 * num24;
			double num28 = num26 * num24;
			doubleAngleTrussCheckResult.LengthXM = Math.Round(num27, 2);
			doubleAngleTrussCheckResult.LengthYM = Math.Round(num28, 2);
			double num29 = num27 * 100.0 / num22;
			double num30 = num28 * 100.0 / num23;
			double num31 = Math.Max(num29, num30);
			doubleAngleTrussCheckResult.LamX = Math.Round(num29, 1);
			doubleAngleTrussCheckResult.LamY = Math.Round(num30, 1);
			doubleAngleTrussCheckResult.LamMax = Math.Round(num31, 1);
			double axialForceNKn = input.AxialForceNKn;
			double num32 = 0.0;
			string text = string.Empty;
			bool flag = true;
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(55, 1, stringBuilder2);
			handler.AppendLiteral("=== KẾT QUẢ KIỂM TOÁN CẤU KIỆN THÉP GÓC KÉP CHỮ T: ");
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
			handler.AppendFormatted(num24, "F2");
			handler.AppendLiteral(" m");
			stringBuilder4.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(72, 4, stringBuilder2);
			handler.AppendLiteral("Kích thước: Cánh nhô B = ");
			handler.AppendFormatted(num4, "F0");
			handler.AppendLiteral(" mm, Cánh ghép H = ");
			handler.AppendFormatted(num5, "F0");
			handler.AppendLiteral(" mm, t = ");
			handler.AppendFormatted(num6, "F1");
			handler.AppendLiteral(" mm, Bản mã Δ = ");
			handler.AppendFormatted(num7, "F0");
			handler.AppendLiteral(" mm");
			stringBuilder5.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(48, 3, stringBuilder2);
			handler.AppendLiteral("Đặc trưng hình học: A = ");
			handler.AppendFormatted(num21, "F2");
			handler.AppendLiteral(" cm², ix = ");
			handler.AppendFormatted(num22, "F2");
			handler.AppendLiteral(" cm, iy = ");
			handler.AppendFormatted(num23, "F2");
			handler.AppendLiteral(" cm");
			stringBuilder6.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(49, 4, stringBuilder2);
			handler.AppendLiteral("Chiều dài tính toán: Lx = ");
			handler.AppendFormatted(num27, "F2");
			handler.AppendLiteral(" m (μx=");
			handler.AppendFormatted(num25, "F2");
			handler.AppendLiteral("), Ly = ");
			handler.AppendFormatted(num28, "F2");
			handler.AppendLiteral(" m (μy=");
			handler.AppendFormatted(num26, "F2");
			handler.AppendLiteral(")");
			stringBuilder7.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(32, 3, stringBuilder2);
			handler.AppendLiteral("Độ mảnh: λx = ");
			handler.AppendFormatted(num29, "F1");
			handler.AppendLiteral(", λy = ");
			handler.AppendFormatted(num30, "F1");
			handler.AppendLiteral(" => λmax = ");
			handler.AppendFormatted(num31, "F1");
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
			List<DoubleAngleCheckItem> list2 = new List<DoubleAngleCheckItem>();
			List<DoubleAngleCalcStep> list3 = new List<DoubleAngleCalcStep>();
			StringBuilder stringBuilder10 = new StringBuilder();
			if (axialForceNKn <= 0.0)
			{
				if (axialForceNKn >= 0.0)
				{
					double num33 = (doubleAngleTrussCheckResult.LamLimit = 400.0);
					doubleAngleTrussCheckResult.Phi = 1.0;
					doubleAngleTrussCheckResult.StressMpa = 0.0;
					doubleAngleTrussCheckResult.StressLimitMpa = Math.Round(num3, 2);
					doubleAngleTrussCheckResult.FsRatio = 0.0;
					doubleAngleTrussCheckResult.IsLocalStable = true;
					double num35 = num31 / num33;
					DoubleAngleCheckItem doubleAngleCheckItem2 = new DoubleAngleCheckItem
					{
						Index = 1,
						Name = "Độ mảnh giới hạn (N = 0)",
						Symbol = "λmax (Kiểm tra λmax ≤ [λu])",
						Formula = "λmax = max(λx, λy) ≤ [λu]",
						Substitution = $"max({num29:F1}, {num30:F1}) = {num31:F1} ≤ [λu] = {num33:F0}",
						Demand = $"{num31:F1}",
						Capacity = $"[λu] = {num33:F0}",
						Unit = "—",
						Ratio = num35,
						State = ((num31 > num33) ? DoubleAngleTrussCheckState.Fail : DoubleAngleTrussCheckState.Pass),
						Clause = "TCVN 5575:2024 (Bảng 34)"
					};
					list2.Add(doubleAngleCheckItem2);
					list.Add(new DoubleAngleCheckSummaryItem
					{
						Index = 1,
						Name = doubleAngleCheckItem2.Name,
						ValueText = $"λmax = {num31:F1}",
						LimitText = $"[λu] = {num33:F0}",
						Ratio = num35,
						State = doubleAngleCheckItem2.State,
						Note = "Cấu kiện không có lực dọc"
					});
					if (!(num31 <= num33))
					{
						flag = false;
					}
					num32 = num35;
					text = "Độ mảnh";
					stringBuilder.AppendLine("-> TRẠNG THÁI: CẤU KIỆN KHÔNG CÓ NỘI LỰC (N = 0)");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder11 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(44, 3, stringBuilder2);
					handler.AppendLiteral("  + Kiểm tra độ mảnh: λmax = ");
					handler.AppendFormatted(num31, "F1");
					handler.AppendLiteral(" <= [λu] = ");
					handler.AppendFormatted(num33, "F0");
					handler.AppendLiteral(" => ");
					handler.AppendFormatted((num31 > num33) ? "KHÔNG ĐẠT" : "ĐẠT");
					stringBuilder11.AppendLine(ref handler);
				}
				else
				{
					double num36 = (doubleAngleTrussCheckResult.LamLimit = ((!(input.LamLimitComp <= 0.0)) ? input.LamLimitComp : 200.0));
					double num38 = Math.Abs(axialForceNKn);
					double num39 = num31 * Math.Sqrt(fydMpa / num);
					double num40 = VRwMFj8N3YB(num39);
					doubleAngleTrussCheckResult.LamBar = Math.Round(num39, 3);
					doubleAngleTrussCheckResult.Phi = Math.Round(num40, 3);
					double num41 = num38 * 1000.0 / (num21 * 100.0);
					double num42 = ((!(num3 <= 0.0)) ? (num41 / num3) : 999.0);
					double num43 = num38 * 1000.0 / (num40 * num21 * 100.0);
					double num44 = ((num3 <= 0.0) ? 999.0 : (num43 / num3));
					doubleAngleTrussCheckResult.StressMpa = Math.Round(num43, 2);
					doubleAngleTrussCheckResult.StressLimitMpa = Math.Round(num3, 2);
					doubleAngleTrussCheckResult.FsRatio = Math.Round(num44, 2);
					DoubleAngleCheckItem doubleAngleCheckItem3 = new DoubleAngleCheckItem
					{
						Index = 1,
						Name = "Độ bền chịu nén đúng tâm",
						Symbol = "σ (Kiểm tra σ ≤ fyd·γc)",
						Formula = "σ = |N| / An ≤ fyd · γc",
						Substitution = $"{num38 * 1000.0:F1} / {num21 * 100.0:F1} = {num41:F2} MPa ≤ [f] = fyd·γc = {fydMpa:F2}·{num2:F2} = {num3:F2} MPa",
						Demand = $"{num41:F2}",
						Capacity = $"[f] = {num3:F2}",
						Unit = "MPa",
						Ratio = num42,
						State = ((num42 > 1.0) ? DoubleAngleTrussCheckState.Fail : DoubleAngleTrussCheckState.Pass),
						Clause = "TCVN 5575:2024 (7.2.1, CT 1)"
					};
					list2.Add(doubleAngleCheckItem3);
					if (!(num42 <= num32))
					{
						num32 = num42;
						text = "Độ bền nén";
					}
					if (doubleAngleCheckItem3.State == DoubleAngleTrussCheckState.Fail)
					{
						flag = false;
					}
					DoubleAngleCheckItem doubleAngleCheckItem4 = new DoubleAngleCheckItem
					{
						Index = 2,
						Name = $"Ổn định uốn dọc (đường cong {input.StabilityCurve})",
						Symbol = "σstab (Kiểm tra σstab ≤ fyd·γc)",
						Formula = "σstab = |N| / (φ · A) ≤ fyd · γc",
						Substitution = $"{num38 * 1000.0:F1} / ({num40:F3} · {num21 * 100.0:F1}) = {num43:F2} MPa ≤ [f] = fyd·γc = {fydMpa:F2}·{num2:F2} = {num3:F2} MPa (λ\u0304={num39:F3}, φ={num40:F3})",
						Demand = $"{num43:F2}",
						Capacity = $"[f] = {num3:F2}",
						Unit = "MPa",
						Ratio = num44,
						State = ((num44 > 1.0) ? DoubleAngleTrussCheckState.Fail : DoubleAngleTrussCheckState.Pass),
						Clause = "TCVN 5575:2024 (7.3.1 & Bảng D.1)"
					};
					list2.Add(doubleAngleCheckItem4);
					if (!(num44 <= num32))
					{
						num32 = num44;
						text = "Ổn định uốn dọc";
					}
					if (!(num44 <= 1.0))
					{
						flag = false;
					}
					double num45 = ((num36 <= 0.0) ? 999.0 : (num31 / num36));
					DoubleAngleCheckItem doubleAngleCheckItem5 = new DoubleAngleCheckItem
					{
						Index = 3,
						Name = "Độ mảnh giới hạn thanh nén",
						Symbol = "λmax (Kiểm tra λmax ≤ [λu])",
						Formula = "λmax = max(λx, λy) ≤ [λu]",
						Substitution = $"max({num29:F1}, {num30:F1}) = {num31:F1} ≤ [λu] = {num36:F0}",
						Demand = $"{num31:F1}",
						Capacity = $"[λu] = {num36:F0}",
						Unit = "—",
						Ratio = num45,
						State = ((num31 > num36) ? DoubleAngleTrussCheckState.Fail : DoubleAngleTrussCheckState.Pass),
						Clause = "TCVN 5575:2024 (Bảng 34)"
					};
					list2.Add(doubleAngleCheckItem5);
					if (!(num45 <= num32))
					{
						num32 = num45;
						text = "Độ mảnh nén";
					}
					if (!(num31 <= num36))
					{
						flag = false;
					}
					double num46 = num4 - num6;
					double num47 = num46 / num6 * Math.Sqrt(fydMpa / num);
					double num48 = Math.Min(4.0, Math.Max(0.8, num39));
					double num49 = 0.36 + 0.1 * num48;
					doubleAngleTrussCheckResult.LamBarF = Math.Round(num47, 3);
					doubleAngleTrussCheckResult.LamBarUf = Math.Round(num49, 3);
					bool flag2 = (doubleAngleTrussCheckResult.IsLocalStable = num47 <= num49);
					double num50 = ((num49 <= 0.0) ? 999.0 : (num47 / num49));
					DoubleAngleCheckItem doubleAngleCheckItem6 = new DoubleAngleCheckItem
					{
						Index = 4,
						Name = "Ổn định cục bộ bản cánh nhô tự do",
						Symbol = "λ\u0304_f (Kiểm tra λ\u0304_f ≤ λ\u0304_uf)",
						Formula = "λ\u0304_f = (bef / t) · √(fyd / E) ≤ λ\u0304_uf = 0.36 + 0.10·λ\u0304",
						Substitution = $"bef = B - t = {num4:F0} - {num6:F1} = {num46:F1} mm, t = {num6:F1} mm → λ\u0304_f = {num47:F3} ≤ [λ\u0304_uf] = 0.36 + 0.10·{num48:F3} = {num49:F3} (0.44 ≤ λ\u0304_uf ≤ 0.76)",
						Demand = $"{num47:F3}",
						Capacity = $"[λ\u0304_uf] = {num49:F3}",
						Unit = "—",
						Ratio = num50,
						State = ((!flag2) ? DoubleAngleTrussCheckState.Fail : DoubleAngleTrussCheckState.Pass),
						Clause = "TCVN 5575:2024 (Điều 7.3.9 & Bảng 10 Mục 1)"
					};
					list2.Add(doubleAngleCheckItem6);
					if (!(num50 <= num32))
					{
						num32 = num50;
						text = "Cục bộ cánh nhô";
					}
					if (!flag2)
					{
						flag = false;
					}
					list.Add(new DoubleAngleCheckSummaryItem
					{
						Index = 1,
						Name = doubleAngleCheckItem4.Name,
						ValueText = $"σ = {num43:F2} MPa",
						LimitText = $"fyd·γc = {num3:F2} MPa",
						Ratio = num44,
						State = doubleAngleCheckItem4.State,
						Note = $"λ_bar = {num39:F3}, φ = {num40:F3}"
					});
					list.Add(new DoubleAngleCheckSummaryItem
					{
						Index = 2,
						Name = doubleAngleCheckItem5.Name,
						ValueText = $"λmax = {num31:F1}",
						LimitText = $"[λu] = {num36:F0}",
						Ratio = num45,
						State = doubleAngleCheckItem5.State,
						Note = "TCVN 5575:2024 Bảng 34 (nén)"
					});
					list.Add(new DoubleAngleCheckSummaryItem
					{
						Index = 3,
						Name = doubleAngleCheckItem6.Name,
						ValueText = $"λ_bar_f = {num47:F3}",
						LimitText = $"λ_bar_uf = {num49:F3}",
						Ratio = num50,
						State = doubleAngleCheckItem6.State,
						Note = "λ_bar_uf = 0.36 + 0.10·λ_bar"
					});
					stringBuilder.AppendLine("-> TRẠNG THÁI: NÉN ĐÚNG TÂM (N < 0)");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder12 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(64, 4, stringBuilder2);
					handler.AppendLiteral("  + Kiểm tra ổn định uốn dọc: σ = ");
					handler.AppendFormatted(num43, "F2");
					handler.AppendLiteral(" MPa <= [σ] = ");
					handler.AppendFormatted(num3, "F2");
					handler.AppendLiteral(" MPa => FS = ");
					handler.AppendFormatted(num44, "F2");
					handler.AppendLiteral(" (");
					handler.AppendFormatted((num44 > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
					handler.AppendLiteral(")");
					stringBuilder12.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder13 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(58, 2, stringBuilder2);
					handler.AppendLiteral("  + Độ mảnh quy ước λ_bar = ");
					handler.AppendFormatted(num39, "F3");
					handler.AppendLiteral(" => Hệ số uốn dọc thực tế φ = ");
					handler.AppendFormatted(num40, "F3");
					stringBuilder13.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder14 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(44, 3, stringBuilder2);
					handler.AppendLiteral("  + Kiểm tra độ mảnh: λmax = ");
					handler.AppendFormatted(num31, "F1");
					handler.AppendLiteral(" <= [λu] = ");
					handler.AppendFormatted(num36, "F0");
					handler.AppendLiteral(" => ");
					handler.AppendFormatted((num31 > num36) ? "KHÔNG ĐẠT" : "ĐẠT");
					stringBuilder14.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder15 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(60, 3, stringBuilder2);
					handler.AppendLiteral("  + Ổn định cục bộ cánh nhô: λ_bar_f = ");
					handler.AppendFormatted(num47, "F3");
					handler.AppendLiteral(" <= [λ_bar_uf] = ");
					handler.AppendFormatted(num49, "F3");
					handler.AppendLiteral(" => ");
					handler.AppendFormatted(flag2 ? "ĐẠT" : "KHÔNG ĐẠT");
					stringBuilder15.AppendLine(ref handler);
				}
			}
			else
			{
				double num51 = (doubleAngleTrussCheckResult.LamLimit = ((!(input.LamLimitTens <= 0.0)) ? input.LamLimitTens : 400.0));
				doubleAngleTrussCheckResult.Phi = 1.0;
				double num53 = axialForceNKn * 1000.0 / (num21 * 100.0);
				double num54 = ((!(num3 <= 0.0)) ? (num53 / num3) : 999.0);
				doubleAngleTrussCheckResult.StressMpa = Math.Round(num53, 2);
				doubleAngleTrussCheckResult.StressLimitMpa = Math.Round(num3, 2);
				doubleAngleTrussCheckResult.FsRatio = Math.Round(num54, 2);
				doubleAngleTrussCheckResult.IsLocalStable = true;
				DoubleAngleCheckItem doubleAngleCheckItem7 = new DoubleAngleCheckItem
				{
					Index = 1,
					Name = "Độ bền chịu kéo đúng tâm",
					Symbol = "σ (Kiểm tra σ ≤ fyd·γc)",
					Formula = "σ = N / An ≤ fyd · γc",
					Substitution = $"{axialForceNKn * 1000.0:F1} / {num21 * 100.0:F1} = {num53:F2} MPa ≤ [f] = fyd·γc = {fydMpa:F2}·{num2:F2} = {num3:F2} MPa",
					Demand = $"{num53:F2}",
					Capacity = $"[f] = {num3:F2}",
					Unit = "MPa",
					Ratio = num54,
					State = ((num54 > 1.0) ? DoubleAngleTrussCheckState.Fail : DoubleAngleTrussCheckState.Pass),
					Clause = "TCVN 5575:2024 (7.2.1, CT 1)"
				};
				list2.Add(doubleAngleCheckItem7);
				if (!(num54 <= num32))
				{
					num32 = num54;
					text = "Độ bền kéo";
				}
				if (!(num54 <= 1.0))
				{
					flag = false;
				}
				double num55 = ((num51 <= 0.0) ? 999.0 : (num31 / num51));
				DoubleAngleCheckItem doubleAngleCheckItem8 = new DoubleAngleCheckItem
				{
					Index = 2,
					Name = "Độ mảnh giới hạn thanh kéo",
					Symbol = "λmax (Kiểm tra λmax ≤ [λu])",
					Formula = "λmax = max(λx, λy) ≤ [λu]",
					Substitution = $"max({num29:F1}, {num30:F1}) = {num31:F1} ≤ [λu] = {num51:F0}",
					Demand = $"{num31:F1}",
					Capacity = $"[λu] = {num51:F0}",
					Unit = "—",
					Ratio = num55,
					State = ((num31 > num51) ? DoubleAngleTrussCheckState.Fail : DoubleAngleTrussCheckState.Pass),
					Clause = "TCVN 5575:2024 (Bảng 34)"
				};
				list2.Add(doubleAngleCheckItem8);
				if (num55 > num32)
				{
					num32 = num55;
					text = "Độ mảnh kéo";
				}
				if (!(num31 <= num51))
				{
					flag = false;
				}
				DoubleAngleCheckItem item = new DoubleAngleCheckItem
				{
					Index = 3,
					Name = "Ổn định tổng thể uốn dọc",
					Symbol = "σ (Kiểm tra uốn dọc)",
					Formula = "Miễn kiểm tra khi thanh chịu kéo đúng tâm",
					Substitution = "Thanh thép góc kép chịu lực kéo đúng tâm (N > 0), không xảy ra hiện tượng uốn dọc.",
					Demand = "—",
					Capacity = "—",
					Unit = "—",
					Ratio = 0.0,
					State = DoubleAngleTrussCheckState.NotRequired,
					Clause = "TCVN 5575:2024 (Mục 7.3)"
				};
				list2.Add(item);
				DoubleAngleCheckItem item2 = new DoubleAngleCheckItem
				{
					Index = 4,
					Name = "Ổn định cục bộ bản cánh nhô tự do",
					Symbol = "λ\u0304_f (Kiểm tra ổn định cánh nhô)",
					Formula = "Miễn kiểm tra khi thanh chịu kéo đúng tâm",
					Substitution = "Không xuất hiện ứng suất nén trong tiết diện nên không xảy ra mất ổn định cục bộ bản cánh nhô.",
					Demand = "—",
					Capacity = "—",
					Unit = "—",
					Ratio = 0.0,
					State = DoubleAngleTrussCheckState.NotRequired,
					Clause = "TCVN 5575:2024 (Điều 7.3.9)"
				};
				list2.Add(item2);
				list.Add(new DoubleAngleCheckSummaryItem
				{
					Index = 1,
					Name = doubleAngleCheckItem7.Name,
					ValueText = $"σ = {num53:F2} MPa",
					LimitText = $"fyd·γc = {num3:F2} MPa",
					Ratio = num54,
					State = doubleAngleCheckItem7.State,
					Note = "FS = N / (A·fyd·γc)"
				});
				list.Add(new DoubleAngleCheckSummaryItem
				{
					Index = 2,
					Name = doubleAngleCheckItem8.Name,
					ValueText = $"λmax = {num31:F1}",
					LimitText = $"[λu] = {num51:F0}",
					Ratio = num55,
					State = doubleAngleCheckItem8.State,
					Note = "TCVN 5575:2024 Bảng 34 (kéo)"
				});
				stringBuilder.AppendLine("-> TRẠNG THÁI: KÉO ĐÚNG TÂM (N > 0)");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder16 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(59, 4, stringBuilder2);
				handler.AppendLiteral("  + Kiểm tra độ bền kéo: σ = ");
				handler.AppendFormatted(num53, "F2");
				handler.AppendLiteral(" MPa <= [σ] = ");
				handler.AppendFormatted(num3, "F2");
				handler.AppendLiteral(" MPa => FS = ");
				handler.AppendFormatted(num54, "F2");
				handler.AppendLiteral(" (");
				handler.AppendFormatted((num54 > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
				handler.AppendLiteral(")");
				stringBuilder16.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder17 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(44, 3, stringBuilder2);
				handler.AppendLiteral("  + Kiểm tra độ mảnh: λmax = ");
				handler.AppendFormatted(num31, "F1");
				handler.AppendLiteral(" <= [λu] = ");
				handler.AppendFormatted(num51, "F0");
				handler.AppendLiteral(" => ");
				handler.AppendFormatted((num31 > num51) ? "KHÔNG ĐẠT" : "ĐẠT");
				stringBuilder17.AppendLine(ref handler);
			}
			DoubleAngleCalcStep item3 = new DoubleAngleCalcStep
			{
				Index = "1",
				Title = "Đặc trưng hình học tiết diện thép góc kép chữ T & Độ mảnh cấu kiện",
				Clause = "Mục 7.1 & Mục 7.4 TCVN 5575:2024",
				Formula = "A = 2·(B+H-t)·t;   Ix = 2·Ix1;   Iy = 2·[Iy1 + A1·(Δ/2 + x\u0304)²];   λx = μx·L/ix;   λy = μy·L/iy;   λmax = max(λx, λy)",
				Substitution = $"Kích thước: Cánh nhô B = {num4:F0} mm, Cánh ghép H = {num5:F0} mm, t = {num6:F1} mm, Bản mã Δ = {num7:F0} mm\nDiện tích: A = {num21:F2} cm²; Trọng tâm 1 nhánh: x\u0304 = {num15:F1} mm, y\u0304 = {num16:F1} mm\nMô men quán tính: Ix = {num18:F1} cm⁴, Iy = {num20:F1} cm⁴\nBán kính quán tính: ix = {num22:F2} cm, iy = {num23:F2} cm\nChiều dài tính toán: Lx = {num27:F2} m (μx={num25:F2}), Ly = {num28:F2} m (μy={num26:F2})\nĐộ mảnh: λx = {num29:F1}, λy = {num30:F1} → λmax = {num31:F1}",
				Evaluation = $"Độ mảnh lớn nhất: λmax = {num31:F1} ≤ Giới hạn [λu] = {doubleAngleTrussCheckResult.LamLimit:F0}",
				State = ((num31 > doubleAngleTrussCheckResult.LamLimit) ? DoubleAngleTrussCheckState.Fail : DoubleAngleTrussCheckState.Pass),
				Note = "Tiết diện ghép đôi 2L qua bản mã Δ có độ cứng phương y-y tăng đáng kể nhờ khoảng cách cánh đòn mô men quán tính dời trục."
			};
			list3.Add(item3);
			DoubleAngleCalcStep item4 = new DoubleAngleCalcStep
			{
				Index = "2",
				Title = "Chỉ tiêu vật liệu thép & Cường độ tính toán",
				Clause = "Bảng 1, Bảng 3 & Bảng 4 TCVN 5575:2024",
				Formula = "fyd = fy / γm;   [f] = fyd · γc;   E = 206,000 MPa",
				Substitution = $"Mác thép: fy = {fyMpa:F1} MPa, fu = {input.FuMpa:F1} MPa\nHệ số độ tin cậy vật liệu: γm = {value:F2} → fyd = {fydMpa:F2} MPa\nHệ số điều kiện làm việc: γc = {num2:F2} → [f] = {num3:F2} MPa\nMô đun đàn hồi: E = {num:F0} MPa",
				Evaluation = $"Cường độ tính toán: [f] = {num3:F2} MPa",
				State = DoubleAngleTrussCheckState.Pass,
				Note = "Với thanh giàn thép góc kép ghép chữ T liên kết qua bản mã hàn hoặc bu lông, hệ số γc = 0.90 theo TCVN 5575:2024."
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
			DoubleAngleCalcStep item5 = new DoubleAngleCalcStep
			{
				Index = "3",
				Title = "Nội lực tính toán & Phân loại trạng thái chịu lực",
				Clause = "TCVN 2737:2023 & TCVN 5575:2024",
				Formula = "Tổ hợp ULS: N = N_calc (kN)",
				Substitution = $"Tổ hợp tải trọng: {input.ComboName}\nLực dọc trục: N = {axialForceNKn:F2} kN ({Math.Abs(axialForceNKn):F2} kN)\nPhân loại: Trạng thái {text2}",
				Evaluation = "Cấu kiện làm việc ở trạng thái: " + text2,
				State = DoubleAngleTrussCheckState.Pass,
				Note = ((axialForceNKn >= 0.0) ? "Cấu kiện chịu kéo kiểm tra bền kéo và độ mảnh giới hạn." : "Cấu kiện chịu nén cần kiểm tra bền nén, ổn định uốn dọc (đường cong b) và ổn định cục bộ bản cánh nhô.")
			};
			list3.Add(item5);
			if (axialForceNKn <= 0.0)
			{
				if (!(axialForceNKn >= 0.0))
				{
					DoubleAngleCalcStep item6 = new DoubleAngleCalcStep
					{
						Index = "4",
						Title = "Kiểm tra ổn định tổng thể uốn dọc (đường cong b)",
						Clause = "Điều 7.3.1 & Bảng D.1 TCVN 5575:2024",
						Formula = "σstab = |N| / (φ · A) ≤ fyd · γc;   λ\u0304 = λmax · √(fyd / E)",
						Substitution = $"Độ mảnh quy ước: λ\u0304 = {num31:F1} · √({fydMpa:F2} / {num:F0}) = {doubleAngleTrussCheckResult.LamBar:F3}\nHệ số uốn dọc tra Bảng D.1 (đường cong b): φ = {doubleAngleTrussCheckResult.Phi:F3}\nỨng suất uốn dọc: σstab = {Math.Abs(axialForceNKn) * 1000.0:F1} / ({doubleAngleTrussCheckResult.Phi:F3} · {num21 * 100.0:F1}) = {doubleAngleTrussCheckResult.StressMpa:F2} MPa\nCường độ chịu nén tính toán: [f] = fyd · γc = {fydMpa:F2} · {num2:F2} = {doubleAngleTrussCheckResult.StressLimitMpa:F2} MPa\nHệ số an toàn: FS = {doubleAngleTrussCheckResult.FsRatio:F2} (tận dụng {doubleAngleTrussCheckResult.FsRatio * 100.0:F1}%)",
						Evaluation = $"Khả năng ổn định uốn dọc: σstab = {doubleAngleTrussCheckResult.StressMpa:F2} MPa ≤ [f] = {doubleAngleTrussCheckResult.StressLimitMpa:F2} MPa → {((doubleAngleTrussCheckResult.FsRatio > 1.0) ? "KHÔNG ĐẠT - NGUY CƠ MẤT ỔN ĐỊNH DỌC" : "ĐẠT AN TOÀN")}",
						State = ((doubleAngleTrussCheckResult.FsRatio > 1.0) ? DoubleAngleTrussCheckState.Fail : DoubleAngleTrussCheckState.Pass),
						Note = "Thép góc kép ghép chữ T sử dụng đường cong uốn dọc b theo TCVN 5575:2024. Đã khắc phục lỗi của bảng tính cũ tự ý gán φ = 1.0."
					};
					list3.Add(item6);
					DoubleAngleCalcStep item7 = new DoubleAngleCalcStep
					{
						Index = "5",
						Title = "Kiểm tra độ mảnh giới hạn thanh nén",
						Clause = "Bảng 33 & Bảng 34 TCVN 5575:2024",
						Formula = "λmax = max(λx, λy) ≤ [λu]",
						Substitution = $"Độ mảnh phương x: λx = {num29:F1}\nĐộ mảnh phương y: λy = {num30:F1}\nĐộ mảnh lớn nhất: λmax = {num31:F1} ≤ Giới hạn [λu] = {doubleAngleTrussCheckResult.LamLimit:F0}",
						Evaluation = $"Kiểm tra độ mảnh: λmax = {num31:F1} ≤ [λu] = {doubleAngleTrussCheckResult.LamLimit:F0} (Ratio = {num31 / doubleAngleTrussCheckResult.LamLimit:F2}) → {((num31 > doubleAngleTrussCheckResult.LamLimit) ? "KHÔNG ĐẠT" : "ĐẠT AN TOÀN")}",
						State = ((num31 > doubleAngleTrussCheckResult.LamLimit) ? DoubleAngleTrussCheckState.Fail : DoubleAngleTrussCheckState.Pass),
						Note = "Độ mảnh giới hạn thanh nén cánh giàn [λu] = 120~150, thanh bụng nén [λu] = 150~200."
					};
					list3.Add(item7);
					double value2 = num4 - num6;
					double value3 = Math.Min(4.0, Math.Max(0.8, doubleAngleTrussCheckResult.LamBar));
					DoubleAngleCalcStep item8 = new DoubleAngleCalcStep
					{
						Index = "6",
						Title = "Kiểm tra ổn định cục bộ bản cánh nhô tự do",
						Clause = "Điều 7.3.9 & Bảng 10 Mục 1 TCVN 5575:2024",
						Formula = "λ\u0304_f = (bef / t) · √(fyd / E) ≤ λ\u0304_uf = 0.36 + 0.10·λ\u0304  (với 0.8 ≤ λ\u0304 ≤ 4.0)",
						Substitution = $"Chiều rộng vươn tự do: bef = B - t = {num4:F0} - {num6:F1} = {value2:F1} mm, Chiều dày t = {num6:F1} mm\nĐộ mảnh cục bộ cánh: λ\u0304_f = ({value2:F1} / {num6:F1}) · √({fydMpa:F2} / {num:F0}) = {doubleAngleTrussCheckResult.LamBarF:F3}\nĐộ mảnh cục bộ giới hạn: [λ\u0304_uf] = 0.36 + 0.10·{value3:F3} = {doubleAngleTrussCheckResult.LamBarUf:F3} (khống chế 0.44 ≤ [λ\u0304_uf] ≤ 0.76)\nTỷ số kiểm tra: Ratio = {doubleAngleTrussCheckResult.LamBarF / doubleAngleTrussCheckResult.LamBarUf:F2} ({doubleAngleTrussCheckResult.LamBarF / doubleAngleTrussCheckResult.LamBarUf * 100.0:F1}%)",
						Evaluation = $"Trạng thái ổn định cục bộ: λ\u0304_f = {doubleAngleTrussCheckResult.LamBarF:F3} ≤ [λ\u0304_uf] = {doubleAngleTrussCheckResult.LamBarUf:F3} → {(doubleAngleTrussCheckResult.IsLocalStable ? "ĐẠT - BẢN CÁNH NHÔ ĐỦ ĐỘ CỨNG" : "KHÔNG ĐẠT - NGUY CƠ PHỒNG DÍNH BẢN CÁNH")}",
						State = ((!doubleAngleTrussCheckResult.IsLocalStable) ? DoubleAngleTrussCheckState.Fail : DoubleAngleTrussCheckState.Pass),
						Note = "Bản cánh nhô tự do vươn ra ngoài bản mã chịu nén dọc trục có nguy cơ oằn vênh mép tự do nếu tỷ số bef/t vượt quá giới hạn theo Bảng 10."
					};
					list3.Add(item8);
				}
			}
			else
			{
				DoubleAngleCalcStep item9 = new DoubleAngleCalcStep
				{
					Index = "4",
					Title = "Kiểm tra khả năng chịu kéo đúng tâm",
					Clause = "Điều 7.2.1 (Công thức 1) TCVN 5575:2024",
					Formula = "σ = N / An ≤ fyd · γc",
					Substitution = $"Ứng suất kéo: σ = {axialForceNKn * 1000.0:F1} / ({num21 * 100.0:F1}) = {doubleAngleTrussCheckResult.StressMpa:F2} MPa\nCường độ chịu kéo tính toán: [f] = fyd · γc = {fydMpa:F2} · {num2:F2} = {doubleAngleTrussCheckResult.StressLimitMpa:F2} MPa\nHệ số an toàn: FS = {doubleAngleTrussCheckResult.FsRatio:F2} (tận dụng {doubleAngleTrussCheckResult.FsRatio * 100.0:F1}%)",
					Evaluation = $"Khả năng chịu kéo: σ = {doubleAngleTrussCheckResult.StressMpa:F2} MPa ≤ [f] = {doubleAngleTrussCheckResult.StressLimitMpa:F2} MPa → {((doubleAngleTrussCheckResult.FsRatio > 1.0) ? "KHÔNG ĐẠT - VƯỢT QUÁ KHẢ NĂNG CHỊU LỰC" : "ĐẠT AN TOÀN")}",
					State = ((doubleAngleTrussCheckResult.FsRatio > 1.0) ? DoubleAngleTrussCheckState.Fail : DoubleAngleTrussCheckState.Pass),
					Note = "Cấu kiện kéo đúng tâm làm việc theo diện tích thực An của 2 nhánh ghép đối xứng qua bản mã."
				};
				list3.Add(item9);
				DoubleAngleCalcStep item10 = new DoubleAngleCalcStep
				{
					Index = "5",
					Title = "Kiểm tra độ mảnh giới hạn thanh kéo",
					Clause = "Bảng 34 TCVN 5575:2024",
					Formula = "λmax = max(λx, λy) ≤ [λu]",
					Substitution = $"Độ mảnh phương x: λx = {num29:F1}\nĐộ mảnh phương y: λy = {num30:F1}\nĐộ mảnh lớn nhất: λmax = {num31:F1} ≤ Giới hạn [λu] = {doubleAngleTrussCheckResult.LamLimit:F0}",
					Evaluation = $"Kiểm tra độ mảnh: λmax = {num31:F1} ≤ [λu] = {doubleAngleTrussCheckResult.LamLimit:F0} (Ratio = {num31 / doubleAngleTrussCheckResult.LamLimit:F2}) → {((num31 > doubleAngleTrussCheckResult.LamLimit) ? "KHÔNG ĐẠT" : "ĐẠT AN TOÀN")}",
					State = ((num31 > doubleAngleTrussCheckResult.LamLimit) ? DoubleAngleTrussCheckState.Fail : DoubleAngleTrussCheckState.Pass),
					Note = "Độ mảnh thanh kéo giàn khống chế nhằm tránh hiện tượng chùng, võng và rung động động học."
				};
				list3.Add(item10);
			}
			DoubleAngleCalcStep item11 = new DoubleAngleCalcStep
			{
				Index = (list3.Count + 1).ToString(),
				Title = "Đánh giá tổng thể & Kết luận khả năng chịu lực",
				Clause = "TCVN 5575:2024",
				Formula = "Max Ratio = max(FS_bền, FS_ổn_định, FS_độ_mảnh, FS_cục_bộ) ≤ 1.00",
				Substitution = $"Hệ số nguy hiểm nhất: {text} với Ratio = {num32:F2} ({num32 * 100.0:F1}%)\nTổng số tiêu chí kiểm toán: {list2.Count} điều kiện\nKết luận chung: {(flag ? "KẾT CẤU ĐẠT YÊU CẦU CHỊU LỰC AN TOÀN" : "KẾT CẤU KHÔNG ĐẠT - CẦN TĂNG TIẾT DIỆN HOẶC GIẢM CHIỀU DÀI TÍNH TOÁN")}",
				Evaluation = (flag ? "ĐẠT TIÊU CHUẨN TCVN 5575:2024" : "KHÔNG ĐẠT YÊU CẦU"),
				State = ((!flag) ? DoubleAngleTrussCheckState.Fail : DoubleAngleTrussCheckState.Pass),
				Note = "Kết quả đã xét toàn bộ các hệ số tin cậy γm và hệ số điều kiện làm việc γc."
			};
			list3.Add(item11);
			stringBuilder10.AppendLine("================================================================================");
			stringBuilder10.AppendLine(" THUYẾT MINH TÍNH TOÁN KÉO / NÉN ĐÚNG TÂM THÉP GÓC KÉP 2L — TCVN 5575:2024");
			stringBuilder2 = stringBuilder10;
			StringBuilder stringBuilder18 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(30, 3, stringBuilder2);
			handler.AppendLiteral(" Cấu kiện: ");
			handler.AppendFormatted(input.SectionName);
			handler.AppendLiteral(" | Thanh: ");
			handler.AppendFormatted(input.MemberLabel);
			handler.AppendLiteral(" | L = ");
			handler.AppendFormatted(num24, "F2");
			handler.AppendLiteral(" m");
			stringBuilder18.AppendLine(ref handler);
			stringBuilder10.AppendLine("================================================================================");
			stringBuilder10.AppendLine();
			foreach (DoubleAngleCalcStep item12 in list3)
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
			handler.AppendFormatted(flag ? "ĐẠT" : "KHÔNG ĐẠT");
			handler.AppendLiteral(" (Max Ratio = ");
			handler.AppendFormatted(num32 * 100.0, "F1");
			handler.AppendLiteral("%)");
			stringBuilder24.AppendLine(ref handler);
			doubleAngleTrussCheckResult.OverallState = ((!flag) ? DoubleAngleTrussCheckState.Fail : DoubleAngleTrussCheckState.Pass);
			doubleAngleTrussCheckResult.MaxRatio = Math.Round(num32, 2);
			doubleAngleTrussCheckResult.MaxRatioCheckName = text;
			doubleAngleTrussCheckResult.CheckItems = list;
			doubleAngleTrussCheckResult.Checks = list2;
			doubleAngleTrussCheckResult.ExplanationSteps = list3;
			doubleAngleTrussCheckResult.FullExplanationText = stringBuilder10.ToString();
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder25 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(38, 3, stringBuilder2);
			handler.AppendLiteral("=> KẾT LUẬN CHUNG: ");
			handler.AppendFormatted(doubleAngleTrussCheckResult.OverallText);
			handler.AppendLiteral(" (Max FS = ");
			handler.AppendFormatted(doubleAngleTrussCheckResult.MaxRatio, "F2");
			handler.AppendLiteral(" tại [");
			handler.AppendFormatted(doubleAngleTrussCheckResult.MaxRatioCheckName);
			handler.AppendLiteral("])");
			stringBuilder25.AppendLine(ref handler);
			doubleAngleTrussCheckResult.DetailReport = stringBuilder.ToString();
			return doubleAngleTrussCheckResult;
		}
		doubleAngleTrussCheckResult.OverallState = DoubleAngleTrussCheckState.Fail;
		doubleAngleTrussCheckResult.MaxRatio = 999.0;
		doubleAngleTrussCheckResult.MaxRatioCheckName = "Dữ liệu không hợp lệ (NaN hoặc kích thước <= 0)";
		doubleAngleTrussCheckResult.DetailReport = "Lỗi: Dữ liệu đầu vào chứa giá trị không hợp lệ (NaN hoặc kích thước <= 0)";
		return doubleAngleTrussCheckResult;
	}

	static DoubleAngleTrussCalculator()
	{
		Nodes = new double[43]
		{
			0.4, 0.6, 0.8, 1.0, 1.2, 1.4, 1.6, 1.8, 2.0, 2.2,
			2.4, 2.6, 2.8, 3.0, 3.2, 3.4, 3.6, 3.8, 4.0, 4.2,
			4.4, 4.6, 4.8, 5.0, 5.2, 5.4, 5.6, 5.8, 6.0, 6.2,
			6.4, 6.6, 6.8, 7.0, 7.2, 7.4, 7.6, 7.8, 8.0, 8.5,
			9.0, 9.5, 10.0
		};
		s6cMFNQ8iSk = new double[43]
		{
			1.0, 0.986, 0.967, 0.948, 0.927, 0.905, 0.881, 0.855, 0.826, 0.794,
			0.76, 0.723, 0.683, 0.643, 0.602, 0.562, 0.524, 0.487, 0.453, 0.422,
			0.393, 0.366, 0.341, 0.319, 0.299, 0.28, 0.263, 0.247, 0.233, 0.219,
			0.207, 0.196, 0.186, 0.176, 0.167, 0.159, 0.151, 0.144, 0.138, 0.123,
			0.11, 0.1, 0.09
		};
	}

	internal static bool eLOTm3Q4i1aGDNPBpuQ9()
	{
		return VWTmmIQ4CRKpn1m3w5K9 == null;
	}
}
