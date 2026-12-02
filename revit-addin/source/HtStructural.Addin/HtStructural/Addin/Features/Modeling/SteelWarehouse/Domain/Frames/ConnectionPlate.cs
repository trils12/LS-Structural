using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class ConnectionPlate
{
	[CompilerGenerated]
	private readonly string UdTM7GmiX51;

	[CompilerGenerated]
	private readonly double dN9M7hmqeke;

	[CompilerGenerated]
	private readonly double fddM7wEfDTX;

	[CompilerGenerated]
	private readonly double e6QM7QVaaoi;

	[CompilerGenerated]
	private readonly int YSNM76ByvVY;

	internal static object omIiI2Qg8p7RTyISxhLV;

	public string Mark
	{
		[CompilerGenerated]
		get
		{
			return UdTM7GmiX51;
		}
	}

	public double LengthMm
	{
		[CompilerGenerated]
		get
		{
			return dN9M7hmqeke;
		}
	}

	public double WidthMm
	{
		[CompilerGenerated]
		get
		{
			return fddM7wEfDTX;
		}
	}

	public double ThicknessMm
	{
		[CompilerGenerated]
		get
		{
			return e6QM7QVaaoi;
		}
	}

	public int Quantity
	{
		[CompilerGenerated]
		get
		{
			return YSNM76ByvVY;
		}
	}

	public ConnectionPlate(string string_1, double double_3, double double_4, double double_5, int int_1)
	{
		UdTM7GmiX51 = string_1;
		dN9M7hmqeke = nvIM7BnWhB8(double_3, "lengthMm");
		fddM7wEfDTX = nvIM7BnWhB8(double_4, "widthMm");
		e6QM7QVaaoi = nvIM7BnWhB8(double_5, "thicknessMm");
		if (int_1 <= 0)
		{
			throw new ArgumentOutOfRangeException("quantity");
		}
		YSNM76ByvVY = int_1;
	}

	public double NetWeightKg(double density)
	{
		return LengthMm * WidthMm * ThicknessMm * (double)Quantity / 1000000000.0 * density;
	}

	private static double nvIM7BnWhB8(double double_3, string string_1)
	{
		if (double_3 <= 0.0 || double.IsInfinity(double_3) || double.IsNaN(double_3))
		{
			throw new ArgumentOutOfRangeException(string_1);
		}
		return double_3;
	}

	internal static bool gKHlLtQg5ANY7rbk02wl()
	{
		return omIiI2Qg8p7RTyISxhLV == null;
	}
}
