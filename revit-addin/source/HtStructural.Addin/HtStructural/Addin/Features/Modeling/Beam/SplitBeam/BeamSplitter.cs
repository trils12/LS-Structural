using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Modeling.Beam.SplitBeam;

using Parameter = Autodesk.Revit.DB.Parameter;
using Wall = Autodesk.Revit.DB.Wall;

public static class BeamSplitter
{
	private const double Tolerance = 0.016404199475065617;

	internal static object Ej5j7xQ63xTpFSBNgXLJ;

	internal static SplitBeamResult cQJlQfASnRb(Document document_0, IList<FamilyInstance> ilist_0, SplitBeamOptions splitBeamOptions_0)
	{
		SplitBeamResult splitBeamResult = new SplitBeamResult();
		using TransactionGroup transactionGroup = new TransactionGroup(document_0, "Chia dam lien tuc");
		transactionGroup.Start();
		using (Transaction transaction = new Transaction(document_0, "Split beams"))
		{
			transaction.Start();
			foreach (FamilyInstance item in ilist_0)
			{
				try
				{
					List<double[]> list = new List<double[]>();
					List<double> list2 = UBclQIQJGMT(document_0, item, splitBeamOptions_0, list, splitBeamResult);
					if (list2.Count != 0)
					{
						int num = i5alQOXRXF6(document_0, item, list2, list, out var int_);
						if (num > 0)
						{
							splitBeamResult.TotalBeamsProcessed++;
							splitBeamResult.TotalSegmentsCreated += num;
							splitBeamResult.TotalBeamsDeleted++;
							splitBeamResult.TotalRedundantSegmentsRemoved += int_;
						}
					}
				}
				catch (Exception ex)
				{
					splitBeamResult.Errors.Add($"Dam {item.Id}: {ex.Message}");
				}
			}
			transaction.Commit();
		}
		transactionGroup.Assimilate();
		return splitBeamResult;
	}

