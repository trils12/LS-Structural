using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class SectionQuantity
{
	[CompilerGenerated]
	private readonly double VDyM8wocdnF;

	[CompilerGenerated]
	private readonly double GDnM8QLuvSn;

	[CompilerGenerated]
	private readonly double fqhM86nnmPL;

	[CompilerGenerated]
	private readonly double iHjM8r3nIOi;

	private static object PHjqftQOGkxZF0Mevxdl;

	public double CenterlineLengthMm
	{
		[CompilerGenerated]
		get
		{
			return VDyM8wocdnF;
		}
	}

	public double VolumeMm3
	{
		[CompilerGenerated]
		get
		{
			return GDnM8QLuvSn;
		}
	}

	public double VolumeM3 => VolumeMm3 / 1000000000.0;

	public double WeightKg
	{
		[CompilerGenerated]
		get
		{
			return fqhM86nnmPL;
		}
	}

	public double PaintAreaM2
	{
		[CompilerGenerated]
		get
		{
			return iHjM8r3nIOi;
		}
	}

	public SectionQuantity(double double_4, double double_5, double double_6, double double_7)
	{
		VDyM8wocdnF = double_4;
		GDnM8QLuvSn = double_5;
		fqhM86nnmPL = double_6;
		iHjM8r3nIOi = double_7;
	}

	internal static bool FqZy58QOhk7yXnT0EaPc()
	{
		return PHjqftQOGkxZF0Mevxdl == null;
	}
}
