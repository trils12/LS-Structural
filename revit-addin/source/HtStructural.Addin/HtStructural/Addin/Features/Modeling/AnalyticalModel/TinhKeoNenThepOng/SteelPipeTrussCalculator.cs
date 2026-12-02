using System;
using System.Collections.Generic;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepOng;

public static class SteelPipeTrussCalculator
{
	private static readonly double[] Nodes;

	private static readonly double[] by4MpqhecBp;

	private static readonly double[] i7cMpgf9GLP;

	private static object Lf6njOQonoyHY1NpFvgU;

	public static double vNKMpOIGXi8(double double_2, char char_0 = 'b')
	{
		if (!double.IsNaN(double_2) && !double.IsInfinity(double_2))
		{
			double[] array = ((char.ToLowerInvariant(char_0) != 'a') ? i7cMpgf9GLP : by4MpqhecBp);
			if (double_2 > Nodes[0])
			{
				if (double_2 < Nodes[Nodes.Length - 1])
				{
					for (int i = 0; i < Nodes.Length - 1; i++)
					{
						if (!(double_2 < Nodes[i]) && double_2 <= Nodes[i + 1])
						{
							double num = Nodes[i];
							double num2 = Nodes[i + 1];
							double num3 = array[i];
							double num4 = array[i + 1];
							return num3 + (double_2 - num) * (num4 - num3) / (num2 - num);
						}
					}
					return 1.0;
				}
				double num5 = Nodes[Nodes.Length - 1];
				return array[^1] * Math.Pow(num5 / double_2, 2.0);
			}
			return 1.0;
		}
		return 0.001;
	}

