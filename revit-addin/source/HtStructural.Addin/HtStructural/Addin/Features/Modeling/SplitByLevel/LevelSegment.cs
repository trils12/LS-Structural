using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.SplitByLevel;

public sealed class LevelSegment
{
	[CompilerGenerated]
	private ElementId MrAlDQ1WP1l = ElementId.InvalidElementId;

	[CompilerGenerated]
	private double SFVlD6GtLcl;

	[CompilerGenerated]
	private ElementId lavlDrVqEuX = ElementId.InvalidElementId;

	[CompilerGenerated]
	private double fg0lDXYcdme;

	internal static object W62QpZQwnTdpAGgu3L3t;

	public ElementId BaseLevelId
	{
		[CompilerGenerated]
		get
		{
			return MrAlDQ1WP1l;
		}
		[CompilerGenerated]
		set
		{
			MrAlDQ1WP1l = value;
		}
	}

	public double BaseOffset
	{
		[CompilerGenerated]
		get
		{
			return SFVlD6GtLcl;
		}
		[CompilerGenerated]
		set
		{
			SFVlD6GtLcl = value;
		}
	}

	public ElementId TopLevelId
	{
		[CompilerGenerated]
		get
		{
			return lavlDrVqEuX;
		}
		[CompilerGenerated]
		set
		{
			lavlDrVqEuX = value;
		}
	}

	public double TopOffset
	{
		[CompilerGenerated]
		get
		{
			return fg0lDXYcdme;
		}
		[CompilerGenerated]
		set
		{
			fg0lDXYcdme = value;
		}
	}

	internal static bool sGLHeqQws6shL2y9y73k()
	{
		return W62QpZQwnTdpAGgu3L3t == null;
	}
}
