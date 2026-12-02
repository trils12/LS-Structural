using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Utility.RebarTypeManager.Models;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarTypeManager;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public static class RebarTypeManagerService
{
	internal static object XV3PwfQ9J7GNv2I2IQLi;

	public static List<RebarBarTypeDefinitionItem> sPXelqVKd4R(Document document_0)
	{
		List<RebarBarTypeDefinitionItem> list = new List<RebarBarTypeDefinitionItem>();
		if (document_0 != null)
		{
			foreach (RebarBarType item in (from RebarBarType b in new FilteredElementCollector(document_0).OfClass(typeof(RebarBarType))
				orderby b.Name
				select b).ToList())
			{
				double num = 0.0;
				Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
				if (parameter != null && parameter.HasValue)
				{
					num = Math.Round(parameter.AsDouble() * 304.8, 1);
				}
				double num2 = 0.0;
				Parameter parameter2 = ((Element)item).get_Parameter(BuiltInParameter.REBAR_STANDARD_BEND_DIAMETER);
				if (parameter2 != null && parameter2.HasValue)
				{
					num2 = Math.Round(parameter2.AsDouble() * 304.8, 1);
				}
				double num3 = 0.0;
				try
				{
					num3 = Math.Round(item.StirrupTieBendDiameter * 304.8, 1);
				}
				catch
				{
				}
				double num4 = 0.0;
				Parameter parameter3 = ((Element)item).get_Parameter(BuiltInParameter.REBAR_STANDARD_HOOK_BEND_DIAMETER);
				if (parameter3 != null && parameter3.HasValue)
				{
					num4 = Math.Round(parameter3.AsDouble() * 304.8, 1);
				}
				bool isDeformed = true;
				Parameter parameter4 = ((Element)item).get_Parameter(BuiltInParameter.REBAR_BAR_DEFORMATION_TYPE);
				if (parameter4 != null && parameter4.HasValue)
				{
					isDeformed = parameter4.AsInteger() != 0;
				}
				string materialName = "Thép CB400-V";
				Parameter parameter5 = ((Element)item).get_Parameter(BuiltInParameter.MATERIAL_ID_PARAM);
				if (parameter5 != null && parameter5.HasValue && document_0.GetElement(parameter5.AsElementId()) is Material material)
				{
					materialName = material.Name;
				}
				double standardBendMultiplier = ((!(num > 0.0)) ? 4.0 : Math.Round(num2 / num, 1));
				double stirrupBendMultiplier = ((num <= 0.0) ? 2.5 : Math.Round(num3 / num, 1));
				double hookBendMultiplier = ((num <= 0.0) ? 4.0 : Math.Round(num4 / num, 1));
				list.Add(new RebarBarTypeDefinitionItem
				{
					IsSelected = false,
					Name = item.Name,
					DiameterMm = num,
					StandardBendMultiplier = standardBendMultiplier,
					StirrupBendMultiplier = stirrupBendMultiplier,
					HookBendMultiplier = hookBendMultiplier,
					IsDeformed = isDeformed,
					MaterialName = materialName,
					IsAlreadyInProject = true,
					ExistingTypeId = item.Id,
					Status = "Da co trong du an"
				});
			}
			return list;
		}
		return list;
	}

	public static List<RebarHookTypeItem> ltJelgqHA9Q(Document document_0)
	{
		List<RebarHookTypeItem> list = new List<RebarHookTypeItem>();
		if (document_0 != null)
		{
			foreach (RebarHookType item in (from RebarHookType h in new FilteredElementCollector(document_0).OfClass(typeof(RebarHookType))
				orderby h.Name
				select h).ToList())
			{
				double hookAngleDeg = 90.0;
				Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.REBAR_HOOK_ANGLE);
				if (parameter != null && parameter.HasValue)
				{
					hookAngleDeg = Math.Round(parameter.AsDouble() * 180.0 / Math.PI, 0);
				}
				RebarStyle hookStyle = RebarStyle.Standard;
				Parameter parameter2 = ((Element)item).get_Parameter(BuiltInParameter.REBAR_HOOK_STYLE);
				if (parameter2 != null && parameter2.HasValue)
				{
					hookStyle = (RebarStyle)parameter2.AsInteger();
				}
				double extensionMultiplier = 12.0;
				try
				{
					extensionMultiplier = Math.Round(item.StraightLineMultiplier, 1);
				}
				catch
				{
					if (Enum.TryParse<BuiltInParameter>("REBAR_HOOK_EXTENSION_MULTIPLIER", out var result))
					{
						Parameter parameter3 = ((Element)item).get_Parameter(result);
						if (parameter3 != null && parameter3.HasValue)
						{
							extensionMultiplier = Math.Round(parameter3.AsDouble(), 1);
						}
					}
				}
				list.Add(new RebarHookTypeItem
				{
					IsSelected = false,
					Name = item.Name,
					HookAngleDeg = hookAngleDeg,
					HookStyle = hookStyle,
					ExtensionMultiplier = extensionMultiplier,
					IsAlreadyInProject = true,
					ExistingTypeId = item.Id,
					Status = "Da co trong du an"
				});
			}
			return list;
		}
		return list;
	}

	public static List<HookLengthItem> zgBela64tLF(Document document_0, ElementId elementId_0)
	{
		List<HookLengthItem> list = new List<HookLengthItem>();
		if (document_0 == null || elementId_0 == null || elementId_0 == ElementId.InvalidElementId)
		{
			return list;
		}
		if (document_0.GetElement(elementId_0) is RebarBarType rebarBarType)
		{
			double num = 0.0;
			Parameter parameter = ((Element)rebarBarType).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
			if (parameter != null && parameter.HasValue)
			{
				num = parameter.AsDouble();
			}
			double num2 = num * 304.8;
			{
				foreach (RebarHookType item in (from RebarHookType h in new FilteredElementCollector(document_0).OfClass(typeof(RebarHookType))
					orderby h.Name
					select h).ToList())
				{
					double hookAngleDeg = 90.0;
					Parameter parameter2 = ((Element)item).get_Parameter(BuiltInParameter.REBAR_HOOK_ANGLE);
					if (parameter2 != null && parameter2.HasValue)
					{
						hookAngleDeg = Math.Round(parameter2.AsDouble() * 180.0 / Math.PI, 0);
					}
					RebarStyle hookStyle = RebarStyle.Standard;
					Parameter parameter3 = ((Element)item).get_Parameter(BuiltInParameter.REBAR_HOOK_STYLE);
					if (parameter3 != null && parameter3.HasValue)
					{
						hookStyle = (RebarStyle)parameter3.AsInteger();
					}
					double num3 = 12.0;
					try
					{
						num3 = item.StraightLineMultiplier;
					}
					catch
					{
					}
					bool isAutoCalc = true;
					double num4 = 0.0;
					double tangentLengthMm = 0.0;
					double offsetLengthMm = 0.0;
					try
					{
						isAutoCalc = rebarBarType.GetAutoCalcHookLengths(item.Id);
					}
					catch
					{
					}
					try
					{
						num4 = Math.Round(rebarBarType.GetHookLength(item.Id) * 304.8, 1);
					}
					catch
					{
					}
					try
					{
						tangentLengthMm = Math.Round(rebarBarType.GetHookTangentLength(item.Id) * 304.8, 1);
					}
					catch
					{
					}
					try
					{
						offsetLengthMm = Math.Round(rebarBarType.GetHookOffsetLength(item.Id) * 304.8, 1);
					}
					catch
					{
					}
					if (!(num4 > 0.0) && num2 > 0.0)
					{
						num4 = Math.Round(num2 * num3, 1);
					}
					list.Add(new HookLengthItem
					{
						HookTypeId = item.Id,
						HookTypeName = item.Name,
						HookAngleDeg = hookAngleDeg,
						HookStyle = hookStyle,
						IsAutoCalc = isAutoCalc,
						HookLengthMm = num4,
						TangentLengthMm = tangentLengthMm,
						OffsetLengthMm = offsetLengthMm,
						Multiplier = num3,
						IsModified = false
					});
				}
				return list;
			}
		}
		return list;
	}

	public static void T1pelKmTJPs(Document document_0, ElementId elementId_0, IEnumerable<HookLengthItem> ienumerable_0)
	{
		if (document_0 == null || elementId_0 == null || ienumerable_0 == null || !(document_0.GetElement(elementId_0) is RebarBarType rebarBarType))
		{
			return;
		}
		foreach (HookLengthItem item in ienumerable_0)
		{
			if (item.HookTypeId == null || item.HookTypeId == ElementId.InvalidElementId)
			{
				continue;
			}
			try
			{
				rebarBarType.SetAutoCalcHookLengths(item.HookTypeId, item.IsAutoCalc);
				if (!item.IsAutoCalc && item.HookLengthMm > 0.0)
				{
					rebarBarType.SetHookLength(item.HookTypeId, item.HookLengthMm * 0.0032808398950131233);
				}
				if (item.OffsetLengthMm > 0.0)
				{
					rebarBarType.SetHookOffsetLength(item.HookTypeId, item.OffsetLengthMm * 0.0032808398950131233);
				}
			}
			catch
			{
			}
		}
	}

	public static bool MfyelEDjwRh(Document document_0, Dictionary<ElementId, List<HookLengthItem>> dictionary_0, out string string_0)
	{
		string_0 = string.Empty;
		if (document_0 == null || dictionary_0 == null)
		{
			return false;
		}
		using Transaction transaction = new Transaction(document_0, "Cap Nhat Chieu Dai Rebar Hook Lengths");
		transaction.Start();
		try
		{
			foreach (KeyValuePair<ElementId, List<HookLengthItem>> item in dictionary_0)
			{
				T1pelKmTJPs(document_0, item.Key, item.Value);
			}
			transaction.Commit();
			return true;
		}
		catch (Exception ex)
		{
			transaction.RollBack();
			string_0 = ex.Message;
			return false;
		}
	}

	public static Material? eXvel4vdKbK(Document document_0, string string_0)
	{
		if (document_0 == null || string.IsNullOrWhiteSpace(string_0))
		{
			return null;
		}
		Material material = new FilteredElementCollector(document_0).OfClass(typeof(Material)).Cast<Material>().FirstOrDefault((Material m) => m.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase));
		if (material == null)
		{
			try
			{
				ElementId id = Material.Create(document_0, string_0);
				material = document_0.GetElement(id) as Material;
				if (material != null)
				{
					material.MaterialClass = "Metal";
					material.Color = new Color(60, 60, 60);
				}
				return material;
			}
			catch
			{
				return null;
			}
		}
		return material;
	}

	public static RebarTypeManagerResult n4peloCcU0d(Document document_0, RebarTypeManagerRequest nl38IheME3h68akx5Si8_0)
	{
		RebarTypeManagerResult rebarTypeManagerResult = new RebarTypeManagerResult();
		if (document_0 == null || nl38IheME3h68akx5Si8_0 == null)
		{
			rebarTypeManagerResult.IsSuccess = false;
			rebarTypeManagerResult.ErrorMessage = "Tai lieu hoac cau hinh khong hop le.";
			return rebarTypeManagerResult;
		}
		using (TransactionGroup transactionGroup = new TransactionGroup(document_0, "Quan Ly Rebar Bar Type va Hook Type"))
		{
			transactionGroup.Start();
			try
			{
				using (Transaction transaction = new Transaction(document_0, "Tao / Cap Nhat Rebar Types"))
				{
					transaction.Start();
					if (nl38IheME3h68akx5Si8_0.ProcessHookTypes && nl38IheME3h68akx5Si8_0.SelectedHookTypes.Count > 0)
					{
						foreach (RebarHookTypeItem selectedHookType in nl38IheME3h68akx5Si8_0.SelectedHookTypes)
						{
							string string_ = SSuelkgETRZ(selectedHookType.Name, nl38IheME3h68akx5Si8_0);
							bool bool_ = nl38IheME3h68akx5Si8_0.ActionMode == RebarActionMode.UpdateExisting || nl38IheME3h68akx5Si8_0.ActionMode == RebarActionMode.RemapAndPurge;
							XAoelFhAKxv(document_0, selectedHookType, string_, bool_, rebarTypeManagerResult);
						}
					}
					Dictionary<string, RebarBarType> dictionary = new Dictionary<string, RebarBarType>(StringComparer.OrdinalIgnoreCase);
					if (nl38IheME3h68akx5Si8_0.ProcessBarTypes && nl38IheME3h68akx5Si8_0.SelectedBarTypes.Count > 0)
					{
						foreach (RebarBarTypeDefinitionItem selectedBarType in nl38IheME3h68akx5Si8_0.SelectedBarTypes)
						{
							string text = SSuelkgETRZ(selectedBarType.Name, nl38IheME3h68akx5Si8_0);
							bool bool_2 = nl38IheME3h68akx5Si8_0.ActionMode == RebarActionMode.UpdateExisting || nl38IheME3h68akx5Si8_0.ActionMode == RebarActionMode.RemapAndPurge;
							RebarBarType rebarBarType = Xi0elAnOxC7(document_0, selectedBarType, text, bool_2, rebarTypeManagerResult);
							if (rebarBarType != null)
							{
								dictionary[text] = rebarBarType;
							}
						}
					}
					if (nl38IheME3h68akx5Si8_0.ActionMode == RebarActionMode.RemapAndPurge && nl38IheME3h68akx5Si8_0.ProcessBarTypes)
					{
						yErelpX65pj(document_0, dictionary, rebarTypeManagerResult);
					}
					transaction.Commit();
				}
				transactionGroup.Assimilate();
				rebarTypeManagerResult.IsSuccess = true;
			}
			catch (Exception ex)
			{
				transactionGroup.RollBack();
				rebarTypeManagerResult.IsSuccess = false;
				rebarTypeManagerResult.ErrorMessage = ex.Message;
				rebarTypeManagerResult.Logs.Add($"Loi nghiem trong: {ex}");
			}
		}
		return rebarTypeManagerResult;
	}

	private static string SSuelkgETRZ(string string_0, RebarTypeManagerRequest nl38IheME3h68akx5Si8_0)
	{
		if (nl38IheME3h68akx5Si8_0.ActionMode != RebarActionMode.PrefixDuplication)
		{
			return string_0.Trim();
		}
		string obj = nl38IheME3h68akx5Si8_0.Prefix ?? string.Empty;
		string text = nl38IheME3h68akx5Si8_0.Suffix ?? string.Empty;
		return (obj + string_0 + text).Trim();
	}

	private static RebarBarType? Xi0elAnOxC7(Document document_0, RebarBarTypeDefinitionItem rebarBarTypeDefinitionItem_0, string string_0, bool bool_0, RebarTypeManagerResult rebarTypeManagerResult_0)
	{
		RebarBarType rebarBarType = new FilteredElementCollector(document_0).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType b) => b.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase));
		if (rebarBarType == null)
		{
			List<RebarBarType> list = new FilteredElementCollector(document_0).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().ToList();
			if (list.Count != 0)
			{
				RebarBarType rebarBarType2 = list.OrderBy((RebarBarType t) => Math.Abs((((Element)t).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER)?.AsDouble() ?? 0.0) * 304.8 - rebarBarTypeDefinitionItem_0.DiameterMm)).First().Duplicate(string_0) as RebarBarType;
				if (rebarBarType2 != null)
				{
					vi2eld68PuK(document_0, rebarBarType2, rebarBarTypeDefinitionItem_0);
					rebarTypeManagerResult_0.BarTypesCreated++;
					rebarTypeManagerResult_0.Logs.Add("Tao moi BarType: " + string_0);
				}
				return rebarBarType2;
			}
			rebarTypeManagerResult_0.Logs.Add("Loi: Khong tim thay RebarBarType mau de duplicate tao " + string_0);
			return null;
		}
		if (bool_0)
		{
			vi2eld68PuK(document_0, rebarBarType, rebarBarTypeDefinitionItem_0);
			rebarTypeManagerResult_0.BarTypesUpdated++;
			rebarTypeManagerResult_0.Logs.Add("Cap nhat BarType: " + string_0);
		}
		else
		{
			rebarTypeManagerResult_0.BarTypesSkipped++;
			rebarTypeManagerResult_0.Logs.Add("Bo qua BarType da co: " + string_0);
		}
		return rebarBarType;
	}

	private static RebarHookType? XAoelFhAKxv(Document document_0, RebarHookTypeItem rebarHookTypeItem_0, string string_0, bool bool_0, RebarTypeManagerResult rebarTypeManagerResult_0)
	{
		RebarHookType rebarHookType = new FilteredElementCollector(document_0).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType h) => h.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase));
		if (rebarHookType == null)
		{
			double angle = rebarHookTypeItem_0.HookAngleDeg * Math.PI / 180.0;
			RebarHookType rebarHookType2 = null;
			try
			{
				rebarHookType2 = RebarHookType.Create(document_0, angle, rebarHookTypeItem_0.ExtensionMultiplier);
				if (rebarHookType2 != null)
				{
					rebarHookType2.Name = string_0;
				}
			}
			catch
			{
				RebarHookType rebarHookType3 = new FilteredElementCollector(document_0).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault();
				if (rebarHookType3 != null)
				{
					rebarHookType2 = rebarHookType3.Duplicate(string_0) as RebarHookType;
				}
			}
			if (rebarHookType2 != null)
			{
				PbgelYxxLBR(rebarHookType2, rebarHookTypeItem_0);
				rebarTypeManagerResult_0.HookTypesCreated++;
				rebarTypeManagerResult_0.Logs.Add("Tao moi HookType: " + string_0);
			}
			return rebarHookType2;
		}
		if (!bool_0)
		{
			rebarTypeManagerResult_0.HookTypesSkipped++;
			rebarTypeManagerResult_0.Logs.Add("Bo qua HookType da co: " + string_0);
		}
		else
		{
			PbgelYxxLBR(rebarHookType, rebarHookTypeItem_0);
			rebarTypeManagerResult_0.HookTypesUpdated++;
			rebarTypeManagerResult_0.Logs.Add("Cap nhat HookType: " + string_0);
		}
		return rebarHookType;
	}

	private static void PbgelYxxLBR(object object_1, RebarHookTypeItem rebarHookTypeItem_0)
	{
		try
		{
			double value = rebarHookTypeItem_0.HookAngleDeg * Math.PI / 180.0;
			((Element)object_1).get_Parameter(BuiltInParameter.REBAR_HOOK_ANGLE)?.Set(value);
		}
		catch
		{
		}
		try
		{
			((Element)object_1).get_Parameter(BuiltInParameter.REBAR_HOOK_STYLE)?.Set((int)rebarHookTypeItem_0.HookStyle);
		}
		catch
		{
		}
		try
		{
			((RebarHookType)object_1).StraightLineMultiplier = rebarHookTypeItem_0.ExtensionMultiplier;
		}
		catch
		{
			if (Enum.TryParse<BuiltInParameter>("REBAR_HOOK_EXTENSION_MULTIPLIER", out var result))
			{
				((Element)object_1).get_Parameter(result)?.Set(rebarHookTypeItem_0.ExtensionMultiplier);
			}
		}
	}

	private static void vi2eld68PuK(Document document_0, object object_1, RebarBarTypeDefinitionItem rebarBarTypeDefinitionItem_0)
	{
		double num = rebarBarTypeDefinitionItem_0.DiameterMm * 0.0032808398950131233;
		double value = rebarBarTypeDefinitionItem_0.StandardBendDiameterMm * 0.0032808398950131233;
		double stirrupTieBendDiameter = rebarBarTypeDefinitionItem_0.StirrupBendDiameterMm * 0.0032808398950131233;
		double value2 = rebarBarTypeDefinitionItem_0.HookBendDiameterMm * 0.0032808398950131233;
		double num2 = 0.0;
		Parameter parameter = ((Element)object_1).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
		if (parameter != null && parameter.HasValue)
		{
			num2 = parameter.AsDouble();
		}
		Parameter parameter2 = ((Element)object_1).get_Parameter(BuiltInParameter.REBAR_STANDARD_BEND_DIAMETER);
		Parameter parameter3 = ((Element)object_1).get_Parameter(BuiltInParameter.REBAR_STANDARD_HOOK_BEND_DIAMETER);
		if (num <= num2)
		{
			parameter?.Set(num);
			parameter2?.Set(value);
			try
			{
				((RebarBarType)object_1).StirrupTieBendDiameter = stirrupTieBendDiameter;
			}
			catch
			{
			}
			parameter3?.Set(value2);
		}
		else
		{
			parameter2?.Set(value);
			try
			{
				((RebarBarType)object_1).StirrupTieBendDiameter = stirrupTieBendDiameter;
			}
			catch
			{
			}
			parameter3?.Set(value2);
			parameter?.Set(num);
		}
		try
		{
			parameter2?.Set(value);
		}
		catch
		{
		}
		try
		{
			((RebarBarType)object_1).StirrupTieBendDiameter = stirrupTieBendDiameter;
		}
		catch
		{
		}
		try
		{
			parameter3?.Set(value2);
		}
		catch
		{
		}
		try
		{
			((Element)object_1).get_Parameter(BuiltInParameter.REBAR_BAR_DEFORMATION_TYPE)?.Set(rebarBarTypeDefinitionItem_0.IsDeformed ? 1 : 0);
		}
		catch
		{
		}
		if (string.IsNullOrWhiteSpace(rebarBarTypeDefinitionItem_0.MaterialName))
		{
			return;
		}
		try
		{
			Material material = eXvel4vdKbK(document_0, rebarBarTypeDefinitionItem_0.MaterialName);
			if (material != null)
			{
				((Element)object_1).get_Parameter(BuiltInParameter.MATERIAL_ID_PARAM)?.Set(material.Id);
			}
		}
		catch
		{
		}
	}

	private static void yErelpX65pj(Document document_0, Dictionary<string, RebarBarType> dictionary_0, RebarTypeManagerResult rebarTypeManagerResult_0)
	{
		List<Rebar> list = new FilteredElementCollector(document_0).OfClass(typeof(Rebar)).WhereElementIsNotElementType().Cast<Rebar>()
			.ToList();
		List<RebarBarType> list2 = new FilteredElementCollector(document_0).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().ToList();
		Dictionary<double, RebarBarType> dictionary = new Dictionary<double, RebarBarType>();
		foreach (KeyValuePair<string, RebarBarType> item in dictionary_0)
		{
			Parameter parameter = ((Element)item.Value).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
			if (parameter != null && parameter.HasValue)
			{
				double key = Math.Round(parameter.AsDouble() * 304.8, 1);
				if (!dictionary.ContainsKey(key))
				{
					dictionary[key] = item.Value;
				}
			}
		}
		int num = 0;
		foreach (Rebar item2 in list)
		{
			ElementId O17RtSG3EK8 = item2.GetTypeId();
			if (!(document_0.GetElement(O17RtSG3EK8) is RebarBarType rebarBarType) || dictionary_0.Values.Any((RebarBarType bt) => bt.Id == O17RtSG3EK8))
			{
				continue;
			}
			Parameter parameter2 = ((Element)rebarBarType).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
			if (parameter2 == null || !parameter2.HasValue)
			{
				continue;
			}
			double key2 = Math.Round(parameter2.AsDouble() * 304.8, 1);
			if (dictionary.TryGetValue(key2, out var value))
			{
				try
				{
					item2.ChangeTypeId(value.Id);
					num++;
				}
				catch
				{
				}
			}
		}
		rebarTypeManagerResult_0.RebarsRemapped = num;
		rebarTypeManagerResult_0.Logs.Add($"Da remap {num} thanh thep sang Type chuan moi.");
		HashSet<ElementId> hashSet = new HashSet<ElementId>(from rb in new FilteredElementCollector(document_0).OfClass(typeof(Rebar)).WhereElementIsNotElementType().Cast<Rebar>()
				.ToList()
			select rb.GetTypeId());
		int num2 = 0;
		foreach (RebarBarType wskRt8cXT9h in list2)
		{
			if (!dictionary_0.Values.Any((RebarBarType nbt) => nbt.Id == wskRt8cXT9h.Id) && !hashSet.Contains(wskRt8cXT9h.Id))
			{
				try
				{
					document_0.Delete(wskRt8cXT9h.Id);
					num2++;
					rebarTypeManagerResult_0.Logs.Add("Da xoa Type khong dung: " + wskRt8cXT9h.Name);
				}
				catch
				{
				}
			}
		}
		rebarTypeManagerResult_0.BarTypesPurged = num2;
		rebarTypeManagerResult_0.Logs.Add($"Da xoa tong cong {num2} Type cu khong con su dung.");
	}

	internal static bool OO8gkDQ9DSN9DqmJDtP5()
	{
		return XV3PwfQ9J7GNv2I2IQLi == null;
	}
}
