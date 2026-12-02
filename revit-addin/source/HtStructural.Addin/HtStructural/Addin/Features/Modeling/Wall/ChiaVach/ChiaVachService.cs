using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Unsorted;

namespace HtStructural.Addin.Features.Modeling.Wall.ChiaVach;

using Parameter = Autodesk.Revit.DB.Parameter;

using Wall = Autodesk.Revit.DB.Wall;

public static class ChiaVachService
{
	private const double Tolerance = 25.0 / 762.0;

	private static object ge7uAZQQDeeNIhbZEV7p;

	internal static ChiaVachResult cjNlhG7d7Bg(Document document_0, IList<Wall> ilist_0, ChiaVachOptions chiaVachOptions_0)
	{
		ChiaVachResult chiaVachResult2 = new ChiaVachResult();
		using TransactionGroup transactionGroup = new TransactionGroup(document_0, "Chia vach ket cau");
		transactionGroup.Start();
		using (Transaction transaction = new Transaction(document_0, "Split walls"))
		{
			transaction.Start();
			HashSet<ElementId> hashSet = new HashSet<ElementId>(ilist_0.Select((Wall w) => w.Id));
			List<Grid> list_ = new FilteredElementCollector(document_0).OfClass(typeof(Grid)).Cast<Grid>().ToList();
			List<Level> list = (from Level l in new FilteredElementCollector(document_0).OfClass(typeof(Level))
				orderby l.Elevation
				select l).ToList();
			List<Wall> list2 = new List<Wall>();
			List<ElementId> list3 = new List<ElementId>();
			foreach (Wall item in ilist_0)
			{
				try
				{
					List<XYZ> list4 = qn0lhhID1nK(document_0, item, chiaVachOptions_0, list_);
					if (list4.Count != 0)
					{
						List<Wall> list5 = rX4lhwhSYd9(document_0, item, list4, chiaVachOptions_0);
						if (list5.Count <= 0)
						{
							list2.Add(item);
							continue;
						}
						list2.AddRange(list5);
						list3.Add(item.Id);
						chiaVachResult2.TotalWallsProcessed++;
					}
					else
					{
						list2.Add(item);
					}
				}
				catch (Exception ex)
				{
					chiaVachResult2.Errors.Add($"Loi chia doc vach {item.Id}: {ex.Message}");
					list2.Add(item);
				}
			}
			foreach (ElementId item2 in list3)
			{
				try
				{
					document_0.Delete(item2);
					chiaVachResult2.TotalWallsDeleted++;
				}
				catch
				{
				}
			}
			list3.Clear();
			if (chiaVachOptions_0.SplitAtLevel || chiaVachOptions_0.SplitAtBeamBottom || chiaVachOptions_0.SplitAtBeamTop)
			{
				List<Wall> list6 = new List<Wall>();
				foreach (Wall item3 in list2)
				{
					if (!item3.IsValidObject)
					{
						continue;
					}
					try
					{
						List<double> list7 = flglhQTO5UX(document_0, item3, chiaVachOptions_0, list);
						if (list7.Count != 0)
						{
							List<Wall> list8 = hXmlh6t3Vs7(document_0, item3, list7, list, chiaVachOptions_0);
							if (list8.Count <= 0)
							{
								list6.Add(item3);
								continue;
							}
							list6.AddRange(list8);
							list3.Add(item3.Id);
							if (hashSet.Contains(item3.Id))
							{
								chiaVachResult2.TotalWallsProcessed++;
							}
						}
						else
						{
							list6.Add(item3);
						}
					}
					catch (Exception ex2)
					{
						chiaVachResult2.Errors.Add($"Loi chia ngang vach {item3.Id}: {ex2.Message}");
						list6.Add(item3);
					}
				}
				foreach (ElementId item4 in list3)
				{
					try
					{
						document_0.Delete(item4);
						chiaVachResult2.TotalWallsDeleted++;
					}
					catch
					{
					}
				}
			}
			HashSet<ElementId> t7gJGReECh1 = hashSet;
			int totalSegmentsCreated = Enumerable.Count((from Wall w in new FilteredElementCollector(document_0).OfClass(typeof(Wall))
				select w.Id).ToList(), (ElementId id) => !t7gJGReECh1.Contains(id));
			chiaVachResult2.TotalSegmentsCreated = totalSegmentsCreated;
			transaction.Commit();
		}
		transactionGroup.Assimilate();
		return chiaVachResult2;
	}

