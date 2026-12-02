using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.Beam.FromCad;

using Floor = Autodesk.Revit.DB.Floor;
using Parameter = Autodesk.Revit.DB.Parameter;

public static class FloorBeamAlignHelper
{
	private static object nIcg5mwVbckJs4RCp7VK;

	public static bool Fb7nAFykS91(Document document_0, Element element_0, List<FamilyInstance> list_0, double double_0)
	{
		CurveLoop curveLoop = VKNnAp19544(element_0);
		if (curveLoop != null)
		{
			List<Curve> list_1 = curveLoop.ToList();
			list_1 = SFQnFUSu15G(list_1);
			List<Line> list = new List<Line>();
			bool flag = false;
			foreach (Curve item2 in list_1)
			{
				if (item2 is Line line)
				{
					PlanarFace planarFace = RjwnAtdTeB2(line, list_0, double_0);
					if (planarFace != null)
					{
						XYZ endPoint = line.GetEndPoint(0);
						XYZ endPoint2 = line.GetEndPoint(1);
						XYZ faceNormal = planarFace.FaceNormal;
						XYZ origin = planarFace.Origin;
						double num = (endPoint - origin).DotProduct(faceNormal);
						XYZ xYZ = endPoint - num * faceNormal;
						double num2 = (endPoint2 - origin).DotProduct(faceNormal);
						XYZ xYZ2 = endPoint2 - num2 * faceNormal;
						if (Math.Abs(num) < double_0 && Math.Abs(num2) < double_0 && xYZ.DistanceTo(xYZ2) > 0.005)
						{
							Line item = Line.CreateBound(xYZ, xYZ2);
							list.Add(item);
							flag = true;
							continue;
						}
					}
					list.Add(line);
				}
				else
				{
					list.Add(null);
				}
			}
			if (flag)
			{
				return MSGnAdu8CUs(document_0, element_0, list_1, list);
			}
			return false;
		}
		return false;
	}

