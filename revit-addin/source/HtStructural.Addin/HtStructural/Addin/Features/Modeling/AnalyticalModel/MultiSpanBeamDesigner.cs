using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

internal static class MultiSpanBeamDesigner
{
	internal static object sWb1gY65mqyhp2hoL3WK;

	public static MultiSpanDesignResult Design(IList<BeamSpanDesignInput> spans, BeamRebarConfig rebarConfig)
	{
		MultiSpanDesignResult multiSpanDesignResult = new MultiSpanDesignResult();
		for (int i = 0; i < spans.Count; i++)
		{
			BeamSpanDesignInput beamSpanDesignInput = spans[i];
			SpanRebarResult spanRebarResult = usXjyGOljm7(beamSpanDesignInput, rebarConfig);
			spanRebarResult.SpanLength = beamSpanDesignInput.SpanLength;
			bool isConsole = false;
			if (!(beamSpanDesignInput.SpanLength > 2500.0))
			{
				if (spans.Count != 1)
				{
					if (i != 0)
					{
						if (i == spans.Count - 1 && beamSpanDesignInput.M_supRight < 1.0 && beamSpanDesignInput.M_supLeft > 5.0)
						{
							isConsole = true;
						}
					}
					else if (beamSpanDesignInput.M_supLeft < 1.0 && beamSpanDesignInput.M_supRight > 5.0)
					{
						isConsole = true;
					}
				}
				else if ((!(beamSpanDesignInput.M_supLeft >= 1.0) && beamSpanDesignInput.M_supRight > 5.0) || (beamSpanDesignInput.M_supRight < 1.0 && beamSpanDesignInput.M_supLeft > 5.0))
				{
					isConsole = true;
				}
			}
			spanRebarResult.IsConsole = isConsole;
			multiSpanDesignResult.SpanResults.Add(spanRebarResult);
		}
		FYFjy6hNDVX(spans, multiSpanDesignResult.SpanResults, rebarConfig);
		multiSpanDesignResult.IsAllSpansPass = multiSpanDesignResult.SpanResults.All((SpanRebarResult r) => r.IsAllPass);
		if (multiSpanDesignResult.SpanResults.Any())
		{
			double num = 0.0;
			int num2 = 0;
			for (int num3 = 0; num3 < multiSpanDesignResult.SpanResults.Count; num3++)
			{
				SpanRebarResult spanRebarResult2 = multiSpanDesignResult.SpanResults[num3];
				BeamSpanDesignInput beamSpanDesignInput2 = spans[num3];
				double num4 = beamSpanDesignInput2.Height - beamSpanDesignInput2.Cover;
				if (!(spanRebarResult2.AsBottom_Provided <= 0.0) && beamSpanDesignInput2.Width > 0.0 && num4 > 0.0)
				{
					num += spanRebarResult2.AsBottom_Provided * 100.0 / (beamSpanDesignInput2.Width * num4) * 100.0;
					num2++;
				}
			}
			multiSpanDesignResult.AverageSteelRatio = ((num2 <= 0) ? 0.0 : (num / (double)num2));
		}
		multiSpanDesignResult.SummaryNote = ((!multiSpanDesignResult.IsAllSpansPass) ? "Co nhip KHONG DAT — kiem tra chi tiet tung nhip." : $"Tat ca {multiSpanDesignResult.SpanResults.Count} nhip DAT yeu cau. Ham luong thep TB: {multiSpanDesignResult.AverageSteelRatio:F2}%");
		return multiSpanDesignResult;
	}

