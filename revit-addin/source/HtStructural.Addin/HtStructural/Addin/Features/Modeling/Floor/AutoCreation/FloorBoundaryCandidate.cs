using System.Runtime.CompilerServices;
using System.Windows.Shapes;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.Floor.AutoCreation;

public class FloorBoundaryCandidate
{
	[CompilerGenerated]
	private CurveLoop s6L2jHk9Yy;

	[CompilerGenerated]
	private bool DyV2NpgWTt = true;

	[CompilerGenerated]
	private Polygon Yvk2cUFZyk;

	private static object St8VX8h1XsBPXqx903qK;

	public CurveLoop Loop
	{
		[CompilerGenerated]
		get
		{
			return s6L2jHk9Yy;
		}
		[CompilerGenerated]
		set
		{
			s6L2jHk9Yy = value;
		}
	}

	public bool IsSelected
	{
		[CompilerGenerated]
		get
		{
			return DyV2NpgWTt;
		}
		[CompilerGenerated]
		set
		{
			DyV2NpgWTt = value;
		}
	}

	public Polygon PolygonElement
	{
		[CompilerGenerated]
		get
		{
			return Yvk2cUFZyk;
		}
		[CompilerGenerated]
		set
		{
			Yvk2cUFZyk = value;
		}
	}

	internal static bool HwuXQ1h10TgvdVFwpjP6()
	{
		return St8VX8h1XsBPXqx903qK == null;
	}
}
