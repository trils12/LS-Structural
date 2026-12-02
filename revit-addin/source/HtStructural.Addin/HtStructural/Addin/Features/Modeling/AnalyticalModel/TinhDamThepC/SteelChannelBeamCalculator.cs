using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepC;

public static class SteelChannelBeamCalculator
{
	internal static object oC09QU6cT62hnxYvsVPL;

	public static SteelChannelBeamCheckResult Calculate(SteelChannelBeamInput input)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		Validate(input);
		ChannelSectionProperties channelSectionProperties = EoCx1uZUSdV(input);
		double num = input.FyMpa / input.GammaM;
		double num2 = 0.58 * num;
		SteelChannelBeamCheckResult steelChannelBeamCheckResult2 = new SteelChannelBeamCheckResult
		{
			Section = channelSectionProperties,
			FydMpa = num,
			FvdMpa = num2
		};
		SteelChannelBeamCheckItem steelChannelBeamCheckItem2 = CGNx11dvJVq(input, channelSectionProperties, num2);
		double double_ = 0.0;
		if (double.TryParse(steelChannelBeamCheckItem2.Demand, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			double_ = result;
		}
		SteelChannelBeamCheckItem item = rTOx17bEJ97(input, channelSectionProperties, num);
		steelChannelBeamCheckResult2.Checks.Add(item);
		SteelChannelBeamCheckItem item2 = e47x1OZmYlA(input, channelSectionProperties, num, num2, double_, steelChannelBeamCheckResult2);
		steelChannelBeamCheckResult2.Checks.Add(item2);
		steelChannelBeamCheckResult2.Checks.Add(steelChannelBeamCheckItem2);
		steelChannelBeamCheckResult2.Checks.Add(Nowx1qJ2Mvj(input, channelSectionProperties, num, num2));
		steelChannelBeamCheckResult2.Checks.Add(IiLx1gaOGq6(input, channelSectionProperties, num, steelChannelBeamCheckResult2));
		steelChannelBeamCheckResult2.Checks.Add(TjPx1atbg1R(input, channelSectionProperties, num));
		steelChannelBeamCheckResult2.Checks.Add(Awix1Kbaiwn(input, channelSectionProperties, num));
		steelChannelBeamCheckResult2.Checks.Add(RxSx1EFJJR9(input, channelSectionProperties));
		double num3 = channelSectionProperties.GrossAreaMm2 * num * input.GammaC * 0.001;
		double num4 = ((num3 <= 0.0) ? 0.0 : (Math.Abs(input.AxialForceKn) / num3));
		if (num4 > 0.1)
		{
			steelChannelBeamCheckResult2.Warnings.Add($"Lực dọc N = {input.AxialForceKn:F1} kN chiếm {num4:P1} khả năng chịu nén (> 10%): Cần kiểm tra bổ sung cấu kiện nén uốn theo Điều 9 TCVN 5575:2024.");
		}
		if (!input.ContinuousCompressionFlangeRestraint && input.EffectiveLengthM > 1.5)
		{
			steelChannelBeamCheckResult2.Warnings.Add($"Chiều dài không giằng Ly = {input.EffectiveLengthM:F2} m khá lớn đối với dầm chữ C. Tiết diện chữ C lệch tâm có tâm uốn nằm ngoài bản bụng, rất dễ mất ổn định uốn-xoắn!");
		}
		bool flag = steelChannelBeamCheckResult2.Checks.Any((SteelChannelBeamCheckItem x) => x.State == SteelChannelBeamCheckState.Fail);
		bool flag2 = steelChannelBeamCheckResult2.Checks.Any((SteelChannelBeamCheckItem x) => x.State == SteelChannelBeamCheckState.Review) || num4 > 0.1;
		steelChannelBeamCheckResult2.IsComplete = !flag2;
		steelChannelBeamCheckResult2.IsPass = !flag;
		QkMx1ovO8fj(input, channelSectionProperties, steelChannelBeamCheckResult2);
		return steelChannelBeamCheckResult2;
	}

