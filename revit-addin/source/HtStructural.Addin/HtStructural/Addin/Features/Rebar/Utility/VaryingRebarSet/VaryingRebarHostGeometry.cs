using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Utility.VaryingRebarSet;

internal sealed class VaryingRebarHostGeometry
{
	[CompilerGenerated]
	private PlanarFace x01esKOxEfJ;

	[CompilerGenerated]
	private IList<Curve> nZJesEThK8h;

	[CompilerGenerated]
	private IList<ConstraintFaceInfo> FdKes4h3LdV;

	[CompilerGenerated]
	private double SFfesoR6pPM;

	[CompilerGenerated]
	private double I5LeskJHtVg;

	[CompilerGenerated]
	private XYZ NdeesArBElb;

	[CompilerGenerated]
	private int nmQesFefteX;

	private static object I0FQQjQlLuseiI12XkK2;

	public PlanarFace TopFace
	{
		[CompilerGenerated]
		get
		{
			return x01esKOxEfJ;
		}
		[CompilerGenerated]
		set
		{
			x01esKOxEfJ = value;
		}
	}

	public IList<Curve> OuterBoundary
	{
		[CompilerGenerated]
		get
		{
			return nZJesEThK8h;
		}
		[CompilerGenerated]
		set
		{
			nZJesEThK8h = value;
		}
	}

	public IList<ConstraintFaceInfo> ConstraintFaces
	{
		[CompilerGenerated]
		get
		{
			return FdKes4h3LdV;
		}
		[CompilerGenerated]
		set
		{
			FdKes4h3LdV = value;
		}
	}

	public double TopElevation
	{
		[CompilerGenerated]
		get
		{
			return SFfesoR6pPM;
		}
		[CompilerGenerated]
		set
		{
			SFfesoR6pPM = value;
		}
	}

	public double BottomElevation
	{
		[CompilerGenerated]
		get
		{
			return I5LeskJHtVg;
		}
		[CompilerGenerated]
		set
		{
			I5LeskJHtVg = value;
		}
	}

	public XYZ PlanCenter
	{
		[CompilerGenerated]
		get
		{
			return NdeesArBElb;
		}
		[CompilerGenerated]
		set
		{
			NdeesArBElb = value;
		}
	}

	public int JoinedBeamCount
	{
		[CompilerGenerated]
		get
		{
			return nmQesFefteX;
		}
		[CompilerGenerated]
		set
		{
			nmQesFefteX = value;
		}
	}

	internal static bool sIHWtHQlCvmjqUNeHiij()
	{
		return I0FQQjQlLuseiI12XkK2 == null;
	}
}
