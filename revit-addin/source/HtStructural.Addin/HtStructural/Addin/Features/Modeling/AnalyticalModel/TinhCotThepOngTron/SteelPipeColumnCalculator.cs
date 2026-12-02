using System;
using System.Collections.Generic;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotThepOngTron;

public static class SteelPipeColumnCalculator
{
	private static readonly double[] Oi79U4Exxe0;

	private static readonly double[] QWo9UoWrvjn;

	private static readonly double[,] hfF9Ukhvu9m;

	internal static object wefGwSQkoC2sSHcjcd21;

	public static SteelPipeColumnCheckResult Calculate(SteelPipeColumnInput input)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		SteelPipeColumnCheckResult steelPipeColumnCheckResult = new SteelPipeColumnCheckResult();
		double num = ((!(input.FyMpa <= 0.0)) ? input.FyMpa : 245.0);
		double num2 = ((input.GammaM <= 0.0) ? 1.05 : input.GammaM);
		double num3 = ((!(input.GammaC <= 0.0)) ? input.GammaC : 0.95);
		double num4 = ((input.ElasticModulusMpa <= 0.0) ? 206000.0 : input.ElasticModulusMpa);
		if (!(input.ShearModulusMpa <= 0.0))
		{
			_ = input.ShearModulusMpa;
		}
		double num5 = num / num2;
		double num6 = 0.58 * num5;
		double num7 = num5 * num3;
		double num8 = num6 * num3;
		double num9 = ((input.OuterDiameterMm <= 0.0) ? 273.0 : input.OuterDiameterMm);
		double num10 = ((input.WallThicknessMm <= 0.0) ? 6.35 : input.WallThicknessMm);
		double num11 = num9 / 2.0;
		double num12 = num11 - num10;
		if (num12 <= 0.0)
		{
			num12 = num11 * 0.9;
		}
		double innerDiameterMm = 2.0 * num12;
		double num13 = Math.PI * (num11 * num11 - num12 * num12);
		double num14 = Math.PI / 4.0 * (Math.Pow(num11, 4.0) - Math.Pow(num12, 4.0));
		double num15 = num14 / num11;
		double num16 = Math.Sqrt(num14 / num13);
		double itMm = 2.0 * num14;
		double iomegaMm = 0.0;
		double num17 = 2.0 * num13 / Math.PI;
		double num18 = num9 / num10;
		PipeSectionProperties pipeSectionProperties2 = (steelPipeColumnCheckResult.SectionProperties = new PipeSectionProperties
		{
			OuterDiameterMm = num9,
			WallThicknessMm = num10,
			InnerDiameterMm = innerDiameterMm,
			OuterRadiusMm = num11,
			InnerRadiusMm = num12,
			GrossAreaMm2 = num13,
			IxMm4 = num14,
			IyMm4 = num14,
			RadiusX_Mm = num16,
			RadiusY_Mm = num16,
			WxMm3 = num15,
			WyMm3 = num15,
			ItMm4 = itMm,
			IomegaMm6 = iomegaMm,
			ShearAreaMm2 = num17,
			DOverTRatio = num18
		});
		double num19 = ((input.EffectiveLengthX_M <= 0.0) ? 6000.0 : (input.EffectiveLengthX_M * 1000.0));
		double num20 = ((input.EffectiveLengthY_M <= 0.0) ? 12000.0 : (input.EffectiveLengthY_M * 1000.0));
		double num21 = num19 / num16;
		double num22 = num21 * Math.Sqrt(num5 / num4);
		double num23 = num20 / num16;
		double num24 = num23 * Math.Sqrt(num5 / num4);
		steelPipeColumnCheckResult.LamX = num21;
		steelPipeColumnCheckResult.LamBarX = num22;
		steelPipeColumnCheckResult.LamY = num23;
		steelPipeColumnCheckResult.LamBarY = num24;
		double num25 = Math.Abs(input.AxialForceKn) * 1000.0;
		double num26 = Math.Abs(input.ShearForceXKn) * 1000.0;
		double num27 = Math.Abs(input.ShearForceYKn) * 1000.0;
		double num28 = Math.Abs(input.MajorMomentKnm) * 1000000.0;
		double num29 = Math.Abs(input.MinorMomentKnm) * 1000000.0;
		double num30 = (steelPipeColumnCheckResult.NRatio = num25 / (num13 * num7));
		double num32 = 1.26;
		double num33 = 1.26;
		double y = 1.5;
		steelPipeColumnCheckResult.Cx = num32;
		steelPipeColumnCheckResult.Cy = num33;
		double num34 = Math.Pow(num30, y);
		double num35 = num28 / (num32 * num15 * num7);
		double num36 = num29 / (num33 * num15 * num7);
		double num37 = num34 + num35 + num36;
		double num38 = Math.Sqrt(num26 * num26 + num27 * num27);
		double num39 = 2.0 * num38 / num13;
		double num40 = num39 / num8;
		double num41 = ((num25 <= 0.01) ? 0.0 : (num28 / num25));
		double num42 = ((num25 <= 0.01) ? 0.0 : (num29 / num25));
		double num43 = ((num15 <= 0.0) ? 0.0 : (num41 * num13 / num15));
		double num44 = ((num15 <= 0.0) ? 0.0 : (num42 * num13 / num15));
		steelPipeColumnCheckResult.MxRelative = num43;
		steelPipeColumnCheckResult.MyRelative = num44;
		double num45 = MkR9UKChsph(num43, num22);
		double num46 = MkR9UKChsph(num44, num24);
		steelPipeColumnCheckResult.EtaX = num45;
		steelPipeColumnCheckResult.EtaY = num46;
		double num47 = num45 * num43;
		double num48 = num46 * num44;
		steelPipeColumnCheckResult.MefX = num47;
		steelPipeColumnCheckResult.MefY = num48;
		double num49 = xJD9UEpWiv7(num22, num47);
		double num50 = xJD9UEpWiv7(num24, num48);
		steelPipeColumnCheckResult.PhiEx = num49;
		steelPipeColumnCheckResult.PhiEy = num50;
		double num51 = num25 / (num49 * num13 * num7);
		double num52 = num25 / (num50 * num13 * num7);
		double num53 = Math.Max(num21, num23);
		double num54 = Math.Min(num49, num50);
		double num55 = Math.Min(1.0, Math.Max(0.5, num25 / (num54 * num13 * num7)));
		double num56 = 180.0 - 60.0 * num55;
		double num57 = num53 / num56;
		steelPipeColumnCheckResult.LamMax = num53;
		steelPipeColumnCheckResult.LamLimit = num56;
		steelPipeColumnCheckResult.AlphaCoef = num55;
		double num58 = 90.0 * (235.0 / num);
		double num59 = num18 / num58;
		steelPipeColumnCheckResult.DOverTLimit = num58;
		List<SteelPipeCheckItem> checks = steelPipeColumnCheckResult.Checks;
		checks.Clear();
		PipeSectionProperties pipeSectionProperties4 = pipeSectionProperties2;
		string substitution = $"σ = {num30:F3}^1.5 + {Math.Abs(input.MajorMomentKnm):F2}·10⁶/(1.26·{pipeSectionProperties4.WxMm3:F0}·{num7:F2}) + {Math.Abs(input.MinorMomentKnm):F2}·10⁶/(1.26·{pipeSectionProperties4.WyMm3:F0}·{num7:F2}) = {num37 * num7:F2} MPa ≤ [f] = fyd·γc = {num5:F2}·{input.GammaC:F2} = {num7:F2} MPa";
		checks.Add(new SteelPipeCheckItem
		{
			Index = 1,
			Name = "Độ bền uốn nén Cấp 2",
			Symbol = "σ (CT. 104)",
			Formula = "σ = n^1.5 + Mx/(cx·Wx·[f]) + My/(cy·Wy·[f]) ≤ 1.0",
			Substitution = substitution,
			Demand = $"{num37 * num7:F2}",
			Capacity = $"[f] = {num7:F2} MPa",
			ValueText = $"{num37 * num7:F2} MPa",
			LimitText = $"{num7:F2} MPa",
			Unit = "MPa",
			Ratio = num37,
			State = ((num37 > 1.0) ? SteelPipeColumnCheckState.Fail : SteelPipeColumnCheckState.Pass),
			Clause = "Điều 9.1.1 TCVN 5575:2024",
			Note = $"cx = cy = 1.26, n = 1.5 (Bảng E.1). n_ratio = {num30:F3}"
		});
		checks.Add(new SteelPipeCheckItem
		{
			Index = 2,
			Name = "Cắt ULS tổng hợp",
			Symbol = "τmax (CT. 41)",
			Formula = "τmax = 2·V / Agross ≤ [fv] = fvd·γc",
			Substitution = $"τmax = 2·{num38:F0} / {pipeSectionProperties4.GrossAreaMm2:F0} = {num39:F2} MPa ≤ [fv] = fvd·γc = {num6:F2}·{input.GammaC:F2} = {num8:F2} MPa",
			Demand = $"{num39:F2}",
			Capacity = $"[fv] = {num8:F2} MPa",
			ValueText = $"{num39:F2} MPa",
			LimitText = $"{num8:F2} MPa",
			Unit = "MPa",
			Ratio = num40,
			State = ((num40 > 1.0) ? SteelPipeColumnCheckState.Fail : SteelPipeColumnCheckState.Pass),
			Clause = "Điều 8.1.2 TCVN 5575:2024",
			Note = $"V = {num38 / 1000.0:F2} kN, Av = {num17 / 100.0:F1} cm²"
		});
		checks.Add(new SteelPipeCheckItem
		{
			Index = 3,
			Name = "Ổn định ngoài mp uốn X",
			Symbol = "σex (CT. 108)",
			Formula = "σex = N / (φex · Agross) ≤ [f] = fyd·γc",
			Substitution = $"σex = {Math.Abs(input.AxialForceKn):F1}·10³ / ({num49:F3} · {pipeSectionProperties4.GrossAreaMm2:F0}) = {num51 * num7:F2} MPa ≤ [f] = fyd·γc = {num5:F2}·{input.GammaC:F2} = {num7:F2} MPa",
			Demand = $"{num51 * num7:F2}",
			Capacity = $"[f] = {num7:F2} MPa",
			ValueText = $"{num51 * num7:F2} MPa",
			LimitText = $"{num7:F2} MPa",
			Unit = "MPa",
			Ratio = num51,
			State = ((num51 > 1.0) ? SteelPipeColumnCheckState.Fail : SteelPipeColumnCheckState.Pass),
			Clause = "Điều 9.2.2 - CT. 108",
			Note = $"φex = {num49:F3}, mef,x = {num47:F3}, λ\u0304x = {num22:F2}"
		});
		checks.Add(new SteelPipeCheckItem
		{
			Index = 4,
			Name = "Ổn định ngoài mp uốn Y",
			Symbol = "σey (CT. 108)",
			Formula = "σey = N / (φey · Agross) ≤ [f] = fyd·γc",
			Substitution = $"σey = {Math.Abs(input.AxialForceKn):F1}·10³ / ({num50:F3} · {pipeSectionProperties4.GrossAreaMm2:F0}) = {num52 * num7:F2} MPa ≤ [f] = fyd·γc = {num5:F2}·{input.GammaC:F2} = {num7:F2} MPa",
			Demand = $"{num52 * num7:F2}",
			Capacity = $"[f] = {num7:F2} MPa",
			ValueText = $"{num52 * num7:F2} MPa",
			LimitText = $"{num7:F2} MPa",
			Unit = "MPa",
			Ratio = num52,
			State = ((num52 > 1.0) ? SteelPipeColumnCheckState.Fail : SteelPipeColumnCheckState.Pass),
			Clause = "Điều 9.2.2 - CT. 108",
			Note = $"φey = {num50:F3}, mef,y = {num48:F3}, λ\u0304y = {num24:F2}"
		});
		checks.Add(new SteelPipeCheckItem
		{
			Index = 5,
			Name = "Độ mảnh giới hạn (SLS)",
			Symbol = "λmax (Bảng 21)",
			Formula = "λmax = max(λx, λy) ≤ [λ] = 180 - 60·α",
			Substitution = $"λmax = max({num21:F1}, {num23:F1}) = {num53:F2} ≤ [λ] = 180 - 60·{num55:F2} = {num56:F2}",
			Demand = $"{num53:F2}",
			Capacity = $"[λ] = {num56:F2}",
			ValueText = $"{num53:F2}",
			LimitText = $"{num56:F2}",
			Unit = "—",
			Ratio = num57,
			State = ((num57 > 1.0) ? SteelPipeColumnCheckState.Fail : SteelPipeColumnCheckState.Pass),
			Clause = "Mục 9.3 & Bảng 21",
			Note = $"λmax = max({num21:F1}, {num23:F1}), α = {num55:F2}"
		});
		checks.Add(new SteelPipeCheckItem
		{
			Index = 6,
			Name = "Ổn định cục bộ thành ống",
			Symbol = "D/t (Mục 9.4.4)",
			Formula = "D/t ≤ [D/t] = 90 · (235 / fy)",
			Substitution = $"D/t = {pipeSectionProperties4.OuterDiameterMm:F1} / {pipeSectionProperties4.WallThicknessMm:F2} = {num18:F2} ≤ [D/t] = 90 · (235 / {input.FyMpa:F1}) = {num58:F2}",
			Demand = $"{num18:F2}",
			Capacity = $"[D/t] = {num58:F2}",
			ValueText = $"{num18:F2}",
			LimitText = $"{num58:F2}",
			Unit = "—",
			Ratio = num59,
			State = ((num59 > 1.0) ? SteelPipeColumnCheckState.Fail : SteelPipeColumnCheckState.Pass),
			Clause = "Mục 9.4.4 TCVN 5575:2024",
			Note = "D/t so với [D/t] = 90·(235/fy)"
		});
		double num60 = 0.0;
		string maxRatioCheckName = "—";
		foreach (SteelPipeCheckItem item in checks)
		{
			if (item.Ratio.HasValue && item.Ratio.Value > num60)
			{
				num60 = item.Ratio.Value;
				maxRatioCheckName = item.Name + " (" + item.RatioPercent + ")";
			}
		}
		steelPipeColumnCheckResult.MaxRatio = num60;
		steelPipeColumnCheckResult.MaxRatioCheckName = maxRatioCheckName;
		steelPipeColumnCheckResult.IsPassed = num60 <= 1.0;
		List<string> warnings = steelPipeColumnCheckResult.Warnings;
		warnings.Clear();
		if (!(num37 <= 1.0))
		{
			warnings.Add($"Độ bền uốn nén Cấp 2 vượt tải ({num37 * 100.0:F1}%). Cần tăng đường kính D hoặc bề dày t ống.");
		}
		if (!(num51 <= 1.0))
		{
			warnings.Add($"Ổn định trục X vượt tải ({num51 * 100.0:F1}%). Cần giảm chiều dài L0x hoặc tăng đường kính ống.");
		}
		if (!(num52 <= 1.0))
		{
			warnings.Add($"Ổn định trục Y vượt tải ({num52 * 100.0:F1}%). Cần giảm chiều dài L0y hoặc tăng đường kính ống.");
		}
		if (!(num57 <= 1.0))
		{
			warnings.Add($"Độ mảnh cột quá lớn (λmax = {num53:F2} > {num56:F2}). Cần tăng bán kính quán tính i (tăng D).");
		}
		if (num59 > 1.0)
		{
			warnings.Add($"Thành ống quá mỏng dễ mất ổn định cục bộ (D/t = {num18:F1} > {num58:F1}). Cần tăng chiều dày t.");
		}
		vpP9UasFdue(steelPipeColumnCheckResult, input, num7, num8);
		return steelPipeColumnCheckResult;
	}

	private static void vpP9UasFdue(SteelPipeColumnCheckResult steelPipeColumnCheckResult_0, SteelPipeColumnInput steelPipeColumnInput_0, double double_3, double double_4)
	{
		PipeSectionProperties sectionProperties = steelPipeColumnCheckResult_0.SectionProperties;
		List<SteelPipeCalcStep> steps = steelPipeColumnCheckResult_0.Steps;
		steps.Clear();
		double value = steelPipeColumnInput_0.FyMpa / steelPipeColumnInput_0.GammaM;
		steps.Add(new SteelPipeCalcStep
		{
			Index = 1,
			Title = "Xác định đặc trưng hình học & Cường độ vật liệu",
			Clause = "Mục 4 & Bảng 1 TCVN 5575:2024",
			Formula = "Agross = π(R² - r²); I = (π/4)(R⁴ - r⁴); W = I/R; i = √(I/Agross); It = 2·I",
			Substitution = $"D = {sectionProperties.OuterDiameterMm:F1} mm, t = {sectionProperties.WallThicknessMm:F2} mm, din = {sectionProperties.InnerDiameterMm:F1} mm. Agross = {sectionProperties.GrossAreaCm2:F2} cm², I = {sectionProperties.IxCm4:F2} cm⁴, W = {sectionProperties.WxCm3:F2} cm³, i = {sectionProperties.RadiusX_Cm:F2} cm ({sectionProperties.RadiusX_Mm:F1} mm), It = {sectionProperties.ItCm4:F2} cm⁴, Iω = 0.0 cm⁶.",
			Evaluation = $"fyd = fy / γm = {steelPipeColumnInput_0.FyMpa:F1} / {steelPipeColumnInput_0.GammaM:F2} = {value:F2} MPa; [f] = fyd·γc = {value:F2}·{steelPipeColumnInput_0.GammaC:F2} = {double_3:F2} MPa; [fv] = fvd·γc = {double_4:F2} MPa.",
			IsPassed = true,
			Note = "Tiết diện ống tròn rỗng đối xứng có độ cứng xoắn tự do lớn, biến dạng xoắn vênh Iω ≈ 0."
		});
		steps.Add(new SteelPipeCalcStep
		{
			Index = 2,
			Title = "Xác định chiều dài tính toán & Độ mảnh quy ước",
			Clause = "Điều 9.2.1 TCVN 5575:2024",
			Formula = "λ = L0 / i; λ\u0304 = λ · √(fyd / E)",
			Substitution = $"L0x = {steelPipeColumnInput_0.EffectiveLengthX_M:F2} m, L0y = {steelPipeColumnInput_0.EffectiveLengthY_M:F2} m, i = {sectionProperties.RadiusX_Cm:F2} cm. λx = {steelPipeColumnCheckResult_0.LamX:F2} → λ\u0304x = {steelPipeColumnCheckResult_0.LamBarX:F2}; λy = {steelPipeColumnCheckResult_0.LamY:F2} → λ\u0304y = {steelPipeColumnCheckResult_0.LamBarY:F2}.",
			Evaluation = $"Độ mảnh lớn nhất: λmax = {steelPipeColumnCheckResult_0.LamMax:F2}.",
			IsPassed = true,
			Note = "Bán kính quán tính ống tròn giống nhau theo mọi phương (ix = iy = i)."
		});
		double nRatio = steelPipeColumnCheckResult_0.NRatio;
		double num = Math.Pow(nRatio, 1.5);
		double num2 = Math.Abs(steelPipeColumnInput_0.MajorMomentKnm) * 1000000.0 / (steelPipeColumnCheckResult_0.Cx * sectionProperties.WxMm3 * double_3);
		double num3 = Math.Abs(steelPipeColumnInput_0.MinorMomentKnm) * 1000000.0 / (steelPipeColumnCheckResult_0.Cy * sectionProperties.WyMm3 * double_3);
		double num4 = num + num2 + num3;
		steps.Add(new SteelPipeCalcStep
		{
			Index = 3,
			Title = "Kiểm tra độ bền tiết diện uốn nén dẻo Cấp 2 (CT. 104)",
			Clause = "Điều 9.1.1 & Phụ lục E (Bảng E.1)",
			Formula = "(N / (An·[f]))^1.5 + Mx / (cx·Wx·[f]) + My / (cy·Wy·[f]) ≤ 1.0",
			Substitution = $"n = {Math.Abs(steelPipeColumnInput_0.AxialForceKn):F1}·10³ / ({sectionProperties.GrossAreaMm2:F1}·{double_3:F2}) = {nRatio:F4}. ({nRatio:F4})^1.5 + {Math.Abs(steelPipeColumnInput_0.MajorMomentKnm):F2}·10⁶ / ({steelPipeColumnCheckResult_0.Cx:F2}·{sectionProperties.WxMm3:F0}·{double_3:F2}) + {Math.Abs(steelPipeColumnInput_0.MinorMomentKnm):F2}·10⁶ / ({steelPipeColumnCheckResult_0.Cy:F2}·{sectionProperties.WyMm3:F0}·{double_3:F2}) = {num:F4} + {num2:F4} + {num3:F4} = {num4:F3}.",
			Evaluation = $"Tỷ số bền Cấp 2: {num4 * 100.0:F1}% (σ = {num4 * double_3:F2} MPa ≤ [f] = fyd·γc = {double_3:F2} MPa) → {((num4 > 1.0) ? "KHÔNG ĐẠT (FAIL)" : "ĐẠT (OK)")}",
			IsPassed = (num4 <= 1.0),
			Note = "Áp dụng đầy đủ hệ số phát triển biến dạng dẻo cx = cy = 1.26 và số mũ n = 1.5 theo TCVN 5575:2024."
		});
		double num5 = Math.Sqrt(Math.Pow(steelPipeColumnInput_0.ShearForceXKn, 2.0) + Math.Pow(steelPipeColumnInput_0.ShearForceYKn, 2.0)) * 1000.0;
		double num6 = 2.0 * num5 / sectionProperties.GrossAreaMm2;
		double num7 = num6 / double_4;
		steps.Add(new SteelPipeCalcStep
		{
			Index = 4,
			Title = "Kiểm tra khả năng chịu cắt ULS",
			Clause = "Điều 8.1.2 TCVN 5575:2024",
			Formula = "τmax = 2·V / Agross ≤ [fv] = fvd·γc",
			Substitution = $"V = √({steelPipeColumnInput_0.ShearForceXKn:F2}² + {steelPipeColumnInput_0.ShearForceYKn:F2}²) = {num5 / 1000.0:F2} kN. τmax = 2·{num5:F0} / {sectionProperties.GrossAreaMm2:F1} = {num6:F2} MPa.",
			Evaluation = $"Tỷ số cắt: {num7 * 100.0:F1}% (τmax = {num6:F2} MPa ≤ [fv] = fvd·γc = {double_4:F2} MPa) → {((num7 > 1.0) ? "KHÔNG ĐẠT (FAIL)" : "ĐẠT (OK)")}",
			IsPassed = (num7 <= 1.0),
			Note = "Tiết diện tròn vỏ mỏng chịu cắt theo công thức ứng suất tiếp cực đại qua trục trung hòa."
		});
		double num8 = Math.Abs(steelPipeColumnInput_0.AxialForceKn) * 1000.0 / (steelPipeColumnCheckResult_0.PhiEx * sectionProperties.GrossAreaMm2 * double_3);
		steps.Add(new SteelPipeCalcStep
		{
			Index = 5,
			Title = "Kiểm tra ổn định tổng thể trong mặt phẳng X (CT. 108)",
			Clause = "Điều 9.2.2 - Công thức 108",
			Formula = "N / (φex · Agross · [f]) ≤ 1.0",
			Substitution = $"N = {Math.Abs(steelPipeColumnInput_0.AxialForceKn):F1} kN; ex = {Math.Abs(steelPipeColumnInput_0.MajorMomentKnm):F2}·10³ / {Math.Abs(steelPipeColumnInput_0.AxialForceKn):F1} = {((Math.Abs(steelPipeColumnInput_0.AxialForceKn) <= 0.0) ? 0.0 : (Math.Abs(steelPipeColumnInput_0.MajorMomentKnm) * 1000.0 / Math.Abs(steelPipeColumnInput_0.AxialForceKn))):F1} mm; mx = {steelPipeColumnCheckResult_0.MxRelative:F2}; ηx = {steelPipeColumnCheckResult_0.EtaX:F2}; mef,x = {steelPipeColumnCheckResult_0.MefX:F2}. Tra Bảng D.3 (λ\u0304x = {steelPipeColumnCheckResult_0.LamBarX:F2}) → φex = {steelPipeColumnCheckResult_0.PhiEx:F3}.",
			Evaluation = $"Tỷ số ổn định X: {num8 * 100.0:F1}% (σex = {num8 * double_3:F2} MPa ≤ [f] = fyd·γc = {double_3:F2} MPa) → {((num8 > 1.0) ? "KHÔNG ĐẠT (FAIL)" : "ĐẠT (OK)")}",
			IsPassed = (num8 <= 1.0),
			Note = "Kiểm toán chuẩn Công thức 108 duy nhất, không cộng thêm số hạng uốn gây quá tải ảo."
		});
		double num9 = Math.Abs(steelPipeColumnInput_0.AxialForceKn) * 1000.0 / (steelPipeColumnCheckResult_0.PhiEy * sectionProperties.GrossAreaMm2 * double_3);
		steps.Add(new SteelPipeCalcStep
		{
			Index = 6,
			Title = "Kiểm tra ổn định tổng thể trong mặt phẳng Y (CT. 108)",
			Clause = "Điều 9.2.2 - Công thức 108",
			Formula = "N / (φey · Agross · [f]) ≤ 1.0",
			Substitution = $"N = {Math.Abs(steelPipeColumnInput_0.AxialForceKn):F1} kN; ey = {Math.Abs(steelPipeColumnInput_0.MinorMomentKnm):F2}·10³ / {Math.Abs(steelPipeColumnInput_0.AxialForceKn):F1} = {((Math.Abs(steelPipeColumnInput_0.AxialForceKn) <= 0.0) ? 0.0 : (Math.Abs(steelPipeColumnInput_0.MinorMomentKnm) * 1000.0 / Math.Abs(steelPipeColumnInput_0.AxialForceKn))):F1} mm; my = {steelPipeColumnCheckResult_0.MyRelative:F2}; ηy = {steelPipeColumnCheckResult_0.EtaY:F2}; mef,y = {steelPipeColumnCheckResult_0.MefY:F2}. Tra Bảng D.3 (λ\u0304y = {steelPipeColumnCheckResult_0.LamBarY:F2}) → φey = {steelPipeColumnCheckResult_0.PhiEy:F3}.",
			Evaluation = $"Tỷ số ổn định Y: {num9 * 100.0:F1}% (σey = {num9 * double_3:F2} MPa ≤ [f] = fyd·γc = {double_3:F2} MPa) → {((num9 > 1.0) ? "KHÔNG ĐẠT (FAIL)" : "ĐẠT (OK)")}",
			IsPassed = (num9 <= 1.0),
			Note = "Kiểm toán chính xác hệ số trục Y (φey), khắc phục triệt để lỗi hoán vị trục sai."
		});
		double dOverTRatio = sectionProperties.DOverTRatio;
		double dOverTLimit = steelPipeColumnCheckResult_0.DOverTLimit;
		double num10 = dOverTRatio / dOverTLimit;
		steps.Add(new SteelPipeCalcStep
		{
			Index = 7,
			Title = "Kiểm tra ổn định cục bộ thành ống tròn",
			Clause = "Điều 9.4.4 TCVN 5575:2024",
			Formula = "D / t ≤ [D / t] = 90 · (235 / fy)",
			Substitution = $"D = {sectionProperties.OuterDiameterMm:F1} mm, t = {sectionProperties.WallThicknessMm:F2} mm → D/t = {dOverTRatio:F2}. [D/t] = 90 · (235 / {steelPipeColumnInput_0.FyMpa:F1}) = {dOverTLimit:F2}.",
			Evaluation = $"Tỷ số cục bộ D/t: {num10 * 100.0:F1}% (D/t = {dOverTRatio:F2} ≤ [D/t] = 90·(235/fy) = {dOverTLimit:F2}) → {((num10 > 1.0) ? "KHÔNG ĐẠT (FAIL)" : "ĐẠT (OK)")}",
			IsPassed = (num10 <= 1.0),
			Note = "Đảm bảo thành ống rỗng tròn không bị vênh, gợn sóng cục bộ trước khi mất ổn định tổng thể."
		});
		double num11 = steelPipeColumnCheckResult_0.LamMax / steelPipeColumnCheckResult_0.LamLimit;
		steps.Add(new SteelPipeCalcStep
		{
			Index = 8,
			Title = "Kiểm tra độ mảnh giới hạn thanh cột (SLS)",
			Clause = "Mục 9.3 & Bảng 21 TCVN 5575:2024",
			Formula = "λmax = max(λx, λy) ≤ [λ] = 180 - 60·α",
			Substitution = $"λx = {steelPipeColumnCheckResult_0.LamX:F2}, λy = {steelPipeColumnCheckResult_0.LamY:F2} → λmax = {steelPipeColumnCheckResult_0.LamMax:F2}. Giới hạn [λ] = 180 - 60·{steelPipeColumnCheckResult_0.AlphaCoef:F2} = {steelPipeColumnCheckResult_0.LamLimit:F2}.",
			Evaluation = $"Tỷ số độ mảnh: {num11 * 100.0:F1}% (λmax = {steelPipeColumnCheckResult_0.LamMax:F2} ≤ [λ] = 180 - 60·α = {steelPipeColumnCheckResult_0.LamLimit:F2}) → {((num11 > 1.0) ? "KHÔNG ĐẠT (FAIL)" : "ĐẠT (OK)")}",
			IsPassed = (num11 <= 1.0),
			Note = "Đảm bảo độ cứng dọc nhịp của cấu kiện theo trạng thái giới hạn sử dụng (SLS)."
		});
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("================================================================================");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(75, 2, stringBuilder2);
		handler.AppendLiteral(" THUYẾT MINH KIỂM TOÁN CỘT THÉP ỐNG TRÒN CẤP 2 (CHS Ø");
		handler.AppendFormatted(sectionProperties.OuterDiameterMm, "F0");
		handler.AppendLiteral("x");
		handler.AppendFormatted(sectionProperties.WallThicknessMm, "F2");
		handler.AppendLiteral(") THEO TCVN 5575:2024");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder.AppendLine("================================================================================");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(50, 5, stringBuilder2);
		handler.AppendLiteral("Cột: ");
		handler.AppendFormatted(steelPipeColumnInput_0.ColumnName);
		handler.AppendLiteral(" | Tầng: ");
		handler.AppendFormatted(steelPipeColumnInput_0.Story);
		handler.AppendLiteral(" | Tổ hợp: ");
		handler.AppendFormatted(steelPipeColumnInput_0.ComboName);
		handler.AppendLiteral(" | Mác thép: ");
		handler.AppendFormatted(steelPipeColumnInput_0.MaterialPresetName);
		handler.AppendLiteral(" (fy = ");
		handler.AppendFormatted(steelPipeColumnInput_0.FyMpa, "F0");
		handler.AppendLiteral(" MPa)");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(49, 4, stringBuilder2);
		handler.AppendLiteral("Kích thước: D = ");
		handler.AppendFormatted(sectionProperties.OuterDiameterMm, "F1");
		handler.AppendLiteral(" mm, t = ");
		handler.AppendFormatted(sectionProperties.WallThicknessMm, "F2");
		handler.AppendLiteral(" mm | L0x = ");
		handler.AppendFormatted(steelPipeColumnInput_0.EffectiveLengthX_M, "F2");
		handler.AppendLiteral(" m, L0y = ");
		handler.AppendFormatted(steelPipeColumnInput_0.EffectiveLengthY_M, "F2");
		handler.AppendLiteral(" m");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(62, 5, stringBuilder2);
		handler.AppendLiteral("Nội lực ULS: N = ");
		handler.AppendFormatted(steelPipeColumnInput_0.AxialForceKn, "F2");
		handler.AppendLiteral(" kN, Vx = ");
		handler.AppendFormatted(steelPipeColumnInput_0.ShearForceXKn, "F2");
		handler.AppendLiteral(" kN, Vy = ");
		handler.AppendFormatted(steelPipeColumnInput_0.ShearForceYKn, "F2");
		handler.AppendLiteral(" kN, Mx = ");
		handler.AppendFormatted(steelPipeColumnInput_0.MajorMomentKnm, "F2");
		handler.AppendLiteral(" kNm, My = ");
		handler.AppendFormatted(steelPipeColumnInput_0.MinorMomentKnm, "F2");
		handler.AppendLiteral(" kNm");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder.AppendLine("--------------------------------------------------------------------------------");
		foreach (SteelPipeCalcStep item in steps)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(10, 3, stringBuilder2);
			handler.AppendLiteral("BƯỚC ");
			handler.AppendFormatted(item.Index);
			handler.AppendLiteral(": ");
			handler.AppendFormatted(item.Title.ToUpper());
			handler.AppendLiteral(" (");
			handler.AppendFormatted(item.Clause);
			handler.AppendLiteral(")");
			stringBuilder7.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(15, 1, stringBuilder2);
			handler.AppendLiteral("  - Công thức: ");
			handler.AppendFormatted(item.Formula);
			stringBuilder8.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(15, 1, stringBuilder2);
			handler.AppendLiteral("  - Thay số:   ");
			handler.AppendFormatted(item.Substitution);
			stringBuilder9.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder10 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(15, 1, stringBuilder2);
			handler.AppendLiteral("  - Đánh giá:  ");
			handler.AppendFormatted(item.Evaluation);
			stringBuilder10.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder11 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(15, 1, stringBuilder2);
			handler.AppendLiteral("  - Ghi chú:   ");
			handler.AppendFormatted(item.Note);
			stringBuilder11.AppendLine(ref handler);
			stringBuilder.AppendLine();
		}
		stringBuilder.AppendLine("--------------------------------------------------------------------------------");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(41, 2, stringBuilder2);
		handler.AppendLiteral("KẾT LUẬN TỔNG THỂ: ");
		handler.AppendFormatted((!steelPipeColumnCheckResult_0.IsPassed) ? "KHÔNG ĐẠT TIÊU CHUẨN" : "ĐẠT TIÊU CHUẨN TCVN 5575:2024");
		handler.AppendLiteral(" (Huy động lớn nhất: ");
		handler.AppendFormatted(steelPipeColumnCheckResult_0.MaxRatioPercent);
		handler.AppendLiteral(")");
		stringBuilder12.AppendLine(ref handler);
		stringBuilder.AppendLine("================================================================================");
		steelPipeColumnCheckResult_0.FullExplanationText = stringBuilder.ToString();
	}

	public static double MkR9UKChsph(double double_3, double double_4)
	{
		if (double_3 > 0.01)
		{
			double num = 1.45 - 0.05 * double_3 - (0.18 - 0.02 * double_3) * double_4;
			if (!(num >= 0.7))
			{
				num = 0.7;
			}
			if (!(num <= 1.25))
			{
				num = 1.25;
			}
			return Math.Round(num, 2);
		}
		return 1.0;
	}

	public static double xJD9UEpWiv7(double double_3, double double_4)
	{
		if (!(double_4 >= 0.1))
		{
			double_4 = 0.1;
		}
		if (!(double_3 >= 0.5))
		{
			double_3 = 0.5;
		}
		if (!(double_4 < 20.0))
		{
			double_4 = 20.0;
		}
		if (!(double_3 < 6.0))
		{
			double_3 = 6.0;
		}
		int num = QWo9UoWrvjn.Length;
		int num2 = Oi79U4Exxe0.Length;
		int i;
		for (i = 0; i < num - 2 && !(QWo9UoWrvjn[i + 1] > double_3); i++)
		{
		}
		int j;
		for (j = 0; j < num2 - 2 && !(Oi79U4Exxe0[j + 1] > double_4); j++)
		{
		}
		double num3 = QWo9UoWrvjn[i];
		double num4 = QWo9UoWrvjn[i + 1];
		double num5 = Oi79U4Exxe0[j];
		double num6 = Oi79U4Exxe0[j + 1];
		double num7 = hfF9Ukhvu9m[i, j];
		double num8 = hfF9Ukhvu9m[i, j + 1];
		double num9 = hfF9Ukhvu9m[i + 1, j];
		double num10 = hfF9Ukhvu9m[i + 1, j + 1];
		double num11 = (double_4 - num5) / (num6 - num5);
		double num12 = (double_3 - num3) / (num4 - num3);
		double num13 = num7 * (1.0 - num11) + num8 * num11;
		double num14 = num9 * (1.0 - num11) + num10 * num11;
		double value = num13 * (1.0 - num12) + num14 * num12;
		return Math.Max(0.01, Math.Round(value, 3));
	}

	static SteelPipeColumnCalculator()
	{
		Oi79U4Exxe0 = new double[15]
		{
			0.1, 0.5, 1.0, 1.5, 2.0, 3.0, 4.0, 5.0, 6.0, 8.0,
			10.0, 12.0, 14.0, 16.0, 20.0
		};
		QWo9UoWrvjn = new double[11]
		{
			0.5, 1.0, 1.5, 2.0, 2.5, 3.0, 3.5, 4.0, 4.5, 5.0,
			6.0
		};
		hfF9Ukhvu9m = new double[11, 15]
		{
			{
				0.95, 0.91, 0.84, 0.76, 0.69, 0.58, 0.49, 0.43, 0.38, 0.3,
				0.25, 0.22, 0.19, 0.17, 0.14
			},
			{
				0.91, 0.83, 0.73, 0.64, 0.57, 0.47, 0.39, 0.34, 0.3, 0.24,
				0.2, 0.17, 0.15, 0.13, 0.11
			},
			{
				0.85, 0.72, 0.61, 0.52, 0.45, 0.36, 0.3, 0.26, 0.23, 0.18,
				0.15, 0.13, 0.11, 0.1, 0.08
			},
			{
				0.77, 0.62, 0.5, 0.42, 0.36, 0.28, 0.23, 0.2, 0.17, 0.14,
				0.11, 0.1, 0.08, 0.07, 0.06
			},
			{
				0.68, 0.52, 0.41, 0.33, 0.28, 0.22, 0.18, 0.15, 0.13, 0.1,
				0.09, 0.07, 0.06, 0.05, 0.04
			},
			{
				0.58, 0.43, 0.33, 0.27, 0.22, 0.17, 0.14, 0.12, 0.1, 0.08,
				0.07, 0.06, 0.05, 0.04, 0.03
			},
			{
				0.49, 0.35, 0.27, 0.21, 0.18, 0.13, 0.11, 0.09, 0.08, 0.06,
				0.05, 0.04, 0.04, 0.03, 0.03
			},
			{
				0.41, 0.29, 0.22, 0.17, 0.14, 0.11, 0.09, 0.07, 0.06, 0.05,
				0.04, 0.03, 0.03, 0.03, 0.02
			},
			{
				0.34, 0.24, 0.18, 0.14, 0.12, 0.09, 0.07, 0.06, 0.05, 0.04,
				0.03, 0.03, 0.02, 0.02, 0.02
			},
			{
				0.29, 0.2, 0.15, 0.12, 0.1, 0.07, 0.06, 0.05, 0.04, 0.03,
				0.03, 0.02, 0.02, 0.02, 0.01
			},
			{
				0.21, 0.14, 0.11, 0.08, 0.07, 0.05, 0.04, 0.03, 0.03, 0.02,
				0.02, 0.02, 0.01, 0.01, 0.01
			}
		};
	}

	internal static bool rZpXS8Qkk349TTooQVnl()
	{
		return wefGwSQkoC2sSHcjcd21 == null;
	}
}
