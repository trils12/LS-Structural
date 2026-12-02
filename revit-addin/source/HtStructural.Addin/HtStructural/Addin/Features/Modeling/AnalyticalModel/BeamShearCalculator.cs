using System;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

internal static class BeamShearCalculator
{
	internal static object K5ZNIf654DkhJgXoA3uh;

	public static BeamShearResult Calculate(BeamDesignInput input)
	{
		BeamShearResult beamShearResult = new BeamShearResult();
		ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(input.ConcreteGrade);
		RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(input.StirrupRebarGrade);
		double rb = concrete.Rb;
		double rbt = concrete.Rbt;
		double rsw = b05F6bjIu0jYBC0XB7u3.Rsw;
		double num = 1.0;
		double width = input.Width;
		double ho = input.Ho;
		double stirrupSpacing = input.StirrupSpacing;
		double num2 = Math.Abs(input.ShearQ);
		double num3 = num2 * 1000.0;
		beamShearResult.Q = num2;
		beamShearResult.MaxStirrupSpacing = PmNjWhUtNMQ(input.Height, ho, input.Location);
		if (stirrupSpacing <= 0.0)
		{
			beamShearResult.SSpacingVal = $"- (s_max = {beamShearResult.MaxStirrupSpacing:F0})";
		}
		else if (stirrupSpacing > beamShearResult.MaxStirrupSpacing)
		{
			beamShearResult.SSpacingVal = $"{stirrupSpacing:F0} > {beamShearResult.MaxStirrupSpacing:F0} (K.Đạt)";
		}
		else
		{
			beamShearResult.SSpacingVal = $"{stirrupSpacing:F0} ≤ {beamShearResult.MaxStirrupSpacing:F0} (Đạt)";
		}
		double num4 = 0.3 * num * rb * width * ho;
		beamShearResult.QMaxCrushing = num4 / 1000.0;
		beamShearResult.QVal = $"{num2:F2}";
		beamShearResult.QMaxVal = $"0.3 * {rb:F2} * {width:F0} * {ho:F0} = {beamShearResult.QMaxCrushing:F2}";
		string text = "--- THÔNG SỐ VÀO ---\n" + $"+ Kích thước tiết diện: b = {width:F0} mm, h = {input.Height:F0} mm\n" + $"+ Chiều cao làm việc: h0 = {ho:F0} mm\n" + $"+ Bê tông {input.ConcreteGrade} (Rb = {rb:F2} MPa, Rbt = {rbt:F2} MPa)\n" + $"+ Cốt thép đai {input.StirrupRebarGrade} (Rsw = {rsw:F0} MPa)\n" + $"+ Lực cắt tính toán: Q = |V| = {num2:F2} kN = {num3:F0} N\n\n" + "--- BƯỚC TÍNH TOÁN (TCVN 5574-2018) ---\n1. Kiểm tra điều kiện ép vỡ bê tông vách nghiêng:\n   => Q_max = 0.3 * Rb * b * h0\n" + $"   => Q_max = 0.3 * {rb:F2} * {width:F0} * {ho:F0} = {num4:F0} N = {beamShearResult.QMaxCrushing:F2} kN\n";
		if (num3 <= num4)
		{
			beamShearResult.IsCrushingPass = true;
			text += $"   => Q = {num2:F2} kN <= Q_max = {beamShearResult.QMaxCrushing:F2} kN => Đạt điều kiện chống ép vỡ.\n";
			double num5 = 0.5 * rbt * width * ho;
			beamShearResult.QbMin = num5 / 1000.0;
			beamShearResult.QbMinVal = $"0.5 * {rbt:F2} * {width:F0} * {ho:F0} = {beamShearResult.QbMin:F2}";
			text += $"2. Kiểm tra khả năng chịu cắt tối thiểu của bê tông Qb,min:\n   => Qb,min = 0.5 * Rbt * b * h0\n   => Qb,min = 0.5 * {rbt:F2} * {width:F0} * {ho:F0} = {num5:F0} N = {beamShearResult.QbMin:F2} kN\n";
			if (num3 > num5 || (!(input.AswProvided <= 0.0) && !(stirrupSpacing <= 0.0)))
			{
				text += $"   => Q = {num2:F2} kN > Qb,min = {beamShearResult.QbMin:F2} kN => Cần bố trí cốt đai chịu lực.\n";
				double aswProvided = input.AswProvided;
				double num6 = 0.0;
				if (!(aswProvided <= 0.0) && stirrupSpacing > 0.0)
				{
					num6 = rsw * aswProvided / stirrupSpacing;
				}
				double num7 = ho;
				beamShearResult.StirrupVal = $"{input.StirrupLegs}d{input.StirrupDiameter} a={stirrupSpacing:F0}";
				beamShearResult.qswVal = $"{rsw:F0} * {aswProvided:F1} / {stirrupSpacing:F0} = {num6 / 1000.0:F3} kN/mm";
				text += $"3. Tính toán đai thực tế bố trí ({input.StirrupLegs} nhánh d{input.StirrupDiameter} a = {stirrupSpacing:F0} mm):\n   => Bước đai s = {stirrupSpacing:F0} mm, Diện tích Asw = {aswProvided:F1} mm2\n   => Cường độ đai phân bố qsw = Rsw * Asw / s\n   => qsw = {rsw:F0} * {aswProvided:F1} / {stirrupSpacing:F0} = {num6:F2} N/mm\n4. Xác định chiều dài hình chiếu vết nứt nghiêng nguy hiểm C:\n";
				if (num6 <= 0.0)
				{
					beamShearResult.CVal = $"Chưa bố trí => Chọn h0 = {num7:F1}";
					text += $"   => Chọn C = h0 = {num7:F1} mm (chưa bố trí đai).\n";
				}
				else
				{
					double num8 = Math.Sqrt(1.5 * num * rbt * width * ho * ho / (0.75 * num6));
					num7 = Math.Max(ho, Math.Min(num8, 2.0 * ho));
					beamShearResult.CVal = $"C_opt = {num8:F1} mm => Chọn {num7:F1}";
					text += $"   => C_opt = √(1.5 * Rbt * b * h0^2 / (0.75 * qsw))\n   => C_opt = √(1.5 * {rbt:F2} * {width:F0} * {ho:F0}^2 / (0.75 * {num6:F2})) = {num8:F1} mm\n   => Giới hạn h0 <= C <= 2*h0 => {ho:F0} <= C <= {2.0 * ho:F0} mm => Chọn C = {num7:F1} mm\n";
				}
				double num9 = num7;
				double num10 = 1.5 * num * rbt * width * ho * ho / num7;
				double num11 = 0.5 * rbt * width * ho;
				double num12 = 2.5 * rbt * width * ho;
				string value = "";
				if (num10 >= num11)
				{
					if (!(num10 <= num12))
					{
						num10 = num12;
						value = $" (Vượt quá cận trên 2.5*Rbt*b*h0, lấy bằng {num12 / 1000.0:F2} kN)";
					}
				}
				else
				{
					num10 = num11;
					value = $" (Nhỏ hơn cận dưới 0.5*Rbt*b*h0, lấy bằng {num11 / 1000.0:F2} kN)";
				}
				double num13 = 0.75 * num6 * num9;
				double num14 = num10 + num13;
				beamShearResult.Qb = num10 / 1000.0;
				beamShearResult.QswProvided = num13 / 1000.0;
				beamShearResult.QbVal = $"1.5 * {rbt:F2} * {width:F0} * {ho:F0}² / {num7:F0} = {beamShearResult.Qb:F2}";
				beamShearResult.QswVal = $"0.75 * {num6 / 1000.0:F3} * {num9:F0} = {beamShearResult.QswProvided:F2}";
				beamShearResult.QTotalVal = $"{beamShearResult.Qb:F2} + {beamShearResult.QswProvided:F2} = {num14 / 1000.0:F2}";
				text += $"5. Khả năng chịu cắt của bê tông Qb:\n   => Qb = 1.5 * Rbt * b * h0^2 / C\n   => Qb = 1.5 * {rbt:F2} * {width:F0} * {ho:F0}^2 / {num7:F1} = {num10:F0} N = {beamShearResult.Qb:F2} kN{value}\n6. Khả năng chịu cắt của cốt đai Qsw:\n   => Qsw = 0.75 * qsw * C\n   => Qsw = 0.75 * {num6:F2} * {num7:F1} = {num13:F0} N = {beamShearResult.QswProvided:F2} kN\n7. Tổng sức chịu cắt Q_total = Qb + Qsw:\n   => Q_total = {beamShearResult.Qb:F2} + {beamShearResult.QswProvided:F2} = {num14 / 1000.0:F2} kN\n";
				double num15 = num3 * num3 / (4.5 * num * rbt * width * ho * ho);
				beamShearResult.QswRequired = num15 / 1000.0;
				double num16 = 0.25 * rbt * width;
				beamShearResult.QswMin = num16 / 1000.0;
				double value2 = (beamShearResult.AswRequired = Math.Max(num15, num16) * stirrupSpacing / rsw);
				beamShearResult.MaxStirrupSpacing = PmNjWhUtNMQ(input.Height, ho, input.Location);
				if (aswProvided <= 0.0 || !(stirrupSpacing > 0.0))
				{
					beamShearResult.IsPass = true;
					beamShearResult.PassVal = "Chưa có đai";
					text += $"➡\ufe0f Chưa có thép đai đầu vào. Diện tích đai yêu cầu Asw_yc = {value2:F1} mm2 (với bước s = {stirrupSpacing:F0} mm).\n   Bước đai tối đa s_max = {beamShearResult.MaxStirrupSpacing:F0} mm.";
				}
				else if (num3 > num14 || !(stirrupSpacing <= beamShearResult.MaxStirrupSpacing))
				{
					beamShearResult.IsPass = false;
					beamShearResult.PassVal = "KHÔNG ĐẠT";
					text += "➡\ufe0f ĐÁNH GIÁ: KHÔNG ĐẠT!\n";
					if (!(num3 <= num14))
					{
						text += $"   ⚠\ufe0f Lực cắt Q = {num2:F2} kN > Q_total = {num14 / 1000.0:F2} kN.\n";
					}
					if (!(stirrupSpacing <= beamShearResult.MaxStirrupSpacing))
					{
						text += $"   ⚠\ufe0f Bước đai s = {stirrupSpacing:F0} mm > s_max = {beamShearResult.MaxStirrupSpacing:F0} mm.\n";
					}
					text += "   => Hướng xử lý: Giảm khoảng cách đai s hoặc tăng kích thước thép đai.";
				}
				else
				{
					beamShearResult.IsPass = true;
					beamShearResult.PassVal = "Đạt";
					text += $"➡\ufe0f ĐÁNH GIÁ: ĐẠT! Q = {num2:F2} kN <= Q_total = {num14 / 1000.0:F2} kN | s = {stirrupSpacing:F0} mm <= s_max = {beamShearResult.MaxStirrupSpacing:F0} mm.";
				}
				beamShearResult.Message = text;
				return beamShearResult;
			}
			beamShearResult.QswRequired = 0.0;
			beamShearResult.AswRequired = 0.0;
			beamShearResult.MaxStirrupSpacing = PmNjWhUtNMQ(input.Height, ho, input.Location);
			beamShearResult.IsPass = true;
			beamShearResult.StirrupVal = "Chưa bố trí";
			beamShearResult.qswVal = "0.00";
			beamShearResult.CVal = $"Lấy h0 = {ho:F0}";
			beamShearResult.QbVal = $"{beamShearResult.QbMin:F2} (Qb,min)";
			beamShearResult.QswVal = "0.00";
			beamShearResult.QTotalVal = $"{beamShearResult.QbMin:F2}";
			beamShearResult.PassVal = "Đạt (Q ≤ Qb,min)";
			text += $"   => Q = {num2:F2} kN <= Qb,min = {beamShearResult.QbMin:F2} kN => Đạt điều kiện chịu cắt tối thiểu.\n➡\ufe0f Kết luận: Không cần tính cốt đai chịu lực, chỉ cần đặt đai cấu tạo theo bước đai cấu tạo:\n   s_max = {beamShearResult.MaxStirrupSpacing:F0} mm.";
			beamShearResult.Message = text;
			return beamShearResult;
		}
		beamShearResult.IsCrushingPass = false;
		beamShearResult.IsPass = false;
		beamShearResult.PassVal = "Ép vỡ bê tông";
		text += $"   ⚠\ufe0f KHÔNG ĐẠT! Q = {num2:F2} kN > Q_max = {beamShearResult.QMaxCrushing:F2} kN.\n➡\ufe0f Kết luận: Bê tông vách nghiêng bị ép vỡ do lực cắt quá lớn. Cần tăng kích thước tiết diện dầm b x h.";
		beamShearResult.Message = text;
		return beamShearResult;
	}

	private static double PmNjWhUtNMQ(double double_0, double double_1, string string_0)
	{
		if (string_0 == "Mid")
		{
			double num = Math.Min(0.75 * double_0, 500.0);
			if (double_0 <= 300.0)
			{
				return num;
			}
			return Math.Min(num, 300.0);
		}
		if (!(double_0 <= 450.0))
		{
			return Math.Min(double_1 / 3.0, 500.0);
		}
		return Math.Min(double_1 / 2.0, 150.0);
	}

	internal static bool kwDrwB65oiH3qpSkGhDF()
	{
		return K5ZNIf654DkhJgXoA3uh == null;
	}
}
