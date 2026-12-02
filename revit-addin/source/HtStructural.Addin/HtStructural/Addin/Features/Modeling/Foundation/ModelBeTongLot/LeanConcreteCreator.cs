using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Rebar.Column.Main;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.Foundation.ModelBeTongLot;

using Floor = Autodesk.Revit.DB.Floor;

using Geometry = System.Windows.Media.Geometry;

public class LeanConcreteCreator
{
	internal static object l8JhMFQNrf6XcdHpXuyG;

	public List<LeanConcreteFootprint> FV8eXfkG182(List<Element> list_0)
	{
		List<LeanConcreteFootprint> list = new List<LeanConcreteFootprint>();
		if (list_0.Count != 0)
		{
			Options options = new Options
			{
				DetailLevel = ViewDetailLevel.Fine,
				ComputeReferences = true
			};
			Dictionary<double, List<CurveLoop>> dictionary = new Dictionary<double, List<CurveLoop>>();
			Dictionary<double, List<CurveLoop>> dictionary2 = new Dictionary<double, List<CurveLoop>>();
			ElementId elementId = ElementId.InvalidElementId;
			ElementId elementId2 = ElementId.InvalidElementId;
			foreach (Element item in list_0)
			{
				bool flag;
				if ((flag = item.Category != null && (item.Category.Id.bqynAg4Pog4() == -2001300 || item.Category.Id.bqynAg4Pog4() == -2000032)) && elementId == ElementId.InvalidElementId)
				{
					elementId = item.Id;
				}
				if (!flag && elementId2 == ElementId.InvalidElementId)
				{
					elementId2 = item.Id;
				}
				GeometryElement geometryElement = item.get_Geometry(options);
				if (!(geometryElement != null))
				{
					continue;
				}
				foreach (Solid item2 in tELeXS4p7Eq(geometryElement))
				{
					foreach (PlanarFace item3 in nwneXWl9vJ4(item2))
					{
						IList<CurveLoop> edgesAsCurveLoops = item3.GetEdgesAsCurveLoops();
						if (edgesAsCurveLoops.Count > 0)
						{
							CurveLoop curveLoop = edgesAsCurveLoops.OrderByDescending((CurveLoop curveLoop_0) => jKYeX8FGy6P(curveLoop_0)).First();
							double key = Math.Round(QvKeX5ApaHm(curveLoop), 3);
							Dictionary<double, List<CurveLoop>> dictionary3 = ((!flag) ? dictionary2 : dictionary);
							if (!dictionary3.ContainsKey(key))
							{
								dictionary3[key] = new List<CurveLoop>();
							}
							dictionary3[key].Add(curveLoop);
						}
					}
				}
			}
			List<double> list2 = (from k in dictionary.Keys.Union(dictionary2.Keys)
				orderby k
				select k).ToList();
			Geometry geometry = null;
			{
				foreach (double item4 in list2)
				{
					List<CurveLoop> list_1 = ((!dictionary.ContainsKey(item4)) ? new List<CurveLoop>() : dictionary[item4]);
					List<CurveLoop> list_2 = ((!dictionary2.ContainsKey(item4)) ? new List<CurveLoop>() : dictionary2[item4]);
					Geometry geometry2 = oNbeXILyhYh(list_1);
					Geometry geometry3 = oNbeXILyhYh(list_2);
					Geometry geometry4 = geometry2;
					if (geometry2 != null && !geometry2.IsEmpty() && geometry != null && !geometry.IsEmpty())
					{
						geometry4 = new CombinedGeometry(GeometryCombineMode.Exclude, geometry2, geometry);
					}
					Geometry geometry5 = geometry3;
					if (geometry3 != null && !geometry3.IsEmpty())
					{
						if (geometry != null && !geometry.IsEmpty())
						{
							geometry5 = new CombinedGeometry(GeometryCombineMode.Exclude, geometry3, geometry);
						}
						if (geometry2 != null && !geometry2.IsEmpty() && geometry5 != null && !geometry5.IsEmpty())
						{
							geometry5 = new CombinedGeometry(GeometryCombineMode.Exclude, geometry5, geometry2);
						}
					}
					if (geometry4 != null && !geometry4.IsEmpty())
					{
						foreach (CurveLoop item5 in AjAeXyP9LV9(geometry4, item4))
						{
							LeanConcreteFootprint leanConcreteFootprint = new LeanConcreteFootprint
							{
								ElementId = elementId,
								BottomElevation = item4
							};
							foreach (Curve item6 in item5)
							{
								XYZ endPoint = item6.GetEndPoint(0);
								XYZ endPoint2 = item6.GetEndPoint(1);
								Line revitCurve = Line.CreateBound(new XYZ(endPoint.X, endPoint.Y, item4), new XYZ(endPoint2.X, endPoint2.Y, item4));
								leanConcreteFootprint.Edges.Add(new FootprintEdge
								{
									RevitCurve = revitCurve,
									StartX = endPoint.X,
									StartY = endPoint.Y,
									EndX = endPoint2.X,
									EndY = endPoint2.Y,
									IsOffsetAllowed = true
								});
							}
							if (leanConcreteFootprint.Edges.Any())
							{
								list.Add(leanConcreteFootprint);
							}
						}
					}
					if (geometry5 != null && !geometry5.IsEmpty())
					{
						foreach (CurveLoop item7 in AjAeXyP9LV9(geometry5, item4))
						{
							LeanConcreteFootprint leanConcreteFootprint2 = new LeanConcreteFootprint
							{
								ElementId = elementId2,
								BottomElevation = item4
							};
							foreach (Curve item8 in item7)
							{
								XYZ endPoint3 = item8.GetEndPoint(0);
								XYZ endPoint4 = item8.GetEndPoint(1);
								Line revitCurve2 = Line.CreateBound(new XYZ(endPoint3.X, endPoint3.Y, item4), new XYZ(endPoint4.X, endPoint4.Y, item4));
								leanConcreteFootprint2.Edges.Add(new FootprintEdge
								{
									RevitCurve = revitCurve2,
									StartX = endPoint3.X,
									StartY = endPoint3.Y,
									EndX = endPoint4.X,
									EndY = endPoint4.Y,
									IsOffsetAllowed = true
								});
							}
							if (leanConcreteFootprint2.Edges.Any())
							{
								list.Add(leanConcreteFootprint2);
							}
						}
					}
					Geometry geometry6 = null;
					if (geometry2 != null && !geometry2.IsEmpty())
					{
						geometry6 = geometry2;
					}
					if (geometry3 != null && !geometry3.IsEmpty())
					{
						geometry6 = ((geometry6 == null) ? geometry3 : new CombinedGeometry(GeometryCombineMode.Union, geometry6, geometry3));
					}
					if (geometry6 != null && !geometry6.IsEmpty())
					{
						geometry = ((geometry != null && !geometry.IsEmpty()) ? new CombinedGeometry(GeometryCombineMode.Union, geometry, geometry6) : geometry6);
					}
				}
				return list;
			}
		}
		return list;
	}