	public static ChannelSectionProperties EoCx1uZUSdV(SteelChannelBeamInput steelChannelBeamInput_0)
	{
		double heightMm = steelChannelBeamInput_0.HeightMm;
		double flangeWidthMm = steelChannelBeamInput_0.FlangeWidthMm;
		double webThicknessMm = steelChannelBeamInput_0.WebThicknessMm;
		double flangeThicknessMm = steelChannelBeamInput_0.FlangeThicknessMm;
		double num = Math.Max(1.0, heightMm - 2.0 * flangeThicknessMm);
		double flangeOutstandMm = Math.Max(1.0, flangeWidthMm - webThicknessMm);
		double num2 = heightMm - flangeThicknessMm;
		ChannelSectionPreset channelSectionPreset = SteelChannelPresetCatalog.Sections.Find((ChannelSectionPreset s) => s.Name == steelChannelBeamInput_0.SectionPresetName);
		if (channelSectionPreset == null || channelSectionPreset.Name.StartsWith("--") || !(channelSectionPreset.AreaCm2 > 0.0))
		{
			double num3 = num * webThicknessMm;
			double num4 = flangeWidthMm * flangeThicknessMm;
			double num5 = 2.0 * num4 + num3;
			double num6 = webThicknessMm / 2.0;
			double num7 = flangeWidthMm / 2.0;
			double num8 = (num3 * num6 + 2.0 * num4 * num7) / num5;
			double num9 = webThicknessMm * Math.Pow(num, 3.0) / 12.0 + 2.0 * (flangeWidthMm * Math.Pow(flangeThicknessMm, 3.0) / 12.0 + num4 * Math.Pow(num2 / 2.0, 2.0));
			double num10 = num * Math.Pow(webThicknessMm, 3.0) / 12.0 + num3 * Math.Pow(num8 - num6, 2.0);
			double num11 = 2.0 * (flangeThicknessMm * Math.Pow(flangeWidthMm, 3.0) / 12.0 + num4 * Math.Pow(num7 - num8, 2.0));
			double num12 = num10 + num11;
			double wxMm = num9 / (heightMm / 2.0);
			double wyMm = num12 / (flangeWidthMm - num8);
			double firstMomentSxMm = num4 * num2 / 2.0 + webThicknessMm * Math.Pow(num / 2.0, 2.0) / 2.0;
			double flangeFirstMomentMm = num4 * num2 / 2.0;
			double num13 = num12 * Math.Pow(num2, 2.0) / 4.0;
			double warpingModulusWwMm = num13 / (flangeWidthMm * num2 / 4.0);
			double torsionConstantItMm = 28.0 / 75.0 * (2.0 * flangeWidthMm * Math.Pow(flangeThicknessMm, 3.0) + num * Math.Pow(webThicknessMm, 3.0));
			double weightKgM = num5 * 0.00785;
			return new ChannelSectionProperties
			{
				HeightMm = heightMm,
				FlangeWidthMm = flangeWidthMm,
				WebThicknessMm = webThicknessMm,
				FlangeThicknessMm = flangeThicknessMm,
				WebHeightMm = num,
				FlangeOutstandMm = flangeOutstandMm,
				GrossAreaMm2 = num5,
				XcMm = num8,
				IxMm4 = num9,
				IyMm4 = num12,
				WxMm3 = wxMm,
				WyMm3 = wyMm,
				FirstMomentSxMm3 = firstMomentSxMm,
				FlangeFirstMomentMm3 = flangeFirstMomentMm,
				HmEffectiveMm = num2,
				WarpingConstantIwMm6 = num13,
				WarpingModulusWwMm4 = warpingModulusWwMm,
				TorsionConstantItMm4 = torsionConstantItMm,
				WeightKgM = weightKgM
			};
		}
		double grossAreaMm = channelSectionPreset.AreaCm2 * 100.0;
		double ixMm = channelSectionPreset.IxCm4 * 10000.0;
		double num14 = channelSectionPreset.IyCm4 * 10000.0;
		double wxMm2 = channelSectionPreset.WxCm3 * 1000.0;
		double wyMm2 = channelSectionPreset.WyCm3 * 1000.0;
		double firstMomentSxMm2 = ((!(channelSectionPreset.SxCm3 <= 0.0)) ? (channelSectionPreset.SxCm3 * 1000.0) : (flangeWidthMm * flangeThicknessMm * num2 / 2.0 + webThicknessMm * Math.Pow(num / 2.0, 2.0) / 2.0));
		double xcMm = channelSectionPreset.CyCm * 10.0;
		double flangeFirstMomentMm2 = flangeWidthMm * flangeThicknessMm * num2 / 2.0;
		double num15 = num14 * Math.Pow(num2, 2.0) / 4.0;
		double warpingModulusWwMm2 = num15 / (flangeWidthMm * num2 / 4.0);
		double torsionConstantItMm2 = 28.0 / 75.0 * (2.0 * flangeWidthMm * Math.Pow(flangeThicknessMm, 3.0) + num * Math.Pow(webThicknessMm, 3.0));
		return new ChannelSectionProperties
		{
			HeightMm = heightMm,
			FlangeWidthMm = flangeWidthMm,
			WebThicknessMm = webThicknessMm,
			FlangeThicknessMm = flangeThicknessMm,
			WebHeightMm = num,
			FlangeOutstandMm = flangeOutstandMm,
			GrossAreaMm2 = grossAreaMm,
			XcMm = xcMm,
			IxMm4 = ixMm,
			IyMm4 = num14,
			WxMm3 = wxMm2,
			WyMm3 = wyMm2,
			FirstMomentSxMm3 = firstMomentSxMm2,
			FlangeFirstMomentMm3 = flangeFirstMomentMm2,
			HmEffectiveMm = num2,
			WarpingConstantIwMm6 = num15,
			WarpingModulusWwMm4 = warpingModulusWwMm2,
			TorsionConstantItMm4 = torsionConstantItMm2,
			WeightKgM = channelSectionPreset.WeightKgM
		};
	}

	private static SteelChannelBeamCheckItem CGNx11dvJVq(SteelChannelBeamInput steelChannelBeamInput_0, ChannelSectionProperties channelSectionProperties_0, double double_0)
	{
		double num = Math.Abs(steelChannelBeamInput_0.ShearForceKn) * 1000.0;
		double num2 = num * channelSectionProperties_0.FirstMomentSxMm3 / (channelSectionProperties_0.IxMm4 * steelChannelBeamInput_0.WebThicknessMm);
		double num3 = double_0 * steelChannelBeamInput_0.GammaC;
		double double_1 = ((num3 <= 0.0) ? 0.0 : (num2 / num3));
		string string_ = $"({num / 1000.0:F2}×10³ × {channelSectionProperties_0.FirstMomentSxMm3 / 1000.0:F1}×10³) / ({channelSectionProperties_0.IxMm4 / 10000.0:F1}×10⁴ × {steelChannelBeamInput_0.WebThicknessMm:F1}) = {num2:F2} MPa ≤ [fv] = fvd·γc = {double_0:F2}·{steelChannelBeamInput_0.GammaC:F2} = {num3:F2} MPa";
		return Nblx14AIwAp("1.1", "Độ bền chịu cắt", "τ (Kiểm tra τ ≤ fvd·γc)", "τ = (Vy · Sx) / (Ix · tw)", string_, "MPa", "TCVN 5575:2024 (CT 41)", double_1, $"{num2:F2}", $"[fv] = {num3:F2}", "Ứng suất tiếp lớn nhất tại trục trung hòa.");
	}