	private static SpanRebarResult usXjyGOljm7(BeamSpanDesignInput beamSpanDesignInput_0, BeamRebarConfig beamRebarConfig_0)
	{
		SpanRebarResult spanRebarResult = new SpanRebarResult
		{
			SpanIndex = beamSpanDesignInput_0.SpanIndex,
			Width = beamSpanDesignInput_0.Width
		};
		spanRebarResult.Section_Span = kwvjyh4G9ah(beamSpanDesignInput_0, beamSpanDesignInput_0.M_span, beamSpanDesignInput_0.M_ser_span, beamSpanDesignInput_0.M_dh_span, beamRebarConfig_0);
		spanRebarResult.Section_SupLeft = kwvjyh4G9ah(beamSpanDesignInput_0, beamSpanDesignInput_0.M_supLeft, beamSpanDesignInput_0.M_ser_supLeft, beamSpanDesignInput_0.M_dh_supLeft, beamRebarConfig_0);
		spanRebarResult.Section_SupRight = kwvjyh4G9ah(beamSpanDesignInput_0, beamSpanDesignInput_0.M_supRight, beamSpanDesignInput_0.M_ser_supRight, beamSpanDesignInput_0.M_dh_supRight, beamRebarConfig_0);
		ubhjywmJcyD(beamSpanDesignInput_0, beamRebarConfig_0, spanRebarResult);
		bvBjyr7DWlZ(beamSpanDesignInput_0, beamRebarConfig_0, spanRebarResult);
		Kn3jyX3RcF4(beamSpanDesignInput_0, beamRebarConfig_0, spanRebarResult);
		y3bjy0BcgxQ(beamSpanDesignInput_0, spanRebarResult);
		return spanRebarResult;
	}

	private static SectionAsResult kwvjyh4G9ah(BeamSpanDesignInput beamSpanDesignInput_0, double double_0, double double_1, double double_2, BeamRebarConfig beamRebarConfig_0)
	{
		SectionAsResult sectionAsResult = new SectionAsResult();
		double width = beamSpanDesignInput_0.Width;
		double height = beamSpanDesignInput_0.Height;
		double cover = beamSpanDesignInput_0.Cover;
		double num = height - cover;
		if (!(Math.Abs(double_0) <= 0.001))
		{
			BeamFlexureResult beamFlexureResult2 = BeamFlexureCalculator.Calculate(FR1jy2DBclw(beamSpanDesignInput_0, Math.Abs(double_0), 0.0, Math.Abs(double_1), Math.Abs(double_2)));
			sectionAsResult.As_flex = beamFlexureResult2.AsRequired;
		}
		if (!beamRebarConfig_0.AutoCheckCrack || !(Math.Abs(double_1) > 0.001))
		{
			sectionAsResult.As_crack = sectionAsResult.As_flex;
		}
		else
		{
			BeamDesignInput beamDesignInput_ = FR1jy2DBclw(beamSpanDesignInput_0, Math.Abs(double_0), 0.0, Math.Abs(double_1), Math.Abs(double_2));
			sectionAsResult.As_crack = BeamCrackCalculator.tjNjXSBWgV1(beamDesignInput_, sectionAsResult.As_flex, cover, cover);
		}
		sectionAsResult.As_min = 0.001 * width * num / 100.0;
		sectionAsResult.As_yc = Math.Max(Math.Max(sectionAsResult.As_flex, sectionAsResult.As_crack), sectionAsResult.As_min);
		if (sectionAsResult.As_crack <= sectionAsResult.As_flex + 0.01 || !(sectionAsResult.As_crack >= sectionAsResult.As_min))
		{
			if (sectionAsResult.As_min <= sectionAsResult.As_flex + 0.01 || !(sectionAsResult.As_min >= sectionAsResult.As_crack))
			{
				sectionAsResult.Note = $"Dieu kien UON quyet dinh (As_uon={sectionAsResult.As_flex:F2} cm2)";
			}
			else
			{
				sectionAsResult.Note = $"Ham luong toi thieu quyet dinh (As_min={sectionAsResult.As_min:F2} cm2)";
			}
		}
		else
		{
			sectionAsResult.CrackGoverns = true;
			sectionAsResult.Note = $"Dieu kien NUT quyet dinh (As_nut={sectionAsResult.As_crack:F2} > As_uon={sectionAsResult.As_flex:F2} cm2)";
		}
		return sectionAsResult;
	}

