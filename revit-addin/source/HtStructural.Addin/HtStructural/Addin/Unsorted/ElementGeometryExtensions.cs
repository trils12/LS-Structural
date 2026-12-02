using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Unsorted;

public static class ElementGeometryExtensions
{
	private static object Qe4DY2wVlYIrZrCIDRGr;

	public static XYZ e8unAhAuFKf(this Element element_0, View view_0 = null)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox(view_0);
		if (boundingBoxXYZ == null)
		{
			return null;
		}
		XYZ xYZ = boundingBoxXYZ.Max - boundingBoxXYZ.Min;
		return new XYZ(boundingBoxXYZ.Min.X + xYZ.X / 2.0, boundingBoxXYZ.Min.Y + xYZ.Y / 2.0, boundingBoxXYZ.Min.Z + xYZ.Z / 2.0);
	}

	public static List<Face> QrunAwrpIby(this Element element_0, out Transform transform_0)
	{
		transform_0 = Transform.Identity;
		List<Face> list = new List<Face>();
		Options options = new Options();
		options.ComputeReferences = true;
		options.IncludeNonVisibleObjects = true;
		Document document = element_0.Document;
		options.View = document.ActiveView;
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (!(geometryElement == null))
		{
			foreach (GeometryObject item3 in geometryElement)
			{
				Solid solid = item3 as Solid;
				if (solid == null || solid.Faces.Size == 0 || solid.Edges.Size == 0)
				{
					continue;
				}
				foreach (Face face in solid.Faces)
				{
					list.Add(face);
				}
			}
			if (list.Count < 1)
			{
				foreach (GeometryObject item4 in geometryElement)
				{
					GeometryInstance geometryInstance = item4 as GeometryInstance;
					if (geometryInstance == null)
					{
						continue;
					}
					transform_0 = geometryInstance.Transform;
					GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
					Transform transform = geometryInstance.Transform;
					foreach (GeometryObject item5 in symbolGeometry)
					{
						Solid solid2 = SolidUtils.CreateTransformed(item5 as Solid, transform);
						if (solid2 == null || solid2.Faces.Size == 0)
						{
							continue;
						}
						foreach (Face face2 in solid2.Faces)
						{
							list.Add(face2);
						}
					}
				}
			}
			return list;
		}
		return list;
	}

	public static List<Face> aQKnAQeHdeF(this Element element_0)
	{
		Transform transform_;
		return element_0.QrunAwrpIby(out transform_);
	}

	public static List<Line> Lines(this Element element)
	{
		List<Line> list = new List<Line>();
		Options options = new Options();
		options.ComputeReferences = true;
		options.IncludeNonVisibleObjects = true;
		options.View = element.Document.ActiveView;
		GeometryElement geometryElement = element.get_Geometry(options);
		if (!(geometryElement == null))
		{
			foreach (GeometryObject item2 in geometryElement)
			{
				if (item2 is Line item)
				{
					list.Add(item);
				}
			}
			return list;
		}
		return list;
	}

	public static Solid HdZnA6MPPMa(this Element element_0)
	{
		Solid solid = null;
		foreach (GeometryObject item in element_0.get_Geometry(new Options
		{
			ComputeReferences = true
		}))
		{
			if (item is Solid solid2)
			{
				solid = solid2;
				if (solid.Faces.Size != 0 && solid.Edges.Size != 0)
				{
					return solid;
				}
			}
			if (!(item is GeometryInstance geometryInstance))
			{
				continue;
			}
			foreach (GeometryObject item2 in geometryInstance.GetInstanceGeometry())
			{
				solid = item2 as Solid;
				if (solid != null && solid.Faces.Size != 0 && solid.Edges.Size != 0)
				{
					return solid;
				}
			}
		}
		return solid;
	}

	public static Element CDjnArfIbkV(this Reference reference_0, Document document_0)
	{
		if (reference_0 == null || document_0 == null)
		{
			return null;
		}
		return document_0.GetElement(reference_0.ElementId);
	}

	internal static bool kQyXTRwVMOvS5y4Pci17()
	{
		return Qe4DY2wVlYIrZrCIDRGr == null;
	}
}
