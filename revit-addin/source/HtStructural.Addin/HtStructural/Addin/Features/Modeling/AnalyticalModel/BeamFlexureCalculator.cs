using System;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

internal static class BeamFlexureCalculator
{
	private static object CcJ0JF687yfrswcRi40b;

	public static BeamFlexureResult Calculate(BeamDesignInput input)
	{
		BeamFlexureResult beamFlexureResult2 = new BeamFlexureResult();
		ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(input.ConcreteGrade);
		RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(input.LongitudinalRebarGrade);
		double rb = concrete.Rb;
		double rs = b05F6bjIu0jYBC0XB7u3.Rs;
		double xiR = b05F6bjIu0jYBC0XB7u3.XiR;
		double width = input.Width;
		double height = input.Height;
		double cover = input.Cover;
		double num = height - cover;
		double num2 = input.MomentM * 1000000.0;
		beamFlexureResult2.Ho = num;
		double num3 = (beamFlexureResult2.AlphaM = num2 / (rb * width * num * num));
		double num5 = (beamFlexureResult2.AlphaR = MaterialPropertyTables.uBYjIYi7kRQ(input.LongitudinalRebarGrade));
		bool flag;
		double num7 = (beamFlexureResult2.EffectiveAlphaLimit = ((!(flag = input.UseAhLimit && !(input.AhLimit <= 0.05) && input.AhLimit < 0.5)) ? num5 : Math.Min(num5, input.AhLimit)));
		beamFlexureResult2.MVal = $"{input.MomentM:F2}";
		beamFlexureResult2.HoVal = $"{height:F0} - {cover:F0} = {num:F0}";
		beamFlexureResult2.AlphaMVal = $"{input.MomentM:F2}x10⁶ / ({rb:F2} * {width:F0} * {num:F0}²) = {num3:F4}";
		string text = "--- THÔNG SỐ VÀO ---\n" + $"+ Kích thước tiết diện: b = {width:F0} mm, h = {height:F0} mm\n" + $"+ Chiều cao làm việc: h0 = h - a = {height:F0} - {cover:F0} = {num:F0} mm\n" + $"+ Bê tông {input.ConcreteGrade} (Rb = {rb:F2} MPa)\n" + $"+ Cốt thép dọc {input.LongitudinalRebarGrade} (Rs = {rs:F0} MPa, ξR = {xiR:F3}, αR = {num5:F3})\n" + ((!flag) ? "" : $"+ Giới hạn kinh nghiệm Ah = {num7:F3} (khống chế αm ≤ Ah)\n") + $"+ Momen tính toán: M = {input.MomentM:F2} kNm = {num2 / 1000000.0:F2} x 10^6 N.mm\n\n" + "--- BƯỚC TÍNH TOÁN (TCVN 5574-2018) ---\n1. Hệ số αm = M / (Rb * b * h0^2)\n" + $"   => αm = ({num2 / 1000000.0:F2} x 10^6) / ({rb:F2} * {width:F0} * {num:F0}^2) = {num3:F4}\n";
		if (num3 > num7)
		{
			beamFlexureResult2.IsSingleReinforcement = false;
			double num9 = (beamFlexureResult2.Xi = ((Math.Abs(num7 - num5) >= 0.0001) ? (1.0 - Math.Sqrt(Math.Max(0.0, 1.0 - 2.0 * num7))) : xiR));
			string value = ((!flag) ? $"αR={num5:F3}" : $"Ah={num7:F3}");
			beamFlexureResult2.TypeVal = $"Cốt kép (αm={num3:F3} > {value})";
			beamFlexureResult2.XiVal = ((!flag) ? $"Lấy ξR = {xiR:F3}" : $"Lấy ξh = {num9:F3}");
			double num11 = ((input.CompressiveCover <= 0.0) ? cover : input.CompressiveCover);
			double num12 = num7 * rb * width * num * num;
			double num13 = num2 - num12;
			double rsc = b05F6bjIu0jYBC0XB7u3.Rsc;
			double num14 = num13 / (rsc * (num - num11));
			beamFlexureResult2.AsPrimeRequired = num14 / 100.0;
			double num15 = (rb * width * num9 * num + rsc * num14) / rs;
			beamFlexureResult2.AsRequired = num15 / 100.0;
			beamFlexureResult2.Mu = num15 / (width * num) * 100.0;
			beamFlexureResult2.MuMin = 0.1;
			beamFlexureResult2.IsPass = true;
			beamFlexureResult2.PassVal = "Đạt (Cốt kép)";
			beamFlexureResult2.AsReqVal = $"A's={beamFlexureResult2.AsPrimeRequired:F2} | As={beamFlexureResult2.AsRequired:F2}";
			beamFlexureResult2.MuVal = $"{beamFlexureResult2.AsRequired:F2}*100 / ({width:F0} * {num:F0}) * 100 = {beamFlexureResult2.Mu:F2}%";
			string value2 = ((!flag) ? $"αR = {num5:F3}" : $"Ah = {num7:F3} (khống chế bê tông nén theo kinh nghiệm < αR = {num5:F3})");
			text += $"2. Kiểm tra điều kiện cốt đơn ({value2}):\n   => αm = {num3:F4} > {value} => Tính toán CỐT KÉP (cần cốt thép chịu nén A's).\n3. Momen giới hạn phần bê tông chịu nén M_limit:\n   => M_limit = {num7:F3} * Rb * b * h0^2\n   => M_limit = {num7:F3} * {rb:F2} * {width:F0} * {num:F0}^2 = {num12 / 1000000.0:F2} kNm\n4. Momen vượt giới hạn M_excess = M - M_limit:\n   => M_excess = {input.MomentM:F2} - {num12 / 1000000.0:F2} = {num13 / 1000000.0:F2} kNm\n5. Diện tích cốt thép chịu nén yêu cầu A's:\n   => A's = M_excess / (Rsc * (h0 - a'))\n   => A's = {num13 / 1000000.0:F2}x10^6 / ({rsc:F0} * ({num:F0} - {num11:F0})) = {num14:F1} mm2 = {beamFlexureResult2.AsPrimeRequired:F2} cm2\n6. Diện tích cốt thép chịu kéo yêu cầu As:\n   => As = (Rb * b * ξ * h0 + Rsc * A's) / Rs\n   => As = ({rb:F2} * {width:F0} * {num9:F3} * {num:F0} + {rsc:F0} * {num14:F1}) / {rs:F0} = {num15:F1} mm2 = {beamFlexureResult2.AsRequired:F2} cm2\n➡\ufe0f Kết quả cốt kép: As_yc = {beamFlexureResult2.AsRequired:F2} cm2 | A's_yc = {beamFlexureResult2.AsPrimeRequired:F2} cm2.";
		}
		else
		{
			beamFlexureResult2.IsSingleReinforcement = true;
			beamFlexureResult2.AsPrimeRequired = 0.0;
			beamFlexureResult2.TypeVal = ((!flag) ? $"Cốt đơn (αm={num3:F3} ≤ αR={num5:F3})" : $"Cốt đơn (αm={num3:F3} ≤ Ah={num7:F3})");
			double num16 = (beamFlexureResult2.Xi = 1.0 - Math.Sqrt(1.0 - 2.0 * num3));
			beamFlexureResult2.XiVal = $"1 - √(1 - 2*{num3:F3}) = {num16:F3}";
			double num18 = rb * width * num16 * num / rs;
			beamFlexureResult2.AsRequired = num18 / 100.0;
			double num19 = (beamFlexureResult2.Mu = num18 / (width * num) * 100.0);
			beamFlexureResult2.MuMin = 0.1;
			beamFlexureResult2.AsReqVal = $"{rb:F2} * {width:F0} * {num16:F3} * {num:F0} / {rs:F0} = {num18:F0} mm² = {beamFlexureResult2.AsRequired:F2}";
			beamFlexureResult2.MuVal = $"{beamFlexureResult2.AsRequired:F2} * 100 / ({width:F0} * {num:F0}) = {num19:F2}%";
			string value3 = (flag ? $"Ah = {num7:F3} (giới hạn kinh nghiệm < αR = {num5:F3})" : $"αR = {num5:F3}");
			text += $"2. Kiểm tra điều kiện cốt đơn ({value3}):\n   => αm = {num3:F4} <= {num7:F3} => Tính toán CỐT ĐƠN.\n3. Hệ số ξ = 1 - √(1 - 2*αm)\n   => ξ = 1 - √(1 - 2 * {num3:F4}) = {num16:F4}\n4. Diện tích cốt thép yêu cầu ban đầu:\n   => As = Rb * b * ξ * h0 / Rs\n   => As = {rb:F2} * {width:F0} * {num16:F4} * {num:F0} / {rs:F0} = {num18:F1} mm2 = {beamFlexureResult2.AsRequired:F2} cm2\n5. Kiểm tra hàm lượng thép tối thiểu (μ_min = 0.1%):\n   => μ = As / (b * h0) * 100% = {num18:F1} / ({width:F0} * {num:F0}) * 100% = {num19:F2}%\n";
			if (num19 < 0.1)
			{
				double num21 = 0.001 * width * num;
				beamFlexureResult2.AsRequired = num21 / 100.0;
				beamFlexureResult2.Mu = 0.1;
				beamFlexureResult2.IsPass = true;
				beamFlexureResult2.AsReqVal = $"Lấy μ_min = 0.1% => {beamFlexureResult2.AsRequired:F2}";
				beamFlexureResult2.PassVal = "Lấy μ_min = 0.1%";
				text += $"   => μ = {num19:F2}% < 0.1% => Lấy theo hàm lượng tối thiểu μ_min = 0.1%.\n   => As_min = 0.1% * b * h0 = 0.1% * {width:F0} * {num:F0} = {num21:F1} mm2 = {beamFlexureResult2.AsRequired:F2} cm2.\n➡\ufe0f Diện tích cốt thép yêu cầu chọn: As_yc = {beamFlexureResult2.AsRequired:F2} cm2.";
			}
			else
			{
				beamFlexureResult2.IsPass = true;
				beamFlexureResult2.PassVal = $"Đạt (μ={num19:F2}% ≥ 0.1%)";
				text += $"   => μ = {num19:F2}% >= 0.1% => Đạt yêu cầu μ_min.\n➡\ufe0f Diện tích cốt thép yêu cầu chọn: As_yc = {beamFlexureResult2.AsRequired:F2} cm2.";
			}
		}
		beamFlexureResult2.Message = text;
		return beamFlexureResult2;
	}

	internal static bool vFyaWY68OowoJ1wbK7OR()
	{
		return CcJ0JF687yfrswcRi40b == null;
	}
}
