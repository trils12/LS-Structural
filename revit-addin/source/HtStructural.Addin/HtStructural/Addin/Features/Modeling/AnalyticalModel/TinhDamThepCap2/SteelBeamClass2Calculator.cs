using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepCap2;

public static class SteelBeamClass2Calculator
{
	private static readonly double[] XGaxE50vehN;

	private static readonly double[] i1BxEukQDTR;

	private static readonly double[,] TbMxE1EHl06;

	internal static object SMtbBE63MFfstXX7eoZG;

	public static SteelBeamClass2CheckResult Calculate(SteelBeamClass2Input input)
	{
		Validate(input);
		SteelBeamClass2SectionProperties steelBeamClass2SectionProperties2 = bRDxE6h8NdC(input);
		double num = input.FyMpa / input.GammaM;
		double num2 = 0.58 * num;
		double num3 = num * input.GammaC;
		double num4 = steelBeamClass2SectionProperties2.HefMm * input.WebThicknessMm;
		double num5 = input.FlangeWidthMm * input.FlangeThicknessMm;
		double num6 = Math.Abs(input.ShearForceKn) * 1000.0 / num4;
		double num7 = Math.Abs(input.MinorShearForceKn) * 1000.0 / (2.0 * num5);
		double num8 = num6 / num2;
		double num9 = PeJxErTmqMf(num5 / num4);
		bool num10 = !(num8 > 0.900000001) && num7 / num2 <= 0.500000001;
		bool flag = input.FyMpa <= 440.0;
		double num11 = ((num10 && !input.IsPureBending) ? d3IxEXOIXrI(num8, num5 / num4) : 1.0);
		double num12 = ((!input.IsPureBending) ? num9 : (0.5 * (1.0 + num9)));
		double num13 = ((!input.IsPureBending) ? 1.47 : 1.2349999999999999);
		bool num14 = num10 & flag;
		bool flag2 = num14;
		double num15 = (num14 ? (num11 * num12) : 1.0);
		SteelBeamClass2CheckResult steelBeamClass2CheckResult2 = new SteelBeamClass2CheckResult
		{
			Section = steelBeamClass2SectionProperties2,
			FydMpa = num,
			FvdMpa = num2,
			AlphaF = num5 / num4,
			Cx = num9,
			Beta = num11,
			CxTau = num15,
			LambdaW = steelBeamClass2SectionProperties2.HefMm / input.WebThicknessMm * Math.Sqrt(num / input.ElasticModulusMpa),
			LambdaF = (input.FlangeWidthMm - input.WebThicknessMm) / (2.0 * input.FlangeThicknessMm) * Math.Sqrt(num / input.ElasticModulusMpa)
		};
		List<string> list = new List<string>();
		if (!num10)
		{
			list.Add("Ngoài giới hạn cắt của 8.2.3; ứng suất uốn dưới đây chỉ là kiểm tra đàn hồi bổ sung.");
		}
		if (!flag)
		{
			list.Add("fy > 440 MPa: ngoài phạm vi tính dẻo 8.2.3.");
		}
		if (!input.SingleSpanConditionsVerified)
		{
			list.Add("Chưa xác nhận dầm không liên tục và điều kiện áp dụng 8.2.3.");
		}
		if (!(Math.Abs(input.AxialForceKn) <= 1E-09))
		{
			list.Add("Có lực dọc: cần kiểm tra Điều 9; cộng |N|/A không thay thế kiểm tra nén/kéo uốn.");
		}
		if (!(Math.Abs(input.TorsionKnm) <= 1E-09))
		{
			list.Add("Có mô men xoắn T (kNm), cần kiểm tra xoắn riêng; T không phải bi mô men B (kNm²).");
		}
		if (input.HasLocalStress)
		{
			list.Add("Có ứng suất cục bộ: ngoài phạm vi kiểm tra bản bụng 8.5.8 đang hỗ trợ.");
		}
		if (input.IsPureBending && (!(Math.Abs(input.ShearForceKn) <= 1E-09) || Math.Abs(input.MinorShearForceKn) > 1E-09))
		{
			list.Add("Đã chọn uốn thuần túy nhưng lực cắt khác 0; cần xác nhận lại sơ đồ tải.");
		}
		if (!(Math.Abs(input.MinorMomentKnm) <= 1E-09) || Math.Abs(input.BimomentKnm2) > 1E-09)
		{
			list.Add("Kiểm tra cục bộ hiện chỉ xét uốn Mx; My/B cần kiểm tra cục bộ bổ sung.");
		}
		if (!(Math.Abs(input.BimomentKnm2) <= 1E-09) && Math.Abs(input.MinorMomentKnm) > 1E-09)
		{
			list.Add("Tổ hợp đồng thời My và B cần kiểm tra bổ sung phạm vi công thức (50)/(52).");
		}
		steelBeamClass2CheckResult2.Warnings.AddRange(list);
		double num16 = Math.Abs(input.MajorMomentKnm) * 1000000.0;
		double num17 = Math.Abs(input.MinorMomentKnm) * 1000000.0;
		double num18 = Math.Abs(input.BimomentKnm2) * 1000000000.0;
		double num19 = (flag2 ? rkWxE0OCOFq(num16 / (num9 * steelBeamClass2SectionProperties2.WxMm3 * num3)) : 1.0);
		double demand = num16 / (num15 * steelBeamClass2SectionProperties2.WxMm3) + num17 / (((!flag2) ? 1.0 : num13) * steelBeamClass2SectionProperties2.WyMm3) + num18 / (num19 * steelBeamClass2SectionProperties2.WarpingModulusMm4) + Math.Abs(input.AxialForceKn) * 1000.0 / steelBeamClass2SectionProperties2.AreaMm2;
		SteelBeamClass2CheckItem steelBeamClass2CheckItem = Check("1.1", "Độ bền uốn", "MPa", "8.2.3, CT (49)–(52)", "σ = |Mx|/(β·cx·Wx) + |My|/(cy·Wy) + |B|/(cω·Wω) + |N|/A", demand, num3, $"τx = V/Aw = {num6:F3} MPa; β = {num11:F4}; cx dùng = {num15:F4}; cy = {(flag2 ? num13 : 1.0):F4}; cω = {num19:F4}. " + (flag2 ? "" : "Đang dùng đàn hồi, chưa đủ điều kiện kết luận cấp 2."));
		if (!flag2 && steelBeamClass2CheckItem.State == SteelBeamCheckState.Pass)
		{
			steelBeamClass2CheckItem.State = SteelBeamCheckState.Review;
		}
		steelBeamClass2CheckResult2.Checks.Add(steelBeamClass2CheckItem);
		steelBeamClass2CheckResult2.Checks.Add(Check("1.2", "Độ bền chịu cắt", "—", "8.2.3, CT (53)/(54)", "η = max(|Vx|/Aw, |Vy|/(2Af))/(fv·γc)", Math.Max(num6, num7) / (num2 * input.GammaC), 1.0, "Cắt trung bình; miền tính dẻo còn yêu cầu τx ≤ 0.9fv và τy ≤ 0.5fv."));
		steelBeamClass2CheckResult2.Checks.Add(flag2 ? Review("1.3", "Ứng suất tương đương đàn hồi", "8.2.1 / 8.2.3", "Đang kiểm tra dẻo theo 8.2.3; không dùng giới hạn ứng suất đàn hồi để phủ định sức chịu uốn dẻo.", SteelBeamCheckState.NotRequired) : AQ6xEyssk5h(input, steelBeamClass2SectionProperties2, num3));
		steelBeamClass2CheckResult2.Checks.Add(RRgxEIg0GZQ(input, steelBeamClass2SectionProperties2, steelBeamClass2CheckResult2, num3));
		bool num20 = !(num8 > 0.900000001) && steelBeamClass2CheckResult2.LambdaW <= 5.5 && !input.HasLocalStress;
		double double_ = num16 / (num3 * steelBeamClass2SectionProperties2.HefMm * steelBeamClass2SectionProperties2.HefMm * input.WebThicknessMm) - steelBeamClass2CheckResult2.AlphaF;
		double num21 = (steelBeamClass2CheckResult2.LambdaUw = ((!num20) ? 2.2 : XK2xEfo5vhA(Math.Min(0.9, num8), double_)));
		steelBeamClass2CheckResult2.LambdaUfPlastic = 0.17 + 0.06 * Math.Max(2.2, Math.Min(5.5, num21));
		SteelBeamClass2CheckItem steelBeamClass2CheckItem2 = Check("3.1", "Ổn định cánh nén cấp 2", "—", "8.5.19, CT (98)", "λf = bef/tf·√(fyd/E); λuf = 0.17 + 0.06·λuw", steelBeamClass2CheckResult2.LambdaF, steelBeamClass2CheckResult2.LambdaUfPlastic, $"λuw = {num21:F4} từ điều kiện bản bụng (85), giới hạn trong 2.2–5.5.");
		if (!num20)
		{
			steelBeamClass2CheckItem2.State = SteelBeamCheckState.Review;
			steelBeamClass2CheckItem2.Ratio = null;
			steelBeamClass2CheckItem2.Note = "Chưa xác định λuw trong phạm vi Bảng 19; cần kiểm tra riêng, không suy diễn giới hạn cánh.";
		}
		steelBeamClass2CheckResult2.Checks.Add(steelBeamClass2CheckItem2);
		if (num20)
		{
			double num23 = ncexE25OGMu(Math.Max(2.2, steelBeamClass2CheckResult2.LambdaW), Math.Min(0.9, num8));
			double num24 = num3 * steelBeamClass2SectionProperties2.HefMm * steelBeamClass2SectionProperties2.HefMm * input.WebThicknessMm * (steelBeamClass2CheckResult2.AlphaF + num23);
			SteelBeamClass2CheckItem steelBeamClass2CheckItem3 = Check("3.2", "Ổn định bản bụng cấp 2", "kNm", "8.5.8, CT (85), Bảng 19; 8.5.9", "M ≤ fyd·γc·hef²·tw·(αf + α)", num16 / 1000000.0, num24 / 1000000.0, $"λw = {steelBeamClass2CheckResult2.LambdaW:F4}; τx/fv = {num8:F4}; α = {num23:F5}. Vùng tính dẻo cần sườn ngang với mọi λw.");
			if (!input.WebStiffenerRequirementsVerified && steelBeamClass2CheckItem3.State == SteelBeamCheckState.Pass)
			{
				steelBeamClass2CheckItem3.State = SteelBeamCheckState.Review;
			}
			if (!input.WebStiffenerRequirementsVerified)
			{
				steelBeamClass2CheckItem3.Note += " Chưa xác nhận kích thước, khoảng cách và cấu tạo sườn theo 8.5.9.";
			}
			steelBeamClass2CheckResult2.Checks.Add(steelBeamClass2CheckItem3);
		}
		else
		{
			steelBeamClass2CheckResult2.Checks.Add(Review("3.2", "Ổn định bản bụng cấp 2", "8.5.8 / Phụ lục K", "Ngoài miền Bảng 19 hoặc có σloc; cần kiểm toán riêng."));
		}
		if (input.ServiceUniformLoadKnM == 0.0 || !input.SingleSpanConditionsVerified)
		{
			steelBeamClass2CheckResult2.Checks.Add(Review("4.1", "Độ võng (SLS)", "TCVN 2737:2023", "Chưa nhập qs hoặc chưa xác nhận dầm đơn giản chịu tải đều.", SteelBeamCheckState.NotChecked));
		}
		else
		{
			double num25 = input.SpanM * 1000.0;
			steelBeamClass2CheckResult2.Checks.Add(Check("4.1", "Độ võng (SLS)", "mm", "TCVN 2737:2023", "f = 5qsL⁴/(384EIx) ≤ L/n", 5.0 * input.ServiceUniformLoadKnM * Math.Pow(num25, 4.0) / (384.0 * input.ElasticModulusMpa * steelBeamClass2SectionProperties2.IxMm4), num25 / input.DeflectionLimitRatio, "Chỉ dầm đơn giản chịu tải phân bố đều; L/n do người thiết kế xác định."));
		}
		steelBeamClass2CheckResult2.IsPass = !steelBeamClass2CheckResult2.Checks.Any((SteelBeamClass2CheckItem c) => c.State == SteelBeamCheckState.Fail);
		steelBeamClass2CheckResult2.IsComplete = list.Count == 0 && !steelBeamClass2CheckResult2.Checks.Any((SteelBeamClass2CheckItem c) => c.State == SteelBeamCheckState.Review || c.State == SteelBeamCheckState.NotChecked);
		AHnxE8ubHFO(input, steelBeamClass2CheckResult2);
		return steelBeamClass2CheckResult2;
	}

