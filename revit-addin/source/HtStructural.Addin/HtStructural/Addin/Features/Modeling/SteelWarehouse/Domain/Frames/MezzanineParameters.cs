using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class MezzanineParameters
{
	[CompilerGenerated]
	private readonly double SKgMWQNLvMm;

	[CompilerGenerated]
	private readonly double ln7MW6COwNQ;

	[CompilerGenerated]
	private readonly double Kh5MWrQ4Sv2;

	[CompilerGenerated]
	private readonly int lwUMWX0Nu9S;

	[CompilerGenerated]
	private readonly SectionId O1lMW0XKY1m;

	[CompilerGenerated]
	private readonly SectionId VLFMW2v5Tht;

	private static object vRorpvQ7qpQl3EWawkct;

	public double ElevationMm
	{
		[CompilerGenerated]
		get
		{
			return SKgMWQNLvMm;
		}
	}

	public double StartXMm
	{
		[CompilerGenerated]
		get
		{
			return ln7MW6COwNQ;
		}
	}

	public double EndXMm
	{
		[CompilerGenerated]
		get
		{
			return Kh5MWrQ4Sv2;
		}
	}

	public int SecondaryBeamCount
	{
		[CompilerGenerated]
		get
		{
			return lwUMWX0Nu9S;
		}
	}

	public SectionId ColumnSectionId
	{
		[CompilerGenerated]
		get
		{
			return O1lMW0XKY1m;
		}
	}

	public SectionId BeamSectionId
	{
		[CompilerGenerated]
		get
		{
			return VLFMW2v5Tht;
		}
	}

	public MezzanineParameters(double double_3, double double_4, double double_5, int int_1, SectionId sectionId_2, SectionId sectionId_3)
	{
		GeometryTolerance.eLxM5zHxem3(double_3, "elevationMm");
		GeometryTolerance.eLxM5zHxem3(double_4, "startXMm");
		GeometryTolerance.eLxM5zHxem3(double_5, "endXMm");
		if (!(double_3 > 0.0) || double_5 <= double_4 || int_1 < 1)
		{
			throw new ArgumentOutOfRangeException("endXMm");
		}
		SKgMWQNLvMm = double_3;
		ln7MW6COwNQ = double_4;
		Kh5MWrQ4Sv2 = double_5;
		lwUMWX0Nu9S = int_1;
		O1lMW0XKY1m = sectionId_2;
		VLFMW2v5Tht = sectionId_3;
	}

	internal static bool d4n7MwQ7g0H4jDKgTDQS()
	{
		return vRorpvQ7qpQl3EWawkct == null;
	}
}
