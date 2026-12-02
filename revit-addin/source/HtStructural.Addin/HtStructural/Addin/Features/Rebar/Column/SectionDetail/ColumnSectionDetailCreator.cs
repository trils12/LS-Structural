using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Column.SectionDetail;

using Parameter = Autodesk.Revit.DB.Parameter;

public class ColumnSectionDetailCreator
{
	private readonly UIDocument kulCGhbKwTe;

	private readonly Document kt2CGwBMxm7;

	private readonly ColumnSectionDetailSettings BFjCGQFX20g;

	internal static object GyaclPwooxRuJkgqyhZU;

	public ColumnSectionDetailCreator(UIDocument uidocument_1, ColumnSectionDetailSettings columnSectionDetailSettings_1)
	{
		kulCGhbKwTe = uidocument_1;
		kt2CGwBMxm7 = uidocument_1.Document;
		BFjCGQFX20g = columnSectionDetailSettings_1;
	}

	public List<FamilyInstance> xm8CGMACMEb()
	{
		ICollection<ElementId> elementIds = kulCGhbKwTe.Selection.GetElementIds();
		List<FamilyInstance> list = new List<FamilyInstance>();
		foreach (ElementId item in elementIds)
		{
			if (kt2CGwBMxm7.GetElement(item) is FamilyInstance { Category: not null } familyInstance && familyInstance.Category.Id.bqynAg4Pog4() == -2001330)
			{
				list.Add(familyInstance);
			}
		}
		return list;
	}

	public Dictionary<int, (ElementId, List<ElementId>)> grtCG9med6D(List<ColumnChainItem> list_0)
	{
		Dictionary<int, (ElementId, List<ElementId>)> dictionary = new Dictionary<int, (ElementId, List<ElementId>)>();
		try
		{
			if (list_0 == null || !list_0.Any())
			{
				TaskDialog.Show(Strings.Common_Dialog_Notice, "Không có nhóm cột nào để xử lý.");
				return dictionary;
			}
			using Transaction transaction = new Transaction(kt2CGwBMxm7, "Tạo Chi Tiết Cột");
			transaction.Start();
			FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
			failureHandlingOptions.SetClearAfterRollback(bFlag: true);
			transaction.SetFailureHandlingOptions(failureHandlingOptions);
			int num = 0;
			foreach (ColumnChainItem item3 in list_0)
			{
				List<FamilyInstance> list_1 = item3.Chain.OrderBy((FamilyInstance familyInstance_0) => P5bCGPtdVL2(familyInstance_0)).ToList();
				ElementId item = ElementId.InvalidElementId;
				List<ElementId> item2 = new List<ElementId>();
				if (BFjCGQFX20g.IsCreateLongitudinal)
				{
					item = slNCGc2jTIa(list_1, item3.Direction);
				}
				if (BFjCGQFX20g.IsCreateCrossSection)
				{
					item2 = HiHCGT5vsF9(list_1, item3.Direction);
				}
				dictionary[num] = (item, item2);
				num++;
			}
			transaction.Commit();
		}
		catch (Exception ex)
		{
			string text = Path.Combine(Path.GetTempPath(), "HtStructural_ColumnSectionDetail_Error.log");
			File.AppendAllText(text, $"{DateTime.Now}: {ex.ToString()}{Environment.NewLine}");
			TaskDialog.Show(Strings.Common_Dialog_Error, "Có lỗi xảy ra: " + ex.Message + "\nLog: " + text);
		}
		return dictionary;
	}