	private static SteelChannelBeamCheckItem rTOx17bEJ97(SteelChannelBeamInput steelChannelBeamInput_0, ChannelSectionProperties channelSectionProperties_0, double double_0)
	{
		double num = double_0 * steelChannelBeamInput_0.GammaC;
		double num2 = Math.Abs(steelChannelBeamInput_0.AxialForceKn) * 1000.0;
		double num3 = Math.Abs(steelChannelBeamInput_0.MajorMomentKnm) * 1000000.0;
		double num4 = Math.Abs(steelChannelBeamInput_0.MinorMomentKnm) * 1000000.0;
		double num5 = Math.Abs(steelChannelBeamInput_0.BimomentKnm2) * 1000000000.0;
		double num6 = ((channelSectionProperties_0.GrossAreaMm2 <= 0.0) ? 0.0 : (num2 / channelSectionProperties_0.GrossAreaMm2));
		double num7 = num3 / channelSectionProperties_0.WxMm3;
		double num8 = num4 / channelSectionProperties_0.WyMm3;
		double num9 = ((channelSectionProperties_0.WarpingModulusWwMm4 <= 0.0) ? 0.0 : (num5 / channelSectionProperties_0.WarpingModulusWwMm4));
		double num10 = num6 + num7 + num8 + num9;
		double double_1 = ((num <= 0.0) ? 0.0 : (num10 / num));
		string string_ = $"{num6:F2} + {num7:F2} + {num8:F2} + {num9:F2} = {num10:F2} MPa ≤ [f] = fyd·γc = {double_0:F2}·{steelChannelBeamInput_0.GammaC:F2} = {num:F2} MPa";
		return Nblx14AIwAp("1.2", "Độ bền uốn-nén Cấp 1 (Đàn hồi)", "σ (Kiểm tra σ ≤ fyd·γc)", "σ = N/A + Mx/Wx + My/Wy + B/Wω", string_, "MPa", "TCVN 5575:2024 (CT 42)", double_1, $"{num10:F2}", $"[f] = {num:F2}", "Kiểm tra theo trạng thái ứng suất đàn hồi hoàn toàn.");
	}

	private static SteelChannelBeamCheckItem e47x1OZmYlA(SteelChannelBeamInput steelChannelBeamInput_0, ChannelSectionProperties channelSectionProperties_0, double double_0, double double_1, double double_2, SteelChannelBeamCheckResult steelChannelBeamCheckResult_0)
	{
		double num = double_0 * steelChannelBeamInput_0.GammaC;
		double num2 = channelSectionProperties_0.WebHeightMm * steelChannelBeamInput_0.WebThicknessMm;
		double num3 = steelChannelBeamInput_0.FlangeWidthMm * steelChannelBeamInput_0.FlangeThicknessMm;
		double num4 = ((num2 <= 0.0) ? 0.5 : (num3 / num2));
		double num5;
		if (num4 > 0.25)
		{
			if (num4 < 2.0)
			{
				if (num4 > 0.5)
				{
					num5 = ((!(num4 > 1.0)) ? (1.12 + (num4 - 0.5) * -0.050000000000000044 / 0.5) : (1.07 + (num4 - 1.0) * -0.030000000000000027 / 1.0));
				}
				else
				{
					num5 = 1.19 + (num4 - 0.25) * -0.06999999999999984 / 0.25;
				}
			}
			else
			{
				num5 = 1.04;
			}
		}
		else
		{
			num5 = 1.19;
		}
		double num6 = 1.47;
		double num7 = num6;
		double num8;
		if (double_2 > 0.5 * double_1)
		{
			num8 = ((!(double_2 > 0.9 * double_1)) ? Math.Sqrt(Math.Max(0.0, 1.0 - 3.27 * Math.Pow(double_2 / double_0, 2.0))) : 0.0);
		}
		else
		{
			num8 = 1.0;
		}
		double num9 = Math.Max(0.1, num8 * num5);
		steelChannelBeamCheckResult_0.Cx = num5;
		steelChannelBeamCheckResult_0.Cy = num6;
		double num10 = Math.Abs(steelChannelBeamInput_0.AxialForceKn) * 1000.0;
		double num11 = Math.Abs(steelChannelBeamInput_0.MajorMomentKnm) * 1000000.0;
		double num12 = Math.Abs(steelChannelBeamInput_0.MinorMomentKnm) * 1000000.0;
		double num13 = Math.Abs(steelChannelBeamInput_0.BimomentKnm2) * 1000000000.0;
		double num14 = ((channelSectionProperties_0.GrossAreaMm2 <= 0.0) ? 0.0 : (num10 / channelSectionProperties_0.GrossAreaMm2));
		double num15 = num11 / (num9 * channelSectionProperties_0.WxMm3);
		double num16 = num12 / (num6 * channelSectionProperties_0.WyMm3);
		double num17 = ((channelSectionProperties_0.WarpingModulusWwMm4 <= 0.0) ? 0.0 : (num13 / (num7 * channelSectionProperties_0.WarpingModulusWwMm4)));
		double num18 = num14 + num15 + num16 + num17;
		double double_3 = ((num <= 0.0) ? 0.0 : (num18 / num));
		string string_ = $"{num14:F2} + {num15:F2} + {num16:F2} + {num17:F2} = {num18:F2} MPa ≤ [f] = fyd·γc = {double_0:F2}·{steelChannelBeamInput_0.GammaC:F2} = {num:F2} MPa (cx={num5:F3}, cy={num6:F2}, β={num8:F3})";
		return Nblx14AIwAp("1.3", "Độ bền uốn-nén Cấp 2 (Đàn dẻo)", "σplastic ≤ fyd·γc", "σ = N/A + Mx/(cx·β·Wx) + My/(cy·Wy) + B/(cω·Wω)", string_, "MPa", "TCVN 5575:2024 (Mục 8.2.2)", double_3, $"{num18:F2}", $"[f] = {num:F2}", "Kể đến sự phát triển biến dạng dẻo theo Bảng E.1.");
	}

