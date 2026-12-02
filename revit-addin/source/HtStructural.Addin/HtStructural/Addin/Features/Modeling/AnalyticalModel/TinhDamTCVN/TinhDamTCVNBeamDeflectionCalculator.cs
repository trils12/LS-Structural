using System;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public static class TinhDamTCVNBeamDeflectionCalculator
{
	internal static object geykwi6SZ3fdSP5LhhpM;

	public static DeflectionResult Calculate(DeflectionInput inp)
	{
		if (inp.NSections <= 0 || inp.M_nh == null || inp.M_dh == null || inp.Rebar == null)
		{
			return new DeflectionResult
			{
				IsOk = false,
				DetailedLog = "Invalid Input: NSections or Arrays are null."
			};
		}
		int nSections = inp.NSections;
		double double_ = inp.L / (double)nSections;
		DeflectionSectionResult[] array = new DeflectionSectionResult[nSections + 1];
		double num = 0.0;
		int num2 = 0;
		for (int i = 0; i <= nSections; i++)
		{
			double num3 = inp.M_nh[i] * 1000000.0;
			double num4 = inp.M_dh[i] * 1000000.0;
			if (!(Math.Abs(inp.M_nh[i]) <= num))
			{
				num = Math.Abs(inp.M_nh[i]);
				num2 = i;
			}
			SectionRebarArea sectionRebarArea2 = inp.Rebar[i];
			double num5 = inp.Es / inp.Eb;
			double num6 = inp.h - sectionRebarArea2.a;
			double num7 = inp.b * inp.h + num5 * sectionRebarArea2.As_tension + num5 * sectionRebarArea2.As_compress;
			double num8 = inp.b * inp.h * (inp.h / 2.0) + num5 * sectionRebarArea2.As_tension * num6 + num5 * sectionRebarArea2.As_compress * sectionRebarArea2.a_prime;
			double num9 = num8 / num7;
			double num10 = inp.h - num9;
			double num11 = inp.b * Math.Pow(inp.h, 3.0) / 12.0 + inp.b * inp.h * Math.Pow(num9 - inp.h / 2.0, 2.0) + num5 * sectionRebarArea2.As_tension * Math.Pow(num6 - num9, 2.0) + num5 * sectionRebarArea2.As_compress * Math.Pow(num9 - sectionRebarArea2.a_prime, 2.0);
			double num12 = ((num3 < 0.0) ? num9 : num10);
			double num13 = num11 / num12;
			double num14 = inp.Rbt_ser * num13;
			bool flag = Math.Abs(num3) > num14;
			double num15 = 0.0;
			double num16 = 0.0;
			double num17 = 0.0;
			double num18 = 0.0;
			double num19 = 0.0;
			double num20 = 0.0;
			double num21 = 0.0;
			double num22 = 0.0;
			double num23 = 0.0;
			double y_c = 0.0;
			double num24 = 0.0;
			if (flag && Math.Abs(num3) >= 1E-06)
			{
				double num25 = inp.Rb_ser / 0.0015;
				if (!(num25 >= 1000.0))
				{
					num25 = 11000.0;
				}
				double num26 = 0.0028;
				if (!(Math.Abs(inp.PhiB - 3.4) < 0.1))
				{
					if (Math.Abs(inp.PhiB - 2.0) < 0.1)
					{
						num26 = 0.0024;
					}
				}
				else
				{
					num26 = 0.0034;
				}
				double num27 = inp.Rb_ser / num26;
				if (!(num27 >= 500.0))
				{
					num27 = 5893.0;
				}
				(double, double) tuple = TRxjwr3xhR1(inp.b, num6, sectionRebarArea2, num25, inp.Es);
				(double, double) tuple2 = TRxjwr3xhR1(inp.b, num6, sectionRebarArea2, num27, inp.Es);
				num19 = num25 * tuple.Item2;
				num20 = num19;
				num21 = num27 * tuple2.Item2;
				if (!(num19 <= 0.0))
				{
					num15 = num3 / num19;
					num16 = num4 / num19;
				}
				if (!(num21 <= 0.0))
				{
					num17 = num4 / num21;
				}
				num18 = num15 - num16 + num17;
				num22 = num25;
				num23 = num27;
				(y_c, num24) = tuple;
			}
			else
			{
				double num28 = 0.85 * inp.Eb;
				double num29 = inp.Eb / (1.0 + inp.PhiB);
				num19 = num28 * num11;
				num20 = num29 * num11;
				if (!(num19 <= 0.0))
				{
					num15 = (num3 - num4) / num19;
				}
				if (!(num20 <= 0.0))
				{
					num16 = num4 / num20;
				}
				num18 = num15 + num16;
				num22 = num28;
				num23 = num29;
				num24 = num11;
			}
			if (!(num3 < 0.0))
			{
				num18 = Math.Abs(num18);
				num15 = Math.Abs(num15);
				num16 = Math.Abs(num16);
				num17 = Math.Abs(num17);
			}
			else
			{
				num18 = 0.0 - Math.Abs(num18);
				num15 = 0.0 - Math.Abs(num15);
				num16 = 0.0 - Math.Abs(num16);
				num17 = 0.0 - Math.Abs(num17);
			}
			array[i] = new DeflectionSectionResult
			{
				X = inp.X_pos[i],
				M_nh = inp.M_nh[i],
				M_dh = inp.M_dh[i],
				Mcrc = num14 / 1000000.0,
				IsCracked = flag,
				Curvature = num18,
				Curvature_1 = num15,
				Curvature_2 = num16,
				Curvature_3 = num17,
				D1 = num19,
				D2 = num20,
				D3 = num21,
				Alpha = num5,
				A_red = num7,
				St_red = num8,
				y_t = num9,
				I_red = num11,
				W_red = num13,
				Eb1_red = num22,
				Eb_red_nxt = num23,
				alpha_s_nxt = Math.Round(inp.Es / ((num22 <= 0.0) ? 1.0 : num22), 2),
				alpha_s2_nxt = Math.Round(inp.Es / ((num22 <= 0.0) ? 1.0 : num22), 2),
				y_c = y_c,
				I_red_nxt = num24
			};
		}
		double value = LGjjwXERZvU(array, inp.L, nSections, double_);
		double num30 = aXijw0Hm6Ti(inp.L);
		double num31 = Math.Abs(value);
		DeflectionSectionResult deflectionSectionResult2 = array[num2];
		string detailedLog = $"=== THUYẾT MINH TÍNH TOÁN ĐỘ VÕNG THEO TCVN 5574:2018 ===\n\n[1]. THÔNG SỐ VẬT LIỆU & HÌNH HỌC:\n   - Dầm: bxh = {inp.b}x{inp.h} mm, Nhịp L = {inp.L:F0} mm.\n   - Bê tông: Rbt,ser = {inp.Rbt_ser:F2} MPa, Eb = {inp.Eb / 1000.0:F1} GPa, Hàm lượng từ biến Pb = {inp.PhiB_short:F3} (Ngắn hạn) / {inp.PhiB:F2} (Dài hạn).\n   - Cốt thép: Es = {inp.Es / 1000.0:F1} GPa.\n\n[2]. KIỂM TRA MẶT CẮT NGUY HIỂM (Tại X = {deflectionSectionResult2.X:F0} mm):\n   - Nội lực: M_nh = {deflectionSectionResult2.M_nh:F2} kN.m, M_dh = {deflectionSectionResult2.M_dh:F2} kN.m.\n   - Diện tích thép: Thép kéo As_t = {inp.Rebar[num2].As_tension:F1} mm2, Thép nén As_c = {inp.Rebar[num2].As_compress:F1} mm2.\n   - Đặc trưng hình học tĩnh: W_red = {deflectionSectionResult2.W_red:E3} mm3, y_c = {deflectionSectionResult2.y_c:F1} mm.\n   - Moment kháng nứt: M_crc = {deflectionSectionResult2.Mcrc:F2} kN.m\n   => {((!deflectionSectionResult2.IsCracked) ? "M_nh <= M_crc => TIẾT DIỆN KHÔNG NỨT." : "M_nh > M_crc => TIẾT DIỆN CÓ NỨT.")}\n\n[3]. TÍNH TOÁN ĐỘ CONG TẠI X = {deflectionSectionResult2.X:F0} mm:\n   - Momen quán tính chiết giảm (I_red): {deflectionSectionResult2.I_red:E3} mm4.\n   - Độ cứng (D): D1_nh = {deflectionSectionResult2.D1 / 1000000000.0:F1} MN.m2, D2_dh = {deflectionSectionResult2.D2 / 1000000000.0:F1} MN.m2.\n   + Độ cong do tác dụng ngắn hạn của tải toàn phần: (1/r)1 = {deflectionSectionResult2.Curvature_1:E3} (1/m)\n   + Độ cong do tác dụng ngắn hạn của tải dài hạn: (1/r)2 = {deflectionSectionResult2.Curvature_2:E3} (1/m)\n   + Độ cong do tác dụng dài hạn của tải dài hạn: (1/r)3 = {deflectionSectionResult2.Curvature_3:E3} (1/m)\n   => Độ cong toàn phần: (1/r) = (1/r)1 - (1/r)2 + (1/r)3 = {deflectionSectionResult2.Curvature:E4} (1/m)\n\n[4]. TỔNG HỢP ĐỘ VÕNG (Tích phân Simpson 7 mặt cắt):\n   - Độ võng lớn nhất: f = {num31:F2} mm.\n   - Độ võng cho phép: [f] = {num30:F2} mm.\n   => Kết luận: {((num31 > num30) ? "KHÔNG ĐẠT (NG)" : "ĐẠT (OK)")}";
		return new DeflectionResult
		{
			Deflection = num31,
			DeflectionLimit = num30,
			IsOk = (num31 <= num30),
			Ratio = ((num30 <= 0.0) ? 0.0 : (num31 / num30)),
			DetailedLog = detailedLog,
			Sections = array
		};
	}

	private static (double, double) TRxjwr3xhR1(double double_0, double double_1, SectionRebarArea sectionRebarArea_0, double double_2, double double_3)
	{
		double num = double_3 / double_2;
		double num2 = double_0 / 2.0;
		double num3 = num * sectionRebarArea_0.As_compress + num * sectionRebarArea_0.As_tension;
		double num4 = 0.0 - (num * sectionRebarArea_0.As_compress * sectionRebarArea_0.a_prime + num * sectionRebarArea_0.As_tension * double_1);
		double val = num3 * num3 - 4.0 * num2 * num4;
		double num5 = (0.0 - num3 + Math.Sqrt(Math.Max(0.0, val))) / (2.0 * num2);
		if (!(num5 > 0.0) || !(num5 <= double_1))
		{
			num5 = double_1 / 3.0;
		}
		double item = double_0 * Math.Pow(num5, 3.0) / 3.0 + num * sectionRebarArea_0.As_compress * Math.Pow(num5 - sectionRebarArea_0.a_prime, 2.0) + num * sectionRebarArea_0.As_tension * Math.Pow(double_1 - num5, 2.0);
		return (num5, item);
	}

	private static double LGjjwXERZvU(object object_1, double double_0, int int_0, double double_1)
	{
		double num = 0.0;
		for (int i = 0; i <= int_0; i++)
		{
			double x = ((DeflectionSectionResult)((object[])object_1)[i]).X;
			double num2 = ((x > double_0 / 2.0) ? (0.5 * (double_0 - x)) : (0.5 * x));
			double num3 = 1.0;
			if (i > 0 && i < int_0)
			{
				num3 = ((i % 2 != 0) ? 4 : 2);
			}
			num += num3 * ((DeflectionSectionResult)((object[])object_1)[i]).Curvature * num2;
		}
		return double_1 / 3.0 * num;
	}

	public static double aXijw0Hm6Ti(double double_0)
	{
		if (double_0 > 1000.0)
		{
			if (double_0 > 3000.0)
			{
				if (double_0 > 6000.0)
				{
					if (double_0 > 12000.0)
					{
						return Liwjw2BFQMo(double_0, 12000.0, 48.0, 24000.0, 48.0);
					}
					return Liwjw2BFQMo(double_0, 6000.0, 30.0, 12000.0, 48.0);
				}
				return Liwjw2BFQMo(double_0, 3000.0, 20.0, 6000.0, 30.0);
			}
			return Liwjw2BFQMo(double_0, 1000.0, 8.333333333333334, 3000.0, 20.0);
		}
		return double_0 / 120.0;
	}

	private static double Liwjw2BFQMo(double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		if (double_0 < double_3)
		{
			if (double_0 > double_1)
			{
				return double_2 + (double_4 - double_2) * (double_0 - double_1) / (double_3 - double_1);
			}
			return double_2;
		}
		return double_4;
	}

	internal static bool F3MfVg6SP6bWvOVlicKv()
	{
		return geykwi6SZ3fdSP5LhhpM == null;
	}
}