	public static bool fVonAYgcoJ5(Document document_0, Element element_0, Reference reference_0, PlanarFace planarFace_0, double double_0)
	{
		CurveLoop curveLoop = VKNnAp19544(element_0);
		if (curveLoop != null)
		{
			List<Curve> list = curveLoop.ToList();
			List<Line> list2 = new List<Line>();
			bool flag = false;
			if (!(document_0.GetElement(reference_0).GetGeometryObjectFromReference(reference_0) is Edge edge))
			{
				return false;
			}
			Curve curve = edge.AsCurve();
			XYZ xYZ = (curve.GetEndPoint(0) + curve.GetEndPoint(1)) / 2.0;
			int num = -1;
			for (int i = 0; i < list.Count; i++)
			{
				XYZ xYZ2 = (list[i].GetEndPoint(0) + list[i].GetEndPoint(1)) / 2.0;
				if (Math.Sqrt(Math.Pow(xYZ2.X - xYZ.X, 2.0) + Math.Pow(xYZ2.Y - xYZ.Y, 2.0)) < Math.Max(1.0, double_0))
				{
					num = i;
					break;
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				Curve curve2 = list[j];
				if (j != num || !(curve2 is Line line))
				{
					list2.Add(curve2 as Line);
					continue;
				}
				XYZ endPoint = line.GetEndPoint(0);
				XYZ endPoint2 = line.GetEndPoint(1);
				XYZ faceNormal = planarFace_0.FaceNormal;
				XYZ origin = planarFace_0.Origin;
				double num2 = (endPoint - origin).DotProduct(faceNormal);
				XYZ xYZ3 = endPoint - num2 * faceNormal;
				double num3 = (endPoint2 - origin).DotProduct(faceNormal);
				XYZ xYZ4 = endPoint2 - num3 * faceNormal;
				if (!(xYZ3.DistanceTo(xYZ4) > 0.005))
				{
					list2.Add(line);
					continue;
				}
				Line item = Line.CreateBound(xYZ3, xYZ4);
				list2.Add(item);
				flag = true;
			}
			if (flag)
			{
				return MSGnAdu8CUs(document_0, element_0, list, list2);
			}
			return false;
		}
		return false;
	}

	private static bool MSGnAdu8CUs(Document document_0, Element element_0, List<Curve> list_0, List<Line> list_1)
	{
		List<XYZ> list = new List<XYZ>();
		for (int i = 0; i < list_0.Count; i++)
		{
			Line line = list_1[i];
			Line line2 = list_1[(i + 1) % list_0.Count];
			if (line == null)
			{
				line = list_0[i] as Line;
			}
			if (line2 == null)
			{
				line2 = list_0[(i + 1) % list_0.Count] as Line;
			}
			if (!(line != null) || !(line2 != null))
			{
				list.Add(list_0[(i + 1) % list_0.Count].GetEndPoint(0));
				continue;
			}
			XYZ xYZ = EdNnFsDS6NI(line, line2);
			if (xYZ == null)
			{
				list.Add(line.GetEndPoint(1));
			}
			else
			{
				list.Add(new XYZ(xYZ.X, xYZ.Y, list_0[i].GetEndPoint(0).Z));
			}
		}
		List<Curve> list2 = new List<Curve>();
		for (int j = 0; j < list.Count; j++)
		{
			XYZ xYZ2 = list[j];
			XYZ xYZ3 = list[(j + 1) % list.Count];
			if (!(xYZ2.DistanceTo(xYZ3) > 0.005))
			{
				continue;
			}
			Curve curve = list_0[j];
			if (!(curve is Line))
			{
				XYZ endPoint = curve.GetEndPoint(0);
				XYZ endPoint2 = curve.GetEndPoint(1);
				if (!xYZ2.IsAlmostEqualTo(endPoint, 0.01) || !xYZ3.IsAlmostEqualTo(endPoint2, 0.01))
				{
					if (!(curve is Arc arc))
					{
						list2.Add(Line.CreateBound(xYZ2, xYZ3));
						continue;
					}
					try
					{
						XYZ pointOnArc = arc.Evaluate(0.5, normalized: true);
						list2.Add(Arc.Create(xYZ2, xYZ3, pointOnArc));
					}
					catch
					{
						list2.Add(Line.CreateBound(xYZ2, xYZ3));
					}
				}
				else
				{
					list2.Add(curve);
				}
			}
			else
			{
				list2.Add(Line.CreateBound(xYZ2, xYZ3));
			}
		}
		if (list2.Count >= 3)
		{
			CurveLoop item = CurveLoop.Create(list2);
			try
			{
				ElementId levelId = element_0.LevelId;
				ElementId typeId = element_0.GetTypeId();
				double value = element_0.get_Parameter(BuiltInParameter.FLOOR_HEIGHTABOVELEVEL_PARAM).AsDouble();
				Floor floor = Floor.Create(document_0, new List<CurveLoop> { item }, typeId, levelId);
				((Element)floor).get_Parameter(BuiltInParameter.FLOOR_HEIGHTABOVELEVEL_PARAM).Set(value);
				dlgnFHtdv5Y(element_0, floor);
				document_0.Delete(element_0.Id);
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}
		return false;
	}

	private static CurveLoop VKNnAp19544(Element element_0)
	{
		Options options = new Options
		{
			DetailLevel = ViewDetailLevel.Fine,
			ComputeReferences = true
		};
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (geometryElement == null)
		{
			return null;
		}
		foreach (GeometryObject item in geometryElement)
		{
			if (!(item is Solid { Volume: >0.0 } solid))
			{
				continue;
			}
			foreach (Face face in solid.Faces)
			{
				if (face is PlanarFace planarFace && !(planarFace.FaceNormal.Z <= 0.5))
				{
					return (from l in planarFace.GetEdgesAsCurveLoops()
						orderby l.GetExactLength() descending
						select l).FirstOrDefault();
				}
			}
			foreach (Face face2 in solid.Faces)
			{
				if (face2 is PlanarFace planarFace2 && !(planarFace2.FaceNormal.Z >= -0.5))
				{
					return (from l in planarFace2.GetEdgesAsCurveLoops()
						orderby l.GetExactLength() descending
						select l).FirstOrDefault();
				}
			}
		}
		return null;
	}

	private static PlanarFace RjwnAtdTeB2(Curve curve_0, List<FamilyInstance> list_0, double double_0)
	{
		XYZ endPoint = curve_0.GetEndPoint(0);
		XYZ endPoint2 = curve_0.GetEndPoint(1);
		XYZ xYZ = (endPoint + endPoint2) / 2.0;
		XYZ xYZ2 = (endPoint2 - endPoint).Normalize();
		XYZ xYZ3 = new XYZ(0.0 - xYZ2.Y, xYZ2.X, 0.0).Normalize();
		XYZ endpoint = xYZ - xYZ3 * double_0;
		XYZ endpoint2 = xYZ + xYZ3 * double_0;
		Line curve_1 = Line.CreateBound(endpoint, endpoint2);
		PlanarFace result = null;
		double double_1 = double.MaxValue;
		foreach (FamilyInstance item in list_0)
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				continue;
			}
			XYZ xyz_ = boundingBoxXYZ.Min - new XYZ(double_0, double_0, double_0);
			XYZ xyz_2 = boundingBoxXYZ.Max + new XYZ(double_0, double_0, double_0);
			if (!hmnnFnrXyHg(endPoint, endPoint2, xyz_, xyz_2))
			{
				continue;
			}
			Options options = new Options
			{
				DetailLevel = ViewDetailLevel.Fine,
				ComputeReferences = true
			};
			GeometryElement geometryElement = ((Element)item).get_Geometry(options);
			if (geometryElement == null)
			{
				continue;
			}
			foreach (GeometryObject item2 in geometryElement)
			{
				if (!(item2 is Solid { Volume: >0.0 } solid))
				{
					if (!(item2 is GeometryInstance geometryInstance))
					{
						continue;
					}
					foreach (GeometryObject item3 in geometryInstance.GetInstanceGeometry())
					{
						if (item3 is Solid { Volume: >0.0 } solid2)
						{
							PlanarFace planarFace = aFInAziketh(solid2, curve_1, xYZ, xYZ2, ref double_1);
							if (planarFace != null)
							{
								result = planarFace;
							}
						}
					}
				}
				else
				{
					PlanarFace planarFace2 = aFInAziketh(solid, curve_1, xYZ, xYZ2, ref double_1);
					if (planarFace2 != null)
					{
						result = planarFace2;
					}
				}
			}
		}
		return result;
	}

