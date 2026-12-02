using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Sections;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class WeldedSectionDefinition : SectionDefinition
{
	[CompilerGenerated]
	private readonly WeldedSectionShape zjeM8RTGT3N;

	[CompilerGenerated]
	private readonly SectionEndDimensions yhCM8JuYot9;

	[CompilerGenerated]
	private readonly SectionEndDimensions Eh5M8DsVSF1;

	[CompilerGenerated]
	private readonly double yrxM8bBHRSx;

	[CompilerGenerated]
	private readonly double vQXM8vwjCUS;

	[CompilerGenerated]
	private readonly double EcKM8BHqkxd;

	private static object SSqmoBQOb0N5gn5lPgdJ;

	public override SectionDefinitionKind Kind => SectionDefinitionKind.Welded;

	public WeldedSectionShape Shape
	{
		[CompilerGenerated]
		get
		{
			return zjeM8RTGT3N;
		}
	}

	public SectionEndDimensions Start
	{
		[CompilerGenerated]
		get
		{
			return yhCM8JuYot9;
		}
	}

	public SectionEndDimensions End
	{
		[CompilerGenerated]
		get
		{
			return Eh5M8DsVSF1;
		}
	}

	public double WebThicknessMm
	{
		[CompilerGenerated]
		get
		{
			return yrxM8bBHRSx;
		}
	}

	public double TopFlangeThicknessMm
	{
		[CompilerGenerated]
		get
		{
			return vQXM8vwjCUS;
		}
	}

	public double BottomFlangeThicknessMm
	{
		[CompilerGenerated]
		get
		{
			return EcKM8BHqkxd;
		}
	}

	public bool IsTapered
	{
		get
		{
			if (!(Math.Abs(Start.DepthMm - End.DepthMm) <= 0.001) || Math.Abs(Start.TopFlangeWidthMm - End.TopFlangeWidthMm) > 0.001)
			{
				return true;
			}
			return Math.Abs(Start.BottomFlangeWidthMm - End.BottomFlangeWidthMm) > 0.001;
		}
	}

	public WeldedSectionDefinition(SectionId sectionId_1, string string_2, string string_3, double double_4, WeldedSectionShape weldedSectionShape_1, SectionEndDimensions sectionEndDimensions_2, SectionEndDimensions sectionEndDimensions_3, double double_5, double double_6, double double_7)
		: base(sectionId_1, string_2, string_3, double_4)
	{
		zjeM8RTGT3N = weldedSectionShape_1;
		yhCM8JuYot9 = sectionEndDimensions_2;
		Eh5M8DsVSF1 = sectionEndDimensions_3;
		yrxM8bBHRSx = SectionDefinition.aiWMWdAf3ay(double_5, "webThicknessMm");
		vQXM8vwjCUS = SectionDefinition.aiWMWdAf3ay(double_6, "topFlangeThicknessMm");
		EcKM8BHqkxd = SectionDefinition.aiWMWdAf3ay(double_7, "bottomFlangeThicknessMm");
		t6NM8PZSBQB(Start, "start");
		t6NM8PZSBQB(End, "end");
	}

	public override double cMVhhNGB6QN(double double_4)
	{
		double double_5 = SectionDefinition.BQ8MWt5H0Lr(double_4);
		SectionEndDimensions sectionEndDimensions = Start.boLM8mbteOt(End, double_5);
		return (sectionEndDimensions.DepthMm - TopFlangeThicknessMm - BottomFlangeThicknessMm) * WebThicknessMm + sectionEndDimensions.TopFlangeWidthMm * TopFlangeThicknessMm + sectionEndDimensions.BottomFlangeWidthMm * BottomFlangeThicknessMm;
	}

	public override double EJEhhcbDJWS(double double_4)
	{
		double num = SectionDefinition.aiWMWdAf3ay(double_4, "centerlineLengthMm");
		double num2 = (cMVhhNGB6QN(0.0) + cMVhhNGB6QN(1.0)) / 2.0;
		return io5MWze68Lg(num2 * num);
	}

	private void t6NM8PZSBQB(SectionEndDimensions sectionEndDimensions_2, string string_2)
	{
		double num = TopFlangeThicknessMm + BottomFlangeThicknessMm;
		if (sectionEndDimensions_2.DepthMm <= num + 0.001)
		{
			throw new ArgumentOutOfRangeException(string_2, "Chieu cao tiet dien phai lon hon tong chieu day hai ban canh.");
		}
	}

	internal static bool ekU0lZQOvvDZyuQWNKJv()
	{
		return SSqmoBQOb0N5gn5lPgdJ == null;
	}
}
