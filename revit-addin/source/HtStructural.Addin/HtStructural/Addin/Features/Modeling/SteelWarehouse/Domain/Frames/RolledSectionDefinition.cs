using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Sections;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class RolledSectionDefinition : SectionDefinition
{
	[CompilerGenerated]
	private readonly string cQEM8CoVPfk;

	[CompilerGenerated]
	private readonly double vweM8iIL0hI;

	[CompilerGenerated]
	private readonly double CMqM8eF0SLD;

	[CompilerGenerated]
	private readonly double B1SM8lME5Ey;

	[CompilerGenerated]
	private readonly double JL1M8MePpct;

	private static object HYGYnQQO3Nrn4qPqGABC;

	public override SectionDefinitionKind Kind => SectionDefinitionKind.Rolled;

	public string ProfileName
	{
		[CompilerGenerated]
		get
		{
			return cQEM8CoVPfk;
		}
	}

	public double DepthMm
	{
		[CompilerGenerated]
		get
		{
			return vweM8iIL0hI;
		}
	}

	public double FlangeWidthMm
	{
		[CompilerGenerated]
		get
		{
			return CMqM8eF0SLD;
		}
	}

	public double AreaMm2
	{
		[CompilerGenerated]
		get
		{
			return B1SM8lME5Ey;
		}
	}

	public double WeightKgPerMeter
	{
		[CompilerGenerated]
		get
		{
			return JL1M8MePpct;
		}
	}

	public RolledSectionDefinition(SectionId sectionId_1, string string_3, string string_4, double double_5, string string_5, double double_6, double double_7, double double_8, double double_9)
		: base(sectionId_1, string_3, string_4, double_5)
	{
		cQEM8CoVPfk = SectionDefinition.qTDMWpaAZiL(string_5, "profileName");
		vweM8iIL0hI = SectionDefinition.aiWMWdAf3ay(double_6, "depthMm");
		CMqM8eF0SLD = SectionDefinition.aiWMWdAf3ay(double_7, "flangeWidthMm");
		B1SM8lME5Ey = SectionDefinition.aiWMWdAf3ay(double_8, "areaMm2");
		JL1M8MePpct = SectionDefinition.aiWMWdAf3ay(double_9, "weightKgPerMeter");
	}

	public override double cMVhhNGB6QN(double double_5)
	{
		SectionDefinition.BQ8MWt5H0Lr(double_5);
		return AreaMm2;
	}

	public override double EJEhhcbDJWS(double double_5)
	{
		double num = SectionDefinition.aiWMWdAf3ay(double_5, "centerlineLengthMm");
		return WeightKgPerMeter * num / 1000.0;
	}

	internal static bool OS8G1SQOZY4rVDLvrgdN()
	{
		return HYGYnQQO3Nrn4qPqGABC == null;
	}
}