	private static PlanarFace aFInAziketh(Solid solid_0, Curve curve_0, XYZ xyz_0, XYZ xyz_1, ref double double_0)
	{
		SolidCurveIntersection solidCurveIntersection = solid_0.IntersectWithCurve(curve_0, new SolidCurveIntersectionOptions());
		if (solidCurveIntersection.SegmentCount != 0)
		{
			PlanarFace result = null;
			for (int i = 0; i < solidCurveIntersection.SegmentCount; i++)
			{
				Curve curveSegment = solidCurveIntersection.GetCurveSegment(i);
				XYZ endPoint = curveSegment.GetEndPoint(0);
				XYZ endPoint2 = curveSegment.GetEndPoint(1);
				double num = endPoint.DistanceTo(xyz_0);
				double num2 = endPoint2.DistanceTo(xyz_0);
				XYZ xyz_2 = ((num >= num2) ? endPoint2 : endPoint);
				double num3 = Math.Min(num, num2);
				if (!(num3 >= double_0))
				{
					PlanarFace planarFace = InGnFVDXmjZ(solid_0, xyz_2, xyz_1);
					if (planarFace != null)
					{
						double_0 = num3;
						result = planarFace;
					}
				}
			}
			return result;
		}
		return null;
	}

	private static PlanarFace InGnFVDXmjZ(Solid solid_0, XYZ xyz_0, XYZ xyz_1)
	{
		foreach (Face face in solid_0.Faces)
		{
			if (face is PlanarFace planarFace)
			{
				IntersectionResult intersectionResult = planarFace.Project(xyz_0);
				if (intersectionResult != null && intersectionResult.Distance < 0.001 && !(Math.Abs(planarFace.FaceNormal.Z) > 0.1) && !(Math.Abs(planarFace.FaceNormal.DotProduct(xyz_1)) >= 0.2))
				{
					return planarFace;
				}
			}
		}
		return null;
	}