	private static void ubhjywmJcyD(BeamSpanDesignInput beamSpanDesignInput_0, BeamRebarConfig beamRebarConfig_0, SpanRebarResult spanRebarResult_0)
	{
		double width = beamSpanDesignInput_0.Width;
		string text = BeamRebarArranger.TKhjwy4WyQH(width, spanRebarResult_0.Section_Span.As_yc, beamRebarConfig_0);
		double asBottom_Provided = t8bjyfeU2fW(text);
		spanRebarResult_0.Bottom_CS = text;
		spanRebarResult_0.AsBottom_Provided = asBottom_Provided;
		spanRebarResult_0.Bottom_AddSpan = "";
		spanRebarResult_0.Top_Left = gLHjyQfk48Q(width, spanRebarResult_0.Section_SupLeft.As_yc, beamRebarConfig_0);
		spanRebarResult_0.AsTop_Left_Provided = t8bjyfeU2fW(spanRebarResult_0.Top_Left);
		spanRebarResult_0.Top_Right = gLHjyQfk48Q(width, spanRebarResult_0.Section_SupRight.As_yc, beamRebarConfig_0);
		spanRebarResult_0.AsTop_Right_Provided = t8bjyfeU2fW(spanRebarResult_0.Top_Right);
	}

	private static string gLHjyQfk48Q(double double_0, double double_1, BeamRebarConfig beamRebarConfig_0)
	{
		if (double_1 <= 0.01)
		{
			LongitudinalRebarRule longitudinalRebarRule2 = beamRebarConfig_0.cuJjSgQwqRd(double_0);
			int value = beamRebarConfig_0.AvailableLongRebars?.OrderBy((int x) => x).FirstOrDefault() ?? 12;
			return $"{longitudinalRebarRule2.CS_Count}d{value}";
		}
		return BeamRebarArranger.TKhjwy4WyQH(double_0, double_1, beamRebarConfig_0);
	}

	private static void FYFjy6hNDVX(IList<BeamSpanDesignInput> ilist_0, List<SpanRebarResult> list_0, BeamRebarConfig beamRebarConfig_0)
	{
		if (list_0.Count <= 1)
		{
			return;
		}
		int k1vBuNtM57n = 0;
		foreach (SpanRebarResult item2 in list_0)
		{
			int item = bkljyIqkcer(item2.Bottom_CS).Item2;
			if (item > k1vBuNtM57n)
			{
				k1vBuNtM57n = item;
			}
		}
		if (k1vBuNtM57n <= 0 || list_0.All((SpanRebarResult r) => bkljyIqkcer(r.Bottom_CS).Item2 == k1vBuNtM57n))
		{
			return;
		}
		for (int num = 0; num < list_0.Count; num++)
		{
			SpanRebarResult spanRebarResult = list_0[num];
			BeamSpanDesignInput beamSpanDesignInput = ilist_0[num];
			(int, int) tuple = bkljyIqkcer(spanRebarResult.Bottom_CS);
			var (num2, _) = tuple;
			if (tuple.Item2 != k1vBuNtM57n)
			{
				double num3 = (double)num2 * rmdjyyiXqS9(k1vBuNtM57n);
				spanRebarResult.Bottom_CS = $"{num2}d{k1vBuNtM57n}";
				spanRebarResult.AsBottom_Provided = num3;
				if (num3 >= spanRebarResult.Section_Span.As_yc - 0.01)
				{
					spanRebarResult.Bottom_AddSpan = "";
				}
				else
				{
					double double_ = spanRebarResult.Section_Span.As_yc - num3;
					string string_ = (spanRebarResult.Bottom_AddSpan = BeamRebarArranger.TKhjwy4WyQH(beamSpanDesignInput.Width, double_, beamRebarConfig_0));
					spanRebarResult.AsBottom_Provided = num3 + t8bjyfeU2fW(string_);
				}
				y3bjy0BcgxQ(beamSpanDesignInput, spanRebarResult);
			}
		}
	}

