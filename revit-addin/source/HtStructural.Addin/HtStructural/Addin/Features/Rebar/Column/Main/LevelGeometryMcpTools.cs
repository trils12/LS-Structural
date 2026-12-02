#define TRACE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class LevelGeometryMcpTools
{
	private static object q3JBuCwqP9xPPCdK01uN;

	[McpToolAttribute("revit_get_levels", "Lay danh sach cac Level trong mo hinh (Bao gom ID, Ten va Cao do Metric)", "{\"type\":\"object\",\"properties\":{}}")]
	private void nK4LYrVU2yY(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		List<Level> list = (from Level l in new FilteredElementCollector(document_0).OfClass(typeof(Level))
			orderby l.Elevation
			select l).ToList();
		JArray jArray = new JArray();
		foreach (Level item2 in list)
		{
			JObject item = new JObject
			{
				["name"] = item2.Name,
				["id"] = item2.Id.Value,
				["elevation"] = McpUnitHelper.NaILKiM0nmS(item2.Elevation)
			};
			jArray.Add(item);
		}
		mcpToolResult_0.Data["levels"] = jArray;
		mcpToolResult_0.Success = true;
	}

	[McpToolAttribute("revit_get_element_geometry", "Lay thong tin Bounding Box va Location cua mot Element (Tra ve he toa do Metric)", "{\"type\":\"object\",\"properties\":{\"elementId\":{\"type\":\"integer\"}},\"required\":[\"elementId\"]}")]
	private void XpiLYXbPX90(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ElementId id = ElementIdCompat.KSInAEUoaV8(jobject_0["elementId"].Value<int>());
			Element element = document_0.GetElement(id);
			if (element != null)
			{
				JObject jObject = new JObject();
				if (!(element.Location is LocationPoint locationPoint))
				{
					if (element.Location is LocationCurve { Curve: var curve })
					{
						jObject["locationType"] = curve.GetType().Name;
						int num = 30;
						JArray jArray = new JArray();
						for (int i = 0; i <= num; i++)
						{
							double parameter = (double)i / (double)num;
							XYZ xYZ = curve.Evaluate(parameter, normalized: true);
							XYZ xYZ2 = curve.ComputeDerivatives(parameter, normalized: true).BasisX.Normalize();
							JObject item = new JObject
							{
								["x"] = McpUnitHelper.NaILKiM0nmS(xYZ.X),
								["y"] = McpUnitHelper.NaILKiM0nmS(xYZ.Y),
								["z"] = McpUnitHelper.NaILKiM0nmS(xYZ.Z),
								["tx"] = xYZ2.X,
								["ty"] = xYZ2.Y,
								["tz"] = xYZ2.Z
							};
							jArray.Add(item);
						}
						jObject["path"] = jArray;
						XYZ endPoint = curve.GetEndPoint(0);
						XYZ endPoint2 = curve.GetEndPoint(1);
						jObject["start_x"] = McpUnitHelper.NaILKiM0nmS(endPoint.X);
						jObject["start_y"] = McpUnitHelper.NaILKiM0nmS(endPoint.Y);
						jObject["start_z"] = McpUnitHelper.NaILKiM0nmS(endPoint.Z);
						jObject["end_x"] = McpUnitHelper.NaILKiM0nmS(endPoint2.X);
						jObject["end_y"] = McpUnitHelper.NaILKiM0nmS(endPoint2.Y);
						jObject["end_z"] = McpUnitHelper.NaILKiM0nmS(endPoint2.Z);
						if (curve is Arc arc)
						{
							XYZ xYZ3 = curve.Evaluate(0.5, normalized: true);
							jObject["mid_x"] = McpUnitHelper.NaILKiM0nmS(xYZ3.X);
							jObject["mid_y"] = McpUnitHelper.NaILKiM0nmS(xYZ3.Y);
							jObject["mid_z"] = McpUnitHelper.NaILKiM0nmS(xYZ3.Z);
							XYZ center = arc.Center;
							jObject["center_x"] = McpUnitHelper.NaILKiM0nmS(center.X);
							jObject["center_y"] = McpUnitHelper.NaILKiM0nmS(center.Y);
							jObject["center_z"] = McpUnitHelper.NaILKiM0nmS(center.Z);
							jObject["radius"] = McpUnitHelper.NaILKiM0nmS(arc.Radius);
							jObject["x_dir_x"] = arc.XDirection.X;
							jObject["x_dir_y"] = arc.XDirection.Y;
							jObject["x_dir_z"] = arc.XDirection.Z;
							jObject["y_dir_x"] = arc.YDirection.X;
							jObject["y_dir_y"] = arc.YDirection.Y;
							jObject["y_dir_z"] = arc.YDirection.Z;
						}
					}
					else if (!(element is AnalyticalMember analyticalMember))
					{
						if (element is AnalyticalPanel analyticalPanel)
						{
							CurveLoop outerContour = analyticalPanel.GetOuterContour();
							jObject["locationType"] = "AnalyticalPanel";
							JArray jArray2 = new JArray();
							foreach (Curve item5 in outerContour)
							{
								XYZ endPoint3 = item5.GetEndPoint(0);
								JObject item2 = new JObject
								{
									["x"] = McpUnitHelper.NaILKiM0nmS(endPoint3.X),
									["y"] = McpUnitHelper.NaILKiM0nmS(endPoint3.Y),
									["z"] = McpUnitHelper.NaILKiM0nmS(endPoint3.Z)
								};
								jArray2.Add(item2);
							}
							jObject["loop"] = jArray2;
							JArray jArray3 = new JArray();
							ISet<ElementId> analyticalOpeningsIds = analyticalPanel.GetAnalyticalOpeningsIds();
							if (analyticalOpeningsIds != null && analyticalOpeningsIds.Count > 0)
							{
								foreach (ElementId item6 in analyticalOpeningsIds)
								{
									if (!(document_0.GetElement(item6) is AnalyticalOpening analyticalOpening))
									{
										continue;
									}
									CurveLoop outerContour2 = analyticalOpening.GetOuterContour();
									JArray jArray4 = new JArray();
									foreach (Curve item7 in outerContour2)
									{
										XYZ endPoint4 = item7.GetEndPoint(0);
										JObject item3 = new JObject
										{
											["x"] = McpUnitHelper.NaILKiM0nmS(endPoint4.X),
											["y"] = McpUnitHelper.NaILKiM0nmS(endPoint4.Y),
											["z"] = McpUnitHelper.NaILKiM0nmS(endPoint4.Z)
										};
										jArray4.Add(item3);
									}
									jArray3.Add(jArray4);
								}
							}
							jObject["openings"] = jArray3;
							int num2 = -1;
							ElementId elementId = winLYf3XAE5(analyticalPanel, document_0);
							if (elementId != null && elementId != ElementId.InvalidElementId)
							{
								num2 = (int)elementId.Value;
							}
							jObject["physicalId"] = num2;
						}
						else if (element is PointLoad pointLoad)
						{
							jObject["locationType"] = "PointLoad";
							XYZ point = pointLoad.Point;
							jObject["x"] = McpUnitHelper.NaILKiM0nmS(point.X);
							jObject["y"] = McpUnitHelper.NaILKiM0nmS(point.Y);
							jObject["z"] = McpUnitHelper.NaILKiM0nmS(point.Z);
							int num3 = -1;
							if (pointLoad.HostElementId != null && pointLoad.HostElementId != ElementId.InvalidElementId)
							{
								num3 = (int)pointLoad.HostElementId.Value;
							}
							jObject["hostElementId"] = num3;
						}
						else if (element is LineLoad lineLoad)
						{
							jObject["locationType"] = "LineLoad";
							XYZ startPoint = lineLoad.StartPoint;
							XYZ endPoint5 = lineLoad.EndPoint;
							jObject["start_x"] = McpUnitHelper.NaILKiM0nmS(startPoint.X);
							jObject["start_y"] = McpUnitHelper.NaILKiM0nmS(startPoint.Y);
							jObject["start_z"] = McpUnitHelper.NaILKiM0nmS(startPoint.Z);
							jObject["end_x"] = McpUnitHelper.NaILKiM0nmS(endPoint5.X);
							jObject["end_y"] = McpUnitHelper.NaILKiM0nmS(endPoint5.Y);
							jObject["end_z"] = McpUnitHelper.NaILKiM0nmS(endPoint5.Z);
							int num4 = -1;
							if (lineLoad.HostElementId != null && lineLoad.HostElementId != ElementId.InvalidElementId)
							{
								num4 = (int)lineLoad.HostElementId.Value;
							}
							jObject["hostElementId"] = num4;
						}
						else if (element is AreaLoad areaLoad)
						{
							jObject["locationType"] = "AreaLoad";
							IList<CurveLoop> loops = areaLoad.GetLoops();
							JArray jArray5 = new JArray();
							if (loops != null && loops.Count > 0)
							{
								foreach (Curve item8 in loops[0])
								{
									XYZ endPoint6 = item8.GetEndPoint(0);
									JObject item4 = new JObject
									{
										["x"] = McpUnitHelper.NaILKiM0nmS(endPoint6.X),
										["y"] = McpUnitHelper.NaILKiM0nmS(endPoint6.Y),
										["z"] = McpUnitHelper.NaILKiM0nmS(endPoint6.Z)
									};
									jArray5.Add(item4);
								}
							}
							jObject["loop"] = jArray5;
							int num5 = -1;
							if (areaLoad.HostElementId != null && areaLoad.HostElementId != ElementId.InvalidElementId)
							{
								num5 = (int)areaLoad.HostElementId.Value;
							}
							jObject["hostElementId"] = num5;
						}
					}
					else
					{
						Curve curve2 = analyticalMember.GetCurve();
						jObject["locationType"] = "AnalyticalMember";
						XYZ endPoint7 = curve2.GetEndPoint(0);
						XYZ endPoint8 = curve2.GetEndPoint(1);
						jObject["start_x"] = McpUnitHelper.NaILKiM0nmS(endPoint7.X);
						jObject["start_y"] = McpUnitHelper.NaILKiM0nmS(endPoint7.Y);
						jObject["start_z"] = McpUnitHelper.NaILKiM0nmS(endPoint7.Z);
						jObject["end_x"] = McpUnitHelper.NaILKiM0nmS(endPoint8.X);
						jObject["end_y"] = McpUnitHelper.NaILKiM0nmS(endPoint8.Y);
						jObject["end_z"] = McpUnitHelper.NaILKiM0nmS(endPoint8.Z);
						int num6 = -1;
						ElementId elementId2 = winLYf3XAE5(analyticalMember, document_0);
						if (elementId2 != null && elementId2 != ElementId.InvalidElementId)
						{
							num6 = (int)elementId2.Value;
						}
						jObject["physicalId"] = num6;
					}
				}
				else
				{
					jObject["locationType"] = "Point";
					jObject["x"] = McpUnitHelper.NaILKiM0nmS(locationPoint.Point.X);
					jObject["y"] = McpUnitHelper.NaILKiM0nmS(locationPoint.Point.Y);
					jObject["z"] = McpUnitHelper.NaILKiM0nmS(locationPoint.Point.Z);
					jObject["rotation"] = locationPoint.Rotation;
				}
				BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox(document_0.ActiveView);
				if (boundingBoxXYZ != null)
				{
					JObject value = new JObject
					{
						["min_x"] = McpUnitHelper.NaILKiM0nmS(boundingBoxXYZ.Min.X),
						["min_y"] = McpUnitHelper.NaILKiM0nmS(boundingBoxXYZ.Min.Y),
						["min_z"] = McpUnitHelper.NaILKiM0nmS(boundingBoxXYZ.Min.Z),
						["max_x"] = McpUnitHelper.NaILKiM0nmS(boundingBoxXYZ.Max.X),
						["max_y"] = McpUnitHelper.NaILKiM0nmS(boundingBoxXYZ.Max.Y),
						["max_z"] = McpUnitHelper.NaILKiM0nmS(boundingBoxXYZ.Max.Z)
					};
					jObject["boundingBox"] = value;
				}
				mcpToolResult_0.Data["geometry"] = jObject;
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Khong tim thay Element.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi lay Geometry: " + ex.Message + "\n" + ex.StackTrace;
		}
	}

	[McpToolAttribute("revit_get_grids", "Lay danh sach tat ca luoi truc (Grids) trong du an, kem theo thong tin ve Curve va Reference", "{\"type\":\"object\",\"properties\":{}}")]
	private void HL5LY0uKQs6(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		List<Grid> list = (from Grid g in new FilteredElementCollector(document_0).OfClass(typeof(Grid))
			orderby g.Name
			select g).ToList();
		JArray jArray = new JArray();
		foreach (Grid item in list)
		{
			JObject jObject = new JObject
			{
				["name"] = item.Name,
				["id"] = item.Id.Value
			};
			if (item.Curve is Line line)
			{
				XYZ endPoint = line.GetEndPoint(0);
				XYZ endPoint2 = line.GetEndPoint(1);
				jObject["start_x"] = McpUnitHelper.NaILKiM0nmS(endPoint.X);
				jObject["start_y"] = McpUnitHelper.NaILKiM0nmS(endPoint.Y);
				jObject["start_z"] = McpUnitHelper.NaILKiM0nmS(endPoint.Z);
				jObject["end_x"] = McpUnitHelper.NaILKiM0nmS(endPoint2.X);
				jObject["end_y"] = McpUnitHelper.NaILKiM0nmS(endPoint2.Y);
				jObject["end_z"] = McpUnitHelper.NaILKiM0nmS(endPoint2.Z);
			}
			try
			{
				Reference reference = item.Curve.Reference;
				if (reference != null)
				{
					jObject["stableReference"] = reference.ConvertToStableRepresentation(document_0);
				}
			}
			catch
			{
			}
			jArray.Add(jObject);
		}
		mcpToolResult_0.Data["grids"] = jArray;
		mcpToolResult_0.Success = true;
	}

	[McpToolAttribute("revit_get_active_view_info", "Lay thong tin Vector cua View hien tai (Right, Up, ViewDirection) va ti le ban ve de phuc vu tinh toan vi tri dat Dim", "{\"type\":\"object\",\"properties\":{}}")]
	private void Fe4LY2lL7wb(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		View view = McpUnitHelper.kqXLKeHpk57(jobject_0, document_0);
		if (view != null)
		{
			JObject value = new JObject
			{
				["name"] = view.Name,
				["scale"] = view.Scale,
				["viewDirection_x"] = view.ViewDirection.X,
				["viewDirection_y"] = view.ViewDirection.Y,
				["viewDirection_z"] = view.ViewDirection.Z,
				["upDirection_x"] = view.UpDirection.X,
				["upDirection_y"] = view.UpDirection.Y,
				["upDirection_z"] = view.UpDirection.Z,
				["rightDirection_x"] = view.RightDirection.X,
				["rightDirection_y"] = view.RightDirection.Y,
				["rightDirection_z"] = view.RightDirection.Z,
				["origin_x"] = McpUnitHelper.NaILKiM0nmS(view.Origin.X),
				["origin_y"] = McpUnitHelper.NaILKiM0nmS(view.Origin.Y),
				["origin_z"] = McpUnitHelper.NaILKiM0nmS(view.Origin.Z)
			};
			mcpToolResult_0.Data["viewInfo"] = value;
			mcpToolResult_0.Success = true;
		}
		else
		{
			mcpToolResult_0.Error = "Khong tim thay View.";
		}
	}

	private ElementId winLYf3XAE5(Element element_0, Document document_0)
	{
		try
		{
			Type type = typeof(Element).Assembly.GetType("Autodesk.Revit.DB.Structure.AnalyticalToPhysicalAssociationManager") ?? typeof(Rebar).Assembly.GetType("Autodesk.Revit.DB.Structure.AnalyticalToPhysicalAssociationManager");
			if (type != null)
			{
				MethodInfo method = type.GetMethod("GetAnalyticalToPhysicalAssociationManager", new Type[1] { typeof(Document) });
				if (method != null)
				{
					object obj = method.Invoke(null, new object[1] { document_0 });
					if (obj != null)
					{
						MethodInfo method2 = type.GetMethod("GetAssociatedElementIds", new Type[1] { typeof(ElementId) });
						if (method2 != null && method2.Invoke(obj, new object[1] { element_0.Id }) is ICollection<ElementId> { Count: >0 } collection)
						{
							return collection.First();
						}
					}
				}
			}
			MethodInfo method3 = element_0.GetType().GetMethod("GetAssociatedElementId");
			if (method3 != null && method3.Invoke(element_0, null) is ElementId elementId && elementId != ElementId.InvalidElementId)
			{
				return elementId;
			}
			if (!(element_0 is AnalyticalMember analyticalMember))
			{
				if (element_0 is AnalyticalPanel analyticalPanel)
				{
					CurveLoop outerContour = analyticalPanel.GetOuterContour();
					if (outerContour != null)
					{
						double num = 0.0;
						double num2 = 0.0;
						double num3 = 0.0;
						int num4 = 0;
						foreach (Curve item in outerContour)
						{
							XYZ endPoint = item.GetEndPoint(0);
							num += endPoint.X;
							num2 += endPoint.Y;
							num3 += endPoint.Z;
							num4++;
						}
						if (num4 > 0)
						{
							XYZ xyz_ = new XYZ(num / (double)num4, num2 / (double)num4, num3 / (double)num4);
							Element element = sh3LYIRvUWi(document_0, xyz_, BuiltInCategory.OST_Floors) ?? sh3LYIRvUWi(document_0, xyz_, BuiltInCategory.OST_Walls) ?? sh3LYIRvUWi(document_0, xyz_, BuiltInCategory.OST_StructuralFoundation);
							if (element != null)
							{
								return element.Id;
							}
						}
					}
				}
			}
			else
			{
				Curve curve = analyticalMember.GetCurve();
				if (curve != null)
				{
					XYZ xyz_2 = curve.Evaluate(0.5, normalized: true);
					Parameter parameter = ((Element)analyticalMember).get_Parameter(BuiltInParameter.ANALYTICAL_ELEMENT_STRUCTURAL_ROLE);
					BuiltInCategory builtInCategory_ = ((parameter != null && parameter.AsInteger() == 1) ? BuiltInCategory.OST_StructuralColumns : BuiltInCategory.OST_StructuralFraming);
					Element element2 = sh3LYIRvUWi(document_0, xyz_2, builtInCategory_);
					if (element2 != null)
					{
						return element2.Id;
					}
				}
			}
		}
		catch (Exception ex)
		{
			Trace.WriteLine("Loi GetPhysicalIdRelation: " + ex.Message);
		}
		return ElementId.InvalidElementId;
	}

	private static Element sh3LYIRvUWi(Document document_0, XYZ xyz_0, BuiltInCategory builtInCategory_0)
	{
		try
		{
			double num = 0.5;
			BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(new XYZ(xyz_0.X - num, xyz_0.Y - num, xyz_0.Z - num), new XYZ(xyz_0.X + num, xyz_0.Y + num, xyz_0.Z + num)));
			IList<Element> list = new FilteredElementCollector(document_0).OfCategory(builtInCategory_0).WhereElementIsNotElementType().WherePasses(filter)
				.ToElements();
			if (list.Count > 0)
			{
				return list[0];
			}
		}
		catch
		{
		}
		return null;
	}

	internal static bool dBD7hywqRUJfVtH0I2OI()
	{
		return q3JBuCwqP9xPPCdK01uN == null;
	}
}
