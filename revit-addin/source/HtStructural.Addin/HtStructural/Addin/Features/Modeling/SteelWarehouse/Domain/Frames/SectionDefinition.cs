using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Geometry;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Sections;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal abstract class SectionDefinition
{
	[CompilerGenerated]
	private readonly SectionId A9IM8VoqFjY;

	[CompilerGenerated]
	private readonly string Lx1M8ntf0R4;

	[CompilerGenerated]
	private readonly string ajFM8s1Wi2l;

	[CompilerGenerated]
	private readonly double jUiM8HkjwWC;

	private static object LdIltoQONGP8uhV6rn54;

	public SectionId Id
	{
		[CompilerGenerated]
		get
		{
			return A9IM8VoqFjY;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return Lx1M8ntf0R4;
		}
	}

	public string MaterialName
	{
		[CompilerGenerated]
		get
		{
			return ajFM8s1Wi2l;
		}
	}

	public double DensityKgPerCubicMeter
	{
		[CompilerGenerated]
		get
		{
			return jUiM8HkjwWC;
		}
	}

	public abstract SectionDefinitionKind Kind { get; }

	protected SectionDefinition(SectionId sectionId_1, string string_2, string string_3, double double_1)
	{
		A9IM8VoqFjY = sectionId_1;
		Lx1M8ntf0R4 = qTDMWpaAZiL(string_2, "name");
		ajFM8s1Wi2l = qTDMWpaAZiL(string_3, "materialName");
		jUiM8HkjwWC = aiWMWdAf3ay(double_1, "densityKgPerCubicMeter");
	}

	public abstract double cMVhhNGB6QN(double double_1);

	public abstract double EJEhhcbDJWS(double double_1);

	protected static double aiWMWdAf3ay(double double_1, string string_2)
	{
		GeometryTolerance.eLxM5zHxem3(double_1, string_2);
		if (!(double_1 > 0.001))
		{
			throw new ArgumentOutOfRangeException(string_2, "Kich thuoc phai lon hon khong.");
		}
		return double_1;
	}

	protected static string qTDMWpaAZiL(string string_2, string string_3)
	{
		if (string.IsNullOrWhiteSpace(string_2))
		{
			throw new ArgumentException("Gia tri chuoi khong duoc rong.", string_3);
		}
		return string_2.Trim();
	}

	protected static double BQ8MWt5H0Lr(double double_1)
	{
		GeometryTolerance.eLxM5zHxem3(double_1, "value");
		if (!(double_1 >= 0.0) || !(double_1 <= 1.0))
		{
			throw new ArgumentOutOfRangeException("value", "Vi tri chuan hoa phai nam trong khoang 0 den 1.");
		}
		return double_1;
	}

	protected double io5MWze68Lg(double double_1)
	{
		return double_1 / 1000000000.0 * DensityKgPerCubicMeter;
	}

	internal static bool ncdbjoQOc8DNBK9MgUkj()
	{
		return LdIltoQONGP8uhV6rn54 == null;
	}
}