	private static SteelChannelBeamCheckItem Nowx1qJ2Mvj(SteelChannelBeamInput steelChannelBeamInput_0, ChannelSectionProperties channelSectionProperties_0, double double_0, double double_1)
	{
		double num = double_0 * steelChannelBeamInput_0.GammaC;
		double num2 = Math.Abs(steelChannelBeamInput_0.MajorMomentKnm) * 1000000.0;
		double num3 = Math.Abs(steelChannelBeamInput_0.ShearForceKn) * 1000.0;
		double num4 = num2 / channelSectionProperties_0.IxMm4 * (channelSectionProperties_0.WebHeightMm / 2.0);
		double num5 = num3 * channelSectionProperties_0.FlangeFirstMomentMm3 / (channelSectionProperties_0.IxMm4 * steelChannelBeamInput_0.WebThicknessMm);
		double num6 = Math.Sqrt(num4 * num4 + 3.0 * num5 * num5);
		double num7 = 0.87 * num6;
		double double_2 = ((num <= 0.0) ? 0.0 : (num7 / num));
		string string_ = $"0.87 × √({num4:F2}² + 3 × {num5:F2}²) = {num7:F2} MPa ≤ [f] = fyd·γc = {double_0:F2}·{steelChannelBeamInput_0.GammaC:F2} = {num:F2} MPa";
		return Nblx14AIwAp("1.4", "Tương tác uốn-cắt thớ tiếp giáp", "0.87·σeq (Kiểm tra ≤ fyd·γc)", "0.87 · √(σx² + 3·τ²) ≤ fyd · γc", string_, "MPa", "TCVN 5575:2024 (CT 43.a)", double_2, $"{num7:F2}", $"[f] = {num:F2}", "Kiểm tra tại thớ tiếp giáp giữa bản bụng và bản cánh (y = hw/2).");
	}

	private static SteelChannelBeamCheckItem IiLx1gaOGq6(SteelChannelBeamInput steelChannelBeamInput_0, ChannelSectionProperties channelSectionProperties_0, double double_0, SteelChannelBeamCheckResult steelChannelBeamCheckResult_0)
	{
		double num = double_0 * steelChannelBeamInput_0.GammaC;
		if (steelChannelBeamInput_0.ContinuousCompressionFlangeRestraint)
		{
			steelChannelBeamCheckResult_0.PhiB = 1.0;
			return new SteelChannelBeamCheckItem
			{
				Index = "2.1",
				Name = "Ổn định tổng thể (LTB)",
				Symbol = "φb (Kiểm tra σ ≤ fyd·γc)",
				Formula = "Miễn kiểm tra do có bản cứng liên tục",
				Substitution = "Cánh nén được giữ liên tục chống mất ổn định ngoài mặt phẳng",
				Unit = "MPa",
				Clause = "TCVN 5575:2024 (Mục 8.4.1)",
				Ratio = 0.0,
				Demand = "—",
				Capacity = "—",
				State = SteelChannelBeamCheckState.NotRequired,
				Note = "Cấu kiện được giữ liên tục theo phương ngoài mặt phẳng."
			};
		}
		double num2 = Math.Max(0.05, steelChannelBeamInput_0.EffectiveLengthM) * 1000.0;
		double hmEffectiveMm = channelSectionProperties_0.HmEffectiveMm;
		double num3 = 1.12 * (channelSectionProperties_0.TorsionConstantItMm4 / channelSectionProperties_0.IyMm4) * Math.Pow(num2 / hmEffectiveMm, 2.0);
		double num4 = 2.25 + 0.07 * num3;
		double num5 = 1.13 * num4 - 0.46;
		double num6 = num5 * (channelSectionProperties_0.IyMm4 / channelSectionProperties_0.IxMm4) * Math.Pow(hmEffectiveMm / num2, 2.0) * (steelChannelBeamInput_0.ElasticModulusMpa / double_0);
		double num7 = ((!(num6 <= 0.85)) ? Math.Min(1.0, 0.68 + 0.21 * num6) : num6);
		steelChannelBeamCheckResult_0.PhiB = num7;
		double num8 = Math.Abs(steelChannelBeamInput_0.MajorMomentKnm) * 1000000.0;
		double num9 = Math.Abs(steelChannelBeamInput_0.MinorMomentKnm) * 1000000.0;
		double num10 = Math.Abs(steelChannelBeamInput_0.BimomentKnm2) * 1000000000.0;
		double num11 = ((num7 <= 0.0001) ? 999.0 : (num8 / (num7 * channelSectionProperties_0.WxMm3)));
		double num12 = num9 / channelSectionProperties_0.WyMm3;
		double num13 = ((channelSectionProperties_0.WarpingModulusWwMm4 <= 0.0) ? 0.0 : (num10 / channelSectionProperties_0.WarpingModulusWwMm4));
		double num14 = num11 + num12 + num13;
		double double_1 = ((num <= 0.0) ? 0.0 : (num14 / num));
		string string_ = $"{num8 / 1000000.0:F2}×10⁶/({num7:F3}×{channelSectionProperties_0.WxMm3 / 1000.0:F1}×10³) + {num12:F2} = {num14:F2} MPa ≤ [f] = fyd·γc = {double_0:F2}·{steelChannelBeamInput_0.GammaC:F2} = {num:F2} MPa (φb={num7:F3}, ψ={num5:F3})";
		return Nblx14AIwAp("2.1", "Ổn định tổng thể chữ C (LTB)", "σstab (Kiểm tra ≤ fyd·γc)", "σ = Mx/(φb·Wx) + My/Wy + B/Wω ≤ fyd·γc", string_, "MPa", "TCVN 5575:2024 (Phụ lục F)", double_1, $"{num14:F2}", $"[f] = {num:F2}", $"Hệ số φb = {num7:F3} theo k=1.12 cho tiết diện chữ C, Ly = {steelChannelBeamInput_0.EffectiveLengthM:F2} m.");
	}