	private static void bvBjyr7DWlZ(BeamSpanDesignInput beamSpanDesignInput_0, BeamRebarConfig beamRebarConfig_0, SpanRebarResult spanRebarResult_0)
	{
		BeamRebarArranger.ihEFFOBcapKuAA1X8AH8 ihEFFOBcapKuAA1X8AH = BeamRebarArranger.u5bjwWiO0qa(beamSpanDesignInput_0.Width, beamSpanDesignInput_0.Height, beamSpanDesignInput_0.Q_left, beamRebarConfig_0, "Start");
		BeamRebarArranger.ihEFFOBcapKuAA1X8AH8 ihEFFOBcapKuAA1X8AH2 = BeamRebarArranger.u5bjwWiO0qa(beamSpanDesignInput_0.Width, beamSpanDesignInput_0.Height, beamSpanDesignInput_0.Q_right, beamRebarConfig_0, "End");
		spanRebarResult_0.Stirrup_Support = ((beamSpanDesignInput_0.Q_left < beamSpanDesignInput_0.Q_right) ? ihEFFOBcapKuAA1X8AH2 : ihEFFOBcapKuAA1X8AH).ToString();
		double double_ = Math.Abs(beamSpanDesignInput_0.Q_mid);
		spanRebarResult_0.Stirrup_Mid = BeamRebarArranger.u5bjwWiO0qa(beamSpanDesignInput_0.Width, beamSpanDesignInput_0.Height, double_, beamRebarConfig_0).ToString();
		spanRebarResult_0.ShearPass_Left = true;
		spanRebarResult_0.ShearPass_Mid = true;
		spanRebarResult_0.ShearPass_Right = true;
	}

	private static void Kn3jyX3RcF4(BeamSpanDesignInput beamSpanDesignInput_0, object object_1, SpanRebarResult spanRebarResult_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		var (num, num2) = bkljyIqkcer(spanRebarResult_0.Bottom_CS);
		if (num > 0 && num2 > 0)
		{
			var (flag2, text) = BeamRebarArranger.SL7jw80Zxk6(num, num2, beamSpanDesignInput_0.Width, beamSpanDesignInput_0.Cover);
			if (!flag2)
			{
				flag = false;
				stringBuilder.AppendLine("Thep duoi: " + text);
			}
		}
		var (num3, num4) = bkljyIqkcer(spanRebarResult_0.Top_Left);
		if (num3 > 0 && num4 > 0)
		{
			var (flag3, text2) = BeamRebarArranger.SL7jw80Zxk6(num3, num4, beamSpanDesignInput_0.Width, beamSpanDesignInput_0.Cover);
			if (!flag3)
			{
				flag = false;
				stringBuilder.AppendLine("Thep tren goi trai: " + text2);
			}
		}
		var (num5, num6) = bkljyIqkcer(spanRebarResult_0.Top_Right);
		if (num5 > 0 && num6 > 0)
		{
			var (flag4, text3) = BeamRebarArranger.SL7jw80Zxk6(num5, num6, beamSpanDesignInput_0.Width, beamSpanDesignInput_0.Cover);
			if (!flag4)
			{
				flag = false;
				stringBuilder.AppendLine("Thep tren goi phai: " + text3);
			}
		}
		double num7 = beamSpanDesignInput_0.Height - beamSpanDesignInput_0.Cover;
		if (!(beamSpanDesignInput_0.Width <= 0.0) && num7 > 0.0 && spanRebarResult_0.AsBottom_Provided > 0.0)
		{
			double num8 = spanRebarResult_0.AsBottom_Provided * 100.0 / (beamSpanDesignInput_0.Width * num7) * 100.0;
			if (num8 > 3.0)
			{
				flag = false;
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(70, 1, stringBuilder2);
				handler.AppendLiteral("Ham luong thep duoi mu = ");
				handler.AppendFormatted(num8, "F2");
				handler.AppendLiteral("% > 3% (gioi han toi da). Can tang tiet dien.");
				stringBuilder2.AppendLine(ref handler);
			}
		}
		spanRebarResult_0.IsConstructable = flag;
		spanRebarResult_0.ConstructabilityNote = ((!flag) ? stringBuilder.ToString().Trim() : "OK");
	}

