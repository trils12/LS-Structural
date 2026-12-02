using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Management.SubcategoryPainter.UI;

internal static class SolidGeometryHelper
{
	internal static object HHP1xkwWmw1cRY9TMtx9;

	internal static Options FeiLhhOuton(bool bool_0)
	{
		return new Options
		{
			ComputeReferences = bool_0,
			IncludeNonVisibleObjects = false,
			DetailLevel = ViewDetailLevel.Fine
		};
	}

	internal static void v8WLhwIDKJr(object object_1, Transform transform_0, List<Solid> list_0)
	{
		if ((GeometryObject)object_1 == null || list_0 == null)
		{
			return;
		}
		foreach (GeometryObject item in (GeometryElement)object_1)
		{
			Solid solid = item as Solid;
			if (!(solid != null))
			{
				GeometryInstance geometryInstance = item as GeometryInstance;
				if (geometryInstance != null)
				{
					Transform transform_1 = ((transform_0 != null && !transform_0.IsIdentity) ? transform_0.Multiply(geometryInstance.Transform) : geometryInstance.Transform);
					v8WLhwIDKJr(geometryInstance.GetSymbolGeometry(), transform_1, list_0);
				}
			}
			else if (solid.Faces.Size > 0 && solid.Volume > 1E-09)
			{
				list_0.Add((transform_0 != null && !transform_0.IsIdentity) ? SolidUtils.CreateTransformed(solid, transform_0) : solid);
			}
		}
	}

	internal static List<Solid> MD0LhQF4Co6(Element element_0, bool bool_0)
	{
		List<Solid> list = new List<Solid>();
		if (element_0 != null)
		{
			try
			{
				v8WLhwIDKJr(element_0.get_Geometry(FeiLhhOuton(bool_0)), null, list);
			}
			catch (Exception ex)
			{
				SubcategoryPainterLogger.Error("Khong doc duoc geometry cua element " + element_0.Id, ex);
			}
			return list;
		}
		return list;
	}

	internal static double dQvLh6QyO9X(object object_1, XYZ xyz_0)
	{
		if ((GeometryObject)object_1 == null || xyz_0 == null)
		{
			return double.MaxValue;
		}
		double num = double.MaxValue;
		foreach (Face face in ((Solid)object_1).Faces)
		{
			try
			{
				IntersectionResult intersectionResult = face.Project(xyz_0);
				if (intersectionResult != null && intersectionResult.Distance < num)
				{
					num = intersectionResult.Distance;
				}
			}
			catch
			{
			}
		}
		return num;
	}

	internal static double k4dLhreRPEJ(List<Solid> list_0, XYZ xyz_0)
	{
		double num = double.MaxValue;
		if (list_0 != null)
		{
			foreach (Solid item in list_0)
			{
				double num2 = dQvLh6QyO9X(item, xyz_0);
				if (num2 < num)
				{
					num = num2;
				}
			}
			return num;
		}
		return num;
	}

	internal static double TotalVolume(List<Solid> solids)
	{
		double num = 0.0;
		if (solids != null)
		{
			foreach (Solid solid in solids)
			{
				num += solid.Volume;
			}
			return num;
		}
		return num;
	}

	internal static bool ySespEwWjoMngbUh9AsA()
	{
		return HHP1xkwWmw1cRY9TMtx9 == null;
	}
}
