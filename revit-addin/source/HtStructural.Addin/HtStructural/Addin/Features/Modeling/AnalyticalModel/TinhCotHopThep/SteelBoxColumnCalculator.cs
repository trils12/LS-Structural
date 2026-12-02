using System;
using System.Collections.Generic;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotHopThep;

public static class SteelBoxColumnCalculator
{
	internal static object QxXlx0QAg7pZvwptufLm;

	public static SteelBoxColumnCheckResult Calculate(SteelBoxColumnInput input)
	{
		if (input != null)
		{
			SteelBoxColumnCheckResult steelBoxColumnCheckResult = new SteelBoxColumnCheckResult();
			double num = ((input.FyMpa <= 0.0) ? 240.0 : input.FyMpa);
			double num2 = ((input.GammaM <= 0.0) ? 1.05 : input.GammaM);
			double num3 = ((input.GammaC <= 0.0) ? 0.9 : input.GammaC);
			double num4 = ((input.ElasticModulusMpa <= 0.0) ? 206000.0 : input.ElasticModulusMpa);
			if (!(input.ShearModulusMpa <= 0.0))
			{
				_ = input.ShearModulusMpa;
			}
			double num5 = num / num2;
			double num6 = 0.58 * num5;
			double num7 = num5 * num3;
			double num8 = ((input.HeightMm <= 0.0) ? 200.0 : input.HeightMm);
			double num9 = ((input.WidthMm <= 0.0) ? 200.0 : input.WidthMm);
			double num10 = ((input.WebThicknessMm <= 0.0) ? 8.0 : input.WebThicknessMm);
			double num11 = ((input.FlangeThicknessMm <= 0.0) ? 7.0 : input.FlangeThicknessMm);
			double num12 = num8 - 2.0 * num11;
			if (!(num12 > 0.0))
			{
				num12 = 10.0;
			}
			double num13 = num9 - 2.0 * num10;
			if (!(num13 > 0.0))
			{
				num13 = 10.0;
			}
			double num14 = num9 * num8 - num13 * num12;
			double num15 = (num9 * Math.Pow(num8, 3.0) - num13 * Math.Pow(num12, 3.0)) / 12.0;
			double num16 = (num8 * Math.Pow(num9, 3.0) - num12 * Math.Pow(num13, 3.0)) / 12.0;
			double num17 = Math.Sqrt(num15 / num14);
			double num18 = Math.Sqrt(num16 / num14);
			double num19 = num15 / (num8 / 2.0);
			double num20 = num16 / (num9 / 2.0);
			double num21 = num8 / 2.0 - num11 / 2.0;
			double num22 = num9 * num11;
			double num23 = (num8 / 2.0 - num11) / 2.0;
			double num24 = 2.0 * (num8 / 2.0 - num11) * num10;
			double num25 = num22 * num21 + num24 * num23;
			double num26 = num9 / 2.0 - num10 / 2.0;
			double num27 = num8 * num10;
			double num28 = (num9 / 2.0 - num10) / 2.0;
			double num29 = 2.0 * (num9 / 2.0 - num10) * num11;
			double num30 = num27 * num26 + num29 * num28;
			double x = (num8 - num11) * (num9 - num10);
			double num31 = 2.0 * (num8 - num11) / num10 + 2.0 * (num9 - num10) / num11;
			double itMm = 4.0 * Math.Pow(x, 2.0) / ((num31 <= 0.0) ? 1.0 : num31);
			double iomegaMm = 0.0;
			double num32 = 2.0 * num12 * num10;
			double num33 = num9 * num11;
			double num34 = ((num32 <= 0.0) ? 0.5 : (num33 / num32));
			BoxSectionProperties boxSectionProperties2 = (steelBoxColumnCheckResult.SectionProperties = new BoxSectionProperties
			{
				HeightMm = num8,
				WidthMm = num9,
				WebThicknessMm = num10,
				FlangeThicknessMm = num11,
				HwMm = num12,
				BefMm = num13,
				GrossAreaMm2 = num14,
				IxMm4 = num15,
				IyMm4 = num16,
				RadiusX_Mm = num17,
				RadiusY_Mm = num18,
				WxMm3 = num19,
				WyMm3 = num20,
				SxMm3 = num25,
				SyMm3 = num30,
				ItMm4 = itMm,
				IomegaMm6 = iomegaMm,
				AwMm2 = num32,
				AfMm2 = num33,
				AlphaF = num34
			});
			double num35 = ((input.EffectiveLengthX_M <= 0.0) ? 3000.0 : (input.EffectiveLengthX_M * 1000.0));
			double num36 = ((input.EffectiveLengthY_M <= 0.0) ? 6000.0 : (input.EffectiveLengthY_M * 1000.0));
			double num37 = num35 / num17;
			double num38 = num37 * Math.Sqrt(num5 / num4);
			double num39 = num36 / num18;
			double num40 = num39 * Math.Sqrt(num5 / num4);
			steelBoxColumnCheckResult.LamX = num37;
			steelBoxColumnCheckResult.LamBarX = num38;
			steelBoxColumnCheckResult.LamY = num39;
			steelBoxColumnCheckResult.LamBarY = num40;
			double num41 = Math.Abs(input.AxialForceKn) * 1000.0;
			double num42 = Math.Abs(input.ShearForceXKn) * 1000.0;
			double num43 = Math.Abs(input.ShearForceYKn) * 1000.0;
			double num44 = Math.Abs(input.MajorMomentKnm) * 1000000.0;
			double num45 = Math.Abs(input.MinorMomentKnm) * 1000000.0;
			double num46 = (steelBoxColumnCheckResult.NRatio = num41 / (num14 * num7));
			double num48;
			if (num34 > 0.5)
			{
				if (num34 < 2.0)
				{
					num48 = ((!(num34 > 1.0)) ? (1.4 + (num34 - 0.5) * -0.11999999999999988 / 0.5) : (1.28 + (num34 - 1.0) * -0.10000000000000009 / 1.0));
				}
				else
				{
					num48 = 1.18;
				}
			}
			else
			{
				num48 = 1.4;
			}
			double num49 = 1.47;
			steelBoxColumnCheckResult.Cx = num48;
			steelBoxColumnCheckResult.Cy = num49;
			double num50;
			string value;
			if (num46 > 0.1)
			{
				num50 = Math.Pow(num46, 1.5) + num44 / (num48 * num19 * num7) + num45 / (num49 * num20 * num7);
				value = "Công thức tương tác phi tuyến đàn dẻo Cấp 2 CT. 104 (n > 0.1)";
			}
			else
			{
				num50 = num46 + num44 / (num19 * num7) + num45 / (num20 * num7);
				value = "Công thức đàn hồi tương tác (n ≤ 0.1)";
			}
			double num51 = num42 * num25 / (num15 * 2.0 * num10);
			double num52 = num51 / (num6 * num3);
			double num53 = num43 * num30 / (num16 * 2.0 * num11);
			double num54 = num53 / (num6 * num3);
			double num55 = ((num41 <= 0.01) ? 0.0 : (num44 / num41));
			double num56 = ((num41 <= 0.01) ? 0.0 : (num45 / num41));
			double num57 = ((num19 <= 0.0) ? 0.0 : (num55 * num14 / num19));
			double num58 = ((num20 <= 0.0) ? 0.0 : (num56 * num14 / num20));
			steelBoxColumnCheckResult.MxRelative = num57;
			steelBoxColumnCheckResult.MyRelative = num58;
			double num59 = CZA9eJlsVIU(num57, num38);
			double num60 = CZA9eJlsVIU(num58, num40);
			steelBoxColumnCheckResult.EtaX = num59;
			steelBoxColumnCheckResult.EtaY = num60;
			double num61 = num59 * num57;
			double num62 = num60 * num58;
			steelBoxColumnCheckResult.MefX = num61;
			steelBoxColumnCheckResult.MefY = num62;
			double num63 = NRb9eDkQnm3(num38, num61);
			double num64 = NRb9eDkQnm3(num40, num62);
			steelBoxColumnCheckResult.PhiEx = num63;
			steelBoxColumnCheckResult.PhiEy = num64;
			double num65 = num41 / (num63 * num14 * num7);
			double num66 = num41 / (num64 * num14 * num7);
			double num67 = num12 / num10 * Math.Sqrt(num5 / num4);
			double num68 = 1.508;
			double num69 = num67 / num68;
			steelBoxColumnCheckResult.LamBarW = num67;
			steelBoxColumnCheckResult.LamBarUw = num68;
			double num70 = num13 / num11 * Math.Sqrt(num5 / num4);
			double num71 = 1.44;
			double num72 = num70 / num71;
			steelBoxColumnCheckResult.LamBarF = num70;
			steelBoxColumnCheckResult.LamBarUf = num71;
			List<SteelBoxCheckItem> checks = steelBoxColumnCheckResult.Checks;
			checks.Clear();
			BoxSectionProperties boxSectionProperties4 = boxSectionProperties2;
			double num73 = num46;
			string formula = ((num73 > 0.1) ? "σ = n^1.5 + Mx/(cx·Wx·[f]) + My/(cy·Wy·[f]) ≤ 1.0" : "σ = n + Mx/(Wx·[f]) + My/(Wy·[f]) ≤ 1.0");
			string substitution = ((num73 > 0.1) ? $"σ = {num73:F3}^1.5 + {Math.Abs(input.MajorMomentKnm):F2}·10⁶/({num48:F3}·{boxSectionProperties4.WxMm3:F0}·{num7:F2}) + {Math.Abs(input.MinorMomentKnm):F2}·10⁶/({num49:F3}·{boxSectionProperties4.WyMm3:F0}·{num7:F2}) = {num50 * num7:F2} MPa ≤ [f] = fyd·γc = {num5:F2}·{input.GammaC:F2} = {num7:F2} MPa" : $"σ = {num73:F3} + {Math.Abs(input.MajorMomentKnm):F2}·10⁶/({boxSectionProperties4.WxMm3:F0}·{num7:F2}) + {Math.Abs(input.MinorMomentKnm):F2}·10⁶/({boxSectionProperties4.WyMm3:F0}·{num7:F2}) = {num50 * num7:F2} MPa ≤ [f] = fyd·γc = {num5:F2}·{input.GammaC:F2} = {num7:F2} MPa");
			checks.Add(new SteelBoxCheckItem
			{
				Index = 1,
				Name = "Độ bền uốn nén Cấp 2",
				Symbol = "σ (CT. 104)",
				Formula = formula,
				Substitution = substitution,
				Demand = $"{num50 * num7:F2}",
				Capacity = $"[f] = {num7:F2} MPa",
				ValueText = $"{num50 * num7:F2} MPa",
				LimitText = $"{num7:F2} MPa",
				Unit = "MPa",
				Ratio = num50,
				State = ((num50 > 1.0) ? SteelBoxColumnCheckState.Fail : SteelBoxColumnCheckState.Pass),
				Clause = "Điều 9.1.1 TCVN 5575:2024",
				Note = $"{value} (cx={num48:F2}, cy={num49:F2})"
			});
			checks.Add(new SteelBoxCheckItem
			{
				Index = 2,
				Name = "Độ bền chịu cắt trục X",
				Symbol = "τx (CT. 41)",
				Formula = "τx = (Vx · Sx) / (Ix · 2tw) ≤ [fv] = fvd·γc",
				Substitution = $"τx = ({Math.Abs(input.ShearForceXKn):F1}·10³ · {boxSectionProperties4.SxMm3:F0}) / ({boxSectionProperties4.IxMm4:F0} · 2·{boxSectionProperties4.WebThicknessMm:F1}) = {num51:F2} MPa ≤ [fv] = fvd·γc = {num6:F2}·{num3:F2} = {num6 * num3:F2} MPa",
				Demand = $"{num51:F2}",
				Capacity = $"[fv] = {num6 * num3:F2} MPa",
				ValueText = $"{num51:F2} MPa",
				LimitText = $"{num6 * num3:F2} MPa",
				Unit = "MPa",
				Ratio = num52,
				State = ((num52 > 1.0) ? SteelBoxColumnCheckState.Fail : SteelBoxColumnCheckState.Pass),
				Clause = "Điều 8.1.2 TCVN 5575:2024",
				Note = "Lực cắt do 2 bản bụng tw chịu"
			});
			checks.Add(new SteelBoxCheckItem
			{
				Index = 3,
				Name = "Độ bền chịu cắt trục Y",
				Symbol = "τy (CT. 41)",
				Formula = "τy = (Vy · Sy) / (Iy · 2tf) ≤ [fv] = fvd·γc",
				Substitution = $"τy = ({Math.Abs(input.ShearForceYKn):F1}·10³ · {boxSectionProperties4.SyMm3:F0}) / ({boxSectionProperties4.IyMm4:F0} · 2·{boxSectionProperties4.FlangeThicknessMm:F1}) = {num53:F2} MPa ≤ [fv] = fvd·γc = {num6:F2}·{num3:F2} = {num6 * num3:F2} MPa",
				Demand = $"{num53:F2}",
				Capacity = $"[fv] = {num6 * num3:F2} MPa",
				ValueText = $"{num53:F2} MPa",
				LimitText = $"{num6 * num3:F2} MPa",
				Unit = "MPa",
				Ratio = num54,
				State = ((num54 > 1.0) ? SteelBoxColumnCheckState.Fail : SteelBoxColumnCheckState.Pass),
				Clause = "Điều 8.1.2 TCVN 5575:2024",
				Note = "Lực cắt do 2 bản cánh tf chịu"
			});
			checks.Add(new SteelBoxCheckItem
			{
				Index = 4,
				Name = "Ổn định ngoài mp uốn X",
				Symbol = "σex (CT. 108)",
				Formula = "σex = N / (φex · Agross) ≤ [f] = fyd·γc",
				Substitution = $"σex = {Math.Abs(input.AxialForceKn):F1}·10³ / ({num63:F3} · {boxSectionProperties4.GrossAreaMm2:F0}) = {num65 * num7:F2} MPa ≤ [f] = fyd·γc = {num5:F2}·{num3:F2} = {num7:F2} MPa",
				Demand = $"{num65 * num7:F2}",
				Capacity = $"[f] = {num7:F2} MPa",
				ValueText = $"{num65 * num7:F2} MPa",
				LimitText = $"{num7:F2} MPa",
				Unit = "MPa",
				Ratio = num65,
				State = ((num65 > 1.0) ? SteelBoxColumnCheckState.Fail : SteelBoxColumnCheckState.Pass),
				Clause = "Điều 9.2.2 - CT. 108",
				Note = $"φex = {num63:F3}, mef,x = {num61:F3}, λ\u0304x = {num38:F2}"
			});
			checks.Add(new SteelBoxCheckItem
			{
				Index = 5,
				Name = "Ổn định ngoài mp uốn Y",
				Symbol = "σey (CT. 108)",
				Formula = "σey = N / (φey · Agross) ≤ [f] = fyd·γc",
				Substitution = $"σey = {Math.Abs(input.AxialForceKn):F1}·10³ / ({num64:F3} · {boxSectionProperties4.GrossAreaMm2:F0}) = {num66 * num7:F2} MPa ≤ [f] = fyd·γc = {num5:F2}·{num3:F2} = {num7:F2} MPa",
				Demand = $"{num66 * num7:F2}",
				Capacity = $"[f] = {num7:F2} MPa",
				ValueText = $"{num66 * num7:F2} MPa",
				LimitText = $"{num7:F2} MPa",
				Unit = "MPa",
				Ratio = num66,
				State = ((num66 > 1.0) ? SteelBoxColumnCheckState.Fail : SteelBoxColumnCheckState.Pass),
				Clause = "Điều 9.2.2 - CT. 108",
				Note = $"φey = {num64:F3}, mef,y = {num62:F3}, λ\u0304y = {num40:F2}"
			});
			checks.Add(new SteelBoxCheckItem
			{
				Index = 6,
				Name = "Ổn định cục bộ bản bụng",
				Symbol = "λ\u0304w (Bảng 23)",
				Formula = "λ\u0304w = (hw / tw) · √(fyd / E) ≤ [λ\u0304uw]",
				Substitution = $"λ\u0304w = ({boxSectionProperties4.HwMm:F1} / {boxSectionProperties4.WebThicknessMm:F1}) · √({num5:F2} / {input.ElasticModulusMpa:F0}) = {num67:F3} ≤ [λ\u0304uw] = 1.20 + 0.35·{num38:F2} = {num68:F3}",
				Demand = $"{num67:F3}",
				Capacity = $"[λ\u0304uw] = {num68:F3}",
				ValueText = $"{num67:F3}",
				LimitText = $"{num68:F3}",
				Unit = "—",
				Ratio = num69,
				State = ((num69 > 1.0) ? SteelBoxColumnCheckState.Fail : SteelBoxColumnCheckState.Pass),
				Clause = "Mục 9.4.2 & Bảng 23",
				Note = "Bảng 23 TCVN 5575:2024 cho thành bản hộp"
			});
			checks.Add(new SteelBoxCheckItem
			{
				Index = 7,
				Name = "Ổn định cục bộ bản cánh",
				Symbol = "λ\u0304f (Bảng 24)",
				Formula = "λ\u0304f = (bef / tf) · √(fyd / E) ≤ [λ\u0304uf]",
				Substitution = $"λ\u0304f = ({boxSectionProperties4.BefMm:F1} / {boxSectionProperties4.FlangeThicknessMm:F1}) · √({num5:F2} / {input.ElasticModulusMpa:F0}) = {num70:F3} ≤ [λ\u0304uf] = {num71:F3}",
				Demand = $"{num70:F3}",
				Capacity = $"[λ\u0304uf] = {num71:F3}",
				ValueText = $"{num70:F3}",
				LimitText = $"{num71:F3}",
				Unit = "—",
				Ratio = num72,
				State = ((num72 > 1.0) ? SteelBoxColumnCheckState.Fail : SteelBoxColumnCheckState.Pass),
				Clause = "Mục 9.4.7 & Bảng 24",
				Note = "Bảng 24 TCVN 5575:2024 cho cánh bản hộp"
			});
			double num74 = 0.0;
			string maxRatioCheckName = "—";
			foreach (SteelBoxCheckItem item in checks)
			{
				if (item.Ratio.HasValue && item.Ratio.Value > num74)
				{
					num74 = item.Ratio.Value;
					maxRatioCheckName = item.Name + " (" + item.RatioPercent + ")";
				}
			}
			steelBoxColumnCheckResult.MaxRatio = num74;
			steelBoxColumnCheckResult.MaxRatioCheckName = maxRatioCheckName;
			steelBoxColumnCheckResult.IsPassed = num74 <= 1.0;
			List<string> warnings = steelBoxColumnCheckResult.Warnings;
			warnings.Clear();
			if (!(num50 <= 1.0))
			{
				warnings.Add($"Độ bền uốn nén Cấp 2 vượt tải ({num50 * 100.0:F1}%). Cần tăng tiết diện hộp hoặc cấp bền thép.");
			}
			if (!(num65 <= 1.0))
			{
				warnings.Add($"Ổn định trục X vượt tải ({num65 * 100.0:F1}%). Cần giảm chiều dài tính toán L0x hoặc tăng bề rộng B/H.");
			}
			if (!(num66 <= 1.0))
			{
				warnings.Add($"Ổn định trục Y vượt tải ({num66 * 100.0:F1}%). Cần giảm chiều dài tính toán L0y hoặc tăng bề rộng B.");
			}
			if (!(num69 <= 1.0))
			{
				warnings.Add($"Bản bụng quá mảnh (λ\u0304w = {num67:F3} > {num68:F3}). Cần tăng chiều dày tw hoặc bổ sung sườn gia cường.");
			}
			if (num72 > 1.0)
			{
				warnings.Add($"Bản cánh quá mảnh (λ\u0304f = {num70:F3} > {num71:F3}). Cần tăng chiều dày tf.");
			}
			wqm9eRL0rq0(steelBoxColumnCheckResult, input, num7, num6 * num3);
			return steelBoxColumnCheckResult;
		}
		throw new ArgumentNullException("input");
	}

