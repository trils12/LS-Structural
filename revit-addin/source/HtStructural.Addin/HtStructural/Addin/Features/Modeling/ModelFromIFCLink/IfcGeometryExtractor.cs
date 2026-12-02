using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.ModelFromIFCLink;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class IfcGeometryExtractor
{
	internal static object R1J6gKQQLNHlVAV0EgPG;

	public static List<IfcElementData> FEblGr1shwf(object object_1, List<BuiltInCategory> list_0)
	{
		List<IfcElementData> list = new List<IfcElementData>();
		if (object_1 != null)
		{
			Document linkDocument = ((RevitLinkInstance)object_1).GetLinkDocument();
			if (linkDocument != null)
			{
				Transform totalTransform = ((Instance)object_1).GetTotalTransform();
				LogicalOrFilter filter = new LogicalOrFilter(list_0.Select((BuiltInCategory c) => new ElementCategoryFilter(c)).ToList().Cast<ElementFilter>()
					.ToList());
				foreach (Element item in new FilteredElementCollector(linkDocument).WherePasses(filter).WhereElementIsNotElementType())
				{
					string guid = jJylGuHJab1(item, "IfcGUID") ?? item.UniqueId;
					string name = jJylGuHJab1(item, "IfcName") ?? item.Name;
					string spatialContainer = jJylGuHJab1(item, "IfcSpatialContainer") ?? "";
					Category category = item.Category;
					if (category == null)
					{
						continue;
					}
					if (category.Id.bqynAg4Pog4() == -2001330 || category.Id.bqynAg4Pog4() == -2000100)
					{
						IfcColumnData ifcColumnData2 = ishlGI6bGyM(item, totalTransform);
						if (ifcColumnData2 != null)
						{
							ifcColumnData2.Element = item;
							ifcColumnData2.Guid = guid;
							ifcColumnData2.Name = name;
							ifcColumnData2.SpatialContainer = spatialContainer;
							list.Add(ifcColumnData2);
						}
					}
					else if (category.Id.bqynAg4Pog4() != -2001320)
					{
						if (category.Id.bqynAg4Pog4() == -2000032)
						{
							IfcSlabData ifcSlabData = dwYlGSS44vJ(item, totalTransform);
							if (ifcSlabData != null)
							{
								ifcSlabData.Element = item;
								ifcSlabData.Guid = guid;
								ifcSlabData.Name = name;
								ifcSlabData.SpatialContainer = spatialContainer;
								list.Add(ifcSlabData);
							}
						}
					}
					else
					{
						IfcBeamData ifcBeamData2 = gkKlGy5ayHX(item, totalTransform);
						if (ifcBeamData2 != null)
						{
							ifcBeamData2.Element = item;
							ifcBeamData2.Guid = guid;
							ifcBeamData2.Name = name;
							ifcBeamData2.SpatialContainer = spatialContainer;
							list.Add(ifcBeamData2);
						}
					}
				}
				List<IfcElementData> list2 = new List<IfcElementData>();
				{
					foreach (IfcElementData item2 in list)
					{
						bool flag = false;
						foreach (IfcElementData item3 in list2)
						{
							if (!(item2 is IfcColumnData raqTdZlBO7lI6Slw5ZkH_) || !(item3 is IfcColumnData ifcColumnData_2))
							{
								if (!(item2 is IfcBeamData y2k7MalBFR8hL32Mo2Ue_) || !(item3 is IfcBeamData ifcBeamData_2))
								{
									if (item2 is IfcSlabData ae6LSwlGVkNwHCQkMTvW_ && item3 is IfcSlabData ifcSlabData_2 && Qw4lG2ZD5l3(ae6LSwlGVkNwHCQkMTvW_, ifcSlabData_2))
									{
										flag = true;
										break;
									}
								}
								else if (w3hlG0pS4Ec(y2k7MalBFR8hL32Mo2Ue_, ifcBeamData_2))
								{
									flag = true;
									break;
								}
							}
							else if (W1nlGXyZ774(raqTdZlBO7lI6Slw5ZkH_, ifcColumnData_2))
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							list2.Add(item2);
						}
					}
					return list2;
				}
			}
			return list;
		}
		return list;
	}

	private static bool W1nlGXyZ774(IfcColumnData ifcColumnData_0, IfcColumnData ifcColumnData_1)
	{
		if (new XYZ(ifcColumnData_0.LocationGlobal.X, ifcColumnData_0.LocationGlobal.Y, 0.0).DistanceTo(new XYZ(ifcColumnData_1.LocationGlobal.X, ifcColumnData_1.LocationGlobal.Y, 0.0)) >= 0.15 || !(Math.Abs(ifcColumnData_0.BaseElevationGlobal - ifcColumnData_1.BaseElevationGlobal) < 1.0))
		{
			return false;
		}
		return true;
	}

	private static bool w3hlG0pS4Ec(IfcBeamData ifcBeamData_0, IfcBeamData ifcBeamData_1)
	{
		XYZ endPoint = ifcBeamData_0.LocationCurveGlobal.GetEndPoint(0);
		XYZ endPoint2 = ifcBeamData_0.LocationCurveGlobal.GetEndPoint(1);
		XYZ endPoint3 = ifcBeamData_1.LocationCurveGlobal.GetEndPoint(0);
		XYZ endPoint4 = ifcBeamData_1.LocationCurveGlobal.GetEndPoint(1);
		double num = 0.25;
		bool flag = !(endPoint.DistanceTo(endPoint3) >= num) && endPoint2.DistanceTo(endPoint4) < num;
		bool flag2 = !(endPoint.DistanceTo(endPoint4) >= num) && endPoint2.DistanceTo(endPoint3) < num;
		return flag | flag2;
	}

	private static bool Qw4lG2ZD5l3(IfcSlabData ifcSlabData_0, IfcSlabData ifcSlabData_1)
	{
		if (Math.Abs(ifcSlabData_0.ElevationGlobal - ifcSlabData_1.ElevationGlobal) <= 0.1)
		{
			XYZ xYZ = PjVlGffnQpN(ifcSlabData_0.ProfileGlobal);
			XYZ source = PjVlGffnQpN(ifcSlabData_1.ProfileGlobal);
			return xYZ.DistanceTo(source) < 0.5;
		}
		return false;
	}

	private static XYZ PjVlGffnQpN(IList<CurveLoop> ilist_0)
	{
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return XYZ.Zero;
		}
		double num = 0.0;
		double num2 = 0.0;
		int num3 = 0;
		foreach (Curve item in ilist_0[0])
		{
			XYZ endPoint = item.GetEndPoint(0);
			num += endPoint.X;
			num2 += endPoint.Y;
			num3++;
		}
		if (num3 > 0)
		{
			return new XYZ(num / (double)num3, num2 / (double)num3, 0.0);
		}
		return XYZ.Zero;
	}

	private static IfcColumnData ishlGI6bGyM(Element element_0, Transform transform_0)
	{
		Solid solid = XIclG5OCF48(element_0, out var transform_1);
		if (!(solid == null) && solid.Volume > 0.0)
		{
			IfcColumnData ifcColumnData2 = new IfcColumnData();
			XYZ xYZ = transform_1.BasisX.Normalize();
			XYZ source = transform_1.BasisY.Normalize();
			XYZ source2 = transform_1.BasisZ.Normalize();
			XYZ origin = transform_1.Origin;
			double num = double.MaxValue;
			double num2 = double.MinValue;
			double num3 = double.MaxValue;
			double num4 = double.MinValue;
			double num5 = double.MaxValue;
			double num6 = double.MinValue;
			List<XYZ> list = new List<XYZ>();
			foreach (Face face in solid.Faces)
			{
				foreach (EdgeArray edgeLoop in face.EdgeLoops)
				{
					foreach (Edge item in edgeLoop)
					{
						list.Add(item.AsCurve().GetEndPoint(0));
					}
				}
			}
			foreach (XYZ item2 in list)
			{
				double num7 = (item2 - origin).DotProduct(xYZ);
				double num8 = (item2 - origin).DotProduct(source);
				double num9 = (item2 - origin).DotProduct(source2);
				if (!(num7 >= num))
				{
					num = num7;
				}
				if (!(num7 <= num2))
				{
					num2 = num7;
				}
				if (!(num8 >= num3))
				{
					num3 = num8;
				}
				if (!(num8 <= num4))
				{
					num4 = num8;
				}
				if (!(num9 >= num5))
				{
					num5 = num9;
				}
				if (num9 > num6)
				{
					num6 = num9;
				}
			}
			ifcColumnData2.Width = num2 - num;
			ifcColumnData2.Height = num4 - num3;
			XYZ xYZ2 = new XYZ((num + num2) / 2.0, (num3 + num4) / 2.0, num5);
			XYZ point = transform_1.OfPoint(xYZ2);
			XYZ xYZ3 = transform_0.OfPoint(point);
			XYZ point2 = new XYZ(xYZ2.X, xYZ2.Y, num5);
			XYZ point3 = new XYZ(xYZ2.X, xYZ2.Y, num6);
			ifcColumnData2.BaseElevationGlobal = transform_0.OfPoint(transform_1.OfPoint(point2)).Z;
			ifcColumnData2.TopElevationGlobal = transform_0.OfPoint(transform_1.OfPoint(point3)).Z;
			ifcColumnData2.LocationGlobal = new XYZ(xYZ3.X, xYZ3.Y, ifcColumnData2.BaseElevationGlobal);
			bool isRound = false;
			PlanarFace planarFace = null;
			foreach (Face face2 in solid.Faces)
			{
				if (face2 is PlanarFace planarFace2 && !(planarFace2.FaceNormal.DotProduct(source2) >= -0.9))
				{
					planarFace = planarFace2;
					break;
				}
			}
			if (planarFace != null && planarFace.EdgeLoops.Size > 0 && planarFace.EdgeLoops.get_Item(0).Size > 4 && Math.Abs(ifcColumnData2.Width - ifcColumnData2.Height) < 0.05)
			{
				isRound = true;
			}
			ifcColumnData2.IsRound = isRound;
			ifcColumnData2.Diameter = (ifcColumnData2.Width + ifcColumnData2.Height) / 2.0;
			XYZ xYZ4 = transform_0.OfVector(xYZ).Normalize();
			XYZ source3 = new XYZ(xYZ4.X, xYZ4.Y, 0.0).Normalize();
			double num10 = XYZ.BasisX.AngleTo(source3);
			if (!(XYZ.BasisX.CrossProduct(source3).Z >= 0.0))
			{
				num10 = 0.0 - num10;
			}
			ifcColumnData2.RotationAngle = num10;
			return ifcColumnData2;
		}
		return null;
	}

	private static IfcBeamData gkKlGy5ayHX(Element element_0, Transform transform_0)
	{
		Solid solid = vgvlG8cPbvD(element_0);
		if (solid == null || !(solid.Volume > 0.0))
		{
			return null;
		}
		IfcBeamData ifcBeamData2 = new IfcBeamData();
		XYZ xYZ = XYZ.BasisY;
		double num = 0.0;
		foreach (Face face in solid.Faces)
		{
			if (face is PlanarFace planarFace && Math.Abs(planarFace.FaceNormal.Z) < 0.1 && planarFace.Area > num)
			{
				num = planarFace.Area;
				xYZ = planarFace.FaceNormal;
			}
		}
		XYZ xYZ2 = xYZ.CrossProduct(XYZ.BasisZ).Normalize();
		XYZ source = xYZ2.CrossProduct(XYZ.BasisZ).Normalize();
		XYZ xYZ3 = solid.ComputeCentroid();
		double num2 = double.MaxValue;
		double num3 = double.MinValue;
		double num4 = double.MaxValue;
		double num5 = double.MinValue;
		double num6 = double.MaxValue;
		double num7 = double.MinValue;
		foreach (Face face2 in solid.Faces)
		{
			foreach (EdgeArray edgeLoop in face2.EdgeLoops)
			{
				foreach (Edge item in edgeLoop)
				{
					XYZ endPoint = item.AsCurve().GetEndPoint(0);
					double num8 = (endPoint - xYZ3).DotProduct(xYZ2);
					double num9 = (endPoint - xYZ3).DotProduct(source);
					if (!(num8 >= num2))
					{
						num2 = num8;
					}
					if (!(num8 <= num3))
					{
						num3 = num8;
					}
					if (!(num9 >= num4))
					{
						num4 = num9;
					}
					if (!(num9 <= num5))
					{
						num5 = num9;
					}
					if (!(endPoint.Z >= num6))
					{
						num6 = endPoint.Z;
					}
					if (endPoint.Z > num7)
					{
						num7 = endPoint.Z;
					}
				}
			}
		}
		ifcBeamData2.Width = num5 - num4;
		ifcBeamData2.Height = num7 - num6;
		XYZ xYZ4 = xYZ3 + xYZ2 * num2;
		XYZ xYZ5 = xYZ3 + xYZ2 * num3;
		XYZ xYZ6 = transform_0.OfPoint(new XYZ(xYZ4.X, xYZ4.Y, num7));
		XYZ xYZ7 = transform_0.OfPoint(new XYZ(xYZ5.X, xYZ5.Y, num7));
		ifcBeamData2.LocationCurveGlobal = Line.CreateBound(xYZ6, xYZ7);
		ifcBeamData2.ElevationGlobal = Math.Max(xYZ6.Z, xYZ7.Z);
		return ifcBeamData2;
	}

	private static IfcSlabData dwYlGSS44vJ(Element element_0, Transform transform_0)
	{
		Solid solid = vgvlG8cPbvD(element_0);
		if (solid == null || solid.Volume <= 0.0)
		{
			return null;
		}
		IfcSlabData ifcSlabData = new IfcSlabData();
		double num = double.MaxValue;
		double num2 = double.MinValue;
		foreach (Face face in solid.Faces)
		{
			BoundingBoxUV boundingBox = face.GetBoundingBox();
			XYZ xYZ = face.Evaluate((boundingBox.Min + boundingBox.Max) / 2.0);
			if (!(xYZ.Z >= num))
			{
				num = xYZ.Z;
			}
			if (xYZ.Z > num2)
			{
				num2 = xYZ.Z;
			}
		}
		ifcSlabData.Thickness = num2 - num;
		ifcSlabData.ElevationGlobal = transform_0.OfPoint(new XYZ(0.0, 0.0, num2)).Z;
		PlanarFace planarFace = null;
		double num3 = double.MinValue;
		foreach (Face face2 in solid.Faces)
		{
			if (face2 is PlanarFace planarFace2 && planarFace2.FaceNormal.IsAlmostEqualTo(XYZ.BasisZ) && planarFace2.Origin.Z > num3)
			{
				num3 = planarFace2.Origin.Z;
				planarFace = planarFace2;
			}
		}
		if (planarFace != null)
		{
			IList<CurveLoop> edgesAsCurveLoops = planarFace.GetEdgesAsCurveLoops();
			List<CurveLoop> list = new List<CurveLoop>();
			foreach (CurveLoop item in edgesAsCurveLoops)
			{
				CurveLoop curveLoop = new CurveLoop();
				foreach (Curve item2 in item)
				{
					curveLoop.Append(item2.CreateTransformed(transform_0));
				}
				list.Add(curveLoop);
			}
			ifcSlabData.ProfileGlobal = list;
		}
		return ifcSlabData;
	}

	public static Level xKPlGWBZhhj(Document document_0, double double_0, out double double_1)
	{
		List<Level> list = (from Level l in new FilteredElementCollector(document_0).OfClass(typeof(Level))
			orderby l.Elevation
			select l).ToList();
		Level level = null;
		double num = double.MaxValue;
		foreach (Level item in list)
		{
			double num2 = Math.Abs(item.Elevation - double_0);
			if (num2 < num)
			{
				num = num2;
				level = item;
			}
		}
		double_1 = ((level == null) ? 0.0 : (double_0 - level.Elevation));
		return level;
	}

	private static Solid vgvlG8cPbvD(Element element_0)
	{
		Transform transform_;
		return XIclG5OCF48(element_0, out transform_);
	}

	private static Solid XIclG5OCF48(Element element_0, out Transform transform_0)
	{
		transform_0 = Transform.Identity;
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
		Solid result = null;
		double num = 0.0;
		foreach (GeometryObject item in geometryElement)
		{
			if (!(item is Solid { Volume: >0.0 } solid))
			{
				if (!(item is GeometryInstance geometryInstance))
				{
					continue;
				}
				foreach (GeometryObject item2 in geometryInstance.GetInstanceGeometry())
				{
					if (item2 is Solid { Volume: >0.0 } solid2 && solid2.Volume > num)
					{
						num = solid2.Volume;
						result = solid2;
						transform_0 = geometryInstance.Transform;
					}
				}
			}
			else if (solid.Volume > num)
			{
				num = solid.Volume;
				result = solid;
			}
		}
		if (transform_0.IsIdentity && element_0 is Instance instance)
		{
			transform_0 = instance.GetTransform();
		}
		return result;
	}

	private static string jJylGuHJab1(Element element_0, string string_0)
	{
		Parameter parameter = element_0.LookupParameter(string_0);
		if (parameter == null || !parameter.HasValue)
		{
			return null;
		}
		return parameter.AsString();
	}

	internal static bool ts2lTLQQCCIrorT3UYNY()
	{
		return R1J6gKQQLNHlVAV0EgPG == null;
	}
}
