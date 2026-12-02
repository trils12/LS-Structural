using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Estimation.Quantity;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class StructuralJoinHelper
{
	private class TpU6OePsqSxcrGbiP7le : IFailuresPreprocessor
	{
		internal static object xOWMgLXt8xaOvs4mqtkx;

		public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor_0)
		{
			foreach (FailureMessageAccessor failureMessage in failuresAccessor_0.GetFailureMessages())
			{
				if (failureMessage.GetSeverity() == FailureSeverity.Warning)
				{
					failuresAccessor_0.DeleteWarning(failureMessage);
				}
			}
			return FailureProcessingResult.Continue;
		}

		internal static bool Ne3euTXt51IIfdcw7SLU()
		{
			return xOWMgLXt8xaOvs4mqtkx == null;
		}
	}

	internal static object cGQV9mwGbB8YvgICW5Dw;

	public static bool oyBU07LkMdR(Element element_0)
	{
		if (element_0 != null)
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.WALL_STRUCTURAL_SIGNIFICANT);
			if (parameter == null || parameter.StorageType != StorageType.Integer || parameter.AsInteger() != 1)
			{
				if (element_0 is Wall wall)
				{
					try
					{
						if (wall.StructuralUsage != StructuralWallUsage.NonBearing)
						{
							return true;
						}
					}
					catch
					{
					}
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public static StructuralJoinCategory? oWeU0O6yJnB(Element element_0)
	{
		if (element_0?.Category != null)
		{
			return (BuiltInCategory)element_0.Category.Id.bqynAg4Pog4() switch
			{
				BuiltInCategory.OST_Floors => (StructuralJoinCategory?)StructuralJoinCategory.Floor, 
				BuiltInCategory.OST_StructuralColumns => StructuralJoinCategory.Column, 
				BuiltInCategory.OST_StructuralFraming => StructuralJoinCategory.Beam, 
				BuiltInCategory.OST_StructuralFoundation => StructuralJoinCategory.Foundation, 
				BuiltInCategory.OST_GenericModel => StructuralJoinCategory.GenericModel, 
				BuiltInCategory.OST_Columns => StructuralJoinCategory.Column, 
				BuiltInCategory.OST_Walls => (!oyBU07LkMdR(element_0)) ? StructuralJoinCategory.ArchWall : StructuralJoinCategory.Wall, 
				_ => null, 
			};
		}
		return null;
	}

	public static string Aa0U0qrvnAl(StructuralJoinCategory structuralJoinCategory_0)
	{
		return structuralJoinCategory_0 switch
		{
			StructuralJoinCategory.GenericModel => "Generic Model", 
			StructuralJoinCategory.ArchWall => "Tường KT", 
			StructuralJoinCategory.Floor => "Sàn", 
			StructuralJoinCategory.Foundation => "Móng", 
			StructuralJoinCategory.Wall => "Vách", 
			StructuralJoinCategory.Column => "Cột", 
			StructuralJoinCategory.Beam => "Dầm", 
			_ => "Khác", 
		};
	}

	private static bool LB1U0gFFPrK(StructuralJoinCategory structuralJoinCategory_0)
	{
		if (structuralJoinCategory_0 == StructuralJoinCategory.Beam || structuralJoinCategory_0 == StructuralJoinCategory.Wall || structuralJoinCategory_0 == StructuralJoinCategory.ArchWall)
		{
			return true;
		}
		return structuralJoinCategory_0 == StructuralJoinCategory.GenericModel;
	}

	public static string WJrU0aUQYNS(Element element_0, StructuralJoinCategory structuralJoinCategory_0)
	{
		string value = Aa0U0qrvnAl(structuralJoinCategory_0);
		string value2 = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString()?.Trim();
		string value3 = "";
		ElementId typeId = element_0.GetTypeId();
		object obj;
		if (typeId != ElementId.InvalidElementId)
		{
			Element element = element_0.Document.GetElement(typeId);
			if (element != null)
			{
				obj = element.Name;
				if (obj != null)
				{
					goto IL_0059;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_0059;
		}
		goto IL_005a;
		IL_0059:
		value3 = (string)obj;
		goto IL_005a;
		IL_005a:
		if (string.IsNullOrEmpty(value2))
		{
			if (string.IsNullOrEmpty(value3))
			{
				return $"{value} - ID:{element_0.Id.bqynAg4Pog4()}";
			}
			return $"{value} ({value3}) - ID:{element_0.Id.bqynAg4Pog4()}";
		}
		return $"{value} {value2} ({value3})";
	}

	public static string imrU0KZEb6A(Element element_0)
	{
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.SCHEDULE_BASE_LEVEL_PARAM) ?? element_0.get_Parameter(BuiltInParameter.SCHEDULE_LEVEL_PARAM) ?? element_0.get_Parameter(BuiltInParameter.FAMILY_LEVEL_PARAM) ?? element_0.get_Parameter(BuiltInParameter.LEVEL_PARAM);
		if (parameter == null || !parameter.HasValue || !(element_0.Document.GetElement(parameter.AsElementId()) is Level level))
		{
			if (!(element_0.LevelId != ElementId.InvalidElementId) || !(element_0.Document.GetElement(element_0.LevelId) is Level level2))
			{
				return "-";
			}
			return level2.Name;
		}
		return level.Name;
	}

	public static List<Solid> X5eU0E1SgcG(Element element_0)
	{
		List<Solid> list = new List<Solid>();
		Options options = new Options
		{
			DetailLevel = ViewDetailLevel.Fine,
			ComputeReferences = false,
			IncludeNonVisibleObjects = false
		};
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (geometryElement != null)
		{
			MPHU04t8A1c(geometryElement, list, Transform.Identity);
		}
		return list;
	}

	private static void MPHU04t8A1c(GeometryElement geometryElement_0, List<Solid> list_0, Transform transform_0)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Solid { Volume: >1E-06 } solid))
			{
				if (item is GeometryInstance geometryInstance)
				{
					GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
					if (instanceGeometry != null)
					{
						MPHU04t8A1c(instanceGeometry, list_0, Transform.Identity);
					}
				}
			}
			else if (!transform_0.IsIdentity)
			{
				list_0.Add(SolidUtils.CreateTransformed(solid, transform_0));
			}
			else
			{
				list_0.Add(solid);
			}
		}
	}

	public static bool Q9bU0odiqky(BoundingBoxXYZ boundingBoxXYZ_0, BoundingBoxXYZ boundingBoxXYZ_1, double double_0 = 0.0001)
	{
		if (boundingBoxXYZ_0 == null || boundingBoxXYZ_1 == null)
		{
			return false;
		}
		if (!(boundingBoxXYZ_0.Min.X - double_0 <= boundingBoxXYZ_1.Max.X) || boundingBoxXYZ_0.Max.X + double_0 < boundingBoxXYZ_1.Min.X)
		{
			return false;
		}
		if (!(boundingBoxXYZ_0.Min.Y - double_0 <= boundingBoxXYZ_1.Max.Y) || !(boundingBoxXYZ_0.Max.Y + double_0 >= boundingBoxXYZ_1.Min.Y))
		{
			return false;
		}
		if (!(boundingBoxXYZ_0.Min.Z - double_0 <= boundingBoxXYZ_1.Max.Z) || boundingBoxXYZ_0.Max.Z + double_0 < boundingBoxXYZ_1.Min.Z)
		{
			return false;
		}
		return true;
	}

	public static BoundingBoxXYZ? AcGU0kjELbX(BoundingBoxXYZ boundingBoxXYZ_0, BoundingBoxXYZ boundingBoxXYZ_1, double double_0 = 0.0)
	{
		if (boundingBoxXYZ_0 == null || boundingBoxXYZ_1 == null)
		{
			return null;
		}
		double num = Math.Max(boundingBoxXYZ_0.Min.X - double_0, boundingBoxXYZ_1.Min.X - double_0);
		double num2 = Math.Max(boundingBoxXYZ_0.Min.Y - double_0, boundingBoxXYZ_1.Min.Y - double_0);
		double num3 = Math.Max(boundingBoxXYZ_0.Min.Z - double_0, boundingBoxXYZ_1.Min.Z - double_0);
		double num4 = Math.Min(boundingBoxXYZ_0.Max.X + double_0, boundingBoxXYZ_1.Max.X + double_0);
		double num5 = Math.Min(boundingBoxXYZ_0.Max.Y + double_0, boundingBoxXYZ_1.Max.Y + double_0);
		double num6 = Math.Min(boundingBoxXYZ_0.Max.Z + double_0, boundingBoxXYZ_1.Max.Z + double_0);
		if (!(num <= num4) || !(num2 <= num5) || num3 > num6)
		{
			return null;
		}
		return new BoundingBoxXYZ
		{
			Min = new XYZ(num, num2, num3),
			Max = new XYZ(num4, num5, num6)
		};
	}

	private static bool m48U0A6Lr8q(XYZ xyz_0, BoundingBoxXYZ boundingBoxXYZ_0, double double_0)
	{
		if (xyz_0.X < boundingBoxXYZ_0.Min.X - double_0 || !(xyz_0.X <= boundingBoxXYZ_0.Max.X + double_0) || !(xyz_0.Y >= boundingBoxXYZ_0.Min.Y - double_0) || !(xyz_0.Y <= boundingBoxXYZ_0.Max.Y + double_0) || !(xyz_0.Z >= boundingBoxXYZ_0.Min.Z - double_0))
		{
			return false;
		}
		return xyz_0.Z <= boundingBoxXYZ_0.Max.Z + double_0;
	}

	private static bool nOYU0FpiIs9(Curve curve_0, BoundingBoxXYZ boundingBoxXYZ_0, double double_0)
	{
		if (!curve_0.IsBound)
		{
			return true;
		}
		XYZ endPoint = curve_0.GetEndPoint(0);
		XYZ endPoint2 = curve_0.GetEndPoint(1);
		double num = Math.Min(endPoint.X, endPoint2.X) - double_0;
		double num2 = Math.Max(endPoint.X, endPoint2.X) + double_0;
		double num3 = Math.Min(endPoint.Y, endPoint2.Y) - double_0;
		double num4 = Math.Max(endPoint.Y, endPoint2.Y) + double_0;
		double num5 = Math.Min(endPoint.Z, endPoint2.Z) - double_0;
		double num6 = Math.Max(endPoint.Z, endPoint2.Z) + double_0;
		if (num2 < boundingBoxXYZ_0.Min.X || num > boundingBoxXYZ_0.Max.X)
		{
			return false;
		}
		if (!(num4 < boundingBoxXYZ_0.Min.Y) && num3 <= boundingBoxXYZ_0.Max.Y)
		{
			if (num6 < boundingBoxXYZ_0.Min.Z || num5 > boundingBoxXYZ_0.Max.Z)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public static bool YOoU0YwSHk9(List<Solid> list_0, List<Solid> list_1, BoundingBoxXYZ boundingBoxXYZ_0, BoundingBoxXYZ boundingBoxXYZ_1)
	{
		BoundingBoxXYZ boundingBoxXYZ = AcGU0kjELbX(boundingBoxXYZ_0, boundingBoxXYZ_1, 0.0033);
		if (boundingBoxXYZ != null)
		{
			foreach (Solid item in list_0)
			{
				if (item.Faces.IsEmpty || item.Edges.IsEmpty)
				{
					continue;
				}
				foreach (Solid item2 in list_1)
				{
					if (!item2.Faces.IsEmpty && !item2.Edges.IsEmpty)
					{
						if (NaKU0d4ExRG(item.Edges, item2.Faces, boundingBoxXYZ))
						{
							return true;
						}
						if (NaKU0d4ExRG(item2.Edges, item.Faces, boundingBoxXYZ))
						{
							return true;
						}
					}
				}
			}
			return false;
		}
		return false;
	}

	private static bool NaKU0d4ExRG(EdgeArray edgeArray_0, FaceArray faceArray_0, BoundingBoxXYZ boundingBoxXYZ_0)
	{
		List<Curve> list = new List<Curve>();
		List<XYZ> list2 = new List<XYZ>();
		foreach (Edge item in edgeArray_0)
		{
			try
			{
				Curve curve = item.AsCurve();
				if (!(curve == null) && curve.IsBound && nOYU0FpiIs9(curve, boundingBoxXYZ_0, 0.0033))
				{
					list.Add(curve);
					XYZ endPoint = curve.GetEndPoint(0);
					XYZ xYZ = curve.Evaluate(0.5, normalized: true);
					XYZ endPoint2 = curve.GetEndPoint(1);
					if (m48U0A6Lr8q(endPoint, boundingBoxXYZ_0, 0.0033))
					{
						list2.Add(endPoint);
					}
					if (m48U0A6Lr8q(xYZ, boundingBoxXYZ_0, 0.0033))
					{
						list2.Add(xYZ);
					}
					if (m48U0A6Lr8q(endPoint2, boundingBoxXYZ_0, 0.0033))
					{
						list2.Add(endPoint2);
					}
				}
			}
			catch
			{
			}
		}
		if (list.Count != 0)
		{
			foreach (Face item2 in faceArray_0)
			{
				try
				{
					foreach (XYZ item3 in list2)
					{
						IntersectionResult intersectionResult = item2.Project(item3);
						if (intersectionResult != null && !(intersectionResult.Distance > 0.0033))
						{
							return true;
						}
					}
					foreach (Curve item4 in list)
					{
						SetComparisonResult setComparisonResult = item2.Intersect(item4);
						if (setComparisonResult == SetComparisonResult.Overlap || setComparisonResult == SetComparisonResult.Subset)
						{
							return true;
						}
					}
				}
				catch
				{
				}
			}
			return false;
		}
		return false;
	}

	public static List<JoinPairItem> fMrU0pR0BsC(Document document_0, string string_0, ICollection<ElementId>? selectedIds, string string_1, bool bool_0, bool bool_1, bool bool_2, bool bool_3, bool bool_4, bool bool_5, bool bool_6, bool bool_7, string string_2, JoinPriorityMatrix yg4mwyU0jFI36JulNkA7_0, out string string_3)
	{
		List<JoinPairItem> list = new List<JoinPairItem>();
		string_3 = "";
		List<BuiltInCategory> list2 = new List<BuiltInCategory>();
		if (bool_0)
		{
			list2.Add(BuiltInCategory.OST_StructuralColumns);
			list2.Add(BuiltInCategory.OST_Columns);
		}
		if (bool_1)
		{
			list2.Add(BuiltInCategory.OST_StructuralFraming);
		}
		if (bool_2 | bool_5)
		{
			list2.Add(BuiltInCategory.OST_Walls);
		}
		if (bool_3)
		{
			list2.Add(BuiltInCategory.OST_Floors);
		}
		if (bool_4)
		{
			list2.Add(BuiltInCategory.OST_StructuralFoundation);
		}
		if (bool_6)
		{
			list2.Add(BuiltInCategory.OST_GenericModel);
		}
		if (!list2.Any())
		{
			string_3 = "Chưa chọn loại cấu kiện nào trong bộ lọc!";
			return list;
		}
		FilteredElementCollector filteredElementCollector;
		if (string_0 == "selection" && selectedIds != null && selectedIds.Count > 0)
		{
			filteredElementCollector = new FilteredElementCollector(document_0, selectedIds);
		}
		else if (string_0 == "active_view" && document_0.ActiveView != null)
		{
			filteredElementCollector = ((!(document_0.ActiveView is View3D) && !(document_0.ActiveView is ViewPlan) && !(document_0.ActiveView is ViewSection)) ? new FilteredElementCollector(document_0) : new FilteredElementCollector(document_0, document_0.ActiveView.Id));
		}
		else
		{
			filteredElementCollector = new FilteredElementCollector(document_0);
		}
		ElementMulticategoryFilter filter = new ElementMulticategoryFilter(list2.Select((BuiltInCategory c) => ElementIdCompat.KSInAEUoaV8((int)c)).ToList());
		IList<Element> list3 = filteredElementCollector.WherePasses(filter).WhereElementIsNotElementType().ToElements();
		if (string_0 == "level" && !string.IsNullOrEmpty(string_1) && string_1 != "Tất cả các tầng")
		{
			list3 = list3.Where((Element e) => imrU0KZEb6A(e) == string_1).ToList();
		}
		if (!string.IsNullOrWhiteSpace(string_2))
		{
			string ITfPsEpFtuH = string_2.Trim().ToLowerInvariant();
			list3 = list3.Where((Element e) =>
			{
				Parameter parameter = e.get_Parameter(BuiltInParameter.DOOR_NUMBER);
				object obj4;
				if (parameter != null)
				{
					string text = parameter.AsString();
					if (text != null)
					{
						obj4 = text.ToLowerInvariant();
						if (obj4 != null)
						{
							goto IL_0032;
						}
					}
					else
					{
						obj4 = null;
					}
				}
				else
				{
					obj4 = null;
				}
				obj4 = "";
				goto IL_0032;
				IL_0032:
				return ((string)obj4).Contains(ITfPsEpFtuH);
			}).ToList();
		}
		Dictionary<ElementId, (Element, StructuralJoinCategory, BoundingBoxXYZ)> dictionary = new Dictionary<ElementId, (Element, StructuralJoinCategory, BoundingBoxXYZ)>();
		Dictionary<StructuralJoinCategory, List<(Element, BoundingBoxXYZ)>> dictionary2 = new Dictionary<StructuralJoinCategory, List<(Element, BoundingBoxXYZ)>>();
		foreach (StructuralJoinCategory value6 in Enum.GetValues(typeof(StructuralJoinCategory)))
		{
			dictionary2[value6] = new List<(Element, BoundingBoxXYZ)>();
		}
		foreach (Element item9 in list3)
		{
			StructuralJoinCategory? structuralJoinCategory = oWeU0O6yJnB(item9);
			if (structuralJoinCategory.HasValue && (structuralJoinCategory.Value != StructuralJoinCategory.Wall || bool_2) && (structuralJoinCategory.Value != StructuralJoinCategory.ArchWall || bool_5))
			{
				BoundingBoxXYZ boundingBoxXYZ = item9.get_BoundingBox(document_0.ActiveView) ?? item9.get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					dictionary[item9.Id] = (item9, structuralJoinCategory.Value, boundingBoxXYZ);
					dictionary2[structuralJoinCategory.Value].Add((item9, boundingBoxXYZ));
				}
			}
		}
		int count = dictionary2[StructuralJoinCategory.Column].Count;
		int count2 = dictionary2[StructuralJoinCategory.Beam].Count;
		int count3 = dictionary2[StructuralJoinCategory.Wall].Count;
		int count4 = dictionary2[StructuralJoinCategory.Floor].Count;
		int count5 = dictionary2[StructuralJoinCategory.Foundation].Count;
		int count6 = dictionary2[StructuralJoinCategory.ArchWall].Count;
		int count7 = dictionary2[StructuralJoinCategory.GenericModel].Count;
		string_3 = $"Đã nạp {dictionary.Count} cấu kiện (Cột: {count}, Dầm: {count2}, Vách: {count3}, Sàn: {count4}, Móng: {count5}, Tường KT: {count6}, Generic: {count7})";
		if (dictionary.Count != 0)
		{
			HashSet<string> hashSet = new HashSet<string>();
			int num = 1;
			foreach (KeyValuePair<ElementId, (Element, StructuralJoinCategory, BoundingBoxXYZ)> item10 in dictionary)
			{
				Element item = item10.Value.Item1;
				StructuralJoinCategory item2 = item10.Value.Item2;
				BoundingBoxXYZ item3 = item10.Value.Item3;
				try
				{
					ICollection<ElementId> joinedElements = JoinGeometryUtils.GetJoinedElements(document_0, item);
					if (joinedElements == null || joinedElements.Count <= 0)
					{
						continue;
					}
					foreach (ElementId item11 in joinedElements)
					{
						if (!dictionary.TryGetValue(item11, out var value))
						{
							continue;
						}
						var (element, structuralJoinCategory2, boundingBoxXYZ2) = value;
						if (item2 == structuralJoinCategory2 && !LB1U0gFFPrK(item2))
						{
							continue;
						}
						int value2 = Math.Min(item.Id.bqynAg4Pog4(), element.Id.bqynAg4Pog4());
						int value3 = Math.Max(item.Id.bqynAg4Pog4(), element.Id.bqynAg4Pog4());
						string item4 = $"{value2}_{value3}";
						if (!hashSet.Add(item4))
						{
							continue;
						}
						BoundingBoxXYZ boundingBoxXYZ3 = AcGU0kjELbX(item3, boundingBoxXYZ2, 0.0033);
						double num2 = 0.0;
						bool isTouchContact = false;
						if (boundingBoxXYZ3 != null)
						{
							double num3 = Math.Max(0.0, Math.Min(item3.Max.X, boundingBoxXYZ2.Max.X) - Math.Max(item3.Min.X, boundingBoxXYZ2.Min.X));
							double num4 = Math.Max(0.0, Math.Min(item3.Max.Y, boundingBoxXYZ2.Max.Y) - Math.Max(item3.Min.Y, boundingBoxXYZ2.Min.Y));
							double num5 = Math.Max(0.0, Math.Min(item3.Max.Z, boundingBoxXYZ2.Max.Z) - Math.Max(item3.Min.Z, boundingBoxXYZ2.Min.Z));
							double num6 = num3 * num4 * num5;
							if (num6 <= 1E-06)
							{
								isTouchContact = true;
							}
							else
							{
								num2 = Math.Round(num6 * 0.028316846592, 4);
								if (num2 < 0.0001)
								{
									num2 = 0.0001;
								}
							}
						}
						JoinPairItem joinPairItem2 = new JoinPairItem
						{
							Id = num++,
							ElementIdA = item.Id,
							ElementIdB = element.Id,
							CatA = item2,
							CatB = structuralJoinCategory2,
							CategoryNameA = Aa0U0qrvnAl(item2),
							CategoryNameB = Aa0U0qrvnAl(structuralJoinCategory2),
							ElementNameA = WJrU0aUQYNS(item, item2),
							ElementNameB = WJrU0aUQYNS(element, structuralJoinCategory2),
							LevelNameA = imrU0KZEb6A(item),
							LevelNameB = imrU0KZEb6A(element),
							IntersectVolumeM3 = num2,
							IsTouchContact = isTouchContact,
							BoxA = item3,
							BoxB = boundingBoxXYZ2,
							IntersectBox = boundingBoxXYZ3
						};
						wp2U0tIBQXG(document_0, joinPairItem2, item, element, yg4mwyU0jFI36JulNkA7_0);
						list.Add(joinPairItem2);
					}
				}
				catch
				{
				}
			}
			List<StructuralJoinCategory> list4 = Enum.GetValues(typeof(StructuralJoinCategory)).Cast<StructuralJoinCategory>().ToList();
			double double_ = ((!bool_7) ? 0.0001 : 0.0033);
			for (int num7 = 0; num7 < list4.Count; num7++)
			{
				StructuralJoinCategory structuralJoinCategory3 = list4[num7];
				List<(Element, BoundingBoxXYZ)> list5 = dictionary2[structuralJoinCategory3];
				if (!list5.Any())
				{
					continue;
				}
				for (int num8 = num7; num8 < list4.Count; num8++)
				{
					StructuralJoinCategory structuralJoinCategory4 = list4[num8];
					List<(Element, BoundingBoxXYZ)> list6 = dictionary2[structuralJoinCategory4];
					if (!list6.Any() || (num7 == num8 && !LB1U0gFFPrK(structuralJoinCategory3)))
					{
						continue;
					}
					foreach (var item12 in list5)
					{
						Element item5 = item12.Item1;
						BoundingBoxXYZ item6 = item12.Item2;
						List<Solid> list7 = null;
						foreach (var item13 in list6)
						{
							var (element2, _) = item13;
							if (item5.Id == element2.Id)
							{
								continue;
							}
							int value4 = Math.Min(item5.Id.bqynAg4Pog4(), element2.Id.bqynAg4Pog4());
							int value5 = Math.Max(item5.Id.bqynAg4Pog4(), element2.Id.bqynAg4Pog4());
							string item7 = $"{value4}_{value5}";
							if (hashSet.Contains(item7))
							{
								continue;
							}
							BoundingBoxXYZ item8 = item13.Item2;
							if (!Q9bU0odiqky(item6, item8, double_))
							{
								continue;
							}
							if (list7 == null)
							{
								list7 = X5eU0E1SgcG(item5);
							}
							if (!list7.Any())
							{
								break;
							}
							List<Solid> list8 = X5eU0E1SgcG(element2);
							if (!list8.Any())
							{
								continue;
							}
							double num9 = 0.0;
							Solid solid = null;
							foreach (Solid item14 in list7)
							{
								foreach (Solid item15 in list8)
								{
									try
									{
										Solid solid2 = BooleanOperationsUtils.ExecuteBooleanOperation(item14, item15, BooleanOperationsType.Intersect);
										if (solid2 != null && solid2.Volume > 1E-06)
										{
											num9 += solid2.Volume;
											if (solid == null)
											{
												solid = solid2;
											}
										}
									}
									catch
									{
									}
								}
							}
							if (num9 <= 1E-06)
							{
								if (bool_7 && YOoU0YwSHk9(list7, list8, item6, item8))
								{
									hashSet.Add(item7);
									JoinPairItem joinPairItem3 = new JoinPairItem
									{
										Id = num++,
										ElementIdA = item5.Id,
										ElementIdB = element2.Id,
										CatA = structuralJoinCategory3,
										CatB = structuralJoinCategory4,
										CategoryNameA = Aa0U0qrvnAl(structuralJoinCategory3),
										CategoryNameB = Aa0U0qrvnAl(structuralJoinCategory4),
										ElementNameA = WJrU0aUQYNS(item5, structuralJoinCategory3),
										ElementNameB = WJrU0aUQYNS(element2, structuralJoinCategory4),
										LevelNameA = imrU0KZEb6A(item5),
										LevelNameB = imrU0KZEb6A(element2),
										IntersectVolumeM3 = 0.0,
										IsTouchContact = true,
										BoxA = item6,
										BoxB = item8,
										IntersectBox = AcGU0kjELbX(item6, item8, 0.0033)
									};
									wp2U0tIBQXG(document_0, joinPairItem3, item5, element2, yg4mwyU0jFI36JulNkA7_0);
									list.Add(joinPairItem3);
								}
								continue;
							}
							hashSet.Add(item7);
							double num10 = Math.Round(num9 * 0.028316846592, 4);
							if (!(num10 >= 0.0001))
							{
								num10 = 0.0001;
							}
							JoinPairItem joinPairItem4 = new JoinPairItem
							{
								Id = num++,
								ElementIdA = item5.Id,
								ElementIdB = element2.Id,
								CatA = structuralJoinCategory3,
								CatB = structuralJoinCategory4,
								CategoryNameA = Aa0U0qrvnAl(structuralJoinCategory3),
								CategoryNameB = Aa0U0qrvnAl(structuralJoinCategory4),
								ElementNameA = WJrU0aUQYNS(item5, structuralJoinCategory3),
								ElementNameB = WJrU0aUQYNS(element2, structuralJoinCategory4),
								LevelNameA = imrU0KZEb6A(item5),
								LevelNameB = imrU0KZEb6A(element2),
								IntersectVolumeM3 = num10,
								IsTouchContact = false,
								BoxA = item6,
								BoxB = item8
							};
							object obj3;
							if ((object)solid != null)
							{
								obj3 = solid.GetBoundingBox();
								if (obj3 != null)
								{
									goto IL_0d3f;
								}
							}
							else
							{
								obj3 = null;
							}
							obj3 = AcGU0kjELbX(item6, item8);
							goto IL_0d3f;
							IL_0d3f:
							joinPairItem4.IntersectBox = (BoundingBoxXYZ?)obj3;
							JoinPairItem joinPairItem5 = joinPairItem4;
							wp2U0tIBQXG(document_0, joinPairItem5, item5, element2, yg4mwyU0jFI36JulNkA7_0);
							list.Add(joinPairItem5);
						}
					}
				}
			}
			return list;
		}
		return list;
	}

	public static void wp2U0tIBQXG(Document document_0, JoinPairItem joinPairItem_0, Element element_0, Element element_1, JoinPriorityMatrix yg4mwyU0jFI36JulNkA7_0)
	{
		string categoryNameA = joinPairItem_0.CategoryNameA;
		string categoryNameB = joinPairItem_0.CategoryNameB;
		bool flag = yg4mwyU0jFI36JulNkA7_0.EUIU0TemaBZ(joinPairItem_0.CatA, joinPairItem_0.CatB);
		bool flag2 = yg4mwyU0jFI36JulNkA7_0.EUIU0TemaBZ(joinPairItem_0.CatB, joinPairItem_0.CatA);
		if (joinPairItem_0.CatA != joinPairItem_0.CatB)
		{
			if (!flag)
			{
				if (flag2)
				{
					joinPairItem_0.MatrixDirection = categoryNameB + " cắt " + categoryNameA;
				}
				else
				{
					joinPairItem_0.MatrixDirection = "Chưa đặt trong Ma trận";
				}
			}
			else
			{
				joinPairItem_0.MatrixDirection = categoryNameA + " cắt " + categoryNameB;
			}
		}
		else
		{
			joinPairItem_0.MatrixDirection = "Cùng loại (" + categoryNameA + ")";
		}
		try
		{
			if (!JoinGeometryUtils.AreElementsJoined(document_0, element_0, element_1))
			{
				joinPairItem_0.Status = ClashJoinStatus.Unjoined;
			}
			else if (flag)
			{
				bool flag3 = JoinGeometryUtils.IsCuttingElementInJoin(document_0, element_0, element_1);
				joinPairItem_0.Status = ((!flag3) ? ClashJoinStatus.WrongOrder : ClashJoinStatus.Correct);
			}
			else if (!flag2)
			{
				joinPairItem_0.Status = ClashJoinStatus.Correct;
			}
			else
			{
				bool flag4 = JoinGeometryUtils.IsCuttingElementInJoin(document_0, element_1, element_0);
				joinPairItem_0.Status = ((!flag4) ? ClashJoinStatus.WrongOrder : ClashJoinStatus.Correct);
			}
		}
		catch
		{
			joinPairItem_0.Status = ClashJoinStatus.CannotJoin;
		}
	}

	public static (int, int, int) mJ9U0zSnCJ4(Document document_0, IEnumerable<JoinPairItem> ienumerable_0, JoinPriorityMatrix yg4mwyU0jFI36JulNkA7_0)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		using (TransactionGroup transactionGroup = new TransactionGroup(document_0, "HT-Structural Auto Join"))
		{
			transactionGroup.Start();
			using (Transaction transaction = new Transaction(document_0, "Auto Join Elements"))
			{
				FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
				failureHandlingOptions.SetFailuresPreprocessor(new TpU6OePsqSxcrGbiP7le());
				transaction.SetFailureHandlingOptions(failureHandlingOptions);
				transaction.Start();
				foreach (JoinPairItem item in ienumerable_0)
				{
					Element element = document_0.GetElement(item.ElementIdA);
					Element element2 = document_0.GetElement(item.ElementIdB);
					if (element == null || element2 == null)
					{
						continue;
					}
					try
					{
						bool flag;
						if (!(flag = JoinGeometryUtils.AreElementsJoined(document_0, element, element2)))
						{
							JoinGeometryUtils.JoinGeometry(document_0, element, element2);
							num++;
							flag = true;
						}
						if (flag)
						{
							bool flag2 = yg4mwyU0jFI36JulNkA7_0.EUIU0TemaBZ(item.CatA, item.CatB);
							bool flag3 = yg4mwyU0jFI36JulNkA7_0.EUIU0TemaBZ(item.CatB, item.CatA);
							if (!flag2 || JoinGeometryUtils.IsCuttingElementInJoin(document_0, element, element2))
							{
								if (flag3 && !JoinGeometryUtils.IsCuttingElementInJoin(document_0, element2, element))
								{
									JoinGeometryUtils.SwitchJoinOrder(document_0, element2, element);
									num2++;
								}
							}
							else
							{
								JoinGeometryUtils.SwitchJoinOrder(document_0, element, element2);
								num2++;
							}
						}
						wp2U0tIBQXG(document_0, item, element, element2, yg4mwyU0jFI36JulNkA7_0);
					}
					catch
					{
						num3++;
					}
				}
				transaction.Commit();
			}
			transactionGroup.Assimilate();
		}
		return (num, num2, num3);
	}

	public static int q1dU2VPAgb2(Document document_0, IEnumerable<JoinPairItem> ienumerable_0)
	{
		int num = 0;
		using Transaction transaction = new Transaction(document_0, "Switch Join Order");
		transaction.Start();
		foreach (JoinPairItem item in ienumerable_0)
		{
			Element element = document_0.GetElement(item.ElementIdA);
			Element element2 = document_0.GetElement(item.ElementIdB);
			if (element == null || element2 == null)
			{
				continue;
			}
			try
			{
				if (JoinGeometryUtils.AreElementsJoined(document_0, element, element2))
				{
					JoinGeometryUtils.SwitchJoinOrder(document_0, element, element2);
					num++;
					item.Status = ((item.Status == ClashJoinStatus.Correct) ? ClashJoinStatus.WrongOrder : ClashJoinStatus.Correct);
				}
			}
			catch
			{
			}
		}
		transaction.Commit();
		return num;
	}

	public static int InEU2nFMlFQ(Document document_0, IEnumerable<JoinPairItem> ienumerable_0)
	{
		int num = 0;
		using Transaction transaction = new Transaction(document_0, "Unjoin Elements");
		transaction.Start();
		foreach (JoinPairItem item in ienumerable_0)
		{
			Element element = document_0.GetElement(item.ElementIdA);
			Element element2 = document_0.GetElement(item.ElementIdB);
			if (element == null || element2 == null)
			{
				continue;
			}
			try
			{
				if (JoinGeometryUtils.AreElementsJoined(document_0, element, element2))
				{
					JoinGeometryUtils.UnjoinGeometry(document_0, element, element2);
					num++;
					item.Status = ClashJoinStatus.Unjoined;
				}
			}
			catch
			{
			}
		}
		transaction.Commit();
		return num;
	}

	public static void iKXU2sLbx67(UIDocument uidocument_0, JoinPairItem joinPairItem_0)
	{
		Document document = uidocument_0.Document;
		Element element = document.GetElement(joinPairItem_0.ElementIdA);
		Element element2 = document.GetElement(joinPairItem_0.ElementIdB);
		if (element == null && element2 == null)
		{
			return;
		}
		BoundingBoxXYZ boundingBoxXYZ = element?.get_BoundingBox((View)null);
		BoundingBoxXYZ boundingBoxXYZ2 = element2?.get_BoundingBox((View)null);
		XYZ xYZ = new XYZ(Math.Min(boundingBoxXYZ?.Min.X ?? double.MaxValue, boundingBoxXYZ2?.Min.X ?? double.MaxValue), Math.Min(boundingBoxXYZ?.Min.Y ?? double.MaxValue, boundingBoxXYZ2?.Min.Y ?? double.MaxValue), Math.Min(boundingBoxXYZ?.Min.Z ?? double.MaxValue, boundingBoxXYZ2?.Min.Z ?? double.MaxValue));
		XYZ xYZ2 = new XYZ(Math.Max(boundingBoxXYZ?.Max.X ?? double.MinValue, boundingBoxXYZ2?.Max.X ?? double.MinValue), Math.Max(boundingBoxXYZ?.Max.Y ?? double.MinValue, boundingBoxXYZ2?.Max.Y ?? double.MinValue), Math.Max(boundingBoxXYZ?.Max.Z ?? double.MinValue, boundingBoxXYZ2?.Max.Z ?? double.MinValue));
		double num = 1.64;
		BoundingBoxXYZ sectionBox = new BoundingBoxXYZ
		{
			Min = new XYZ(xYZ.X - num, xYZ.Y - num, xYZ.Z - num),
			Max = new XYZ(xYZ2.X + num, xYZ2.Y + num, xYZ2.Z + num)
		};
		View3D view3D = uidocument_0.ActiveView as View3D;
		if (view3D == null || view3D.IsTemplate)
		{
			view3D = new FilteredElementCollector(document).OfClass(typeof(View3D)).Cast<View3D>().FirstOrDefault((View3D v) => !v.IsTemplate && v.Name.Contains("{3D}")) ?? new FilteredElementCollector(document).OfClass(typeof(View3D)).Cast<View3D>().FirstOrDefault((View3D v) => !v.IsTemplate);
		}
		if (view3D != null)
		{
			if (uidocument_0.ActiveView.Id != view3D.Id)
			{
				uidocument_0.ActiveView = view3D;
			}
			using (Transaction transaction = new Transaction(document, "Set Section Box 3D"))
			{
				transaction.Start();
				view3D.IsSectionBoxActive = true;
				view3D.SetSectionBox(sectionBox);
				transaction.Commit();
			}
			uidocument_0.ShowElements(new ElementId[2] { joinPairItem_0.ElementIdA, joinPairItem_0.ElementIdB });
		}
	}

	public static void ED9U2HNhVmf(UIDocument uidocument_0, JoinPairItem joinPairItem_0)
	{
		Document document = uidocument_0.Document;
		View activeView = document.ActiveView;
		if (activeView != null)
		{
			using (Transaction transaction = new Transaction(document, "Isolate Clash Pair"))
			{
				transaction.Start();
				activeView.IsolateElementsTemporary(new ElementId[2] { joinPairItem_0.ElementIdA, joinPairItem_0.ElementIdB });
				transaction.Commit();
			}
		}
	}

	internal static bool aYExUUwGvkjJSQVwppNj()
	{
		return cGQV9mwGbB8YvgICW5Dw == null;
	}
}