	private static List<XYZ> qn0lhhID1nK(Document document_0, Element element_0, ChiaVachOptions chiaVachOptions_0, List<Grid> list_0)
	{
		List<XYZ> list = new List<XYZ>();
		if (element_0.Location is LocationCurve locationCurve)
		{
			Curve cOeJGD12dLK = locationCurve.Curve;
			if (cOeJGD12dLK is Line || cOeJGD12dLK is Arc)
			{
				XYZ endPoint = cOeJGD12dLK.GetEndPoint(0);
				XYZ endPoint2 = cOeJGD12dLK.GetEndPoint(1);
				_ = cOeJGD12dLK.Length;
				BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					Outline outline = new Outline(boundingBoxXYZ.Min, boundingBoxXYZ.Max);
					List<XYZ> list2 = new List<XYZ>();
					if (chiaVachOptions_0.SplitAtGrid)
					{
						foreach (Grid item in list_0)
						{
							Curve curve = item.Curve;
							if (curve == null)
							{
								continue;
							}
							List<XYZ> list3 = cOeJGD12dLK.nHrnp71Eh1Q(curve);
							if (list3 == null)
							{
								continue;
							}
							foreach (XYZ item2 in list3)
							{
								if (B97lhrgcNDs(item2, cOeJGD12dLK))
								{
									list2.Add(item2);
								}
							}
						}
					}
					if (chiaVachOptions_0.SplitAtColumnCenter || chiaVachOptions_0.SplitAtColumnEdge)
					{
						foreach (FamilyInstance item3 in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralColumns).OfClass(typeof(FamilyInstance)).WherePasses(new BoundingBoxIntersectsFilter(outline)))
						{
							if (item3.Id == element_0.Id)
							{
								continue;
							}
							if (!chiaVachOptions_0.SplitAtColumnCenter)
							{
								if (!chiaVachOptions_0.SplitAtColumnEdge)
								{
									continue;
								}
								Options options = new Options
								{
									DetailLevel = ViewDetailLevel.Fine
								};
								using GeometryElement geometryElement = ((Element)item3).get_Geometry(options);
								if (!(geometryElement != null))
								{
									continue;
								}
								foreach (Solid item4 in GlhlhIp1yjY(geometryElement))
								{
									if (item4 == null || item4.Volume < 1E-06)
									{
										continue;
									}
									foreach (Face face in item4.Faces)
									{
										if (face.Intersect(cOeJGD12dLK, out var results) != SetComparisonResult.Overlap || results == null)
										{
											continue;
										}
										foreach (IntersectionResult item5 in results)
										{
											XYZ xYZPoint = item5.XYZPoint;
											if (B97lhrgcNDs(xYZPoint, cOeJGD12dLK))
											{
												list2.Add(xYZPoint);
											}
										}
									}
								}
							}
							else
							{
								if (!(item3.Location is LocationPoint { Point: var point }))
								{
									continue;
								}
								IntersectionResult intersectionResult = cOeJGD12dLK.Project(point);
								if (intersectionResult != null)
								{
									XYZ xYZPoint2 = intersectionResult.XYZPoint;
									if (xYZPoint2.DistanceTo(point) < 3.0 && B97lhrgcNDs(xYZPoint2, cOeJGD12dLK))
									{
										list2.Add(xYZPoint2);
									}
								}
							}
						}
					}
					foreach (XYZ item6 in list2)
					{
						if (item6.DistanceTo(endPoint) < 25.0 / 762.0 || item6.DistanceTo(endPoint2) < 25.0 / 762.0)
						{
							continue;
						}
						bool flag = false;
						foreach (XYZ item7 in list)
						{
							if (!(item6.DistanceTo(item7) >= 25.0 / 762.0))
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							list.Add(item6);
						}
					}
					return list.OrderBy((XYZ pt) => cOeJGD12dLK.Project(pt).Parameter).ToList();
				}
				return list;
			}
			return list;
		}
		return list;
	}

	private static List<Wall> rX4lhwhSYd9(Document document_0, object object_1, List<XYZ> list_0, ChiaVachOptions chiaVachOptions_0)
	{
		List<Wall> list = new List<Wall>();
		if (((Element)object_1).Location is LocationCurve { Curve: var curve })
		{
			XYZ endPoint = curve.GetEndPoint(0);
			XYZ endPoint2 = curve.GetEndPoint(1);
			List<Solid> list2 = new List<Solid>();
			if (chiaVachOptions_0.SplitAtColumnEdge)
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)object_1).get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					foreach (FamilyInstance item in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralColumns).OfClass(typeof(FamilyInstance)).WherePasses(new BoundingBoxIntersectsFilter(new Outline(boundingBoxXYZ.Min, boundingBoxXYZ.Max))))
					{
						Options options = new Options
						{
							DetailLevel = ViewDetailLevel.Fine
						};
						using GeometryElement geometryElement = ((Element)item).get_Geometry(options);
						if (geometryElement != null)
						{
							list2.AddRange(from s in GlhlhIp1yjY(geometryElement)
								where s != null && s.Volume > 1E-06
								select s);
						}
					}
				}
			}
			List<XYZ> list3 = new List<XYZ>();
			list3.Add(endPoint);
			list3.AddRange(list_0);
			list3.Add(endPoint2);
			ElementId typeId = ((Element)object_1).GetTypeId();
			ElementId levelId = ((Element)object_1).LevelId;
			bool structural = ((Wall)object_1).StructuralUsage != StructuralWallUsage.NonBearing;
			bool flipped = ((Wall)object_1).Flipped;
			double height = 10.0;
			Parameter parameter = ((Element)object_1).get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM);
			if (parameter != null && parameter.HasValue)
			{
				height = parameter.AsDouble();
			}
			for (int num = 0; num < list3.Count - 1; num++)
			{
				XYZ xYZ = list3[num];
				XYZ xYZ2 = list3[num + 1];
				if (!(xYZ.DistanceTo(xYZ2) >= 25.0 / 762.0))
				{
					continue;
				}
				Curve curve2 = null;
				if (!(curve is Line))
				{
					if (curve is Arc curve_)
					{
						XYZ pointOnArc = FWVlhXQsp20(curve_, xYZ, xYZ2);
						curve2 = Arc.Create(xYZ, xYZ2, pointOnArc);
					}
				}
				else
				{
					curve2 = Line.CreateBound(xYZ, xYZ2);
				}
				if (curve2 == null)
				{
					continue;
				}
				if (chiaVachOptions_0.SplitAtColumnEdge && list2.Count > 0)
				{
					double num2 = 0.0;
					foreach (Solid item2 in list2)
					{
						try
						{
							SolidCurveIntersection solidCurveIntersection = item2.IntersectWithCurve(curve2, new SolidCurveIntersectionOptions());
							if (solidCurveIntersection != null && solidCurveIntersection.SegmentCount > 0)
							{
								for (int num3 = 0; num3 < solidCurveIntersection.SegmentCount; num3++)
								{
									num2 += solidCurveIntersection.GetCurveSegment(num3).Length;
								}
							}
						}
						catch
						{
						}
					}
					if (num2 > 0.7 * curve2.Length)
					{
						continue;
					}
				}
				Wall wall = Wall.Create(document_0, curve2, typeId, levelId, height, 0.0, flipped, structural);
				if (wall != null)
				{
					twClhygVgQQ(object_1, wall);
					WallUtils.DisallowWallJoinAtEnd(wall, 0);
					WallUtils.DisallowWallJoinAtEnd(wall, 1);
					list.Add(wall);
				}
			}
			return list;
		}
		return list;
	}

	private static List<double> flglhQTO5UX(Document document_0, Element element_0, ChiaVachOptions chiaVachOptions_0, List<Level> list_0)
	{
		List<double> list = new List<double>();
		double num = Lfllh0B1VY3(document_0, element_0);
		double num2 = ciBlh2ZLWrf(document_0, element_0, num);
		if (num2 > num + 25.0 / 762.0)
		{
			List<double> list2 = new List<double>();
			if (chiaVachOptions_0.SplitAtLevel)
			{
				foreach (Level item in list_0)
				{
					double elevation = item.Elevation;
					if (elevation > num + 25.0 / 762.0 && elevation < num2 - 25.0 / 762.0)
					{
						list2.Add(elevation);
					}
				}
			}
			if (chiaVachOptions_0.SplitAtBeamBottom || chiaVachOptions_0.SplitAtBeamTop)
			{
				BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					Outline outline = new Outline(boundingBoxXYZ.Min, boundingBoxXYZ.Max);
					foreach (FamilyInstance item2 in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFraming).OfClass(typeof(FamilyInstance)).WherePasses(new BoundingBoxIntersectsFilter(outline)))
					{
						if (item2.Id == element_0.Id)
						{
							continue;
						}
						BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item2).get_BoundingBox((View)null);
						if (boundingBoxXYZ2 != null)
						{
							double z = boundingBoxXYZ2.Min.Z;
							double z2 = boundingBoxXYZ2.Max.Z;
							if (chiaVachOptions_0.SplitAtBeamBottom && z > num + 25.0 / 762.0 && z < num2 - 25.0 / 762.0)
							{
								list2.Add(z);
							}
							if (chiaVachOptions_0.SplitAtBeamTop && z2 > num + 25.0 / 762.0 && z2 < num2 - 25.0 / 762.0)
							{
								list2.Add(z2);
							}
						}
					}
				}
			}
			foreach (double item3 in list2)
			{
				bool flag = false;
				foreach (double item4 in list)
				{
					if (!(Math.Abs(item3 - item4) >= 25.0 / 762.0))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list.Add(item3);
				}
			}
			list.Sort();
			return list;
		}
		return list;
	}

	private static List<Wall> hXmlh6t3Vs7(Document document_0, object object_1, List<double> list_0, List<Level> list_1, ChiaVachOptions chiaVachOptions_0)
	{
		List<Wall> list = new List<Wall>();
		if (((Element)object_1).Location is LocationCurve { Curve: var curve })
		{
			double num = Lfllh0B1VY3(document_0, (Element)object_1);
			double item = ciBlh2ZLWrf(document_0, (Element)object_1, num);
			List<double> list2 = new List<double>();
			list2.Add(num);
			list2.AddRange(list_0);
			list2.Add(item);
			List<Solid> list3 = new List<Solid>();
			if (chiaVachOptions_0.SplitAtBeamBottom || chiaVachOptions_0.SplitAtBeamTop)
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)object_1).get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					foreach (FamilyInstance item2 in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFraming).OfClass(typeof(FamilyInstance)).WherePasses(new BoundingBoxIntersectsFilter(new Outline(boundingBoxXYZ.Min, boundingBoxXYZ.Max))))
					{
						Options options = new Options
						{
							DetailLevel = ViewDetailLevel.Fine
						};
						using GeometryElement geometryElement = ((Element)item2).get_Geometry(options);
						if (geometryElement != null)
						{
							list3.AddRange(from s in GlhlhIp1yjY(geometryElement)
								where s != null && s.Volume > 1E-06
								select s);
						}
					}
				}
			}
			ElementId typeId = ((Element)object_1).GetTypeId();
			bool structural = ((Wall)object_1).StructuralUsage != StructuralWallUsage.NonBearing;
			bool flipped = ((Wall)object_1).Flipped;
			for (int num2 = 0; num2 < list2.Count - 1; num2++)
			{
				double num3 = list2[num2];
				double num4 = list2[num2 + 1];
				double num5 = num4 - num3;
				if (!(num5 >= 25.0 / 762.0))
				{
					continue;
				}
				if ((chiaVachOptions_0.SplitAtBeamBottom || chiaVachOptions_0.SplitAtBeamTop) && list3.Count > 0)
				{
					double z = (num3 + num4) / 2.0 - curve.GetEndPoint(0).Z;
					Transform transform = Transform.CreateTranslation(new XYZ(0.0, 0.0, z));
					Curve curve2 = curve.CreateTransformed(transform);
					double num6 = 0.0;
					foreach (Solid item3 in list3)
					{
						try
						{
							SolidCurveIntersection solidCurveIntersection = item3.IntersectWithCurve(curve2, new SolidCurveIntersectionOptions());
							if (solidCurveIntersection != null && solidCurveIntersection.SegmentCount > 0)
							{
								for (int num7 = 0; num7 < solidCurveIntersection.SegmentCount; num7++)
								{
									num6 += solidCurveIntersection.GetCurveSegment(num7).Length;
								}
							}
						}
						catch
						{
						}
					}
					if (num6 > 0.7 * curve2.Length)
					{
						continue;
					}
				}
				Level level = utWlhfbqhA3(list_1, num3);
				double num8 = num3 - level.Elevation;
				Wall wall = Wall.Create(document_0, curve, typeId, level.Id, num5, num8, flipped, structural);
				if (wall != null)
				{
					twClhygVgQQ(object_1, wall);
					((Element)wall).get_Parameter(BuiltInParameter.WALL_BASE_OFFSET)?.Set(num8);
					((Element)wall).get_Parameter(BuiltInParameter.WALL_HEIGHT_TYPE)?.Set(ElementId.InvalidElementId);
					((Element)wall).get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM)?.Set(num5);
					WallUtils.DisallowWallJoinAtEnd(wall, 0);
					WallUtils.DisallowWallJoinAtEnd(wall, 1);
					list.Add(wall);
				}
			}
			return list;
		}
		return list;
	}

	private static bool B97lhrgcNDs(XYZ xyz_0, Curve curve_0)
	{
		XYZ endPoint = curve_0.GetEndPoint(0);
		XYZ endPoint2 = curve_0.GetEndPoint(1);
		if (!(xyz_0.DistanceTo(endPoint) >= 25.0 / 762.0) || !(xyz_0.DistanceTo(endPoint2) >= 25.0 / 762.0))
		{
			return false;
		}
		IntersectionResult intersectionResult = curve_0.Project(xyz_0);
		if (intersectionResult == null)
		{
			return false;
		}
		if (intersectionResult.XYZPoint.DistanceTo(xyz_0) <= 25.0 / 762.0)
		{
			double parameter = intersectionResult.Parameter;
			double endParameter = curve_0.GetEndParameter(0);
			double endParameter2 = curve_0.GetEndParameter(1);
			double num = Math.Min(endParameter, endParameter2);
			double num2 = Math.Max(endParameter, endParameter2);
			if (parameter > num + 1E-05)
			{
				return parameter < num2 - 1E-05;
			}
			return false;
		}
		return false;
	}

	private static XYZ FWVlhXQsp20(Curve curve_0, XYZ xyz_0, XYZ xyz_1)
	{
		double parameter = curve_0.Project(xyz_0).Parameter;
		double parameter2 = curve_0.Project(xyz_1).Parameter;
		double parameter3 = (parameter + parameter2) / 2.0;
		return curve_0.Evaluate(parameter3, normalized: false);
	}

	private static double Lfllh0B1VY3(Document document_0, Element element_0)
	{
		ElementId levelId = element_0.LevelId;
		double num = ((document_0.GetElement(levelId) is Level level) ? level.Elevation : 0.0);
		double num2 = 0.0;
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.WALL_BASE_OFFSET);
		if (parameter != null && parameter.HasValue)
		{
			num2 = parameter.AsDouble();
		}
		return num + num2;
	}

	private static double ciBlh2ZLWrf(Document document_0, Element element_0, double double_0)
	{
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.WALL_HEIGHT_TYPE);
		if (parameter != null && parameter.HasValue)
		{
			ElementId elementId = parameter.AsElementId();
			if (elementId != ElementId.InvalidElementId)
			{
				double num = ((!(document_0.GetElement(elementId) is Level level)) ? 0.0 : level.Elevation);
				double num2 = 0.0;
				Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.WALL_TOP_OFFSET);
				if (parameter2 != null && parameter2.HasValue)
				{
					num2 = parameter2.AsDouble();
				}
				return num + num2;
			}
		}
		double num3 = 0.0;
		Parameter parameter3 = element_0.get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM);
		if (parameter3 != null && parameter3.HasValue)
		{
			num3 = parameter3.AsDouble();
		}
		return double_0 + num3;
	}

	private static Level utWlhfbqhA3(List<Level> list_0, double double_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return null;
		}
		Level result = list_0.First();
		foreach (Level item in list_0)
		{
			if (item.Elevation <= double_0 + 1E-05)
			{
				result = item;
				continue;
			}
			break;
		}
		return result;
	}

	private static List<Solid> GlhlhIp1yjY(GeometryElement geometryElement_0)
	{
		List<Solid> list = new List<Solid>();
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Solid solid))
			{
				if (item is GeometryInstance geometryInstance)
				{
					GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
					if (instanceGeometry != null)
					{
						list.AddRange(GlhlhIp1yjY(instanceGeometry));
					}
				}
			}
			else if (solid.Volume > 1E-06)
			{
				list.Add(solid);
			}
		}
		return list;
	}

	private static void twClhygVgQQ(object object_1, object object_2)
	{
		try
		{
			((Wall)object_2).StructuralUsage = ((Wall)object_1).StructuralUsage;
		}
		catch
		{
		}
		BuiltInParameter[] array = new BuiltInParameter[1] { BuiltInParameter.WALL_KEY_REF_PARAM };
		foreach (BuiltInParameter parameterId in array)
		{
			try
			{
				Parameter parameter = ((Element)object_1).get_Parameter(parameterId);
				if (parameter != null && parameter.HasValue)
				{
					Parameter parameter2 = ((Element)object_2).get_Parameter(parameterId);
					if (parameter2 != null && !parameter2.IsReadOnly)
					{
						parameter2.Set(parameter.AsDouble());
					}
				}
			}
			catch
			{
			}
		}
		try
		{
			Parameter parameter3 = ((Element)object_1).get_Parameter(BuiltInParameter.DOOR_NUMBER);
			if (parameter3 != null && parameter3.HasValue && parameter3.StorageType == StorageType.String)
			{
				string value = parameter3.AsString();
				if (!string.IsNullOrEmpty(value))
				{
					Parameter parameter4 = ((Element)object_2).get_Parameter(BuiltInParameter.DOOR_NUMBER);
					if (parameter4 != null && !parameter4.IsReadOnly)
					{
						parameter4.Set(value);
					}
				}
			}
		}
		catch
		{
		}
		try
		{
			Parameter parameter5 = ((Element)object_1).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
			if (parameter5 == null || !parameter5.HasValue || parameter5.StorageType != StorageType.String)
			{
				return;
			}
			string value2 = parameter5.AsString();
			if (!string.IsNullOrEmpty(value2))
			{
				Parameter parameter6 = ((Element)object_2).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
				if (parameter6 != null && !parameter6.IsReadOnly)
				{
					parameter6.Set(value2);
				}
			}
		}
		catch
		{
		}
	}

	internal static bool lgYmYrQQb7kyeqV6RejW()
	{
		return ge7uAZQQDeeNIhbZEV7p == null;
	}
}
