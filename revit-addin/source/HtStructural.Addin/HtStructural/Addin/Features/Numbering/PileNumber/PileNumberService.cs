using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Numbering.PileNumber;

using Parameter = Autodesk.Revit.DB.Parameter;

public class PileNumberService
{
	private Document C40UwEpOhDg;

	private List<Element> YQfUw4kNZVy;

	private PileNumberViewModel wPsUwow34Ht;

	private static object AP0NZGwvaCEpaRM6cOVj;

	public PileNumberService(Document document_1, List<Element> list_1, PileNumberViewModel pileNumberViewModel_1)
	{
		C40UwEpOhDg = document_1;
		YQfUw4kNZVy = list_1;
		wPsUwow34Ht = pileNumberViewModel_1;
	}

	public static List<PileTypeItem> mdDUw5F6vab(Document document_1, List<Element> list_1)
	{
		List<PileTypeItem> list = new List<PileTypeItem>();
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		foreach (Element item in list_1)
		{
			ElementId typeId = item.GetTypeId();
			if (typeId != ElementId.InvalidElementId && hashSet.Add(typeId) && document_1.GetElement(typeId) is ElementType object_)
			{
				list.Add(zdiUwuge5wy(typeId, object_));
			}
			if (!(item is FamilyInstance familyInstance))
			{
				continue;
			}
			foreach (ElementId subComponentId in familyInstance.GetSubComponentIds())
			{
				Element element = document_1.GetElement(subComponentId);
				if (element != null)
				{
					ElementId typeId2 = element.GetTypeId();
					if (typeId2 != ElementId.InvalidElementId && hashSet.Add(typeId2) && document_1.GetElement(typeId2) is ElementType object_2)
					{
						list.Add(zdiUwuge5wy(typeId2, object_2));
					}
				}
			}
		}
		return list;
	}

	private static PileTypeItem zdiUwuge5wy(ElementId elementId_0, object object_1)
	{
		string name = ((Element)object_1).Name;
		string familyName = ((ElementType)object_1).FamilyName;
		string text = (familyName + " " + name).ToLower();
		bool flag = text.Contains("coc") || text.Contains("cọc") || text.Contains("pile") || text.Contains("pc") || text.Contains("phc");
		return new PileTypeItem
		{
			Id = elementId_0,
			TypeName = name,
			FamilyName = familyName,
			IsPile = flag,
			IsCap = !flag,
			IsIgnored = false
		};
	}

