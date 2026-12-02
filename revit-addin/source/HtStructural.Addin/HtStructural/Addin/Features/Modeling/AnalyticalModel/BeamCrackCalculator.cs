using System;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

internal static class BeamCrackCalculator
{
	private static object eYoWEZ6WKwBEFNGv4ES6;

	public static CrackCheckResult Calculate(BeamDesignInput input, double asProvided, double aspProvided = 0.0, double a = 50.0, double a_p = 50.0)
	{
		CrackCheckResult crackCheckResult = new CrackCheckResult();
		crackCheckResult.AcrcLimitShort = ((input.CrackLimitShort <= 0.0) ? 0.3 : input.CrackLimitShort);
		crackCheckResult.AcrcLimitLong = ((input.CrackLimitLong <= 0.0) ? 0.2 : input.CrackLimitLong);
		ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(input.ConcreteGrade);
		RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(input.LongitudinalRebarGrade);
		double rbtSer = concrete.RbtSer;
		double eb = concrete.Eb;
		double es = b05F6bjIu0jYBC0XB7u3.Es;
		_ = concrete.PhiCreep;
		double width = input.Width;
		double height = input.Height;
		double ho = input.Ho;
		double num = asProvided * 100.0;
		double num2 = aspProvided * 100.0;
		if (num > 0.0)
		{
			double num3 = width * height;
			double num4 = es / eb;
			double num5 = num3 + num4 * num + num4 * num2;
			double num6 = num3 * height / 2.0 + num4 * num * a + num4 * num2 * (height - a_p);
			double num7 = num6 / num5;
			double num8 = width * Math.Pow(height, 3.0) / 12.0 + num3 * Math.Pow(height / 2.0 - num7, 2.0);
			double num9 = num4 * num * Math.Pow(num7 - a, 2.0);
			double num10 = num4 * num2 * Math.Pow(height - a_p - num7, 2.0);
			double num11 = num8 + num9 + num10;
			double num12 = num11 / num7;
			double num13 = 1.3 * num12;
			double num14 = rbtSer * num13;
			crackCheckResult.Mcrc = num14 / 1000000.0;
			double num15 = Math.Abs(input.MomentServiceS) * 1000000.0;
			double double_ = Math.Abs(input.MomentServiceL) * 1000000.0;
			crackCheckResult.MserVal = $"{input.MomentServiceS:F2}";
			crackCheckResult.MdhVal = $"{input.MomentServiceL:F2}";
			crackCheckResult.AsVal = $"As={asProvided:F2} | A's={aspProvided:F2}";
			crackCheckResult.AredVal = $"{num3:F0} + {num4:F2}*({num:F0}+{num2:F0}) = {num5:F0}";
			crackCheckResult.StredVal = $"Ab*h/2 + α*As*a + α*A's*(h-a') = {num6:E2}";
			crackCheckResult.ycVal = $"{num6:E2} / {num5:F0} = {num7:F1}";
			crackCheckResult.McrcVal = $"{rbtSer:F2} * {num13:E2} = {crackCheckResult.Mcrc:F2}";
			string text = "--- THÔNG SỐ VÀO ---\n" + $"+ Kích thước tiết diện: b = {width:F0} mm, h = {height:F0} mm, h0 = {ho:F0} mm\n" + $"+ Bê tông {input.ConcreteGrade} (Rbt,ser = {rbtSer:F2} MPa, Eb = {eb:F0} MPa)\n" + $"+ Cốt thép {input.LongitudinalRebarGrade} (Es = {es:F0} MPa)\n" + $"+ Thép bố trí chi tiết: As = {asProvided:F2} cm2 ({num:F1} mm2), A's = {aspProvided:F2} cm2 ({num2:F1} mm2)\n" + $"+ Momen SLS: Ngắn hạn M_ser = {input.MomentServiceS:F2} kNm, Dài hạn M_dh = {input.MomentServiceL:F2} kNm\n\n" + "--- BƯỚC TÍNH TOÁN (TCVN 5574-2018) ---\n1. Tính Momen kháng nứt tiết diện quy đổi Mcrc:\n" + $"   => Hệ số quy đổi α = Es / Eb = {es:F0} / {eb:F0} = {num4:F2}\n" + $"   => Diện tích quy đổi Ared = b*h + α*(As + A's) = {width:F0}*{height:F0} + {num4:F2}*({num:F1} + {num2:F1}) = {num5:F1} mm2\n" + "   => Momen tĩnh quy đổi St,red = Ab*h/2 + α*As*a + α*A's*(h-a')\n" + $"      => St,red = {num3:F0}*{height / 2.0:F1} + {num4:F2}*{num:F1}*{a:F1} + {num4:F2}*{num2:F1}*{height - a_p:F1} = {num6:F0} mm3\n" + $"   => Trọng tâm yc = St,red / Ared = {num6:F0} / {num5:F1} = {num7:F1} mm\n" + $"   => Momen quán tính quy đổi Ired = {num11:E3} mm4\n" + $"   => Momen kháng uốn Wred = Ired / yc = {num12:E3} mm3\n" + $"   => Momen kháng uốn dẻo Wpl = 1.3 * Wred = {num13:E3} mm3\n" + $"   => Mcrc = Rbt,ser * Wpl = {rbtSer:F2} * {num13:E3} = {num14:F0} N.mm = {crackCheckResult.Mcrc:F2} kNm\n";
			if (num15 > num14)
			{
				crackCheckResult.IsCracked = true;
				crackCheckResult.StatusVal = "Bị nứt (M_ser > Mcrc)";
				text += $"   => M_ser = {input.MomentServiceS:F2} kNm > Mcrc = {crackCheckResult.Mcrc:F2} kNm => Tiết diện BỊ NỨT.\n";
				double num16 = ((input.LongitudinalBarDiameter <= 0.0) ? Math.Sqrt(4.0 * num / Math.PI) : input.LongitudinalBarDiameter);
				double num17 = width * 0.5 * height;
				double num18 = 0.5 * num17 * num16 / num;
				double val = Math.Max(10.0 * num16, Math.Min(num18, 40.0 * num16));
				val = Math.Max(100.0, Math.Min(val, 400.0));
				crackCheckResult.lsVal = $"0.5 * {num17:F0} * {num16:F0} / {num:F0} = {num18:F0} => Lấy {val:F0}";
				double double_2 = 1.0;
				double double_3 = ((input.LongitudinalRebarGrade != RebarGrade.CB240T) ? 0.5 : 0.8);
				double double_4 = concrete.Rbn / 0.0015;
				double double_5 = concrete.Rbn / 0.0028;
				double num19 = zVljXIqSoMP(double_, num14, es, double_5, num, num2, a, a_p, width, ho, 1.4, double_3, double_2, val);
				double num20 = D3kjXyXLtPd(num15, num14, es, double_4, num, num2, a, a_p, width, ho, 1.0, double_3, double_2, val, out var double_6);
				double num21 = zVljXIqSoMP(double_, num14, es, double_4, num, num2, a, a_p, width, ho, 1.0, double_3, double_2, val);
				crackCheckResult.SigmaS = double_6;
				crackCheckResult.AcrcLong = num19;
				crackCheckResult.AcrcShort = num19 + num20 - num21;
				if (!(crackCheckResult.AcrcShort >= crackCheckResult.AcrcLong))
				{
					crackCheckResult.AcrcShort = crackCheckResult.AcrcLong;
				}
				crackCheckResult.AcrcLimitShort = input.CrackLimitShort;
				crackCheckResult.AcrcLimitLong = input.CrackLimitLong;
				crackCheckResult.sigmaSVal = $"{double_6:F1}";
				crackCheckResult.acrcSVal = $"{crackCheckResult.AcrcShort:F3} (Cho phép ≤ {crackCheckResult.AcrcLimitShort:F1})";
				crackCheckResult.acrcLVal = $"{crackCheckResult.AcrcLong:F3} (Cho phép ≤ {crackCheckResult.AcrcLimitLong:F1})";
				text += $"2. Tính chiều dài truyền lực dính bám Ls:\n   => Ls = 0.5 * Abt * ds / As = 0.5 * {num17:F1} * {num16:F1} / {num:F1} = {num18:F1} mm => Lấy {val:F1} mm\n3. Tính ứng suất trong cốt thép chịu kéo sigma_s (ngắn hạn):\n   => σs_short = {double_6:F1} MPa\n4. Tính bề rộng khe nứt theo công thức 165:\n   => acrc_long = {num19:F3} mm\n   => acrc_short = acrc_long + acrc_short_full - acrc_long_short = {crackCheckResult.AcrcShort:F3} mm\n";
				bool flag = crackCheckResult.AcrcShort <= crackCheckResult.AcrcLimitShort;
				bool flag2 = crackCheckResult.AcrcLong <= crackCheckResult.AcrcLimitLong;
				crackCheckResult.IsPass = flag & flag2;
				if (!crackCheckResult.IsPass)
				{
					crackCheckResult.PassVal = "KHÔNG ĐẠT";
					text += "➡\ufe0f ĐÁNH GIÁ: KHÔNG ĐẠT!\n";
					if (!flag)
					{
						text += $"   ⚠\ufe0f acrc_S = {crackCheckResult.AcrcShort:F3} mm > {crackCheckResult.AcrcLimitShort} mm.\n";
					}
					if (!flag2)
					{
						text += $"   ⚠\ufe0f acrc_L = {crackCheckResult.AcrcLong:F3} mm > {crackCheckResult.AcrcLimitLong} mm.\n";
					}
					text += "   => Hướng xử lý: Tăng diện tích thép bố trí As hoặc giảm đường kính thanh thép d.";
				}
				else
				{
					crackCheckResult.PassVal = "Đạt";
					text += $"➡\ufe0f ĐÁNH GIÁ: ĐẠT! acrc_S = {crackCheckResult.AcrcShort:F3} mm <= {crackCheckResult.AcrcLimitShort} mm | acrc_L = {crackCheckResult.AcrcLong:F3} mm <= {crackCheckResult.AcrcLimitLong} mm.";
				}
				crackCheckResult.Message = text;
				return crackCheckResult;
			}
			crackCheckResult.IsCracked = false;
			crackCheckResult.IsPass = true;
			crackCheckResult.AcrcShort = 0.0;
			crackCheckResult.AcrcLong = 0.0;
			crackCheckResult.StatusVal = "Không nứt (M_ser ≤ Mcrc)";
			crackCheckResult.lsVal = "-";
			crackCheckResult.sigmaSVal = "-";
			crackCheckResult.acrcSVal = $"0.000 (Cho phép ≤ {crackCheckResult.AcrcLimitShort:F1})";
			crackCheckResult.acrcLVal = $"0.000 (Cho phép ≤ {crackCheckResult.AcrcLimitLong:F1})";
			crackCheckResult.PassVal = "Đạt";
			text += $"   => M_ser = {input.MomentServiceS:F2} kNm <= Mcrc = {crackCheckResult.Mcrc:F2} kNm => Tiết diện KHÔNG BỊ NỨT.\n➡\ufe0f Kết luận: Đạt yêu cầu nứt (bề rộng vết nứt acrc = 0).";
			crackCheckResult.Message = text;
			return crackCheckResult;
		}
		crackCheckResult.IsCracked = false;
		crackCheckResult.IsPass = true;
		crackCheckResult.Message = "Chua co du lieu cot thep de kiem tra nut.";
		return crackCheckResult;
	}

