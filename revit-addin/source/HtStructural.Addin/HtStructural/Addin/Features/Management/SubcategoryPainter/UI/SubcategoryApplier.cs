using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Management.TagDesigner;

namespace HtStructural.Addin.Features.Management.SubcategoryPainter.UI;

using Family = Autodesk.Revit.DB.Family;
using Parameter = Autodesk.Revit.DB.Parameter;

internal static class SubcategoryApplier
{
	internal static object vvvh0twWvMZjSUifii0A;

	internal static SubcategoryApplyResult Apply(Document projectDoc, IList<SubcategoryPaintItem> items)
	{
		SubcategoryApplyResult subcategoryApplyResult2 = new SubcategoryApplyResult();
		SubcategoryPainterLogger.Section("APPLY");
		if (projectDoc == null || items == null || items.Count == 0)
		{
			subcategoryApplyResult2.Messages.Add("Khong co muc nao de ap dung.");
			return subcategoryApplyResult2;
		}
		Dictionary<string, List<SubcategoryPaintItem>> dictionary = new Dictionary<string, List<SubcategoryPaintItem>>();
		foreach (SubcategoryPaintItem item in items)
		{
			if (item != null && !string.IsNullOrEmpty(item.NewSubcategory) && !string.IsNullOrEmpty(item.TopFamilyUniqueId))
			{
				if (!dictionary.TryGetValue(item.TopFamilyUniqueId, out var value))
				{
					value = new List<SubcategoryPaintItem>();
					dictionary[item.TopFamilyUniqueId] = value;
				}
				value.Add(item);
			}
		}
		if (dictionary.Count != 0)
		{
			SubcategoryPainterLogger.Log("So family cap 1 can xu ly: " + dictionary.Count);
			TransactionGroup transactionGroup = new TransactionGroup(projectDoc, "HT - Gán Subcategory cho khối family");
			transactionGroup.Start();
			try
			{
				foreach (KeyValuePair<string, List<SubcategoryPaintItem>> item2 in dictionary)
				{
					AUULwnKLTfM(projectDoc, item2.Key, item2.Value, subcategoryApplyResult2);
				}
				if (subcategoryApplyResult2.SuccessCount <= 0)
				{
					transactionGroup.RollBack();
				}
				else
				{
					transactionGroup.Assimilate();
				}
			}
			catch (Exception ex)
			{
				SubcategoryPainterLogger.Error("Loi khi ap dung", ex);
				try
				{
					transactionGroup.RollBack();
				}
				catch
				{
				}
				subcategoryApplyResult2.FailCount++;
				subcategoryApplyResult2.Messages.Add("Loi: " + ex.Message);
			}
			SubcategoryPainterLogger.Log("Ket qua: thanh cong " + subcategoryApplyResult2.SuccessCount + ", that bai " + subcategoryApplyResult2.FailCount);
			return subcategoryApplyResult2;
		}
		subcategoryApplyResult2.Messages.Add("Chua dong nao duoc gan subcategory moi.");
		return subcategoryApplyResult2;
	}

	private static void AUULwnKLTfM(Document document_0, string string_0, List<SubcategoryPaintItem> list_0, SubcategoryApplyResult subcategoryApplyResult_0)
	{
		if (document_0.GetElement(string_0) is Family { Name: var name } family)
		{
			SubcategoryPainterLogger.Log("Xu ly family '" + name + "' voi " + list_0.Count + " muc.");
			Document document = null;
			try
			{
				document = document_0.EditFamily(family);
				YRSLwsingi0(document, list_0, 0, subcategoryApplyResult_0);
				document.LoadFamily(document_0, new OverwriteFamilyLoadOptions());
				SubcategoryPainterLogger.Log("Da nap lai family '" + name + "' vao project.");
				return;
			}
			catch (Exception ex)
			{
				SubcategoryPainterLogger.Error("That bai voi family '" + name + "'", ex);
				subcategoryApplyResult_0.FailCount += list_0.Count;
				subcategoryApplyResult_0.Messages.Add("Family '" + name + "': " + ex.Message);
				return;
			}
			finally
			{
				if (document != null && document.IsValidObject)
				{
					try
					{
						document.Close(saveModified: false);
					}
					catch
					{
					}
				}
			}
		}
		subcategoryApplyResult_0.FailCount += list_0.Count;
		subcategoryApplyResult_0.Messages.Add("Khong tim thay family trong project (uid " + string_0 + ").");
	}