	public static SteelBeamClass2SectionProperties bRDxE6h8NdC(SteelBeamClass2Input steelBeamClass2Input_0)
	{
		Validate(steelBeamClass2Input_0);
		double heightMm = steelBeamClass2Input_0.HeightMm;
		double flangeWidthMm = steelBeamClass2Input_0.FlangeWidthMm;
		double webThicknessMm = steelBeamClass2Input_0.WebThicknessMm;
		double flangeThicknessMm = steelBeamClass2Input_0.FlangeThicknessMm;
		double num = heightMm - 2.0 * flangeThicknessMm;
		double num2 = heightMm - flangeThicknessMm;
		double num3 = (flangeWidthMm * heightMm * heightMm * heightMm - (flangeWidthMm - webThicknessMm) * num * num * num) / 12.0;
		double num4 = (2.0 * flangeThicknessMm * flangeWidthMm * flangeWidthMm * flangeWidthMm + num * webThicknessMm * webThicknessMm * webThicknessMm) / 12.0;
		double num5 = flangeThicknessMm * Math.Pow(flangeWidthMm, 3.0) * num2 * num2 / 24.0;
		return new SteelBeamClass2SectionProperties
		{
			WebHeightMm = num,
			HefMm = num,
			HmMm = num2,
			AreaMm2 = 2.0 * flangeWidthMm * flangeThicknessMm + num * webThicknessMm,
			IxMm4 = num3,
			IyMm4 = num4,
			WxMm3 = 2.0 * num3 / heightMm,
			WyMm3 = 2.0 * num4 / flangeWidthMm,
			FirstMomentAtNeutralAxisMm3 = flangeWidthMm * flangeThicknessMm * num2 / 2.0 + webThicknessMm * num * num / 8.0,
			TorsionConstantMm4 = (2.0 * flangeWidthMm * Math.Pow(flangeThicknessMm, 3.0) + num * Math.Pow(webThicknessMm, 3.0)) / 3.0,
			WarpingConstantMm6 = num5,
			WarpingModulusMm4 = num5 / (flangeWidthMm * num2 / 4.0)
		};
	}