	private static double zVljXIqSoMP(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, double double_12, double double_13)
	{
		double double_14;
		return D3kjXyXLtPd(double_0, double_1, double_2, double_3, double_4, double_5, double_6, double_7, double_8, double_9, double_10, double_11, double_12, double_13, out double_14);
	}

	private static double D3kjXyXLtPd(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, double double_12, double double_13, out double double_14)
	{
		double_14 = 0.0;
		if (!(double_0 > double_1) || !(double_0 > 0.0))
		{
			return 0.0;
		}
		double num = double_2 / double_3;
		double num2 = R0SjXWTB37t(double_8, num, double_4, double_5, double_9, double_7);
		double num3 = double_4 * num * Math.Pow(double_9 - num2, 2.0);
		double num4 = double_5 * num * Math.Pow(num2 - double_7, 2.0);
		double num5 = double_8 * Math.Pow(num2, 3.0) / 3.0 + num3 + num4;
		double_14 = double_0 * (double_9 - num2) * num / num5;
		double num6 = 1.0 - 0.8 * double_1 / double_0;
		if (num6 < 0.2)
		{
			num6 = 0.2;
		}
		if (num6 > 1.0)
		{
			num6 = 1.0;
		}
		return double_10 * double_11 * double_12 * num6 * (double_14 / double_2) * double_13;
	}