	private static void YRSLwsingi0(Document document_0, List<SubcategoryPaintItem> list_0, int int_0, SubcategoryApplyResult subcategoryApplyResult_0)
	{
		List<SubcategoryPaintItem> list = new List<SubcategoryPaintItem>();
		List<SubcategoryPaintItem> list2 = new List<SubcategoryPaintItem>();
		foreach (SubcategoryPaintItem item in list_0)
		{
			if (item.NestedPath == null || item.NestedPath.Count <= int_0)
			{
				list.Add(item);
			}
			else
			{
				list2.Add(item);
			}
		}
		if (list.Count > 0)
		{
			Transaction transaction = new Transaction(document_0, "Gán subcategory");
			transaction.Start();
			try
			{
				foreach (SubcategoryPaintItem item2 in list)
				{
					if (!d6xLwHloR78(document_0, item2, subcategoryApplyResult_0))
					{
						subcategoryApplyResult_0.FailCount++;
					}
					else
					{
						subcategoryApplyResult_0.SuccessCount++;
					}
				}
				transaction.Commit();
			}
			catch (Exception ex)
			{
				SubcategoryPainterLogger.Error("Loi trong transaction gan subcategory", ex);
				if (transaction.HasStarted())
				{
					transaction.RollBack();
				}
				subcategoryApplyResult_0.FailCount += list.Count;
				subcategoryApplyResult_0.Messages.Add(ex.Message);
			}
		}
		if (list2.Count == 0)
		{
			return;
		}
		Dictionary<string, List<SubcategoryPaintItem>> dictionary = new Dictionary<string, List<SubcategoryPaintItem>>();
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
		foreach (SubcategoryPaintItem item3 in list2)
		{
			ElementId elementId = item3.NestedPath[int_0];
			if (!(document_0.GetElement(elementId) is FamilyInstance { Symbol: not null } familyInstance) || familyInstance.Symbol.Family == null)
			{
				subcategoryApplyResult_0.FailCount++;
				subcategoryApplyResult_0.Messages.Add("Khong tim lai duoc family long (id " + elementId?.ToString() + ") trong family cha.");
				SubcategoryPainterLogger.Log("Mat dau vet nested instance " + elementId);
				continue;
			}
			Family family = familyInstance.Symbol.Family;
			string uniqueId = family.UniqueId;
			dictionary2[uniqueId] = family.Name;
			if (!dictionary.TryGetValue(uniqueId, out var value))
			{
				value = (dictionary[uniqueId] = new List<SubcategoryPaintItem>());
			}
			value.Add(item3);
		}
		foreach (KeyValuePair<string, List<SubcategoryPaintItem>> item4 in dictionary)
		{
			if (document_0.GetElement(item4.Key) is Family family2)
			{
				Document document = null;
				try
				{
					document = document_0.EditFamily(family2);
					YRSLwsingi0(document, item4.Value, int_0 + 1, subcategoryApplyResult_0);
					document.LoadFamily(document_0, new OverwriteFamilyLoadOptions());
					SubcategoryPainterLogger.Log("Da nap lai family long '" + family2.Name + "' vao family cha.");
				}
				catch (Exception ex2)
				{
					SubcategoryPainterLogger.Error("That bai voi family long '" + dictionary2[item4.Key] + "'", ex2);
					subcategoryApplyResult_0.FailCount += item4.Value.Count;
					subcategoryApplyResult_0.Messages.Add("Family lồng '" + dictionary2[item4.Key] + "': " + ex2.Message);
				}
				finally
				{
					if (document != null && document.IsValidObject)
					{
						try
						{
							document.Close(saveModified: false);
						}
						catch
						{
						}
					}
				}
			}
			else
			{
				subcategoryApplyResult_0.FailCount += item4.Value.Count;
				subcategoryApplyResult_0.Messages.Add("Khong tim thay family long '" + dictionary2[item4.Key] + "'.");
			}
		}
	}