	private static List<double> UBclQIQJGMT(Document document_0, Element element_0, SplitBeamOptions splitBeamOptions_0, List<double[]> list_0, SplitBeamResult splitBeamResult_0 = null)
	{
		if (element_0.Location is LocationCurve locationCurve)
		{
			Line line = locationCurve.Curve as Line;
			if (!(line == null))
			{
				XYZ endPoint = line.GetEndPoint(0);
				line.GetEndPoint(1);
				XYZ xYZ = line.Direction.Normalize();
				double length = line.Length;
				BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					HashSet<double> hashSet = new HashSet<double>();
					Outline outline = new Outline(boundingBoxXYZ.Min, boundingBoxXYZ.Max);
					if (splitBeamOptions_0.SplitAtColumnEdge || splitBeamOptions_0.SplitAtColumnCenter)
					{
						foreach (Element item in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralColumns).OfClass(typeof(FamilyInstance)).WherePasses(new BoundingBoxIntersectsFilter(outline)))
						{
							if (item.Id == element_0.Id || !(item is FamilyInstance element_1))
							{
								continue;
							}
							if (!splitBeamOptions_0.SplitAtColumnCenter)
							{
								if (splitBeamOptions_0.SplitAtColumnEdge)
								{
									MjglQSj71Oi(element_1, endPoint, xYZ, length, hashSet, list_0);
								}
							}
							else
							{
								JUFlQyPCG6o(element_1, endPoint, xYZ, length, hashSet);
							}
						}
					}
					if (splitBeamOptions_0.SplitWithIntersectingBeam)
					{
						foreach (Element item2 in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFraming).OfClass(typeof(FamilyInstance)).WherePasses(new BoundingBoxIntersectsFilter(outline)))
						{
							if (!(item2.Id == element_0.Id) && item2 is FamilyInstance element_2)
							{
								RfClQWONahV(element_2, endPoint, xYZ, length, xYZ, hashSet);
							}
						}
					}
					if (splitBeamOptions_0.SplitAtWallEdge)
					{
						foreach (Wall item3 in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_Walls).OfClass(typeof(Wall)).WherePasses(new BoundingBoxIntersectsFilter(outline)))
						{
							Ut5lQ8tfkAH(item3, endPoint, xYZ, length, hashSet, list_0);
						}
					}
					if (splitBeamOptions_0.SplitAtFoundationEdge)
					{
						ElementMulticategoryFilter filter = new ElementMulticategoryFilter(new List<BuiltInCategory>
						{
							BuiltInCategory.OST_StructuralFoundation,
							BuiltInCategory.OST_EdgeSlab
						});
						FilteredElementCollector filteredElementCollector = new FilteredElementCollector(document_0).WherePasses(filter).WhereElementIsNotElementType();
						XYZ xYZ2 = new XYZ(xYZ.X, xYZ.Y, 0.0).Normalize();
						XYZ xYZ3 = new XYZ(0.0 - xYZ2.Y, xYZ2.X, 0.0);
						int num = 0;
						int num2 = 0;
						foreach (Element item4 in filteredElementCollector)
						{
							num++;
							BoundingBoxXYZ boundingBoxXYZ2 = item4.get_BoundingBox((View)null);
							if (boundingBoxXYZ2 == null || boundingBoxXYZ2.Max.Z - boundingBoxXYZ2.Min.Z < 0.49)
							{
								continue;
							}
							XYZ xYZ4 = new XYZ((boundingBoxXYZ2.Min.X + boundingBoxXYZ2.Max.X) / 2.0, (boundingBoxXYZ2.Min.Y + boundingBoxXYZ2.Max.Y) / 2.0, 0.0);
							XYZ xYZ5 = new XYZ(endPoint.X, endPoint.Y, 0.0);
							double num3 = eg8lQa01GtK(boundingBoxXYZ2, xYZ2);
							double num4 = YPnlQKZX8dS(xYZ4, xYZ5, xYZ2);
							if (!(num4 + num3 < -0.016404199475065617) && !(num4 - num3 > length + 0.016404199475065617))
							{
								double num5 = Math.Abs((xYZ4 - xYZ5).DotProduct(xYZ3));
								double num6 = eg8lQa01GtK(boundingBoxXYZ2, xYZ3);
								if (!(num5 > num6 + 0.016404199475065617))
								{
									num2++;
									vYXlQ52yjG5(item4, endPoint, xYZ, length, hashSet, list_0);
								}
							}
						}
						if (splitBeamResult_0 != null)
						{
							splitBeamResult_0.FoundationsDetected = num2;
							splitBeamResult_0.SplitPointsFound = hashSet.Count;
						}
					}
					double WSAJGIDtQse = 0.016404199475065617;
					double wV3JGyEVQfX = length - 0.016404199475065617;
					return (from p in hashSet
						where !(p <= WSAJGIDtQse) && p < wV3JGyEVQfX
						orderby p
						select p).ToList();
				}
				return new List<double>();
			}
			return new List<double>();
		}
		return new List<double>();
	}

	private static void JUFlQyPCG6o(Element element_0, XYZ xyz_0, XYZ xyz_1, double double_0, HashSet<double> hashSet_0)
	{
		XYZ xYZ = fmTlQg0Sc1I(element_0);
		if (xYZ != null)
		{
			double num = YPnlQKZX8dS(xYZ, xyz_0, xyz_1);
			if (!(num <= 0.0) && num < double_0)
			{
				hashSet_0.Add(num);
			}
		}
	}

	private static void MjglQSj71Oi(Element element_0, XYZ xyz_0, XYZ xyz_1, double double_0, HashSet<double> hashSet_0, List<double[]> list_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ == null)
		{
			return;
		}
		XYZ xYZ = fmTlQg0Sc1I(element_0);
		if (xYZ != null)
		{
			double num = eg8lQa01GtK(boundingBoxXYZ, xyz_1);
			double num2 = YPnlQKZX8dS(xYZ, xyz_0, xyz_1);
			double num3 = num2 - num;
			double num4 = num2 + num;
			if (!(num3 <= 0.0) && num3 < double_0)
			{
				hashSet_0.Add(num3);
			}
			if (!(num4 <= 0.0) && num4 < double_0)
			{
				hashSet_0.Add(num4);
			}
			double num5 = Math.Max(num3, 0.0);
			double num6 = Math.Min(num4, double_0);
			if (!(num6 <= num5 + 0.016404199475065617))
			{
				list_0.Add(new double[2] { num5, num6 });
			}
		}
	}

	private static void RfClQWONahV(Element element_0, XYZ xyz_0, XYZ xyz_1, double double_0, XYZ xyz_2, HashSet<double> hashSet_0)
	{
		if (!(element_0.Location is LocationCurve locationCurve))
		{
			return;
		}
		Line line = locationCurve.Curve as Line;
		if (line == null)
		{
			return;
		}
		XYZ xYZ = line.Direction.Normalize();
		if (!(Math.Abs(xyz_2.DotProduct(xYZ)) <= 0.9))
		{
			return;
		}
		XYZ endPoint = line.GetEndPoint(0);
		XYZ xYZ2 = L5YlQEXkIQ4(xyz_0, xyz_1, endPoint, xYZ);
		if (xYZ2 != null)
		{
			double num = YPnlQKZX8dS(xYZ2, xyz_0, xyz_1);
			if (!(num <= 0.0) && num < double_0)
			{
				hashSet_0.Add(num);
			}
		}
	}

	private static void Ut5lQ8tfkAH(object object_1, XYZ xyz_0, XYZ xyz_1, double double_0, HashSet<double> hashSet_0, List<double[]> list_0)
	{
		if (((Element)object_1).Location is LocationCurve locationCurve)
		{
			Line line = locationCurve.Curve as Line;
			if (!(line == null))
			{
				XYZ xYZ = line.Direction.Normalize();
				double num = Math.Abs(xyz_1.DotProduct(xYZ));
				if (!(num <= 0.9))
				{
					return;
				}
				double num2 = ((Wall)object_1).Width / 2.0;
				XYZ endPoint = line.GetEndPoint(0);
				XYZ xYZ2 = L5YlQEXkIQ4(xyz_0, xyz_1, endPoint, xYZ);
				if (xYZ2 != null)
				{
					double num3 = YPnlQKZX8dS(xYZ2, xyz_0, xyz_1);
					double num4 = Math.Sqrt(1.0 - num * num);
					double num5 = ((num4 <= 0.01) ? num2 : (num2 / num4));
					if (!(num5 <= 5.0))
					{
						num5 = num2;
					}
					double num6 = num3 - num5;
					double num7 = num3 + num5;
					if (!(num6 <= 0.0) && num6 < double_0)
					{
						hashSet_0.Add(num6);
					}
					if (!(num7 <= 0.0) && num7 < double_0)
					{
						hashSet_0.Add(num7);
					}
					double num8 = Math.Max(num6, 0.0);
					double num9 = Math.Min(num7, double_0);
					if (!(num9 <= num8 + 0.016404199475065617))
					{
						list_0.Add(new double[2] { num8, num9 });
					}
				}
			}
			else
			{
				SJZlQuLvjck((Element)object_1, xyz_0, xyz_1, double_0, hashSet_0, list_0);
			}
		}
		else
		{
			SJZlQuLvjck((Element)object_1, xyz_0, xyz_1, double_0, hashSet_0, list_0);
		}
	}

	private static void vYXlQ52yjG5(Element element_0, XYZ xyz_0, XYZ xyz_1, double double_0, HashSet<double> hashSet_0, List<double[]> list_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ == null)
		{
			return;
		}
		List<Solid> list = XvBlQ1R4CjH(element_0);
		if (list.Count > 0)
		{
			List<double> list2 = new List<double>();
			double z = boundingBoxXYZ.Min.Z;
			double z2 = boundingBoxXYZ.Max.Z;
			double num = z2 - z;
			for (int i = 1; i <= 10; i++)
			{
				list2.Add(z + num * ((double)i / 11.0));
			}
			list2.Add(z2 - Math.Min(0.1, num * 0.05));
			list2.Add(z + Math.Min(0.1, num * 0.05));
			bool flag = false;
			double num2 = double.MaxValue;
			double num3 = double.MinValue;
			foreach (double item in list2)
			{
				if (item < boundingBoxXYZ.Min.Z || item > boundingBoxXYZ.Max.Z)
				{
					continue;
				}
				double num4 = 100.0;
				XYZ xYZ = new XYZ(xyz_0.X - xyz_1.X * num4, xyz_0.Y - xyz_1.Y * num4, item);
				XYZ xYZ2 = new XYZ(xyz_0.X + xyz_1.X * (double_0 + num4), xyz_0.Y + xyz_1.Y * (double_0 + num4), item);
				if (xYZ.DistanceTo(xYZ2) < 0.016404199475065617)
				{
					continue;
				}
				Line curve;
				try
				{
					curve = Line.CreateBound(xYZ, xYZ2);
				}
				catch
				{
					continue;
				}
				SolidCurveIntersectionOptions options = new SolidCurveIntersectionOptions();
				foreach (Solid item2 in list)
				{
					try
					{
						SolidCurveIntersection solidCurveIntersection = item2.IntersectWithCurve(curve, options);
						if (solidCurveIntersection == null || solidCurveIntersection.SegmentCount == 0)
						{
							continue;
						}
						for (int j = 0; j < solidCurveIntersection.SegmentCount; j++)
						{
							Curve curveSegment = solidCurveIntersection.GetCurveSegment(j);
							XYZ endPoint = curveSegment.GetEndPoint(0);
							XYZ endPoint2 = curveSegment.GetEndPoint(1);
							double val = YPnlQKZX8dS(new XYZ(endPoint.X, endPoint.Y, xyz_0.Z), xyz_0, xyz_1);
							double val2 = YPnlQKZX8dS(new XYZ(endPoint2.X, endPoint2.Y, xyz_0.Z), xyz_0, xyz_1);
							double num5 = Math.Min(val, val2);
							double num6 = Math.Max(val, val2);
							if (!(num6 - num5 <= num3 - num2))
							{
								num2 = num5;
								num3 = num6;
							}
							flag = true;
						}
					}
					catch
					{
					}
				}
				if (flag)
				{
					break;
				}
			}
			if (flag)
			{
				if (!(num2 <= 0.0) && num2 < double_0)
				{
					hashSet_0.Add(num2);
				}
				if (!(num3 <= 0.0) && num3 < double_0)
				{
					hashSet_0.Add(num3);
				}
				double num7 = Math.Max(num2, 0.0);
				double num8 = Math.Min(num3, double_0);
				if (num8 > num7 + 0.016404199475065617)
				{
					list_0.Add(new double[2] { num7, num8 });
				}
				return;
			}
		}
		SJZlQuLvjck(element_0, xyz_0, xyz_1, double_0, hashSet_0, list_0);
	}

	private static void SJZlQuLvjck(Element element_0, XYZ xyz_0, XYZ xyz_1, double double_0, HashSet<double> hashSet_0, List<double[]> list_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ == null)
		{
			return;
		}
		XYZ xYZ;
		if (!(element_0 is FamilyInstance element_1))
		{
			xYZ = new XYZ((boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) / 2.0, (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) / 2.0, (boundingBoxXYZ.Min.Z + boundingBoxXYZ.Max.Z) / 2.0);
		}
		else
		{
			xYZ = fmTlQg0Sc1I(element_1);
			if (xYZ == null)
			{
				xYZ = new XYZ((boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) / 2.0, (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) / 2.0, (boundingBoxXYZ.Min.Z + boundingBoxXYZ.Max.Z) / 2.0);
			}
		}
		XYZ xyz_2 = new XYZ(xyz_1.X, xyz_1.Y, 0.0).Normalize();
		double num = eg8lQa01GtK(boundingBoxXYZ, xyz_2);
		double num2 = YPnlQKZX8dS(xYZ, xyz_0, xyz_1);
		double num3 = num2 - num;
		double num4 = num2 + num;
		if (!(num3 <= 0.0) && num3 < double_0)
		{
			hashSet_0.Add(num3);
		}
		if (!(num4 <= 0.0) && num4 < double_0)
		{
			hashSet_0.Add(num4);
		}
		double num5 = Math.Max(num3, 0.0);
		double num6 = Math.Min(num4, double_0);
		if (!(num6 <= num5 + 0.016404199475065617))
		{
			list_0.Add(new double[2] { num5, num6 });
		}
	}

	private static List<Solid> XvBlQ1R4CjH(Element element_0)
	{
		List<Solid> list = new List<Solid>();
		try
		{
			Options options = new Options
			{
				ComputeReferences = true,
				IncludeNonVisibleObjects = false,
				DetailLevel = ViewDetailLevel.Fine
			};
			xM5lQ7xlcBS(element_0.get_Geometry(options), list);
		}
		catch
		{
		}
		return list;
	}

	private static void xM5lQ7xlcBS(object object_1, List<Solid> list_0)
	{
		if ((GeometryObject)object_1 == null)
		{
			return;
		}
		foreach (GeometryObject item in (GeometryElement)object_1)
		{
			if (!(item is Solid { Volume: >1E-09 } solid))
			{
				if (item is GeometryInstance geometryInstance)
				{
					xM5lQ7xlcBS(geometryInstance.GetInstanceGeometry(), list_0);
				}
			}
			else
			{
				list_0.Add(solid);
			}
		}
	}

	private static int i5alQOXRXF6(Document document_0, object object_1, List<double> list_0, List<double[]> list_1, out int int_0)
	{
		int_0 = 0;
		if (((Element)object_1).Location is LocationCurve locationCurve)
		{
			Line line = locationCurve.Curve as Line;
			if (!(line == null))
			{
				XYZ endPoint = line.GetEndPoint(0);
				XYZ xYZ = line.Direction.Normalize();
				List<XYZ> list = new List<XYZ>();
				list.Add(endPoint);
				foreach (double item in list_0)
				{
					list.Add(endPoint + xYZ * item);
				}
				list.Add(line.GetEndPoint(1));
				List<XYZ> list2 = OYOlQ4n8Ic9(list);
				if (list2.Count >= 3)
				{
					FamilySymbol symbol = ((FamilyInstance)object_1).Symbol;
					ElementId elementId = ((Element)object_1).get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM)?.AsElementId();
					Level level = null;
					if (elementId != null && elementId != ElementId.InvalidElementId)
					{
						level = document_0.GetElement(elementId) as Level;
					}
					if (level == null)
					{
						level = document_0.GetElement(((Element)object_1).LevelId) as Level;
					}
					if (level != null)
					{
						List<FamilyInstance> list3 = new List<FamilyInstance>();
						List<FamilyInstance> list4 = new List<FamilyInstance>();
						for (int i = 0; i < list2.Count - 1; i++)
						{
							XYZ xYZ2 = list2[i];
							XYZ xYZ3 = list2[i + 1];
							if (!(xYZ2.DistanceTo(xYZ3) >= 25.0 / 762.0))
							{
								continue;
							}
							Line curve = Line.CreateBound(xYZ2, xYZ3);
							FamilyInstance familyInstance = document_0.Create.NewFamilyInstance(curve, symbol, level, StructuralType.Beam);
							if (familyInstance == null)
							{
								continue;
							}
							jvglQqBp8ap((Element)object_1, familyInstance);
							double num = YPnlQKZX8dS(new XYZ((xYZ2.X + xYZ3.X) / 2.0, (xYZ2.Y + xYZ3.Y) / 2.0, (xYZ2.Z + xYZ3.Z) / 2.0), endPoint, xYZ);
							bool flag = false;
							foreach (double[] item2 in list_1)
							{
								if (num > item2[0] + 0.016404199475065617 && !(num >= item2[1] - 0.016404199475065617))
								{
									flag = true;
									break;
								}
							}
							if (!flag)
							{
								list3.Add(familyInstance);
							}
							else
							{
								list4.Add(familyInstance);
							}
						}
						if (list3.Count != 0 || list4.Count != 0)
						{
							if (list3.Count != 0)
							{
								document_0.Delete(((Element)object_1).Id);
								foreach (FamilyInstance item3 in list4)
								{
									document_0.Delete(item3.Id);
									int_0++;
								}
								return list3.Count;
							}
							foreach (FamilyInstance item4 in list4)
							{
								document_0.Delete(item4.Id);
							}
							return 0;
						}
						return 0;
					}
					return 0;
				}
				return 0;
			}
			return 0;
		}
		return 0;
	}

	private static void jvglQqBp8ap(Element element_0, Element element_1)
	{
		BuiltInParameter[] array = new BuiltInParameter[5]
		{
			BuiltInParameter.STRUCTURAL_BEAM_END0_ELEVATION,
			BuiltInParameter.STRUCTURAL_BEAM_END1_ELEVATION,
			BuiltInParameter.Y_OFFSET_VALUE,
			BuiltInParameter.Z_OFFSET_VALUE,
			BuiltInParameter.STRUCTURAL_BEND_DIR_ANGLE
		};
		foreach (BuiltInParameter parameterId in array)
		{
			try
			{
				Parameter parameter = element_0.get_Parameter(parameterId);
				if (parameter != null && parameter.HasValue)
				{
					Parameter parameter2 = element_1.get_Parameter(parameterId);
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
		array = new BuiltInParameter[4]
		{
			BuiltInParameter.STRUCTURAL_BEAM_ORIENTATION,
			BuiltInParameter.Z_JUSTIFICATION,
			BuiltInParameter.Y_JUSTIFICATION,
			BuiltInParameter.STRUCTURAL_MATERIAL_PARAM
		};
		foreach (BuiltInParameter parameterId2 in array)
		{
			try
			{
				Parameter parameter3 = element_0.get_Parameter(parameterId2);
				if (parameter3 == null || !parameter3.HasValue)
				{
					continue;
				}
				Parameter parameter4 = element_1.get_Parameter(parameterId2);
				if (parameter4 == null || parameter4.IsReadOnly)
				{
					continue;
				}
				if (parameter3.StorageType != StorageType.Integer)
				{
					if (parameter3.StorageType == StorageType.ElementId)
					{
						parameter4.Set(parameter3.AsElementId());
					}
				}
				else
				{
					parameter4.Set(parameter3.AsInteger());
				}
			}
			catch
			{
			}
		}
		try
		{
			Parameter parameter5 = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
			if (parameter5 != null && parameter5.HasValue && parameter5.StorageType == StorageType.String)
			{
				string value = parameter5.AsString();
				if (!string.IsNullOrEmpty(value))
				{
					Parameter parameter6 = element_1.get_Parameter(BuiltInParameter.DOOR_NUMBER);
					if (parameter6 != null && !parameter6.IsReadOnly)
					{
						parameter6.Set(value);
					}
				}
			}
		}
		catch
		{
		}
		try
		{
			Parameter parameter7 = element_0.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
			if (parameter7 == null || !parameter7.HasValue || parameter7.StorageType != StorageType.String)
			{
				return;
			}
			string value2 = parameter7.AsString();
			if (!string.IsNullOrEmpty(value2))
			{
				Parameter parameter8 = element_1.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
				if (parameter8 != null && !parameter8.IsReadOnly)
				{
					parameter8.Set(value2);
				}
			}
		}
		catch
		{
		}
	}

	private static XYZ fmTlQg0Sc1I(Element element_0)
	{
		if (element_0.Location is LocationPoint locationPoint)
		{
			return locationPoint.Point;
		}
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ == null)
		{
			return null;
		}
		return new XYZ((boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) / 2.0, (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) / 2.0, (boundingBoxXYZ.Min.Z + boundingBoxXYZ.Max.Z) / 2.0);
	}

	private static double eg8lQa01GtK(BoundingBoxXYZ boundingBoxXYZ_0, XYZ xyz_0)
	{
		XYZ[] array = new XYZ[4]
		{
			new XYZ(boundingBoxXYZ_0.Min.X, boundingBoxXYZ_0.Min.Y, 0.0),
			new XYZ(boundingBoxXYZ_0.Max.X, boundingBoxXYZ_0.Min.Y, 0.0),
			new XYZ(boundingBoxXYZ_0.Max.X, boundingBoxXYZ_0.Max.Y, 0.0),
			new XYZ(boundingBoxXYZ_0.Min.X, boundingBoxXYZ_0.Max.Y, 0.0)
		};
		XYZ xYZ = new XYZ((boundingBoxXYZ_0.Min.X + boundingBoxXYZ_0.Max.X) / 2.0, (boundingBoxXYZ_0.Min.Y + boundingBoxXYZ_0.Max.Y) / 2.0, 0.0);
		XYZ source = new XYZ(xyz_0.X, xyz_0.Y, 0.0).Normalize();
		double num = 0.0;
		XYZ[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			double num2 = Math.Abs((array2[i] - xYZ).DotProduct(source));
			if (!(num2 <= num))
			{
				num = num2;
			}
		}
		return num;
	}

	private static double YPnlQKZX8dS(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		return (xyz_0 - xyz_1).DotProduct(xyz_2);
	}

	private static XYZ L5YlQEXkIQ4(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3)
	{
		double x = xyz_1.X;
		double y = xyz_1.Y;
		double x2 = xyz_3.X;
		double y2 = xyz_3.Y;
		double num = x * y2 - y * x2;
		if (Math.Abs(num) >= 1E-10)
		{
			double num2 = xyz_2.X - xyz_0.X;
			double num3 = xyz_2.Y - xyz_0.Y;
			double num4 = (num2 * y2 - num3 * x2) / num;
			return new XYZ(xyz_0.X + num4 * x, xyz_0.Y + num4 * y, xyz_0.Z);
		}
		return null;
	}

	private static List<XYZ> OYOlQ4n8Ic9(List<XYZ> list_0)
	{
		if (list_0.Count > 1)
		{
			List<XYZ> list = new List<XYZ> { list_0[0] };
			for (int i = 1; i < list_0.Count; i++)
			{
				if (!(list_0[i].DistanceTo(list.Last()) <= 0.016404199475065617))
				{
					list.Add(list_0[i]);
				}
			}
			return list;
		}
		return list_0;
	}

	internal static bool vC4qOwQ6Z0c4WUlECqum()
	{
		return Ej5j7xQ63xTpFSBNgXLJ == null;
	}
}
