using System;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

internal static class BeamDeflectionCalculator
{
	private static object g6q3qE6Wod0lEbPjx3t2;

	public static BeamDeflectionResult Calculate(BeamDesignInput input, double asProvided)
	{
		BeamDeflectionResult beamDeflectionResult2 = new BeamDeflectionResult();
		ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(input.ConcreteGrade);
		RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(input.LongitudinalRebarGrade);
		double eb = concrete.Eb;
		double es = b05F6bjIu0jYBC0XB7u3.Es;
		double rbtSer = concrete.RbtSer;
		double phiCreep = concrete.PhiCreep;
		double width = input.Width;
		double height = input.Height;
		double ho = input.Ho;
		double spanLength = input.SpanLength;
		double num = asProvided * 100.0;
		if (num > 0.0)
		{
			double num2 = input.MomentServiceS * 1000000.0;
			double num3 = input.MomentServiceL * 1000000.0;
			double num4 = MaterialPropertyTables.nh8jIptiMR1(input.BoundaryCondition);
			double double_ = es / (0.85 * eb);
			double num5 = eb / (1.0 + phiCreep);
			double double_2 = es / num5;
			double num6 = 1.3 * width * height * height / 6.0;
			double double_3 = rbtSer * num6;
			double double_4 = width * height * height * height / 12.0;
			double num7 = oPwjXuE5gVI(width, ho, height, num, double_, num2, double_3, 0.85 * eb, double_4);
			double num8 = 0.0;
			if (!(num7 <= 0.0))
			{
				num8 = num4 * num2 * spanLength * spanLength / num7;
			}
			double num9 = 0.0;
			if (!(num3 <= 0.0) && num7 > 0.0)
			{
				double num10 = oPwjXuE5gVI(width, ho, height, num, double_, num3, double_3, 0.85 * eb, double_4);
				num9 = num4 * num3 * spanLength * spanLength / num10;
			}
			double num11 = 0.0;
			if (!(num3 <= 0.0))
			{
				double num12 = oPwjXuE5gVI(width, ho, height, num, double_2, num3, double_3, num5, double_4);
				num11 = num4 * num3 * spanLength * spanLength / num12;
			}
			double num13 = num8 - num9 + num11;
			if (!(num13 >= 0.0))
			{
				num13 = 0.0;
			}
			beamDeflectionResult2.FShort = num8;
			beamDeflectionResult2.FLongShort = num9;
			beamDeflectionResult2.FLongLong = num11;
			beamDeflectionResult2.FTotal = num13;
			double num14 = (beamDeflectionResult2.FLimit = MaterialPropertyTables.iiujIddLFO3(spanLength));
			beamDeflectionResult2.FOverL = num13 / spanLength;
			beamDeflectionResult2.LOverF = ((num13 <= 0.0) ? double.PositiveInfinity : (spanLength / num13));
			beamDeflectionResult2.IsPass = num13 <= num14;
			if (!beamDeflectionResult2.IsPass)
			{
				beamDeflectionResult2.Message = $"Khong dat! f = {num13:F2} mm > f_cp = {num14:F2} mm. Can tang h hoac As.";
			}
			else
			{
				string value = ((num13 >= 0.05 && beamDeflectionResult2.LOverF < 1000.0 && !double.IsInfinity(beamDeflectionResult2.LOverF)) ? $" (L/{beamDeflectionResult2.LOverF:F0})" : "");
				beamDeflectionResult2.Message = $"Dat. f = {num13:F2} mm <= f_cp = {num14:F2} mm{value}";
			}
			return beamDeflectionResult2;
		}
		beamDeflectionResult2.IsPass = true;
		beamDeflectionResult2.Message = "Chua co du lieu cot thep de kiem tra vong.";
		return beamDeflectionResult2;
	}

	private static double oPwjXuE5gVI(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8)
	{
		if (double_5 > double_6)
		{
			double num = double_4 * double_3;
			double d = num * num + 2.0 * double_0 * num * double_1;
			double num2 = (0.0 - num + Math.Sqrt(d)) / double_0;
			if (!(num2 > 0.0) || num2 >= double_1)
			{
				return double_7 * double_8;
			}
			double num3 = double_0 * num2 * num2 * num2 / 3.0 + num * (double_1 - num2) * (double_1 - num2);
			return double_7 * num3;
		}
		double num4 = double_1 - double_2 / 2.0;
		double num5 = double_8 + double_4 * double_3 * num4 * num4;
		return double_7 * num5;
	}

	internal static bool YGR0I76WkBTJtcAP1Z9m()
	{
		return g6q3qE6Wod0lEbPjx3t2 == null;
	}
}