	public List<PileNumberPreviewItem> xVgUw1yArAN()
	{
		List<PileNumberPreviewItem> list = new List<PileNumberPreviewItem>();
		if (wPsUwow34Ht.TypeItems == null || wPsUwow34Ht.TypeItems.Count == 0)
		{
			return list;
		}
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		HashSet<ElementId> hashSet2 = new HashSet<ElementId>();
		foreach (PileTypeItem typeItem in wPsUwow34Ht.TypeItems)
		{
			if (!typeItem.IsPile)
			{
				if (typeItem.IsCap)
				{
					hashSet2.Add(typeItem.Id);
				}
			}
			else
			{
				hashSet.Add(typeItem.Id);
			}
		}
		List<Element> list2 = new List<Element>();
		List<Element> list3 = new List<Element>();
		HashSet<ElementId> hashSet3 = new HashSet<ElementId>();
		foreach (Element item in YQfUw4kNZVy)
		{
			ElementId typeId = item.GetTypeId();
			if (!hashSet2.Contains(typeId))
			{
				if (hashSet.Contains(typeId) && hashSet3.Add(item.Id))
				{
					list3.Add(item);
				}
			}
			else
			{
				list2.Add(item);
			}
		}
		Dictionary<ElementId, Element> dictionary = new Dictionary<ElementId, Element>();
		foreach (Element item2 in list2)
		{
			if (!(item2 is FamilyInstance familyInstance))
			{
				continue;
			}
			foreach (ElementId subComponentId in familyInstance.GetSubComponentIds())
			{
				Element element = C40UwEpOhDg.GetElement(subComponentId);
				if (element == null)
				{
					continue;
				}
				ElementId typeId2 = element.GetTypeId();
				if (hashSet.Contains(typeId2))
				{
					dictionary[subComponentId] = item2;
					if (hashSet3.Add(subComponentId))
					{
						list3.Add(element);
					}
				}
			}
		}
		if (list3.Count != 0)
		{
			Dictionary<ElementId, List<Element>> dictionary2 = new Dictionary<ElementId, List<Element>>();
			List<Element> list4 = new List<Element>();
			foreach (Element item3 in list3)
			{
				if (!dictionary.TryGetValue(item3.Id, out var value))
				{
					if (!(item3 is FamilyInstance { SuperComponent: not null, SuperComponent: var superComponent }) || !hashSet2.Contains(superComponent.GetTypeId()))
					{
						Element element2 = KYdUw76gFI0(item3, list2);
						if (element2 == null)
						{
							list4.Add(item3);
							continue;
						}
						if (!dictionary2.ContainsKey(element2.Id))
						{
							dictionary2[element2.Id] = new List<Element>();
						}
						dictionary2[element2.Id].Add(item3);
					}
					else
					{
						if (!dictionary2.ContainsKey(superComponent.Id))
						{
							dictionary2[superComponent.Id] = new List<Element>();
						}
						dictionary2[superComponent.Id].Add(item3);
					}
				}
				else
				{
					if (!dictionary2.ContainsKey(value.Id))
					{
						dictionary2[value.Id] = new List<Element>();
					}
					dictionary2[value.Id].Add(item3);
				}
			}
			List<Element> list5 = new List<Element>();
			foreach (ElementId key in dictionary2.Keys)
			{
				Element element3 = C40UwEpOhDg.GetElement(key);
				if (element3 != null)
				{
					list5.Add(element3);
				}
			}
			list5 = fncUwKjKEkP(list5);
			double double_ = wPsUwow34Ht.RowTolerance / 304.8;
			int i = wPsUwow34Ht.StartNumber;
			foreach (Element item4 in list5)
			{
				List<Element> list_ = dictionary2[item4.Id];
				List<Element> list6 = NPmUwOmh4VL(item4, list_, double_);
				Parameter parameter = item4.get_Parameter(BuiltInParameter.DOOR_NUMBER);
				object obj;
				if (parameter != null)
				{
					obj = parameter.AsString();
					if (obj != null)
					{
						goto IL_041d;
					}
				}
				else
				{
					obj = null;
				}
				obj = "";
				goto IL_041d;
				IL_041d:
				string text = (string)obj;
				if (string.IsNullOrEmpty(text))
				{
					text = item4.Name;
				}
				if (!wPsUwow34Ht.IsContinuousNumbering)
				{
					i = wPsUwow34Ht.StartNumber;
				}
				using List<Element>.Enumerator enumerator5 = list6.GetEnumerator();
				string oldMark;
				object obj2;
				string newMark;
				Element current8;
				XYZ xYZ;
				for (; enumerator5.MoveNext(); oldMark = (string)obj2, newMark = wPsUwow34Ht.NameFormat.Replace("{CAP_MARK}", text).Replace("{N}", i.ToString()), list.Add(new PileNumberPreviewItem
				{
					PileId = current8.Id,
					PileName = current8.Name,
					CapId = item4.Id,
					CapName = item4.Name,
					CapMark = text,
					OldMark = oldMark,
					NewMark = newMark,
					GlobalX = Math.Round(xYZ.X * 304.8, 1),
					GlobalY = Math.Round(xYZ.Y * 304.8, 1)
				}), i++)
				{
					current8 = enumerator5.Current;
					xYZ = ((!(current8.Location is LocationPoint locationPoint)) ? XYZ.Zero : locationPoint.Point);
					Parameter parameter2 = JhQUwg9bGJL(current8, wPsUwow34Ht.SelectedParameter);
					if (parameter2 != null)
					{
						obj2 = parameter2.AsString();
						if (obj2 != null)
						{
							continue;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = "";
				}
			}
			if (list4.Count > 0)
			{
				List<Element> list7 = (from p in list4
					orderby (!(p.Location is LocationPoint locationPoint3)) ? 0.0 : locationPoint3.Point.Y descending, (!(p.Location is LocationPoint locationPoint3)) ? 0.0 : locationPoint3.Point.X
					select p).ToList();
				if (!wPsUwow34Ht.IsContinuousNumbering)
				{
					i = wPsUwow34Ht.StartNumber;
				}
				using List<Element>.Enumerator enumerator2 = list7.GetEnumerator();
				string oldMark2;
				object obj3;
				string newMark2;
				Element current9;
				XYZ xYZ2;
				for (; enumerator2.MoveNext(); oldMark2 = (string)obj3, newMark2 = wPsUwow34Ht.NameFormat.Replace("{CAP_MARK}", "ChuaGanDai").Replace("{N}", i.ToString()), list.Add(new PileNumberPreviewItem
				{
					PileId = current9.Id,
					PileName = current9.Name,
					CapId = ElementId.InvalidElementId,
					CapName = "Khong xac dinh",
					CapMark = "-",
					OldMark = oldMark2,
					NewMark = newMark2,
					GlobalX = Math.Round(xYZ2.X * 304.8, 1),
					GlobalY = Math.Round(xYZ2.Y * 304.8, 1)
				}), i++)
				{
					current9 = enumerator2.Current;
					xYZ2 = ((!(current9.Location is LocationPoint locationPoint2)) ? XYZ.Zero : locationPoint2.Point);
					Parameter parameter3 = JhQUwg9bGJL(current9, wPsUwow34Ht.SelectedParameter);
					if (parameter3 != null)
					{
						obj3 = parameter3.AsString();
						if (obj3 != null)
						{
							continue;
						}
					}
					else
					{
						obj3 = null;
					}
					obj3 = "";
				}
			}
			return list;
		}
		return list;
	}

	private Element KYdUw76gFI0(Element element_0, List<Element> list_1)
	{
		if (element_0.Location is LocationPoint { Point: var point })
		{
			foreach (Element item in list_1)
			{
				BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox((View)null);
				if (boundingBoxXYZ == null)
				{
					continue;
				}
				double num = 0.5;
				if (!(point.X >= boundingBoxXYZ.Min.X - num) || !(point.X <= boundingBoxXYZ.Max.X + num) || !(point.Y >= boundingBoxXYZ.Min.Y - num) || point.Y > boundingBoxXYZ.Max.Y + num)
				{
					continue;
				}
				Solid solid = msvUwqHCs24(item);
				if (!(solid != null))
				{
					return item;
				}
				XYZ endpoint = new XYZ(point.X, point.Y, boundingBoxXYZ.Min.Z - 1.0);
				XYZ endpoint2 = new XYZ(point.X, point.Y, boundingBoxXYZ.Max.Z + 1.0);
				try
				{
					using Line curve = Line.CreateBound(endpoint, endpoint2);
					SolidCurveIntersectionOptions options = new SolidCurveIntersectionOptions();
					SolidCurveIntersection solidCurveIntersection = solid.IntersectWithCurve(curve, options);
					if (solidCurveIntersection == null || solidCurveIntersection.SegmentCount <= 0)
					{
						continue;
					}
					return item;
				}
				catch
				{
					return item;
				}
			}
			return null;
		}
		return null;
	}

	private List<Element> NPmUwOmh4VL(Element element_0, List<Element> list_1, double double_0)
	{
		Transform transform = Transform.Identity;
		if (element_0 is FamilyInstance familyInstance)
		{
			transform = familyInstance.GetTransform();
		}
		Transform inverse = transform.Inverse;
		List<Tuple<Element, XYZ>> list = new List<Tuple<Element, XYZ>>();
		foreach (Element item2 in list_1)
		{
			XYZ point = ((!(item2.Location is LocationPoint locationPoint)) ? XYZ.Zero : locationPoint.Point);
			XYZ item = inverse.OfPoint(point);
			list.Add(new Tuple<Element, XYZ>(item2, item));
		}
		List<Tuple<Element, XYZ>> list2 = list.OrderByDescending((Tuple<Element, XYZ> p) => p.Item2.Y).ToList();
		List<Element> list3 = new List<Element>();
		while (list2.Count > 0)
		{
			Tuple<Element, XYZ> tuple = list2[0];
			double LvxPnTfojEc = tuple.Item2.Y;
			foreach (Tuple<Element, XYZ> item3 in (from p in list2.Where((Tuple<Element, XYZ> p) => Math.Abs(p.Item2.Y - LvxPnTfojEc) <= double_0).ToList()
				orderby p.Item2.X
				select p).ToList())
			{
				list3.Add(item3.Item1);
				list2.Remove(item3);
			}
		}
		return list3;
	}

	private Solid msvUwqHCs24(Element element_0)
	{
		using Options options = new Options
		{
			DetailLevel = ViewDetailLevel.Fine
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
			if (!(item is Solid solid) || solid.Faces.Size <= 0 || !(solid.Volume > 0.0))
			{
				if (!(item is GeometryInstance geometryInstance))
				{
					continue;
				}
				foreach (GeometryObject item2 in geometryInstance.GetInstanceGeometry())
				{
					if (item2 is Solid solid2 && solid2.Faces.Size > 0 && solid2.Volume > 0.0 && solid2.Volume > num)
					{
						num = solid2.Volume;
						result = solid2;
					}
				}
			}
			else if (solid.Volume > num)
			{
				num = solid.Volume;
				result = solid;
			}
		}
		return result;
	}

	private Parameter JhQUwg9bGJL(Element element_0, string string_0)
	{
		if (element_0 == null)
		{
			return null;
		}
		if (!(string_0 == "Mark"))
		{
			if (string_0 == "Comments")
			{
				return element_0.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
			}
			return element_0.LookupParameter(string_0);
		}
		return element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
	}

	public void AY2Uwaq6ZIv(IEnumerable<PileNumberPreviewItem> ienumerable_0)
	{
		using TransactionGroup transactionGroup = new TransactionGroup(C40UwEpOhDg, "Danh So Ten Coc");
		transactionGroup.Start();
		using (Transaction transaction = new Transaction(C40UwEpOhDg, "Gan Mark cho Coc"))
		{
			transaction.Start();
			foreach (PileNumberPreviewItem item in ienumerable_0)
			{
				Element element = C40UwEpOhDg.GetElement(item.PileId);
				if (element != null)
				{
					Parameter parameter = JhQUwg9bGJL(element, wPsUwow34Ht.SelectedParameter);
					if (parameter != null && !parameter.IsReadOnly)
					{
						parameter.Set(item.NewMark);
					}
				}
			}
			transaction.Commit();
		}
		transactionGroup.Assimilate();
	}

	private List<Element> fncUwKjKEkP(List<Element> list_1)
	{
		if (list_1.Count > 1)
		{
			List<Tuple<Element, XYZ>> list = new List<Tuple<Element, XYZ>>();
			foreach (Element item2 in list_1)
			{
				BoundingBoxXYZ boundingBoxXYZ = item2.get_BoundingBox((View)null);
				XYZ item = ((boundingBoxXYZ == null) ? XYZ.Zero : ((boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5));
				list.Add(new Tuple<Element, XYZ>(item2, item));
			}
			List<Tuple<Element, XYZ>> list2 = list.OrderByDescending((Tuple<Element, XYZ> c) => c.Item2.Y).ToList();
			List<Element> list3 = new List<Element>();
			double BQFPn9gRhMy = 3.2808398950131235;
			while (list2.Count > 0)
			{
				Tuple<Element, XYZ> tuple = list2[0];
				double dOIPnmRHMxT = tuple.Item2.Y;
				foreach (Tuple<Element, XYZ> item3 in (from c in list2.Where((Tuple<Element, XYZ> c) => Math.Abs(c.Item2.Y - dOIPnmRHMxT) <= BQFPn9gRhMy).ToList()
					orderby c.Item2.X
					select c).ToList())
				{
					list3.Add(item3.Item1);
					list2.Remove(item3);
				}
			}
			return list3;
		}
		return list_1;
	}

	internal static bool aLaTIQwvKPwxlPNMAb9W()
	{
		return AP0NZGwvaCEpaRM6cOVj == null;
	}
}
