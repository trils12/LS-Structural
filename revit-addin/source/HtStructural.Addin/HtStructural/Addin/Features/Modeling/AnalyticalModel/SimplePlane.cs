using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class SimplePlane
{
	[CompilerGenerated]
	private XYZ bvTndrJUG8H;

	[CompilerGenerated]
	private XYZ sQNndXnukkM;

	internal static object XDVH9PwVEu53MKGBR2y6;

	public XYZ Normal
	{
		[CompilerGenerated]
		get
		{
			return bvTndrJUG8H;
		}
		[CompilerGenerated]
		set
		{
			bvTndrJUG8H = value;
		}
	}

	public XYZ Origin
	{
		[CompilerGenerated]
		get
		{
			return sQNndXnukkM;
		}
		[CompilerGenerated]
		set
		{
			sQNndXnukkM = value;
		}
	}

	public SimplePlane(XYZ xyz_2, XYZ xyz_3)
	{
		Normal = xyz_2.Normalize();
		Origin = xyz_3;
	}

	public static SimplePlane SCTndQGubtk(XYZ xyz_2, XYZ xyz_3)
	{
		return new SimplePlane(xyz_2, xyz_3);
	}

	public double vJsnd6bYlIf(XYZ xyz_2)
	{
		return (xyz_2 - Origin).DotProduct(Normal);
	}

	internal static bool Mi6WBpwV4bZNjSR2VJsh()
	{
		return XDVH9PwVEu53MKGBR2y6 == null;
	}
}
