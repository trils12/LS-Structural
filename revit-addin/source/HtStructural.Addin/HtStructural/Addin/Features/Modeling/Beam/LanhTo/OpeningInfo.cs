using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.Beam.LanhTo;

public class OpeningInfo
{
	[CompilerGenerated]
	private readonly Element THDl6rJYOqh;

	[CompilerGenerated]
	private readonly string Vkhl6XZHGhh;

	[CompilerGenerated]
	private readonly string Gypl60snJlC;

	[CompilerGenerated]
	private readonly double qt8l62cnaXr;

	[CompilerGenerated]
	private readonly double k9Jl6fjCRBH;

	[CompilerGenerated]
	private readonly double lhKl6I7yHCW;

	[CompilerGenerated]
	private readonly XYZ CvBl6ykXxko;

	[CompilerGenerated]
	private readonly Curve AHwl6SyMAgX;

	internal static object oq9jd7Q65nouFmRaTAIh;

	public Element Element
	{
		[CompilerGenerated]
		get
		{
			return THDl6rJYOqh;
		}
	}

	public ElementId ElementId => Element.Id;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return Vkhl6XZHGhh;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return Gypl60snJlC;
		}
	}

	public double OpeningWidth
	{
		[CompilerGenerated]
		get
		{
			return qt8l62cnaXr;
		}
	}

	public double OpeningHeight
	{
		[CompilerGenerated]
		get
		{
			return k9Jl6fjCRBH;
		}
	}

	public double WallThickness
	{
		[CompilerGenerated]
		get
		{
			return lhKl6I7yHCW;
		}
	}

	public XYZ LocationPoint
	{
		[CompilerGenerated]
		get
		{
			return CvBl6ykXxko;
		}
	}

	public Curve LocationCurve
	{
		[CompilerGenerated]
		get
		{
			return AHwl6SyMAgX;
		}
	}

	public OpeningInfo(Element element_1, double double_3, double double_4, double double_5, string string_2, XYZ xyz_1, Curve curve_1)
	{
		THDl6rJYOqh = element_1;
		Vkhl6XZHGhh = element_1.Name;
		qt8l62cnaXr = double_3;
		k9Jl6fjCRBH = double_4;
		lhKl6I7yHCW = double_5;
		Gypl60snJlC = string_2;
		CvBl6ykXxko = xyz_1;
		AHwl6SyMAgX = curve_1;
	}

	internal static bool XAj7IwQ6uro7yw5ohZIN()
	{
		return oq9jd7Q65nouFmRaTAIh == null;
	}
}