	private static SteelChannelBeamCheckItem TjPx1atbg1R(SteelChannelBeamInput steelChannelBeamInput_0, ChannelSectionProperties channelSectionProperties_0, double double_0)
	{
		double num = channelSectionProperties_0.FlangeOutstandMm / steelChannelBeamInput_0.FlangeThicknessMm * Math.Sqrt(double_0 / steelChannelBeamInput_0.ElasticModulusMpa);
		double num2 = Math.Abs(steelChannelBeamInput_0.MajorMomentKnm) * 1000000.0;
		double num3 = Math.Max(1.0, num2 / channelSectionProperties_0.WxMm3);
		double num4 = 0.5 * Math.Sqrt(double_0 / num3);
		double double_1 = ((num4 <= 0.0) ? 0.0 : (num / num4));
		string string_ = $"({channelSectionProperties_0.FlangeOutstandMm:F1}/{steelChannelBeamInput_0.FlangeThicknessMm:F1})×√({double_0:F0}/{steelChannelBeamInput_0.ElasticModulusMpa:F0}) = {num:F3} ≤ [λ\u0304uf] = 0.50·√({double_0:F1}/{num3:F1}) = {num4:F3}";
		return Nblx14AIwAp("3.1", "Ổn định cục bộ bản cánh", "λ\u0304f (Kiểm tra λ\u0304f ≤ λ\u0304uf)", "λ\u0304f = (bef / tf) · √(fyd / E) ≤ 0.50 · √(fyd / σc)", string_, "—", "TCVN 5575:2024 (Mục 8.5.19)", double_1, $"{num:F3}", $"[λ\u0304uf] = {num4:F3}", $"bef = {channelSectionProperties_0.FlangeOutstandMm:F1} mm, tf = {steelChannelBeamInput_0.FlangeThicknessMm:F1} mm.");
	}

	private static SteelChannelBeamCheckItem Awix1Kbaiwn(SteelChannelBeamInput steelChannelBeamInput_0, ChannelSectionProperties channelSectionProperties_0, double double_0)
	{
		double num = channelSectionProperties_0.WebHeightMm / steelChannelBeamInput_0.WebThicknessMm * Math.Sqrt(double_0 / steelChannelBeamInput_0.ElasticModulusMpa);
		double num2 = 3.2;
		double double_1 = num / num2;
		string string_ = $"({channelSectionProperties_0.WebHeightMm:F1}/{steelChannelBeamInput_0.WebThicknessMm:F1})×√({double_0:F0}/{steelChannelBeamInput_0.ElasticModulusMpa:F0}) = {num:F3} ≤ [λ\u0304uw] = 3.20";
		return Nblx14AIwAp("3.2", "Ổn định cục bộ bản bụng", "λ\u0304w (Kiểm tra λ\u0304w ≤ 3.20)", "λ\u0304w = (hw / tw) · √(fyd / E) ≤ 3.20", string_, "—", "TCVN 5575:2024 (Mục 8.5.8)", double_1, $"{num:F3}", $"[λ\u0304uw] = {num2:F2}", $"hw = {channelSectionProperties_0.WebHeightMm:F1} mm, tw = {steelChannelBeamInput_0.WebThicknessMm:F1} mm.");
	}

	private static SteelChannelBeamCheckItem RxSx1EFJJR9(SteelChannelBeamInput steelChannelBeamInput_0, ChannelSectionProperties channelSectionProperties_0)
	{
		double num = Math.Max(0.1, steelChannelBeamInput_0.SpanM) * 1000.0;
		double serviceUniformLoadKnM = steelChannelBeamInput_0.ServiceUniformLoadKnM;
		double num2 = 5.0 * serviceUniformLoadKnM * Math.Pow(num, 4.0) / (384.0 * steelChannelBeamInput_0.ElasticModulusMpa * channelSectionProperties_0.IxMm4);
		double num3 = Math.Max(50.0, steelChannelBeamInput_0.DeflectionLimitRatio);
		double num4 = num / num3;
		double double_ = ((num4 <= 0.0) ? 0.0 : (num2 / num4));
		string string_ = $"(5 × {serviceUniformLoadKnM:F2} × {num:F0}⁴) / (384 × {steelChannelBeamInput_0.ElasticModulusMpa:F0} × {channelSectionProperties_0.IxMm4 / 10000.0:F1}×10⁴) = {num2:F2} mm ≤ [f] = L/{num3:0} = {num:F0}/{num3:0} = {num4:F2} mm";
		return Nblx14AIwAp("4.1", "Độ võng dầm (SLS)", "f (Kiểm tra f ≤ [f])", "f = (5 · q · L⁴) / (384 · E · Ix) ≤ L / n", string_, "mm", "TCVN 5575:2024 (Bảng E.1/E.2)", double_, $"{num2:F2}", $"[f] = {num4:F2}", $"Giới hạn [f] = L/{num3:0} = {num4:F2} mm, q_tc = {serviceUniformLoadKnM:F2} kN/m.");
	}

