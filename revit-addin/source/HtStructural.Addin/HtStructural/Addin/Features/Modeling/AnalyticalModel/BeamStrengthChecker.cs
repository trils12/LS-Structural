using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public static class BeamStrengthChecker
{
	internal static object n68YgM6d8E5wE8gnCwfU;

	public static void gf0NK26ET7T(BeamDesignRow beamDesignRow_0, double double_0 = 14.5, double double_1 = 350.0, double double_2 = 1.05)
	{
		if (beamDesignRow_0 == null)
		{
			return;
		}
		beamDesignRow_0.Checklist.Clear();
		double num = ((beamDesignRow_0.WidthMm <= 0.0) ? 220.0 : beamDesignRow_0.WidthMm);
		double num2 = ((beamDesignRow_0.HeightMm <= 0.0) ? 400.0 : beamDesignRow_0.HeightMm);
		double num3 = 40.0;
		double num4 = Math.Max(50.0, num2 - num3);
		double num5 = ((beamDesignRow_0.Length <= 0.0) ? 4000.0 : (beamDesignRow_0.Length * 1000.0));
		ConcreteGrade concreteGrade = ConcreteGrade.B25;
		if (double_0 < 22.0)
		{
			if (double_0 < 19.5)
			{
				if (double_0 < 17.0)
				{
					if (double_0 < 14.5)
					{
						if (double_0 < 11.5)
						{
							if (!(double_0 < 8.5))
							{
								concreteGrade = ConcreteGrade.B15;
							}
						}
						else
						{
							concreteGrade = ConcreteGrade.B20;
						}
					}
					else
					{
						concreteGrade = ConcreteGrade.B25;
					}
				}
				else
				{
					concreteGrade = ConcreteGrade.B30;
				}
			}
			else
			{
				concreteGrade = ConcreteGrade.B35;
			}
		}
		else
		{
			concreteGrade = ConcreteGrade.B40;
		}
		RebarGrade longitudinalRebarGrade = RebarGrade.CB400V;
		if (double_1 < 435.0)
		{
			if (double_1 < 350.0)
			{
				if (double_1 < 260.0)
				{
					if (!(double_1 < 210.0))
					{
						longitudinalRebarGrade = RebarGrade.CB240T;
					}
				}
				else
				{
					longitudinalRebarGrade = RebarGrade.CB300V;
				}
			}
			else
			{
				longitudinalRebarGrade = RebarGrade.CB400V;
			}
		}
		else
		{
			longitudinalRebarGrade = RebarGrade.CB500V;
		}
		double num6 = BeamBatchItem.ParseRebarArea(beamDesignRow_0.RebarChosenLeft);
		if (!(num6 > 0.0))
		{
			num6 = beamDesignRow_0.AsLeft;
		}
		double num7 = BeamBatchItem.ParseRebarArea(beamDesignRow_0.RebarChosenMid);
		if (!(num7 > 0.0))
		{
			num7 = beamDesignRow_0.AsMid;
		}
		double num8 = BeamBatchItem.ParseRebarArea(beamDesignRow_0.RebarChosenRight);
		if (!(num8 > 0.0))
		{
			num8 = beamDesignRow_0.AsRight;
		}
		double num9 = Math.Max(num6 * 100.0, 200.0);
		double num10 = Math.Max(num7 * 100.0, 200.0);
		double num11 = Math.Max(num8 * 100.0, 200.0);
		BeamFlexureResult beamFlexureResult2 = BeamFlexureCalculator.Calculate(new BeamDesignInput
		{
			Width = num,
			Height = num2,
			Cover = num3,
			MomentM = Math.Abs(beamDesignRow_0.Mleft),
			ConcreteGrade = concreteGrade,
			LongitudinalRebarGrade = longitudinalRebarGrade,
			UseAhLimit = beamDesignRow_0.UseAhLimit,
			AhLimit = beamDesignRow_0.AhLimit
		});
		beamDesignRow_0.AsPrimeLeft = beamFlexureResult2.AsPrimeRequired;
		double num12 = Math.Min(double_1 * num9 / (double_0 * num), 0.531 * num4);
		double num13 = double_1 * num9 * (num4 - 0.5 * num12) / 1000000.0;
		if (!(beamFlexureResult2.AsPrimeRequired <= 0.05))
		{
			num13 += double_1 * (beamFlexureResult2.AsPrimeRequired * 100.0) * (num4 - 35.0) / 1000000.0;
		}
		double num14 = Math.Abs(beamDesignRow_0.Mleft);
		string text = ((!beamDesignRow_0.UseAhLimit) ? "" : $" [Ah={beamDesignRow_0.AhLimit:F2}]");
		beamDesignRow_0.Checklist.Add(new CheckResult
		{
			Label = "Độ bền uốn Gối trái" + text,
			Formula = "M_left ≤ M_ult (TCVN 5574:2018)",
			Substituted = $"M={num14:F1} kNm; Mult={num13:F1} kNm (As={num6:F2} cm²" + ((beamFlexureResult2.AsPrimeRequired <= 0.05) ? "" : $", A's={beamFlexureResult2.AsPrimeRequired:F2} cm²") + ")",
			Value = Math.Round(num14, 2),
			Limit = Math.Round(num13, 2),
			Operator = "<=",
			Unit = "kNm"
		});
		BeamFlexureResult beamFlexureResult3 = BeamFlexureCalculator.Calculate(new BeamDesignInput
		{
			Width = num,
			Height = num2,
			Cover = num3,
			MomentM = Math.Abs(beamDesignRow_0.Mmid),
			ConcreteGrade = concreteGrade,
			LongitudinalRebarGrade = longitudinalRebarGrade,
			UseAhLimit = beamDesignRow_0.UseAhLimit,
			AhLimit = beamDesignRow_0.AhLimit
		});
		beamDesignRow_0.AsPrimeMid = beamFlexureResult3.AsPrimeRequired;
		double num15 = Math.Min(double_1 * num10 / (double_0 * num), 0.531 * num4);
		double num16 = double_1 * num10 * (num4 - 0.5 * num15) / 1000000.0;
		if (!(beamFlexureResult3.AsPrimeRequired <= 0.05))
		{
			num16 += double_1 * (beamFlexureResult3.AsPrimeRequired * 100.0) * (num4 - 35.0) / 1000000.0;
		}
		double num17 = Math.Abs(beamDesignRow_0.Mmid);
		string text2 = (beamDesignRow_0.UseAhLimit ? $" [Ah={beamDesignRow_0.AhLimit:F2}]" : "");
		beamDesignRow_0.Checklist.Add(new CheckResult
		{
			Label = "Độ bền uốn Nhịp giữa" + text2,
			Formula = "M_mid ≤ M_ult (TCVN 5574:2018)",
			Substituted = $"M={num17:F1} kNm; Mult={num16:F1} kNm (As={num7:F2} cm²" + ((beamFlexureResult3.AsPrimeRequired <= 0.05) ? "" : $", A's={beamFlexureResult3.AsPrimeRequired:F2} cm²") + ")",
			Value = Math.Round(num17, 2),
			Limit = Math.Round(num16, 2),
			Operator = "<=",
			Unit = "kNm"
		});
		BeamFlexureResult beamFlexureResult4 = BeamFlexureCalculator.Calculate(new BeamDesignInput
		{
			Width = num,
			Height = num2,
			Cover = num3,
			MomentM = Math.Abs(beamDesignRow_0.Mright),
			ConcreteGrade = concreteGrade,
			LongitudinalRebarGrade = longitudinalRebarGrade,
			UseAhLimit = beamDesignRow_0.UseAhLimit,
			AhLimit = beamDesignRow_0.AhLimit
		});
		beamDesignRow_0.AsPrimeRight = beamFlexureResult4.AsPrimeRequired;
		double num18 = Math.Min(double_1 * num11 / (double_0 * num), 0.531 * num4);
		double num19 = double_1 * num11 * (num4 - 0.5 * num18) / 1000000.0;
		if (!(beamFlexureResult4.AsPrimeRequired <= 0.05))
		{
			num19 += double_1 * (beamFlexureResult4.AsPrimeRequired * 100.0) * (num4 - 35.0) / 1000000.0;
		}
		double num20 = Math.Abs(beamDesignRow_0.Mright);
		string text3 = (beamDesignRow_0.UseAhLimit ? $" [Ah={beamDesignRow_0.AhLimit:F2}]" : "");
		beamDesignRow_0.Checklist.Add(new CheckResult
		{
			Label = "Độ bền uốn Gối phải" + text3,
			Formula = "M_right ≤ M_ult (TCVN 5574:2018)",
			Substituted = $"M={num20:F1} kNm; Mult={num19:F1} kNm (As={num8:F2} cm²" + ((beamFlexureResult4.AsPrimeRequired <= 0.05) ? "" : $", A's={beamFlexureResult4.AsPrimeRequired:F2} cm²") + ")",
			Value = Math.Round(num20, 2),
			Limit = Math.Round(num19, 2),
			Operator = "<=",
			Unit = "kNm"
		});
		double result = 8.0;
		double result2 = 150.0;
		if (!string.IsNullOrWhiteSpace(beamDesignRow_0.StirrupAsw))
		{
			Match match = Regex.Match(beamDesignRow_0.StirrupAsw, "(?:d|φ|phi)(\\d+)\\s*(?:a|s|@)?\\s*(\\d+)", RegexOptions.IgnoreCase);
			if (match.Success)
			{
				double.TryParse(match.Groups[1].Value, out result);
				double.TryParse(match.Groups[2].Value, out result2);
			}
		}
		if (!(result > 0.0))
		{
			result = 8.0;
		}
		if (!(result2 > 0.0))
		{
			result2 = 150.0;
		}
		BeamShearResult beamShearResult = BeamShearCalculator.Calculate(new BeamDesignInput
		{
			Width = num,
			Height = num2,
			Cover = num3,
			ShearQ = beamDesignRow_0.Vmax,
			StirrupDiameter = result,
			StirrupSpacing = result2,
			StirrupLegs = 2,
			ConcreteGrade = concreteGrade,
			StirrupRebarGrade = RebarGrade.CB240T
		});
		beamDesignRow_0.Qmax = Math.Round(beamShearResult.QMaxCrushing, 2);
		beamDesignRow_0.Qb = Math.Round(beamShearResult.Qb, 2);
		beamDesignRow_0.Qsw = Math.Round(beamShearResult.QswProvided, 2);
		double num21 = Math.Abs(beamDesignRow_0.Vmax);
		double qMaxCrushing = beamShearResult.QMaxCrushing;
		double num22 = beamShearResult.Qb + beamShearResult.QswProvided;
		beamDesignRow_0.ShearRatio = Math.Round(num21 / Math.Max(0.1, Math.Min(qMaxCrushing, num22)), 2);
		beamDesignRow_0.ShearStatus = (beamShearResult.IsPass ? "PASS" : "FAIL");
		beamDesignRow_0.ShearDisplay = $"Q={num21:F1} kN ≤ Qb+Qsw={num22:F1} kN";
		double value = 1.0 - 0.01 * double_0;
		beamDesignRow_0.Checklist.Add(new CheckResult
		{
			Label = "Nén dải nghiêng bê tông",
			Formula = "V_max ≤ 0.3·φb1·Rb·b·h0 (TCVN 5574:2018)",
			Substituted = $"V={num21:F1} kN; Qmax=0.3·{value:F3}·{double_0:F1}·{num:F0}·{num4:F0}={qMaxCrushing:F1} kN",
			Value = Math.Round(num21, 2),
			Limit = Math.Round(qMaxCrushing, 2),
			Operator = "<=",
			Unit = "kN"
		});
		beamDesignRow_0.Checklist.Add(new CheckResult
		{
			Label = "Cắt dầm cốt đai (Qb + Qsw)",
			Formula = "V_max ≤ Qb + Qsw (Mục 8.1.3 TCVN 5574:2018)",
			Substituted = $"V={num21:F1} kN; Qb+Qsw={beamShearResult.Qb:F1}+{beamShearResult.QswProvided:F1}={num22:F1} kN (Đai {beamDesignRow_0.StirrupAsw})",
			Value = Math.Round(num21, 2),
			Limit = Math.Round(num22, 2),
			Operator = "<=",
			Unit = "kN"
		});
		double longitudinalBarDiameter = HTAnalysisViewModel.Xg4NFkB36cZ(beamDesignRow_0.RebarChosenMid, 18.0);
		double longitudinalBarDiameter2 = HTAnalysisViewModel.Xg4NFkB36cZ(beamDesignRow_0.RebarChosenLeft, 18.0);
		double longitudinalBarDiameter3 = HTAnalysisViewModel.Xg4NFkB36cZ(beamDesignRow_0.RebarChosenRight, 18.0);
		double momentServiceS = Math.Abs(beamDesignRow_0.Mmid) * 0.7;
		double momentServiceL = Math.Abs(beamDesignRow_0.Mmid) * 0.5;
		double momentServiceS2 = Math.Abs(beamDesignRow_0.Mleft) * 0.7;
		double momentServiceL2 = Math.Abs(beamDesignRow_0.Mleft) * 0.5;
		double momentServiceS3 = Math.Abs(beamDesignRow_0.Mright) * 0.7;
		double momentServiceL3 = Math.Abs(beamDesignRow_0.Mright) * 0.5;
		CrackCheckResult crackCheckResult = BeamCrackCalculator.Calculate(new BeamDesignInput
		{
			Width = num,
			Height = num2,
			Cover = num3,
			SpanLength = num5,
			MomentServiceS = momentServiceS,
			MomentServiceL = momentServiceL,
			ConcreteGrade = concreteGrade,
			LongitudinalRebarGrade = longitudinalRebarGrade,
			LongitudinalBarDiameter = longitudinalBarDiameter,
			CrackLimitShort = 0.3,
			CrackLimitLong = 0.2
		}, num7, Math.Max(Math.Max(num6, num8) * 0.35, 1.0));
		CrackCheckResult crackCheckResult2 = BeamCrackCalculator.Calculate(new BeamDesignInput
		{
			Width = num,
			Height = num2,
			Cover = num3,
			SpanLength = num5,
			MomentServiceS = momentServiceS2,
			MomentServiceL = momentServiceL2,
			ConcreteGrade = concreteGrade,
			LongitudinalRebarGrade = longitudinalRebarGrade,
			LongitudinalBarDiameter = longitudinalBarDiameter2,
			CrackLimitShort = 0.3,
			CrackLimitLong = 0.2
		}, num6, Math.Max(num7 * 0.35, 1.0));
		CrackCheckResult crackCheckResult3 = BeamCrackCalculator.Calculate(new BeamDesignInput
		{
			Width = num,
			Height = num2,
			Cover = num3,
			SpanLength = num5,
			MomentServiceS = momentServiceS3,
			MomentServiceL = momentServiceL3,
			ConcreteGrade = concreteGrade,
			LongitudinalRebarGrade = longitudinalRebarGrade,
			LongitudinalBarDiameter = longitudinalBarDiameter3,
			CrackLimitShort = 0.3,
			CrackLimitLong = 0.2
		}, num8, Math.Max(num7 * 0.35, 1.0));
		double value2 = Math.Max(crackCheckResult.AcrcShort, Math.Max(crackCheckResult2.AcrcShort, crackCheckResult3.AcrcShort));
		double num23 = Math.Max(crackCheckResult.AcrcLong, Math.Max(crackCheckResult2.AcrcLong, crackCheckResult3.AcrcLong));
		bool flag = crackCheckResult.IsPass && crackCheckResult2.IsPass && crackCheckResult3.IsPass && num23 <= 0.205;
		beamDesignRow_0.CrackWidthVal = Math.Round(value2, 3);
		beamDesignRow_0.CrackLimit = 0.3;
		beamDesignRow_0.CrackStatus = (flag ? "PASS" : "FAIL");
		string value3 = "Bụng";
		if (crackCheckResult2.AcrcShort < crackCheckResult.AcrcShort || !(crackCheckResult2.AcrcShort >= crackCheckResult3.AcrcShort))
		{
			if (!(crackCheckResult3.AcrcShort < crackCheckResult.AcrcShort) && crackCheckResult3.AcrcShort >= crackCheckResult2.AcrcShort)
			{
				value3 = "Gối P";
			}
		}
		else
		{
			value3 = "Gối T";
		}
		beamDesignRow_0.CrackDisplay = $"{value2:F2}mm ({value3}, ≤0.3)";
		beamDesignRow_0.Checklist.Add(new CheckResult
		{
			Label = "Bề rộng khe nứt ngắn hạn",
			Formula = "a_crc ≤ [a_crc] = 0.30 mm (Mục 8.2.2 TCVN 5574:2018)",
			Substituted = $"a_crc={value2:F2} mm ≤ [a_crc]=0.30 mm ({value3}, Thép {beamDesignRow_0.RebarChosenMid})",
			Value = Math.Round(value2, 3),
			Limit = 0.3,
			Operator = "<=",
			Unit = "mm"
		});
		BeamDeflectionResult beamDeflectionResult2 = BeamDeflectionCalculator.Calculate(new BeamDesignInput
		{
			Width = num,
			Height = num2,
			Cover = num3,
			SpanLength = num5,
			MomentServiceS = momentServiceS,
			MomentServiceL = momentServiceL,
			ConcreteGrade = concreteGrade,
			LongitudinalRebarGrade = longitudinalRebarGrade,
			BoundaryCondition = BeamBoundaryCondition.ContinuousBeam
		}, num7);
		double num24 = Math.Round(beamDeflectionResult2.FTotal, 2);
		double num25 = ((beamDeflectionResult2.FLimit <= 0.0) ? (num5 / 250.0) : beamDeflectionResult2.FLimit);
		beamDesignRow_0.DeflectionVal = num24;
		beamDesignRow_0.DeflectionLimit = num25;
		beamDesignRow_0.DeflectionStatus = (beamDeflectionResult2.IsPass ? "PASS" : "FAIL");
		beamDesignRow_0.DeflectionDisplay = HTAnalysisViewModel.GGtNFabcLuX(num24, num25);
		beamDesignRow_0.Checklist.Add(new CheckResult
		{
			Label = "Độ võng dài hạn toàn phần",
			Formula = "f ≤ [f] (Bảng M.1 TCVN 5574:2018)",
			Substituted = $"f={num24:F1} mm ≤ [f]={num25:F1} mm (L={num5:F0} mm, Nhịp {beamDesignRow_0.RebarChosenMid})",
			Value = Math.Round(num24, 2),
			Limit = Math.Round(num25, 2),
			Operator = "<=",
			Unit = "mm"
		});
		double num26 = Math.Max(num9, Math.Max(num10, num11));
		double num27 = num26 / (num * num4) * 100.0;
		double value4 = 2.5;
		beamDesignRow_0.Checklist.Add(new CheckResult
		{
			Label = "Hàm lượng cốt thép dọc μ",
			Formula = "μ_min = 0.10% ≤ μ = As/(b·h0) ≤ μ_max = 2.50%",
			Substituted = $"μ={num27:F2}% (As={num26 / 100.0:F2} cm², b·h0={num:F0}x{num4:F0} mm)",
			Value = Math.Round(num27, 2),
			Limit = Math.Round(value4, 2),
			Operator = "<=",
			Unit = "%"
		});
		bool flag2 = !(num14 > num13 * 1.02) && num17 <= num16 * 1.02 && num20 <= num19 * 1.02;
		beamDesignRow_0.FlexureStatus = ((!flag2) ? "FAIL" : "PASS");
		using (IEnumerator<CheckResult> enumerator = beamDesignRow_0.Checklist.GetEnumerator())
		{
			while (enumerator.MoveNext() && enumerator.Current.Pass)
			{
			}
		}
		if (num27 <= 2.5)
		{
			if (!flag2)
			{
				beamDesignRow_0.Status = "THIẾU THÉP UỐN";
			}
			else if (beamShearResult.IsPass)
			{
				if (beamDesignRow_0.CrackStatus.Equals("PASS"))
				{
					if (!beamDesignRow_0.DeflectionStatus.Equals("PASS"))
					{
						beamDesignRow_0.Status = "VƯỢT [f]";
					}
					else
					{
						beamDesignRow_0.Status = "PASS";
					}
				}
				else
				{
					beamDesignRow_0.Status = "VƯỢT [a_crc]";
				}
			}
			else
			{
				beamDesignRow_0.Status = "KHÔNG ĐẠT CẮT";
			}
		}
		else
		{
			beamDesignRow_0.Status = $"CẦN TĂNG TIẾT DIỆN (μ={num27:F2}% > 2.5%)";
		}
		beamDesignRow_0.VOyNwWlKMBW();
	}

	internal static bool fwvvTU6d5CrvfXKLLeKO()
	{
		return n68YgM6d8E5wE8gnCwfU == null;
	}
}
