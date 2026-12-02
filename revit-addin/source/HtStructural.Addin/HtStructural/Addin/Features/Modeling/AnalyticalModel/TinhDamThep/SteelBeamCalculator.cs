using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThep;

public static class SteelBeamCalculator
{
	internal static object hkZBnp6ZexGAG4FZF2hD;

	public static SteelBeamCheckResult Calculate(SteelBeamInput input)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		Validate(input);
		SteelBeamSectionProperties steelBeamSectionProperties = tcLxAvHysWw(input);
		double num = input.FyMpa / input.GammaM;
		double num2 = 0.58 * num;
		SteelBeamCheckResult steelBeamCheckResult2 = new SteelBeamCheckResult
		{
			Section = steelBeamSectionProperties,
			FydMpa = num,
			FvMpa = num2
		};
		steelBeamCheckResult2.Checks.Add(Hu0xAB2BCdi(input, steelBeamSectionProperties, num));
		steelBeamCheckResult2.Checks.Add(HHSxAGFpfU0(input, steelBeamSectionProperties, num2));
		steelBeamCheckResult2.Checks.Add(iocxAhMSOUK(input, steelBeamSectionProperties, num, num2));
		steelBeamCheckResult2.Checks.Add(JYmxAwsyEqW(input, steelBeamSectionProperties, num, steelBeamCheckResult2));
		steelBeamCheckResult2.Checks.Add(tDbxAQpgRHU(input, steelBeamSectionProperties, num));
		steelBeamCheckResult2.Checks.Add(GMIxA6fFXRZ(input, steelBeamSectionProperties, num));
		steelBeamCheckResult2.Checks.Add(IJfxAr9ZDIZ(input, steelBeamSectionProperties));
		double num3 = steelBeamSectionProperties.AreaMm2 * num * input.GammaC * 0.001;
		double num4 = ((!(num3 <= 0.0)) ? (Math.Abs(input.AxialForceKn) / num3) : 0.0);
		if (num4 > 0.1)
		{
			steelBeamCheckResult2.Warnings.Add($"Lực dọc N = {input.AxialForceKn:F1} kN chiếm {num4:P1} khả năng chịu nén (> 10%): cần kiểm tra bổ sung cấu kiện chịu nén uốn theo Điều 9 TCVN 5575:2024.");
		}
		bool flag = steelBeamCheckResult2.Checks.Any((SteelBeamCheckItem x) => x.State == SteelBeamCheckState.Fail);
		bool flag2 = steelBeamCheckResult2.Checks.Any((SteelBeamCheckItem x) => x.State == SteelBeamCheckState.Review || x.State == SteelBeamCheckState.NotChecked) || num4 > 0.1;
		steelBeamCheckResult2.IsComplete = !flag2;
		steelBeamCheckResult2.IsPass = !flag;
		gCSxA2IKW9k(input, steelBeamSectionProperties, steelBeamCheckResult2);
		return steelBeamCheckResult2;
	}

	public static SteelBeamSectionProperties tcLxAvHysWw(SteelBeamInput steelBeamInput_0)
	{
		double heightMm = steelBeamInput_0.HeightMm;
		double flangeWidthMm = steelBeamInput_0.FlangeWidthMm;
		double webThicknessMm = steelBeamInput_0.WebThicknessMm;
		double flangeThicknessMm = steelBeamInput_0.FlangeThicknessMm;
		double num = heightMm - 2.0 * flangeThicknessMm;
		double num2 = heightMm - flangeThicknessMm;
		double num3 = flangeWidthMm * flangeThicknessMm;
		double num4 = num * webThicknessMm;
		double num5 = 2.0 * (flangeWidthMm * Math.Pow(flangeThicknessMm, 3.0) / 12.0 + num3 * Math.Pow(num2 / 2.0, 2.0)) + webThicknessMm * Math.Pow(num, 3.0) / 12.0;
		double num6 = 2.0 * flangeThicknessMm * Math.Pow(flangeWidthMm, 3.0) / 12.0 + num * Math.Pow(webThicknessMm, 3.0) / 12.0;
		double firstMomentAtNeutralAxisMm = num3 * num2 / 2.0 + webThicknessMm * Math.Pow(num / 2.0, 2.0) / 2.0;
		double torsionConstantMm = (2.0 * flangeWidthMm * Math.Pow(flangeThicknessMm, 3.0) + num * Math.Pow(webThicknessMm, 3.0)) / 3.0;
		double warpingConstantMm = flangeThicknessMm * Math.Pow(flangeWidthMm, 3.0) * Math.Pow(num2, 2.0) / 24.0;
		return new SteelBeamSectionProperties
		{
			WebHeightMm = num,
			AreaMm2 = 2.0 * num3 + num4,
			IxMm4 = num5,
			IyMm4 = num6,
			WxMm3 = num5 / (heightMm / 2.0),
			WyMm3 = num6 / (flangeWidthMm / 2.0),
			FirstMomentAtNeutralAxisMm3 = firstMomentAtNeutralAxisMm,
			TorsionConstantMm4 = torsionConstantMm,
			WarpingConstantMm6 = warpingConstantMm,
			MaxSectorialCoordinateMm2 = flangeWidthMm * num2 / 4.0
		};
	}

	private static SteelBeamCheckItem Hu0xAB2BCdi(SteelBeamInput steelBeamInput_0, SteelBeamSectionProperties steelBeamSectionProperties_0, double double_0)
	{
		double num = double_0 * steelBeamInput_0.GammaC;
		double num2 = Math.Abs(steelBeamInput_0.AxialForceKn) * 1000.0;
		double num3 = ((steelBeamSectionProperties_0.AreaMm2 <= 0.0) ? 0.0 : (num2 / steelBeamSectionProperties_0.AreaMm2));
		double num4 = ((num <= 0.0) ? 0.0 : (num3 / num));
		double num5 = Math.Abs(steelBeamInput_0.MajorMomentKnm) * 1000000.0;
		double num6 = Math.Abs(steelBeamInput_0.MinorMomentKnm) * 1000000.0;
		double num7 = Math.Abs(steelBeamInput_0.BimomentKnm2) * 1000000000.0;
		double num8 = num5 / steelBeamSectionProperties_0.WxMm3 + num6 / steelBeamSectionProperties_0.WyMm3;
		if (!(num7 <= 1E-09))
		{
			num8 += num7 * steelBeamSectionProperties_0.MaxSectorialCoordinateMm2 / steelBeamSectionProperties_0.WarpingConstantMm6;
		}
		double num9 = num3 + num8;
		double double_1 = num9 / num;
		string string_ = $"σ = {num3:F2} + {num5 / steelBeamSectionProperties_0.WxMm3:F2} + {num6 / steelBeamSectionProperties_0.WyMm3:F2} + {num7 * steelBeamSectionProperties_0.MaxSectorialCoordinateMm2 / steelBeamSectionProperties_0.WarpingConstantMm6:F2} = {num9:F2} MPa; [f] = {num:F2} MPa";
		string string_2 = ((num4 <= 0.001) ? "Tính tại thớ bất lợi của tiết diện nguyên; chưa kể lỗ giảm yếu." : $"|N|/(A[f]) = {num4:F3}; σN = {num3:F1} MPa; σM = {num8:F1} MPa. Khi tỷ số lực dọc > 0.1 cần kiểm tra Điều 9.");
		return mstxAXfGCZI("1.1", "Độ bền chịu uốn", "σ (Kiểm tra σ ≤ fyd·γc)", "σ = N/A + Mx/Wx + My/Wy + B·ω/Iw", string_, "MPa", "TCVN 5575:2024 (CT 42)", double_1, $"{num9:F2}", $"[f] = {num:F2}", string_2);
	}

	private static SteelBeamCheckItem HHSxAGFpfU0(SteelBeamInput steelBeamInput_0, SteelBeamSectionProperties steelBeamSectionProperties_0, double double_0)
	{
		double num = Math.Abs(steelBeamInput_0.ShearForceKn) * 1000.0;
		double num2 = num * steelBeamSectionProperties_0.FirstMomentAtNeutralAxisMm3 / (steelBeamSectionProperties_0.IxMm4 * steelBeamInput_0.WebThicknessMm);
		double num3 = double_0 * steelBeamInput_0.GammaC;
		double double_1 = num2 / num3;
		string string_ = $"({num / 1000.0:F1}×10³ × {steelBeamSectionProperties_0.FirstMomentAtNeutralAxisMm3 / 1000.0:F1}×10³) / ({steelBeamSectionProperties_0.IxMm4 / 10000.0:F0}×10⁴ × {steelBeamInput_0.WebThicknessMm:F1}) = {num2:F2} MPa ≤ [fv] = fv·γc = {double_0:F2}·{steelBeamInput_0.GammaC:F2} = {num3:F2} MPa";
		return mstxAXfGCZI("1.2", "Độ bền chịu cắt", "τ (Kiểm tra τ ≤ fv·γc)", "τ = (V · Sx) / (Ix · tw)", string_, "MPa", "TCVN 5575:2024 (CT 41)", double_1, $"{num2:F2}", $"[fv] = {num3:F2}", "Ứng suất tiếp lớn nhất tại trục trung hòa.");
	}

	private static SteelBeamCheckItem iocxAhMSOUK(SteelBeamInput steelBeamInput_0, SteelBeamSectionProperties steelBeamSectionProperties_0, double double_0, double double_1)
	{
		double num = steelBeamInput_0.MajorMomentKnm * 1000000.0;
		double num2 = Math.Abs(steelBeamInput_0.ShearForceKn) * 1000.0;
		double num3 = (0.0 - steelBeamInput_0.AxialForceKn) * 1000.0 / steelBeamSectionProperties_0.AreaMm2;
		double num4 = steelBeamSectionProperties_0.WebHeightMm / 2.0;
		double num5 = double_0 * steelBeamInput_0.GammaC;
		double num6 = 0.0;
		double value = 0.0;
		for (int i = 0; i <= 100; i++)
		{
			double num7 = 0.0 - num4 + steelBeamSectionProperties_0.WebHeightMm * (double)i / 100.0;
			double num8 = num * num7 / steelBeamSectionProperties_0.IxMm4 + num3;
			double num9 = NvFxA0Ar90J(steelBeamInput_0, steelBeamSectionProperties_0, num7);
			double num10 = num2 * num9 / (steelBeamSectionProperties_0.IxMm4 * steelBeamInput_0.WebThicknessMm);
			double num11 = Math.Sqrt(num8 * num8 + 3.0 * num10 * num10);
			double num12 = num11 / (1.15 * num5);
			if (!(num12 <= num6))
			{
				num6 = num12;
				value = num11;
			}
		}
		if (steelBeamInput_0.HasConcentratedLocalStress || Math.Abs(steelBeamInput_0.LocalStressMpa) > 1E-09)
		{
			double num13 = num4;
			double num14 = num * num13 / steelBeamSectionProperties_0.IxMm4 + num3;
			double localStressMpa = steelBeamInput_0.LocalStressMpa;
			double num15 = num2 * NvFxA0Ar90J(steelBeamInput_0, steelBeamSectionProperties_0, num13) / (steelBeamSectionProperties_0.IxMm4 * steelBeamInput_0.WebThicknessMm);
			double num16 = Math.Sqrt(num14 * num14 - num14 * localStressMpa + localStressMpa * localStressMpa + 3.0 * num15 * num15);
			double num17 = num16 / (1.15 * num5);
			if (!(num17 <= num6))
			{
				num6 = num17;
				value = num16;
			}
			num6 = Math.Max(num6, Math.Abs(num15) / (double_1 * steelBeamInput_0.GammaC));
		}
		string string_ = $"max √(σx² - σx·σy + σy² + 3τxy²) = {value:F2} MPa ≤ 1.15·[f] = {1.15 * num5:F2} MPa";
		return mstxAXfGCZI("1.3", "Uốn + Cắt tương đương", "σtd (Kiểm tra σtd ≤ 1.15[f])", "σtd = √(σx² - σx·σy + σy² + 3τxy²)", string_, "MPa", "TCVN 5575:2024 (CT 43a)", num6, $"{value:F2}", $"1.15·[f] = {1.15 * num5:F2}", $"Kiểm tra dọc chiều cao bụng; σN = {num3:F1} MPa đồng đều. N dương là kéo; σloc dương là nén, đặt tại mép bụng phía trên.");
	}

	private static SteelBeamCheckItem JYmxAwsyEqW(SteelBeamInput steelBeamInput_0, SteelBeamSectionProperties steelBeamSectionProperties_0, double double_0, SteelBeamCheckResult steelBeamCheckResult_0)
	{
		if (steelBeamInput_0.ContinuousCompressionFlangeRestraint)
		{
			return new SteelBeamCheckItem
			{
				Index = "2.1",
				Name = "Ổn định tổng thể",
				Symbol = "σ (Kiểm tra MEd ≤ Mb,Rd)",
				Formula = "Miễn kiểm tra khi có sàn liên kết cứng",
				Substitution = "Cánh nén được sàn / tôn liên kết cứng liên tục giữ chuyển vị",
				Unit = "—",
				Clause = "TCVN 5575:2024 (8.4.4 a)",
				Ratio = 0.0,
				Demand = "—",
				Capacity = "—",
				CompareText = "Được giằng liên tục",
				State = SteelBeamCheckState.NotRequired,
				Note = "Cánh nén được tấm cứng liên tục liên kết và giữ chuyển vị ngang/xoay."
			};
		}
		double num = steelBeamInput_0.HeightMm - steelBeamInput_0.FlangeThicknessMm;
		double num2 = steelBeamInput_0.EffectiveLengthM * 1000.0 / steelBeamInput_0.FlangeWidthMm * Math.Sqrt(double_0 / steelBeamInput_0.ElasticModulusMpa);
		steelBeamCheckResult_0.LambdaB = num2;
		double num3 = num / steelBeamInput_0.FlangeWidthMm;
		double num4 = steelBeamInput_0.FlangeWidthMm / steelBeamInput_0.FlangeThicknessMm;
		bool flag = num3 >= 1.0 && num3 <= 6.0 && num4 <= 35.0 && !(Math.Abs(steelBeamInput_0.MinorMomentKnm) > 1E-09) && Math.Abs(steelBeamInput_0.BimomentKnm2) <= 1E-09 && Math.Abs(steelBeamInput_0.AxialForceKn) <= 1E-09;
		double num5 = Math.Max(15.0, num4);
		double num6 = steelBeamInput_0.FlangeWidthMm / num;
		SteelBeamLoadPosition loadPosition = steelBeamInput_0.LoadPosition;
		double num7;
		if (loadPosition == SteelBeamLoadPosition.BottomFlange)
		{
			num7 = 0.57 + 0.0032 * num5 + (0.92 - 0.02 * num5) * num6;
		}
		else
		{
			num7 = ((loadPosition != SteelBeamLoadPosition.BetweenBracesOrPureBending) ? (0.35 + 0.0032 * num5 + (0.76 - 0.02 * num5) * num6) : (0.41 + 0.0032 * num5 + (0.73 - 0.016 * num5) * num6));
		}
		double num8 = Math.Abs(steelBeamInput_0.MajorMomentKnm) * 1000000.0 / steelBeamSectionProperties_0.WxMm3;
		if (num8 > 1E-09 && num8 < double_0)
		{
			num7 *= Math.Sqrt(double_0 / num8);
		}
		steelBeamCheckResult_0.LambdaUb = num7;
		if (!flag || !(num2 <= num7))
		{
			if (steelBeamInput_0.Psi > 1E-09)
			{
				double num9 = ((steelBeamInput_0.SectionKind != SteelBeamSectionKind.Rolled) ? num : steelBeamInput_0.HeightMm);
				double num10 = steelBeamInput_0.Psi * steelBeamSectionProperties_0.IyMm4 / steelBeamSectionProperties_0.IxMm4 * Math.Pow(num9 / (steelBeamInput_0.EffectiveLengthM * 1000.0), 2.0) * steelBeamInput_0.ElasticModulusMpa / double_0;
				double num11 = ((num10 > 0.85) ? Math.Min(1.0, 0.68 + 0.21 * num10) : num10);
				steelBeamCheckResult_0.PhiB = num11;
				if (num11 > 1E-09)
				{
					double num12 = double_0 * steelBeamInput_0.GammaC;
					double num13 = Math.Abs(steelBeamInput_0.AxialForceKn) * 1000.0;
					double num14 = ((steelBeamSectionProperties_0.AreaMm2 <= 0.0) ? 0.0 : (num13 / steelBeamSectionProperties_0.AreaMm2));
					double num15 = ((num12 <= 0.0) ? 0.0 : (num14 / num12));
					double num16 = num11 * steelBeamSectionProperties_0.WxMm3 * num12 / 1000000.0;
					double num17 = ((num16 <= 0.0) ? 0.0 : (Math.Abs(steelBeamInput_0.MajorMomentKnm) / num16));
					double num18 = Math.Abs(steelBeamInput_0.MinorMomentKnm) * 1000000.0 / (steelBeamSectionProperties_0.WyMm3 * num12);
					double num19 = Math.Abs(steelBeamInput_0.BimomentKnm2) * 1000000000.0 * steelBeamSectionProperties_0.MaxSectorialCoordinateMm2 / (steelBeamSectionProperties_0.WarpingConstantMm6 * num12);
					double num20 = num17 + num18 + num19 + num15;
					string text = ((num15 <= 0.001) ? $"φ1 = {num10:F3}; φb = {num11:F3}; ψ = {steelBeamInput_0.Psi:F3} (theo Bảng F.1/F.2)." : $"φ1 = {num10:F3}; φb = {num11:F3}; kể đến lực nén N/(A[f]) = {num15:F3}.");
					return mstxAXfGCZI("2.1", "Ổn định tổng thể", "η (Kiểm tra η ≤ 1)", "η = (|Mx|/(φb·Wx) + |My|/Wy + |B|·ω/Iw + |N|/A)/(fyd·γc)", $"η = {num17:F3} + {num18:F3} + {num19:F3} + {num15:F3} = {num20:F3} ≤ 1", "—", "TCVN 5575:2024 (8.4.1, CT 69)", num20, $"{num20:F3}", "1.000", text + " Bao trị tuyệt đối các thành phần; lực dọc được cộng bảo thủ, không thay thế kiểm tra Điều 9.");
				}
				return new SteelBeamCheckItem
				{
					Index = "2.1",
					Name = "Ổn định tổng thể",
					Symbol = "φb (Kiểm tra theo Phụ lục F)",
					Formula = "MEd ≤ Mb,Rd = φb · Wx · fyd · γc",
					Substitution = "φb lỗi",
					Unit = "kNm",
					Clause = "TCVN 5575:2024 (8.4.1)",
					State = SteelBeamCheckState.Review,
					Note = "φb không hợp lệ; kiểm tra lại ψ, Lef và đặc trưng tiết diện."
				};
			}
			return new SteelBeamCheckItem
			{
				Index = "2.1",
				Name = "Ổn định tổng thể",
				Symbol = "φb (Kiểm tra theo Phụ lục F)",
				Formula = "MEd ≤ Mb,Rd = φb · Wx · fyd · γc",
				Substitution = "Chưa nhập ψ",
				Unit = "kNm",
				Clause = "TCVN 5575:2024 (8.4.1)",
				State = SteelBeamCheckState.Review,
				Note = "Cần nhập ψ theo Bảng F.1 hoặc F.2 để xác định φb."
			};
		}
		return new SteelBeamCheckItem
		{
			Index = "2.1",
			Name = "Ổn định tổng thể",
			Symbol = "λb (Kiểm tra λb ≤ λub)",
			Formula = "λb = (Lef / bf) · √(fyd / E)",
			Substitution = $"λb = {num2:F2} ≤ [λub] = {num7:F2} (Bảng 12 TCVN 5575:2024)",
			Unit = "—",
			Clause = "TCVN 5575:2024 (8.4.4 b)",
			Ratio = num2 / num7,
			Demand = $"{num2:F2}",
			Capacity = $"[λub] = {num7:F2}",
			CompareText = $"{num2:F2} ≤ {num7:F2}",
			State = SteelBeamCheckState.NotRequired,
			Note = "Độ mảnh cánh nén thỏa điều kiện miễn kiểm tra ổn định tổng thể."
		};
	}

	private static SteelBeamCheckItem tDbxAQpgRHU(SteelBeamInput steelBeamInput_0, SteelBeamSectionProperties steelBeamSectionProperties_0, double double_0)
	{
		double num = (steelBeamInput_0.FlangeWidthMm - steelBeamInput_0.WebThicknessMm) / 2.0;
		double num2 = num / steelBeamInput_0.FlangeThicknessMm * Math.Sqrt(double_0 / steelBeamInput_0.ElasticModulusMpa);
		double val = (Math.Abs(steelBeamInput_0.MajorMomentKnm) * 1000000.0 / steelBeamSectionProperties_0.WxMm3 + Math.Abs(steelBeamInput_0.MinorMomentKnm) * 1000000.0 / steelBeamSectionProperties_0.WyMm3 + Math.Abs(steelBeamInput_0.BimomentKnm2) * 1000000000.0 * steelBeamSectionProperties_0.MaxSectorialCoordinateMm2 / steelBeamSectionProperties_0.WarpingConstantMm6 + Math.Abs(steelBeamInput_0.AxialForceKn) * 1000.0 / steelBeamSectionProperties_0.AreaMm2) / steelBeamInput_0.GammaC;
		val = Math.Min(Math.Max(val, 1E-09), double_0);
		double num3 = 0.5 * Math.Sqrt(double_0 / val);
		double double_1 = num2 / num3;
		string string_ = $"λf = ({num:F1} / {steelBeamInput_0.FlangeThicknessMm:F1}) × √({double_0:F0}/{steelBeamInput_0.ElasticModulusMpa:F0}) = {num2:F3} ≤ [λuf] = 0.5×√({double_0:F0}/{val:F1}) = {num3:F3}";
		return mstxAXfGCZI("3.1", "Ổn định cánh nén", "λf (Kiểm tra λf ≤ λuf)", "λf = (bef / tf) · √(fyd / E)", string_, "—", "TCVN 5575:2024 (8.5.18)", double_1, $"{num2:F3}", $"[λuf] = {num3:F3}", $"bef = {num:F1} mm; σc = {val:F2} MPa.");
	}

	private static SteelBeamCheckItem GMIxA6fFXRZ(SteelBeamInput steelBeamInput_0, SteelBeamSectionProperties steelBeamSectionProperties_0, double double_0)
	{
		double num = steelBeamSectionProperties_0.WebHeightMm / steelBeamInput_0.WebThicknessMm * Math.Sqrt(double_0 / steelBeamInput_0.ElasticModulusMpa);
		bool flag;
		double num2;
		if (flag = steelBeamInput_0.HasConcentratedLocalStress || Math.Abs(steelBeamInput_0.LocalStressMpa) > 1E-09)
		{
			num2 = 2.5;
		}
		else
		{
			num2 = ((!steelBeamInput_0.DoubleSidedFlangeWeld) ? 3.2 : 3.5);
		}
		string text = $"λw = ({steelBeamSectionProperties_0.WebHeightMm:F0} / {steelBeamInput_0.WebThicknessMm:F1}) × √({double_0:F0}/{steelBeamInput_0.ElasticModulusMpa:F0}) = {num:F3}; giới hạn miễn kiểm tra [λuw] = {num2:F3}";
		double num3 = num / num2;
		if (num3 > 1.0 || !steelBeamInput_0.WebStiffenerRequirementsVerified || (flag && !steelBeamInput_0.DoubleSidedFlangeWeld))
		{
			return new SteelBeamCheckItem
			{
				Index = "3.2",
				Name = "Ổn định bản bụng",
				Symbol = "λw (Điều kiện miễn kiểm tra ô bản)",
				Formula = "λw = (hw/tw)·√(fyd/E); kiểm tra điều kiện 8.5.1 và cấu tạo sườn",
				Substitution = text,
				Unit = "—",
				Clause = "TCVN 5575:2024 (8.5.1 đến 8.5.17)",
				Ratio = null,
				Demand = $"{num:F3}",
				Capacity = $"[λuw,miễn] = {num2:F2}",
				CompareText = "Chưa đủ điều kiện kết luận",
				State = SteelBeamCheckState.Review,
				Note = ((num3 <= 1.0 && (!flag || steelBeamInput_0.DoubleSidedFlangeWeld)) ? "Thỏa giới hạn độ mảnh nhưng chưa xác nhận yêu cầu cấu tạo sườn (kể cả sườn gối) theo 8.5.9/8.5.11/8.5.12." : "Cần kiểm toán ô bản theo 8.5.2–8.5.17 với M, V, σloc và kích thước/cấu tạo sườn thực tế. Module chưa thực hiện kiểm toán này; không dùng ngưỡng 5.02 để kết luận.")
			};
		}
		return mstxAXfGCZI("3.2", "Ổn định bản bụng", "λw (Kiểm tra λw ≤ λuw)", "λw = (hw / tw) · √(fyd / E)", text, "—", "TCVN 5575:2024 (8.5.1)", num3, $"{num:F3}", $"[λuw] = {num2:F3}", "Thỏa giới hạn miễn kiểm tra ô bản; người dùng đã xác nhận cấu tạo sườn theo 8.5.9/8.5.11/8.5.12.");
	}

	private static SteelBeamCheckItem IJfxAr9ZDIZ(SteelBeamInput steelBeamInput_0, SteelBeamSectionProperties steelBeamSectionProperties_0)
	{
		if (!(steelBeamInput_0.ServiceUniformLoadKnM > 1E-09) || !(steelBeamInput_0.DeflectionLimitRatio > 1E-09))
		{
			return new SteelBeamCheckItem
			{
				Index = "4.1",
				Name = "Độ võng",
				Symbol = "f (Kiểm tra f ≤ [f])",
				Formula = "f = (5 · q · L⁴) / (384 · E · Ix)",
				Substitution = "Chưa nhập tải sử dụng q",
				Unit = "mm",
				Clause = "TTGH sử dụng / TCVN 2737:2023",
				State = SteelBeamCheckState.NotChecked,
				Note = "Nhập tải phân bố sử dụng q và mẫu số giới hạn L/n để kiểm tra."
			};
		}
		double serviceUniformLoadKnM = steelBeamInput_0.ServiceUniformLoadKnM;
		double num = steelBeamInput_0.SpanM * 1000.0;
		double num2 = 5.0 * serviceUniformLoadKnM * Math.Pow(num, 4.0) / (384.0 * steelBeamInput_0.ElasticModulusMpa * steelBeamSectionProperties_0.IxMm4);
		double num3 = num / steelBeamInput_0.DeflectionLimitRatio;
		double double_ = num2 / num3;
		string string_ = $"f = 5 × {serviceUniformLoadKnM:F1} × {num:F0}⁴ / (384 × {steelBeamInput_0.ElasticModulusMpa:F0} × {steelBeamSectionProperties_0.IxMm4 / 10000.0:F0}×10⁴) = {num2:F2} mm ≤ [f] = L/{steelBeamInput_0.DeflectionLimitRatio:F0} = {num3:F2} mm";
		return mstxAXfGCZI("4.1", "Độ võng", "f (Kiểm tra f ≤ [f])", "f = (5 · q · L⁴) / (384 · E · Ix)", string_, "mm", "TTGH sử dụng / TCVN 2737:2023", double_, $"{num2:F2}", $"[f] = {num3:F2}", "Công thức dầm đơn giản chịu tải phân bố đều; giới hạn do người dùng lựa chọn.");
	}

	private static SteelBeamCheckItem mstxAXfGCZI(string string_0, string string_1, string string_2, string string_3, string string_4, string string_5, string string_6, double double_0, string string_7, string string_8, string string_9)
	{
		return new SteelBeamCheckItem
		{
			Index = string_0,
			Name = string_1,
			Symbol = string_2,
			Formula = string_3,
			Substitution = string_4,
			Unit = string_5,
			Clause = string_6,
			Ratio = double_0,
			Demand = string_7,
			Capacity = string_8,
			CompareText = $"{string_7} {((double_0 > 1.0) ? "> " : "≤")} {string_8}",
			Note = string_9,
			State = ((double_0 > 1.0) ? SteelBeamCheckState.Fail : SteelBeamCheckState.Pass)
		};
	}

	private static double NvFxA0Ar90J(SteelBeamInput steelBeamInput_0, SteelBeamSectionProperties steelBeamSectionProperties_0, double double_0)
	{
		double num = steelBeamSectionProperties_0.WebHeightMm / 2.0;
		double num2 = num + steelBeamInput_0.FlangeThicknessMm / 2.0;
		double num3 = steelBeamInput_0.FlangeWidthMm * steelBeamInput_0.FlangeThicknessMm * num2;
		double num4 = Math.Max(0.0, num - double_0);
		double num5 = (num + double_0) / 2.0;
		return num3 + steelBeamInput_0.WebThicknessMm * num4 * num5;
	}

	private static void gCSxA2IKW9k(SteelBeamInput steelBeamInput_0, SteelBeamSectionProperties steelBeamSectionProperties_0, SteelBeamCheckResult steelBeamCheckResult_0)
	{
		List<SteelBeamCalcStep> list = new List<SteelBeamCalcStep>();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("=== THUYẾT MINH KIỂM TOÁN DẦM THÉP CHỮ I/H THEO TCVN 5575:2024 ===");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder2);
		handler.AppendLiteral("Cấu kiện: ");
		handler.AppendFormatted(steelBeamInput_0.BeamName);
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(33, 2, stringBuilder2);
		handler.AppendLiteral("Kết luận tổng thể: ");
		handler.AppendFormatted(steelBeamCheckResult_0.OverallText);
		handler.AppendLiteral(" | Max Ratio: ");
		handler.AppendFormatted(steelBeamCheckResult_0.MaxRatio, "P1");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder.AppendLine();
		double value = steelBeamInput_0.HeightMm - 2.0 * steelBeamInput_0.FlangeThicknessMm;
		_ = steelBeamInput_0.HeightMm;
		_ = steelBeamInput_0.FlangeThicknessMm;
		SteelBeamCalcStep u73027xFpuFLlgJ3JtF9 = new SteelBeamCalcStep
		{
			Index = "1",
			Title = "Đặc trưng hình học tiết diện & khối lượng",
			Clause = "TCVN 5575:2024",
			Formula = "A = 2·bf·tf + hw·tw;  Ix = 2·(bf·tf³/12 + bf·tf·(h0/2)²) + tw·hw³/12;  Wx = 2·Ix/h;  Wy = 2·Iy/bf",
			Substitution = $"h = {steelBeamInput_0.HeightMm:F0} mm; bf = {steelBeamInput_0.FlangeWidthMm:F0} mm; tw = {steelBeamInput_0.WebThicknessMm:F1} mm; tf = {steelBeamInput_0.FlangeThicknessMm:F1} mm; hw = {value:F1} mm\nA = {steelBeamSectionProperties_0.AreaMm2 / 100.0:F1} cm²; Ix = {steelBeamSectionProperties_0.IxMm4 / 10000.0:F1} cm⁴; Iy = {steelBeamSectionProperties_0.IyMm4 / 10000.0:F1} cm⁴; Wx = {steelBeamSectionProperties_0.WxMm3 / 1000.0:F1} cm³; Wy = {steelBeamSectionProperties_0.WyMm3 / 1000.0:F1} cm³\nSx = {steelBeamSectionProperties_0.FirstMomentAtNeutralAxisMm3 / 1000.0:F1} cm³; It = {steelBeamSectionProperties_0.TorsionConstantMm4 / 10000.0:F2} cm⁴; Iw = {steelBeamSectionProperties_0.WarpingConstantMm6 / 1000000.0:F2} cm⁶",
			Evaluation = $"Khối lượng đơn vị: ~{steelBeamSectionProperties_0.AreaMm2 * 0.00785:F1} kg/m; Chiều dài nhịp L = {steelBeamInput_0.SpanM:F2} m; Lef = {steelBeamInput_0.EffectiveLengthM:F2} m",
			State = SteelBeamCheckState.Pass
		};
		list.Add(u73027xFpuFLlgJ3JtF9);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(4, 1, stringBuilder2);
		handler.AppendLiteral("[1] ");
		handler.AppendFormatted(u73027xFpuFLlgJ3JtF9.Title);
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(2, 1, stringBuilder2);
		handler.AppendLiteral("  ");
		handler.AppendFormatted(u73027xFpuFLlgJ3JtF9.Substitution.Replace("\n", "\n  "));
		stringBuilder6.AppendLine(ref handler);
		stringBuilder.AppendLine();
		SteelBeamCalcStep u73027xFpuFLlgJ3JtF10 = new SteelBeamCalcStep
		{
			Index = "2",
			Title = "Cường độ tính toán của vật liệu thép",
			Clause = "Mục 4 & Bảng 4, 5",
			Formula = "fyd = fy / γm;   fv = 0.58 · fyd",
			Substitution = $"fy = {steelBeamInput_0.FyMpa:F1} MPa; γm = {steelBeamInput_0.GammaM:F2}  →  fyd = {steelBeamCheckResult_0.FydMpa:F2} MPa\nfv = 0.58 × {steelBeamCheckResult_0.FydMpa:F2} = {steelBeamCheckResult_0.FvMpa:F2} MPa; γc = {steelBeamInput_0.GammaC:F2}; E = {steelBeamInput_0.ElasticModulusMpa:F0} MPa",
			Evaluation = $"Cường độ tính toán kéo/nén fyd·γc = {steelBeamCheckResult_0.FydMpa * steelBeamInput_0.GammaC:F2} MPa; Cắt fv·γc = {steelBeamCheckResult_0.FvMpa * steelBeamInput_0.GammaC:F2} MPa",
			State = SteelBeamCheckState.Pass
		};
		list.Add(u73027xFpuFLlgJ3JtF10);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(4, 1, stringBuilder2);
		handler.AppendLiteral("[2] ");
		handler.AppendFormatted(u73027xFpuFLlgJ3JtF10.Title);
		stringBuilder7.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(2, 1, stringBuilder2);
		handler.AppendLiteral("  ");
		handler.AppendFormatted(u73027xFpuFLlgJ3JtF10.Substitution.Replace("\n", "\n  "));
		stringBuilder8.AppendLine(ref handler);
		stringBuilder.AppendLine();
		SteelBeamCheckItem steelBeamCheckItem = steelBeamCheckResult_0.Checks.FirstOrDefault((SteelBeamCheckItem c) => c.Index == "1.1");
		if (steelBeamCheckItem != null)
		{
			SteelBeamCalcStep u73027xFpuFLlgJ3JtF11 = new SteelBeamCalcStep
			{
				Index = "3",
				Title = "Kiểm tra độ bền chịu uốn (kể cả lực dọc nhỏ theo CT 42)",
				Clause = steelBeamCheckItem.Clause,
				Formula = "σ = (N / A) + (Mx / Wx) + (My / Wy) + (B·ω / Iw) ≤ fyd · γc",
				Substitution = steelBeamCheckItem.Substitution,
				Evaluation = $"Tỷ số ứng suất: Ratio = {steelBeamCheckItem.Ratio:F3} ({steelBeamCheckItem.Ratio * 100.0:F1}%)  →  {steelBeamCheckItem.StatusText}",
				State = steelBeamCheckItem.State,
				Note = steelBeamCheckItem.Note
			};
			list.Add(u73027xFpuFLlgJ3JtF11);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(7, 2, stringBuilder2);
			handler.AppendLiteral("[3] ");
			handler.AppendFormatted(u73027xFpuFLlgJ3JtF11.Title);
			handler.AppendLiteral(" (");
			handler.AppendFormatted(u73027xFpuFLlgJ3JtF11.Clause);
			handler.AppendLiteral(")");
			stringBuilder9.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder10 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
			handler.AppendLiteral("  Công thức: ");
			handler.AppendFormatted(u73027xFpuFLlgJ3JtF11.Formula);
			stringBuilder10.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder11 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
			handler.AppendLiteral("  Tính toán: ");
			handler.AppendFormatted(u73027xFpuFLlgJ3JtF11.Substitution);
			stringBuilder11.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder12 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
			handler.AppendLiteral("  Đánh giá : ");
			handler.AppendFormatted(u73027xFpuFLlgJ3JtF11.Evaluation);
			stringBuilder12.AppendLine(ref handler);
			stringBuilder.AppendLine();
		}
		SteelBeamCheckItem steelBeamCheckItem2 = steelBeamCheckResult_0.Checks.FirstOrDefault((SteelBeamCheckItem c) => c.Index == "1.2");
		if (steelBeamCheckItem2 != null)
		{
			SteelBeamCalcStep u73027xFpuFLlgJ3JtF12 = new SteelBeamCalcStep
			{
				Index = "4",
				Title = "Kiểm tra độ bền chịu cắt",
				Clause = steelBeamCheckItem2.Clause,
				Formula = "τ = (V · Sx) / (Ix · tw) ≤ fv · γc",
				Substitution = $"τ = ({Math.Abs(steelBeamInput_0.ShearForceKn):F2}×10³ × {steelBeamSectionProperties_0.FirstMomentAtNeutralAxisMm3:F0}) / ({steelBeamSectionProperties_0.IxMm4:F0} × {steelBeamInput_0.WebThicknessMm:F1}) = {steelBeamCheckItem2.Demand} ≤ {steelBeamCheckItem2.Capacity}",
				Evaluation = $"Tỷ số ứng suất cắt: Ratio = {steelBeamCheckItem2.Ratio:F3} ({steelBeamCheckItem2.Ratio * 100.0:F1}%)  →  {steelBeamCheckItem2.StatusText}",
				State = steelBeamCheckItem2.State,
				Note = steelBeamCheckItem2.Note
			};
			list.Add(u73027xFpuFLlgJ3JtF12);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder13 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(7, 2, stringBuilder2);
			handler.AppendLiteral("[4] ");
			handler.AppendFormatted(u73027xFpuFLlgJ3JtF12.Title);
			handler.AppendLiteral(" (");
			handler.AppendFormatted(u73027xFpuFLlgJ3JtF12.Clause);
			handler.AppendLiteral(")");
			stringBuilder13.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder14 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
			handler.AppendLiteral("  Công thức: ");
			handler.AppendFormatted(u73027xFpuFLlgJ3JtF12.Formula);
			stringBuilder14.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder15 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
			handler.AppendLiteral("  Tính toán: ");
			handler.AppendFormatted(u73027xFpuFLlgJ3JtF12.Substitution);
			stringBuilder15.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder16 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
			handler.AppendLiteral("  Đánh giá : ");
			handler.AppendFormatted(u73027xFpuFLlgJ3JtF12.Evaluation);
			stringBuilder16.AppendLine(ref handler);
			stringBuilder.AppendLine();
		}
		SteelBeamCheckItem steelBeamCheckItem3 = steelBeamCheckResult_0.Checks.FirstOrDefault((SteelBeamCheckItem c) => c.Index == "1.3");
		if (steelBeamCheckItem3 != null)
		{
			SteelBeamCalcStep u73027xFpuFLlgJ3JtF13 = new SteelBeamCalcStep
			{
				Index = "5",
				Title = "Kiểm tra ứng suất tương đương trong bản bụng (Uốn kết hợp Cắt)",
				Clause = steelBeamCheckItem3.Clause,
				Formula = "σtd = √(σx² - σx·σy + σy² + 3τ²) ≤ 1.15 · fyd · γc",
				Substitution = $"Quét 101 điểm dọc chiều cao bản bụng hw = {value:F1} mm và tại mép bản bụng. Tỷ số ứng suất max = {steelBeamCheckItem3.Demand} / {steelBeamCheckItem3.Capacity}" + ((!steelBeamInput_0.HasConcentratedLocalStress && Math.Abs(steelBeamInput_0.LocalStressMpa) <= 1E-09) ? "; Không có tải tập trung cục bộ" : $"; σloc = {steelBeamInput_0.LocalStressMpa:F2} MPa"),
				Evaluation = $"Tỷ số tương đương: Ratio = {steelBeamCheckItem3.Ratio:F3} ({steelBeamCheckItem3.Ratio * 100.0:F1}%)  →  {steelBeamCheckItem3.StatusText}",
				State = steelBeamCheckItem3.State,
				Note = steelBeamCheckItem3.Note
			};
			list.Add(u73027xFpuFLlgJ3JtF13);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder17 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(7, 2, stringBuilder2);
			handler.AppendLiteral("[5] ");
			handler.AppendFormatted(u73027xFpuFLlgJ3JtF13.Title);
			handler.AppendLiteral(" (");
			handler.AppendFormatted(u73027xFpuFLlgJ3JtF13.Clause);
			handler.AppendLiteral(")");
			stringBuilder17.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder18 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
			handler.AppendLiteral("  Công thức: ");
			handler.AppendFormatted(u73027xFpuFLlgJ3JtF13.Formula);
			stringBuilder18.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder19 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
			handler.AppendLiteral("  Tính toán: ");
			handler.AppendFormatted(u73027xFpuFLlgJ3JtF13.Substitution);
			stringBuilder19.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder20 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
			handler.AppendLiteral("  Đánh giá : ");
			handler.AppendFormatted(u73027xFpuFLlgJ3JtF13.Evaluation);
			stringBuilder20.AppendLine(ref handler);
			stringBuilder.AppendLine();
		}
		SteelBeamCheckItem steelBeamCheckItem4 = steelBeamCheckResult_0.Checks.FirstOrDefault((SteelBeamCheckItem c) => c.Index == "2.1");
		if (steelBeamCheckItem4 != null)
		{
			SteelBeamCalcStep u73027xFpuFLlgJ3JtF14 = new SteelBeamCalcStep
			{
				Index = "6",
				Title = "Kiểm tra ổn định tổng thể ngoài mặt phẳng uốn",
				Clause = steelBeamCheckItem4.Clause,
				Formula = steelBeamCheckItem4.Formula,
				Substitution = steelBeamCheckItem4.Substitution,
				Evaluation = ((!steelBeamCheckItem4.Ratio.HasValue) ? ("Trạng thái: " + steelBeamCheckItem4.StatusText) : $"Tỷ số ổn định: Ratio = {steelBeamCheckItem4.Ratio:F3} ({steelBeamCheckItem4.Ratio * 100.0:F1}%)  →  {steelBeamCheckItem4.StatusText}"),
				State = steelBeamCheckItem4.State,
				Note = steelBeamCheckItem4.Note
			};
			list.Add(u73027xFpuFLlgJ3JtF14);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder21 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(7, 2, stringBuilder2);
			handler.AppendLiteral("[6] ");
			handler.AppendFormatted(u73027xFpuFLlgJ3JtF14.Title);
			handler.AppendLiteral(" (");
			handler.AppendFormatted(u73027xFpuFLlgJ3JtF14.Clause);
			handler.AppendLiteral(")");
			stringBuilder21.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder22 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
			handler.AppendLiteral("  Công thức: ");
			handler.AppendFormatted(u73027xFpuFLlgJ3JtF14.Formula);
			stringBuilder22.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder23 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
			handler.AppendLiteral("  Tính toán: ");
			handler.AppendFormatted(u73027xFpuFLlgJ3JtF14.Substitution);
			stringBuilder23.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder24 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
			handler.AppendLiteral("  Đánh giá : ");
			handler.AppendFormatted(u73027xFpuFLlgJ3JtF14.Evaluation);
			stringBuilder24.AppendLine(ref handler);
			stringBuilder.AppendLine();
		}
		SteelBeamCheckItem steelBeamCheckItem5 = steelBeamCheckResult_0.Checks.FirstOrDefault((SteelBeamCheckItem c) => c.Index == "3.1");
		SteelBeamCheckItem steelBeamCheckItem6 = steelBeamCheckResult_0.Checks.FirstOrDefault((SteelBeamCheckItem c) => c.Index == "3.2");
		SteelBeamCalcStep u73027xFpuFLlgJ3JtF15;
		object obj;
		if (steelBeamCheckItem5 != null || steelBeamCheckItem6 != null)
		{
			string text = ((steelBeamCheckItem5 != null) ? $"Cánh nén: {steelBeamCheckItem5.Demand} ≤ {steelBeamCheckItem5.Capacity} (Ratio={steelBeamCheckItem5.Ratio:F3}) → {steelBeamCheckItem5.StatusText}" : "");
			string text2 = ((steelBeamCheckItem6 != null) ? $"Bản bụng: {steelBeamCheckItem6.Demand}; {steelBeamCheckItem6.Capacity} → {steelBeamCheckItem6.StatusText}" : "");
			SteelBeamCheckState state = (((steelBeamCheckItem5 != null && steelBeamCheckItem5.State == SteelBeamCheckState.Fail) || (steelBeamCheckItem6 != null && steelBeamCheckItem6.State == SteelBeamCheckState.Fail)) ? SteelBeamCheckState.Fail : (((steelBeamCheckItem5 != null && steelBeamCheckItem5.State == SteelBeamCheckState.Review) || (steelBeamCheckItem6 != null && steelBeamCheckItem6.State == SteelBeamCheckState.Review)) ? SteelBeamCheckState.Review : SteelBeamCheckState.Pass));
			u73027xFpuFLlgJ3JtF15 = new SteelBeamCalcStep
			{
				Index = "7",
				Title = "Kiểm tra ổn định cục bộ (Bản cánh & Bản bụng)",
				Clause = "Điều 8.5 (8.5.1, 8.5.9 & 8.5.18)",
				Formula = "Cánh nén: λf = (bef/tf)·√(fyd/E) ≤ λuf; bản bụng: kiểm tra điều kiện miễn 8.5.1 và cấu tạo sườn; ngoài phạm vi cần kiểm toán ô bản.",
				Substitution = text + "\n" + text2,
				Evaluation = "Cánh nén: " + ((steelBeamCheckItem5 == null) ? "—" : steelBeamCheckItem5.StatusText) + "; Bản bụng: " + ((steelBeamCheckItem6 == null) ? "—" : steelBeamCheckItem6.StatusText),
				State = state
			};
			if (steelBeamCheckItem6 != null)
			{
				obj = steelBeamCheckItem6.Note;
				if (obj != null)
				{
					goto IL_0a0d;
				}
			}
			else
			{
				obj = null;
			}
			obj = "Kiểm tra theo đúng tiêu chuẩn TCVN 5575:2024 Mục 8.5.";
			goto IL_0a0d;
		}
		goto IL_0aed;
		IL_0aed:
		SteelBeamCheckItem steelBeamCheckItem7 = steelBeamCheckResult_0.Checks.FirstOrDefault((SteelBeamCheckItem c) => c.Index == "4.1");
		if (steelBeamCheckItem7 != null)
		{
			SteelBeamCalcStep u73027xFpuFLlgJ3JtF16 = new SteelBeamCalcStep
			{
				Index = "8",
				Title = "Kiểm tra độ võng theo trạng thái giới hạn sử dụng (SLS)",
				Clause = steelBeamCheckItem7.Clause,
				Formula = "f = (5 · q · L⁴) / (384 · E · Ix) ≤ [f] = L / n",
				Substitution = ((steelBeamInput_0.ServiceUniformLoadKnM <= 0.0) ? "Chưa nhập tải phân bố sử dụng q; kiểm tra ở trạng thái chờ." : $"q = {steelBeamInput_0.ServiceUniformLoadKnM:F2} kN/m; L = {steelBeamInput_0.SpanM:F2} m; [f] = L / {steelBeamInput_0.DeflectionLimitRatio:F0} → {steelBeamCheckItem7.Demand} ≤ {steelBeamCheckItem7.Capacity}"),
				Evaluation = ((!steelBeamCheckItem7.Ratio.HasValue) ? ("Trạng thái: " + steelBeamCheckItem7.StatusText) : $"Tỷ số độ võng: Ratio = {steelBeamCheckItem7.Ratio:F3} ({steelBeamCheckItem7.Ratio * 100.0:F1}%)  →  {steelBeamCheckItem7.StatusText}"),
				State = steelBeamCheckItem7.State,
				Note = steelBeamCheckItem7.Note
			};
			list.Add(u73027xFpuFLlgJ3JtF16);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder25 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(7, 2, stringBuilder2);
			handler.AppendLiteral("[8] ");
			handler.AppendFormatted(u73027xFpuFLlgJ3JtF16.Title);
			handler.AppendLiteral(" (");
			handler.AppendFormatted(u73027xFpuFLlgJ3JtF16.Clause);
			handler.AppendLiteral(")");
			stringBuilder25.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder26 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
			handler.AppendLiteral("  Tính toán: ");
			handler.AppendFormatted(u73027xFpuFLlgJ3JtF16.Substitution);
			stringBuilder26.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder27 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
			handler.AppendLiteral("  Đánh giá : ");
			handler.AppendFormatted(u73027xFpuFLlgJ3JtF16.Evaluation);
			stringBuilder27.AppendLine(ref handler);
			stringBuilder.AppendLine();
		}
		steelBeamCheckResult_0.ExplanationSteps = list;
		steelBeamCheckResult_0.FullExplanationText = stringBuilder.ToString();
		return;
		IL_0a0d:
		u73027xFpuFLlgJ3JtF15.Note = (string)obj;
		SteelBeamCalcStep u73027xFpuFLlgJ3JtF17 = u73027xFpuFLlgJ3JtF15;
		list.Add(u73027xFpuFLlgJ3JtF17);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder28 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(7, 2, stringBuilder2);
		handler.AppendLiteral("[7] ");
		handler.AppendFormatted(u73027xFpuFLlgJ3JtF17.Title);
		handler.AppendLiteral(" (");
		handler.AppendFormatted(u73027xFpuFLlgJ3JtF17.Clause);
		handler.AppendLiteral(")");
		stringBuilder28.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder29 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(2, 1, stringBuilder2);
		handler.AppendLiteral("  ");
		handler.AppendFormatted(u73027xFpuFLlgJ3JtF17.Substitution.Replace("\n", "\n  "));
		stringBuilder29.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder30 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
		handler.AppendLiteral("  Đánh giá : ");
		handler.AppendFormatted(u73027xFpuFLlgJ3JtF17.Evaluation);
		stringBuilder30.AppendLine(ref handler);
		stringBuilder.AppendLine();
		goto IL_0aed;
	}

	private static string FedxAfSihC8(double double_0)
	{
		return $"{double_0:F2} MPa";
	}

	public static bool aWlxAIx3yeH(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		if (!new double[6] { double_0, double_1, double_2, double_3, double_4, double_5 }.All((double x) => !double.IsNaN(x) && !double.IsInfinity(x) && x > 0.0) || double_0 <= 2.0 * double_2 || !(double_1 > double_3) || !(Math.Abs(double_1 - double_4) <= 1E-06 * double_1))
		{
			return false;
		}
		return Math.Abs(double_2 - double_5) <= 1E-06 * double_2;
	}

	private static void Validate(SteelBeamInput input)
	{
		List<string> list = new List<string>();
		if (new double[21]
		{
			input.HeightMm, input.HeightMmStart, input.HeightMmEnd, input.FlangeWidthMm, input.WebThicknessMm, input.FlangeThicknessMm, input.SpanM, input.EffectiveLengthM, input.FyMpa, input.ElasticModulusMpa,
			input.GammaM, input.GammaC, input.AxialForceKn, input.ShearForceKn, input.MajorMomentKnm, input.MinorMomentKnm, input.BimomentKnm2, input.LocalStressMpa, input.ServiceUniformLoadKnM, input.DeflectionLimitRatio,
			input.Psi
		}.Any((double x) => double.IsNaN(x) || double.IsInfinity(x)))
		{
			list.Add("Dữ liệu phải là số hữu hạn");
		}
		if (!(Math.Abs(input.HeightMmStart - input.HeightMm) <= 1E-06) || Math.Abs(input.HeightMmEnd - input.HeightMm) > 1E-06)
		{
			list.Add("Module chỉ hỗ trợ I/H đối xứng có tiết diện không đổi");
		}
		if (!(input.HeightMm > 0.0))
		{
			list.Add("h phải lớn hơn 0");
		}
		if (!(input.FlangeWidthMm > 0.0))
		{
			list.Add("bf phải lớn hơn 0");
		}
		if (!(input.WebThicknessMm > 0.0))
		{
			list.Add("tw phải lớn hơn 0");
		}
		if (!(input.FlangeThicknessMm > 0.0))
		{
			list.Add("tf phải lớn hơn 0");
		}
		if (!(input.HeightMm > 2.0 * input.FlangeThicknessMm))
		{
			list.Add("h phải lớn hơn 2tf");
		}
		if (!(input.FlangeWidthMm > input.WebThicknessMm))
		{
			list.Add("bf phải lớn hơn tw");
		}
		if (!(input.SpanM > 0.0))
		{
			list.Add("L phải lớn hơn 0");
		}
		if (!(input.EffectiveLengthM > 0.0))
		{
			list.Add("Lef phải lớn hơn 0");
		}
		if (!(input.FyMpa > 0.0) || input.ElasticModulusMpa <= 0.0)
		{
			list.Add("fy và E phải lớn hơn 0");
		}
		if (!(input.GammaM > 0.0) || input.GammaC <= 0.0)
		{
			list.Add("γm và γc phải lớn hơn 0");
		}
		if (list.Count > 0)
		{
			throw new ArgumentException(string.Join("; ", list));
		}
	}

	internal static bool ADGrMe6ZlgrGFu7NimyE()
	{
		return hkZBnp6ZexGAG4FZF2hD == null;
	}
}
