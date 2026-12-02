using System;
using System.Globalization;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public static class StairTagFormatter
{
	public const string Default = "{Mark} - {Spec}";

	public static readonly string[] Presets;

	internal static object FJ5gwxQZXnhXtoctB2IG;

	public static string Format(string template, StairPart part, StairSolidModel model)
	{
		if (part != null)
		{
			string text = ((!string.IsNullOrWhiteSpace(template)) ? template : "{Mark} - {Spec}");
			int num = ((model == null) ? 1 : Enumerable.Count(model.Parts, (StairPart p) => p.Mark == part.Mark));
			if (num <= 0)
			{
				num = 1;
			}
			return text.Replace("{Mark}", part.Mark ?? string.Empty).Replace("{Spec}", part.Spec ?? string.Empty).Replace("{Name}", part.Name ?? string.Empty)
				.Replace("{Length}", DFte7B9UPWt(part.LengthMm))
				.Replace("{Width}", DFte7B9UPWt(part.WidthMm))
				.Replace("{Thick}", DFte7B9UPWt(part.ThicknessMm))
				.Replace("{Mass}", part.MassKg.ToString("0.0", CultureInfo.InvariantCulture))
				.Replace("{Count}", num.ToString(CultureInfo.InvariantCulture))
				.Replace("{Total}", (part.MassKg * (double)num).ToString("0.0", CultureInfo.InvariantCulture))
				.Trim();
		}
		return "?";
	}

	private static string DFte7B9UPWt(double double_0)
	{
		return Math.Round(double_0).ToString("0", CultureInfo.InvariantCulture);
	}

	static StairTagFormatter()
	{
		Presets = new string[6] { "{Mark}", "{Mark} - {Spec}", "{Mark} - {Spec} L={Length}", "{Count}x {Mark} - {Spec}", "{Mark} - {Name} {Spec}", "{Mark} - {Spec} ({Mass} kg)" };
	}

	internal static bool dZ7h9MQZ06y7dn7U7HI3()
	{
		return FJ5gwxQZXnhXtoctB2IG == null;
	}
}
