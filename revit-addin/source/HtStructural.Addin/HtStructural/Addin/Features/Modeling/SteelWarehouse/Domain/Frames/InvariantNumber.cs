using System.Globalization;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal static class InvariantNumber
{
	internal static object a8gCM3QaSXJ4joRANRBX;

	public static bool TryParse(string? text, out double value)
	{
		return double.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out value);
	}

	public static string Format(double value)
	{
		return value.ToString("0.###", CultureInfo.InvariantCulture);
	}

	internal static bool jKyC6AQaW64rCQKolO81()
	{
		return a8gCM3QaSXJ4joRANRBX == null;
	}
}
