using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class CraneRunwayParameters
{
	[CompilerGenerated]
	private readonly double YSLMWZqVS56;

	[CompilerGenerated]
	private readonly double awtMWPGGq2d;

	[CompilerGenerated]
	private readonly SectionId EpqMWRlYH1x;

	[CompilerGenerated]
	private readonly SectionId BW3MWJXe3DC;

	internal static object DCrTraQ78G2iX4daNcgm;

	public double RailElevationMm
	{
		[CompilerGenerated]
		get
		{
			return YSLMWZqVS56;
		}
	}

	public double BracketLengthMm
	{
		[CompilerGenerated]
		get
		{
			return awtMWPGGq2d;
		}
	}

	public SectionId BracketSectionId
	{
		[CompilerGenerated]
		get
		{
			return EpqMWRlYH1x;
		}
	}

	public SectionId CraneBeamSectionId
	{
		[CompilerGenerated]
		get
		{
			return BW3MWJXe3DC;
		}
	}

	public CraneRunwayParameters(double double_2, double double_3, SectionId sectionId_2, SectionId sectionId_3)
	{
		YSLMWZqVS56 = MBdMW3rrQsq(double_2, "railElevationMm");
		awtMWPGGq2d = MBdMW3rrQsq(double_3, "bracketLengthMm");
		EpqMWRlYH1x = sectionId_2;
		BW3MWJXe3DC = sectionId_3;
	}

	private static double MBdMW3rrQsq(double double_2, string string_0)
	{
		GeometryTolerance.eLxM5zHxem3(double_2, string_0);
		if (!(double_2 > 0.0))
		{
			throw new ArgumentOutOfRangeException(string_0);
		}
		return double_2;
	}

	internal static bool cIZj93Q75nnfjkrdjV3W()
	{
		return DCrTraQ78G2iX4daNcgm == null;
	}
}