	public static double tjNjXSBWgV1(BeamDesignInput beamDesignInput_0, double double_0, double double_1 = 50.0, double double_2 = 50.0, double double_3 = 60.0, double double_4 = 0.5)
	{
		if (Math.Abs(beamDesignInput_0.MomentServiceS) >= 0.01)
		{
			for (double num = Math.Max(double_0, 0.1); !(num > double_3); num += double_4)
			{
				if (Calculate(beamDesignInput_0, num, 0.0, double_1, double_2).IsPass)
				{
					return num;
				}
			}
			return double_3;
		}
		return double_0;
	}

	private static double R0SjXWTB37t(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		double num = 2.0 * double_1 * (double_2 + double_3) / double_0;
		double num2 = -2.0 * double_1 * (double_2 * double_4 + double_3 * double_5) / double_0;
		double num3 = num * num - 4.0 * num2;
		if (num3 >= 0.0)
		{
			double num4 = (0.0 - num + Math.Sqrt(num3)) / 2.0;
			if (!(num4 >= 0.0))
			{
				num4 = 0.0;
			}
			if (!(num4 <= double_4))
			{
				num4 = double_4;
			}
			return num4;
		}
		return 0.0;
	}

	internal static bool PC2OJg6WEgM0VWE7EdoG()
	{
		return eYoWEZ6WKwBEFNGv4ES6 == null;
	}
}