	public static double PeJxErTmqMf(double double_3)
	{
		return Linear(new double[4] { 0.25, 0.5, 1.0, 2.0 }, new double[4] { 1.19, 1.12, 1.07, 1.04 }, double_3);
	}

	public static double d3IxEXOIXrI(double double_3, double double_4)
	{
		if (!VCExESEE5pJ(double_3) || !VCExESEE5pJ(double_4) || double_3 < 0.0 || double_3 > 0.900000001 || !(double_4 > 0.0))
		{
			throw new ArgumentException("Ngoài miền tính β theo (51).");
		}
		if (!(double_3 > 0.5))
		{
			return 1.0;
		}
		return 1.0 - 0.2 / (0.25 + double_4) * Math.Pow(double_3, 4.0);
	}

	public static double rkWxE0OCOFq(double double_3)
	{
		return Linear(new double[11]
		{
			0.0, 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9,
			0.99
		}, new double[11]
		{
			1.47, 1.636, 1.845, 2.054, 2.263, 2.472, 2.681, 2.89, 3.099, 3.308,
			3.496
		}, double_3);
	}

	public static double ncexE25OGMu(double double_3, double double_4)
	{
		if (!VCExESEE5pJ(double_3) || !VCExESEE5pJ(double_4) || double_3 < 2.2 || double_3 > 5.5 || double_4 < 0.0 || !(double_4 <= 0.9))
		{
			throw new ArgumentException("Ngoài miền nội suy Bảng 19.");
		}
		double[] array = new double[i1BxEukQDTR.Length];
		for (int i = 0; i < array.Length; i++)
		{
			double[] array2 = new double[XGaxE50vehN.Length];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TbMxE1EHl06[i, j];
			}
			array[i] = Linear(XGaxE50vehN, array2, double_3);
		}
		return Linear(i1BxEukQDTR, array, double_4);
	}

	private static double XK2xEfo5vhA(double double_3, double double_4)
	{
		if (double_4 > ncexE25OGMu(5.5, double_3))
		{
			if (double_4 < ncexE25OGMu(2.2, double_3))
			{
				double num = 2.2;
				double num2 = 5.5;
				for (int i = 0; i < 60; i++)
				{
					double num3 = (num + num2) / 2.0;
					if (ncexE25OGMu(num3, double_3) < double_4)
					{
						num2 = num3;
					}
					else
					{
						num = num3;
					}
				}
				return num;
			}
			return 2.2;
		}
		return 5.5;
	}

	private static double Linear(object xs, object ys, double x)
	{
		if (x > ((double[])xs)[0])
		{
			for (int i = 1; i < ((Array)xs).Length; i++)
			{
				if (!(x > ((double[])xs)[i]))
				{
					return ((double[])ys)[i - 1] + (((double[])ys)[i] - ((double[])ys)[i - 1]) * (x - ((double[])xs)[i - 1]) / (((double[])xs)[i] - ((double[])xs)[i - 1]);
				}
			}
			return ((double[])ys)[^1];
		}
		return ((double[])ys)[0];
	}

	private static SteelBeamClass2CheckItem RRgxEIg0GZQ(SteelBeamClass2Input steelBeamClass2Input_0, SteelBeamClass2SectionProperties steelBeamClass2SectionProperties_0, SteelBeamClass2CheckResult steelBeamClass2CheckResult_0, double double_3)
	{
		steelBeamClass2CheckResult_0.C1x = Math.Max(1.0, Math.Min(steelBeamClass2CheckResult_0.Cx, Math.Max(Math.Abs(steelBeamClass2Input_0.MajorMomentKnm) * 1000000.0 / (steelBeamClass2SectionProperties_0.WxMm3 * double_3), steelBeamClass2CheckResult_0.Beta * steelBeamClass2CheckResult_0.Cx)));
		steelBeamClass2CheckResult_0.Delta = 1.0 - 0.6 * (steelBeamClass2CheckResult_0.C1x - 1.0) / (steelBeamClass2CheckResult_0.Cx - 1.0);
		if (!steelBeamClass2Input_0.ContinuousCompressionFlangeRestraint)
		{
			if (!(Math.Abs(steelBeamClass2Input_0.MinorMomentKnm) <= 1E-09) || Math.Abs(steelBeamClass2Input_0.BimomentKnm2) > 1E-09 || Math.Abs(steelBeamClass2Input_0.AxialForceKn) > 1E-09 || !(Math.Abs(steelBeamClass2Input_0.TorsionKnm) <= 1E-09))
			{
				return Review("2.1", "Ổn định tổng thể cấp 2", "8.4.6", "Ngoài trường hợp uốn một phương đang hỗ trợ; cần kiểm tra ổn định với My/B/N/T.");
			}
			double num = steelBeamClass2SectionProperties_0.HmMm / steelBeamClass2Input_0.FlangeWidthMm;
			double num2 = steelBeamClass2Input_0.FlangeWidthMm / steelBeamClass2Input_0.FlangeThicknessMm;
			if (!(num < 1.0) && !(num > 6.0) && !(num2 > 35.0))
			{
				num2 = Math.Max(15.0, num2);
				double num3 = 1.0 / num;
				double num4;
				if (steelBeamClass2Input_0.LoadPosition == SteelBeamLoadPosition.BottomFlange)
				{
					num4 = 0.57 + 0.0032 * num2 + (0.92 - 0.02 * num2) * num3;
				}
				else
				{
					num4 = ((steelBeamClass2Input_0.LoadPosition != SteelBeamLoadPosition.BetweenBracesOrPureBending) ? (0.35 + 0.0032 * num2 + (0.76 - 0.02 * num2) * num3) : (0.41 + 0.0032 * num2 + (0.73 - 0.016 * num2) * num3));
				}
				steelBeamClass2CheckResult_0.LambdaB = steelBeamClass2Input_0.EffectiveLengthM * 1000.0 / steelBeamClass2Input_0.FlangeWidthMm * Math.Sqrt(steelBeamClass2CheckResult_0.FydMpa / steelBeamClass2Input_0.ElasticModulusMpa);
				steelBeamClass2CheckResult_0.LambdaUb = steelBeamClass2CheckResult_0.Delta * num4;
				SteelBeamClass2CheckItem steelBeamClass2CheckItem = Check("2.1", "Ổn định tổng thể cấp 2", "—", "8.4.6, CT (75)/(76), Bảng 12", "λb ≤ δ·λub; δ = 1 - 0.6(c1x-1)/(cx-1)", steelBeamClass2CheckResult_0.LambdaB, steelBeamClass2CheckResult_0.LambdaUb, $"c1x = {steelBeamClass2CheckResult_0.C1x:F4}; δ = {steelBeamClass2CheckResult_0.Delta:F4}; λub trước hiệu chỉnh = {num4:F4}. Không dùng φb,plastic = c1x·φb.");
				if (steelBeamClass2CheckItem.State == SteelBeamCheckState.Fail)
				{
					steelBeamClass2CheckItem.State = SteelBeamCheckState.Review;
					steelBeamClass2CheckItem.Note += " Chưa thỏa điều kiện đủ để dùng cấp 2; cần bổ sung giằng hoặc kiểm tra theo cấp 1.";
				}
				return steelBeamClass2CheckItem;
			}
			return Review("2.1", "Ổn định tổng thể cấp 2", "8.4.6 / Bảng 12", "Tiết diện ngoài miền Bảng 12; cần giải pháp giằng hoặc kiểm toán khác, không tự tăng φb.");
		}
		return Review("2.1", "Ổn định tổng thể cấp 2", "8.4.6 / 8.4.4a", "Người thiết kế xác nhận tấm cứng giữ cánh nén liên tục theo 8.4.4a.", SteelBeamCheckState.NotRequired);
	}

	private static SteelBeamClass2CheckItem AQ6xEyssk5h(SteelBeamClass2Input steelBeamClass2Input_0, SteelBeamClass2SectionProperties steelBeamClass2SectionProperties_0, double double_3)
	{
		double num = 0.0;
		for (int i = 0; i <= 100; i++)
		{
			double num2 = (0.0 - steelBeamClass2SectionProperties_0.HefMm) / 2.0 + steelBeamClass2SectionProperties_0.HefMm * (double)i / 100.0;
			double num3 = steelBeamClass2Input_0.AxialForceKn * 1000.0 / steelBeamClass2SectionProperties_0.AreaMm2 + steelBeamClass2Input_0.MajorMomentKnm * 1000000.0 * num2 / steelBeamClass2SectionProperties_0.IxMm4;
			double num4 = steelBeamClass2Input_0.FlangeWidthMm * steelBeamClass2Input_0.FlangeThicknessMm * steelBeamClass2SectionProperties_0.HmMm / 2.0 + steelBeamClass2Input_0.WebThicknessMm * (steelBeamClass2SectionProperties_0.HefMm * steelBeamClass2SectionProperties_0.HefMm / 4.0 - num2 * num2) / 2.0;
			double num5 = steelBeamClass2Input_0.ShearForceKn * 1000.0 * num4 / (steelBeamClass2SectionProperties_0.IxMm4 * steelBeamClass2Input_0.WebThicknessMm);
			num = Math.Max(num, Math.Sqrt(num3 * num3 + 3.0 * num5 * num5));
		}
		return Check("1.3", "Ứng suất tương đương đàn hồi bổ sung", "MPa", "8.2.1, CT (43a)", "max √(σx²+3τ²) ≤ 1.15fyd·γc", num, 1.15 * double_3, "Quét bụng với N đồng đều; kiểm tra đàn hồi bảo thủ bổ sung, không thay thế điều kiện tính dẻo.");
	}

	private static SteelBeamClass2CheckItem Check(string index, string name, string unit, string clause, string formula, double demand, double capacity, string note)
	{
		if (!VCExESEE5pJ(demand) || !VCExESEE5pJ(capacity) || capacity <= 0.0)
		{
			throw new ArgumentException("Kết quả hoặc sức chịu tải không hợp lệ.");
		}
		double num = demand / capacity;
		string text = $"{demand:F4} {((num > 1.0) ? ">" : "≤")} {capacity:F4}";
		return new SteelBeamClass2CheckItem
		{
			Index = index,
			Name = name,
			Symbol = "Kiểm tra",
			Formula = formula,
			Unit = unit,
			Clause = clause,
			Demand = $"{demand:F4}",
			Capacity = $"{capacity:F4}",
			Substitution = text + " " + unit,
			CompareText = text,
			Ratio = num,
			State = ((num > 1.0) ? SteelBeamCheckState.Fail : SteelBeamCheckState.Pass),
			Note = note
		};
	}

	private static SteelBeamClass2CheckItem Review(string index, string name, string clause, string note, SteelBeamCheckState state = SteelBeamCheckState.Review)
	{
		return new SteelBeamClass2CheckItem
		{
			Index = index,
			Name = name,
			Clause = clause,
			Note = note,
			State = state,
			Demand = "—",
			Capacity = "—",
			CompareText = note,
			Formula = "Theo phạm vi điều khoản",
			Unit = "—"
		};
	}

	private static bool VCExESEE5pJ(double double_3)
	{
		if (!double.IsNaN(double_3))
		{
			return !double.IsInfinity(double_3);
		}
		return false;
	}

	public static bool vjdxEWCUWmd(double double_3, double double_4, double double_5, double double_6, double double_7, double double_8)
	{
		if (!new double[6] { double_3, double_4, double_5, double_6, double_7, double_8 }.All((double v) => VCExESEE5pJ(v) && v > 0.0) || !(double_3 > 2.0 * double_6) || !(double_4 > double_5) || !(Math.Abs(double_4 - double_7) <= 1E-06 * double_4))
		{
			return false;
		}
		return Math.Abs(double_6 - double_8) <= 1E-06 * double_6;
	}

	private static void Validate(SteelBeamClass2Input x)
	{
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (new double[13]
		{
			x.HeightMm, x.HeightMmStart, x.HeightMmEnd, x.FlangeWidthMm, x.WebThicknessMm, x.FlangeThicknessMm, x.SpanM, x.EffectiveLengthM, x.FyMpa, x.GammaM,
			x.GammaC, x.ElasticModulusMpa, x.DeflectionLimitRatio
		}.Any((double v) => !VCExESEE5pJ(v) || v <= 0.0))
		{
			throw new ArgumentException("Kích thước, chiều dài, E, fy, γm, γc và L/n phải hữu hạn và lớn hơn 0.");
		}
		if (new double[8] { x.AxialForceKn, x.ShearForceKn, x.MinorShearForceKn, x.MajorMomentKnm, x.MinorMomentKnm, x.BimomentKnm2, x.TorsionKnm, x.ServiceUniformLoadKnM }.Any((double v) => !VCExESEE5pJ(v)) || x.ServiceUniformLoadKnM < 0.0)
		{
			throw new ArgumentException("Nội lực phải hữu hạn; tải sử dụng không âm.");
		}
		if (!vjdxEWCUWmd(x.HeightMm, x.FlangeWidthMm, x.WebThicknessMm, x.FlangeThicknessMm, x.FlangeWidthMm, x.FlangeThicknessMm) || Math.Abs(x.HeightMmStart - x.HeightMm) > 1E-09 || Math.Abs(x.HeightMmEnd - x.HeightMm) > 1E-09)
		{
			throw new ArgumentException("Chỉ hỗ trợ I/H đối xứng có tiết diện không đổi và kích thước hợp lệ.");
		}
	}

	private static void AHnxE8ubHFO(SteelBeamClass2Input steelBeamClass2Input_0, SteelBeamClass2CheckResult steelBeamClass2CheckResult_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(29, 3, stringBuilder2);
		handler.AppendLiteral("DẦM THÉP CẤP 2 — ");
		handler.AppendFormatted(steelBeamClass2Input_0.BeamName);
		handler.AppendLiteral(" — ");
		handler.AppendFormatted(steelBeamClass2Input_0.ComboName);
		handler.AppendLiteral(" — x = ");
		handler.AppendFormatted(steelBeamClass2Input_0.StationM, "G6");
		handler.AppendLiteral(" m");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(50, 5, stringBuilder2);
		handler.AppendLiteral("N = ");
		handler.AppendFormatted(steelBeamClass2Input_0.AxialForceKn, "G6");
		handler.AppendLiteral(" kN; Mx = ");
		handler.AppendFormatted(steelBeamClass2Input_0.MajorMomentKnm, "G6");
		handler.AppendLiteral(" kNm; My = ");
		handler.AppendFormatted(steelBeamClass2Input_0.MinorMomentKnm, "G6");
		handler.AppendLiteral(" kNm; B = ");
		handler.AppendFormatted(steelBeamClass2Input_0.BimomentKnm2, "G6");
		handler.AppendLiteral(" kNm²; T = ");
		handler.AppendFormatted(steelBeamClass2Input_0.TorsionKnm, "G6");
		handler.AppendLiteral(" kNm");
		stringBuilder4.AppendLine(ref handler);
		foreach (SteelBeamClass2CheckItem check in steelBeamClass2CheckResult_0.Checks)
		{
			steelBeamClass2CheckResult_0.ExplanationSteps.Add(new SteelBeamClass2CalcStep
			{
				Index = check.Index,
				Title = check.Name,
				Clause = check.Clause,
				Formula = check.Formula,
				Substitution = check.Substitution,
				Evaluation = check.StatusText,
				State = check.State,
				Note = check.Note
			});
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(12, 7, stringBuilder2);
			handler.AppendFormatted(check.Index);
			handler.AppendLiteral(". ");
			handler.AppendFormatted(check.Name);
			handler.AppendLiteral(" (");
			handler.AppendFormatted(check.Clause);
			handler.AppendLiteral("): ");
			handler.AppendFormatted(check.Formula);
			handler.AppendLiteral("\n");
			handler.AppendFormatted(check.Substitution);
			handler.AppendLiteral(" — ");
			handler.AppendFormatted(check.StatusText);
			handler.AppendLiteral("\n");
			handler.AppendFormatted(check.Note);
			stringBuilder5.AppendLine(ref handler);
		}
		foreach (string warning in steelBeamClass2CheckResult_0.Warnings)
		{
			stringBuilder.AppendLine("Cần xem xét: " + warning);
		}
		stringBuilder.AppendLine("Kết luận: " + steelBeamClass2CheckResult_0.OverallText);
		steelBeamClass2CheckResult_0.FullExplanationText = stringBuilder.ToString();
	}

	static SteelBeamClass2Calculator()
	{
		XGaxE50vehN = new double[8] { 2.2, 2.5, 3.0, 3.5, 4.0, 4.5, 5.0, 5.5 };
		i1BxEukQDTR = new double[6] { 0.0, 0.5, 0.6, 0.7, 0.8, 0.9 };
		TbMxE1EHl06 = new double[6, 8]
		{
			{ 0.24, 0.239, 0.235, 0.226, 0.213, 0.195, 0.173, 0.153 },
			{ 0.203, 0.202, 0.197, 0.189, 0.176, 0.158, 0.136, 0.116 },
			{ 0.186, 0.185, 0.181, 0.172, 0.159, 0.141, 0.119, 0.099 },
			{ 0.167, 0.166, 0.162, 0.152, 0.14, 0.122, 0.1, 0.08 },
			{ 0.144, 0.143, 0.139, 0.13, 0.117, 0.099, 0.077, 0.057 },
			{ 0.119, 0.118, 0.114, 0.105, 0.092, 0.074, 0.052, 0.032 }
		};
	}

	internal static bool Aglpmo639J3wgd6wDH9U()
	{
		return SMtbBE63MFfstXX7eoZG == null;
	}
}
