using System;

namespace HtStructural.Addin.Features.Detailing.Section2DStudio.Models;

public static class MaterialStrengthHelper
{
	public static readonly string[] ConcreteGrades;

	public static readonly string[] SteelGrades;

	internal static object SqhWm9w4hjNygEeaS71N;

	public static double JatCv3Mg8Ol(string string_0)
	{
		return (string_0 ?? "").Trim().ToUpperInvariant() switch
		{
			"B15" => 0.75, 
			"B40" => 1.4, 
			"B35" => 1.3, 
			"B20" => 0.9, 
			"B30" => 1.15, 
			_ => 1.05, 
		};
	}

	public static double vcNCvZ7AhJ2(string string_0)
	{
		return (string_0 ?? "").Trim().ToUpperInvariant() switch
		{
			"CB240-T" => 210.0, 
			"CB300-V" => 260.0, 
			"CB500-V" => 435.0, 
			_ => 350.0, 
		};
	}

	private static double qpVCvPKPdRv(string string_0)
	{
		if (!string.Equals((string_0 ?? "").Trim(), "CB240-T", StringComparison.OrdinalIgnoreCase))
		{
			return 2.5;
		}
		return 1.5;
	}

	private static double rgICvRVo6yt(double double_0)
	{
		if (!(double_0 > 32.0))
		{
			return 1.0;
		}
		return 0.9;
	}

	public static double aKUCvJW594F(Section2DRebarSpec section2DRebarSpec_0, double double_0)
	{
		section2DRebarSpec_0 = section2DRebarSpec_0 ?? new Section2DRebarSpec();
		double num = qpVCvPKPdRv(section2DRebarSpec_0.SteelGrade) * rgICvRVo6yt(double_0) * JatCv3Mg8Ol(section2DRebarSpec_0.ConcreteGrade);
		if (num < 1E-06)
		{
			num = 2.6;
		}
		return vcNCvZ7AhJ2(section2DRebarSpec_0.SteelGrade) * double_0 / (4.0 * num);
	}

	public static double BgnCvD1sc91(Section2DRebarSpec section2DRebarSpec_0, double double_0, bool bool_0 = false)
	{
		section2DRebarSpec_0 = section2DRebarSpec_0 ?? new Section2DRebarSpec();
		if (double_0 > 0.0)
		{
			double double_1;
			if (section2DRebarSpec_0.AnchorUseTcvn)
			{
				double num = aKUCvJW594F(section2DRebarSpec_0, double_0);
				double_1 = Math.Max((bool_0 ? section2DRebarSpec_0.AnchorAlphaBot : 1.0) * num, Math.Max(0.3 * num, Math.Max(15.0 * double_0, 200.0)));
			}
			else
			{
				double_1 = Math.Max((bool_0 ? section2DRebarSpec_0.AnchorFactorBotK : section2DRebarSpec_0.AnchorFactorK) * double_0, 200.0);
			}
			return LZpCvB52eLq(double_1, 10.0);
		}
		return 0.0;
	}

	public static double RpFCvbFfBRw(Section2DRebarSpec section2DRebarSpec_0, double double_0, bool bool_0 = false)
	{
		section2DRebarSpec_0 = section2DRebarSpec_0 ?? new Section2DRebarSpec();
		if (double_0 > 0.0)
		{
			double double_1;
			if (section2DRebarSpec_0.AnchorUseTcvn)
			{
				double num = aKUCvJW594F(section2DRebarSpec_0, double_0);
				double_1 = Math.Max(1.2 * num, Math.Max(0.48 * num, Math.Max(20.0 * double_0, 250.0)));
			}
			else
			{
				double_1 = Math.Max((bool_0 ? section2DRebarSpec_0.LapFactorBotK : section2DRebarSpec_0.LapFactorK) * double_0, 250.0);
			}
			return LZpCvB52eLq(double_1, 10.0);
		}
		return 0.0;
	}

	public static string uIXCvvtulgr(Section2DRebarSpec section2DRebarSpec_0)
	{
		section2DRebarSpec_0 = section2DRebarSpec_0 ?? new Section2DRebarSpec();
		if (section2DRebarSpec_0.AnchorUseTcvn)
		{
			return $"{section2DRebarSpec_0.ConcreteGrade} - {section2DRebarSpec_0.SteelGrade} (TCVN 5574:2018, α dưới = {section2DRebarSpec_0.AnchorAlphaBot:0.##})";
		}
		return $"Neo trên {section2DRebarSpec_0.AnchorFactorK:0.#}d / dưới {section2DRebarSpec_0.AnchorFactorBotK:0.#}d - Nối trên {section2DRebarSpec_0.LapFactorK:0.#}d / dưới {section2DRebarSpec_0.LapFactorBotK:0.#}d";
	}

	public static double LZpCvB52eLq(double double_0, double double_1)
	{
		if (double_1 > 0.0)
		{
			return Math.Ceiling(double_0 / double_1 - 1E-09) * double_1;
		}
		return double_0;
	}

	public static double c9ACvG9uFAs(double double_0, double double_1)
	{
		if (double_1 > 0.0)
		{
			return Math.Floor(double_0 / double_1 + 1E-09) * double_1;
		}
		return double_0;
	}

	static MaterialStrengthHelper()
	{
		ConcreteGrades = new string[6] { "B15", "B20", "B25", "B30", "B35", "B40" };
		SteelGrades = new string[4] { "CB240-T", "CB300-V", "CB400-V", "CB500-V" };
	}

	internal static bool iXu9thw4wxhN0ZRnAj3w()
	{
		return SqhWm9w4hjNygEeaS71N == null;
	}
}