	private static void y3bjy0BcgxQ(BeamSpanDesignInput beamSpanDesignInput_0, SpanRebarResult spanRebarResult_0)
	{
		double num = 0.01;
		spanRebarResult_0.FlexPass_Span = spanRebarResult_0.AsBottom_Provided >= spanRebarResult_0.Section_Span.As_yc - num;
		spanRebarResult_0.FlexPass_SupLeft = spanRebarResult_0.AsTop_Left_Provided >= spanRebarResult_0.Section_SupLeft.As_yc - num;
		spanRebarResult_0.FlexPass_SupRight = spanRebarResult_0.AsTop_Right_Provided >= spanRebarResult_0.Section_SupRight.As_yc - num;
		CrackCheckResult crackCheckResult = BeamCrackCalculator.Calculate(FR1jy2DBclw(beamSpanDesignInput_0, beamSpanDesignInput_0.M_span, 0.0, beamSpanDesignInput_0.M_ser_span, beamSpanDesignInput_0.M_dh_span), spanRebarResult_0.AsBottom_Provided, 0.0, beamSpanDesignInput_0.Cover, beamSpanDesignInput_0.Cover);
		spanRebarResult_0.CrackPass_Span = crackCheckResult.IsPass;
		CrackCheckResult crackCheckResult2 = BeamCrackCalculator.Calculate(FR1jy2DBclw(beamSpanDesignInput_0, beamSpanDesignInput_0.M_supLeft, 0.0, beamSpanDesignInput_0.M_ser_supLeft, beamSpanDesignInput_0.M_dh_supLeft), spanRebarResult_0.AsTop_Left_Provided, 0.0, beamSpanDesignInput_0.Cover, beamSpanDesignInput_0.Cover);
		spanRebarResult_0.CrackPass_SupLeft = crackCheckResult2.IsPass;
		BeamDesignInput beamDesignInput = FR1jy2DBclw(beamSpanDesignInput_0, beamSpanDesignInput_0.M_supLeft, beamSpanDesignInput_0.Q_left, beamSpanDesignInput_0.M_ser_supLeft, beamSpanDesignInput_0.M_dh_supLeft);
		beamDesignInput.Location = "Start";
		beamDesignInput.StirrupSpacing = GbfjySh3Ast(spanRebarResult_0.Stirrup_Support);
		beamDesignInput.StirrupLegs = qqCjy8RcI0I(spanRebarResult_0.Stirrup_Support);
		beamDesignInput.StirrupDiameter = PrbjyWMoLr7(spanRebarResult_0.Stirrup_Support);
		BeamShearResult beamShearResult = BeamShearCalculator.Calculate(beamDesignInput);
		spanRebarResult_0.ShearPass_Left = beamShearResult.IsPass;
		BeamDesignInput beamDesignInput2 = FR1jy2DBclw(beamSpanDesignInput_0, beamSpanDesignInput_0.M_span, beamSpanDesignInput_0.Q_mid, beamSpanDesignInput_0.M_ser_span, beamSpanDesignInput_0.M_dh_span);
		beamDesignInput2.Location = "Mid";
		beamDesignInput2.StirrupSpacing = GbfjySh3Ast(spanRebarResult_0.Stirrup_Mid);
		beamDesignInput2.StirrupLegs = qqCjy8RcI0I(spanRebarResult_0.Stirrup_Mid);
		beamDesignInput2.StirrupDiameter = PrbjyWMoLr7(spanRebarResult_0.Stirrup_Mid);
		BeamShearResult beamShearResult2 = BeamShearCalculator.Calculate(beamDesignInput2);
		spanRebarResult_0.ShearPass_Mid = beamShearResult2.IsPass;
		BeamDesignInput beamDesignInput3 = FR1jy2DBclw(beamSpanDesignInput_0, beamSpanDesignInput_0.M_supRight, beamSpanDesignInput_0.Q_right, beamSpanDesignInput_0.M_ser_supRight, beamSpanDesignInput_0.M_dh_supRight);
		beamDesignInput3.Location = "End";
		beamDesignInput3.StirrupSpacing = GbfjySh3Ast(spanRebarResult_0.Stirrup_Support);
		beamDesignInput3.StirrupLegs = qqCjy8RcI0I(spanRebarResult_0.Stirrup_Support);
		beamDesignInput3.StirrupDiameter = PrbjyWMoLr7(spanRebarResult_0.Stirrup_Support);
		BeamShearResult beamShearResult3 = BeamShearCalculator.Calculate(beamDesignInput3);
		spanRebarResult_0.ShearPass_Right = beamShearResult3.IsPass;
	}

