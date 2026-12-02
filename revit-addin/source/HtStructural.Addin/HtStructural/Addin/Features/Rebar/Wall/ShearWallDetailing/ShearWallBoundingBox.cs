using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Wall.ShearWallDetailing;

public class ShearWallBoundingBox
{
	[CompilerGenerated]
	private XYZ vZGnOeb0riG;

	[CompilerGenerated]
	private XYZ qjHnOlW8ha8;

	private static object gwtN2OhpVLe0FgZKZUE1;

	public XYZ MinimumPoint
	{
		[CompilerGenerated]
		get
		{
			return vZGnOeb0riG;
		}
		[CompilerGenerated]
		set
		{
			vZGnOeb0riG = value;
		}
	}

	public XYZ MaximumPoint
	{
		[CompilerGenerated]
		get
		{
			return qjHnOlW8ha8;
		}
		[CompilerGenerated]
		set
		{
			qjHnOlW8ha8 = value;
		}
	}

	public ShearWallBoundingBox(XYZ xyz_2, XYZ xyz_3)
	{
		MinimumPoint = xyz_2;
		MaximumPoint = xyz_3;
	}

	internal static bool wptgKAhpn1j29GyFyMUk()
	{
		return gwtN2OhpVLe0FgZKZUE1 == null;
	}
}