	private Geometry oNbeXILyhYh(List<CurveLoop> list_0)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (list_0.Count != 0)
		{
			GeometryGroup geometryGroup = new GeometryGroup
			{
				FillRule = FillRule.Nonzero
			};
			foreach (CurveLoop item in list_0)
			{
				PathGeometry pathGeometry = new PathGeometry();
				PathFigure pathFigure = new PathFigure
				{
					IsClosed = true
				};
				bool flag = true;
				foreach (Curve item2 in item)
				{
					XYZ endPoint = item2.GetEndPoint(0);
					Point val = new Point(Math.Round(endPoint.X, 4), Math.Round(endPoint.Y, 4));
					if (!flag)
					{
						pathFigure.Segments.Add(new System.Windows.Media.LineSegment(val, isStroked: true));
						continue;
					}
					pathFigure.StartPoint = val;
					flag = false;
				}
				pathGeometry.Figures.Add(pathFigure);
				geometryGroup.Children.Add(pathGeometry);
			}
			Geometry geometry = null;
			{
				foreach (Geometry child in geometryGroup.Children)
				{
					geometry = ((geometry == null) ? child : new CombinedGeometry(GeometryCombineMode.Union, geometry, child));
				}
				return geometry;
			}
		}
		return null;
	}

	private List<CurveLoop> AjAeXyP9LV9(Geometry geometry_0, double double_0)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		if (geometry_0 == null || geometry_0.IsEmpty())
		{
			return new List<CurveLoop>();
		}
		PathGeometry outlinedPathGeometry = geometry_0.GetOutlinedPathGeometry();
		List<CurveLoop> list = new List<CurveLoop>();
		foreach (PathFigure figure in outlinedPathGeometry.Figures)
		{
			CurveLoop curveLoop = new CurveLoop();
			Point val = figure.StartPoint;
			Point val2 = val;
			foreach (PathSegment segment in figure.Segments)
			{
				if (!(segment is System.Windows.Media.LineSegment lineSegment))
				{
					if (!(segment is PolyLineSegment polyLineSegment))
					{
						continue;
					}
					foreach (Point point2 in polyLineSegment.Points)
					{
						Point current3 = point2;
						XYZ xYZ = new XYZ(val.X, val.Y, double_0);
						XYZ xYZ2 = new XYZ(current3.X, current3.Y, double_0);
						if (!(xYZ.DistanceTo(xYZ2) <= 0.001))
						{
							curveLoop.Append(Line.CreateBound(xYZ, xYZ2));
						}
						val = current3;
					}
				}
				else
				{
					XYZ xYZ3 = new XYZ(val.X, val.Y, double_0);
					Point point = lineSegment.Point;
					double x = point.X;
					point = lineSegment.Point;
					XYZ xYZ4 = new XYZ(x, point.Y, double_0);
					if (!(xYZ3.DistanceTo(xYZ4) <= 0.001))
					{
						curveLoop.Append(Line.CreateBound(xYZ3, xYZ4));
					}
					val = lineSegment.Point;
				}
			}
			if (figure.IsClosed && val != val2)
			{
				XYZ xYZ5 = new XYZ(val.X, val.Y, double_0);
				XYZ xYZ6 = new XYZ(val2.X, val2.Y, double_0);
				if (xYZ5.DistanceTo(xYZ6) > 0.001)
				{
					curveLoop.Append(Line.CreateBound(xYZ5, xYZ6));
				}
			}
			if (curveLoop.Any())
			{
				list.Add(curveLoop);
			}
		}
		return list;
	}

	private List<Solid> tELeXS4p7Eq(GeometryElement geometryElement_0)
	{
		List<Solid> list = new List<Solid>();
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Solid solid) || solid.Faces.Size <= 0 || !(solid.Volume > 0.0))
			{
				if (item is GeometryInstance geometryInstance)
				{
					GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
					if (instanceGeometry != null)
					{
						list.AddRange(tELeXS4p7Eq(instanceGeometry));
					}
				}
			}
			else
			{
				list.Add(solid);
			}
		}
		return list;
	}

	private List<PlanarFace> nwneXWl9vJ4(Solid solid_0)
	{
		List<PlanarFace> list = new List<PlanarFace>();
		foreach (Face face in solid_0.Faces)
		{
			if (face is PlanarFace { FaceNormal: var faceNormal } planarFace && Math.Abs(faceNormal.X) < 1E-06 && Math.Abs(faceNormal.Y) < 1E-06 && faceNormal.Z < -0.99)
			{
				list.Add(planarFace);
			}
		}
		return list;
	}

	private double jKYeX8FGy6P(CurveLoop curveLoop_0)
	{
		double num = 0.0;
		foreach (Curve item in curveLoop_0)
		{
			num += item.Length;
		}
		return num;
	}

	private double QvKeX5ApaHm(CurveLoop curveLoop_0)
	{
		double num = double.MaxValue;
		foreach (Curve item in curveLoop_0)
		{
			num = Math.Min(num, item.GetEndPoint(0).Z);
			num = Math.Min(num, item.GetEndPoint(1).Z);
		}
		return num;
	}

	public void nKceXuBK57k(Document document_0, double double_0, List<LeanConcreteFootprint> list_0, ElementId elementId_0, ElementId elementId_1)
	{
		using Transaction transaction = new Transaction(document_0, "Tao Be Tong Lot");
		transaction.Start();
		double num = UnitUtils.ConvertToInternalUnits(double_0, UnitTypeId.Millimeters);
		foreach (LeanConcreteFootprint item in list_0)
		{
			try
			{
				CurveLoop curveLoop = new CurveLoop();
				List<double> list = new List<double>();
				bool flag = true;
				foreach (FootprintEdge edge in item.Edges)
				{
					if (!(edge.RevitCurve == null))
					{
						curveLoop.Append(edge.RevitCurve);
						list.Add((!edge.IsOffsetAllowed) ? 0.0 : (0.0 - num));
						continue;
					}
					flag = false;
					break;
				}
				if (!flag)
				{
					continue;
				}
				CurveLoop curveLoop2 = null;
				if (num <= 0.0)
				{
					curveLoop2 = curveLoop;
				}
				else
				{
					CurveLoop curveLoop3 = null;
					CurveLoop curveLoop4 = null;
					try
					{
						curveLoop3 = CurveLoop.CreateViaOffset(curveLoop, list, new XYZ(0.0, 0.0, 1.0));
					}
					catch
					{
					}
					try
					{
						curveLoop4 = CurveLoop.CreateViaOffset(curveLoop, list, new XYZ(0.0, 0.0, -1.0));
					}
					catch
					{
					}
					double num2 = jKYeX8FGy6P(curveLoop);
					double num3 = ((curveLoop3 == null) ? (-1.0) : jKYeX8FGy6P(curveLoop3));
					double num4 = ((curveLoop4 == null) ? (-1.0) : jKYeX8FGy6P(curveLoop4));
					if (!(num3 < num4) && num3 >= num2)
					{
						curveLoop2 = curveLoop3;
					}
					else
					{
						curveLoop2 = ((!(num4 <= num3) && num4 >= num2) ? curveLoop4 : curveLoop);
					}
				}
				List<CurveLoop> profile = new List<CurveLoop> { curveLoop2 };
				Floor floor = Floor.Create(document_0, profile, elementId_0, elementId_1);
				double value = item.BottomElevation;
				if (document_0.GetElement(elementId_1) is Level level)
				{
					value = item.BottomElevation - level.Elevation;
				}
				((Element)floor).get_Parameter(BuiltInParameter.FLOOR_HEIGHTABOVELEVEL_PARAM)?.Set(value);
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1("CreateLeanConcrete_Floor", ex);
			}
		}
		transaction.Commit();
	}

	[CompilerGenerated]
	private double CydeX164CO4(CurveLoop curveLoop_0)
	{
		return jKYeX8FGy6P(curveLoop_0);
	}

	internal static bool LQC8RcQNXAri8KkEyrww()
	{
		return l8JhMFQNrf6XcdHpXuyG == null;
	}
}