	private static SteelChannelBeamCheckItem Nblx14AIwAp(string string_0, string string_1, string string_2, string string_3, string string_4, string string_5, string string_6, double double_0, string string_7, string string_8, string string_9)
	{
		SteelChannelBeamCheckState state = ((double_0 > 1.0) ? ((double_0 > 1.05) ? SteelChannelBeamCheckState.Fail : SteelChannelBeamCheckState.Review) : SteelChannelBeamCheckState.Pass);
		return new SteelChannelBeamCheckItem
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
			Note = string_9,
			State = state
		};
	}

	private static void QkMx1ovO8fj(SteelChannelBeamInput steelChannelBeamInput_0, ChannelSectionProperties channelSectionProperties_0, SteelChannelBeamCheckResult steelChannelBeamCheckResult_0)
	{
		List<SteelChannelBeamCalcStep> list = new List<SteelChannelBeamCalcStep>();
		double fydMpa = steelChannelBeamCheckResult_0.FydMpa;
		double fvdMpa = steelChannelBeamCheckResult_0.FvdMpa;
		list.Add(new SteelChannelBeamCalcStep
		{
			Index = "1",
			Title = "Đặc trưng hình học & Vật liệu thép",
			Clause = "TCVN 5575:2024 — Mục 4 & Bảng tra thép C",
			Formula = "A = 2·bf·tf + hw·tw; Ix; Iy; Wx; Wy; Sx; It; Iw; Wω",
			Substitution = $"h = {steelChannelBeamInput_0.HeightMm:F0} mm; bf = {steelChannelBeamInput_0.FlangeWidthMm:F0} mm; tw = {steelChannelBeamInput_0.WebThicknessMm:F1} mm; tf = {steelChannelBeamInput_0.FlangeThicknessMm:F1} mm.\nA = {channelSectionProperties_0.GrossAreaMm2 / 100.0:F2} cm²; Ix = {channelSectionProperties_0.IxMm4 / 10000.0:F2} cm⁴; Iy = {channelSectionProperties_0.IyMm4 / 10000.0:F2} cm⁴.\nWx = {channelSectionProperties_0.WxMm3 / 1000.0:F2} cm³; Wy = {channelSectionProperties_0.WyMm3 / 1000.0:F2} cm³; Sx = {channelSectionProperties_0.FirstMomentSxMm3 / 1000.0:F2} cm³.\nIt = {channelSectionProperties_0.TorsionConstantItMm4 / 10000.0:F3} cm⁴; Iw = {channelSectionProperties_0.WarpingConstantIwMm6 / 1000000.0:F2} cm⁶; Wω = {channelSectionProperties_0.WarpingModulusWwMm4 / 10000.0:F2} cm⁴.\nMác thép: {steelChannelBeamInput_0.MaterialPresetName} | fy = {steelChannelBeamInput_0.FyMpa:F0} MPa | fyd = {fydMpa:F2} MPa | fvd = {fvdMpa:F2} MPa | E = {steelChannelBeamInput_0.ElasticModulusMpa:F0} MPa.",
			Evaluation = $"Tọa độ trọng tâm Cy = {channelSectionProperties_0.XcMm / 10.0:F2} cm tính từ mép lưng bụng dầm.",
			State = SteelChannelBeamCheckState.Pass,
			Note = "Tiết diện dầm chữ C cán nóng / dập nguội tiêu chuẩn."
		});
		SteelChannelBeamCheckItem steelChannelBeamCheckItem2 = steelChannelBeamCheckResult_0.Checks.FirstOrDefault((SteelChannelBeamCheckItem x) => x.Index == "1.1");
		if (steelChannelBeamCheckItem2 != null)
		{
			list.Add(new SteelChannelBeamCalcStep
			{
				Index = "2",
				Title = "Kiểm tra độ bền chịu cắt (ULS Shear)",
				Clause = steelChannelBeamCheckItem2.Clause,
				Formula = steelChannelBeamCheckItem2.Formula,
				Substitution = steelChannelBeamCheckItem2.Substitution,
				Evaluation = $"τ = {steelChannelBeamCheckItem2.Demand} MPa ≤ {steelChannelBeamCheckItem2.Capacity} MPa (Tỷ số: {steelChannelBeamCheckItem2.Ratio * 100.0:F1}%) → {steelChannelBeamCheckItem2.StatusText}",
				State = steelChannelBeamCheckItem2.State,
				Note = steelChannelBeamCheckItem2.Note
			});
		}
		SteelChannelBeamCheckItem steelChannelBeamCheckItem3 = steelChannelBeamCheckResult_0.Checks.FirstOrDefault((SteelChannelBeamCheckItem x) => x.Index == "1.2");
		if (steelChannelBeamCheckItem3 != null)
		{
			list.Add(new SteelChannelBeamCalcStep
			{
				Index = "3",
				Title = "Kiểm tra độ bền uốn-nén Cấp 1 (Đàn hồi)",
				Clause = steelChannelBeamCheckItem3.Clause,
				Formula = steelChannelBeamCheckItem3.Formula,
				Substitution = steelChannelBeamCheckItem3.Substitution,
				Evaluation = $"σ = {steelChannelBeamCheckItem3.Demand} MPa ≤ {steelChannelBeamCheckItem3.Capacity} MPa (Tỷ số: {steelChannelBeamCheckItem3.Ratio * 100.0:F1}%) → {steelChannelBeamCheckItem3.StatusText}",
				State = steelChannelBeamCheckItem3.State,
				Note = steelChannelBeamCheckItem3.Note
			});
		}
		SteelChannelBeamCheckItem steelChannelBeamCheckItem4 = steelChannelBeamCheckResult_0.Checks.FirstOrDefault((SteelChannelBeamCheckItem x) => x.Index == "1.3");
		if (steelChannelBeamCheckItem4 != null)
		{
			list.Add(new SteelChannelBeamCalcStep
			{
				Index = "4",
				Title = "Kiểm tra độ bền uốn-nén Cấp 2 (Đàn dẻo)",
				Clause = steelChannelBeamCheckItem4.Clause,
				Formula = steelChannelBeamCheckItem4.Formula,
				Substitution = steelChannelBeamCheckItem4.Substitution,
				Evaluation = $"σplastic = {steelChannelBeamCheckItem4.Demand} MPa ≤ {steelChannelBeamCheckItem4.Capacity} MPa (Tỷ số: {steelChannelBeamCheckItem4.Ratio * 100.0:F1}%) → {steelChannelBeamCheckItem4.StatusText}",
				State = steelChannelBeamCheckItem4.State,
				Note = steelChannelBeamCheckItem4.Note
			});
		}
		SteelChannelBeamCheckItem steelChannelBeamCheckItem5 = steelChannelBeamCheckResult_0.Checks.FirstOrDefault((SteelChannelBeamCheckItem x) => x.Index == "1.4");
		if (steelChannelBeamCheckItem5 != null)
		{
			list.Add(new SteelChannelBeamCalcStep
			{
				Index = "5",
				Title = "Tương tác uốn-cắt tại thớ tiếp giáp bụng-cánh",
				Clause = steelChannelBeamCheckItem5.Clause,
				Formula = steelChannelBeamCheckItem5.Formula,
				Substitution = steelChannelBeamCheckItem5.Substitution,
				Evaluation = $"0.87·σeq = {steelChannelBeamCheckItem5.Demand} MPa ≤ {steelChannelBeamCheckItem5.Capacity} MPa (Tỷ số: {steelChannelBeamCheckItem5.Ratio * 100.0:F1}%) → {steelChannelBeamCheckItem5.StatusText}",
				State = steelChannelBeamCheckItem5.State,
				Note = steelChannelBeamCheckItem5.Note
			});
		}
		SteelChannelBeamCheckItem steelChannelBeamCheckItem6 = steelChannelBeamCheckResult_0.Checks.FirstOrDefault((SteelChannelBeamCheckItem x) => x.Index == "2.1");
		if (steelChannelBeamCheckItem6 != null)
		{
			list.Add(new SteelChannelBeamCalcStep
			{
				Index = "6",
				Title = "Kiểm tra ổn định tổng thể dầm chữ C (LTB)",
				Clause = steelChannelBeamCheckItem6.Clause,
				Formula = steelChannelBeamCheckItem6.Formula,
				Substitution = steelChannelBeamCheckItem6.Substitution,
				Evaluation = $"σstab = {steelChannelBeamCheckItem6.Demand} MPa ≤ {steelChannelBeamCheckItem6.Capacity} MPa (Tỷ số: {steelChannelBeamCheckItem6.Ratio * 100.0:F1}%) → {steelChannelBeamCheckItem6.StatusText}",
				State = steelChannelBeamCheckItem6.State,
				Note = steelChannelBeamCheckItem6.Note
			});
		}
		SteelChannelBeamCheckItem steelChannelBeamCheckItem7 = steelChannelBeamCheckResult_0.Checks.FirstOrDefault((SteelChannelBeamCheckItem x) => x.Index == "3.1");
		SteelChannelBeamCheckItem steelChannelBeamCheckItem8 = steelChannelBeamCheckResult_0.Checks.FirstOrDefault((SteelChannelBeamCheckItem x) => x.Index == "3.2");
		if (steelChannelBeamCheckItem7 != null && steelChannelBeamCheckItem8 != null)
		{
			list.Add(new SteelChannelBeamCalcStep
			{
				Index = "7",
				Title = "Kiểm tra ổn định cục bộ bản cánh & bản bụng",
				Clause = "TCVN 5575:2024 — Mục 8.5.8 & 8.5.19",
				Formula = "λ\u0304f ≤ λ\u0304uf; λ\u0304w ≤ 3.20",
				Substitution = "Cánh: " + steelChannelBeamCheckItem7.Substitution + "\nBụng: " + steelChannelBeamCheckItem8.Substitution,
				Evaluation = $"Cánh: {steelChannelBeamCheckItem7.StatusText} ({steelChannelBeamCheckItem7.Ratio * 100.0:F1}%) | Bụng: {steelChannelBeamCheckItem8.StatusText} ({steelChannelBeamCheckItem8.Ratio * 100.0:F1}%)",
				State = ((steelChannelBeamCheckItem7.State == SteelChannelBeamCheckState.Fail || steelChannelBeamCheckItem8.State == SteelChannelBeamCheckState.Fail) ? SteelChannelBeamCheckState.Fail : SteelChannelBeamCheckState.Pass),
				Note = "Bản bụng và bản cánh thỏa mãn điều kiện độ mảnh giới hạn, không cần bố trí sườn gia cường dọc."
			});
		}
		SteelChannelBeamCheckItem steelChannelBeamCheckItem9 = steelChannelBeamCheckResult_0.Checks.FirstOrDefault((SteelChannelBeamCheckItem x) => x.Index == "4.1");
		if (steelChannelBeamCheckItem9 != null)
		{
			list.Add(new SteelChannelBeamCalcStep
			{
				Index = "8",
				Title = "Kiểm tra độ võng đàn hồi dầm (SLS)",
				Clause = steelChannelBeamCheckItem9.Clause,
				Formula = steelChannelBeamCheckItem9.Formula,
				Substitution = steelChannelBeamCheckItem9.Substitution,
				Evaluation = $"f = {steelChannelBeamCheckItem9.Demand} mm ≤ {steelChannelBeamCheckItem9.Capacity} mm (Tỷ số: {steelChannelBeamCheckItem9.Ratio * 100.0:F1}%) → {steelChannelBeamCheckItem9.StatusText}",
				State = steelChannelBeamCheckItem9.State,
				Note = steelChannelBeamCheckItem9.Note
			});
		}
		steelChannelBeamCheckResult_0.ExplanationSteps = list;
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(47, 1, stringBuilder2);
		handler.AppendLiteral("BÁO CÁO THUYẾT MINH KIỂM TOÁN DẦM THÉP CHỮ C (");
		handler.AppendFormatted(steelChannelBeamInput_0.BeamName);
		handler.AppendLiteral(")");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(39, 1, stringBuilder2);
		handler.AppendLiteral("Tiêu chuẩn: TCVN 5575:2024 | Kết luận: ");
		handler.AppendFormatted(steelChannelBeamCheckResult_0.OverallText);
		stringBuilder4.AppendLine(ref handler);
		stringBuilder.AppendLine(new string('-', 70));
		foreach (SteelChannelBeamCalcStep item in list)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 4, stringBuilder2);
			handler.AppendLiteral("[");
			handler.AppendFormatted(item.Index);
			handler.AppendLiteral("] ");
			handler.AppendFormatted(item.Title);
			handler.AppendLiteral(" (");
			handler.AppendFormatted(item.Clause);
			handler.AppendLiteral(") - ");
			handler.AppendFormatted(item.StateBadgeText);
			stringBuilder5.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
			handler.AppendLiteral("  Công thức: ");
			handler.AppendFormatted(item.Formula);
			stringBuilder6.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder2);
			handler.AppendLiteral("  Thế số: ");
			handler.AppendFormatted(item.Substitution.Replace("\n", "\n  "));
			stringBuilder7.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(12, 1, stringBuilder2);
			handler.AppendLiteral("  Kết luận: ");
			handler.AppendFormatted(item.Evaluation);
			stringBuilder8.AppendLine(ref handler);
			if (!string.IsNullOrWhiteSpace(item.Note))
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder9 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(11, 1, stringBuilder2);
				handler.AppendLiteral("  Ghi chú: ");
				handler.AppendFormatted(item.Note);
				stringBuilder9.AppendLine(ref handler);
			}
			stringBuilder.AppendLine();
		}
		steelChannelBeamCheckResult_0.FullExplanationText = stringBuilder.ToString();
	}

	private static void Validate(SteelChannelBeamInput input)
	{
		if (input.HeightMm > 0.0)
		{
			if (input.FlangeWidthMm > 0.0)
			{
				if (input.WebThicknessMm > 0.0)
				{
					if (input.FlangeThicknessMm > 0.0)
					{
						if (input.HeightMm > 2.0 * input.FlangeThicknessMm)
						{
							if (input.FlangeWidthMm > input.WebThicknessMm)
							{
								if (!(input.SpanM > 0.0))
								{
									input.SpanM = 4.0;
								}
								if (!(input.EffectiveLengthM > 0.0))
								{
									input.EffectiveLengthM = 1.0;
								}
								if (!(input.FyMpa > 0.0))
								{
									input.FyMpa = 240.0;
								}
								if (!(input.ElasticModulusMpa > 0.0))
								{
									input.ElasticModulusMpa = 206000.0;
								}
								if (!(input.GammaM > 0.0))
								{
									input.GammaM = 1.05;
								}
								if (input.GammaC <= 0.0)
								{
									input.GammaC = 0.9;
								}
								return;
							}
							throw new InvalidOperationException("Chiều rộng cánh bf phải lớn hơn chiều dày bụng tw.");
						}
						throw new InvalidOperationException("Chiều cao h phải lớn hơn 2 lần chiều dày cánh 2*tf.");
					}
					throw new InvalidOperationException("Chiều dày cánh tf phải > 0.");
				}
				throw new InvalidOperationException("Chiều dày bụng tw phải > 0.");
			}
			throw new InvalidOperationException("Chiều rộng cánh bf phải > 0.");
		}
		throw new InvalidOperationException("Chiều cao h phải > 0.");
	}

	internal static bool wKRJdY6c3XIeSMhdIAsh()
	{
		return oC09QU6cT62hnxYvsVPL == null;
	}
}
