using System;
using System.Collections.Generic;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotThep;

public static class SteelColumnCalculator
{
	private static object CHNig46iFytDUwweFZtX;

	public static SteelColumnCheckResult Calculate(SteelColumnInput input)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		z9RxjalbcVn(input);
		SteelColumnCheckResult steelColumnCheckResult2 = new SteelColumnCheckResult();
		if (input.IsTapered)
		{
			steelColumnCheckResult2.ScopeWarnings.Add("Cột vát: chỉ tính tiết diện tại trạm; ổn định toàn thanh biến đổi cần kiểm toán riêng.");
		}
		double num = input.FyMpa / input.GammaM;
		double num2 = 0.58 * num;
		double elasticModulusMpa = input.ElasticModulusMpa;
		double gammaC = input.GammaC;
		steelColumnCheckResult2.FydMpa = num;
		steelColumnCheckResult2.FvdMpa = num2;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num9;
		double num10;
		double num11;
		double num12;
		double num13;
		double num14;
		double num15;
		double num16;
		double num17;
		double num18;
		double num19;
		double num20;
		double num21;
		double num22;
		double num23;
		double num24;
		if (input.ShapeType == SteelColumnShapeType.PipeShape)
		{
			double num6 = ((input.HeightCheckMm <= 0.0) ? input.HeightBaseMm : input.HeightCheckMm);
			double num7 = ((!(input.WebThicknessMm <= 0.0)) ? input.WebThicknessMm : input.FlangeThicknessMm);
			double num8 = num6 - 2.0 * num7;
			if (num8 <= 0.0)
			{
				num8 = 1.0;
			}
			num9 = num6;
			num10 = num6;
			num11 = num7;
			num12 = num7;
			num13 = num8;
			num14 = num8;
			num15 = num6 - num7;
			num16 = Math.PI * (Math.Pow(num6, 2.0) - Math.Pow(num8, 2.0)) / 4.0;
			num17 = Math.PI * (Math.Pow(num6, 4.0) - Math.Pow(num8, 4.0)) / 64.0;
			num18 = num17;
			num19 = Math.Sqrt(num17 / num16) / 10.0;
			num20 = num19;
			num21 = num17 / (num6 / 2.0) / 1000.0;
			num22 = num21;
			num23 = (Math.Pow(num6, 3.0) - Math.Pow(num8, 3.0)) / 12.0 / 1000.0;
			num24 = 2.0 * num17;
		}
		else if (input.ShapeType == SteelColumnShapeType.BoxShape)
		{
			double num25 = ((!(input.HeightCheckMm <= 0.0)) ? input.HeightCheckMm : input.HeightBaseMm);
			double flangeWidthMm = input.FlangeWidthMm;
			num11 = input.WebThicknessMm;
			num12 = input.FlangeThicknessMm;
			num13 = num25 - 2.0 * num12;
			if (num13 <= 0.0)
			{
				num13 = 10.0;
			}
			double num26 = flangeWidthMm - 2.0 * num11;
			if (!(num26 > 0.0))
			{
				num26 = 10.0;
			}
			num9 = num25;
			num10 = flangeWidthMm;
			num14 = num13;
			num15 = num25 - num12;
			num16 = num25 * flangeWidthMm - num13 * num26;
			num17 = (flangeWidthMm * Math.Pow(num25, 3.0) - num26 * Math.Pow(num13, 3.0)) / 12.0;
			num18 = (num25 * Math.Pow(flangeWidthMm, 3.0) - num13 * Math.Pow(num26, 3.0)) / 12.0;
			num19 = Math.Sqrt(num17 / num16) / 10.0;
			num20 = Math.Sqrt(num18 / num16) / 10.0;
			num21 = num17 / (num25 / 2.0) / 1000.0;
			num22 = num18 / (flangeWidthMm / 2.0) / 1000.0;
			num23 = (flangeWidthMm * num12 * (num25 - num12) / 2.0 + num11 * Math.Pow(num13, 2.0) / 4.0) / 1000.0;
			double x = (num25 - num12) * (flangeWidthMm - num11);
			double num27 = 2.0 * (num25 - num12) / ((num11 <= 0.0) ? 1.0 : num11) + 2.0 * (flangeWidthMm - num11) / ((num12 <= 0.0) ? 1.0 : num12);
			num24 = ((num27 <= 0.0) ? 0.0 : (4.0 * Math.Pow(x, 2.0) / num27));
		}
		else
		{
			num9 = ((!input.IsTapered) ? input.HeightBaseMm : input.HeightCheckMm);
			if (num9 <= 0.0)
			{
				num9 = input.HeightBaseMm;
			}
			num10 = input.FlangeWidthMm;
			num11 = input.WebThicknessMm;
			num12 = input.FlangeThicknessMm;
			num13 = num9 - 2.0 * num12;
			if (!(num13 > 0.0))
			{
				num13 = 10.0;
			}
			num14 = num13;
			num15 = num9 - num12;
			num16 = 2.0 * num10 * num12 + num13 * num11;
			num17 = (num10 * Math.Pow(num9, 3.0) - (num10 - num11) * Math.Pow(num13, 3.0)) / 12.0;
			num18 = (2.0 * num12 * Math.Pow(num10, 3.0) + num13 * Math.Pow(num11, 3.0)) / 12.0;
			num19 = Math.Sqrt(num17 / num16) / 10.0;
			num20 = Math.Sqrt(num18 / num16) / 10.0;
			num21 = num17 / (num9 / 2.0) / 1000.0;
			num22 = num18 / (num10 / 2.0) / 1000.0;
			double num28 = num9 / 2.0 - num12 / 2.0;
			double num29 = num10 * num12;
			double num30 = num13 / 4.0;
			double num31 = num11 * num13 / 2.0;
			num23 = (num29 * num28 + num31 * num30) / 1000.0;
			num3 = num18 * Math.Pow(num15, 2.0) / 4.0;
			num4 = num10 * num15 / 4.0;
			num5 = num3 / num4;
			num24 = 0.43 * (2.0 * num10 * Math.Pow(num12, 3.0) + num13 * Math.Pow(num11, 3.0));
		}
		double num32 = num16 / 100.0;
		steelColumnCheckResult2.Properties = new SteelColumnSectionProperties
		{
			H = num9,
			Hw = num13,
			Hef = num14,
			Bf = num10,
			Tw = num11,
			Tf = num12,
			Hm = num15,
			AgrossMm2 = num16,
			IxMm4 = num17,
			IyMm4 = num18,
			IxCm = num19,
			IyCm = num20,
			WxMm3 = num21 * 1000.0,
			WyMm3 = num22 * 1000.0,
			SxMm3 = num23 * 1000.0,
			IomegaMm6 = num3,
			OmegaMaxMm2 = num4,
			WomegaMm4 = num5,
			ItMm4 = num24
		};
		double num33 = input.EffectiveLengthInPlaneM * 1000.0;
		double num34 = input.EffectiveLengthOutOfPlaneM * 1000.0;
		double num35 = num33 / (num19 * 10.0);
		double num36 = num35 * Math.Sqrt(num / elasticModulusMpa);
		double num37 = num34 / (num20 * 10.0);
		double num38 = num37 * Math.Sqrt(num / elasticModulusMpa);
		steelColumnCheckResult2.LamX = num35;
		steelColumnCheckResult2.LamBarX = num36;
		steelColumnCheckResult2.LamY = num37;
		steelColumnCheckResult2.LamBarY = num38;
		double num40;
		double num41;
		double num42;
		double num43;
		if (input.ShapeType != SteelColumnShapeType.PipeShape)
		{
			if (input.ShapeType != SteelColumnShapeType.BoxShape)
			{
				double num39 = num13 * num11;
				num40 = num10 * num12 / ((num39 <= 0.0) ? 1.0 : num39);
				if (num40 > 0.25)
				{
					if (num40 < 2.0)
					{
						if (num40 > 0.5)
						{
							num41 = ((!(num40 > 1.0)) ? (1.12 + (num40 - 0.5) * -0.050000000000000044 / 0.5) : (1.07 + (num40 - 1.0) * -0.030000000000000027 / 1.0));
						}
						else
						{
							num41 = 1.19 + (num40 - 0.25) * -0.06999999999999984 / 0.25;
						}
					}
					else
					{
						num41 = 1.04;
					}
				}
				else
				{
					num41 = 1.19;
				}
				num42 = 1.47;
				num43 = num42;
			}
			else
			{
				num40 = num10 * num12 / (2.0 * num13 * num11);
				num41 = XL9xjKxAl6h(new double[4] { 0.25, 0.5, 1.0, 2.0 }, new double[4] { 1.19, 1.12, 1.07, 1.04 }, num40);
				num42 = XL9xjKxAl6h(new double[4] { 0.25, 0.5, 1.0, 2.0 }, new double[4] { 1.07, 1.12, 1.19, 1.26 }, num40);
				num43 = 1.0;
			}
		}
		else
		{
			num40 = 1.0;
			num41 = 1.26;
			num42 = 1.26;
			num43 = 1.0;
		}
		steelColumnCheckResult2.AlphaF = num40;
		steelColumnCheckResult2.Cx = num41;
		steelColumnCheckResult2.Cy = num42;
		steelColumnCheckResult2.Comega = num43;
		double num44 = Math.Abs(input.AxialForceKn) * 1000.0;
		double num45 = Math.Max(0.0, input.AxialForceKn) * 1000.0;
		double num46 = Math.Abs(input.ShearForceKn) * 1000.0;
		double num47 = Math.Abs(input.MajorMomentKnm) * 1000000.0;
		double num48 = Math.Abs(input.MinorMomentKnm) * 1000000.0;
		double num49 = Math.Abs(input.BimomentKnm2) * 1000000000.0;
		double num50 = num * gammaC;
		double num51;
		if (input.ShapeType != SteelColumnShapeType.PipeShape)
		{
			num51 = ((input.ShapeType == SteelColumnShapeType.BoxShape) ? (num44 / num16 + num47 / (num21 * 1000.0) + num48 / (num22 * 1000.0)) : (num44 / num16 + num47 / (num21 * 1000.0) + num48 / (num22 * 1000.0) + num49 / ((num5 <= 0.0) ? 1.0 : num5)));
		}
		else
		{
			double num52 = Math.Sqrt(Math.Pow(num47, 2.0) + Math.Pow(num48, 2.0));
			num51 = num44 / num16 + num52 / (num21 * 1000.0);
		}
		double num53 = Math.Pow(num44 / (num16 * num50), 1.5);
		double ratioStrengthPlastic;
		if (input.ShapeType != SteelColumnShapeType.PipeShape)
		{
			if (input.ShapeType != SteelColumnShapeType.BoxShape)
			{
				double num54 = num47 / (num41 * num21 * 1000.0 * num50);
				double num55 = num48 / (num42 * num22 * 1000.0 * num50);
				double num56 = num49 / (num43 * ((num5 <= 0.0) ? 1.0 : num5) * num50);
				ratioStrengthPlastic = num53 + num54 + num55 + num56;
			}
			else
			{
				double num57 = num47 / (num41 * num21 * 1000.0 * num50);
				double num58 = num48 / (num42 * num22 * 1000.0 * num50);
				ratioStrengthPlastic = num53 + num57 + num58;
			}
		}
		else
		{
			double num59 = Math.Sqrt(Math.Pow(num47, 2.0) + Math.Pow(num48, 2.0)) / (num41 * num21 * 1000.0 * num50);
			ratioStrengthPlastic = num53 + num59;
		}
		steelColumnCheckResult2.RatioStrengthElastic = num51 / num50;
		steelColumnCheckResult2.RatioStrengthPlastic = ratioStrengthPlastic;
		double num60;
		if (input.ShapeType == SteelColumnShapeType.PipeShape)
		{
			num60 = 2.0 * num46 / num16;
		}
		else
		{
			num60 = ((input.ShapeType == SteelColumnShapeType.BoxShape) ? (num46 * (num23 * 1000.0) / (2.0 * num17 * num11)) : (num46 * (num23 * 1000.0) / (num17 * num11)));
		}
		steelColumnCheckResult2.RatioShear = num60 / (num2 * gammaC);
		if (!(Math.Abs(input.MinorShearForceKn) <= 0.01))
		{
			double num61 = Math.Abs(input.MinorShearForceKn) * 1000.0;
			double num62 = ((input.ShapeType != SteelColumnShapeType.PipeShape) ? (num61 / (2.0 * num10 * num12)) : (2.0 * num61 / num16));
			double num63 = num2 * gammaC;
			if (num62 > num63)
			{
				steelColumnCheckResult2.Warnings.Add($"Lực cắt trục yếu Vy = {input.MinorShearForceKn:F1} kN gây ứng suất cắt τy = {num62:F2} MPa vượt cường độ cắt tính toán [{num63:F2} MPa].");
			}
		}
		if (!(Math.Abs(input.TorsionKnm) <= 0.01))
		{
			steelColumnCheckResult2.Warnings.Add($"Cột có mô men xoắn T = {input.TorsionKnm:F2} kNm. TCVN 5575:2024 không có công thức giải tích trực tiếp cho xoắn kết hợp nén uốn; cần kiểm toán ứng suất tương đương riêng.");
		}
		double num64;
		double num65;
		double num66;
		if (input.ShapeType != SteelColumnShapeType.PipeShape)
		{
			if (input.ShapeType != SteelColumnShapeType.BoxShape)
			{
				num64 = Math.Abs(input.MajorMomentKnm) / ((Math.Abs(input.AxialForceKn) <= 0.01) ? 0.01 : Math.Abs(input.AxialForceKn)) * 100.0 * (num32 / num21);
				num65 = GdExjqgN09E(num40, num64, num36);
				num66 = num65 * num64;
			}
			else
			{
				num64 = Math.Abs(input.MajorMomentKnm) / ((Math.Abs(input.AxialForceKn) <= 0.01) ? 0.01 : Math.Abs(input.AxialForceKn)) * 100.0 * (num32 / num21);
				num65 = ebZxj1gnj8M(num64, num36);
				num66 = num65 * num64;
			}
		}
		else
		{
			num64 = Math.Sqrt(Math.Pow(input.MajorMomentKnm, 2.0) + Math.Pow(input.MinorMomentKnm, 2.0)) / ((Math.Abs(input.AxialForceKn) <= 0.01) ? 0.01 : Math.Abs(input.AxialForceKn)) * 100.0 * (num32 / num21);
			num65 = e5yxj79mCY7(num64, num36);
			num66 = num65 * num64;
		}
		steelColumnCheckResult2.MxRelative = num64;
		steelColumnCheckResult2.Eta = num65;
		steelColumnCheckResult2.Mef = num66;
		double num67 = WlbxjOvvE4H(num36);
		double num68 = (steelColumnCheckResult2.PhiY = (input.IsIShape ? WlbxjOvvE4H(num38) : XtLxjuV3Sy4(num38)));
		steelColumnCheckResult2.PhiE = num67;
		steelColumnCheckResult2.CCoef = 1.0;
		double phiB = 1.0;
		steelColumnCheckResult2.PhiBPlastic = 1.0;
		steelColumnCheckResult2.PhiB = phiB;
		if (num45 != 0.0)
		{
			if (!input.IsPipeShape)
			{
				if (!input.IsBoxShape)
				{
					steelColumnCheckResult2.PhiB = q7nxjEaRXg1(num24, num18, num17, num34, num15, elasticModulusMpa, num);
					steelColumnCheckResult2.PhiBPlastic = steelColumnCheckResult2.PhiB;
					double num70 = ((num38 > 3.14) ? (WlbxjOvvE4H(3.14) / num68) : 1.0);
					double num71 = num70 / 5.5;
					double num72 = 1.0 / (1.0 + 10.0 * num68 / steelColumnCheckResult2.PhiB);
					double num73;
					if (num64 > 5.0)
					{
						num73 = ((num64 >= 10.0) ? (1.0 / (1.0 + num64 * num68 / steelColumnCheckResult2.PhiB)) : (num71 * (2.0 - 0.2 * num64) + num72 * (0.2 * num64 - 1.0)));
					}
					else
					{
						num73 = num70 / (1.0 + ((num64 > 1.0) ? (0.65 + 0.05 * num64) : 0.7) * num64);
					}
					double num74 = 4.0 * num24 / num18 * Math.Pow(num34 / num15, 2.0);
					double num75 = num47 / num45;
					steelColumnCheckResult2.CMax = (1.0 + num17 / num18 + num74 / 9.87) / (1.0 + 4.0 * ((num17 + num18) / num16 / (num15 * num15) + num75 / num15));
					if (!(num38 <= 3.14))
					{
						num73 = Math.Min(num73, steelColumnCheckResult2.CMax);
					}
					steelColumnCheckResult2.IsCClipped = num73 < 0.3;
					steelColumnCheckResult2.CCoef = Math.Max(0.3, Math.Min(1.0, num73));
					if (num66 <= 20.0)
					{
						steelColumnCheckResult2.PhiE = qQxxjoS4TvC(num36, num66, num67, steelColumnCheckResult2);
						steelColumnCheckResult2.RatioStabilityInPlane = num45 / (steelColumnCheckResult2.PhiE * num16 * num50);
						steelColumnCheckResult2.RatioStabilityOutOfPlane = num45 / (steelColumnCheckResult2.CCoef * num68 * num16 * num50);
						if (!(num48 <= 0.0))
						{
							double double_ = num48 * num16 / (num45 * num22 * 1000.0);
							double num76 = qQxxjoS4TvC(num38, double_, num68, steelColumnCheckResult2) * (0.6 * Math.Pow(steelColumnCheckResult2.CCoef, 1.0 / 3.0) + 0.4 * Math.Pow(steelColumnCheckResult2.CCoef, 0.25));
							steelColumnCheckResult2.RatioStabilityOutOfPlane = Math.Max(steelColumnCheckResult2.RatioStabilityOutOfPlane, num45 / (num76 * num16 * num50));
						}
					}
					else
					{
						steelColumnCheckResult2.IsBeamCheck = true;
						steelColumnCheckResult2.RatioStabilityInPlane = num45 / (Math.Min(num67, num68) * num16 * num50);
						steelColumnCheckResult2.RatioStabilityOutOfPlane = steelColumnCheckResult2.RatioStabilityInPlane + num47 / (steelColumnCheckResult2.PhiB * num21 * 1000.0 * num50) + num48 / (num22 * 1000.0 * num50);
					}
				}
				else
				{
					double num77 = ((num45 <= 0.01 || num22 <= 0.0) ? 0.0 : (num48 * num16 / (num45 * num22 * 1000.0)));
					double num78 = qQxxjoS4TvC(num36, num66, num67, steelColumnCheckResult2);
					double num79 = qQxxjoS4TvC(num38, ebZxj1gnj8M(num77, num38) * num77, num68, steelColumnCheckResult2);
					steelColumnCheckResult2.PhiE = num78;
					steelColumnCheckResult2.PhiY = num79;
					steelColumnCheckResult2.DeltaX = P8kxj4AmSdj(num36, num45, num16, num);
					steelColumnCheckResult2.DeltaY = P8kxj4AmSdj(num38, num45, num16, num);
					double num80 = num45 / (num78 * num16 * num50);
					double num81 = num45 / (num79 * num16 * num50);
					double num82 = ((steelColumnCheckResult2.DeltaX <= 0.0) ? 0.0 : (num47 / (num41 * steelColumnCheckResult2.DeltaX * num21 * 1000.0 * num50)));
					double num83 = ((steelColumnCheckResult2.DeltaY <= 0.0) ? 0.0 : (num48 / (num42 * steelColumnCheckResult2.DeltaY * num22 * 1000.0 * num50)));
					steelColumnCheckResult2.RatioStabilityInPlane = num80 + num82 + num83;
					steelColumnCheckResult2.RatioStabilityOutOfPlane = num81 + num82 + num83;
				}
			}
			else
			{
				double num84 = Math.Max(num36, num38);
				double num85 = e5yxj79mCY7(num64, num84) * num64;
				steelColumnCheckResult2.PhiE = qQxxjoS4TvC(num84, num85, Math.Min(num67, num68), steelColumnCheckResult2);
				steelColumnCheckResult2.RatioStabilityInPlane = num45 / (steelColumnCheckResult2.PhiE * num16 * num50);
				steelColumnCheckResult2.RatioStabilityOutOfPlane = steelColumnCheckResult2.RatioStabilityInPlane;
				steelColumnCheckResult2.ScopeWarnings.AddRange((num85 <= 20.0) ? new string[0] : new string[1] { "Ống có mef > 20: cần kiểm toán như cấu kiện chịu uốn theo Điều 8." });
			}
		}
		else
		{
			phiB = 0.0;
			steelColumnCheckResult2.RatioStabilityOutOfPlane = 0.0;
			steelColumnCheckResult2.RatioStabilityInPlane = phiB;
			if (input.IsIShape && num47 > 0.0)
			{
				steelColumnCheckResult2.PhiB = q7nxjEaRXg1(num24, num18, num17, num34, num15, elasticModulusMpa, num);
				steelColumnCheckResult2.PhiBPlastic = steelColumnCheckResult2.PhiB;
				steelColumnCheckResult2.RatioStabilityOutOfPlane = num47 / (steelColumnCheckResult2.PhiB * num21 * 1000.0 * num50) + num48 / (num22 * 1000.0 * num50);
				steelColumnCheckResult2.IsBeamCheck = true;
			}
		}
		if (input.IsIShape && (!(num47 <= 0.0) || num48 > 0.0) && !input.BracingConditionsVerified)
		{
			steelColumnCheckResult2.ScopeWarnings.Add("Chưa xác nhận giằng chống xoắn và sơ đồ mô men theo 9.2.3/9.2.5/9.2.6; φb dùng sơ đồ từ hai giằng cánh nén trở lên.");
		}
		if (input.IsTapered)
		{
			phiB = double.NaN;
			steelColumnCheckResult2.RatioStabilityOutOfPlane = double.NaN;
			steelColumnCheckResult2.RatioStabilityInPlane = phiB;
		}
		if (input.ShapeType != SteelColumnShapeType.PipeShape)
		{
			if (input.ShapeType != SteelColumnShapeType.BoxShape)
			{
				double num86 = num14 / num11 * Math.Sqrt(num / elasticModulusMpa);
				double num87 = ((!(num36 >= 2.0)) ? (1.3 + 0.15 * Math.Pow(num36, 2.0)) : Math.Min(1.2 + 0.35 * num36, 3.1));
				if (num64 >= 1.0 || !(num64 >= 0.0))
				{
					if (num64 <= 10.0 || !(num64 <= 20.0))
					{
						if (!(num64 <= 20.0))
						{
							num87 = 3.5;
						}
					}
					else
					{
						double num88 = 3.5;
						num87 += (num64 - 10.0) * (num88 - num87) / 10.0;
					}
				}
				else
				{
					double num89 = ((num36 > 2.0) ? Math.Min(1.2 + 0.35 * num36, 2.3) : (1.3 + 0.15 * Math.Pow(num36, 2.0)));
					num87 = num89 + num64 * (num87 - num89);
				}
				steelColumnCheckResult2.LambdaBarW = num86;
				steelColumnCheckResult2.LambdaBarUw = num87;
				steelColumnCheckResult2.RatioWeb = num86 / ((num87 <= 0.01) ? 1.0 : num87);
				double num90 = (num10 - num11) / 2.0 / num12 * Math.Sqrt(num / elasticModulusMpa);
				double num91 = Math.Min(Math.Max(num38, 0.8), 4.0);
				double num92 = 0.36 + 0.1 * num91;
				double num93;
				if (num64 > 5.0)
				{
					if (num64 > 20.0)
					{
						num93 = 0.5;
					}
					else
					{
						double num94 = num92 - 0.01 * (1.5 + 0.7 * num36) * 5.0;
						double num95 = 0.5;
						num93 = num94 + (num64 - 5.0) * (num95 - num94) / 15.0;
					}
				}
				else
				{
					num93 = num92 - 0.01 * (1.5 + 0.7 * num36) * num64;
				}
				if (!(num93 >= 0.2))
				{
					num93 = 0.2;
				}
				steelColumnCheckResult2.LambdaBarF = num90;
				steelColumnCheckResult2.LambdaBarUf = num93;
				steelColumnCheckResult2.RatioFlange = num90 / ((num93 <= 0.01) ? 1.0 : num93);
			}
			else
			{
				double num96 = num14 / num11 * Math.Sqrt(num / elasticModulusMpa);
				double num97 = ((!(num36 >= 2.0)) ? (1.3 + 0.15 * Math.Pow(num36, 2.0)) : Math.Min(1.2 + 0.35 * num36, 3.1));
				if (!(num64 >= 1.0) && num64 >= 0.0)
				{
					double num98 = ((num36 > 2.0) ? Math.Min(1.2 + 0.35 * num36, 2.3) : (1.3 + 0.15 * Math.Pow(num36, 2.0)));
					num97 = num98 + num64 * (num97 - num98);
				}
				else if (!(num64 <= 10.0) && num64 <= 20.0)
				{
					double num99 = 3.5;
					num97 += (num64 - 10.0) * (num99 - num97) / 10.0;
				}
				else if (num64 > 20.0)
				{
					num97 = 3.5;
				}
				steelColumnCheckResult2.LambdaBarW = num96;
				steelColumnCheckResult2.LambdaBarUw = num97;
				steelColumnCheckResult2.RatioWeb = num96 / ((num97 <= 0.01) ? 1.0 : num97);
				double num100 = num10 - 2.0 * num11;
				if (!(num100 > 0.0))
				{
					num100 = 10.0;
				}
				double num101 = num100 / num12 * Math.Sqrt(num / elasticModulusMpa);
				double num102 = Math.Min(Math.Max(num38, 0.8), 4.0);
				double num103 = Math.Min(1.2 + 0.35 * num102, 2.3);
				double num104 = Math.Min(Math.Max((!(num45 <= 0.01) && !(num22 <= 0.0)) ? (num48 / (num22 * 1000.0) / (num45 / num16)) : 0.0, 0.0), 5.0);
				double num105 = num103 - 0.01 * (5.3 + 1.3 * num102) * num104;
				if (!(num105 >= 0.5))
				{
					num105 = 0.5;
				}
				steelColumnCheckResult2.LambdaBarF = num101;
				steelColumnCheckResult2.LambdaBarUf = num105;
				steelColumnCheckResult2.RatioFlange = num101 / ((num105 <= 0.01) ? 1.0 : num105);
			}
		}
		else
		{
			double num106 = num9;
			double num107 = num11;
			double num108 = num106 / ((num107 <= 0.01) ? 1.0 : num107);
			double num109 = Math.Min(90.0, 1.8 / Math.Sqrt(num / elasticModulusMpa));
			steelColumnCheckResult2.LambdaBarW = num108;
			steelColumnCheckResult2.LambdaBarUw = num109;
			steelColumnCheckResult2.RatioWeb = num108 / ((num109 <= 0.01) ? 1.0 : num109);
			steelColumnCheckResult2.LambdaBarF = 0.0;
			steelColumnCheckResult2.LambdaBarUf = 0.0;
			steelColumnCheckResult2.RatioFlange = 0.0;
		}
		double num110 = Math.Max(num35, num37);
		double num111 = ((!(steelColumnCheckResult2.PhiE <= 0.0) && num16 > 0.0 && !(num50 <= 0.0)) ? (num44 / (steelColumnCheckResult2.PhiE * num16 * num50)) : 0.5);
		if (!(num111 >= 0.5))
		{
			num111 = 0.5;
		}
		if (!(num111 <= 1.0))
		{
			num111 = 1.0;
		}
		double num112 = 180.0 - 60.0 * num111;
		steelColumnCheckResult2.LamMax = num110;
		steelColumnCheckResult2.LamLimit = num112;
		steelColumnCheckResult2.RatioSlenderness = num110 / ((num112 <= 0.01) ? 1.0 : num112);
		s3qxj8oVOqw(steelColumnCheckResult2, input, num50);
		return steelColumnCheckResult2;
	}

	private static void s3qxj8oVOqw(SteelColumnCheckResult steelColumnCheckResult_0, SteelColumnInput steelColumnInput_0, double double_0)
	{
		List<SteelColumnCheckItem> checks = steelColumnCheckResult_0.Checks;
		checks.Clear();
		List<SteelColumnCalcStep> explanationSteps = steelColumnCheckResult_0.ExplanationSteps;
		explanationSteps.Clear();
		List<string> warnings = steelColumnCheckResult_0.Warnings;
		SteelColumnSectionProperties properties = steelColumnCheckResult_0.Properties;
		double num = Math.Abs(steelColumnInput_0.AxialForceKn) * 1000.0;
		double num2 = Math.Abs(steelColumnInput_0.MajorMomentKnm) * 1000000.0;
		double num3 = steelColumnCheckResult_0.FvdMpa * steelColumnInput_0.GammaC;
		SteelColumnCheckItem item;
		if (steelColumnInput_0.ShapeType == SteelColumnShapeType.PipeShape)
		{
			item = new SteelColumnCheckItem
			{
				Index = 1,
				Name = "Độ bền cắt vỏ ống mỏng",
				Symbol = "τ_max",
				Formula = "2·V / A ≤ fvd·γc",
				Substitution = $"τ_max = 2 · {Math.Abs(steelColumnInput_0.ShearForceKn):F1}·10³ / {properties.AgrossMm2:F0} = {steelColumnCheckResult_0.RatioShear * num3:F2} MPa ≤ [fv] = fvd·γc = {steelColumnCheckResult_0.FvdMpa:F2}·{steelColumnInput_0.GammaC:F2} = {num3:F2} MPa",
				Demand = $"{steelColumnCheckResult_0.RatioShear * num3:F2} MPa",
				Capacity = $"[fv] = {num3:F2} MPa",
				Unit = "MPa",
				Ratio = steelColumnCheckResult_0.RatioShear,
				State = ((steelColumnCheckResult_0.RatioShear > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
				StatusText = ((steelColumnCheckResult_0.RatioShear > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
				RatioPercentText = $"{steelColumnCheckResult_0.RatioShear * 100.0:F1}%",
				Clause = "Điều 8.1.2 TCVN 5575:2024"
			};
		}
		else
		{
			item = ((steelColumnInput_0.ShapeType == SteelColumnShapeType.BoxShape) ? new SteelColumnCheckItem
			{
				Index = 1,
				Name = "Độ bền cắt 2 vách bụng hộp",
				Symbol = "τ_x",
				Formula = "Vx·Sx / (2·Ix·tw)",
				Substitution = $"τx = ({Math.Abs(steelColumnInput_0.ShearForceKn):F1}·10³ · {properties.SxMm3:F0}) / (2 · {properties.IxMm4:F0} · {steelColumnInput_0.WebThicknessMm:F1}) = {steelColumnCheckResult_0.RatioShear * num3:F2} MPa ≤ [fv] = fvd·γc = {steelColumnCheckResult_0.FvdMpa:F2}·{steelColumnInput_0.GammaC:F2} = {num3:F2} MPa",
				Demand = $"{steelColumnCheckResult_0.RatioShear * num3:F2} MPa",
				Capacity = $"[fv] = {num3:F2} MPa",
				Unit = "MPa",
				Ratio = steelColumnCheckResult_0.RatioShear,
				State = ((steelColumnCheckResult_0.RatioShear > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
				StatusText = ((steelColumnCheckResult_0.RatioShear > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
				RatioPercentText = $"{steelColumnCheckResult_0.RatioShear * 100.0:F1}%",
				Clause = "Điều 8.1.2 TCVN 5575:2024"
			} : new SteelColumnCheckItem
			{
				Index = 1,
				Name = "Độ bền cắt dọc trục mạnh",
				Symbol = "τ_x",
				Formula = "Vx·Sx / (Ix·tw)",
				Substitution = $"τx = ({Math.Abs(steelColumnInput_0.ShearForceKn):F1}·10³ · {properties.SxMm3:F0}) / ({properties.IxMm4:F0} · {steelColumnInput_0.WebThicknessMm:F1}) = {steelColumnCheckResult_0.RatioShear * num3:F2} MPa ≤ [fv] = fvd·γc = {steelColumnCheckResult_0.FvdMpa:F2}·{steelColumnInput_0.GammaC:F2} = {num3:F2} MPa",
				Demand = $"{steelColumnCheckResult_0.RatioShear * num3:F2} MPa",
				Capacity = $"[fv] = {num3:F2} MPa",
				Unit = "MPa",
				Ratio = steelColumnCheckResult_0.RatioShear,
				State = ((steelColumnCheckResult_0.RatioShear > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
				StatusText = ((steelColumnCheckResult_0.RatioShear > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
				RatioPercentText = $"{steelColumnCheckResult_0.RatioShear * 100.0:F1}%",
				Clause = "Điều 8.1.2 TCVN 5575:2024"
			});
		}
		checks.Add(item);
		SteelColumnCheckItem item2;
		if (steelColumnInput_0.ShapeType != SteelColumnShapeType.PipeShape)
		{
			item2 = new SteelColumnCheckItem
			{
				Index = 2,
				Name = "Độ bền uốn nén Cấp 1 (Đàn hồi)",
				Symbol = "σ_el",
				Formula = ((steelColumnInput_0.ShapeType != SteelColumnShapeType.BoxShape) ? "N/A + Mx/Wx + My/Wy + B/Wω" : "N/A + Mx/Wx + My/Wy"),
				Substitution = $"σ_el = {Math.Abs(steelColumnInput_0.AxialForceKn):F1}·10³/{properties.AgrossMm2:F0} + {Math.Abs(steelColumnInput_0.MajorMomentKnm):F1}·10⁶/{properties.WxMm3:F0} = {num / properties.AgrossMm2:F2} + {num2 / properties.WxMm3:F2} = {steelColumnCheckResult_0.RatioStrengthElastic * double_0:F2} MPa ≤ [f] = fyd·γc = {steelColumnCheckResult_0.FydMpa:F2}·{steelColumnInput_0.GammaC:F2} = {double_0:F2} MPa",
				Demand = $"{steelColumnCheckResult_0.RatioStrengthElastic * double_0:F2} MPa",
				Capacity = $"[f] = {double_0:F2} MPa",
				Unit = "MPa",
				Ratio = steelColumnCheckResult_0.RatioStrengthElastic,
				State = ((steelColumnCheckResult_0.RatioStrengthElastic > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
				StatusText = ((steelColumnCheckResult_0.RatioStrengthElastic > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
				RatioPercentText = $"{steelColumnCheckResult_0.RatioStrengthElastic * 100.0:F1}%",
				Clause = "Điều 9.1.1 TCVN 5575:2024"
			};
		}
		else
		{
			double num4 = Math.Sqrt(Math.Pow(num2, 2.0) + Math.Pow(Math.Abs(steelColumnInput_0.MinorMomentKnm) * 1000000.0, 2.0));
			item2 = new SteelColumnCheckItem
			{
				Index = 2,
				Name = "Độ bền uốn nén Cấp 1 (Đàn hồi)",
				Symbol = "σ_el",
				Formula = "N/A + M/W ≤ fyd·γc",
				Substitution = $"σ_el = {Math.Abs(steelColumnInput_0.AxialForceKn):F1}·10³/{properties.AgrossMm2:F0} + {num4 / 1000000.0:F1}·10⁶/{properties.WxMm3:F0} = {num / properties.AgrossMm2:F2} + {num4 / properties.WxMm3:F2} = {steelColumnCheckResult_0.RatioStrengthElastic * double_0:F2} MPa ≤ [f] = {double_0:F2} MPa",
				Demand = $"{steelColumnCheckResult_0.RatioStrengthElastic * double_0:F2} MPa",
				Capacity = $"[f] = {double_0:F2} MPa",
				Unit = "MPa",
				Ratio = steelColumnCheckResult_0.RatioStrengthElastic,
				State = ((steelColumnCheckResult_0.RatioStrengthElastic > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
				StatusText = ((steelColumnCheckResult_0.RatioStrengthElastic > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
				RatioPercentText = $"{steelColumnCheckResult_0.RatioStrengthElastic * 100.0:F1}%",
				Clause = "Điều 9.1.1 TCVN 5575:2024"
			};
		}
		checks.Add(item2);
		double value = Math.Pow(num / (properties.AgrossMm2 * double_0), 1.5);
		SteelColumnCheckItem item3;
		if (steelColumnInput_0.ShapeType != SteelColumnShapeType.PipeShape)
		{
			double value2 = num2 / (steelColumnCheckResult_0.Cx * properties.WxMm3 * double_0);
			item3 = new SteelColumnCheckItem
			{
				Index = 3,
				Name = "Độ bền uốn nén Cấp 2 (Đàn dẻo)",
				Symbol = "σ_pl",
				Formula = "(N/(A·[f]))^1.5 + Mx/(cx·Wx·[f]) + My/(cy·Wy·[f])",
				Substitution = $"[({Math.Abs(steelColumnInput_0.AxialForceKn):F1}·10³ / ({properties.AgrossMm2:F0}·{double_0:F2}))]^1.5 + {Math.Abs(steelColumnInput_0.MajorMomentKnm):F1}·10⁶ / ({steelColumnCheckResult_0.Cx:F3}·{properties.WxMm3:F0}·{double_0:F2}) = {value:F3} + {value2:F3} = {steelColumnCheckResult_0.RatioStrengthPlastic:F3} ≤ 1.00",
				Demand = $"{steelColumnCheckResult_0.RatioStrengthPlastic:F3}",
				Capacity = "1.00",
				Unit = "—",
				Ratio = steelColumnCheckResult_0.RatioStrengthPlastic,
				State = ((steelColumnCheckResult_0.RatioStrengthPlastic > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
				StatusText = ((steelColumnCheckResult_0.RatioStrengthPlastic > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
				RatioPercentText = $"{steelColumnCheckResult_0.RatioStrengthPlastic * 100.0:F1}%",
				Clause = ((steelColumnInput_0.ShapeType != SteelColumnShapeType.BoxShape) ? "Điều 9.1.1 - Công thức (104)" : "Điều 9.1.1 & Bảng E.1 (Loại 3)")
			};
		}
		else
		{
			double num5 = Math.Sqrt(Math.Pow(num2, 2.0) + Math.Pow(Math.Abs(steelColumnInput_0.MinorMomentKnm) * 1000000.0, 2.0));
			double value3 = num5 / (steelColumnCheckResult_0.Cx * properties.WxMm3 * double_0);
			item3 = new SteelColumnCheckItem
			{
				Index = 3,
				Name = "Độ bền uốn nén Cấp 2 (Đàn dẻo)",
				Symbol = "σ_pl",
				Formula = "(N/(A·[f]))^1.5 + M/(c·W·[f]) ≤ 1.00",
				Substitution = $"[({Math.Abs(steelColumnInput_0.AxialForceKn):F1}·10³ / ({properties.AgrossMm2:F0}·{double_0:F2}))]^1.5 + {num5 / 1000000.0:F1}·10⁶ / ({steelColumnCheckResult_0.Cx:F3}·{properties.WxMm3:F0}·{double_0:F2}) = {value:F3} + {value3:F3} = {steelColumnCheckResult_0.RatioStrengthPlastic:F3} ≤ 1.00",
				Demand = $"{steelColumnCheckResult_0.RatioStrengthPlastic:F3}",
				Capacity = "1.00",
				Unit = "—",
				Ratio = steelColumnCheckResult_0.RatioStrengthPlastic,
				State = ((steelColumnCheckResult_0.RatioStrengthPlastic > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
				StatusText = ((steelColumnCheckResult_0.RatioStrengthPlastic > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
				RatioPercentText = $"{steelColumnCheckResult_0.RatioStrengthPlastic * 100.0:F1}%",
				Clause = "Điều 9.1.1 & Bảng E.1 (Loại 4)"
			};
		}
		checks.Add(item3);
		SteelColumnCheckItem item4;
		if (steelColumnInput_0.ShapeType == SteelColumnShapeType.PipeShape)
		{
			item4 = new SteelColumnCheckItem
			{
				Index = 4,
				Name = "Ổn định uốn phẳng nén lệch tâm",
				Symbol = "N / (φe·A)",
				Formula = "N / (φe · A · fyd · γc) ≤ 1.00",
				Substitution = $"N / (φe·A) = {Math.Abs(steelColumnInput_0.AxialForceKn):F1}·10³ / ({steelColumnCheckResult_0.PhiE:F3} · {properties.AgrossMm2:F0}) = {steelColumnCheckResult_0.RatioStabilityInPlane * double_0:F2} MPa ≤ [f] = {double_0:F2} MPa",
				Demand = $"{steelColumnCheckResult_0.RatioStabilityInPlane * double_0:F2} MPa",
				Capacity = $"[f] = {double_0:F2} MPa",
				Unit = "MPa",
				Ratio = steelColumnCheckResult_0.RatioStabilityInPlane,
				State = ((steelColumnCheckResult_0.RatioStabilityInPlane > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
				StatusText = ((steelColumnCheckResult_0.RatioStabilityInPlane > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
				RatioPercentText = $"{steelColumnCheckResult_0.RatioStabilityInPlane * 100.0:F1}%",
				Clause = "Điều 9.2.2 - Công thức 108"
			};
		}
		else
		{
			item4 = ((steelColumnInput_0.ShapeType == SteelColumnShapeType.BoxShape) ? new SteelColumnCheckItem
			{
				Index = 4,
				Name = "Ổn định trong MP (x-x) Hộp kín",
				Symbol = "CT. 120",
				Formula = "N/(φex·A·[f]) + Mx/(cx·δx·Wx·[f]) + My/(cy·δy·Wy·[f]) ≤ 1.00",
				Substitution = $"N/(φex·A·[f]) + Mx/(cx·δx·Wx·[f]) + My/(cy·δy·Wy·[f]) = {steelColumnCheckResult_0.RatioStabilityInPlane:F3} ≤ 1.00 (φex = {steelColumnCheckResult_0.PhiE:F3}, cx = {steelColumnCheckResult_0.Cx:F2}, δx = {steelColumnCheckResult_0.DeltaX:F3}, δy = {steelColumnCheckResult_0.DeltaY:F3})",
				Demand = $"{steelColumnCheckResult_0.RatioStabilityInPlane:F3}",
				Capacity = "1.00",
				Unit = "—",
				Ratio = steelColumnCheckResult_0.RatioStabilityInPlane,
				State = ((steelColumnCheckResult_0.RatioStabilityInPlane > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
				StatusText = ((steelColumnCheckResult_0.RatioStabilityInPlane > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
				RatioPercentText = $"{steelColumnCheckResult_0.RatioStabilityInPlane * 100.0:F1}%",
				Clause = "Điều 9.2.10 - Công thức 120"
			} : new SteelColumnCheckItem
			{
				Index = 4,
				Name = (steelColumnCheckResult_0.IsBeamCheck ? "Ổn định trong MP (Rẽ nhánh LTB)" : "Ổn định trong MP uốn (x-x)"),
				Symbol = (steelColumnCheckResult_0.IsBeamCheck ? "mef > 20" : "N / (φe·A)"),
				Formula = ((!steelColumnCheckResult_0.IsBeamCheck) ? "N / (φe · A · fyd · γc)" : "Mô-men lớn lấn át lực nén -> chuyển sang Điều 8"),
				Substitution = (steelColumnCheckResult_0.IsBeamCheck ? $"mef = {steelColumnCheckResult_0.Mef:F2} > 20.0 (Kiểm tra ngoài MP như dầm uốn)" : $"N / (φe·A) = {Math.Abs(steelColumnInput_0.AxialForceKn):F1}·10³ / ({steelColumnCheckResult_0.PhiE:F3} · {properties.AgrossMm2:F0}) = {steelColumnCheckResult_0.RatioStabilityInPlane * double_0:F2} MPa ≤ [f] = fyd·γc = {double_0:F2} MPa"),
				Demand = ((!steelColumnCheckResult_0.IsBeamCheck) ? $"{steelColumnCheckResult_0.RatioStabilityInPlane * double_0:F2} MPa" : "—"),
				Capacity = ((!steelColumnCheckResult_0.IsBeamCheck) ? $"[f] = {double_0:F2} MPa" : "—"),
				Unit = "MPa",
				Ratio = steelColumnCheckResult_0.RatioStabilityInPlane,
				State = (steelColumnCheckResult_0.IsBeamCheck ? SteelColumnCheckState.NotRequired : ((steelColumnCheckResult_0.RatioStabilityInPlane > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass)),
				StatusText = (steelColumnCheckResult_0.IsBeamCheck ? "MIỄN (LTB)" : ((steelColumnCheckResult_0.RatioStabilityInPlane > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT")),
				RatioPercentText = (steelColumnCheckResult_0.IsBeamCheck ? "—" : $"{steelColumnCheckResult_0.RatioStabilityInPlane * 100.0:F1}%"),
				Clause = "Điều 9.2.2 - Công thức 108"
			});
		}
		checks.Add(item4);
		SteelColumnCheckItem item5;
		if (steelColumnInput_0.ShapeType != SteelColumnShapeType.PipeShape)
		{
			item5 = ((steelColumnInput_0.ShapeType == SteelColumnShapeType.BoxShape) ? new SteelColumnCheckItem
			{
				Index = 5,
				Name = "Ổn định ngoài MP (y-y) Hộp kín",
				Symbol = "CT. 119",
				Formula = "N/(φey·A·[f]) + Mx/(cx·δx·Wx·[f]) + My/(cy·δy·Wy·[f]) ≤ 1.00",
				Substitution = $"N/(φey·A·[f]) + Mx/(cx·δx·Wx·[f]) + My/(cy·δy·Wy·[f]) = {steelColumnCheckResult_0.RatioStabilityOutOfPlane:F3} ≤ 1.00 (φey = {steelColumnCheckResult_0.PhiY:F3}, cy = {steelColumnCheckResult_0.Cy:F2}, δx = {steelColumnCheckResult_0.DeltaX:F3}, δy = {steelColumnCheckResult_0.DeltaY:F3})",
				Demand = $"{steelColumnCheckResult_0.RatioStabilityOutOfPlane:F3}",
				Capacity = "1.00",
				Unit = "—",
				Ratio = steelColumnCheckResult_0.RatioStabilityOutOfPlane,
				State = ((steelColumnCheckResult_0.RatioStabilityOutOfPlane > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
				StatusText = ((steelColumnCheckResult_0.RatioStabilityOutOfPlane > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
				RatioPercentText = $"{steelColumnCheckResult_0.RatioStabilityOutOfPlane * 100.0:F1}%",
				Clause = "Điều 9.2.10 - Công thức 119"
			} : new SteelColumnCheckItem
			{
				Index = 5,
				Name = ((!steelColumnCheckResult_0.IsBeamCheck) ? "Ổn định ngoài MP uốn (y-y)" : "Ổn định uốn lật ngoài MP (LTB dầm)"),
				Symbol = ((!steelColumnCheckResult_0.IsBeamCheck) ? "N / (c·φy·A)" : "Mx / (φb,pl·Wx)"),
				Formula = ((!steelColumnCheckResult_0.IsBeamCheck) ? "N / (c · φy · A · fyd · γc)" : "Mx / (φb,pl · Wx · fyd · γc)"),
				Substitution = (steelColumnCheckResult_0.IsBeamCheck ? $"Mx / (φb,pl·Wx) = {Math.Abs(steelColumnInput_0.MajorMomentKnm):F1}·10⁶ / ({steelColumnCheckResult_0.PhiBPlastic:F3} · {properties.WxMm3:F0}) = {steelColumnCheckResult_0.RatioStabilityOutOfPlane * double_0:F2} MPa ≤ [f] = fyd·γc = {steelColumnCheckResult_0.FydMpa:F2}·{steelColumnInput_0.GammaC:F2} = {double_0:F2} MPa" : $"N / (c·φy·A) = {Math.Abs(steelColumnInput_0.AxialForceKn):F1}·10³ / ({steelColumnCheckResult_0.CCoef:F3} · {steelColumnCheckResult_0.PhiY:F3} · {properties.AgrossMm2:F0}) = {steelColumnCheckResult_0.RatioStabilityOutOfPlane * double_0:F2} MPa ≤ [f] = fyd·γc = {steelColumnCheckResult_0.FydMpa:F2}·{steelColumnInput_0.GammaC:F2} = {double_0:F2} MPa"),
				Demand = $"{steelColumnCheckResult_0.RatioStabilityOutOfPlane * double_0:F2} MPa",
				Capacity = $"[f] = {double_0:F2} MPa",
				Unit = "MPa",
				Ratio = steelColumnCheckResult_0.RatioStabilityOutOfPlane,
				State = ((steelColumnCheckResult_0.RatioStabilityOutOfPlane > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
				StatusText = ((steelColumnCheckResult_0.RatioStabilityOutOfPlane > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
				RatioPercentText = $"{steelColumnCheckResult_0.RatioStabilityOutOfPlane * 100.0:F1}%",
				Clause = (steelColumnCheckResult_0.IsBeamCheck ? "Điều 8.2 & Phụ lục F" : "Điều 9.2.4 - Công thức 110")
			});
		}
		else
		{
			item5 = ((!(Math.Abs(steelColumnInput_0.EffectiveLengthInPlaneM - steelColumnInput_0.EffectiveLengthOutOfPlaneM) >= 0.01)) ? new SteelColumnCheckItem
			{
				Index = 5,
				Name = "Ổn định ngoài MP (Đẳng hướng tròn)",
				Symbol = "Đồng nhất trong MP",
				Formula = "Tiết diện tròn đẳng hướng, Lx = Ly -> Đồng nhất với Mục 4",
				Substitution = $"Ống tròn đối xứng trục hoàn toàn, Lx = Ly = {steelColumnInput_0.EffectiveLengthInPlaneM:F2} m -> Tỷ số ngoài MP = {steelColumnCheckResult_0.RatioStabilityOutOfPlane * 100.0:F1}%",
				Demand = $"{steelColumnCheckResult_0.RatioStabilityOutOfPlane * double_0:F2} MPa",
				Capacity = $"[f] = {double_0:F2} MPa",
				Unit = "MPa",
				Ratio = steelColumnCheckResult_0.RatioStabilityOutOfPlane,
				State = ((steelColumnCheckResult_0.RatioStabilityOutOfPlane > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
				StatusText = ((steelColumnCheckResult_0.RatioStabilityOutOfPlane > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
				RatioPercentText = $"{steelColumnCheckResult_0.RatioStabilityOutOfPlane * 100.0:F1}%",
				Clause = "Điều 9.2.2 TCVN 5575:2024"
			} : new SteelColumnCheckItem
			{
				Index = 5,
				Name = "Ổn định ngoài MP (Điều 9.2.10 - Ống tròn)",
				Symbol = "CT. 119",
				Formula = "N / (φy·A·[f]) + M / (c·δ·W·[f]) ≤ 1.00",
				Substitution = $"N/(φy·A·[f]) + M/(c·δ·W·[f]) = {steelColumnCheckResult_0.RatioStabilityOutOfPlane:F3} ≤ 1.00 (c = {steelColumnCheckResult_0.CCoef:F2}, φy = {steelColumnCheckResult_0.PhiY:F3})",
				Demand = $"{steelColumnCheckResult_0.RatioStabilityOutOfPlane:F3}",
				Capacity = "1.00",
				Unit = "—",
				Ratio = steelColumnCheckResult_0.RatioStabilityOutOfPlane,
				State = ((steelColumnCheckResult_0.RatioStabilityOutOfPlane > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
				StatusText = ((steelColumnCheckResult_0.RatioStabilityOutOfPlane > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
				RatioPercentText = $"{steelColumnCheckResult_0.RatioStabilityOutOfPlane * 100.0:F1}%",
				Clause = "Điều 9.2.10 - Công thức 119"
			});
		}
		checks.Add(item5);
		SteelColumnCheckItem item6;
		if (steelColumnInput_0.ShapeType == SteelColumnShapeType.PipeShape)
		{
			item6 = new SteelColumnCheckItem
			{
				Index = 6,
				Name = "Ổn định vách vỏ trụ ống tròn (D/t)",
				Symbol = "D/t ≤ [D/t]",
				Formula = "D/t ≤ min(90, 1.80 / √(fyd/E))",
				Substitution = $"D/t = {properties.H:F1}/{properties.Tw:F1} = {steelColumnCheckResult_0.LambdaBarW:F1} ≤ [D/t] = min(90, 1.80 / √({steelColumnCheckResult_0.FydMpa:F2}/{steelColumnInput_0.ElasticModulusMpa:F0})) = {steelColumnCheckResult_0.LambdaBarUw:F1}",
				Demand = $"{steelColumnCheckResult_0.LambdaBarW:F1}",
				Capacity = $"[D/t] = {steelColumnCheckResult_0.LambdaBarUw:F1}",
				Unit = "—",
				Ratio = steelColumnCheckResult_0.RatioWeb,
				State = ((steelColumnCheckResult_0.RatioWeb > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
				StatusText = ((steelColumnCheckResult_0.RatioWeb > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
				RatioPercentText = $"{steelColumnCheckResult_0.RatioWeb * 100.0:F1}%",
				Clause = "Điều 7.3.11 (CT 39) & 9.4.8"
			};
		}
		else
		{
			item6 = ((steelColumnInput_0.ShapeType == SteelColumnShapeType.BoxShape) ? new SteelColumnCheckItem
			{
				Index = 6,
				Name = "Ổn định cục bộ 2 bản bụng hộp",
				Symbol = "λ\u0304w ≤ [λ\u0304uw]",
				Formula = "(hef / tw) · √(fyd / E)",
				Substitution = $"λ\u0304w = ({properties.Hef:F1} / {steelColumnInput_0.WebThicknessMm:F1}) · √({steelColumnCheckResult_0.FydMpa:F2} / {steelColumnInput_0.ElasticModulusMpa:F0}) = {steelColumnCheckResult_0.LambdaBarW:F2} ≤ [λ\u0304uw] = {steelColumnCheckResult_0.LambdaBarUw:F2} (Bảng 23 Loại 2)",
				Demand = $"{steelColumnCheckResult_0.LambdaBarW:F2}",
				Capacity = $"[λ\u0304uw] = {steelColumnCheckResult_0.LambdaBarUw:F2}",
				Unit = "—",
				Ratio = steelColumnCheckResult_0.RatioWeb,
				State = ((steelColumnCheckResult_0.RatioWeb > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
				StatusText = ((steelColumnCheckResult_0.RatioWeb > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
				RatioPercentText = $"{steelColumnCheckResult_0.RatioWeb * 100.0:F1}%",
				Clause = "Điều 9.4.2 & Bảng 23 (Loại 2)"
			} : new SteelColumnCheckItem
			{
				Index = 6,
				Name = "Ổn định cục bộ bản bụng cột",
				Symbol = "λ\u0304w ≤ [λ\u0304uw]",
				Formula = "(hef / tw) · √(fyd / E)",
				Substitution = $"λ\u0304w = ({properties.Hef:F1} / {steelColumnInput_0.WebThicknessMm:F1}) · √({steelColumnCheckResult_0.FydMpa:F2} / {steelColumnInput_0.ElasticModulusMpa:F0}) = {steelColumnCheckResult_0.LambdaBarW:F2} ≤ [λ\u0304uw] = {steelColumnCheckResult_0.LambdaBarUw:F2} (Bảng 23 TCVN 5575:2024)",
				Demand = $"{steelColumnCheckResult_0.LambdaBarW:F2}",
				Capacity = $"[λ\u0304uw] = {steelColumnCheckResult_0.LambdaBarUw:F2}",
				Unit = "—",
				Ratio = steelColumnCheckResult_0.RatioWeb,
				State = ((steelColumnCheckResult_0.RatioWeb > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
				StatusText = ((steelColumnCheckResult_0.RatioWeb > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
				RatioPercentText = $"{steelColumnCheckResult_0.RatioWeb * 100.0:F1}%",
				Clause = "Điều 9.4.2 & Bảng 23"
			});
		}
		checks.Add(item6);
		SteelColumnCheckItem item7;
		if (steelColumnInput_0.ShapeType == SteelColumnShapeType.PipeShape)
		{
			item7 = new SteelColumnCheckItem
			{
				Index = 7,
				Name = "Ổn định bản cánh (Ống tròn)",
				Symbol = "Miễn",
				Formula = "Đẳng hướng vỏ trụ tròn — đã kiểm toán qua tỷ số D/t tại Mục 6",
				Substitution = "Ống tròn đối xứng trục, không có bản cánh riêng biệt",
				Demand = "—",
				Capacity = "—",
				Unit = "—",
				Ratio = 0.0,
				State = SteelColumnCheckState.NotRequired,
				StatusText = "MIỄN (ĐẲNG HƯỚNG)",
				RatioPercentText = "—",
				Clause = "Điều 9.4.8 TCVN 5575:2024"
			};
		}
		else
		{
			item7 = ((steelColumnInput_0.ShapeType == SteelColumnShapeType.BoxShape) ? new SteelColumnCheckItem
			{
				Index = 7,
				Name = "Ổn định cục bộ bản cánh hộp",
				Symbol = "λ\u0304f ≤ [λ\u0304uf]",
				Formula = "(bef / tf) · √(fyd / E)",
				Substitution = $"λ\u0304f = ({properties.Bf - 2.0 * steelColumnInput_0.WebThicknessMm:F1} / {steelColumnInput_0.FlangeThicknessMm:F1}) · √({steelColumnCheckResult_0.FydMpa:F2} / {steelColumnInput_0.ElasticModulusMpa:F0}) = {steelColumnCheckResult_0.LambdaBarF:F2} ≤ [λ\u0304uf] = {steelColumnCheckResult_0.LambdaBarUf:F2} (Bảng 24 CT 132)",
				Demand = $"{steelColumnCheckResult_0.LambdaBarF:F2}",
				Capacity = $"[λ\u0304uf] = {steelColumnCheckResult_0.LambdaBarUf:F2}",
				Unit = "—",
				Ratio = steelColumnCheckResult_0.RatioFlange,
				State = ((steelColumnCheckResult_0.RatioFlange > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
				StatusText = ((steelColumnCheckResult_0.RatioFlange > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
				RatioPercentText = $"{steelColumnCheckResult_0.RatioFlange * 100.0:F1}%",
				Clause = "Mục 9.4.7 & Bảng 24 - CT (132)"
			} : new SteelColumnCheckItem
			{
				Index = 7,
				Name = "Ổn định cục bộ bản cánh nén",
				Symbol = "λ\u0304f ≤ [λ\u0304uf]",
				Formula = "[(bf - tw) / (2·tf)] · √(fyd / E)",
				Substitution = $"λ\u0304f = [({steelColumnInput_0.FlangeWidthMm:F1} - {steelColumnInput_0.WebThicknessMm:F1}) / (2·{steelColumnInput_0.FlangeThicknessMm:F1})] · √({steelColumnCheckResult_0.FydMpa:F2} / {steelColumnInput_0.ElasticModulusMpa:F0}) = {steelColumnCheckResult_0.LambdaBarF:F2} ≤ [λ\u0304uf] = {steelColumnCheckResult_0.LambdaBarUf:F2} (Bảng 24 TCVN 5575:2024)",
				Demand = $"{steelColumnCheckResult_0.LambdaBarF:F2}",
				Capacity = $"[λ\u0304uf] = {steelColumnCheckResult_0.LambdaBarUf:F2}",
				Unit = "—",
				Ratio = steelColumnCheckResult_0.RatioFlange,
				State = ((steelColumnCheckResult_0.RatioFlange > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
				StatusText = ((steelColumnCheckResult_0.RatioFlange > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
				RatioPercentText = $"{steelColumnCheckResult_0.RatioFlange * 100.0:F1}%",
				Clause = "Mục 9.4.7 & Bảng 24"
			});
		}
		checks.Add(item7);
		string name;
		if (steelColumnInput_0.ShapeType == SteelColumnShapeType.PipeShape)
		{
			name = "Độ mảnh giới hạn cột ống tròn";
		}
		else
		{
			name = ((steelColumnInput_0.ShapeType != SteelColumnShapeType.BoxShape) ? "Độ mảnh giới hạn của cột" : "Độ mảnh giới hạn cột thép hộp");
		}
		SteelColumnCheckItem item8 = new SteelColumnCheckItem
		{
			Index = 8,
			Name = name,
			Symbol = "λmax ≤ [λu]",
			Formula = "max(λx, λy) ≤ 180 - 60·α (với α ≥ 0.5)",
			Substitution = $"λmax = max({steelColumnCheckResult_0.LamX:F1}, {steelColumnCheckResult_0.LamY:F1}) = {steelColumnCheckResult_0.LamMax:F1} ≤ [λu] = {steelColumnCheckResult_0.LamLimit:F1} (Bảng 33 TCVN 5575:2024)",
			Demand = $"{steelColumnCheckResult_0.LamMax:F1}",
			Capacity = $"[λu] = {steelColumnCheckResult_0.LamLimit:F1}",
			Unit = "—",
			Ratio = steelColumnCheckResult_0.RatioSlenderness,
			State = ((steelColumnCheckResult_0.RatioSlenderness > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
			StatusText = ((steelColumnCheckResult_0.RatioSlenderness > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
			RatioPercentText = $"{steelColumnCheckResult_0.RatioSlenderness * 100.0:F1}%",
			Clause = "Điều 10.4.1 - Bảng 33 (Mục 4)"
		};
		checks.Add(item8);
		double num6 = 0.0;
		string maxRatioCheckName = "—";
		bool flag = false;
		foreach (SteelColumnCheckItem item9 in checks)
		{
			if (item9.State == SteelColumnCheckState.NotRequired)
			{
				continue;
			}
			if (!double.IsNaN(item9.Ratio) && !double.IsInfinity(item9.Ratio))
			{
				if (item9.State == SteelColumnCheckState.Fail || item9.Ratio > 1.0)
				{
					flag = true;
				}
			}
			else
			{
				item9.State = SteelColumnCheckState.Fail;
				item9.StatusText = "KHÔNG ĐẠT (LỖI)";
				item9.RatioPercentText = "N/A";
				flag = true;
			}
			if (!double.IsNaN(item9.Ratio) && !double.IsInfinity(item9.Ratio) && item9.Ratio > num6)
			{
				num6 = item9.Ratio;
				maxRatioCheckName = item9.Name + " (" + item9.RatioPercentText + ")";
			}
		}
		steelColumnCheckResult_0.MaxRatio = num6;
		steelColumnCheckResult_0.MaxRatioCheckName = maxRatioCheckName;
		steelColumnCheckResult_0.IsPass = !flag && num6 <= 1.0;
		steelColumnCheckResult_0.OverallText = (steelColumnCheckResult_0.IsPass ? "ĐẠT" : "KHÔNG ĐẠT");
		if (steelColumnInput_0.ShapeType != SteelColumnShapeType.PipeShape)
		{
			if (steelColumnInput_0.ShapeType != SteelColumnShapeType.BoxShape)
			{
				if (!(steelColumnCheckResult_0.RatioWeb <= 1.0))
				{
					warnings.Add($"Bản bụng có độ mảnh λ\u0304w = {steelColumnCheckResult_0.LambdaBarW:F2} > [λ\u0304uw] = {steelColumnCheckResult_0.LambdaBarUw:F2}. Yêu cầu tăng chiều dày tw hoặc bố trí sườn gia cường ngang/dọc theo Điều 9.4.4.");
				}
				if (!(steelColumnCheckResult_0.RatioFlange <= 1.0))
				{
					warnings.Add($"Bản cánh có độ mảnh λ\u0304f = {steelColumnCheckResult_0.LambdaBarF:F2} > [λ\u0304uf] = {steelColumnCheckResult_0.LambdaBarUf:F2}. Cần tăng chiều dày tf hoặc giảm bề rộng cánh bf.");
				}
			}
			else
			{
				if (steelColumnCheckResult_0.RatioWeb > 1.0)
				{
					warnings.Add($"Bản bụng hộp có độ mảnh λ\u0304w = {steelColumnCheckResult_0.LambdaBarW:F2} > [λ\u0304uw] = {steelColumnCheckResult_0.LambdaBarUw:F2}. Yêu cầu tăng chiều dày tw theo Điều 9.4.2.");
				}
				if (steelColumnCheckResult_0.RatioFlange > 1.0)
				{
					warnings.Add($"Bản cánh hộp có độ mảnh λ\u0304f = {steelColumnCheckResult_0.LambdaBarF:F2} > [λ\u0304uf] = {steelColumnCheckResult_0.LambdaBarUf:F2}. Cần tăng chiều dày tf theo Điều 9.4.7.");
				}
			}
		}
		else if (steelColumnCheckResult_0.RatioWeb > 1.0)
		{
			warnings.Add($"Tỷ số vỏ trụ D/t = {steelColumnCheckResult_0.LambdaBarW:F1} vượt giới hạn cho phép [D/t] = {steelColumnCheckResult_0.LambdaBarUw:F1}. Cần tăng chiều dày thành ống t hoặc giảm đường kính D theo Điều 7.3.11.");
		}
		if (!(steelColumnCheckResult_0.RatioStrengthPlastic <= 1.0))
		{
			warnings.Add($"Tiết diện không đủ độ bền uốn-nén Cấp 2 ({steelColumnCheckResult_0.RatioStrengthPlastic * 100.0:F1}%). Cần tăng tiết diện tại vị trí kiểm toán.");
		}
		if (!(steelColumnCheckResult_0.RatioStabilityOutOfPlane <= 1.0))
		{
			warnings.Add($"Ổn định ngoài mặt phẳng không đạt ({steelColumnCheckResult_0.RatioStabilityOutOfPlane * 100.0:F1}%). Cần bổ sung điểm giằng giảm khoảng cách Ly.");
		}
		if (steelColumnCheckResult_0.RatioSlenderness > 1.0)
		{
			warnings.Add($"Độ mảnh của cột λmax = {steelColumnCheckResult_0.LamMax:F1} vượt quá giới hạn cho phép [λu] = {steelColumnCheckResult_0.LamLimit:F1}. Cần tăng kích thước tiết diện hoặc bổ sung điểm giằng giảm chiều dài tính toán.");
		}
		ExLxj5Qw7wd(steelColumnCheckResult_0, steelColumnInput_0, explanationSteps, double_0);
	}

	private static void ExLxj5Qw7wd(SteelColumnCheckResult steelColumnCheckResult_0, SteelColumnInput steelColumnInput_0, List<SteelColumnCalcStep> list_0, double double_0)
	{
		SteelColumnSectionProperties properties = steelColumnCheckResult_0.Properties;
		double num = steelColumnCheckResult_0.FvdMpa * steelColumnInput_0.GammaC;
		double num2 = Math.Abs(steelColumnInput_0.AxialForceKn) * 1000.0;
		double num3 = Math.Abs(steelColumnInput_0.MajorMomentKnm) * 1000000.0;
		double num4 = Math.Abs(steelColumnInput_0.MinorMomentKnm) * 1000000.0;
		if (steelColumnInput_0.ShapeType != SteelColumnShapeType.PipeShape)
		{
			if (steelColumnInput_0.ShapeType != SteelColumnShapeType.BoxShape)
			{
				list_0.Add(new SteelColumnCalcStep
				{
					Index = 1,
					Title = "Xác định đặc trưng hình học & Cường độ vật liệu",
					Clause = "Mục 4 & Bảng 1 TCVN 5575:2024",
					Formula = "Agross = 2·bf·tf + hw·tw; Ix = [bf·h³ - (bf-tw)·hw³]/12; Wx = Ix/(h/2); [f] = fyd·γc = (fy/γm)·γc; [fv] = fvd·γc",
					Substitution = $"h = {properties.H:F1} mm, bf = {properties.Bf:F1} mm, tw = {properties.Tw:F1} mm, tf = {properties.Tf:F1} mm. Agross = {properties.AgrossMm2 / 100.0:F2} cm², Ix = {properties.IxMm4 / 10000.0:F2} cm⁴, Iy = {properties.IyMm4 / 10000.0:F2} cm⁴, Wx = {properties.WxMm3 / 1000.0:F2} cm³, Wy = {properties.WyMm3 / 1000.0:F2} cm³, Sx = {properties.SxMm3 / 1000.0:F2} cm³, It = {properties.ItMm4 / 10000.0:F2} cm⁴.",
					Evaluation = $"Cường độ tính toán: fyd = fy / γm = {steelColumnInput_0.FyMpa:F1} / {steelColumnInput_0.GammaM:F2} = {steelColumnCheckResult_0.FydMpa:F2} MPa; fvd = 0.58·fyd = {steelColumnCheckResult_0.FvdMpa:F2} MPa; γc = {steelColumnInput_0.GammaC:F2} -> Giới hạn bền: [f] = fyd·γc = {double_0:F2} MPa; Giới hạn cắt: [fv] = fvd·γc = {num:F2} MPa.",
					Note = "Tiết diện cột chữ I/H đối xứng chịu uốn nén kết hợp.",
					State = SteelColumnCheckState.Pass,
					StateBadgeText = "HOÀN TẤT"
				});
			}
			else
			{
				list_0.Add(new SteelColumnCalcStep
				{
					Index = 1,
					Title = "Xác định đặc trưng hình học & Cường độ vật liệu",
					Clause = "Mục 4 & Bảng 1 TCVN 5575:2024",
					Formula = "Agross = 2·(B·tf + (H-2·tf)·tw); Ix = [B·H³ - (B-2·tw)·(H-2·tf)³]/12; Iy = [H·B³ - (H-2·tf)·(B-2·tw)³]/12; Wx = Ix/(H/2); Wy = Iy/(B/2)",
					Substitution = $"H = {properties.H:F1} mm, B = {properties.Bf:F1} mm, tw = {properties.Tw:F1} mm, tf = {properties.Tf:F1} mm. Agross = {properties.AgrossMm2 / 100.0:F2} cm², Ix = {properties.IxMm4 / 10000.0:F2} cm⁴, Iy = {properties.IyMm4 / 10000.0:F2} cm⁴, Wx = {properties.WxMm3 / 1000.0:F2} cm³, Wy = {properties.WyMm3 / 1000.0:F2} cm³, Sx = {properties.SxMm3 / 1000.0:F2} cm³, It = {properties.ItMm4 / 10000.0:F2} cm⁴.",
					Evaluation = $"Cường độ tính toán: fyd = fy / γm = {steelColumnInput_0.FyMpa:F1} / {steelColumnInput_0.GammaM:F2} = {steelColumnCheckResult_0.FydMpa:F2} MPa; fvd = 0.58·fyd = {steelColumnCheckResult_0.FvdMpa:F2} MPa; γc = {steelColumnInput_0.GammaC:F2} -> Giới hạn bền: [f] = fyd·γc = {double_0:F2} MPa; Giới hạn cắt: [fv] = fvd·γc = {num:F2} MPa.",
					Note = "Tiết diện hộp chữ nhật/vuông kín, độ cứng chống xoắn It rất lớn.",
					State = SteelColumnCheckState.Pass,
					StateBadgeText = "HOÀN TẤT"
				});
			}
		}
		else
		{
			list_0.Add(new SteelColumnCalcStep
			{
				Index = 1,
				Title = "Xác định đặc trưng hình học & Cường độ vật liệu",
				Clause = "Mục 4 & Bảng 1 TCVN 5575:2024",
				Formula = "Agross = π·(D² - (D-2·t)²)/4; I = π·(D⁴ - (D-2·t)⁴)/64; W = I/(D/2); i = √(I/A); [f] = fyd·γc; [fv] = fvd·γc",
				Substitution = $"D = {steelColumnInput_0.PipeDiameterMm:F1} mm, t = {steelColumnInput_0.PipeThicknessMm:F1} mm. Agross = {properties.AgrossMm2 / 100.0:F2} cm², Ix = Iy = {properties.IxMm4 / 10000.0:F2} cm⁴, Wx = Wy = {properties.WxMm3 / 1000.0:F2} cm³, ix = iy = {properties.IxMm:F1} mm, It = {properties.ItMm4 / 10000.0:F2} cm⁴.",
				Evaluation = $"Cường độ tính toán: fyd = fy / γm = {steelColumnInput_0.FyMpa:F1} / {steelColumnInput_0.GammaM:F2} = {steelColumnCheckResult_0.FydMpa:F2} MPa; fvd = 0.58·fyd = {steelColumnCheckResult_0.FvdMpa:F2} MPa; γc = {steelColumnInput_0.GammaC:F2} -> Giới hạn bền: [f] = fyd·γc = {double_0:F2} MPa; Giới hạn cắt: [fv] = fvd·γc = {num:F2} MPa.",
				Note = "Tiết diện ống tròn đối xứng trục hoàn hảo, đặc trưng hình học đồng nhất theo mọi phương.",
				State = SteelColumnCheckState.Pass,
				StateBadgeText = "HOÀN TẤT"
			});
		}
		if (steelColumnInput_0.ShapeType != SteelColumnShapeType.PipeShape)
		{
			if (steelColumnInput_0.ShapeType != SteelColumnShapeType.BoxShape)
			{
				list_0.Add(new SteelColumnCalcStep
				{
					Index = 2,
					Title = "Kiểm toán độ bền chịu cắt ULS trục mạnh",
					Clause = "Điều 8.1.2 TCVN 5575:2024",
					Formula = "τ_x = (Vx · Sx) / (Ix · tw) ≤ [fv] = fvd · γc",
					Substitution = $"τ_x = ({Math.Abs(steelColumnInput_0.ShearForceKn):F1}·10³ · {properties.SxMm3:F1}) / ({properties.IxMm4:F1} · {properties.Tw:F1}) = {steelColumnCheckResult_0.RatioShear * num:F2} MPa ≤ [fv] = fvd·γc = {steelColumnCheckResult_0.FvdMpa:F2} · {steelColumnInput_0.GammaC:F2} = {num:F2} MPa",
					Evaluation = $"Tỷ số huy động cắt: τ_x / [fv] = {steelColumnCheckResult_0.RatioShear * num:F2} / {num:F2} = {steelColumnCheckResult_0.RatioShear * 100.0:F1}% -> " + ((steelColumnCheckResult_0.RatioShear > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
					Note = "Lực cắt trục mạnh được gánh chủ yếu bởi bản bụng cột.",
					State = ((steelColumnCheckResult_0.RatioShear > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
					StateBadgeText = ((steelColumnCheckResult_0.RatioShear > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT")
				});
			}
			else
			{
				list_0.Add(new SteelColumnCalcStep
				{
					Index = 2,
					Title = "Kiểm toán độ bền chịu cắt ULS 2 thành bên hộp",
					Clause = "Điều 8.1.2 TCVN 5575:2024",
					Formula = "τ_x = (Vx · Sx) / (2 · Ix · tw) ≤ [fv] = fvd · γc",
					Substitution = $"τ_x = ({Math.Abs(steelColumnInput_0.ShearForceKn):F1}·10³ · {properties.SxMm3:F1}) / (2 · {properties.IxMm4:F1} · {properties.Tw:F1}) = {steelColumnCheckResult_0.RatioShear * num:F2} MPa ≤ [fv] = fvd·γc = {steelColumnCheckResult_0.FvdMpa:F2} · {steelColumnInput_0.GammaC:F2} = {num:F2} MPa",
					Evaluation = $"Tỷ số huy động cắt: τ_x / [fv] = {steelColumnCheckResult_0.RatioShear * num:F2} / {num:F2} = {steelColumnCheckResult_0.RatioShear * 100.0:F1}% -> " + ((steelColumnCheckResult_0.RatioShear > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
					Note = "Lực cắt trục mạnh được gánh đồng thời bởi 2 bản bụng thành hộp (2·tw).",
					State = ((steelColumnCheckResult_0.RatioShear > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
					StateBadgeText = ((steelColumnCheckResult_0.RatioShear > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT")
				});
			}
		}
		else
		{
			list_0.Add(new SteelColumnCalcStep
			{
				Index = 2,
				Title = "Kiểm toán độ bền chịu cắt ULS vỏ ống tròn",
				Clause = "Điều 8.1.2 TCVN 5575:2024",
				Formula = "τ = (2 · V) / Agross ≤ [fv] = fvd · γc",
				Substitution = $"τ = (2 · {Math.Abs(steelColumnInput_0.ShearForceKn):F1}·10³) / {properties.AgrossMm2:F1} = {steelColumnCheckResult_0.RatioShear * num:F2} MPa ≤ [fv] = fvd·γc = {steelColumnCheckResult_0.FvdMpa:F2} · {steelColumnInput_0.GammaC:F2} = {num:F2} MPa",
				Evaluation = $"Tỷ số huy động cắt: τ / [fv] = {steelColumnCheckResult_0.RatioShear * num:F2} / {num:F2} = {steelColumnCheckResult_0.RatioShear * 100.0:F1}% -> " + ((steelColumnCheckResult_0.RatioShear > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
				Note = "Lực cắt phân bố trên toàn tiết diện vỏ mỏng hình tròn đối xứng (hệ số 2.0).",
				State = ((steelColumnCheckResult_0.RatioShear > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
				StateBadgeText = ((steelColumnCheckResult_0.RatioShear > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT")
			});
		}
		double value = Math.Pow(num2 / (properties.AgrossMm2 * double_0), 1.5);
		double value2 = num3 / (steelColumnCheckResult_0.Cx * properties.WxMm3 * double_0);
		double value3 = num4 / (steelColumnCheckResult_0.Cy * properties.WyMm3 * double_0);
		if (steelColumnInput_0.ShapeType != SteelColumnShapeType.PipeShape)
		{
			if (steelColumnInput_0.ShapeType != SteelColumnShapeType.BoxShape)
			{
				list_0.Add(new SteelColumnCalcStep
				{
					Index = 3,
					Title = "Kiểm toán độ bền uốn-nén Cấp 2 (Giai đoạn đàn dẻo)",
					Clause = "Điều 9.1.1 & Bảng E.1 Loại 1/2 TCVN 5575:2024",
					Formula = "(N / (Agross·[f]))^1.5 + Mx / (cx·Wx·[f]) + My / (cy·Wy·[f]) ≤ 1.00",
					Substitution = $"αf = Af/Aw = {steelColumnCheckResult_0.AlphaF:F4} -> cx = {steelColumnCheckResult_0.Cx:F3}, cy = {steelColumnCheckResult_0.Cy:F3}. Thành phần nén = ({num2:F1}/({properties.AgrossMm2:F1}·{double_0:F2}))^1.5 = {value:F3}, uốn Mx = {value2:F3}, uốn My = {value3:F3} -> Tổng tỷ số = {steelColumnCheckResult_0.RatioStrengthPlastic:F3} ≤ 1.00",
					Evaluation = $"Tỷ số huy động bền Cấp 2: {steelColumnCheckResult_0.RatioStrengthPlastic * 100.0:F1}% -> " + ((steelColumnCheckResult_0.RatioStrengthPlastic > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
					Note = ((steelColumnCheckResult_0.RatioStrengthPlastic > 1.0) ? "Quá tải bền tiết diện. Cần tăng chiều rộng hoặc chiều dày bản cánh cột." : "Tiết diện đủ khả năng chịu lực uốn nén dẻo."),
					State = ((steelColumnCheckResult_0.RatioStrengthPlastic > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
					StateBadgeText = ((steelColumnCheckResult_0.RatioStrengthPlastic > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT")
				});
			}
			else
			{
				list_0.Add(new SteelColumnCalcStep
				{
					Index = 3,
					Title = "Kiểm toán độ bền uốn-nén Cấp 2 (Giai đoạn đàn dẻo)",
					Clause = "Điều 9.1.1 & Bảng E.1 Loại 3 TCVN 5575:2024",
					Formula = "(N / (Agross·[f]))^1.5 + Mx / (cx·Wx·[f]) + My / (cy·Wy·[f]) ≤ 1.00 (với cx = cy = 1.15)",
					Substitution = $"cx = {steelColumnCheckResult_0.Cx:F3}, cy = {steelColumnCheckResult_0.Cy:F3}. Thành phần nén = ({num2:F1}/({properties.AgrossMm2:F1}·{double_0:F2}))^1.5 = {value:F3}, uốn Mx = {value2:F3}, uốn My = {value3:F3} -> Tổng tỷ số = {steelColumnCheckResult_0.RatioStrengthPlastic:F3} ≤ 1.00",
					Evaluation = $"Tỷ số huy động bền Cấp 2: {steelColumnCheckResult_0.RatioStrengthPlastic * 100.0:F1}% -> " + ((steelColumnCheckResult_0.RatioStrengthPlastic > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
					Note = ((steelColumnCheckResult_0.RatioStrengthPlastic > 1.0) ? "Quá tải bền tiết diện. Cần tăng kích thước hoặc chiều dày thành hộp." : "Tiết diện hộp đủ khả năng chịu lực uốn nén dẻo."),
					State = ((steelColumnCheckResult_0.RatioStrengthPlastic > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
					StateBadgeText = ((steelColumnCheckResult_0.RatioStrengthPlastic > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT")
				});
			}
		}
		else
		{
			double num5 = Math.Sqrt(steelColumnInput_0.MajorMomentKnm * steelColumnInput_0.MajorMomentKnm + steelColumnInput_0.MinorMomentKnm * steelColumnInput_0.MinorMomentKnm);
			double num6 = num5 * 1000000.0;
			double value4 = num6 / (steelColumnCheckResult_0.Cx * properties.WxMm3 * double_0);
			list_0.Add(new SteelColumnCalcStep
			{
				Index = 3,
				Title = "Kiểm toán độ bền uốn-nén Cấp 2 (Giai đoạn đàn dẻo)",
				Clause = "Điều 9.1.1 & Bảng E.1 Loại 4 TCVN 5575:2024",
				Formula = "(N / (Agross·[f]))^1.5 + M_res / (c·W·[f]) ≤ 1.00 (với c = 1.26 theo Bảng E.1 Loại 4)",
				Substitution = $"c = {steelColumnCheckResult_0.Cx:F3}, M_res = √(Mx² + My²) = {num5:F1} kNm. Thành phần nén = ({num2:F1}/({properties.AgrossMm2:F1}·{double_0:F2}))^1.5 = {value:F3}, uốn M_res = {num6:F0}/({steelColumnCheckResult_0.Cx:F3}·{properties.WxMm3:F1}·{double_0:F2}) = {value4:F3} -> Tổng tỷ số = {steelColumnCheckResult_0.RatioStrengthPlastic:F3} ≤ 1.00",
				Evaluation = $"Tỷ số huy động bền Cấp 2: {steelColumnCheckResult_0.RatioStrengthPlastic * 100.0:F1}% -> " + ((steelColumnCheckResult_0.RatioStrengthPlastic > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
				Note = ((steelColumnCheckResult_0.RatioStrengthPlastic > 1.0) ? "Quá tải bền tiết diện. Cần tăng đường kính hoặc chiều dày ống." : "Tiết diện ống tròn đủ khả năng chịu lực uốn nén dẻo."),
				State = ((steelColumnCheckResult_0.RatioStrengthPlastic > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
				StateBadgeText = ((steelColumnCheckResult_0.RatioStrengthPlastic > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT")
			});
		}
		if (steelColumnInput_0.ShapeType != SteelColumnShapeType.PipeShape)
		{
			if (steelColumnInput_0.ShapeType != SteelColumnShapeType.BoxShape)
			{
				list_0.Add(new SteelColumnCalcStep
				{
					Index = 4,
					Title = "Xác định độ mảnh và độ lệch tâm tương đối quy đổi mef",
					Clause = "Điều 9.2.2 & Bảng D.2 Loại 1/2 TCVN 5575:2024",
					Formula = "λ\u0304x = (Lx/ix)·√(fyd/E); mx = (Mx/N)·(A/Wx); mef = η·mx",
					Substitution = $"Lx = {steelColumnInput_0.EffectiveLengthInPlaneM:F2} m, Ly = {steelColumnInput_0.EffectiveLengthOutOfPlaneM:F2} m -> λ\u0304x = {steelColumnCheckResult_0.LamBarX:F2}, λ\u0304y = {steelColumnCheckResult_0.LamBarY:F2}. mx = {steelColumnCheckResult_0.MxRelative:F2}, η = {steelColumnCheckResult_0.Eta:F3} -> mef = {steelColumnCheckResult_0.Mef:F2}.",
					Evaluation = ((!steelColumnCheckResult_0.IsBeamCheck) ? $"mef = {steelColumnCheckResult_0.Mef:F2} ≤ 20.0 -> Tính toán ổn định cột nén uốn thông thường theo Mục 9.2." : $"Vì mef = {steelColumnCheckResult_0.Mef:F2} > 20.0 -> Theo quy định Điều 9.2.2, không được áp dụng công thức nén uốn cột thông thường, cấu kiện chuyển sang kiểm toán ổn định uốn lật ngoài mặt phẳng (LTB dầm uốn theo Điều 8)."),
					Note = "Khắc phục triệt để lỗi sai phương pháp luận của file Excel cũ khi gượng ép tra bảng D.3 với mef > 20.",
					State = SteelColumnCheckState.Pass,
					StateBadgeText = ((!steelColumnCheckResult_0.IsBeamCheck) ? "CHUẨN HÓA" : "RẼ NHÁNH LTB")
				});
			}
			else
			{
				list_0.Add(new SteelColumnCalcStep
				{
					Index = 4,
					Title = "Xác định độ mảnh và độ lệch tâm tương đối quy đổi mef",
					Clause = "Điều 9.2.2, 9.2.10 & Bảng D.2 Loại 4 TCVN 5575:2024",
					Formula = "λ\u0304x = (Lx/ix)·√(fyd/E); mx = (Mx/N)·(A/Wx); mef = η·mx (với η tra theo Bảng D.2 Loại 4)",
					Substitution = $"Lx = {steelColumnInput_0.EffectiveLengthInPlaneM:F2} m, Ly = {steelColumnInput_0.EffectiveLengthOutOfPlaneM:F2} m -> λ\u0304x = {steelColumnCheckResult_0.LamBarX:F2}, λ\u0304y = {steelColumnCheckResult_0.LamBarY:F2}. mx = {steelColumnCheckResult_0.MxRelative:F2}, η = {steelColumnCheckResult_0.Eta:F3} -> mef = {steelColumnCheckResult_0.Mef:F2}.",
					Evaluation = ((!steelColumnCheckResult_0.IsBeamCheck) ? $"mef = {steelColumnCheckResult_0.Mef:F2} ≤ 20.0 -> Tính toán ổn định cột hộp nén uốn thông thường theo Mục 9.2 & Điều 9.2.10." : $"Vì mef = {steelColumnCheckResult_0.Mef:F2} > 20.0 -> Theo quy định Điều 9.2.2, không được áp dụng công thức nén uốn cột thông thường, cấu kiện chuyển sang kiểm toán uốn thuần túy."),
					Note = "Tra hệ số ảnh hưởng hình dạng η theo Bảng D.2 Loại 4 dành cho tiết diện hộp kín.",
					State = SteelColumnCheckState.Pass,
					StateBadgeText = ((!steelColumnCheckResult_0.IsBeamCheck) ? "CHUẨN HÓA" : "RẼ NHÁNH UỐN")
				});
			}
		}
		else
		{
			list_0.Add(new SteelColumnCalcStep
			{
				Index = 4,
				Title = "Xác định độ mảnh và độ lệch tâm tương đối quy đổi mef",
				Clause = "Điều 9.2.2 & Bảng D.2 Loại 3 TCVN 5575:2024",
				Formula = "λ\u0304 = (L/i)·√(fyd/E); m = (M/N)·(A/W); mef = η·m (với η tra theo Bảng D.2 Loại 3)",
				Substitution = $"L0x = {steelColumnInput_0.EffectiveLengthInPlaneM:F2} m, L0y = {steelColumnInput_0.EffectiveLengthOutOfPlaneM:F2} m -> λ\u0304x = {steelColumnCheckResult_0.LamBarX:F2}, λ\u0304y = {steelColumnCheckResult_0.LamBarY:F2}. m = {steelColumnCheckResult_0.MxRelative:F2}, η = {steelColumnCheckResult_0.Eta:F3} -> mef = {steelColumnCheckResult_0.Mef:F2}.",
				Evaluation = ((!steelColumnCheckResult_0.IsBeamCheck) ? $"mef = {steelColumnCheckResult_0.Mef:F2} ≤ 20.0 -> Tính toán ổn định cột nén uốn thông thường theo Mục 9.2." : $"Vì mef = {steelColumnCheckResult_0.Mef:F2} > 20.0 -> Theo quy định Điều 9.2.2, không được áp dụng công thức nén uốn cột thông thường, cấu kiện chuyển sang kiểm toán uốn thuần túy."),
				Note = "Tra hệ số ảnh hưởng hình dạng η theo Bảng D.2 Loại 3 dành cho tiết diện ống tròn.",
				State = SteelColumnCheckState.Pass,
				StateBadgeText = ((!steelColumnCheckResult_0.IsBeamCheck) ? "CHUẨN HÓA" : "RẼ NHÁNH UỐN")
			});
		}
		if (steelColumnInput_0.ShapeType != SteelColumnShapeType.PipeShape)
		{
			if (steelColumnInput_0.ShapeType != SteelColumnShapeType.BoxShape)
			{
				list_0.Add(new SteelColumnCalcStep
				{
					Index = 5,
					Title = ((!steelColumnCheckResult_0.IsBeamCheck) ? "Kiểm toán ổn định trong mặt phẳng uốn (x-x)" : "Ổn định trong MP uốn (Miễn kiểm tra do mef > 20)"),
					Clause = ((!steelColumnCheckResult_0.IsBeamCheck) ? "Điều 9.2.2 - Công thức 108" : "Điều 9.2.2 TCVN 5575:2024"),
					Formula = ((!steelColumnCheckResult_0.IsBeamCheck) ? "N / (φe · Agross) ≤ [f] = fyd · γc" : "Mô-men uốn quá lớn lấn át lực dọc -> Miễn CT 108"),
					Substitution = ((!steelColumnCheckResult_0.IsBeamCheck) ? $"φe (Bảng D.3 tra theo λ\u0304x={steelColumnCheckResult_0.LamBarX:F2}, mef={steelColumnCheckResult_0.Mef:F2}) = {steelColumnCheckResult_0.PhiE:F4}. Ứng suất = {Math.Abs(steelColumnInput_0.AxialForceKn):F1}·10³ / ({steelColumnCheckResult_0.PhiE:F4} · {properties.AgrossMm2:F1}) = {steelColumnCheckResult_0.RatioStabilityInPlane * double_0:F2} MPa ≤ [f] = fyd·γc = {steelColumnCheckResult_0.FydMpa:F2} · {steelColumnInput_0.GammaC:F2} = {double_0:F2} MPa" : "Cấu kiện làm việc như dầm uốn thuần túy. Ổn định ngoài mặt phẳng (LTB) tại Bước 6 sẽ đóng vai trò quyết định."),
					Evaluation = ((!steelColumnCheckResult_0.IsBeamCheck) ? ($"Tỷ số ổn định trong MP: σ / [f] = {steelColumnCheckResult_0.RatioStabilityInPlane * double_0:F2} / {double_0:F2} = {steelColumnCheckResult_0.RatioStabilityInPlane * 100.0:F1}% -> " + ((steelColumnCheckResult_0.RatioStabilityInPlane > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT")) : "MIỄN KIỂM TRA (LTB ĐIỀU 8 GÁNH CHÍNH)"),
					Note = "Ổn định uốn trong mặt phẳng bản bụng x-x.",
					State = (steelColumnCheckResult_0.IsBeamCheck ? SteelColumnCheckState.NotRequired : ((steelColumnCheckResult_0.RatioStabilityInPlane > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass)),
					StateBadgeText = (steelColumnCheckResult_0.IsBeamCheck ? "MIỄN" : ((steelColumnCheckResult_0.RatioStabilityInPlane > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"))
				});
			}
			else
			{
				list_0.Add(new SteelColumnCalcStep
				{
					Index = 5,
					Title = "Kiểm toán ổn định trong mặt phẳng uốn (x-x) theo Điều 9.2.10 (CT 120)",
					Clause = "Điều 9.2.10 - Công thức 120 TCVN 5575:2024",
					Formula = "N / (φex · Agross · [f]) + Mx / (cx · δx · Wx · [f]) + My / (cy · δy · Wy · [f]) ≤ 1.00",
					Substitution = $"N/(φex·A·[f]) + Mx/(cx·δx·Wx·[f]) + My/(cy·δy·Wy·[f]) = {steelColumnCheckResult_0.RatioStabilityInPlane:F3} ≤ 1.00 (φex = {steelColumnCheckResult_0.PhiE:F3}, cx = {steelColumnCheckResult_0.Cx:F2}, δx = {steelColumnCheckResult_0.DeltaX:F3}, δy = {steelColumnCheckResult_0.DeltaY:F3})",
					Evaluation = $"Tỷ số ổn định trong MP: {steelColumnCheckResult_0.RatioStabilityInPlane * 100.0:F1}% -> " + ((steelColumnCheckResult_0.RatioStabilityInPlane > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
					Note = "Tiết diện hộp kín chịu nén uốn hai phương theo Công thức 120 Điều 9.2.10.",
					State = ((steelColumnCheckResult_0.RatioStabilityInPlane > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
					StateBadgeText = ((steelColumnCheckResult_0.RatioStabilityInPlane > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT")
				});
			}
		}
		else if (!(Math.Abs(steelColumnInput_0.EffectiveLengthInPlaneM - steelColumnInput_0.EffectiveLengthOutOfPlaneM) < 0.01))
		{
			list_0.Add(new SteelColumnCalcStep
			{
				Index = 5,
				Title = "Kiểm toán ổn định trong mặt phẳng uốn chính (x-x) theo Điều 9.2.10",
				Clause = "Điều 9.2.10 - Công thức 119 TCVN 5575:2024",
				Formula = "N / (φx · Agross) + [Mx / (Wx · [f])] · δx ≤ 1.00 (với δx = 1 / [1 - N / (φx·Ne)])",
				Substitution = $"φx (Bảng D.1 đường b) = {steelColumnCheckResult_0.PhiE:F4}, δx = {steelColumnCheckResult_0.PhiB:F3}. Tỷ số ổn định = {steelColumnCheckResult_0.RatioStabilityInPlane * 100.0:F1}% ≤ 100%",
				Evaluation = $"Tỷ số ổn định trong MP: {steelColumnCheckResult_0.RatioStabilityInPlane * 100.0:F1}% -> " + ((steelColumnCheckResult_0.RatioStabilityInPlane > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
				Note = "Chiều dài tính toán 2 phương khác nhau (Lx ≠ Ly), áp dụng công thức tương tác Điều 9.2.10.",
				State = ((steelColumnCheckResult_0.RatioStabilityInPlane > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
				StateBadgeText = ((steelColumnCheckResult_0.RatioStabilityInPlane > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT")
			});
		}
		else
		{
			list_0.Add(new SteelColumnCalcStep
			{
				Index = 5,
				Title = "Kiểm toán ổn định uốn tổng thể cột ống tròn (Mặt phẳng uốn tổng hợp)",
				Clause = "Điều 9.2.2 - Công thức 108 TCVN 5575:2024",
				Formula = "N / (φe · Agross) ≤ [f] = fyd · γc (với φe tra Bảng D.3 theo λ\u0304max và mef)",
				Substitution = $"φe (Bảng D.3 tra theo λ\u0304={steelColumnCheckResult_0.LamBarX:F2}, mef={steelColumnCheckResult_0.Mef:F2}) = {steelColumnCheckResult_0.PhiE:F4}. Ứng suất = {Math.Abs(steelColumnInput_0.AxialForceKn):F1}·10³ / ({steelColumnCheckResult_0.PhiE:F4} · {properties.AgrossMm2:F1}) = {steelColumnCheckResult_0.RatioStabilityInPlane * double_0:F2} MPa ≤ [f] = {double_0:F2} MPa",
				Evaluation = $"Tỷ số ổn định: σ / [f] = {steelColumnCheckResult_0.RatioStabilityInPlane * double_0:F2} / {double_0:F2} = {steelColumnCheckResult_0.RatioStabilityInPlane * 100.0:F1}% -> " + ((steelColumnCheckResult_0.RatioStabilityInPlane > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
				Note = "Cột ống tròn đẳng hướng, kiểm toán trong mặt phẳng tác dụng của mô-men tổng hợp M = √(Mx² + My²).",
				State = ((steelColumnCheckResult_0.RatioStabilityInPlane > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
				StateBadgeText = ((steelColumnCheckResult_0.RatioStabilityInPlane > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT")
			});
		}
		if (steelColumnInput_0.ShapeType != SteelColumnShapeType.PipeShape)
		{
			if (steelColumnInput_0.ShapeType != SteelColumnShapeType.BoxShape)
			{
				list_0.Add(new SteelColumnCalcStep
				{
					Index = 6,
					Title = ((!steelColumnCheckResult_0.IsBeamCheck) ? "Kiểm toán ổn định ngoài mặt phẳng uốn (y-y)" : "Kiểm toán ổn định uốn lật ngoài mặt phẳng (LTB dầm uốn dẻo)"),
					Clause = ((!steelColumnCheckResult_0.IsBeamCheck) ? "Điều 9.2.4 - Công thức 110" : "Điều 8.2 & Phụ lục F TCVN 5575:2024"),
					Formula = ((!steelColumnCheckResult_0.IsBeamCheck) ? "N / (c · φy · Agross) ≤ [f] = fyd · γc" : "Mx / (φb,plastic · Wx) ≤ [f] = fyd · γc"),
					Substitution = ((!steelColumnCheckResult_0.IsBeamCheck) ? $"φy (Bảng D.1 đường c) = {steelColumnCheckResult_0.PhiY:F4}, hệ số c = {steelColumnCheckResult_0.CCoef:F4} {((!steelColumnCheckResult_0.IsCClipped) ? "" : "(chặn dưới 0.30)")}. Ứng suất = {Math.Abs(steelColumnInput_0.AxialForceKn):F1}·10³ / ({steelColumnCheckResult_0.CCoef:F4} · {steelColumnCheckResult_0.PhiY:F4} · {properties.AgrossMm2:F1}) = {steelColumnCheckResult_0.RatioStabilityOutOfPlane * double_0:F2} MPa ≤ [f] = fyd · γc = {steelColumnCheckResult_0.FydMpa:F2} · {steelColumnInput_0.GammaC:F2} = {double_0:F2} MPa" : $"Nhịp giằng Ly = {steelColumnInput_0.EffectiveLengthOutOfPlaneM:F2} m -> φb = {steelColumnCheckResult_0.PhiB:F3}, φb,plastic = min(cx·φb, 1.0) = {steelColumnCheckResult_0.PhiBPlastic:F3}. Ứng suất = {Math.Abs(steelColumnInput_0.MajorMomentKnm):F1}·10⁶ / ({steelColumnCheckResult_0.PhiBPlastic:F3} · {properties.WxMm3:F1}) = {steelColumnCheckResult_0.RatioStabilityOutOfPlane * double_0:F2} MPa ≤ [f] = fyd · γc = {steelColumnCheckResult_0.FydMpa:F2} · {steelColumnInput_0.GammaC:F2} = {double_0:F2} MPa"),
					Evaluation = $"Tỷ số ổn định ngoài MP: σ / [f] = {steelColumnCheckResult_0.RatioStabilityOutOfPlane * double_0:F2} / {double_0:F2} = {steelColumnCheckResult_0.RatioStabilityOutOfPlane * 100.0:F1}% -> " + ((steelColumnCheckResult_0.RatioStabilityOutOfPlane > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
					Note = ((steelColumnCheckResult_0.RatioStabilityOutOfPlane > 1.0) ? "Cột bị mất ổn định uốn lật ngoài mặt phẳng do khoảng cách điểm giằng Ly quá lớn hoặc Mx quá lớn." : "Ổn định ngoài mặt phẳng đảm bảo an toàn."),
					State = ((steelColumnCheckResult_0.RatioStabilityOutOfPlane > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
					StateBadgeText = ((steelColumnCheckResult_0.RatioStabilityOutOfPlane > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT")
				});
			}
			else
			{
				list_0.Add(new SteelColumnCalcStep
				{
					Index = 6,
					Title = "Kiểm toán ổn định ngoài mặt phẳng (y-y) theo Điều 9.2.10 (CT 119)",
					Clause = "Điều 9.2.10 - Công thức 119 TCVN 5575:2024",
					Formula = "N / (φey · Agross · [f]) + Mx / (cx · δx · Wx · [f]) + My / (cy · δy · Wy · [f]) ≤ 1.00",
					Substitution = $"N/(φey·A·[f]) + Mx/(cx·δx·Wx·[f]) + My/(cy·δy·Wy·[f]) = {steelColumnCheckResult_0.RatioStabilityOutOfPlane:F3} ≤ 1.00 (φey = {steelColumnCheckResult_0.PhiY:F3}, cy = {steelColumnCheckResult_0.Cy:F2}, δx = {steelColumnCheckResult_0.DeltaX:F3}, δy = {steelColumnCheckResult_0.DeltaY:F3})",
					Evaluation = $"Tỷ số ổn định ngoài MP: {steelColumnCheckResult_0.RatioStabilityOutOfPlane * 100.0:F1}% -> " + ((steelColumnCheckResult_0.RatioStabilityOutOfPlane > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
					Note = "Tiết diện hộp kín chịu nén uốn hai phương theo Công thức 119 Điều 9.2.10.",
					State = ((steelColumnCheckResult_0.RatioStabilityOutOfPlane > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
					StateBadgeText = ((steelColumnCheckResult_0.RatioStabilityOutOfPlane > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT")
				});
			}
		}
		else if (!(Math.Abs(steelColumnInput_0.EffectiveLengthInPlaneM - steelColumnInput_0.EffectiveLengthOutOfPlaneM) < 0.01))
		{
			list_0.Add(new SteelColumnCalcStep
			{
				Index = 6,
				Title = "Kiểm toán ổn định ngoài mặt phẳng (y-y) do Lx ≠ Ly",
				Clause = "Điều 9.2.10 - Công thức 120 TCVN 5575:2024",
				Formula = "N / (φey · Agross) ≤ [f] = fyd · γc",
				Substitution = $"φey = min(φy, φe) = {steelColumnCheckResult_0.PhiY:F4}. Ứng suất = {Math.Abs(steelColumnInput_0.AxialForceKn):F1}·10³ / ({steelColumnCheckResult_0.PhiY:F4} · {properties.AgrossMm2:F1}) = {steelColumnCheckResult_0.RatioStabilityOutOfPlane * double_0:F2} MPa ≤ [f] = {double_0:F2} MPa",
				Evaluation = $"Tỷ số ổn định ngoài MP: σ / [f] = {steelColumnCheckResult_0.RatioStabilityOutOfPlane * double_0:F2} / {double_0:F2} = {steelColumnCheckResult_0.RatioStabilityOutOfPlane * 100.0:F1}% -> " + ((steelColumnCheckResult_0.RatioStabilityOutOfPlane > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
				Note = "Ổn định nén uốn theo phương trục yếu khi chiều dài giằng 2 phương khác nhau.",
				State = ((steelColumnCheckResult_0.RatioStabilityOutOfPlane > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
				StateBadgeText = ((steelColumnCheckResult_0.RatioStabilityOutOfPlane > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT")
			});
		}
		else
		{
			list_0.Add(new SteelColumnCalcStep
			{
				Index = 6,
				Title = "Ổn định ngoài mặt phẳng (Miễn kiểm tra do tiết diện ống tròn đẳng hướng)",
				Clause = "Điều 9.2.2 & 9.2.10 TCVN 5575:2024",
				Formula = "Tiết diện tròn đẳng hướng (ix = iy, Lx = Ly), đã kiểm toán ổn định uốn tổng hợp tại Bước 5",
				Substitution = $"Lx = Ly = {steelColumnInput_0.EffectiveLengthInPlaneM:F2} m. Ống tròn không bị mất ổn định uốn xoắn lật ngoài mặt phẳng.",
				Evaluation = "MIỄN KIỂM TRA (ĐÃ KIỂM TOÁN TẠI BƯỚC 5)",
				Note = "Tiết diện ống tròn không có khái niệm trục yếu và miễn uốn xoắn lật khi chiều dài 2 phương bằng nhau.",
				State = SteelColumnCheckState.NotRequired,
				StateBadgeText = "MIỄN"
			});
		}
		if (steelColumnInput_0.ShapeType != SteelColumnShapeType.PipeShape)
		{
			if (steelColumnInput_0.ShapeType != SteelColumnShapeType.BoxShape)
			{
				list_0.Add(new SteelColumnCalcStep
				{
					Index = 7,
					Title = "Kiểm toán ổn định cục bộ bản bụng cột chữ I",
					Clause = "Điều 9.4.2 & Bảng 23 TCVN 5575:2024",
					Formula = "λ\u0304w = (hef / tw) · √(fyd / E) ≤ [λ\u0304uw] (Bảng 23 TCVN 5575:2024)",
					Substitution = $"λ\u0304w = ({properties.Hef:F1} / {steelColumnInput_0.WebThicknessMm:F1}) · √({steelColumnCheckResult_0.FydMpa:F2} / {steelColumnInput_0.ElasticModulusMpa:F0}) = {steelColumnCheckResult_0.LambdaBarW:F2} so với giới hạn [λ\u0304uw] = {steelColumnCheckResult_0.LambdaBarUw:F2} (tra theo Bảng 23)",
					Evaluation = $"Tỷ số huy động ổn định bụng: λ\u0304w / [λ\u0304uw] = {steelColumnCheckResult_0.LambdaBarW:F2} / {steelColumnCheckResult_0.LambdaBarUw:F2} = {steelColumnCheckResult_0.RatioWeb * 100.0:F1}% -> " + ((steelColumnCheckResult_0.RatioWeb > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
					Note = ((steelColumnCheckResult_0.RatioWeb > 1.0) ? "Bản bụng quá mảnh. Yêu cầu tăng chiều dày tw hoặc bố trí sườn gia cường dọc và sườn ngang theo Điều 9.4.4." : "Bản bụng đủ điều kiện ổn định không bị oằn."),
					State = ((steelColumnCheckResult_0.RatioWeb > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
					StateBadgeText = ((steelColumnCheckResult_0.RatioWeb > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT")
				});
			}
			else
			{
				list_0.Add(new SteelColumnCalcStep
				{
					Index = 7,
					Title = "Kiểm toán ổn định cục bộ thành bên (bản bụng) hộp",
					Clause = "Điều 9.4.2 & Bảng 23 Loại 2 TCVN 5575:2024",
					Formula = "λ\u0304w = (hef / tw) · √(fyd / E) ≤ [λ\u0304uw] (Bảng 23 Loại 2)",
					Substitution = $"hef = {properties.Hef:F1} mm, tw = {steelColumnInput_0.WebThicknessMm:F1} mm -> λ\u0304w = {steelColumnCheckResult_0.LambdaBarW:F2} so với giới hạn [λ\u0304uw] = {steelColumnCheckResult_0.LambdaBarUw:F2}",
					Evaluation = $"Tỷ số huy động ổn định thành bên: λ\u0304w / [λ\u0304uw] = {steelColumnCheckResult_0.LambdaBarW:F2} / {steelColumnCheckResult_0.LambdaBarUw:F2} = {steelColumnCheckResult_0.RatioWeb * 100.0:F1}% -> " + ((steelColumnCheckResult_0.RatioWeb > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
					Note = ((steelColumnCheckResult_0.RatioWeb > 1.0) ? "Thành bên hộp quá mỏng, cần tăng chiều dày tw theo Điều 9.4.2." : "Thành bên hộp đảm bảo ổn định không bị phồng."),
					State = ((steelColumnCheckResult_0.RatioWeb > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
					StateBadgeText = ((steelColumnCheckResult_0.RatioWeb > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT")
				});
			}
		}
		else
		{
			list_0.Add(new SteelColumnCalcStep
			{
				Index = 7,
				Title = "Kiểm toán ổn định cục bộ vỏ mỏng thép ống tròn (D/t)",
				Clause = "Điều 7.3.11 (Công thức 39) & Điều 9.4.8 TCVN 5575:2024",
				Formula = "D / t ≤ [D / t] = min(90, 1.80 · √(E / fyd))",
				Substitution = $"D = {steelColumnInput_0.PipeDiameterMm:F1} mm, t = {steelColumnInput_0.PipeThicknessMm:F1} mm -> D/t = {steelColumnCheckResult_0.LambdaBarW:F2} so với giới hạn [D/t] = {steelColumnCheckResult_0.LambdaBarUw:F2}",
				Evaluation = $"Tỷ số huy động ổn định vỏ ống: (D/t) / [D/t] = {steelColumnCheckResult_0.LambdaBarW:F2} / {steelColumnCheckResult_0.LambdaBarUw:F2} = {steelColumnCheckResult_0.RatioWeb * 100.0:F1}% -> " + ((steelColumnCheckResult_0.RatioWeb > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
				Note = ((steelColumnCheckResult_0.RatioWeb > 1.0) ? "Thành ống quá mỏng so với đường kính, nguy cơ bị móp vách nén. Cần tăng chiều dày t." : "Thành vỏ ống tròn đủ dày, đảm bảo không bị móp oằn cục bộ."),
				State = ((steelColumnCheckResult_0.RatioWeb > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
				StateBadgeText = ((steelColumnCheckResult_0.RatioWeb > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT")
			});
		}
		if (steelColumnInput_0.ShapeType != SteelColumnShapeType.PipeShape)
		{
			if (steelColumnInput_0.ShapeType != SteelColumnShapeType.BoxShape)
			{
				list_0.Add(new SteelColumnCalcStep
				{
					Index = 8,
					Title = "Kiểm toán ổn định cục bộ bản cánh chịu nén",
					Clause = "Mục 9.4.7 & Bảng 24 TCVN 5575:2024",
					Formula = "λ\u0304f = [(bf - tw) / (2·tf)] · √(fyd / E) ≤ [λ\u0304uf] (Bảng 24 TCVN 5575:2024)",
					Substitution = $"λ\u0304f = [({steelColumnInput_0.FlangeWidthMm:F1} - {steelColumnInput_0.WebThicknessMm:F1}) / (2·{steelColumnInput_0.FlangeThicknessMm:F1})] · √({steelColumnCheckResult_0.FydMpa:F2} / {steelColumnInput_0.ElasticModulusMpa:F0}) = {steelColumnCheckResult_0.LambdaBarF:F2} so với giới hạn [λ\u0304uf] = {steelColumnCheckResult_0.LambdaBarUf:F2} (Bảng 24)",
					Evaluation = $"Tỷ số huy động ổn định cánh: λ\u0304f / [λ\u0304uf] = {steelColumnCheckResult_0.LambdaBarF:F2} / {steelColumnCheckResult_0.LambdaBarUf:F2} = {steelColumnCheckResult_0.RatioFlange * 100.0:F1}% -> " + ((steelColumnCheckResult_0.RatioFlange > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
					Note = ((steelColumnCheckResult_0.RatioFlange > 1.0) ? "Bản cánh quá mảnh. Cần tăng chiều dày tf." : "Bản cánh đủ điều kiện ổn định không bị oằn mép."),
					State = ((steelColumnCheckResult_0.RatioFlange > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
					StateBadgeText = ((steelColumnCheckResult_0.RatioFlange > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT")
				});
			}
			else
			{
				list_0.Add(new SteelColumnCalcStep
				{
					Index = 8,
					Title = "Kiểm toán ổn định cục bộ bản cánh hộp",
					Clause = "Điều 9.4.7 (Công thức 132) & Bảng 24 Loại 2 TCVN 5575:2024",
					Formula = "λ\u0304f = (bef / tf) · √(fyd / E) ≤ [λ\u0304uf] = λ\u0304ufc - 0.01·(5.3 + 1.3·λ\u0304y)·my",
					Substitution = $"bef = {steelColumnInput_0.FlangeWidthMm - 2.0 * steelColumnInput_0.WebThicknessMm:F1} mm, tf = {steelColumnInput_0.FlangeThicknessMm:F1} mm -> λ\u0304f = {steelColumnCheckResult_0.LambdaBarF:F2} so với giới hạn [λ\u0304uf] = {steelColumnCheckResult_0.LambdaBarUf:F2} (CT 132)",
					Evaluation = $"Tỷ số huy động ổn định cánh hộp: λ\u0304f / [λ\u0304uf] = {steelColumnCheckResult_0.LambdaBarF:F2} / {steelColumnCheckResult_0.LambdaBarUf:F2} = {steelColumnCheckResult_0.RatioFlange * 100.0:F1}% -> " + ((steelColumnCheckResult_0.RatioFlange > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
					Note = ((steelColumnCheckResult_0.RatioFlange > 1.0) ? "Bản cánh hộp quá mỏng, cần tăng tf theo Công thức 132." : "Bản cánh hộp đảm bảo ổn định phẳng."),
					State = ((steelColumnCheckResult_0.RatioFlange > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
					StateBadgeText = ((steelColumnCheckResult_0.RatioFlange > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT")
				});
			}
		}
		else
		{
			list_0.Add(new SteelColumnCalcStep
			{
				Index = 8,
				Title = "Kiểm toán ổn định cục bộ bản cánh (Miễn đối với ống tròn)",
				Clause = "TCVN 5575:2024",
				Formula = "Tiết diện vỏ tròn đồng nhất liên tục, không có bản cánh rời",
				Substitution = "Đã kiểm toán thành vỏ ống qua tỷ số D/t tại Bước 7.",
				Evaluation = "MIỄN KIỂM TRA (TIẾT DIỆN ĐỒNG NHẤT KHÔNG CÁNH)",
				Note = "Ống tròn là tiết diện vỏ mỏng liên tục.",
				State = SteelColumnCheckState.NotRequired,
				StateBadgeText = "MIỄN"
			});
		}
		list_0.Add(new SteelColumnCalcStep
		{
			Index = 9,
			Title = "Kiểm toán độ mảnh giới hạn cấu kiện chịu nén",
			Clause = "Điều 10.4.1 & Bảng 33 TCVN 5575:2024",
			Formula = "λmax = max(λx, λy) ≤ [λu] = 180 - 60·α (với α = N / (φe·A·fyd·γc) ≥ 0.5)",
			Substitution = $"λx = {steelColumnCheckResult_0.LamX:F1}, λy = {steelColumnCheckResult_0.LamY:F1} -> λmax = {steelColumnCheckResult_0.LamMax:F1} ≤ [λu] = {steelColumnCheckResult_0.LamLimit:F1}.",
			Evaluation = $"Tỷ số huy động độ mảnh: λmax / [λu] = {steelColumnCheckResult_0.LamMax:F1} / {steelColumnCheckResult_0.LamLimit:F1} = {steelColumnCheckResult_0.RatioSlenderness * 100.0:F1}% -> " + ((steelColumnCheckResult_0.RatioSlenderness > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT"),
			Note = ((steelColumnCheckResult_0.RatioSlenderness > 1.0) ? "Cột quá mảnh, cần bổ sung điểm giằng ngoài mặt phẳng hoặc tăng tiết diện." : "Cột đảm bảo độ cứng chống uốn dọc và rung động."),
			State = ((steelColumnCheckResult_0.RatioSlenderness > 1.0) ? SteelColumnCheckState.Fail : SteelColumnCheckState.Pass),
			StateBadgeText = ((steelColumnCheckResult_0.RatioSlenderness > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT")
		});
		StringBuilder stringBuilder = new StringBuilder();
		string value5;
		if (steelColumnInput_0.ShapeType == SteelColumnShapeType.PipeShape)
		{
			value5 = "CỘT THÉP ỐNG TRÒN (CHS)";
		}
		else
		{
			value5 = ((steelColumnInput_0.ShapeType != SteelColumnShapeType.BoxShape) ? "CỘT THÉP CHỮ I/H" : "CỘT THÉP HỘP (RHS/SHS)");
		}
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(50, 1, stringBuilder2);
		handler.AppendLiteral("=== THUYẾT MINH KIỂM TOÁN ");
		handler.AppendFormatted(value5);
		handler.AppendLiteral(" THEO TCVN 5575:2024 ===");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(43, 4, stringBuilder2);
		handler.AppendLiteral("Cấu kiện: ");
		handler.AppendFormatted(steelColumnInput_0.ColumnName);
		handler.AppendLiteral(" | Tầng: ");
		handler.AppendFormatted(steelColumnInput_0.Story);
		handler.AppendLiteral(" | Vị trí: ");
		handler.AppendFormatted(steelColumnInput_0.StationM, "F2");
		handler.AppendLiteral(" m | Tổ hợp: ");
		handler.AppendFormatted(steelColumnInput_0.ComboName);
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(44, 4, stringBuilder2);
		handler.AppendLiteral("Tiết diện: ");
		handler.AppendFormatted(steelColumnInput_0.SectionText);
		handler.AppendLiteral(" | Mác thép: ");
		handler.AppendFormatted(steelColumnInput_0.MaterialPresetName);
		handler.AppendLiteral(" (fy=");
		handler.AppendFormatted(steelColumnInput_0.FyMpa, "F0");
		handler.AppendLiteral(" MPa, fyd=");
		handler.AppendFormatted(steelColumnCheckResult_0.FydMpa, "F2");
		handler.AppendLiteral(" MPa)");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(37, 3, stringBuilder2);
		handler.AppendLiteral("Nội lực: N = ");
		handler.AppendFormatted(steelColumnInput_0.AxialForceKn, "F1");
		handler.AppendLiteral(" kN, Vx = ");
		handler.AppendFormatted(steelColumnInput_0.ShearForceKn, "F1");
		handler.AppendLiteral(" kN, Mx = ");
		handler.AppendFormatted(steelColumnInput_0.MajorMomentKnm, "F1");
		handler.AppendLiteral(" kNm");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(60, 2, stringBuilder2);
		handler.AppendLiteral("Chiều dài tính toán: Lx = ");
		handler.AppendFormatted(steelColumnInput_0.EffectiveLengthInPlaneM, "F2");
		handler.AppendLiteral(" m (trong MP) | Ly = ");
		handler.AppendFormatted(steelColumnInput_0.EffectiveLengthOutOfPlaneM, "F2");
		handler.AppendLiteral(" m (ngoài MP)");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(35, 2, stringBuilder2);
		handler.AppendLiteral("KẾT LUẬN: ");
		handler.AppendFormatted(steelColumnCheckResult_0.OverallText);
		handler.AppendLiteral(" (Tỷ số nguy hiểm nhất: ");
		handler.AppendFormatted(steelColumnCheckResult_0.MaxRatioCheckName);
		handler.AppendLiteral(")");
		stringBuilder8.AppendLine(ref handler);
		stringBuilder.AppendLine(new string('-', 75));
		foreach (SteelColumnCalcStep item in list_0)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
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
			stringBuilder9.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder10 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(15, 1, stringBuilder2);
			handler.AppendLiteral("  - Công thức: ");
			handler.AppendFormatted(item.Formula);
			stringBuilder10.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder11 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(15, 1, stringBuilder2);
			handler.AppendLiteral("  - Diễn giải: ");
			handler.AppendFormatted(item.Substitution);
			stringBuilder11.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder12 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(14, 1, stringBuilder2);
			handler.AppendLiteral("  - Đánh giá: ");
			handler.AppendFormatted(item.Evaluation);
			stringBuilder12.AppendLine(ref handler);
			if (!string.IsNullOrWhiteSpace(item.Note))
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder13 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
				handler.AppendLiteral("  - Ghi chú: ");
				handler.AppendFormatted(item.Note);
				stringBuilder13.AppendLine(ref handler);
			}
			stringBuilder.AppendLine();
		}
		if (steelColumnCheckResult_0.Warnings.Count > 0)
		{
			stringBuilder.AppendLine("CÁC CẢNH BÁO KỸ THUẬT:");
			foreach (string warning in steelColumnCheckResult_0.Warnings)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder14 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(4, 1, stringBuilder2);
				handler.AppendLiteral("  * ");
				handler.AppendFormatted(warning);
				stringBuilder14.AppendLine(ref handler);
			}
		}
		steelColumnCheckResult_0.FullExplanationText = stringBuilder.ToString();
	}

	public static double XtLxjuV3Sy4(double double_0)
	{
		double[] array = new double[43]
		{
			0.4, 0.6, 0.8, 1.0, 1.2, 1.4, 1.6, 1.8, 2.0, 2.2,
			2.4, 2.6, 2.8, 3.0, 3.2, 3.4, 3.6, 3.8, 4.0, 4.2,
			4.4, 4.6, 4.8, 5.0, 5.2, 5.4, 5.6, 5.8, 6.0, 6.2,
			6.4, 6.6, 6.8, 7.0, 7.2, 7.4, 7.6, 7.8, 8.0, 8.5,
			9.0, 9.5, 10.0
		};
		double[] array2 = new double[43]
		{
			0.99, 0.968, 0.945, 0.92, 0.893, 0.864, 0.834, 0.803, 0.77, 0.735,
			0.699, 0.662, 0.624, 0.587, 0.551, 0.516, 0.482, 0.45, 0.421, 0.393,
			0.367, 0.343, 0.321, 0.301, 0.282, 0.265, 0.25, 0.234, 0.219, 0.205,
			0.192, 0.18, 0.17, 0.16, 0.151, 0.143, 0.136, 0.129, 0.122, 0.108,
			0.096, 0.086, 0.078
		};
		if (double_0 > array[0])
		{
			if (double_0 < array[^1])
			{
				int num = 0;
				while (true)
				{
					if (num < array.Length - 1)
					{
						if (array[num] > double_0 || !(double_0 <= array[num + 1]))
						{
							num++;
							continue;
						}
						break;
					}
					return 0.92;
				}
				double num2 = array[num];
				double num3 = array[num + 1];
				double num4 = array2[num];
				double num5 = array2[num + 1];
				return num4 + (double_0 - num2) * (num5 - num4) / (num3 - num2);
			}
			return array2[^1];
		}
		return array2[0];
	}

	public static double ebZxj1gnj8M(double double_0, double double_1)
	{
		double num = Math.Min(Math.Max(double_0, 0.1), 20.0);
		double num2 = Math.Max(0.0, double_1);
		if (num > 5.0)
		{
			return 1.1;
		}
		return Math.Max(1.35 - 0.05 * num - 0.01 * (5.0 - num) * num2, 1.0);
	}

	public static double e5yxj79mCY7(double double_0, double double_1)
	{
		double num = Math.Min(Math.Max(double_0, 0.1), 20.0);
		double num2 = Math.Max(0.0, double_1);
		if (num > 5.0)
		{
			return 1.2;
		}
		return Math.Max(1.45 - 0.05 * num - 0.01 * (5.0 - num) * num2, 1.0);
	}

	public static double WlbxjOvvE4H(double double_0)
	{
		double[] array = new double[43]
		{
			0.4, 0.6, 0.8, 1.0, 1.2, 1.4, 1.6, 1.8, 2.0, 2.2,
			2.4, 2.6, 2.8, 3.0, 3.2, 3.4, 3.6, 3.8, 4.0, 4.2,
			4.4, 4.6, 4.8, 5.0, 5.2, 5.4, 5.6, 5.8, 6.0, 6.2,
			6.4, 6.6, 6.8, 7.0, 7.2, 7.4, 7.6, 7.8, 8.0, 8.5,
			9.0, 9.5, 10.0
		};
		double[] array2 = new double[43]
		{
			0.984, 0.956, 0.929, 0.901, 0.872, 0.842, 0.811, 0.778, 0.744, 0.709,
			0.672, 0.635, 0.598, 0.562, 0.527, 0.493, 0.46, 0.43, 0.402, 0.375,
			0.351, 0.329, 0.308, 0.289, 0.271, 0.255, 0.241, 0.226, 0.211, 0.198,
			0.186, 0.174, 0.164, 0.155, 0.147, 0.139, 0.132, 0.125, 0.119, 0.105,
			0.094, 0.084, 0.076
		};
		if (double_0 > array[0])
		{
			if (double_0 < array[^1])
			{
				for (int i = 0; i < array.Length - 1; i++)
				{
					if (!(array[i] > double_0) && double_0 <= array[i + 1])
					{
						double num = array[i];
						double num2 = array[i + 1];
						double num3 = array2[i];
						double num4 = array2[i + 1];
						return num3 + (double_0 - num) * (num4 - num3) / (num2 - num);
					}
				}
				return 0.9;
			}
			return array2[^1];
		}
		return array2[0];
	}

	public static double GdExjqgN09E(double double_0, double double_1, double double_2)
	{
		double num = Math.Min(Math.Max(double_1, 0.1), 20.0);
		double num2 = Math.Max(0.0, double_2);
		double num3;
		double num4;
		double num5;
		if (num2 > 5.0)
		{
			num3 = 1.2;
			num4 = 1.25;
			num5 = 1.3;
		}
		else if (!(num > 5.0))
		{
			num3 = 1.45 - 0.05 * num - 0.01 * (5.0 - num) * num2;
			num4 = 1.75 - 0.1 * num - 0.02 * (5.0 - num) * num2;
			num5 = 1.9 - 0.1 * num - 0.02 * (6.0 - num) * num2;
		}
		else
		{
			num3 = 1.2;
			num4 = 1.25;
			num5 = 1.4 - 0.02 * num2;
		}
		if (double_0 > 0.25)
		{
			if (double_0 < 1.0)
			{
				if (double_0 > 0.5)
				{
					return num4 + (double_0 - 0.5) * (num5 - num4) / 0.5;
				}
				return num3 + (double_0 - 0.25) * (num4 - num3) / 0.25;
			}
			return num5;
		}
		return num3;
	}

	public static double EY0xjguqXxb(double double_0, double double_1)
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

	public static void z9RxjalbcVn(SteelColumnInput steelColumnInput_0)
	{
		if (steelColumnInput_0 != null)
		{
			if (double.IsNaN(steelColumnInput_0.FyMpa) || double.IsInfinity(steelColumnInput_0.FyMpa) || steelColumnInput_0.FyMpa <= 0.0)
			{
				throw new ArgumentException("Gioi han chay Fy phai lon hon 0 va hop le.", "FyMpa");
			}
			if (double.IsNaN(steelColumnInput_0.ElasticModulusMpa) || double.IsInfinity(steelColumnInput_0.ElasticModulusMpa) || !(steelColumnInput_0.ElasticModulusMpa > 0.0))
			{
				throw new ArgumentException("Modun dan hoi E phai lon hon 0 va hop le.", "ElasticModulusMpa");
			}
			if (double.IsNaN(steelColumnInput_0.GammaM) || double.IsInfinity(steelColumnInput_0.GammaM) || steelColumnInput_0.GammaM <= 0.0)
			{
				throw new ArgumentException("He so do tin cay vat lieu gamma_m phai lon hon 0.", "GammaM");
			}
			if (!double.IsNaN(steelColumnInput_0.GammaC) && !double.IsInfinity(steelColumnInput_0.GammaC) && steelColumnInput_0.GammaC > 0.0)
			{
				if (!double.IsNaN(steelColumnInput_0.EffectiveLengthInPlaneM) && !double.IsInfinity(steelColumnInput_0.EffectiveLengthInPlaneM) && steelColumnInput_0.EffectiveLengthInPlaneM > 0.0)
				{
					if (!double.IsNaN(steelColumnInput_0.EffectiveLengthOutOfPlaneM) && !double.IsInfinity(steelColumnInput_0.EffectiveLengthOutOfPlaneM) && steelColumnInput_0.EffectiveLengthOutOfPlaneM > 0.0)
					{
						if (steelColumnInput_0.ShapeType == SteelColumnShapeType.PipeShape)
						{
							double num = ((steelColumnInput_0.HeightCheckMm <= 0.0) ? steelColumnInput_0.HeightBaseMm : steelColumnInput_0.HeightCheckMm);
							double num2 = ((!(steelColumnInput_0.WebThicknessMm <= 0.0)) ? steelColumnInput_0.WebThicknessMm : steelColumnInput_0.FlangeThicknessMm);
							if (double.IsNaN(num) || double.IsInfinity(num) || !(num > 0.0))
							{
								throw new ArgumentException("Duong kinh ong D phai lon hon 0.", "HeightCheckMm");
							}
							if (double.IsNaN(num2) || double.IsInfinity(num2) || !(num2 > 0.0))
							{
								throw new ArgumentException("Chieu day ong t phai lon hon 0.", "WebThicknessMm");
							}
							if (2.0 * num2 >= num)
							{
								throw new ArgumentException("Chieu day ong qua lon: 2*t >= D.", "WebThicknessMm");
							}
						}
						else if (steelColumnInput_0.ShapeType == SteelColumnShapeType.BoxShape)
						{
							double num3 = ((steelColumnInput_0.HeightCheckMm <= 0.0) ? steelColumnInput_0.HeightBaseMm : steelColumnInput_0.HeightCheckMm);
							double flangeWidthMm = steelColumnInput_0.FlangeWidthMm;
							double webThicknessMm = steelColumnInput_0.WebThicknessMm;
							double flangeThicknessMm = steelColumnInput_0.FlangeThicknessMm;
							if (double.IsNaN(num3) || double.IsInfinity(num3) || !(num3 > 0.0))
							{
								throw new ArgumentException("Chieu cao tiet dien hop H phai lon hon 0.", "HeightCheckMm");
							}
							if (double.IsNaN(flangeWidthMm) || double.IsInfinity(flangeWidthMm) || flangeWidthMm <= 0.0)
							{
								throw new ArgumentException("Be rong tiet dien hop B phai lon hon 0.", "FlangeWidthMm");
							}
							if (double.IsNaN(webThicknessMm) || double.IsInfinity(webThicknessMm) || !(webThicknessMm > 0.0))
							{
								throw new ArgumentException("Chieu day thanh ben tw phai lon hon 0.", "WebThicknessMm");
							}
							if (double.IsNaN(flangeThicknessMm) || double.IsInfinity(flangeThicknessMm) || !(flangeThicknessMm > 0.0))
							{
								throw new ArgumentException("Chieu day ban nap tf phai lon hon 0.", "FlangeThicknessMm");
							}
							if (2.0 * flangeThicknessMm >= num3)
							{
								throw new ArgumentException("Chieu day ban nap qua lon: 2*tf >= H.", "FlangeThicknessMm");
							}
							if (2.0 * webThicknessMm >= flangeWidthMm)
							{
								throw new ArgumentException("Chieu day thanh ben qua lon: 2*tw >= B.", "WebThicknessMm");
							}
						}
						else
						{
							double num4 = (steelColumnInput_0.IsTapered ? steelColumnInput_0.HeightCheckMm : steelColumnInput_0.HeightBaseMm);
							if (!(num4 > 0.0))
							{
								num4 = steelColumnInput_0.HeightBaseMm;
							}
							double flangeWidthMm2 = steelColumnInput_0.FlangeWidthMm;
							double webThicknessMm2 = steelColumnInput_0.WebThicknessMm;
							double flangeThicknessMm2 = steelColumnInput_0.FlangeThicknessMm;
							if (double.IsNaN(num4) || double.IsInfinity(num4) || num4 <= 0.0)
							{
								throw new ArgumentException("Chieu cao tiet dien I phai lon hon 0.", "HeightCheckMm");
							}
							if (double.IsNaN(flangeWidthMm2) || double.IsInfinity(flangeWidthMm2) || !(flangeWidthMm2 > 0.0))
							{
								throw new ArgumentException("Be rong canh bf phai lon hon 0.", "FlangeWidthMm");
							}
							if (double.IsNaN(webThicknessMm2) || double.IsInfinity(webThicknessMm2) || webThicknessMm2 <= 0.0)
							{
								throw new ArgumentException("Chieu day bung tw phai lon hon 0.", "WebThicknessMm");
							}
							if (double.IsNaN(flangeThicknessMm2) || double.IsInfinity(flangeThicknessMm2) || !(flangeThicknessMm2 > 0.0))
							{
								throw new ArgumentException("Chieu day canh tf phai lon hon 0.", "FlangeThicknessMm");
							}
							if (!(2.0 * flangeThicknessMm2 < num4))
							{
								throw new ArgumentException("Chieu day canh qua lon: 2*tf >= h.", "FlangeThicknessMm");
							}
						}
						if (double.IsNaN(steelColumnInput_0.AxialForceKn) || double.IsInfinity(steelColumnInput_0.AxialForceKn))
						{
							throw new ArgumentException("Luc doc N khong hop le.", "AxialForceKn");
						}
						if (double.IsNaN(steelColumnInput_0.ShearForceKn) || double.IsInfinity(steelColumnInput_0.ShearForceKn))
						{
							throw new ArgumentException("Luc cat Vx khong hop le.", "ShearForceKn");
						}
						if (double.IsNaN(steelColumnInput_0.MajorMomentKnm) || double.IsInfinity(steelColumnInput_0.MajorMomentKnm))
						{
							throw new ArgumentException("Mo men uon Mx khong hop le.", "MajorMomentKnm");
						}
						if (double.IsNaN(steelColumnInput_0.MinorMomentKnm) || double.IsInfinity(steelColumnInput_0.MinorMomentKnm))
						{
							throw new ArgumentException("Mo men uon My khong hop le.", "MinorMomentKnm");
						}
						if (double.IsNaN(steelColumnInput_0.BimomentKnm2) || double.IsInfinity(steelColumnInput_0.BimomentKnm2))
						{
							throw new ArgumentException("Bimoment B khong hop le.", "BimomentKnm2");
						}
						return;
					}
					throw new ArgumentException("Chieu dai tinh toan ngoai mat phang phai lon hon 0.", "EffectiveLengthOutOfPlaneM");
				}
				throw new ArgumentException("Chieu dai tinh toan trong mat phang phai lon hon 0.", "EffectiveLengthInPlaneM");
			}
			throw new ArgumentException("He so dieu kien lam viec gamma_c phai lon hon 0.", "GammaC");
		}
		throw new ArgumentNullException("input");
	}

	public static double XL9xjKxAl6h(object object_1, object object_2, double double_0)
	{
		if (object_1 == null || object_2 == null || ((Array)object_1).Length == 0 || ((Array)object_2).Length == 0 || ((Array)object_1).Length != ((Array)object_2).Length)
		{
			return 0.0;
		}
		if (double_0 > ((double[])object_1)[0])
		{
			if (double_0 < ((double[])object_1)[^1])
			{
				for (int i = 0; i < ((Array)object_1).Length - 1; i++)
				{
					if (!(((double[])object_1)[i] > double_0) && double_0 <= ((double[])object_1)[i + 1])
					{
						double num = ((double[])object_1)[i + 1] - ((double[])object_1)[i];
						if (!(Math.Abs(num) >= 1E-09))
						{
							return ((double[])object_2)[i];
						}
						return ((double[])object_2)[i] + (double_0 - ((double[])object_1)[i]) * (((double[])object_2)[i + 1] - ((double[])object_2)[i]) / num;
					}
				}
				return ((double[])object_2)[^1];
			}
			return ((double[])object_2)[^1];
		}
		return ((double[])object_2)[0];
	}

	public static double q7nxjEaRXg1(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6)
	{
		if (!(double_3 > 0.0) || double_4 <= 0.0 || double_2 <= 0.0 || double_1 <= 0.0 || double_6 <= 0.0 || !(double_5 > 0.0))
		{
			return 1.0;
		}
		double num = 1.54 * (double_0 / double_1) * Math.Pow(double_3 / double_4, 2.0);
		if (!(num >= 0.1))
		{
			num = 0.1;
		}
		if (num > 40.0)
		{
			num = 40.0;
		}
		double num2 = (2.25 + 0.07 * num) * (double_1 / double_2) * Math.Pow(double_4 / double_3, 2.0) * (double_5 / double_6);
		double num3 = ((num2 <= 0.85) ? num2 : (0.68 + 0.21 * num2));
		if (!(num3 <= 1.0))
		{
			num3 = 1.0;
		}
		if (num3 < 0.05)
		{
			num3 = 0.05;
		}
		return num3;
	}

	public static double P8kxj4AmSdj(double double_0, double double_1, double double_2, double double_3)
	{
		if (!(double_0 > 1.0) || double_1 <= 0.0 || double_2 <= 0.0 || !(double_3 > 0.0))
		{
			return 1.0;
		}
		double num = 1.0 - 0.1 * double_0 * Math.Sqrt(double_1 / (double_2 * double_3));
		if (num <= 0.0)
		{
			num = 0.01;
		}
		if (num > 1.0)
		{
			num = 1.0;
		}
		return num;
	}

	public static double qQxxjoS4TvC(double double_0, double double_1, double double_2, SteelColumnCheckResult steelColumnCheckResult_0)
	{
		if (double_1 > 0.01)
		{
			if (double_1 <= 20.0)
			{
				return Math.Min(EY0xjguqXxb(double_0, double_1), double_2);
			}
			if (steelColumnCheckResult_0 != null && !steelColumnCheckResult_0.ScopeWarnings.Contains("m_ef > 20: Ngoài miền áp dụng Bảng D.3, cần kiểm toán như dầm chịu uốn theo Điều 9.2.2."))
			{
				steelColumnCheckResult_0.ScopeWarnings.Add("m_ef > 20: Ngoài miền áp dụng Bảng D.3, cần kiểm toán như dầm chịu uốn theo Điều 9.2.2.");
			}
			return EY0xjguqXxb(double_0, 20.0);
		}
		return double_2;
	}

	internal static bool XU2Re46iYT8gtpbCJpiu()
	{
		return CHNig46iFytDUwweFZtX == null;
	}
}
