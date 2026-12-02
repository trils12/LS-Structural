using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.Longitudinal;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class BeamSectionHelper
{
	private static readonly char[] aGoUSD5s3uV;

	internal static object pK5xVhwGtgukUXrbkCQL;

	public static HashSet<string> IsdUSCJnus7(Document document_0)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (document_0 != null)
		{
			try
			{
				foreach (View item in new FilteredElementCollector(document_0).OfClass(typeof(View)).WhereElementIsNotElementType())
				{
					if (item != null && !string.IsNullOrEmpty(item.Name))
					{
						hashSet.Add(item.Name);
					}
				}
			}
			catch
			{
			}
			return hashSet;
		}
		return hashSet;
	}

	public static string VBVUSi8OvQs(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			char[] array = string_0.Trim().ToCharArray();
			for (int i = 0; i < array.Length; i++)
			{
				char c = array[i];
				if (c == '\r' || c == '\n' || c == '\t' || Array.IndexOf(aGoUSD5s3uV, c) >= 0)
				{
					array[i] = '-';
				}
			}
			string text = new string(array).Trim();
			if (string.IsNullOrEmpty(text))
			{
				return "VIEW_DAM";
			}
			return text;
		}
		return "VIEW_DAM";
	}

	public static string IaKUSeWILFt(string string_0, HashSet<string> hashSet_0)
	{
		string text = VBVUSi8OvQs(string_0);
		if (hashSet_0 != null)
		{
			if (hashSet_0.Contains(text))
			{
				int num = 1;
				string text2 = $"{text} ({1})";
				while (hashSet_0.Contains(text2))
				{
					num++;
					text2 = $"{text} ({num})";
				}
				hashSet_0.Add(text2);
				return text2;
			}
			hashSet_0.Add(text);
			return text;
		}
		return text;
	}

	public static List<CachedBeamInfo> AoJUSleJPbm(Document document_0, IEnumerable<FamilyInstance> ienumerable_0)
	{
		List<CachedBeamInfo> list = new List<CachedBeamInfo>();
		if (document_0 == null || ienumerable_0 == null)
		{
			return list;
		}
		Dictionary<long, BeamSectionSize> dictionary = new Dictionary<long, BeamSectionSize>();
		Dictionary<long, string> dictionary2 = new Dictionary<long, string>();
		foreach (FamilyInstance item in ienumerable_0)
		{
			if (item == null || !item.IsValidObject)
			{
				continue;
			}
			ElementId typeId = item.GetTypeId();
			long key = ((!(typeId != null)) ? (-1) : typeId.bqynAg4Pog4());
			if (!dictionary.TryGetValue(key, out var value))
			{
				ElementType elementType = ((typeId != null && typeId != ElementId.InvalidElementId) ? (document_0.GetElement(typeId) as ElementType) : null);
				double double_ = 0.0;
				double double_2 = 0.0;
				if (elementType != null)
				{
					XMYUSMt1Ih2(elementType, out double_, "b", "Width", "Bề rộng");
					XMYUSMt1Ih2(elementType, out double_2, "h", "Height", "Chiều cao");
				}
				value = (dictionary[key] = new BeamSectionSize
				{
					Width = double_,
					Height = double_2,
					TypeName = ((elementType == null) ? (item.Name ?? string.Empty) : elementType.Name)
				});
			}
			double width = ((!XMYUSMt1Ih2(item, out var double_3, "b", "Width", "Bề rộng")) ? value.Width : double_3);
			double num = ((!XMYUSMt1Ih2(item, out var double_4, "h", "Height", "Chiều cao")) ? value.Height : double_4);
			if (!(num > 1E-06))
			{
				num = 1.0;
			}
			Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM);
			ElementId elementId = ((parameter != null && parameter.HasValue) ? parameter.AsElementId() : item.LevelId);
			long key2 = ((!(elementId != null)) ? (-1) : elementId.bqynAg4Pog4());
			if (!dictionary2.TryGetValue(key2, out var value2))
			{
				Level level = ((elementId != null && elementId != ElementId.InvalidElementId) ? (document_0.GetElement(elementId) as Level) : null);
				value2 = (dictionary2[key2] = ((level == null) ? "Không xác định" : level.Name));
			}
			string text2 = ((Element)item).get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
			string doorNumber = ((!string.IsNullOrWhiteSpace(text2)) ? text2.Trim() : string.Empty);
			CachedBeamInfo cachedBeamInfo = new CachedBeamInfo
			{
				Id = item.Id,
				Name = (item.Name ?? string.Empty),
				TypeName = (string.IsNullOrWhiteSpace(value.TypeName) ? (item.Name ?? string.Empty) : value.TypeName),
				DoorNumber = doorNumber,
				Width = width,
				Height = num,
				Length = HdhUSxK1Fqb(item),
				LevelId = (elementId ?? ElementId.InvalidElementId),
				LevelName = value2
			};
			BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				cachedBeamInfo.Center = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
				double num2 = boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X;
				double num3 = boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y;
				cachedBeamInfo.IsXDirection = num2 > num3;
			}
			cachedBeamInfo.Direction = BeamDirection.Other;
			if (!(item.Location is LocationCurve { Curve: Line curve }))
			{
				cachedBeamInfo.Direction = ((!cachedBeamInfo.IsXDirection) ? BeamDirection.Y : BeamDirection.X);
			}
			else
			{
				XYZ xYZ = curve.GetEndPoint(1) - curve.GetEndPoint(0);
				if (!xYZ.IsZeroLength())
				{
					XYZ xYZ2 = xYZ.Normalize();
					double num4 = Math.Abs(xYZ2.X);
					double num5 = Math.Abs(xYZ2.Y);
					double num6 = Math.Cos(Math.PI / 12.0);
					if (num4 < num6)
					{
						if (num5 < num6)
						{
							cachedBeamInfo.Direction = BeamDirection.Other;
						}
						else
						{
							cachedBeamInfo.Direction = BeamDirection.Y;
						}
					}
					else
					{
						cachedBeamInfo.Direction = BeamDirection.X;
					}
				}
			}
			list.Add(cachedBeamInfo);
		}
		return list;
	}

	private static bool XMYUSMt1Ih2(Element element_0, out double double_0, string string_0, string string_1, string string_2)
	{
		double_0 = 0.0;
		if (element_0 != null)
		{
			try
			{
				Parameter parameter = element_0.LookupParameter(string_0) ?? element_0.LookupParameter(string_1) ?? element_0.LookupParameter(string_2);
				if (parameter != null && parameter.StorageType == StorageType.Double)
				{
					double num = parameter.AsDouble();
					if (num > 1E-06)
					{
						double_0 = num;
						return true;
					}
				}
			}
			catch
			{
			}
			return false;
		}
		return false;
	}

	public static CachedBeamInfo QWgUS9vYtqO(Document document_0, Element element_0)
	{
		List<CachedBeamInfo> list = AoJUSleJPbm(document_0, new FamilyInstance[1] { (FamilyInstance)element_0 });
		CachedBeamInfo cachedBeamInfo;
		object obj;
		if (list.Count <= 0)
		{
			cachedBeamInfo = new CachedBeamInfo();
			if (element_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = element_0.Id;
				if (obj != null)
				{
					goto IL_002a;
				}
			}
			obj = ElementId.InvalidElementId;
			goto IL_002a;
		}
		return list[0];
		IL_002a:
		cachedBeamInfo.Id = (ElementId)obj;
		return cachedBeamInfo;
	}

	public static double HdhUSxK1Fqb(Element element_0)
	{
		if (!(element_0.Location is LocationCurve locationCurve))
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				double num = boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X;
				double num2 = boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y;
				return Math.Sqrt(num * num + num2 * num2);
			}
			return 0.0;
		}
		return locationCurve.Curve.Length;
	}

	public static double GetBeamWidth(Element e)
	{
		if (e != null)
		{
			try
			{
				Parameter parameter = e.LookupParameter("b") ?? e.LookupParameter("Width") ?? e.LookupParameter("Bề rộng");
				if (parameter != null)
				{
					return parameter.AsDouble();
				}
				if (e.Document.GetElement(e.GetTypeId()) is ElementType elementType)
				{
					parameter = elementType.LookupParameter("b") ?? elementType.LookupParameter("Width") ?? elementType.LookupParameter("Bề rộng");
					if (parameter != null)
					{
						return parameter.AsDouble();
					}
				}
			}
			catch
			{
			}
			return 0.0;
		}
		return 0.0;
	}

	public static double GetBeamHeight(Element e)
	{
		if (e != null)
		{
			try
			{
				Parameter parameter = e.LookupParameter("h") ?? e.LookupParameter("Height") ?? e.LookupParameter("Chiều cao");
				if (parameter != null)
				{
					return parameter.AsDouble();
				}
				if (e.Document.GetElement(e.GetTypeId()) is ElementType elementType)
				{
					parameter = elementType.LookupParameter("h") ?? elementType.LookupParameter("Height") ?? elementType.LookupParameter("Chiều cao");
					if (parameter != null)
					{
						return parameter.AsDouble();
					}
				}
			}
			catch
			{
			}
			return 1.0;
		}
		return 1.0;
	}

	public static List<List<CachedBeamInfo>> dWOUSmSuvPp(List<CachedBeamInfo> list_0, bool bool_0, bool bool_1 = false, int int_0 = 500)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return new List<List<CachedBeamInfo>>();
		}
		if (bool_0)
		{
			List<List<CachedBeamInfo>> list = new List<List<CachedBeamInfo>>();
			List<CachedBeamInfo> list2 = new List<CachedBeamInfo>();
			List<CachedBeamInfo> list3 = new List<CachedBeamInfo>();
			List<CachedBeamInfo> list4 = new List<CachedBeamInfo>();
			foreach (CachedBeamInfo item in list_0)
			{
				if (item == null)
				{
					continue;
				}
				if (item.Center != null)
				{
					if (!item.IsXDirection)
					{
						list3.Add(item);
					}
					else
					{
						list2.Add(item);
					}
				}
				else
				{
					list4.Add(item);
				}
			}
			double double_ = 0.3;
			double double_2 = 9.84251968503937;
			NAxUSj346tm(list2, bool_0: true, double_, double_2, bool_1, int_0, list);
			NAxUSj346tm(list3, bool_0: false, double_, double_2, bool_1, int_0, list);
			{
				foreach (CachedBeamInfo item2 in list4)
				{
					list.Add(new List<CachedBeamInfo> { item2 });
				}
				return list;
			}
		}
		return (from b in list_0
			where b != null
			select new List<CachedBeamInfo> { b }).ToList();
	}

	private static void NAxUSj346tm(List<CachedBeamInfo> list_0, bool bool_0, double double_0, double double_1, bool bool_1, int int_0, List<List<CachedBeamInfo>> list_1)
	{
		int count = list_0.Count;
		if (count == 0)
		{
			return;
		}
		list_0.Sort((CachedBeamInfo a, CachedBeamInfo b) =>
		{
			double num7 = (bool_0 ? a.Center.Y : a.Center.X);
			double value2 = (bool_0 ? b.Center.Y : b.Center.X);
			int num8 = num7.CompareTo(value2);
			if (num8 == 0)
			{
				double num9 = ((!bool_0) ? a.Center.Y : a.Center.X);
				double value3 = ((!bool_0) ? b.Center.Y : b.Center.X);
				return num9.CompareTo(value3);
			}
			return num8;
		});
		int[] array = new int[count];
		int[] object_ = new int[count];
		for (int num = 0; num < count; num++)
		{
			array[num] = num;
		}
		for (int num2 = 0; num2 < count; num2++)
		{
			CachedBeamInfo cachedBeamInfo = list_0[num2];
			double num3 = ((!bool_0) ? cachedBeamInfo.Center.X : cachedBeamInfo.Center.Y);
			for (int num4 = num2 + 1; num4 < count; num4++)
			{
				CachedBeamInfo cachedBeamInfo2 = list_0[num4];
				if (!(((!bool_0) ? cachedBeamInfo2.Center.X : cachedBeamInfo2.Center.Y) - num3 < double_0))
				{
					break;
				}
				if (kjlUSNE1Ubq(array, num2) != kjlUSNE1Ubq(array, num4) && QakUSTRbu7d(cachedBeamInfo.Width, cachedBeamInfo.Height, cachedBeamInfo.Center, cachedBeamInfo.LevelId, cachedBeamInfo.Length, cachedBeamInfo.IsXDirection, cachedBeamInfo2.Width, cachedBeamInfo2.Height, cachedBeamInfo2.Center, cachedBeamInfo2.LevelId, cachedBeamInfo2.Length, cachedBeamInfo2.IsXDirection, double_0, double_1, bool_1, int_0))
				{
					BKFUScWFBVA(array, object_, num2, num4);
				}
			}
		}
		List<int> list = new List<int>();
		Dictionary<int, List<CachedBeamInfo>> dictionary = new Dictionary<int, List<CachedBeamInfo>>();
		for (int num5 = 0; num5 < count; num5++)
		{
			int num6 = kjlUSNE1Ubq(array, num5);
			if (!dictionary.TryGetValue(num6, out var value))
			{
				value = (dictionary[num6] = new List<CachedBeamInfo>());
				list.Add(num6);
			}
			value.Add(list_0[num5]);
		}
		foreach (int item in list)
		{
			List<CachedBeamInfo> list3 = dictionary[item];
			if (list3.Count > 1)
			{
				list3.Sort((CachedBeamInfo a, CachedBeamInfo b) =>
				{
					double num7 = (bool_0 ? a.Center.X : a.Center.Y);
					double value2 = (bool_0 ? b.Center.X : b.Center.Y);
					return num7.CompareTo(value2);
				});
			}
			list_1.Add(list3);
		}
	}

	private static int kjlUSNE1Ubq(object object_1, int int_0)
	{
		while (((int[])object_1)[int_0] != int_0)
		{
			((int[])object_1)[int_0] = ((int[])object_1)[((int[])object_1)[int_0]];
			int_0 = ((int[])object_1)[int_0];
		}
		return int_0;
	}

	private static void BKFUScWFBVA(object object_1, object object_2, int int_0, int int_1)
	{
		int num = kjlUSNE1Ubq(object_1, int_0);
		int num2 = kjlUSNE1Ubq(object_1, int_1);
		if (num == num2)
		{
			return;
		}
		if (((int[])object_2)[num] >= ((int[])object_2)[num2])
		{
			if (((int[])object_2)[num] <= ((int[])object_2)[num2])
			{
				((int[])object_1)[num2] = num;
				((int[])object_2)[num]++;
			}
			else
			{
				((int[])object_1)[num2] = num;
			}
		}
		else
		{
			((int[])object_1)[num] = num2;
		}
	}

	private static bool QakUSTRbu7d(double double_0, double double_1, XYZ xyz_0, ElementId elementId_0, double double_2, bool bool_0, double double_3, double double_4, XYZ xyz_1, ElementId elementId_1, double double_5, bool bool_1, double double_6, double double_7, bool bool_2, int int_0)
	{
		if (xyz_0 == null || xyz_1 == null)
		{
			return false;
		}
		if (bool_0 == bool_1)
		{
			if (!(elementId_0 != ElementId.InvalidElementId) || !(elementId_1 != ElementId.InvalidElementId) || elementId_0.bqynAg4Pog4() == elementId_1.bqynAg4Pog4())
			{
				if (Math.Abs(double_0 - double_3) <= 0.0032808398950131233)
				{
					double num = Math.Abs(double_1 - double_4);
					if (bool_2)
					{
						if (!(num <= (double)int_0 / 304.8))
						{
							return false;
						}
					}
					else if (num > 0.0032808398950131233)
					{
						return false;
					}
					double num2 = xyz_0.Z + double_1 / 2.0;
					double num3 = xyz_1.Z + double_4 / 2.0;
					double num4 = xyz_0.Z - double_1 / 2.0;
					double num5 = xyz_1.Z - double_4 / 2.0;
					if (Math.Abs(xyz_0.Z - xyz_1.Z) <= double_6 || !(Math.Abs(num2 - num3) > double_6) || Math.Abs(num4 - num5) <= double_6)
					{
						if (!bool_0)
						{
							if (!(Math.Abs(xyz_0.X - xyz_1.X) < double_6))
							{
								return false;
							}
						}
						else if (Math.Abs(xyz_0.Y - xyz_1.Y) >= double_6)
						{
							return false;
						}
						if ((bool_0 ? Math.Abs(xyz_0.X - xyz_1.X) : Math.Abs(xyz_0.Y - xyz_1.Y)) - (double_2 + double_5) / 2.0 <= double_7)
						{
							return true;
						}
						return false;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	public static ElementId JKLUS3CRSSJ(Document document_0, List<ElementId> list_0, BeamShopViewOptions beamShopViewOptions_0)
	{
		List<FamilyInstance> list = (from id in list_0
			select document_0.GetElement(id) as FamilyInstance into b
			where b != null
			select b).ToList();
		if (list.Count != 0)
		{
			list = list.Where((FamilyInstance b) => b.Location is LocationCurve locationCurve3 && locationCurve3.Curve is Line).ToList();
			if (list.Count != 0)
			{
				FamilyInstance familyInstance = list.FirstOrDefault();
				if (familyInstance == null || !(familyInstance.Location is LocationCurve))
				{
					return ElementId.InvalidElementId;
				}
				XYZ xYZ = XYZ.BasisX;
				if (familyInstance.Location is LocationCurve { Curve: Line curve })
				{
					xYZ = (curve.GetEndPoint(1) - curve.GetEndPoint(0)).Normalize();
				}
				bool flag;
				if ((flag = Math.Abs(xYZ.X) > Math.Abs(xYZ.Y)) && xYZ.X < 0.0)
				{
					xYZ = xYZ.Negate();
				}
				if (!flag && xYZ.Y < 0.0)
				{
					xYZ = xYZ.Negate();
				}
				if ((flag && beamShopViewOptions_0.ReverseMcdX) || (!flag && beamShopViewOptions_0.ReverseMcdY))
				{
					xYZ = xYZ.Negate();
				}
				Transform identity = Transform.Identity;
				identity.BasisX = xYZ;
				identity.BasisY = XYZ.BasisZ;
				identity.BasisZ = identity.BasisX.CrossProduct(identity.BasisY);
				double num = double.MaxValue;
				double num2 = double.MinValue;
				double num3 = double.MaxValue;
				double num4 = double.MinValue;
				XYZ endPoint = ((LocationCurve)list.First().Location).Curve.GetEndPoint(0);
				foreach (FamilyInstance item in list)
				{
					if (item.Location is LocationCurve { Curve: Line curve2 })
					{
						XYZ endPoint2 = curve2.GetEndPoint(0);
						XYZ endPoint3 = curve2.GetEndPoint(1);
						double val = (endPoint2 - endPoint).DotProduct(xYZ);
						double val2 = (endPoint3 - endPoint).DotProduct(xYZ);
						num = Math.Min(num, Math.Min(val, val2));
						num2 = Math.Max(num2, Math.Max(val, val2));
					}
					BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						num3 = Math.Min(num3, boundingBoxXYZ.Min.Z);
						num4 = Math.Max(num4, boundingBoxXYZ.Max.Z);
					}
				}
				XYZ xYZ2 = endPoint + xYZ * ((num + num2) / 2.0);
				BoundingBoxXYZ boundingBoxXYZ2 = fIIUSJZGVju(list);
				if (boundingBoxXYZ2 != null)
				{
					XYZ xYZ3 = (boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) / 2.0;
					double num5 = identity.BasisZ.DotProduct(xYZ3 - xYZ2);
					xYZ2 += identity.BasisZ * num5;
				}
				xYZ2 = new XYZ(xYZ2.X, xYZ2.Y, (num3 + num4) / 2.0);
				double num6 = beamShopViewOptions_0.McdOffsetTop / 304.8;
				double num7 = beamShopViewOptions_0.McdOffsetBottom / 304.8;
				double num8 = beamShopViewOptions_0.McdOffsetSide / 304.8;
				double num9 = ((beamShopViewOptions_0.BeamWidthOverride.HasValue && !(beamShopViewOptions_0.BeamWidthOverride.Value <= 0.0)) ? beamShopViewOptions_0.BeamWidthOverride.Value : GetBeamWidth(familyInstance));
				double num10 = ((num9 <= 0.0) ? (beamShopViewOptions_0.McdFarClipOffset / 304.8) : (num9 + 0.08202099737532809));
				double num11 = num2 - num + 2.0 * num8;
				double num12 = num4 - num3 + num6 + num7;
				XYZ origin = xYZ2;
				if (!(num9 <= 0.0))
				{
					double num13 = num9 / 2.0 - 0.049212598425196846;
					origin -= identity.BasisZ * num13;
				}
				identity.Origin = origin;
				double num14 = 0.0032808398950131233;
				if (!(num11 >= num14) || num12 < num14 || !(num10 >= num14))
				{
					return ElementId.InvalidElementId;
				}
				BoundingBoxXYZ boundingBoxXYZ3 = new BoundingBoxXYZ();
				boundingBoxXYZ3.Transform = identity;
				boundingBoxXYZ3.Min = new XYZ((0.0 - num11) / 2.0, (0.0 - num12) / 2.0, 0.0);
				boundingBoxXYZ3.Max = new XYZ(num11 / 2.0, num12 / 2.0, num10);
				ViewFamilyType viewFamilyType = ((!flag) ? beamShopViewOptions_0.SelectedViewTypeY : beamShopViewOptions_0.SelectedViewTypeX);
				if (viewFamilyType == null)
				{
					viewFamilyType = new FilteredElementCollector(document_0).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.Section || x.ViewFamily == ViewFamily.Detail);
				}
				if (viewFamilyType != null)
				{
					ViewSection viewSection = ((viewFamilyType.ViewFamily != ViewFamily.Detail) ? ViewSection.CreateSection(document_0, viewFamilyType.Id, boundingBoxXYZ3) : ViewSection.CreateDetail(document_0, viewFamilyType.Id, boundingBoxXYZ3));
					if (viewSection == null)
					{
						return ElementId.InvalidElementId;
					}
					string text;
					if (string.IsNullOrWhiteSpace(beamShopViewOptions_0.GroupMarkOverride))
					{
						List<string> list2 = (from m in (from b in list
								select ((Element)b).get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString()?.Trim() into m
								where !string.IsNullOrEmpty(m)
								select m).Distinct()
							orderby m
							select m).ToList();
						text = ((list2.Count > 0) ? string.Join(", ", list2) : list.First().Name);
					}
					else
					{
						text = beamShopViewOptions_0.GroupMarkOverride.Trim();
					}
					string text2 = (string.IsNullOrWhiteSpace(beamShopViewOptions_0.NamingRule) ? "CHI TIẾT DẦM {Mark}" : beamShopViewOptions_0.NamingRule);
					string text3 = IaKUSeWILFt((!text2.Contains("{Mark}")) ? (text2.Trim() + " " + text) : text2.Replace("{Mark}", text), beamShopViewOptions_0.ExistingViewNames);
					try
					{
						viewSection.Name = text3;
					}
					catch
					{
						try
						{
							viewSection.Name = IaKUSeWILFt(text3 + "_2", beamShopViewOptions_0.ExistingViewNames);
						}
						catch
						{
						}
					}
					if (beamShopViewOptions_0.ApplyViewTemplate)
					{
						try
						{
							ElementId elementId = ((!flag) ? beamShopViewOptions_0.McdViewTemplateIdY : beamShopViewOptions_0.McdViewTemplateIdX);
							ElementId elementId2 = (viewSection.ViewTemplateId = ((elementId != null && elementId != ElementId.InvalidElementId) ? elementId : (beamShopViewOptions_0.McdViewTemplateId ?? ElementId.InvalidElementId)));
							if (elementId2 == null || elementId2 == ElementId.InvalidElementId)
							{
								try
								{
									viewSection.DetailLevel = ViewDetailLevel.Fine;
								}
								catch
								{
								}
							}
						}
						catch
						{
						}
					}
					try
					{
						viewSection.CropBoxVisible = false;
					}
					catch
					{
					}
					if (beamShopViewOptions_0.ScaleMCD > 0)
					{
						lBwUSZsvVk8(document_0, viewSection, beamShopViewOptions_0.ScaleMCD);
					}
					return viewSection.Id;
				}
				return ElementId.InvalidElementId;
			}
			return ElementId.InvalidElementId;
		}
		return ElementId.InvalidElementId;
	}

	public static void lBwUSZsvVk8(Document document_0, View view_0, int int_0)
	{
		if (view_0 == null || int_0 <= 0)
		{
			return;
		}
		try
		{
			if (document_0 != null && view_0.ViewTemplateId != null && view_0.ViewTemplateId != ElementId.InvalidElementId && document_0.GetElement(view_0.ViewTemplateId) is View view)
			{
				ICollection<ElementId> nonControlledTemplateParameterIds = view.GetNonControlledTemplateParameterIds();
				if (nonControlledTemplateParameterIds != null)
				{
					ElementId[] array = new ElementId[3]
					{
						new ElementId(BuiltInParameter.VIEW_SCALE_PULLDOWN_METRIC),
						new ElementId(BuiltInParameter.VIEW_SCALE_CUSTOMNAME),
						new ElementId(BuiltInParameter.VIEW_SCALE)
					};
					bool flag = false;
					ElementId[] array2 = array;
					foreach (ElementId item in array2)
					{
						if (!nonControlledTemplateParameterIds.Contains(item))
						{
							nonControlledTemplateParameterIds.Add(item);
							flag = true;
						}
					}
					if (flag)
					{
						view.SetNonControlledTemplateParameterIds(nonControlledTemplateParameterIds);
					}
				}
			}
		}
		catch
		{
		}
		try
		{
			view_0.Scale = int_0;
		}
		catch
		{
		}
	}

	public static BoundingBoxXYZ o6ZUSP3xvYm(Element element_0, Transform transform_0)
	{
		if (element_0 == null || transform_0 == null)
		{
			return null;
		}
		double num = double.MaxValue;
		double num2 = double.MaxValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		double num5 = double.MinValue;
		double num6 = double.MinValue;
		bool flag = false;
		try
		{
			using Options options = new Options
			{
				DetailLevel = ViewDetailLevel.Medium
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement != null)
			{
				foreach (GeometryObject item in geometryElement)
				{
					if (!(item is Solid { Volume: >1E-06 } solid))
					{
						continue;
					}
					foreach (Edge edge in solid.Edges)
					{
						foreach (XYZ item2 in edge.Tessellate())
						{
							XYZ xYZ = transform_0.OfPoint(item2);
							if (!(xYZ.X >= num))
							{
								num = xYZ.X;
							}
							if (!(xYZ.Y >= num2))
							{
								num2 = xYZ.Y;
							}
							if (!(xYZ.Z >= num3))
							{
								num3 = xYZ.Z;
							}
							if (!(xYZ.X <= num4))
							{
								num4 = xYZ.X;
							}
							if (!(xYZ.Y <= num5))
							{
								num5 = xYZ.Y;
							}
							if (!(xYZ.Z <= num6))
							{
								num6 = xYZ.Z;
							}
							flag = true;
						}
					}
				}
			}
		}
		catch
		{
		}
		if (!flag)
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				return null;
			}
			XYZ[] array = new XYZ[8]
			{
				new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z),
				new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z),
				new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
				new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
				new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
				new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
				new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z),
				new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z)
			};
			foreach (XYZ point in array)
			{
				XYZ xYZ2 = transform_0.OfPoint(point);
				if (!(xYZ2.X >= num))
				{
					num = xYZ2.X;
				}
				if (!(xYZ2.Y >= num2))
				{
					num2 = xYZ2.Y;
				}
				if (xYZ2.Z < num3)
				{
					num3 = xYZ2.Z;
				}
				if (!(xYZ2.X <= num4))
				{
					num4 = xYZ2.X;
				}
				if (!(xYZ2.Y <= num5))
				{
					num5 = xYZ2.Y;
				}
				if (!(xYZ2.Z <= num6))
				{
					num6 = xYZ2.Z;
				}
			}
		}
		return new BoundingBoxXYZ
		{
			Min = new XYZ(num, num2, num3),
			Max = new XYZ(num4, num5, num6)
		};
	}

	private static BoundingBoxXYZ fIIUSJZGVju(List<FamilyInstance> list_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = null;
		foreach (FamilyInstance item in list_0)
		{
			BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item).get_BoundingBox((View)null);
			if (boundingBoxXYZ2 != null)
			{
				if (boundingBoxXYZ != null)
				{
					boundingBoxXYZ.Min = new XYZ(Math.Min(boundingBoxXYZ.Min.X, boundingBoxXYZ2.Min.X), Math.Min(boundingBoxXYZ.Min.Y, boundingBoxXYZ2.Min.Y), Math.Min(boundingBoxXYZ.Min.Z, boundingBoxXYZ2.Min.Z));
					boundingBoxXYZ.Max = new XYZ(Math.Max(boundingBoxXYZ.Max.X, boundingBoxXYZ2.Max.X), Math.Max(boundingBoxXYZ.Max.Y, boundingBoxXYZ2.Max.Y), Math.Max(boundingBoxXYZ.Max.Z, boundingBoxXYZ2.Max.Z));
				}
				else
				{
					boundingBoxXYZ = new BoundingBoxXYZ
					{
						Min = boundingBoxXYZ2.Min,
						Max = boundingBoxXYZ2.Max
					};
				}
			}
		}
		return boundingBoxXYZ;
	}

	static BeamSectionHelper()
	{
		aGoUSD5s3uV = new char[13]
		{
			'\\', ':', '{', '}', '[', ']', '|', ';', '<', '>',
			'?', '`', '~'
		};
	}

	internal static bool RqHcTwwGzLSogOuyQg19()
	{
		return pK5xVhwGtgukUXrbkCQL == null;
	}
}