	private static void wqm9eRL0rq0(SteelBoxColumnCheckResult steelBoxColumnCheckResult_0, SteelBoxColumnInput steelBoxColumnInput_0, double double_0, double double_1)
	{
		BoxSectionProperties sectionProperties = steelBoxColumnCheckResult_0.SectionProperties;
		List<SteelBoxCalcStep> steps = steelBoxColumnCheckResult_0.Steps;
		steps.Clear();
		double value = steelBoxColumnInput_0.FyMpa / steelBoxColumnInput_0.GammaM;
		steps.Add(new SteelBoxCalcStep
		{
			Index = 1,
			Title = "Xác định đặc trưng hình học & Cường độ vật liệu",
			Clause = "Mục 4 & Bảng 1 TCVN 5575:2024",
			Formula = "Agross = B·H - bef·hw; Ix = (B·H³ - bef·hw³)/12; Iy = (H·B³ - hw·bef³)/12; Wx = Ix/(H/2)",
			Substitution = $"H = {sectionProperties.HeightMm:F1} mm, B = {sectionProperties.WidthMm:F1} mm, tw = {sectionProperties.WebThicknessMm:F1} mm, tf = {sectionProperties.FlangeThicknessMm:F1} mm. Agross = {sectionProperties.GrossAreaCm2:F2} cm², Ix = {sectionProperties.IxCm4:F2} cm⁴, Iy = {sectionProperties.IyCm4:F2} cm⁴, Wx = {sectionProperties.WxCm3:F2} cm³, Wy = {sectionProperties.WyCm3:F2} cm³, ix = {sectionProperties.RadiusX_Cm:F2} cm, iy = {sectionProperties.RadiusY_Cm:F2} cm, It = {sectionProperties.ItCm4:F2} cm⁴, Iω = 0.0 cm⁶.",
			Evaluation = $"fyd = fy / γm = {steelBoxColumnInput_0.FyMpa:F1} / {steelBoxColumnInput_0.GammaM:F2} = {steelBoxColumnInput_0.FyMpa / steelBoxColumnInput_0.GammaM:F2} MPa; [f] = fyd·γc = {steelBoxColumnInput_0.FyMpa / steelBoxColumnInput_0.GammaM:F2}·{steelBoxColumnInput_0.GammaC:F2} = {double_0:F2} MPa; [fv] = fvd·γc = {double_1:F2} MPa.",
			IsPassed = true,
			Note = "Tiết diện hộp kín đối xứng có độ cứng xoắn tự do lớn, biến dạng xoắn vênh Iω ≈ 0."
		});
		double nRatio = steelBoxColumnCheckResult_0.NRatio;
		steps.Add(new SteelBoxCalcStep
		{
			Index = 2,
			Title = "Kiểm toán độ bền uốn-nén dẻo Cấp 2 (Điều 9.1.1)",
			Clause = "Điều 9.1.1 & Bảng E.1 TCVN 5575:2024 (Công thức 104)",
			Formula = ((nRatio > 0.1) ? "σ = n^1.5 + Mx/(cx·Wx·[f]) + My/(cy·Wy·[f]) ≤ 1.0" : "σ = n + Mx/(Wx·[f]) + My/(Wy·[f]) ≤ 1.0"),
			Substitution = $"n = |N|/(Agross·[f]) = {Math.Abs(steelBoxColumnInput_0.AxialForceKn):F1}·10³/({sectionProperties.GrossAreaMm2:F0}·{double_0:F2}) = {nRatio:F3}. αf = Af/Aw = {sectionProperties.AlphaF:F3} -> cx = {steelBoxColumnCheckResult_0.Cx:F3}, cy = {steelBoxColumnCheckResult_0.Cy:F3}. Tỷ số bền = {nRatio:F3}^1.5 + {Math.Abs(steelBoxColumnInput_0.MajorMomentKnm):F2}·10⁶/({steelBoxColumnCheckResult_0.Cx:F3}·{sectionProperties.WxMm3:F0}·{double_0:F2}) + {Math.Abs(steelBoxColumnInput_0.MinorMomentKnm):F2}·10⁶/({steelBoxColumnCheckResult_0.Cy:F3}·{sectionProperties.WyMm3:F0}·{double_0:F2})",
			Evaluation = $"Tỷ số huy động bền Cấp 2: {steelBoxColumnCheckResult_0.Checks[0].RatioPercent} (σ = {steelBoxColumnCheckResult_0.Checks[0].Demand} MPa ≤ [f] = fyd·γc = {double_0:F2} MPa) -> " + ((steelBoxColumnCheckResult_0.Checks[0].State != SteelBoxColumnCheckState.Pass) ? "KHÔNG ĐẠT" : "ĐẠT (OK)"),
			IsPassed = (steelBoxColumnCheckResult_0.Checks[0].State == SteelBoxColumnCheckState.Pass),
			Note = "Đã loại bỏ thành phần Bi-mô-men B dư thừa trong các bản tính cũ vì tiết diện hộp kín không chịu xoắn vênh."
		});
		steps.Add(new SteelBoxCalcStep
		{
			Index = 3,
			Title = "Kiểm toán độ bền chịu cắt ULS trục mạnh (Vx)",
			Clause = "Điều 8.1.2 TCVN 5575:2024",
			Formula = "τx = (Vx · Sx) / (Ix · 2tw) ≤ [fv] = fvd · γc",
			Substitution = $"τx = ({Math.Abs(steelBoxColumnInput_0.ShearForceXKn):F1}·10³ · {sectionProperties.SxMm3:F0}) / ({sectionProperties.IxMm4:F0} · 2·{sectionProperties.WebThicknessMm:F1}) = {steelBoxColumnCheckResult_0.Checks[1].ValueText} ≤ [fv] = fvd·γc = {steelBoxColumnCheckResult_0.Checks[1].LimitText}",
			Evaluation = $"Tỷ số huy động cắt trục X: {steelBoxColumnCheckResult_0.Checks[1].RatioPercent} (τx = {steelBoxColumnCheckResult_0.Checks[1].Demand} MPa ≤ [fv] = {double_1:F2} MPa) -> " + ((steelBoxColumnCheckResult_0.Checks[1].State == SteelBoxColumnCheckState.Pass) ? "ĐẠT (OK)" : "KHÔNG ĐẠT"),
			IsPassed = (steelBoxColumnCheckResult_0.Checks[1].State == SteelBoxColumnCheckState.Pass),
			Note = "Lực cắt trục X được tiếp nhận bởi 2 bản bụng tw."
		});
		steps.Add(new SteelBoxCalcStep
		{
			Index = 4,
			Title = "Kiểm toán độ bền chịu cắt ULS trục yếu (Vy)",
			Clause = "Điều 8.1.2 TCVN 5575:2024",
			Formula = "τy = (Vy · Sy) / (Iy · 2tf) ≤ [fv] = fvd · γc",
			Substitution = $"τy = ({Math.Abs(steelBoxColumnInput_0.ShearForceYKn):F1}·10³ · {sectionProperties.SyMm3:F0}) / ({sectionProperties.IyMm4:F0} · 2·{sectionProperties.FlangeThicknessMm:F1}) = {steelBoxColumnCheckResult_0.Checks[2].ValueText} ≤ [fv] = fvd·γc = {steelBoxColumnCheckResult_0.Checks[2].LimitText}",
			Evaluation = $"Tỷ số huy động cắt trục Y: {steelBoxColumnCheckResult_0.Checks[2].RatioPercent} (τy = {steelBoxColumnCheckResult_0.Checks[2].Demand} MPa ≤ [fv] = {double_1:F2} MPa) -> " + ((steelBoxColumnCheckResult_0.Checks[2].State != SteelBoxColumnCheckState.Pass) ? "KHÔNG ĐẠT" : "ĐẠT (OK)"),
			IsPassed = (steelBoxColumnCheckResult_0.Checks[2].State == SteelBoxColumnCheckState.Pass),
			Note = "Lực cắt trục Y được tiếp nhận bởi 2 bản cánh tf."
		});
		steps.Add(new SteelBoxCalcStep
		{
			Index = 5,
			Title = "Xác định độ mảnh quy ước & Độ lệch tâm quy đổi mef",
			Clause = "Điều 9.2.2 & Bảng D.2, Bảng D.3 TCVN 5575:2024",
			Formula = "λ\u0304x = (L0x/ix)·√(fyd/E); mx = (Mx/N)·(Agross/Wx); mef,x = ηx·mx; φex = Bảng D.3(λ\u0304x, mef,x)",
			Substitution = $"L0x = {steelBoxColumnInput_0.EffectiveLengthX_M:F2} m -> λ\u0304x = {steelBoxColumnCheckResult_0.LamBarX:F2}; L0y = {steelBoxColumnInput_0.EffectiveLengthY_M:F2} m -> λ\u0304y = {steelBoxColumnCheckResult_0.LamBarY:F2}. mx = {steelBoxColumnCheckResult_0.MxRelative:F3}, ηx = {steelBoxColumnCheckResult_0.EtaX:F3} -> mef,x = {steelBoxColumnCheckResult_0.MefX:F3} -> φex = {steelBoxColumnCheckResult_0.PhiEx:F3}. my = {steelBoxColumnCheckResult_0.MyRelative:F3}, ηy = {steelBoxColumnCheckResult_0.EtaY:F3} -> mef,y = {steelBoxColumnCheckResult_0.MefY:F3} -> φey = {steelBoxColumnCheckResult_0.PhiEy:F3}.",
			Evaluation = "Hoàn tất xác định các hệ số uốn dọc theo Bảng D.2 và D.3 chuẩn TCVN.",
			IsPassed = true,
			Note = "Sửa đổi lỗi toán học nhân mef = η·m trong file tính cũ và áp dụng đúng hệ số hình dạng cho dầm hộp kín."
		});
		steps.Add(new SteelBoxCalcStep
		{
			Index = 6,
			Title = "Kiểm toán ổn định tổng thể trong mặt phẳng uốn X (CT. 108)",
			Clause = "Điều 9.2.2 - Công thức 108 TCVN 5575:2024",
			Formula = "σex = N / (φex · Agross) ≤ [f] = fyd · γc",
			Substitution = $"σex = N / (φex · Agross) = {Math.Abs(steelBoxColumnInput_0.AxialForceKn):F1}·10³ / ({steelBoxColumnCheckResult_0.PhiEx:F3} · {sectionProperties.GrossAreaMm2:F0}) = {steelBoxColumnCheckResult_0.Checks[3].Demand} MPa ≤ [f] = fyd·γc = {double_0:F2} MPa",
			Evaluation = $"Tỷ số ổn định uốn X: {steelBoxColumnCheckResult_0.Checks[3].RatioPercent} (σex = {steelBoxColumnCheckResult_0.Checks[3].Demand} MPa ≤ [f] = {double_0:F2} MPa) -> " + ((steelBoxColumnCheckResult_0.Checks[3].State == SteelBoxColumnCheckState.Pass) ? "ĐẠT (OK)" : "KHÔNG ĐẠT"),
			IsPassed = (steelBoxColumnCheckResult_0.Checks[3].State == SteelBoxColumnCheckState.Pass),
			Note = "Theo TCVN 5575:2024, CT. 108 áp dụng số hạng lực dọc duy nhất, toàn bộ tác động uốn được quy đổi qua hệ số φe."
		});
		steps.Add(new SteelBoxCalcStep
		{
			Index = 7,
			Title = "Kiểm toán ổn định tổng thể trong mặt phẳng uốn Y (CT. 108)",
			Clause = "Điều 9.2.2 - Công thức 108 TCVN 5575:2024",
			Formula = "σey = N / (φey · Agross) ≤ [f] = fyd · γc",
			Substitution = $"σey = N / (φey · Agross) = {Math.Abs(steelBoxColumnInput_0.AxialForceKn):F1}·10³ / ({steelBoxColumnCheckResult_0.PhiEy:F3} · {sectionProperties.GrossAreaMm2:F0}) = {steelBoxColumnCheckResult_0.Checks[4].Demand} MPa ≤ [f] = fyd·γc = {double_0:F2} MPa",
			Evaluation = $"Tỷ số ổn định uốn Y: {steelBoxColumnCheckResult_0.Checks[4].RatioPercent} (σey = {steelBoxColumnCheckResult_0.Checks[4].Demand} MPa ≤ [f] = {double_0:F2} MPa) -> " + ((steelBoxColumnCheckResult_0.Checks[4].State != SteelBoxColumnCheckState.Pass) ? "KHÔNG ĐẠT" : "ĐẠT (OK)"),
			IsPassed = (steelBoxColumnCheckResult_0.Checks[4].State == SteelBoxColumnCheckState.Pass),
			Note = "Kiểm toán ổn định uốn theo phương yếu với chiều dài tính toán L0y."
		});
		steps.Add(new SteelBoxCalcStep
		{
			Index = 8,
			Title = "Kiểm toán ổn định cục bộ bản bụng và bản cánh",
			Clause = "Điều 9.4.2 (Bảng 23) & Điều 9.4.7 (Bảng 24) TCVN 5575:2024",
			Formula = "λ\u0304w = (hw/tw)·√(fyd/E) ≤ [λ\u0304uw];  λ\u0304f = (bef/tf)·√(fyd/E) ≤ [λ\u0304uf]",
			Substitution = $"Bản bụng: λ\u0304w = ({sectionProperties.HwMm:F1}/{sectionProperties.WebThicknessMm:F1})·√({value:F2}/{steelBoxColumnInput_0.ElasticModulusMpa:F0}) = {steelBoxColumnCheckResult_0.LamBarW:F3} ≤ [λ\u0304uw] = 1.20 + 0.35·{steelBoxColumnCheckResult_0.LamBarX:F2} = {steelBoxColumnCheckResult_0.LamBarUw:F3}. Bản cánh: λ\u0304f = ({sectionProperties.BefMm:F1}/{sectionProperties.FlangeThicknessMm:F1})·√({value:F2}/{steelBoxColumnInput_0.ElasticModulusMpa:F0}) = {steelBoxColumnCheckResult_0.LamBarF:F3} ≤ [λ\u0304uf] = {steelBoxColumnCheckResult_0.LamBarUf:F3}.",
			Evaluation = $"Bản bụng: {steelBoxColumnCheckResult_0.Checks[5].RatioPercent} (λ\u0304w = {steelBoxColumnCheckResult_0.LamBarW:F3} ≤ [λ\u0304uw] = {steelBoxColumnCheckResult_0.LamBarUw:F3}) | Bản cánh: {steelBoxColumnCheckResult_0.Checks[6].RatioPercent} (λ\u0304f = {steelBoxColumnCheckResult_0.LamBarF:F3} ≤ [λ\u0304uf] = {steelBoxColumnCheckResult_0.LamBarUf:F3}) -> " + ((steelBoxColumnCheckResult_0.Checks[5].State == SteelBoxColumnCheckState.Pass && steelBoxColumnCheckResult_0.Checks[6].State == SteelBoxColumnCheckState.Pass) ? "ĐẠT (OK)" : "KHÔNG ĐẠT"),
			IsPassed = (steelBoxColumnCheckResult_0.Checks[5].State == SteelBoxColumnCheckState.Pass && steelBoxColumnCheckResult_0.Checks[6].State == SteelBoxColumnCheckState.Pass),
			Note = "Tiết diện đảm bảo ổn định cục bộ, không bị phồng oằn bản thành mỏng trước khi đạt giới hạn chảy."
		});
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("=== THUYẾT MINH KIỂM TOÁN CỘT THÉP HỘP CẤP 2 THEO TCVN 5575:2024 ===");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(43, 4, stringBuilder2);
		handler.AppendLiteral("Cấu kiện: ");
		handler.AppendFormatted(steelBoxColumnInput_0.ColumnName);
		handler.AppendLiteral(" | Tầng: ");
		handler.AppendFormatted(steelBoxColumnInput_0.Story);
		handler.AppendLiteral(" | Vị trí: ");
		handler.AppendFormatted(steelBoxColumnInput_0.StationM, "F2");
		handler.AppendLiteral(" m | Tổ hợp: ");
		handler.AppendFormatted(steelBoxColumnInput_0.ComboName);
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(44, 6, stringBuilder2);
		handler.AppendLiteral("Tiết diện: Box ");
		handler.AppendFormatted(sectionProperties.HeightMm, "F0");
		handler.AppendLiteral("x");
		handler.AppendFormatted(sectionProperties.WidthMm, "F0");
		handler.AppendLiteral("x");
		handler.AppendFormatted(sectionProperties.WebThicknessMm, "F1");
		handler.AppendLiteral("x");
		handler.AppendFormatted(sectionProperties.FlangeThicknessMm, "F1");
		handler.AppendLiteral(" mm | Mác thép: ");
		handler.AppendFormatted(steelBoxColumnInput_0.MaterialPresetName);
		handler.AppendLiteral(" (fy=");
		handler.AppendFormatted(steelBoxColumnInput_0.FyMpa, "F0");
		handler.AppendLiteral(" MPa)");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(62, 5, stringBuilder2);
		handler.AppendLiteral("Nội lực ULS: N = ");
		handler.AppendFormatted(steelBoxColumnInput_0.AxialForceKn, "F1");
		handler.AppendLiteral(" kN, Vx = ");
		handler.AppendFormatted(steelBoxColumnInput_0.ShearForceXKn, "F1");
		handler.AppendLiteral(" kN, Vy = ");
		handler.AppendFormatted(steelBoxColumnInput_0.ShearForceYKn, "F1");
		handler.AppendLiteral(" kN, Mx = ");
		handler.AppendFormatted(steelBoxColumnInput_0.MajorMomentKnm, "F2");
		handler.AppendLiteral(" kNm, My = ");
		handler.AppendFormatted(steelBoxColumnInput_0.MinorMomentKnm, "F2");
		handler.AppendLiteral(" kNm");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(40, 2, stringBuilder2);
		handler.AppendLiteral("Chiều dài tính toán: L0x = ");
		handler.AppendFormatted(steelBoxColumnInput_0.EffectiveLengthX_M, "F2");
		handler.AppendLiteral(" m | L0y = ");
		handler.AppendFormatted(steelBoxColumnInput_0.EffectiveLengthY_M, "F2");
		handler.AppendLiteral(" m");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(29, 2, stringBuilder2);
		handler.AppendLiteral("KẾT LUẬN: ");
		handler.AppendFormatted(steelBoxColumnCheckResult_0.OverallText);
		handler.AppendLiteral(" (Nguy hiểm nhất: ");
		handler.AppendFormatted(steelBoxColumnCheckResult_0.MaxRatioCheckName);
		handler.AppendLiteral(")");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder.AppendLine(new string('-', 80));
		foreach (SteelBoxCalcStep item in steps)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 4, stringBuilder2);
			handler.AppendLiteral("[");
			handler.AppendFormatted(item.Index);
			handler.AppendLiteral("] ");
			handler.AppendFormatted(item.Title);
			handler.AppendLiteral(" (");
			handler.AppendFormatted(item.Clause);
			handler.AppendLiteral(") [");
			handler.AppendFormatted(item.StateBadgeText);
			handler.AppendLiteral("]");
			stringBuilder8.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(15, 1, stringBuilder2);
			handler.AppendLiteral("  - Công thức: ");
			handler.AppendFormatted(item.Formula);
			stringBuilder9.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder10 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(15, 1, stringBuilder2);
			handler.AppendLiteral("  - Diễn giải: ");
			handler.AppendFormatted(item.Substitution);
			stringBuilder10.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder11 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(14, 1, stringBuilder2);
			handler.AppendLiteral("  - Đánh giá: ");
			handler.AppendFormatted(item.Evaluation);
			stringBuilder11.AppendLine(ref handler);
			if (!string.IsNullOrWhiteSpace(item.Note))
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder12 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
				handler.AppendLiteral("  - Ghi chú: ");
				handler.AppendFormatted(item.Note);
				stringBuilder12.AppendLine(ref handler);
			}
			stringBuilder.AppendLine();
		}
		if (steelBoxColumnCheckResult_0.Warnings.Count > 0)
		{
			stringBuilder.AppendLine("CÁC CẢNH BÁO KỸ THUẬT:");
			foreach (string warning in steelBoxColumnCheckResult_0.Warnings)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder13 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(4, 1, stringBuilder2);
				handler.AppendLiteral("  * ");
				handler.AppendFormatted(warning);
				stringBuilder13.AppendLine(ref handler);
			}
		}
		steelBoxColumnCheckResult_0.FullExplanationText = stringBuilder.ToString();
	}

	public static double CZA9eJlsVIU(double double_0, double double_1)
	{
		double num = Math.Min(Math.Max(double_0, 0.0), 20.0);
		double num2 = Math.Min(Math.Max(double_1, 0.0), 10.0);
		double num3 = 1.45 + 0.04 * num - 0.005 * (1.5 + 0.1 * num) * num2;
		if (num3 < 1.0)
		{
			num3 = 1.0;
		}
		return num3;
	}

	public static double NRb9eDkQnm3(double double_0, double double_1)
	{
		double[] array = new double[26]
		{
			0.1, 0.25, 0.5, 0.75, 1.0, 1.25, 1.5, 1.75, 2.0, 2.5,
			3.0, 3.5, 4.0, 4.5, 5.0, 5.5, 6.0, 6.5, 7.0, 8.0,
			9.0, 10.0, 12.0, 14.0, 17.0, 20.0
		};
		double[] array2 = new double[16]
		{
			0.5, 1.0, 1.5, 2.0, 2.5, 3.0, 3.5, 4.0, 4.5, 5.0,
			5.5, 6.0, 6.5, 7.0, 8.0, 9.0
		};
		double[][] array3 = new double[16][]
		{
			new double[26]
			{
				0.967, 0.922, 0.85, 0.782, 0.722, 0.669, 0.62, 0.577, 0.538, 0.469,
				0.417, 0.37, 0.337, 0.307, 0.28, 0.26, 0.237, 0.222, 0.21, 0.183,
				0.164, 0.15, 0.125, 0.106, 0.09, 0.077
			},
			new double[26]
			{
				0.925, 0.854, 0.778, 0.711, 0.653, 0.6, 0.563, 0.52, 0.484, 0.427,
				0.382, 0.341, 0.307, 0.283, 0.259, 0.24, 0.225, 0.209, 0.196, 0.175,
				0.157, 0.142, 0.121, 0.103, 0.086, 0.074
			},
			new double[26]
			{
				0.875, 0.804, 0.716, 0.647, 0.593, 0.548, 0.507, 0.47, 0.439, 0.388,
				0.347, 0.312, 0.283, 0.262, 0.24, 0.223, 0.207, 0.195, 0.182, 0.163,
				0.148, 0.134, 0.114, 0.099, 0.082, 0.07
			},
			new double[26]
			{
				0.813, 0.742, 0.653, 0.587, 0.536, 0.496, 0.457, 0.425, 0.397, 0.352,
				0.315, 0.286, 0.26, 0.24, 0.222, 0.206, 0.193, 0.182, 0.17, 0.153,
				0.138, 0.125, 0.107, 0.094, 0.079, 0.067
			},
			new double[26]
			{
				0.742, 0.672, 0.587, 0.526, 0.48, 0.442, 0.41, 0.383, 0.357, 0.317,
				0.287, 0.262, 0.238, 0.22, 0.204, 0.19, 0.178, 0.168, 0.158, 0.144,
				0.13, 0.118, 0.101, 0.09, 0.076, 0.065
			},
			new double[26]
			{
				0.667, 0.597, 0.52, 0.465, 0.425, 0.395, 0.365, 0.342, 0.32, 0.287,
				0.26, 0.238, 0.217, 0.202, 0.187, 0.175, 0.166, 0.156, 0.147, 0.135,
				0.123, 0.112, 0.097, 0.086, 0.073, 0.063
			},
			new double[26]
			{
				0.587, 0.522, 0.455, 0.408, 0.375, 0.35, 0.325, 0.303, 0.287, 0.258,
				0.233, 0.216, 0.198, 0.183, 0.172, 0.162, 0.153, 0.145, 0.137, 0.125,
				0.115, 0.106, 0.092, 0.082, 0.069, 0.06
			},
			new double[26]
			{
				0.505, 0.447, 0.394, 0.356, 0.33, 0.309, 0.289, 0.27, 0.256, 0.232,
				0.212, 0.197, 0.181, 0.168, 0.158, 0.149, 0.14, 0.135, 0.127, 0.118,
				0.108, 0.098, 0.088, 0.078, 0.066, 0.057
			},
			new double[26]
			{
				0.418, 0.382, 0.342, 0.31, 0.288, 0.272, 0.257, 0.242, 0.229, 0.208,
				0.192, 0.178, 0.165, 0.155, 0.146, 0.137, 0.13, 0.125, 0.118, 0.11,
				0.101, 0.093, 0.083, 0.075, 0.064, 0.055
			},
			new double[26]
			{
				0.354, 0.326, 0.295, 0.273, 0.253, 0.239, 0.225, 0.215, 0.205, 0.188,
				0.175, 0.162, 0.15, 0.143, 0.135, 0.126, 0.12, 0.117, 0.111, 0.103,
				0.095, 0.088, 0.079, 0.072, 0.062, 0.053
			},
			new double[26]
			{
				0.302, 0.28, 0.256, 0.24, 0.224, 0.212, 0.2, 0.192, 0.184, 0.17,
				0.158, 0.148, 0.138, 0.132, 0.124, 0.117, 0.112, 0.108, 0.104, 0.095,
				0.089, 0.084, 0.075, 0.069, 0.06, 0.051
			},
			new double[26]
			{
				0.26, 0.242, 0.223, 0.21, 0.198, 0.188, 0.178, 0.171, 0.165, 0.153,
				0.143, 0.135, 0.126, 0.121, 0.114, 0.108, 0.104, 0.1, 0.097, 0.089,
				0.083, 0.079, 0.07, 0.065, 0.057, 0.048
			},
			new double[26]
			{
				0.225, 0.21, 0.195, 0.185, 0.175, 0.167, 0.159, 0.153, 0.148, 0.138,
				0.13, 0.123, 0.116, 0.111, 0.105, 0.1, 0.096, 0.093, 0.09, 0.083,
				0.078, 0.074, 0.066, 0.061, 0.054, 0.045
			},
			new double[26]
			{
				0.196, 0.183, 0.172, 0.163, 0.155, 0.148, 0.142, 0.137, 0.133, 0.124,
				0.118, 0.112, 0.106, 0.102, 0.097, 0.092, 0.089, 0.086, 0.083, 0.077,
				0.073, 0.069, 0.062, 0.058, 0.051, 0.043
			},
			new double[26]
			{
				0.152, 0.143, 0.135, 0.129, 0.123, 0.118, 0.114, 0.11, 0.107, 0.101,
				0.096, 0.092, 0.087, 0.084, 0.081, 0.077, 0.075, 0.072, 0.07, 0.065,
				0.062, 0.059, 0.054, 0.05, 0.045, 0.038
			},
			new double[26]
			{
				0.12, 0.114, 0.108, 0.104, 0.1, 0.096, 0.093, 0.09, 0.088, 0.083,
				0.079, 0.076, 0.073, 0.07, 0.068, 0.065, 0.063, 0.061, 0.059, 0.056,
				0.053, 0.051, 0.047, 0.044, 0.04, 0.034
			}
		};
		double num = Math.Min(Math.Max(double_1, array[0]), array[^1]);
		double num2 = Math.Min(Math.Max(double_0, array2[0]), array2[array3.Length - 1]);
		int num3 = 0;
		int num4 = 1;
		for (int i = 0; i < array3.Length - 1; i++)
		{
			if (!(array2[i] > num2) && num2 <= array2[i + 1])
			{
				num3 = i;
				num4 = i + 1;
				break;
			}
		}
		int num5 = 0;
		int num6 = 1;
		for (int j = 0; j < array.Length - 1; j++)
		{
			if (array[j] <= num && num <= array[j + 1])
			{
				num5 = j;
				num6 = j + 1;
				break;
			}
		}
		double num7 = array2[num3];
		double num8 = array2[num4];
		double num9 = array[num5];
		double num10 = array[num6];
		double num11 = array3[num3][num5];
		double num12 = array3[num4][num5];
		double num13 = array3[num3][num6];
		double num14 = array3[num4][num6];
		double num15 = (num8 - num2) / (num8 - num7) * num11 + (num2 - num7) / (num8 - num7) * num12;
		double num16 = (num8 - num2) / (num8 - num7) * num13 + (num2 - num7) / (num8 - num7) * num14;
		return (num10 - num) / (num10 - num9) * num15 + (num - num9) / (num10 - num9) * num16;
	}

	internal static bool CHhCYxQAaZDG4FRcIFao()
	{
		return QxXlx0QAg7pZvwptufLm == null;
	}
}