	private static bool hmnnFnrXyHg(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3)
	{
		double num = Math.Min(xyz_0.X, xyz_1.X);
		double num2 = Math.Max(xyz_0.X, xyz_1.X);
		double num3 = Math.Min(xyz_0.Y, xyz_1.Y);
		double num4 = Math.Max(xyz_0.Y, xyz_1.Y);
		if (!(num2 >= xyz_2.X) || num > xyz_3.X)
		{
			return false;
		}
		if (num4 < xyz_2.Y || num3 > xyz_3.Y)
		{
			return false;
		}
		return true;
	}

	private static XYZ EdNnFsDS6NI(Curve curve_0, Curve curve_1)
	{
		XYZ endPoint = curve_0.GetEndPoint(0);
		XYZ xYZ = (curve_0.GetEndPoint(1) - endPoint).Normalize();
		XYZ endPoint2 = curve_1.GetEndPoint(0);
		XYZ xYZ2 = (curve_1.GetEndPoint(1) - endPoint2).Normalize();
		double num = xYZ.X * xYZ2.Y - xYZ.Y * xYZ2.X;
		if (Math.Abs(num) >= 1E-09)
		{
			double num2 = ((endPoint2.X - endPoint.X) * xYZ2.Y - (endPoint2.Y - endPoint.Y) * xYZ2.X) / num;
			return endPoint + num2 * xYZ;
		}
		return null;
	}

	private static void dlgnFHtdv5Y(Element element_0, Element element_1)
	{
		foreach (Parameter parameter3 in element_0.Parameters)
		{
			if (parameter3.IsReadOnly || element_1.get_Parameter(parameter3.Definition) == null)
			{
				continue;
			}
			try
			{
				Parameter parameter2 = element_1.get_Parameter(parameter3.Definition);
				if (parameter2 != null && !parameter2.IsReadOnly)
				{
					switch (parameter3.StorageType)
					{
					case StorageType.Integer:
						parameter2.Set(parameter3.AsInteger());
						break;
					case StorageType.String:
						parameter2.Set(parameter3.AsString());
						break;
					case StorageType.ElementId:
						parameter2.Set(parameter3.AsElementId());
						break;
					case StorageType.Double:
						parameter2.Set(parameter3.AsDouble());
						break;
					}
				}
			}
			catch
			{
			}
		}
	}

	private static List<Curve> SFQnFUSu15G(List<Curve> list_0)
	{
		if (list_0.Count >= 2)
		{
			List<Curve> list = new List<Curve>();
			Curve curve = list_0[0];
			for (int i = 1; i < list_0.Count; i++)
			{
				Curve curve2 = list_0[i];
				if (!e26nFLwdJRG(curve, curve2))
				{
					list.Add(curve);
					curve = curve2;
				}
				else
				{
					curve = Line.CreateBound(curve.GetEndPoint(0), curve2.GetEndPoint(1));
				}
			}
			list.Add(curve);
			if (list.Count > 1 && e26nFLwdJRG(list.Last(), list.First()))
			{
				Curve curve3 = list.Last();
				Curve curve4 = list.First();
				list[0] = Line.CreateBound(curve3.GetEndPoint(0), curve4.GetEndPoint(1));
				list.RemoveAt(list.Count - 1);
			}
			return list;
		}
		return list_0;
	}

	private static bool e26nFLwdJRG(object object_1, object object_2)
	{
		if (!(object_1 is Line line) || !(object_2 is Line line2))
		{
			return false;
		}
		XYZ xYZ = (line.GetEndPoint(1) - line.GetEndPoint(0)).Normalize();
		XYZ source = (line2.GetEndPoint(1) - line2.GetEndPoint(0)).Normalize();
		return xYZ.IsAlmostEqualTo(source, 0.01);
	}

	internal static bool sIJXsbwVvBjqWmU65Kpt()
	{
		return nIcg5mwVbckJs4RCp7VK == null;
	}
}
