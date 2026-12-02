using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Unsorted;

public static class ElementSectionLoopExtractor
{
	public static List<CurveLoop> zOUndS9TFgS(Element element_0, View view_0)
	{
		if (element_0 == null || view_0 == null)
		{
			return new List<CurveLoop>();
		}
		Options options = new Options
		{
			View = view_0,
			ComputeReferences = true,
			DetailLevel = ViewDetailLevel.Fine,
			IncludeNonVisibleObjects = false
		};
		GeometryElement ienumerable_ = element_0.get_Geometry(options);
		List<CurveLoop> list = new List<CurveLoop>();
		XYZ viewDirection = view_0.ViewDirection;
		XYZ origin = view_0.Origin;
		w2UndWdCtti(ienumerable_, viewDirection, origin, list);
		return list;
	}

	private static void w2UndWdCtti(IEnumerable<GeometryObject> ienumerable_0, XYZ xyz_0, XYZ xyz_1, List<CurveLoop> list_0)
	{
		if (ienumerable_0 == null)
		{
			return;
		}
		foreach (GeometryObject item in ienumerable_0)
		{
			if (!(item is Solid { Volume: >0.0 } solid))
			{
				if (item is GeometryInstance geometryInstance)
				{
					w2UndWdCtti(geometryInstance.GetInstanceGeometry(), xyz_0, xyz_1, list_0);
				}
			}
			else
			{
				RYSnd8R6Gf1(solid, xyz_0, xyz_1, list_0);
			}
		}
	}

	private static void RYSnd8R6Gf1(Solid solid_0, XYZ xyz_0, XYZ xyz_1, List<CurveLoop> list_0)
	{
		foreach (Face face in solid_0.Faces)
		{
			if (!(face is PlanarFace planarFace) || (!planarFace.FaceNormal.IsAlmostEqualTo(xyz_0) && !planarFace.FaceNormal.IsAlmostEqualTo(xyz_0.Negate())))
			{
				continue;
			}
			double num = planarFace.Origin.DotProduct(xyz_0);
			double num2 = xyz_1.DotProduct(xyz_0);
			if (Math.Abs(num - num2) < 0.001)
			{
				IList<CurveLoop> edgesAsCurveLoops = face.GetEdgesAsCurveLoops();
				if (edgesAsCurveLoops != null)
				{
					list_0.AddRange(edgesAsCurveLoops);
				}
			}
		}
	}
}