	private static BeamDesignInput FR1jy2DBclw(BeamSpanDesignInput beamSpanDesignInput_0, double double_0, double double_1, double double_2, double double_3)
	{
		return new BeamDesignInput
		{
			Width = beamSpanDesignInput_0.Width,
			Height = beamSpanDesignInput_0.Height,
			Cover = beamSpanDesignInput_0.Cover,
			ConcreteGrade = beamSpanDesignInput_0.ConcreteGrade,
			LongitudinalRebarGrade = beamSpanDesignInput_0.LongitudinalRebarGrade,
			StirrupRebarGrade = beamSpanDesignInput_0.StirrupRebarGrade,
			MomentM = Math.Abs(double_0),
			ShearQ = Math.Abs(double_1),
			MomentServiceS = Math.Abs(double_2),
			MomentServiceL = Math.Abs(double_3),
			CrackLimitShort = beamSpanDesignInput_0.CrackLimitShort,
			CrackLimitLong = beamSpanDesignInput_0.CrackLimitLong,
			AnalysisMode = beamSpanDesignInput_0.AnalysisMode,
			SpanLength = beamSpanDesignInput_0.SpanLength,
			BoundaryCondition = BeamBoundaryCondition.ContinuousBeam
		};
	}

	private static double t8bjyfeU2fW(string string_0)
	{
		if (string.IsNullOrEmpty(string_0) || string_0 == "OverLimit")
		{
			return 0.0;
		}
		double num = 0.0;
		string[] array = string_0.Split('+');
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			int num2 = text.IndexOf('d');
			if (num2 >= 0 && int.TryParse(text.Substring(0, num2).Trim(), out var result) && int.TryParse(text.Substring(num2 + 1).Trim(), out var result2))
			{
				num += (double)result * rmdjyyiXqS9(result2);
			}
		}
		return num;
	}

	private static (int, int) bkljyIqkcer(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			string text = string_0.Split('+')[0].Trim();
			int num = text.IndexOf('d');
			if (num >= 0)
			{
				if (int.TryParse(text.Substring(0, num).Trim(), out var result))
				{
					if (int.TryParse(text.Substring(num + 1).Trim(), out var result2))
					{
						return (result, result2);
					}
					return (0, 0);
				}
				return (0, 0);
			}
			return (0, 0);
		}
		return (0, 0);
	}

	private static double rmdjyyiXqS9(int int_0)
	{
		return Math.PI * (double)int_0 * (double)int_0 / 4.0 / 100.0;
	}

	internal static double GbfjySh3Ast(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			int num = string_0.IndexOf('a');
			if (num >= 0)
			{
				string text = string_0.Substring(num + 1);
				int num2 = text.IndexOf(' ');
				if (double.TryParse((num2 <= 0) ? text : text.Substring(0, num2), out var result))
				{
					return result;
				}
				return 150.0;
			}
			return 150.0;
		}
		return 150.0;
	}

	internal static int PrbjyWMoLr7(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return 8;
		}
		int num = string_0.IndexOf('d');
		int num2 = string_0.IndexOf('a');
		if (num < 0 || num2 <= num)
		{
			return 8;
		}
		if (!int.TryParse(string_0.Substring(num + 1, num2 - num - 1), out var result))
		{
			return 8;
		}
		return result;
	}

	internal static int qqCjy8RcI0I(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return 2;
		}
		int num = string_0.IndexOf('(');
		if (num < 0)
		{
			return 2;
		}
		if (int.TryParse(string_0.Substring(num + 1).Substring(0, 1), out var result))
		{
			return result;
		}
		return 2;
	}

	public static MultiSpanDesignResult sfpjy5ORPiu(List<BeamBatchItem> list_0, List<string> list_1)
	{
		MultiSpanDesignResult multiSpanDesignResult = new MultiSpanDesignResult();
		List<List<string>> list = BeamDesignToRevitMapper.hC5j24mFAQZ(list_0);
		for (int i = 0; i < list_1.Count; i++)
		{
			HashSet<string> oVDBumZDPEV = new HashSet<string>();
			foreach (List<string> item in list)
			{
				if (i < item.Count)
				{
					oVDBumZDPEV.Add(item[i]);
				}
			}
			if (i < list_1.Count && !oVDBumZDPEV.Contains(list_1[i]))
			{
				oVDBumZDPEV.Add(list_1[i]);
			}
			List<BeamBatchItem> source = list_0.Where((BeamBatchItem b) => oVDBumZDPEV.Contains(b.EtabsName)).ToList();
			List<BeamBatchItem> source2 = source.Where((BeamBatchItem b) => b.Location == "Start").ToList();
			List<BeamBatchItem> source3 = source.Where((BeamBatchItem b) => b.Location == "Mid").ToList();
			List<BeamBatchItem> source4 = source.Where((BeamBatchItem b) => b.Location == "End").ToList();
			BeamBatchItem beamBatchItem = source2.OrderByDescending((BeamBatchItem b) => BeamBatchItem.ParseRebarArea(b.RebarProvidedTop)).FirstOrDefault();
			BeamBatchItem beamBatchItem2 = source3.OrderByDescending((BeamBatchItem b) => BeamBatchItem.ParseRebarArea(b.RebarProvidedBot)).FirstOrDefault();
			BeamBatchItem beamBatchItem3 = source4.OrderByDescending((BeamBatchItem b) => BeamBatchItem.ParseRebarArea(b.RebarProvidedTop)).FirstOrDefault();
			BeamBatchItem beamBatchItem4 = beamBatchItem2 ?? beamBatchItem ?? beamBatchItem3 ?? source.FirstOrDefault();
			if (beamBatchItem4 == null)
			{
				continue;
			}
			SpanRebarResult spanRebarResult = new SpanRebarResult
			{
				SpanIndex = i + 1
			};
			spanRebarResult.SpanLength = beamBatchItem4.SpanLength;
			bool isConsole = false;
			if (!(beamBatchItem4.SpanLength > 2500.0))
			{
				double num = beamBatchItem?.MomentTop ?? 0.0;
				double num2 = beamBatchItem3?.MomentTop ?? 0.0;
				if (list_1.Count != 1)
				{
					if (i != 0)
					{
						if (i == list_1.Count - 1 && num2 < 1.0 && num > 5.0)
						{
							isConsole = true;
						}
					}
					else if (num < 1.0 && num2 > 5.0)
					{
						isConsole = true;
					}
				}
				else if ((!(num >= 1.0) && num2 > 5.0) || (num2 < 1.0 && num > 5.0))
				{
					isConsole = true;
				}
			}
			spanRebarResult.IsConsole = isConsole;
			object obj;
			if (beamBatchItem != null)
			{
				obj = beamBatchItem.RebarProvidedTop;
				if (obj != null)
				{
					goto IL_0297;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_0297;
			IL_036a:
			object obj2;
			spanRebarResult.Stirrup_Mid = (string)obj2;
			spanRebarResult.Section_Span = new SectionAsResult
			{
				As_yc = 0.0
			};
			spanRebarResult.Section_SupLeft = new SectionAsResult
			{
				As_yc = 0.0
			};
			spanRebarResult.Section_SupRight = new SectionAsResult
			{
				As_yc = 0.0
			};
			spanRebarResult.FlexPass_Span = true;
			spanRebarResult.FlexPass_SupLeft = true;
			spanRebarResult.FlexPass_SupRight = true;
			spanRebarResult.ShearPass_Left = true;
			spanRebarResult.ShearPass_Mid = true;
			spanRebarResult.ShearPass_Right = true;
			spanRebarResult.CrackPass_Span = true;
			spanRebarResult.CrackPass_SupLeft = true;
			multiSpanDesignResult.SpanResults.Add(spanRebarResult);
			continue;
			IL_0297:
			spanRebarResult.Top_Left = (string)obj;
			object obj3;
			if (beamBatchItem3 != null)
			{
				obj3 = beamBatchItem3.RebarProvidedTop;
				if (obj3 != null)
				{
					goto IL_02b2;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = "";
			goto IL_02b2;
			IL_034f:
			object obj4;
			spanRebarResult.Stirrup_Support = (string)obj4;
			if (beamBatchItem2 != null)
			{
				obj2 = beamBatchItem2.StirrupProvided;
				if (obj2 != null)
				{
					goto IL_036a;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "";
			goto IL_036a;
			IL_02b2:
			spanRebarResult.Top_Right = (string)obj3;
			object obj5;
			if (beamBatchItem2 != null)
			{
				obj5 = beamBatchItem2.RebarProvidedBot;
				if (obj5 != null)
				{
					goto IL_02cb;
				}
			}
			else
			{
				obj5 = null;
			}
			obj5 = "";
			goto IL_02cb;
			IL_02cb:
			string text = (string)obj5;
			string text2 = text;
			string text3 = "";
			int num3 = text.IndexOf('+');
			if (num3 >= 0)
			{
				text2 = text.Substring(0, num3).Trim();
				text3 = text.Substring(num3 + 1).Trim();
			}
			spanRebarResult.Bottom_CS = text2;
			spanRebarResult.Bottom_AddSpan = text3;
			spanRebarResult.AsBottom_Provided = BeamBatchItem.ParseRebarArea(text2) + BeamBatchItem.ParseRebarArea(text3);
			spanRebarResult.AsTop_Left_Provided = BeamBatchItem.ParseRebarArea(spanRebarResult.Top_Left);
			spanRebarResult.AsTop_Right_Provided = BeamBatchItem.ParseRebarArea(spanRebarResult.Top_Right);
			if (beamBatchItem != null)
			{
				obj4 = beamBatchItem.StirrupProvided;
				if (obj4 != null)
				{
					goto IL_034f;
				}
			}
			else
			{
				obj4 = null;
			}
			if (beamBatchItem3 != null)
			{
				obj4 = beamBatchItem3.StirrupProvided;
				if (obj4 != null)
				{
					goto IL_034f;
				}
			}
			else
			{
				obj4 = null;
			}
			obj4 = "";
			goto IL_034f;
		}
		multiSpanDesignResult.IsAllSpansPass = true;
		multiSpanDesignResult.SummaryNote = $"Da dong bo {multiSpanDesignResult.SpanResults.Count} nhip tu UI.";
		return multiSpanDesignResult;
	}

	internal static bool vLL1H865juruipUfyi1T()
	{
		return sWb1gY65mqyhp2hoL3WK == null;
	}
}
