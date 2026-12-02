using System;

namespace HtStructural.Addin.Features.Detailing.Section2DStudio.Models;

public static class RebarAnchorageCalculator
{
	internal static object BpxTWsw40gSfjl9QRqGo;

	public static AnchorHookLength TSWCvXcK2VL(double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		AnchorHookLength result = default;
		double num = Math.Max(15.0, double_1);
		if (double_0 >= 100.0)
		{
			double num2 = MaterialStrengthHelper.c9ACvG9uFAs(Math.Max(0.0, double_0 - num), 10.0);
			if (num2 < double_2)
			{
				result.dQnCvQxwdE5 = num2;
				result.Hook = MaterialStrengthHelper.LZpCvB52eLq(Math.Max(double_2 - num2, 12.0 * double_3), 10.0);
			}
			else
			{
				result.dQnCvQxwdE5 = MaterialStrengthHelper.LZpCvB52eLq(double_2, 10.0);
				result.Hook = 0.0;
			}
			return result;
		}
		result.dQnCvQxwdE5 = 0.0 - num;
		double val = Math.Max(120.0, double_4 - 2.0 * num);
		result.Hook = MaterialStrengthHelper.LZpCvB52eLq(Math.Min(val, Math.Max(120.0, 12.0 * double_3)), 10.0);
		return result;
	}

	public static int Qh1Cv0lWgh1(double double_0, double double_1, double double_2)
	{
		double num = Math.Max(6000.0, double_1);
		if (double_0 > num)
		{
			double num2 = num - double_2;
			if (!(num2 > 500.0))
			{
				num2 = 500.0;
			}
			return (int)Math.Ceiling((double_0 - num) / num2 - 1E-09);
		}
		return 0;
	}

	public static string qYqCv2BUiHF(double double_0, double double_1, bool bool_0)
	{
		bool flag = double_0 > 0.5;
		bool flag2 = double_1 > 0.5;
		if (!(flag & flag2))
		{
			if (flag | flag2)
			{
				if (!bool_0)
				{
					return "L_BAR";
				}
				return "L_BAR_DOWN";
			}
			return "STRAIGHT";
		}
		if (bool_0)
		{
			return "U_HOOK_DOWN";
		}
		return "U_HOOK_UP";
	}

	internal static bool WPj9Arw42K4H1EdOv4QU()
	{
		return BpxTWsw40gSfjl9QRqGo == null;
	}
}