	public static SteelPipeTrussCheckResult Calculate(SteelPipeTrussInput input)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		SteelPipeTrussCheckResult steelPipeTrussCheckResult = new SteelPipeTrussCheckResult();
		List<SteelPipeTrussCheckSummaryItem> list = new List<SteelPipeTrussCheckSummaryItem>();
		if (!double.IsNaN(input.AxialForceNKn) && !double.IsInfinity(input.AxialForceNKn) && !(input.OuterDiameterDMm <= 0.0) && !(input.ThicknessTMm <= 0.0))
		{
			double fyMpa = input.FyMpa;
			double value = ((input.GammaM <= 0.0) ? 1.05 : input.GammaM);
			double fydMpa = input.FydMpa;
			double num = ((!(input.ElasticModulusMpa <= 0.0)) ? input.ElasticModulusMpa : 206000.0);
			double num2 = ((!(input.GammaC <= 0.0)) ? input.GammaC : 0.95);
			double num3 = fydMpa * num2;
			double num4 = ((input.OuterDiameterDMm <= 0.0) ? 60.0 : input.OuterDiameterDMm);
			double num5 = ((input.ThicknessTMm <= 0.0) ? 3.0 : input.ThicknessTMm);
			double num6 = num4 - 2.0 * num5;
			if (!(num6 > 0.0))
			{
				num6 = num4 * 0.5;
			}
			double meanDiameterMm = num4 - num5;
			double num7 = Math.PI * (num4 * num4 - num6 * num6) / 4.0 / 100.0;
			if (!(num7 > 0.0))
			{
				num7 = 0.01;
			}
			double num8 = Math.PI * (Math.Pow(num4, 4.0) - Math.Pow(num6, 4.0)) / 64.0 / 10000.0;
			double num9 = Math.Sqrt(Math.Max(0.0001, num8 / num7));
			steelPipeTrussCheckResult.Props.OuterDiameterDMm = num4;
			steelPipeTrussCheckResult.Props.ThicknessTMm = num5;
			steelPipeTrussCheckResult.Props.InnerDiameterDMm = num6;
			steelPipeTrussCheckResult.Props.MeanDiameterMm = meanDiameterMm;
			steelPipeTrussCheckResult.Props.GrossAreaCm2 = Math.Round(num7, 2);
			steelPipeTrussCheckResult.Props.IxCm4 = Math.Round(num8, 2);
			steelPipeTrussCheckResult.Props.RadiusICm = Math.Round(num9, 2);
			double num10 = ((input.LengthM <= 0.0) ? 1.0 : input.LengthM);
			double num11 = ((input.MuX <= 0.0) ? 1.0 : input.MuX);
			double num12 = ((input.MuY <= 0.0) ? 1.0 : input.MuY);
			double num13 = num11 * num10;
			double num14 = num12 * num10;
			steelPipeTrussCheckResult.LengthXM = Math.Round(num13, 2);
			steelPipeTrussCheckResult.LengthYM = Math.Round(num14, 2);
			double num15 = num13 * 100.0 / num9;
			double num16 = num14 * 100.0 / num9;
			double num17 = Math.Max(num15, num16);
			steelPipeTrussCheckResult.LamX = Math.Round(num15, 1);
			steelPipeTrussCheckResult.LamY = Math.Round(num16, 1);
			steelPipeTrussCheckResult.LamMax = Math.Round(num17, 1);
			double axialForceNKn = input.AxialForceNKn;
			double num18 = 0.0;
			string text = string.Empty;
			bool flag = true;
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(50, 1, stringBuilder2);
			handler.AppendLiteral("=== KẾT QUẢ KIỂM TOÁN CẤU KIỆN THÉP ỐNG TRÒN: ");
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
			handler.AppendFormatted(num10, "F2");
			handler.AppendLiteral(" m");
			stringBuilder4.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(67, 3, stringBuilder2);
			handler.AppendLiteral("Kích thước: Đường kính ngoài D = ");
			handler.AppendFormatted(num4, "F1");
			handler.AppendLiteral(" mm, Chiều dày t = ");
			handler.AppendFormatted(num5, "F1");
			handler.AppendLiteral(" mm => A = ");
			handler.AppendFormatted(num7, "F2");
			handler.AppendLiteral(" cm²");
			stringBuilder5.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(27, 1, stringBuilder2);
			handler.AppendLiteral("Bán kính quán tính: i = ");
			handler.AppendFormatted(num9, "F2");
			handler.AppendLiteral(" cm");
			stringBuilder6.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(49, 4, stringBuilder2);
			handler.AppendLiteral("Chiều dài tính toán: Lx = ");
			handler.AppendFormatted(num13, "F2");
			handler.AppendLiteral(" m (μx=");
			handler.AppendFormatted(num11);
			handler.AppendLiteral("), Ly = ");
			handler.AppendFormatted(num14, "F2");
			handler.AppendLiteral(" m (μy=");
			handler.AppendFormatted(num12);
			handler.AppendLiteral(")");
			stringBuilder7.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(32, 3, stringBuilder2);
			handler.AppendLiteral("Độ mảnh: λx = ");
			handler.AppendFormatted(num15, "F1");
			handler.AppendLiteral(", λy = ");
			handler.AppendFormatted(num16, "F1");
			handler.AppendLiteral(" => λmax = ");
			handler.AppendFormatted(num17, "F1");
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
			List<SteelPipeTrussCheckItem> list2 = new List<SteelPipeTrussCheckItem>();
			List<SteelPipeTrussCalcStep> list3 = new List<SteelPipeTrussCalcStep>();
			StringBuilder stringBuilder10 = new StringBuilder();
			if (axialForceNKn <= 0.0)
			{
				if (axialForceNKn >= 0.0)
				{
					double num19 = (steelPipeTrussCheckResult.LamLimit = 400.0);
					steelPipeTrussCheckResult.Phi = 1.0;
					steelPipeTrussCheckResult.StressMpa = 0.0;
					steelPipeTrussCheckResult.StressLimitMpa = Math.Round(num3, 2);
					steelPipeTrussCheckResult.FsRatio = 0.0;
					steelPipeTrussCheckResult.IsLocalStable = true;
					double num21 = num17 / num19;
					SteelPipeTrussCheckItem steelPipeTrussCheckItem = new SteelPipeTrussCheckItem
					{
						Index = 1,
						Name = "Độ mảnh giới hạn (N = 0)",
						Symbol = "λmax (Kiểm tra λmax ≤ [λu])",
						Formula = "λmax = max(λx, λy) ≤ [λu]",
						Substitution = $"max({num15:F1}, {num16:F1}) = {num17:F1} ≤ [λu] = {num19:F0}",
						Demand = $"{num17:F1}",
						Capacity = $"[λu] = {num19:F0}",
						Unit = "—",
						Ratio = num21,
						State = ((num17 > num19) ? SteelPipeTrussCheckState.Fail : SteelPipeTrussCheckState.Pass),
						Clause = "TCVN 5575:2024 (Bảng 34)"
					};
					list2.Add(steelPipeTrussCheckItem);
					list.Add(new SteelPipeTrussCheckSummaryItem
					{
						Index = 1,
						Name = steelPipeTrussCheckItem.Name,
						ValueText = $"λmax = {num17:F1}",
						LimitText = $"[λu] = {num19:F0}",
						Ratio = num21,
						State = steelPipeTrussCheckItem.State,
						Note = "Cấu kiện không có lực dọc"
					});
					if (!(num17 <= num19))
					{
						flag = false;
					}
					num18 = num21;
					text = "Độ mảnh";
					stringBuilder.AppendLine("-> TRẠNG THÁI: CẤU KIỆN KHÔNG CÓ NỘI LỰC (N = 0)");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder11 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(44, 3, stringBuilder2);
					handler.AppendLiteral("  + Kiểm tra độ mảnh: λmax = ");
					handler.AppendFormatted(num17, "F1");
					handler.AppendLiteral(" <= [λu] = ");
					handler.AppendFormatted(num19, "F0");
					handler.AppendLiteral(" => ");
					handler.AppendFormatted((num17 > num19) ? "KHÔNG ĐẠT" : "ĐẠT");
					stringBuilder11.AppendLine(ref handler);
				}
				else
				{
					double num22 = (steelPipeTrussCheckResult.LamLimit = ((!(input.LamLimitComp <= 0.0)) ? input.LamLimitComp : 200.0));
					double num24 = Math.Abs(axialForceNKn);
					double num25 = num17 * Math.Sqrt(fydMpa / num);
					double num26 = vNKMpOIGXi8(num25, input.StabilityCurve);
					steelPipeTrussCheckResult.LamBar = Math.Round(num25, 3);
					steelPipeTrussCheckResult.Phi = Math.Round(num26, 3);
					double num27 = num24 * 1000.0 / (num7 * 100.0);
					double num28 = ((num3 <= 0.0) ? 999.0 : (num27 / num3));
					double num29 = num24 * 1000.0 / (num26 * num7 * 100.0);
					double num30 = ((!(num3 <= 0.0)) ? (num29 / num3) : 999.0);
					steelPipeTrussCheckResult.StressMpa = Math.Round(num29, 2);
					steelPipeTrussCheckResult.StressLimitMpa = Math.Round(num3, 2);
					steelPipeTrussCheckResult.FsRatio = Math.Round(num30, 2);
					SteelPipeTrussCheckItem steelPipeTrussCheckItem2 = new SteelPipeTrussCheckItem
					{
						Index = 1,
						Name = "Độ bền chịu nén đúng tâm",
						Symbol = "σ (Kiểm tra σ ≤ fyd·γc)",
						Formula = "σ = |N| / An ≤ fyd · γc",
						Substitution = $"{num24 * 1000.0:F1} / {num7 * 100.0:F1} = {num27:F2} MPa ≤ [f] = fyd·γc = {fydMpa:F2}·{num2:F2} = {num3:F2} MPa",
						Demand = $"{num27:F2}",
						Capacity = $"[f] = {num3:F2}",
						Unit = "MPa",
						Ratio = num28,
						State = ((num28 > 1.0) ? SteelPipeTrussCheckState.Fail : SteelPipeTrussCheckState.Pass),
						Clause = "TCVN 5575:2024 (7.2.1, CT 1)"
					};
					list2.Add(steelPipeTrussCheckItem2);
					if (!(num28 <= num18))
					{
						num18 = num28;
						text = "Độ bền nén";
					}
					if (steelPipeTrussCheckItem2.State == SteelPipeTrussCheckState.Fail)
					{
						flag = false;
					}
					SteelPipeTrussCheckItem steelPipeTrussCheckItem3 = new SteelPipeTrussCheckItem
					{
						Index = 2,
						Name = $"Ổn định uốn dọc (đường cong {input.StabilityCurve})",
						Symbol = "σstab (Kiểm tra σstab ≤ fyd·γc)",
						Formula = "σstab = |N| / (φ · A) ≤ fyd · γc",
						Substitution = $"{num24 * 1000.0:F1} / ({num26:F3} · {num7 * 100.0:F1}) = {num29:F2} MPa ≤ [f] = fyd·γc = {fydMpa:F2}·{num2:F2} = {num3:F2} MPa (λ\u0304={num25:F3}, φ={num26:F3})",
						Demand = $"{num29:F2}",
						Capacity = $"[f] = {num3:F2}",
						Unit = "MPa",
						Ratio = num30,
						State = ((num30 > 1.0) ? SteelPipeTrussCheckState.Fail : SteelPipeTrussCheckState.Pass),
						Clause = "TCVN 5575:2024 (7.3.1 & Bảng D.1)"
					};
					list2.Add(steelPipeTrussCheckItem3);
					if (!(num30 <= num18))
					{
						num18 = num30;
						text = "Ổn định nén";
					}
					if (!(num30 <= 1.0))
					{
						flag = false;
					}
					double num31 = ((num22 <= 0.0) ? 999.0 : (num17 / num22));
					SteelPipeTrussCheckItem steelPipeTrussCheckItem4 = new SteelPipeTrussCheckItem
					{
						Index = 3,
						Name = "Độ mảnh giới hạn thanh nén",
						Symbol = "λmax (Kiểm tra λmax ≤ [λu])",
						Formula = "λmax = max(λx, λy) ≤ [λu]",
						Substitution = $"max({num15:F1}, {num16:F1}) = {num17:F1} ≤ [λu] = {num22:F0}",
						Demand = $"{num17:F1}",
						Capacity = $"[λu] = {num22:F0}",
						Unit = "—",
						Ratio = num31,
						State = ((num17 > num22) ? SteelPipeTrussCheckState.Fail : SteelPipeTrussCheckState.Pass),
						Clause = "TCVN 5575:2024 (Bảng 33)"
					};
					list2.Add(steelPipeTrussCheckItem4);
					if (!(num31 <= num18))
					{
						num18 = num31;
						text = "Độ mảnh nén";
					}
					if (!(num17 <= num22))
					{
						flag = false;
					}
					double num32 = num4 / num5;
					double num33 = Math.Min(90.0, 1.8 / Math.Sqrt(fydMpa / num));
					steelPipeTrussCheckResult.DtRatio = Math.Round(num32, 2);
					steelPipeTrussCheckResult.DtLimit = Math.Round(num33, 2);
					bool flag2 = (steelPipeTrussCheckResult.IsLocalStable = num32 <= num33);
					double num34 = ((num33 <= 0.0) ? 999.0 : (num32 / num33));
					SteelPipeTrussCheckItem steelPipeTrussCheckItem5 = new SteelPipeTrussCheckItem
					{
						Index = 4,
						Name = "Ổn định cục bộ thành ống tròn",
						Symbol = "D/t (Kiểm tra D/t ≤ [D/t])",
						Formula = "D / t ≤ min(90, 1.80 / √(fyd/E))",
						Substitution = $"D/t = {num4:F1} / {num5:F1} = {num32:F2} ≤ [D/t] = min(90, 1.80 / √({fydMpa:F1} / {num:F0})) = {num33:F2}",
						Demand = $"{num32:F2}",
						Capacity = $"[D/t] = {num33:F2}",
						Unit = "—",
						Ratio = num34,
						State = ((!flag2) ? SteelPipeTrussCheckState.Fail : SteelPipeTrussCheckState.Pass),
						Clause = "TCVN 5575:2024 (Điều 7.3.11 CT 39 & 9.4.8)"
					};
					list2.Add(steelPipeTrussCheckItem5);
					if (!(num34 <= num18))
					{
						num18 = num34;
						text = "Ổn định cục bộ ống";
					}
					if (!flag2)
					{
						flag = false;
					}
					list.Add(new SteelPipeTrussCheckSummaryItem
					{
						Index = 1,
						Name = steelPipeTrussCheckItem3.Name,
						ValueText = $"σ = {num29:F2} MPa",
						LimitText = $"fyd·γc = {num3:F2} MPa",
						Ratio = num30,
						State = steelPipeTrussCheckItem3.State,
						Note = $"λ_bar = {num25:F3}, φ = {num26:F3}"
					});
					list.Add(new SteelPipeTrussCheckSummaryItem
					{
						Index = 2,
						Name = steelPipeTrussCheckItem4.Name,
						ValueText = $"λmax = {num17:F1}",
						LimitText = $"[λu] = {num22:F0}",
						Ratio = num31,
						State = steelPipeTrussCheckItem4.State,
						Note = "TCVN 5575:2024 Bảng 34 (nén)"
					});
					list.Add(new SteelPipeTrussCheckSummaryItem
					{
						Index = 3,
						Name = steelPipeTrussCheckItem5.Name,
						ValueText = $"D/t = {num32:F2}",
						LimitText = $"[D/t] = {num33:F2}",
						Ratio = num34,
						State = steelPipeTrussCheckItem5.State,
						Note = ((!flag2) ? "Nguy cơ phồng dính vỏ mỏng" : "Thỏa mãn ổn định vỏ trụ")
					});
					stringBuilder.AppendLine("-> TRẠNG THÁI: NÉN ĐÚNG TÂM (N < 0)");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder12 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(64, 4, stringBuilder2);
					handler.AppendLiteral("  + Kiểm tra ổn định uốn dọc: σ = ");
					handler.AppendFormatted(num29, "F2");
					handler.AppendLiteral(" MPa <= [σ] = ");
					handler.AppendFormatted(num3, "F2");
					handler.AppendLiteral(" MPa => FS = ");
					handler.AppendFormatted(num30, "F2");
					handler.AppendLiteral(" (");
					handler.AppendFormatted((num30 > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
					handler.AppendLiteral(")");
					stringBuilder12.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder13 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(50, 2, stringBuilder2);
					handler.AppendLiteral("  + Độ mảnh quy ước λ_bar = ");
					handler.AppendFormatted(num25, "F3");
					handler.AppendLiteral(" => Hệ số uốn dọc φ = ");
					handler.AppendFormatted(num26, "F3");
					stringBuilder13.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder14 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(44, 3, stringBuilder2);
					handler.AppendLiteral("  + Kiểm tra độ mảnh: λmax = ");
					handler.AppendFormatted(num17, "F1");
					handler.AppendLiteral(" <= [λu] = ");
					handler.AppendFormatted(num22, "F0");
					handler.AppendLiteral(" => ");
					handler.AppendFormatted((num17 > num22) ? "KHÔNG ĐẠT" : "ĐẠT");
					stringBuilder14.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder15 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(53, 3, stringBuilder2);
					handler.AppendLiteral("  + Ổn định cục bộ thành mỏng: D/t = ");
					handler.AppendFormatted(num32, "F2");
					handler.AppendLiteral(" <= [D/t] = ");
					handler.AppendFormatted(num33, "F2");
					handler.AppendLiteral(" => ");
					handler.AppendFormatted((!flag2) ? "KHÔNG ĐẠT" : "ĐẠT (Miễn kiểm tra vỏ mỏng)");
					stringBuilder15.AppendLine(ref handler);
				}
			}
			else
			{
				double num35 = (steelPipeTrussCheckResult.LamLimit = ((input.LamLimitTens <= 0.0) ? 400.0 : input.LamLimitTens));
				steelPipeTrussCheckResult.Phi = 1.0;
				double num37 = ((!(input.GammaCt <= 0.0)) ? input.GammaCt : 1.0);
				double num38 = num3 * num37;
				double num39 = axialForceNKn * 1000.0 / (num7 * 100.0);
				double num40 = ((num38 <= 0.0) ? 999.0 : (num39 / num38));
				steelPipeTrussCheckResult.StressMpa = Math.Round(num39, 2);
				steelPipeTrussCheckResult.StressLimitMpa = Math.Round(num38, 2);
				steelPipeTrussCheckResult.FsRatio = Math.Round(num40, 2);
				steelPipeTrussCheckResult.IsLocalStable = true;
				SteelPipeTrussCheckItem steelPipeTrussCheckItem6 = new SteelPipeTrussCheckItem
				{
					Index = 1,
					Name = "Độ bền kéo đúng tâm",
					Symbol = "σ (Kiểm tra σ ≤ fyd·γc·γct)",
					Formula = "σ = N / An ≤ fyd · γc · γct",
					Substitution = $"{axialForceNKn * 1000.0:F1} / {num7 * 100.0:F1} = {num39:F2} MPa ≤ [f] = fyd·γc·γct = {fydMpa:F2}·{num2:F2}·{num37:F2} = {num38:F2} MPa",
					Demand = $"{num39:F2}",
					Capacity = $"[f] = {num38:F2}",
					Unit = "MPa",
					Ratio = num40,
					State = ((num40 > 1.0) ? SteelPipeTrussCheckState.Fail : SteelPipeTrussCheckState.Pass),
					Clause = "TCVN 5575:2024 (7.2.1, CT 1)"
				};
				list2.Add(steelPipeTrussCheckItem6);
				if (!(num40 <= num18))
				{
					num18 = num40;
					text = "Độ bền kéo";
				}
				if (!(num40 <= 1.0))
				{
					flag = false;
				}
				double num41 = ((num35 <= 0.0) ? 999.0 : (num17 / num35));
				SteelPipeTrussCheckItem steelPipeTrussCheckItem7 = new SteelPipeTrussCheckItem
				{
					Index = 2,
					Name = "Độ mảnh giới hạn thanh kéo",
					Symbol = "λmax (Kiểm tra λmax ≤ [λu])",
					Formula = "λmax = max(λx, λy) ≤ [λu]",
					Substitution = $"max({num15:F1}, {num16:F1}) = {num17:F1} ≤ [λu] = {num35:F0}",
					Demand = $"{num17:F1}",
					Capacity = $"[λu] = {num35:F0}",
					Unit = "—",
					Ratio = num41,
					State = ((num17 > num35) ? SteelPipeTrussCheckState.Fail : SteelPipeTrussCheckState.Pass),
					Clause = "TCVN 5575:2024 (Bảng 34)"
				};
				list2.Add(steelPipeTrussCheckItem7);
				if (num41 > num18)
				{
					num18 = num41;
					text = "Độ mảnh kéo";
				}
				if (!(num17 <= num35))
				{
					flag = false;
				}
				SteelPipeTrussCheckItem item = new SteelPipeTrussCheckItem
				{
					Index = 3,
					Name = "Ổn định tổng thể uốn dọc",
					Symbol = "σ (Kiểm tra uốn dọc)",
					Formula = "Miễn kiểm tra khi thanh chịu kéo đúng tâm",
					Substitution = "Thanh ống tròn chịu lực kéo đúng tâm (N > 0), không xảy ra uốn dọc.",
					Demand = "—",
					Capacity = "—",
					Unit = "—",
					Ratio = 0.0,
					State = SteelPipeTrussCheckState.NotRequired,
					Clause = "TCVN 5575:2024 (Mục 7.3)"
				};
				list2.Add(item);
				SteelPipeTrussCheckItem item2 = new SteelPipeTrussCheckItem
				{
					Index = 4,
					Name = "Ổn định cục bộ thành ống tròn",
					Symbol = "D/t (Kiểm tra ổn định vỏ)",
					Formula = "Miễn kiểm tra khi thanh chịu kéo đúng tâm",
					Substitution = "Không xuất hiện ứng suất nén trong tiết diện nên không xảy ra mất ổn định vỏ mỏng.",
					Demand = "—",
					Capacity = "—",
					Unit = "—",
					Ratio = 0.0,
					State = SteelPipeTrussCheckState.NotRequired,
					Clause = "TCVN 5575:2024 (Điều 7.3.10)"
				};
				list2.Add(item2);
				list.Add(new SteelPipeTrussCheckSummaryItem
				{
					Index = 1,
					Name = steelPipeTrussCheckItem6.Name,
					ValueText = $"σ = {num39:F2} MPa",
					LimitText = $"fyd·γc·γct = {num38:F2} MPa",
					Ratio = num40,
					State = steelPipeTrussCheckItem6.State,
					Note = ((num37 >= 1.0) ? "FS = N / (A·fyd·γc)" : $"Hệ số bóp bẹp đầu ống γct={num37:F2}")
				});
				list.Add(new SteelPipeTrussCheckSummaryItem
				{
					Index = 2,
					Name = steelPipeTrussCheckItem7.Name,
					ValueText = $"λmax = {num17:F1}",
					LimitText = $"[λu] = {num35:F0}",
					Ratio = num41,
					State = steelPipeTrussCheckItem7.State,
					Note = "TCVN 5575:2024 Bảng 34 (kéo)"
				});
				stringBuilder.AppendLine("-> TRẠNG THÁI: KÉO ĐÚNG TÂM (N > 0)");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder16 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(59, 4, stringBuilder2);
				handler.AppendLiteral("  + Kiểm tra độ bền kéo: σ = ");
				handler.AppendFormatted(num39, "F2");
				handler.AppendLiteral(" MPa <= [σ] = ");
				handler.AppendFormatted(num38, "F2");
				handler.AppendLiteral(" MPa => FS = ");
				handler.AppendFormatted(num40, "F2");
				handler.AppendLiteral(" (");
				handler.AppendFormatted((num40 > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
				handler.AppendLiteral(")");
				stringBuilder16.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder17 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(44, 3, stringBuilder2);
				handler.AppendLiteral("  + Kiểm tra độ mảnh: λmax = ");
				handler.AppendFormatted(num17, "F1");
				handler.AppendLiteral(" <= [λu] = ");
				handler.AppendFormatted(num35, "F0");
				handler.AppendLiteral(" => ");
				handler.AppendFormatted((num17 > num35) ? "KHÔNG ĐẠT" : "ĐẠT");
				stringBuilder17.AppendLine(ref handler);
			}
			SteelPipeTrussCalcStep item3 = new SteelPipeTrussCalcStep
			{
				Index = "1",
				Title = "Đặc trưng hình học tiết diện & Độ mảnh cấu kiện",
				Clause = "Mục 7.1 & Mục 7.4 TCVN 5575:2024",
				Formula = "A = π/4·(D² - d²);   I = π/64·(D⁴ - d⁴);   i = √(I/A);   λx = μx·L/i;   λy = μy·L/i;   λmax = max(λx, λy)",
				Substitution = $"Kích thước: Đường kính ngoài D = {num4:F1} mm, Chiều dày t = {num5:F1} mm, Đường kính trong d = {num6:F1} mm\nDiện tích: A = {num7:F2} cm²; Mô men quán tính: I = {num8:F1} cm⁴; Bán kính quán tính: i = {num9:F2} cm\nChiều dài tính toán: Lx = {num13:F2} m (μx={num11:F2}), Ly = {num14:F2} m (μy={num12:F2})\nĐộ mảnh: λx = {num15:F1}, λy = {num16:F1} → λmax = {num17:F1}",
				Evaluation = $"Độ mảnh lớn nhất: λmax = {num17:F1} ≤ Giới hạn [λu] = {steelPipeTrussCheckResult.LamLimit:F0}",
				State = ((num17 > steelPipeTrussCheckResult.LamLimit) ? SteelPipeTrussCheckState.Fail : SteelPipeTrussCheckState.Pass),
				Note = "Tiết diện ống tròn có tính đối xứng trục tuyệt đối (ix = iy = i) giúp chịu nén đồng đều mọi phương."
			};
			list3.Add(item3);
			SteelPipeTrussCalcStep item4 = new SteelPipeTrussCalcStep
			{
				Index = "2",
				Title = "Chỉ tiêu vật liệu thép & Cường độ tính toán",
				Clause = "Bảng 1, Bảng 3 & Bảng 4 TCVN 5575:2024",
				Formula = "fyd = fy / γm;   [f] = fyd · γc;   E = 206,000 MPa",
				Substitution = $"Mác thép: fy = {fyMpa:F1} MPa, fu = {input.FuMpa:F1} MPa\nHệ số độ tin cậy vật liệu: γm = {value:F2} → fyd = {fydMpa:F2} MPa\nHệ số điều kiện làm việc: γc = {num2:F2} → [f] = {num3:F2} MPa\nMô đun đàn hồi: E = {num:F0} MPa",
				Evaluation = $"Cường độ tính toán chịu nén/kéo giới hạn: [f] = {num3:F2} MPa",
				State = SteelPipeTrussCheckState.Pass,
				Note = "Cường độ tính toán fyd được xác định theo chiều dày thành ống t tiêu chuẩn."
			};
			list3.Add(item4);
			if (axialForceNKn <= 0.0)
			{
				if (!(axialForceNKn >= 0.0))
				{
					double num42 = Math.Abs(axialForceNKn);
					double num43 = num42 * 1000.0 / (num7 * 100.0);
					SteelPipeTrussCalcStep item5 = new SteelPipeTrussCalcStep
					{
						Index = "3",
						Title = "Kiểm tra độ bền chịu nén đúng tâm",
						Clause = "Điều 7.2.1 (Công thức 1) TCVN 5575:2024",
						Formula = "σ = |N| / An ≤ fyd · γc",
						Substitution = $"Lực nén tính toán: N = {axialForceNKn:F2} kN (|N| = {num42:F2} kN, Tổ hợp: {input.ComboName})\nDiện tích tiết diện: A = {num7:F2} cm²\nỨng suất nén thuần túy: σ = ({num42:F2} · 10³) / ({num7 * 100.0:F1}) = {num43:F2} MPa\nCường độ giới hạn: [f] = fyd · γc = {fydMpa:F2} · {num2:F2} = {num3:F2} MPa",
						Evaluation = $"Tỷ số ứng suất nén thuần túy: σ = {num43:F2} MPa ≤ [f] = {num3:F2} MPa (Ratio = {num43 / num3 * 100.0:F1}%) → {((num43 > num3) ? "KHÔNG ĐẠT" : "ĐẠT")}",
						State = ((num43 > num3) ? SteelPipeTrussCheckState.Fail : SteelPipeTrussCheckState.Pass),
						Note = "Kiểm tra độ bền nén tiết diện thực khi không xét uốn dọc."
					};
					list3.Add(item5);
					SteelPipeTrussCalcStep item6 = new SteelPipeTrussCalcStep
					{
						Index = "4",
						Title = "Kiểm tra ổn định tổng thể uốn dọc (Nén đúng tâm)",
						Clause = "Điều 7.3.1 & Phụ lục D (Bảng D.1) TCVN 5575:2024",
						Formula = "σstab = |N| / (φ · A) ≤ fyd · γc;   λ\u0304 = λmax · √(fyd / E)",
						Substitution = $"Độ mảnh quy ước: λ\u0304 = {num17:F1} · √({fydMpa:F1} / {num:F0}) = {steelPipeTrussCheckResult.LamBar:F3}\nĐường cong ổn định: {input.StabilityCurve} → Hệ số uốn dọc: φ = {steelPipeTrussCheckResult.Phi:F3}\nỨng suất uốn dọc: σstab = ({num42:F2} · 10³) / ({steelPipeTrussCheckResult.Phi:F3} · {num7 * 100.0:F1}) = {steelPipeTrussCheckResult.StressMpa:F2} MPa\nGiới hạn cho phép: [f] = fyd · γc = {fydMpa:F2} · {num2:F2} = {num3:F2} MPa",
						Evaluation = $"Tỷ số ổn định uốn dọc: σstab = {steelPipeTrussCheckResult.StressMpa:F2} MPa ≤ [f] = {num3:F2} MPa (FS = {steelPipeTrussCheckResult.FsRatio * 100.0:F1}%) → {((steelPipeTrussCheckResult.FsRatio > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT AN TOÀN")}",
						State = ((steelPipeTrussCheckResult.FsRatio > 1.0) ? SteelPipeTrussCheckState.Fail : SteelPipeTrussCheckState.Pass),
						Note = "Tiết diện ống tròn cán nóng hoặc hàn thường áp dụng đường cong ổn định b."
					};
					list3.Add(item6);
					SteelPipeTrussCalcStep item7 = new SteelPipeTrussCalcStep
					{
						Index = "5",
						Title = "Kiểm tra độ mảnh giới hạn thanh nén",
						Clause = "Điều 7.4.1 & Bảng 33 TCVN 5575:2024",
						Formula = "λmax = max(λx, λy) ≤ [λu]",
						Substitution = $"Độ mảnh phương x: λx = {num15:F1}\nĐộ mảnh phương y: λy = {num16:F1}\nĐộ mảnh lớn nhất: λmax = {num17:F1} ≤ Độ mảnh giới hạn [λu] = {steelPipeTrussCheckResult.LamLimit:F0}",
						Evaluation = $"Tỷ số độ mảnh: λmax = {num17:F1} ≤ [λu] = {steelPipeTrussCheckResult.LamLimit:F0} ({num17 / steelPipeTrussCheckResult.LamLimit * 100.0:F1}%) → {((num17 > steelPipeTrussCheckResult.LamLimit) ? "KHÔNG ĐẠT" : "ĐẠT AN TOÀN")}",
						State = ((num17 > steelPipeTrussCheckResult.LamLimit) ? SteelPipeTrussCheckState.Fail : SteelPipeTrussCheckState.Pass),
						Note = "Độ mảnh giới hạn thanh nén giàn [λu] = 180~200 theo quy định Bảng 33."
					};
					list3.Add(item7);
					SteelPipeTrussCalcStep item8 = new SteelPipeTrussCalcStep
					{
						Index = "6",
						Title = "Kiểm tra ổn định cục bộ thành vỏ ống tròn (D/t)",
						Clause = "Điều 7.3.11 (Công thức 39) & Điều 9.4.8 TCVN 5575:2024",
						Formula = "D / t ≤ [D/t] = min(90, 1.80 / √(fyd/E))",
						Substitution = $"Đường kính ngoài: D = {num4:F1} mm, Chiều dày thành: t = {num5:F1} mm\nTỷ số thực tế: D/t = {steelPipeTrussCheckResult.DtRatio:F2}\nTỷ số giới hạn: [D/t] = min(90, 1.80 / √({fydMpa:F1} / {num:F0})) = {steelPipeTrussCheckResult.DtLimit:F2}\nTỷ số kiểm tra: Ratio = {steelPipeTrussCheckResult.DtRatio / steelPipeTrussCheckResult.DtLimit:F2} ({steelPipeTrussCheckResult.DtRatio / steelPipeTrussCheckResult.DtLimit * 100.0:F1}%)",
						Evaluation = $"Tỷ số đường kính/dày: D/t = {steelPipeTrussCheckResult.DtRatio:F2} ≤ [D/t] = {steelPipeTrussCheckResult.DtLimit:F2} → {(steelPipeTrussCheckResult.IsLocalStable ? "ĐẠT - THỎA MÃN ỔN ĐỊNH CỤC BỘ VỎ TRỤ" : "KHÔNG ĐẠT - NGUY CƠ MẤT ỔN ĐỊNH VỎ MỎNG")}",
						State = ((!steelPipeTrussCheckResult.IsLocalStable) ? SteelPipeTrussCheckState.Fail : SteelPipeTrussCheckState.Pass),
						Note = "Khi D/t ≤ [D/t], vỏ trụ thành mỏng không bị oằn cục bộ trước khi đạt tới giới hạn chảy dẻo."
					};
					list3.Add(item8);
				}
			}
			else
			{
				SteelPipeTrussCalcStep item9 = new SteelPipeTrussCalcStep
				{
					Index = "3",
					Title = "Kiểm tra độ bền chịu kéo đúng tâm",
					Clause = "Điều 7.2.1 (Công thức 1) TCVN 5575:2024",
					Formula = "σ = N / An ≤ fyd · γc · γct",
					Substitution = $"Lực kéo tính toán: N = {axialForceNKn:F2} kN (Tổ hợp: {input.ComboName})\nDiện tích tiết diện thực: An ≈ A = {num7:F2} cm² = {num7 * 100.0:F1} mm²\nỨng suất kéo: σ = ({axialForceNKn:F2} · 10³) / ({num7 * 100.0:F1}) = {steelPipeTrussCheckResult.StressMpa:F2} MPa\nKhả năng chịu kéo giới hạn: [σ] = fyd · γc · γct = {fydMpa:F2} · {num2:F2} · {input.GammaCt:F2} = {steelPipeTrussCheckResult.StressLimitMpa:F2} MPa",
					Evaluation = $"Tỷ số ứng suất kéo: σ = {steelPipeTrussCheckResult.StressMpa:F2} MPa ≤ [σ] = {steelPipeTrussCheckResult.StressLimitMpa:F2} MPa (FS = {steelPipeTrussCheckResult.FsRatio * 100.0:F1}%) → {((steelPipeTrussCheckResult.FsRatio > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT AN TOÀN")}",
					State = ((steelPipeTrussCheckResult.FsRatio > 1.0) ? SteelPipeTrussCheckState.Fail : SteelPipeTrussCheckState.Pass),
					Note = ((input.GammaCt >= 1.0) ? "Liên kết hàn trực tiếp hoặc liên kết mặt bích không giảm yếu." : "Đầu ống bị bóp bẹp tại liên kết nút giàn (hệ số giảm γct).")
				};
				list3.Add(item9);
			}
			SteelPipeTrussCalcStep item10 = new SteelPipeTrussCalcStep
			{
				Index = (list3.Count + 1).ToString(),
				Title = "Đánh giá tổng thể & Kết luận khả năng chịu lực",
				Clause = "TCVN 5575:2024",
				Formula = "Max Ratio = max(FS_bền, FS_ổn_định, FS_độ_mảnh, FS_cục_bộ) ≤ 1.00",
				Substitution = $"Hệ số nguy hiểm nhất: {text} với Ratio = {num18:F2} ({num18 * 100.0:F1}%)\nTổng số tiêu chí kiểm toán: {list2.Count} điều kiện\nKết luận chung: {((!flag) ? "KẾT CẤU KHÔNG ĐẠT - CẦN TĂNG TIẾT DIỆN HOẶC GIẢM CHIỀU DÀI TÍNH TOÁN" : "KẾT CẤU ĐẠT YÊU CẦU CHỊU LỰC AN TOÀN")}",
				Evaluation = ((!flag) ? "KHÔNG ĐẠT YÊU CẦU" : "ĐẠT TIÊU CHUẨN TCVN 5575:2024"),
				State = ((!flag) ? SteelPipeTrussCheckState.Fail : SteelPipeTrussCheckState.Pass),
				Note = "Kết quả đã xét toàn bộ các hệ số tin cậy γm và hệ số điều kiện làm việc γc."
			};
			list3.Add(item10);
			stringBuilder10.AppendLine("================================================================================");
			stringBuilder10.AppendLine(" THUYẾT MINH TÍNH TOÁN KÉO / NÉN ĐÚNG TÂM THÉP ỐNG TRÒN — TCVN 5575:2024");
			stringBuilder2 = stringBuilder10;
			StringBuilder stringBuilder18 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(30, 3, stringBuilder2);
			handler.AppendLiteral(" Cấu kiện: ");
			handler.AppendFormatted(input.SectionName);
			handler.AppendLiteral(" | Thanh: ");
			handler.AppendFormatted(input.MemberLabel);
			handler.AppendLiteral(" | L = ");
			handler.AppendFormatted(num10, "F2");
			handler.AppendLiteral(" m");
			stringBuilder18.AppendLine(ref handler);
			stringBuilder10.AppendLine("================================================================================");
			stringBuilder10.AppendLine();
			foreach (SteelPipeTrussCalcStep item11 in list3)
			{
				stringBuilder2 = stringBuilder10;
				StringBuilder stringBuilder19 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(6, 3, stringBuilder2);
				handler.AppendLiteral("[");
				handler.AppendFormatted(item11.Index);
				handler.AppendLiteral("] ");
				handler.AppendFormatted(item11.Title);
				handler.AppendLiteral(" (");
				handler.AppendFormatted(item11.Clause);
				handler.AppendLiteral(")");
				stringBuilder19.AppendLine(ref handler);
				stringBuilder2 = stringBuilder10;
				StringBuilder stringBuilder20 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
				handler.AppendLiteral("  - Công thức : ");
				handler.AppendFormatted(item11.Formula);
				stringBuilder20.AppendLine(ref handler);
				stringBuilder2 = stringBuilder10;
				StringBuilder stringBuilder21 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
				handler.AppendLiteral("  - Tính toán : ");
				handler.AppendFormatted(item11.Substitution.Replace("\n", "\n                "));
				stringBuilder21.AppendLine(ref handler);
				stringBuilder2 = stringBuilder10;
				StringBuilder stringBuilder22 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(20, 2, stringBuilder2);
				handler.AppendLiteral("  - Đánh giá  : ");
				handler.AppendFormatted(item11.Evaluation);
				handler.AppendLiteral("  [");
				handler.AppendFormatted(item11.StateBadgeText);
				handler.AppendLiteral("]");
				stringBuilder22.AppendLine(ref handler);
				if (!string.IsNullOrWhiteSpace(item11.Note))
				{
					stringBuilder2 = stringBuilder10;
					StringBuilder stringBuilder23 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
					handler.AppendLiteral("  - Ghi chú   : ");
					handler.AppendFormatted(item11.Note);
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
			handler.AppendFormatted(num18 * 100.0, "F1");
			handler.AppendLiteral("%)");
			stringBuilder24.AppendLine(ref handler);
			steelPipeTrussCheckResult.OverallState = ((!flag) ? SteelPipeTrussCheckState.Fail : SteelPipeTrussCheckState.Pass);
			steelPipeTrussCheckResult.MaxRatio = Math.Round(num18, 2);
			steelPipeTrussCheckResult.MaxRatioCheckName = text;
			steelPipeTrussCheckResult.CheckItems = list;
			steelPipeTrussCheckResult.Checks = list2;
			steelPipeTrussCheckResult.ExplanationSteps = list3;
			steelPipeTrussCheckResult.FullExplanationText = stringBuilder10.ToString();
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder25 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(38, 3, stringBuilder2);
			handler.AppendLiteral("=> KẾT LUẬN CHUNG: ");
			handler.AppendFormatted(steelPipeTrussCheckResult.OverallText);
			handler.AppendLiteral(" (Max FS = ");
			handler.AppendFormatted(steelPipeTrussCheckResult.MaxRatio, "F2");
			handler.AppendLiteral(" tại [");
			handler.AppendFormatted(steelPipeTrussCheckResult.MaxRatioCheckName);
			handler.AppendLiteral("])");
			stringBuilder25.AppendLine(ref handler);
			steelPipeTrussCheckResult.DetailReport = stringBuilder.ToString();
			return steelPipeTrussCheckResult;
		}
		steelPipeTrussCheckResult.OverallState = SteelPipeTrussCheckState.Fail;
		steelPipeTrussCheckResult.MaxRatio = 999.0;
		steelPipeTrussCheckResult.MaxRatioCheckName = "Dữ liệu không hợp lệ (NaN hoặc kích thước <= 0)";
		steelPipeTrussCheckResult.DetailReport = "Lỗi: Dữ liệu đầu vào chứa giá trị không hợp lệ (NaN hoặc kích thước <= 0)";
		return steelPipeTrussCheckResult;
	}

	static SteelPipeTrussCalculator()
	{
		Nodes = new double[43]
		{
			0.4, 0.6, 0.8, 1.0, 1.2, 1.4, 1.6, 1.8, 2.0, 2.2,
			2.4, 2.6, 2.8, 3.0, 3.2, 3.4, 3.6, 3.8, 4.0, 4.2,
			4.4, 4.6, 4.8, 5.0, 5.2, 5.4, 5.6, 5.8, 6.0, 6.2,
			6.4, 6.6, 6.8, 7.0, 7.2, 7.4, 7.6, 7.8, 8.0, 8.5,
			9.0, 9.5, 10.0
		};
		by4MpqhecBp = new double[43]
		{
			1.0, 0.994, 0.981, 0.968, 0.953, 0.938, 0.92, 0.9, 0.877, 0.851,
			0.821, 0.786, 0.747, 0.704, 0.66, 0.616, 0.572, 0.531, 0.492, 0.456,
			0.423, 0.392, 0.365, 0.34, 0.317, 0.297, 0.278, 0.261, 0.245, 0.23,
			0.217, 0.205, 0.194, 0.184, 0.174, 0.165, 0.157, 0.15, 0.143, 0.127,
			0.114, 0.103, 0.093
		};
		i7cMpgf9GLP = new double[43]
		{
			1.0, 0.986, 0.967, 0.948, 0.927, 0.905, 0.881, 0.855, 0.826, 0.794,
			0.76, 0.723, 0.683, 0.643, 0.602, 0.562, 0.524, 0.487, 0.453, 0.422,
			0.393, 0.366, 0.341, 0.319, 0.299, 0.28, 0.263, 0.247, 0.233, 0.219,
			0.207, 0.196, 0.186, 0.176, 0.167, 0.159, 0.151, 0.144, 0.138, 0.123,
			0.11, 0.1, 0.09
		};
	}

	internal static bool ueNDZ1Qos2ixM98YE0OD()
	{
		return Lf6njOQonoyHY1NpFvgU == null;
	}
}
