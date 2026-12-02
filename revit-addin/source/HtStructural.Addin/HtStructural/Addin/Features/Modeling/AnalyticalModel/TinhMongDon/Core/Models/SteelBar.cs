using System;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

public class SteelBar
{
	private static object q8py3Z6n9owJqPbIvvpL;

	public int Diameter_mm { get; set; }

	public int Spacing_mm { get; set; }

	public double As_per_m => Math.PI * (double)Diameter_mm * (double)Diameter_mm / 4.0 / (double)Spacing_mm * 1000.0;

	public double FS { get; set; } = 1.0;

	public string Name => $"T{Diameter_mm}a{Spacing_mm}";

	internal static bool fuJxFL6nx2OyoxI0hxN6()
	{
		return q8py3Z6n9owJqPbIvvpL == null;
	}
}
