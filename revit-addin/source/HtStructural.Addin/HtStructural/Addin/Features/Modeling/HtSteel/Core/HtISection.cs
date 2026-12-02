using System;
using System.Globalization;

namespace HtStructural.Addin.Features.Modeling.HtSteel.Core;

public sealed class HtISection
{
	internal static object pWK2Z4Q8dVfgb106Lmt1;

	public string Name { get; set; } = string.Empty;

	public string Material { get; set; } = "Q355";

	public double DensityKgPerM3 { get; set; } = 7850.0;

	public double DepthStart { get; set; }

	public double DepthEnd { get; set; }

	public double TopFlangeWidthStart { get; set; }

	public double TopFlangeWidthEnd { get; set; }

	public double BottomFlangeWidthStart { get; set; }

	public double BottomFlangeWidthEnd { get; set; }

	public double WebThickness { get; set; }

	public double TopFlangeThickness { get; set; }

	public double BottomFlangeThickness { get; set; }

	public bool IsTapered
	{
		get
		{
			if (!(Math.Abs(DepthStart - DepthEnd) <= 0.01) || Math.Abs(TopFlangeWidthStart - TopFlangeWidthEnd) > 0.01)
			{
				return true;
			}
			return Math.Abs(BottomFlangeWidthStart - BottomFlangeWidthEnd) > 0.01;
		}
	}

	public double AreaAt(double t)
	{
		double num = Lerp(DepthStart, DepthEnd, t);
		double num2 = Lerp(TopFlangeWidthStart, TopFlangeWidthEnd, t);
		double num3 = Lerp(BottomFlangeWidthStart, BottomFlangeWidthEnd, t);
		string text = (Name ?? string.Empty).Trim().ToUpperInvariant();
		if (!text.StartsWith("TG-D", StringComparison.Ordinal) && !text.StartsWith("ROD", StringComparison.Ordinal) && (text.Length < 2 || text[0] != 'D' || !char.IsDigit(text[1])))
		{
			if (!text.Contains("-L") && (text.Length < 2 || text[0] != 'L' || !char.IsDigit(text[1])))
			{
				if (text.Contains("-Z") || text.Contains("-C") || (text.Length >= 2 && (text[0] == 'Z' || text[0] == 'C') && char.IsDigit(text[1])))
				{
					double num4 = Math.Max(1.2, WebThickness);
					double num5 = Math.Min(30.0, Math.Max(15.0, num2 * 0.3));
					return Math.Max(20.0, (num + 2.0 * num2 + 2.0 * num5 - 4.0 * num4) * num4);
				}
				double num6 = Math.Max(0.0, num - TopFlangeThickness - BottomFlangeThickness) * WebThickness;
				return num2 * TopFlangeThickness + num3 * BottomFlangeThickness + num6;
			}
			double num7 = Math.Max(2.0, WebThickness);
			return Math.Max(10.0, (num + num2 - num7) * num7);
		}
		double num8 = ExtractFirstNumberAfter(text, 'D', Math.Min(num, num2));
		return Math.PI / 4.0 * num8 * num8;
	}

	private static double ExtractFirstNumberAfter(string text, char prefix, double fallback)
	{
		int num = text.IndexOf(prefix);
		if (num < 0 || num + 1 >= text.Length)
		{
			return fallback;
		}
		int num2 = num + 1;
		int i;
		for (i = 0; num2 + i < text.Length && (char.IsDigit(text[num2 + i]) || text[num2 + i] == '.'); i++)
		{
		}
		if (i <= 0 || !double.TryParse(text.Substring(num2, i), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || !(result > 1.0))
		{
			return fallback;
		}
		return result;
	}

	public string Signature()
	{
		return string.Join(",", Name, Material, HtSteelFormatHelper.Number(DensityKgPerM3), HtSteelFormatHelper.Number(DepthStart), HtSteelFormatHelper.Number(DepthEnd), HtSteelFormatHelper.Number(TopFlangeWidthStart), HtSteelFormatHelper.Number(TopFlangeWidthEnd), HtSteelFormatHelper.Number(BottomFlangeWidthStart), HtSteelFormatHelper.Number(BottomFlangeWidthEnd), HtSteelFormatHelper.Number(WebThickness), HtSteelFormatHelper.Number(TopFlangeThickness), HtSteelFormatHelper.Number(BottomFlangeThickness));
	}

	private static double Lerp(double a, double b, double t)
	{
		return a + (b - a) * t;
	}

	internal static bool Q1EgJEQ8ptBaJcY6TNyj()
	{
		return pWK2Z4Q8dVfgb106Lmt1 == null;
	}
}
