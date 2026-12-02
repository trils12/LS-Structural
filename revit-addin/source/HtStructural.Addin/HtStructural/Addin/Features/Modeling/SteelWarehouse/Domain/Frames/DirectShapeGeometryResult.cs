using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class DirectShapeGeometryResult
{
	[CompilerGenerated]
	private readonly IList<GeometryObject> MefMH34n63Z;

	[CompilerGenerated]
	private readonly bool DPnMHZtZWsB;

	public IList<GeometryObject> Geometry
	{
		[CompilerGenerated]
		get
		{
			return MefMH34n63Z;
		}
	}

	public bool IsSolid
	{
		[CompilerGenerated]
		get
		{
			return DPnMHZtZWsB;
		}
	}

	public DirectShapeGeometryResult(IList<GeometryObject> ilist_1, bool bool_1)
	{
		MefMH34n63Z = ilist_1;
		DPnMHZtZWsB = bool_1;
	}
}