	public void W3uCGxKV2rA()
	{
		List<FamilyInstance> list = xm8CGMACMEb();
		if (list.Any())
		{
			List<List<FamilyInstance>> list2 = VSVCGmQ9iq1(list);
			if (BFjCGQFX20g.GroupIdenticalColumns)
			{
				list2 = RBrCGjJvSk9(list2);
			}
			List<ColumnChainItem> list_ = list2.Select((List<FamilyInstance> list_2) => new ColumnChainItem(list_2, kt2CGwBMxm7)).ToList();
			Dictionary<int, (ElementId, List<ElementId>)> dictionary = grtCG9med6D(list_);
			if (dictionary.Any())
			{
				TaskDialog.Show(Strings.Common_Dialog_Completed, $"Đã tạo chi tiết cho {dictionary.Count} nhóm cột.");
			}
		}
		else
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, "Select columns first.");
		}
	}

	public List<List<FamilyInstance>> VSVCGmQ9iq1(List<FamilyInstance> list_0)
	{
		List<List<FamilyInstance>> list = new List<List<FamilyInstance>>();
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		foreach (FamilyInstance item in list_0)
		{
			if (hashSet.Contains(item.Id))
			{
				continue;
			}
			List<FamilyInstance> list2 = new List<FamilyInstance> { item };
			hashSet.Add(item.Id);
			foreach (FamilyInstance item2 in list_0)
			{
				if (!hashSet.Contains(item2.Id) && OkfCGZSV25h(item, item2))
				{
					list2.Add(item2);
					hashSet.Add(item2.Id);
				}
			}
			list.Add(list2);
		}
		return list;
	}

	public List<List<FamilyInstance>> RBrCGjJvSk9(List<List<FamilyInstance>> list_0)
	{
		List<List<FamilyInstance>> list = new List<List<FamilyInstance>>();
		HashSet<string> hashSet = new HashSet<string>();
		foreach (List<FamilyInstance> item in list_0)
		{
			if (item.Any())
			{
				FamilyInstance familyInstance = item.OrderBy((FamilyInstance familyInstance_0) => P5bCGPtdVL2(familyInstance_0)).First();
				string text = ((Element)familyInstance).get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
				if (string.IsNullOrEmpty(text))
				{
					text = ((Element)familyInstance).get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
				}
				if (string.IsNullOrEmpty(text))
				{
					text = "Unmarked";
				}
				if (!hashSet.Contains(text))
				{
					hashSet.Add(text);
					list.Add(item);
				}
			}
		}
		return list;
	}

	private (XYZ, double, double, XYZ) pirCGNFsdAL(FamilyInstance familyInstance_0, ColumnLongitudinalDirection columnLongitudinalDirection_0)
	{
		Transform totalTransform = familyInstance_0.GetTotalTransform();
		double num = 1.6404199475065617;
		double num2 = 1.6404199475065617;
		FamilySymbol symbol = familyInstance_0.Symbol;
		if (symbol != null)
		{
			Parameter parameter = symbol.LookupParameter("b") ?? ((Element)symbol).get_Parameter(BuiltInParameter.FAMILY_WIDTH_PARAM);
			Parameter parameter2 = symbol.LookupParameter("h") ?? ((Element)symbol).get_Parameter(BuiltInParameter.FAMILY_HEIGHT_PARAM);
			if (parameter != null && parameter.HasValue)
			{
				num = parameter.AsDouble();
			}
			if (parameter2 != null && parameter2.HasValue)
			{
				num2 = parameter2.AsDouble();
			}
		}
		if (!(num >= 1E-06) || num2 < 1E-06)
		{
			XYZ xYZ = DdlCG3PbSTO(familyInstance_0);
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				XYZ basisX = totalTransform.BasisX;
				XYZ basisY = totalTransform.BasisY;
				XYZ[] array = new XYZ[4]
				{
					new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, 0.0),
					new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, 0.0),
					new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, 0.0),
					new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, 0.0)
				};
				double num3 = double.MaxValue;
				double num4 = double.MinValue;
				double num5 = double.MaxValue;
				double num6 = double.MinValue;
				XYZ[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					XYZ xYZ2 = array2[i] - xYZ;
					double val = xYZ2.DotProduct(basisX);
					double val2 = xYZ2.DotProduct(basisY);
					num3 = Math.Min(num3, val);
					num4 = Math.Max(num4, val);
					num5 = Math.Min(num5, val2);
					num6 = Math.Max(num6, val2);
				}
				num = num4 - num3;
				num2 = num6 - num5;
			}
		}
		bool flag = num >= num2;
		bool flag2 = true;
		XYZ xYZ3;
		double item;
		double item2;
		if (!((columnLongitudinalDirection_0 == ColumnLongitudinalDirection.MainSide) ? flag : (!flag)))
		{
			xYZ3 = totalTransform.BasisX;
			item = num2;
			item2 = num;
		}
		else
		{
			xYZ3 = totalTransform.BasisY;
			item = num;
			item2 = num2;
		}
		XYZ item3 = XYZ.BasisZ.CrossProduct(xYZ3);
		return (xYZ3, item, item2, item3);
	}

	private ElementId slNCGc2jTIa(List<FamilyInstance> list_0, ColumnLongitudinalDirection columnLongitudinalDirection_0)
	{
		if (list_0.Any())
		{
			ElementId elementId = MUeCGR38rdC(BFjCGQFX20g.SelectedLongitudinalViewTypeName, ViewFamily.Section);
			if (!(elementId == ElementId.InvalidElementId))
			{
				FamilyInstance familyInstance_ = list_0.First();
				list_0.Last();
				double num = double.MaxValue;
				double num2 = double.MinValue;
				foreach (FamilyInstance item5 in list_0)
				{
					BoundingBoxXYZ boundingBoxXYZ = ((Element)item5).get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						num = Math.Min(num, boundingBoxXYZ.Min.Z);
						num2 = Math.Max(num2, boundingBoxXYZ.Max.Z);
					}
					Parameter parameter = ((Element)item5).get_Parameter(BuiltInParameter.SCHEDULE_TOP_LEVEL_PARAM);
					if (parameter != null)
					{
						ElementId elementId2 = parameter.AsElementId();
						if (elementId2 != ElementId.InvalidElementId && kt2CGwBMxm7.GetElement(elementId2) is Level level)
						{
							double num3 = ((Element)item5).get_Parameter(BuiltInParameter.SCHEDULE_TOP_LEVEL_OFFSET_PARAM)?.AsDouble() ?? 0.0;
							double val = level.Elevation + num3;
							num2 = Math.Max(num2, val);
						}
					}
				}
				if (num <= num2)
				{
					(XYZ, double, double, XYZ) tuple = pirCGNFsdAL(familyInstance_, columnLongitudinalDirection_0);
					XYZ item = tuple.Item1;
					double item2 = tuple.Item2;
					double item3 = tuple.Item3;
					XYZ item4 = tuple.Item4;
					XYZ basisZ = XYZ.BasisZ;
					XYZ xYZ = DdlCG3PbSTO(familyInstance_);
					double num4 = BFjCGQFX20g.CoverDepth / 304.8;
					double num5 = item3 / 2.0 - num4 / 2.0;
					double x = xYZ.X - item.X * num5;
					double y = xYZ.Y - item.Y * num5;
					double z = item3;
					double num6 = BFjCGQFX20g.LongitudinalLeftOffset / 304.8;
					double num7 = BFjCGQFX20g.LongitudinalRightOffset / 304.8;
					double num8 = BFjCGQFX20g.LongitudinalTopOffset / 304.8;
					double num9 = BFjCGQFX20g.LongitudinalBottomOffset / 304.8;
					double num10 = num2 - num;
					BoundingBoxXYZ boundingBoxXYZ2 = new BoundingBoxXYZ();
					Transform identity = Transform.Identity;
					identity.Origin = new XYZ(x, y, num);
					identity.BasisY = basisZ;
					identity.BasisZ = item;
					identity.BasisX = item4;
					boundingBoxXYZ2.Transform = identity;
					boundingBoxXYZ2.Min = new XYZ(0.0 - (item2 / 2.0 + num6), 0.0 - num9, 0.0);
					boundingBoxXYZ2.Max = new XYZ(item2 / 2.0 + num7, num10 + num8, z);
					try
					{
						ViewSection viewSection = ViewSection.CreateSection(kt2CGwBMxm7, elementId, boundingBoxXYZ2);
						if (viewSection != null)
						{
							viewSection.Scale = BFjCGQFX20g.LongitudinalViewScale;
							wmVCGJHlI5N(viewSection, BFjCGQFX20g.SelectedLongitudinalTemplateName);
							string string_ = uynCGDFXlPp(BFjCGQFX20g.LongitudinalViewNameRule, familyInstance_, null, 0);
							b81CGbwp9uw(viewSection, string_);
							return viewSection.Id;
						}
					}
					catch (Exception ex)
					{
						TaskDialog.Show("Lỗi MCD", string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
					}
					return ElementId.InvalidElementId;
				}
				return ElementId.InvalidElementId;
			}
			return ElementId.InvalidElementId;
		}
		return ElementId.InvalidElementId;
	}

	private List<ElementId> HiHCGT5vsF9(List<FamilyInstance> list_0, ColumnLongitudinalDirection columnLongitudinalDirection_0)
	{
		List<ElementId> list = new List<ElementId>();
		ElementId elementId = MUeCGR38rdC(BFjCGQFX20g.SelectedCrossSectionViewTypeName, ViewFamily.Detail);
		if (!(elementId == ElementId.InvalidElementId))
		{
			(XYZ, double, double, XYZ) tuple = pirCGNFsdAL(list_0.First(), columnLongitudinalDirection_0);
			XYZ item = tuple.Item4;
			XYZ item2 = tuple.Item1;
			double item3 = tuple.Item2;
			double item4 = tuple.Item3;
			int num = 1;
			{
				foreach (FamilyInstance item5 in list_0)
				{
					ElementId levelId = item5.LevelId;
					if (levelId == ElementId.InvalidElementId)
					{
						continue;
					}
					Level level_ = kt2CGwBMxm7.GetElement(levelId) as Level;
					XYZ xYZ = DdlCG3PbSTO(item5);
					BoundingBoxXYZ boundingBoxXYZ = ((Element)item5).get_BoundingBox((View)null);
					if (boundingBoxXYZ == null)
					{
						continue;
					}
					double z = boundingBoxXYZ.Max.Z;
					double num2 = BFjCGQFX20g.CrossSectionCutOffset / 304.8;
					double z2 = z - num2;
					double num3 = item3;
					double num4 = item4;
					double num5 = BFjCGQFX20g.CrossSectionLeftOffset / 304.8;
					double num6 = BFjCGQFX20g.CrossSectionRightOffset / 304.8;
					double num7 = BFjCGQFX20g.CrossSectionTopOffset / 304.8;
					double num8 = BFjCGQFX20g.CrossSectionBottomOffset / 304.8;
					double z3 = BFjCGQFX20g.CrossSectionViewDepth / 304.8;
					BoundingBoxXYZ boundingBoxXYZ2 = new BoundingBoxXYZ();
					Transform identity = Transform.Identity;
					identity.Origin = new XYZ(xYZ.X, xYZ.Y, z2);
					identity.BasisZ = XYZ.BasisZ.Negate();
					identity.BasisX = item;
					identity.BasisY = item2;
					boundingBoxXYZ2.Transform = identity;
					boundingBoxXYZ2.Min = new XYZ(0.0 - (num3 / 2.0 + num5), 0.0 - (num4 / 2.0 + num8), 0.0);
					boundingBoxXYZ2.Max = new XYZ(num3 / 2.0 + num6, num4 / 2.0 + num7, z3);
					try
					{
						ViewSection viewSection = ViewSection.CreateDetail(kt2CGwBMxm7, elementId, boundingBoxXYZ2);
						if (viewSection != null)
						{
							viewSection.Scale = BFjCGQFX20g.CrossSectionViewScale;
							wmVCGJHlI5N(viewSection, BFjCGQFX20g.SelectedCrossSectionTemplateName);
							string string_ = uynCGDFXlPp(BFjCGQFX20g.CrossSectionViewNameRule, item5, level_, num++);
							b81CGbwp9uw(viewSection, string_);
							list.Add(viewSection.Id);
						}
					}
					catch (Exception ex)
					{
						TaskDialog.Show("Lỗi MCN", string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
					}
				}
				return list;
			}
		}
		TaskDialog.Show("MCN", "Không tìm thấy ViewType cho mặt cắt ngang. Kiểm tra lại settings.");
		return list;
	}

	private XYZ DdlCG3PbSTO(FamilyInstance familyInstance_0)
	{
		if (familyInstance_0.Location is LocationPoint locationPoint)
		{
			return locationPoint.Point;
		}
		BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox((View)null);
		if (boundingBoxXYZ == null)
		{
			return XYZ.Zero;
		}
		return (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
	}

	private bool OkfCGZSV25h(FamilyInstance familyInstance_0, FamilyInstance familyInstance_1)
	{
		BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox((View)null);
		BoundingBoxXYZ boundingBoxXYZ2 = ((Element)familyInstance_1).get_BoundingBox((View)null);
		if (boundingBoxXYZ == null || boundingBoxXYZ2 == null)
		{
			return false;
		}
		double num = 0.0032808398950131233;
		return (!(boundingBoxXYZ.Min.X >= boundingBoxXYZ2.Max.X - num) && boundingBoxXYZ.Max.X > boundingBoxXYZ2.Min.X + num) & (!(boundingBoxXYZ.Min.Y >= boundingBoxXYZ2.Max.Y - num) && boundingBoxXYZ.Max.Y > boundingBoxXYZ2.Min.Y + num);
	}

	private double P5bCGPtdVL2(FamilyInstance familyInstance_0)
	{
		if (!(familyInstance_0.LevelId != ElementId.InvalidElementId) || !(kt2CGwBMxm7.GetElement(familyInstance_0.LevelId) is Level level))
		{
			return 0.0;
		}
		double num = ((Element)familyInstance_0).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM)?.AsDouble() ?? 0.0;
		return level.Elevation + num;
	}

	private ElementId MUeCGR38rdC(string string_0, ViewFamily viewFamily_0)
	{
		object obj;
		if (!string.IsNullOrEmpty(string_0))
		{
			IEnumerable<ViewFamilyType> enumerable = from ViewFamilyType x in new FilteredElementCollector(kt2CGwBMxm7).OfClass(typeof(ViewFamilyType))
				where x.Name == string_0
				select x;
			foreach (ViewFamilyType item in enumerable)
			{
				if (item.ViewFamily == viewFamily_0)
				{
					return item.Id;
				}
			}
			ViewFamilyType? viewFamilyType = enumerable.FirstOrDefault();
			if (viewFamilyType == null)
			{
				obj = null;
			}
			else
			{
				obj = viewFamilyType.Id;
				if (obj != null)
				{
					goto IL_00ab;
				}
			}
			obj = ElementId.InvalidElementId;
			goto IL_00ab;
		}
		return ElementId.InvalidElementId;
		IL_00ab:
		return (ElementId)obj;
	}

	private void wmVCGJHlI5N(View view_0, string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			View view = new FilteredElementCollector(kt2CGwBMxm7).OfClass(typeof(View)).Cast<View>().FirstOrDefault((View x) => x.IsTemplate && x.Name == string_0);
			if (view != null)
			{
				view_0.ViewTemplateId = view.Id;
			}
		}
	}

	private string uynCGDFXlPp(string string_0, FamilyInstance familyInstance_0, Level level_0, int int_0)
	{
		Parameter parameter = ((Element)familyInstance_0).get_Parameter(BuiltInParameter.DOOR_NUMBER);
		object obj;
		if (parameter != null)
		{
			obj = parameter.AsString();
			if (obj != null)
			{
				goto IL_001a;
			}
		}
		else
		{
			obj = null;
		}
		Parameter parameter2 = ((Element)familyInstance_0).get_Parameter(BuiltInParameter.DOOR_NUMBER);
		if (parameter2 != null)
		{
			obj = parameter2.AsString();
			if (obj != null)
			{
				goto IL_001a;
			}
		}
		else
		{
			obj = null;
		}
		obj = "";
		goto IL_001a;
		IL_001a:
		string newValue = (string)obj;
		object obj2;
		if (level_0 != null)
		{
			obj2 = level_0.Name;
			if (obj2 != null)
			{
				goto IL_005b;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "";
		goto IL_005b;
		IL_005b:
		string newValue2 = (string)obj2;
		return string_0.Replace("{Mark}", newValue).Replace("{Level}", newValue2).Replace("{Index}", int_0.ToString());
	}

	private void b81CGbwp9uw(View view_0, string string_0)
	{
		try
		{
			view_0.Name = string_0;
		}
		catch (Autodesk.Revit.Exceptions.ArgumentException)
		{
			for (int i = 1; i < 100; i++)
			{
				try
				{
					view_0.Name = string_0 + "_" + i;
					break;
				}
				catch
				{
				}
			}
		}
	}

	[CompilerGenerated]
	private double YkSCGvcaYao(FamilyInstance familyInstance_0)
	{
		return P5bCGPtdVL2(familyInstance_0);
	}

	[CompilerGenerated]
	private ColumnChainItem vxZCGBH5u85(List<FamilyInstance> list_0)
	{
		return new ColumnChainItem(list_0, kt2CGwBMxm7);
	}

	[CompilerGenerated]
	private double zBpCGGthSu7(FamilyInstance familyInstance_0)
	{
		return P5bCGPtdVL2(familyInstance_0);
	}

	internal static bool XKQ41QwokOD7hxUFnNDq()
	{
		return GyaclPwooxRuJkgqyhZU == null;
	}
}