	private static bool d6xLwHloR78(Document document_0, SubcategoryPaintItem subcategoryPaintItem_0, SubcategoryApplyResult subcategoryApplyResult_0)
	{
		Element element = document_0.GetElement(subcategoryPaintItem_0.FormId);
		if (element == null)
		{
			subcategoryApplyResult_0.Messages.Add("Khong tim lai duoc khoi (id " + subcategoryPaintItem_0.FormId?.ToString() + ") trong family '" + subcategoryPaintItem_0.TopFamilyName + "'.");
			SubcategoryPainterLogger.Log("Mat dau vet form " + subcategoryPaintItem_0.FormId);
			return false;
		}
		Category category = ((document_0.OwnerFamily == null) ? null : document_0.OwnerFamily.FamilyCategory);
		if (category != null)
		{
			Category category2;
			if (!(subcategoryPaintItem_0.NewSubcategory == "(Không có)"))
			{
				category2 = nI8LwUgULuJ(document_0, category, subcategoryPaintItem_0.NewSubcategory);
				if (category2 == null)
				{
					subcategoryApplyResult_0.Messages.Add("Khong tao duoc subcategory '" + subcategoryPaintItem_0.NewSubcategory + "'.");
					return false;
				}
			}
			else
			{
				category2 = category;
			}
			try
			{
				if (element is GenericForm genericForm)
				{
					genericForm.Subcategory = category2;
				}
				else
				{
					Parameter parameter = element.get_Parameter(BuiltInParameter.FAMILY_ELEM_SUBCATEGORY);
					if (parameter == null || parameter.IsReadOnly)
					{
						subcategoryApplyResult_0.Messages.Add("Khoi " + subcategoryPaintItem_0.FormName + " khong nhan duoc subcategory.");
						return false;
					}
					parameter.Set(category2.Id);
				}
				SubcategoryPainterLogger.Log("Gan '" + subcategoryPaintItem_0.NewSubcategory + "' cho " + subcategoryPaintItem_0.FormName + " trong '" + M3CLwLGnEdR(document_0) + "'");
				subcategoryPaintItem_0.CurrentSubcategory = ((subcategoryPaintItem_0.NewSubcategory == "(Không có)") ? string.Empty : subcategoryPaintItem_0.NewSubcategory);
				return true;
			}
			catch (Exception ex)
			{
				SubcategoryPainterLogger.Error("Khong gan duoc subcategory cho " + subcategoryPaintItem_0.FormName, ex);
				subcategoryApplyResult_0.Messages.Add(subcategoryPaintItem_0.FormName + ": " + ex.Message);
				return false;
			}
		}
		subcategoryApplyResult_0.Messages.Add("Family khong co category - khong tao duoc subcategory.");
		return false;
	}

	private static Category nI8LwUgULuJ(Document document_0, Category category_0, string string_0)
	{
		foreach (Category subCategory in category_0.SubCategories)
		{
			if (string.Equals(subCategory.Name, string_0, StringComparison.CurrentCultureIgnoreCase))
			{
				return subCategory;
			}
		}
		try
		{
			Category result = document_0.Settings.Categories.NewSubcategory(category_0, string_0);
			SubcategoryPainterLogger.Log("Tao moi subcategory '" + string_0 + "' duoi '" + category_0.Name + "'");
			return result;
		}
		catch (Exception ex)
		{
			SubcategoryPainterLogger.Error("Khong tao duoc subcategory '" + string_0 + "'", ex);
			return null;
		}
	}

	private static string M3CLwLGnEdR(Document document_0)
	{
		try
		{
			if (document_0.OwnerFamily == null || string.IsNullOrEmpty(document_0.OwnerFamily.Name))
			{
				return document_0.Title;
			}
			return document_0.OwnerFamily.Name;
		}
		catch
		{
			return "?";
		}
	}

	internal static bool crYLquwWBhvb8igPL9yU()
	{
		return vvvh0twWvMZjSUifii0A == null;
	}
}
