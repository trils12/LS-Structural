using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Unsorted;

public static class PlanarFaceListExtensions
{
	public static PlanarFace myunPZmSeWs(this List<PlanarFace> list_0, XYZ xyz_0, Transform transform_0)
	{
		return (from x in list_0
			where transform_0.OfVector(x.FaceNormal).qRLndZvBxFg(xyz_0)
			orderby transform_0.OfPoint(x.Origin).DotProduct(xyz_0) descending
			select x).ToList().FirstOrDefault();
	}
}
