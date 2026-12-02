using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.SheetCopy;

using Parameter = Autodesk.Revit.DB.Parameter;
using View = Autodesk.Revit.DB.View;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "SheetCopy", Text = "Sheet Copy", Tooltip = "Sao chep nhieu sheet voi cac tuy chon view, legend, schedule va annotation.", Panel = "Tien Ich", Order = 90)]
public class SheetCopyCommand : IExternalCommand
{
	private static readonly string LogPath;

	private static object JU6Nd7wJUCGBZJapF3IR;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			UIApplication application = externalCommandData_0.Application;
			UIDocument activeUIDocument = application.ActiveUIDocument;
			if (activeUIDocument == null)
			{
				string_0 = "No active document.";
				return Result.Cancelled;
			}
			Document document = activeUIDocument.Document;
			SheetCopyWindow sheetCopyWindow = new SheetCopyWindow(application);
			if (sheetCopyWindow.ShowDialog() == true && !sheetCopyWindow.WasCancelled && sheetCopyWindow.ResultOptions != null)
			{
				SheetCopyOptions resultOptions = sheetCopyWindow.ResultOptions;
				IReadOnlyList<ViewSheet> sourceSheets = resultOptions.SourceSheets;
				if (sourceSheets.Count != 0)
				{
					tMxUJAksroT();
					Log("=== Bat dau sao chep sheet ===");
					Log($"So sheet nguon: {sourceSheets.Count}");
					HashSet<string> hashSet_ = new HashSet<string>(from ViewSheet vs in new FilteredElementCollector(document).OfClass(typeof(ViewSheet))
						select vs.SheetNumber, StringComparer.OrdinalIgnoreCase);
					HashSet<string> hashSet_2 = new HashSet<string>(from View v in new FilteredElementCollector(document).OfClass(typeof(View))
						select v.Name, StringComparer.OrdinalIgnoreCase);
					List<string> list = new List<string>();
					int num = 0;
					int num2 = 0;
					using TransactionGroup transactionGroup = new TransactionGroup(document, "Sao chep Sheet");
					transactionGroup.Start();
					foreach (ViewSheet item in sourceSheets)
					{
						for (int num3 = 0; num3 < resultOptions.CopyCount; num3++)
						{
							using Transaction transaction = new Transaction(document, "Sao chep sheet");
							transaction.Start();
							try
							{
								ElementId elementId = resultOptions.TitleBlockTypeId;
								if (!(elementId == ElementId.InvalidElementId))
								{
									goto IL_01b1;
								}
								elementId = DxTUJ8tlJpF(document, item);
								if (!(elementId == ElementId.InvalidElementId))
								{
									goto IL_01b1;
								}
								list.Add(item.SheetNumber + " (không tìm thấy Title Block)");
								transaction.RollBack();
								goto end_IL_0197;
								IL_01b1:
								string text = item.SheetNumber + resultOptions.NumberSuffix;
								if (resultOptions.CopyCount > 1)
								{
									text += $"-{num3 + 1}";
								}
								string string_1 = idoUJgO0WiN(document, text, hashSet_);
								string text2 = item.Name + resultOptions.NameSuffix;
								if (resultOptions.CopyCount > 1)
								{
									text2 += $" ({num3 + 1})";
								}
								ViewSheet viewSheet = ViewSheet.Create(document, elementId);
								yfdUJqrLZxj(item, viewSheet);
								string text3 = oJvUJamSthq(viewSheet, text, string_1, hashSet_);
								try
								{
									viewSheet.Name = text2;
								}
								catch (Exception ex)
								{
									Log("Khong the doi ten sheet thanh '" + text2 + "': " + ex.Message);
								}
								BRsUJOFyhXA(item, viewSheet);
								A3qUJu85FKZ(document, item, viewSheet);
								if (!string.Equals(viewSheet.SheetNumber, text3, StringComparison.OrdinalIgnoreCase))
								{
									try
									{
										viewSheet.SheetNumber = text3;
									}
									catch
									{
									}
								}
								if (!string.Equals(viewSheet.Name, text2, StringComparison.OrdinalIgnoreCase))
								{
									try
									{
										viewSheet.Name = text2;
									}
									catch
									{
									}
								}
								string text4 = resultOptions.NameSuffix;
								if (resultOptions.CopyCount > 1)
								{
									text4 += $" ({num3 + 1})";
								}
								if (resultOptions.ViewDuplicationMode.HasValue)
								{
									uQLUJKAETV7(document, item, viewSheet, resultOptions.ViewDuplicationMode.Value, hashSet_2, text4);
								}
								if (resultOptions.CopyLegends)
								{
									Eu2UJEvsjbX(document, item, viewSheet, resultOptions.DuplicateLegends, hashSet_2, text4);
								}
								if (resultOptions.CopySchedules)
								{
									bC0UJ4HP3J3(document, item, viewSheet, resultOptions.DuplicateSchedules, hashSet_2, text4);
								}
								if (resultOptions.CopyAnnotations)
								{
									pLsUJo86mqD(document, item, viewSheet);
								}
								transaction.Commit();
								num++;
								num2++;
								Log($"Sao chep sheet '{item.SheetNumber}' -> '{text3}' thanh cong.");
								end_IL_0197:;
							}
							catch (Exception ex2)
							{
								transaction.RollBack();
								string message = ex2.Message;
								list.Add(item.SheetNumber + " (lỗi: " + message + ")");
								Log("Loi khi sao chep sheet '" + item.SheetNumber + "': " + message);
							}
						}
					}
					transactionGroup.Assimilate();
					string text5 = $"Hoàn thành: đã tạo {num2} sheet mới.";
					if (list.Count > 0)
					{
						text5 += $"{Environment.NewLine}{Environment.NewLine}Bỏ qua:{Environment.NewLine}- {string.Join(Environment.NewLine + "- ", list)}";
					}
					TaskDialog.Show("Sao chép Sheet", text5);
					Log(text5);
					Log("=== Ket thuc sao chep sheet ===");
					return Result.Succeeded;
				}
				string_0 = "Không có sheet nào được chọn.";
				return Result.Cancelled;
			}
			return Result.Cancelled;
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			return Result.Cancelled;
		}
		catch (Exception ex4)
		{
			string_0 = ex4.Message;
			Log("Loi nghiem trong: " + ex4);
			return Result.Failed;
		}
	}

	private static ElementId DxTUJ8tlJpF(Document document_0, Element element_0)
	{
		FamilyInstance familyInstance = new FilteredElementCollector(document_0, element_0.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsNotElementType().Cast<FamilyInstance>()
			.FirstOrDefault();
		if (familyInstance == null)
		{
			return ElementId.InvalidElementId;
		}
		ElementId elementId = familyInstance.GetTypeId();
		if (elementId == ElementId.InvalidElementId && familyInstance.Symbol != null)
		{
			elementId = familyInstance.Symbol.Id;
		}
		return elementId;
	}

	private static FamilyInstance? JOUUJ5q67mx(Document document_0, Element element_0)
	{
		return new FilteredElementCollector(document_0, element_0.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsNotElementType().OfType<FamilyInstance>()
			.FirstOrDefault();
	}

	private static void A3qUJu85FKZ(Document document_0, Element element_0, Element element_1)
	{
		try
		{
			FamilyInstance familyInstance = JOUUJ5q67mx(document_0, element_0);
			FamilyInstance familyInstance2 = JOUUJ5q67mx(document_0, element_1);
			if (familyInstance == null || familyInstance2 == null)
			{
				return;
			}
			T0CUJ7xBG62(familyInstance, familyInstance2);
			if (familyInstance.Location is LocationPoint locationPoint && familyInstance2.Location is LocationPoint locationPoint2)
			{
				XYZ xYZ = locationPoint.Point - locationPoint2.Point;
				if (xYZ.GetLength() > 1E-06)
				{
					ElementTransformUtils.MoveElement(document_0, familyInstance2.Id, xYZ);
				}
			}
		}
		catch (Exception ex)
		{
			Log("CopyTitleBlockProperties error: " + ex.Message);
		}
	}

	private static bool z8iUJ1FmbpK(Parameter parameter_0)
	{
		if (parameter_0 != null && parameter_0.Definition != null)
		{
			int num = parameter_0.Id.bqynAg4Pog4();
			if (num == -1007401 || num == -1007400)
			{
				return true;
			}
			if (!(parameter_0.Definition is InternalDefinition { BuiltInParameter: var builtInParameter }) || (builtInParameter != BuiltInParameter.SHEET_NUMBER && builtInParameter != BuiltInParameter.SHEET_NAME))
			{
				string name = parameter_0.Definition.Name;
				if (string.Equals(name, "Sheet Number", StringComparison.OrdinalIgnoreCase) || string.Equals(name, "Sheet Name", StringComparison.OrdinalIgnoreCase) || string.Equals(name, "Số hiệu bản vẽ", StringComparison.OrdinalIgnoreCase) || string.Equals(name, "Tên bản vẽ", StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
				return false;
			}
			return true;
		}
		return true;
	}

	private static void T0CUJ7xBG62(Element element_0, Element element_1)
	{
		foreach (Parameter parameter3 in element_0.Parameters)
		{
			if (parameter3 == null || parameter3.Definition == null || parameter3.IsReadOnly || z8iUJ1FmbpK(parameter3))
			{
				continue;
			}
			Parameter parameter2 = element_1.LookupParameter(parameter3.Definition.Name);
			if (parameter2 == null || parameter2.IsReadOnly || z8iUJ1FmbpK(parameter2))
			{
				continue;
			}
			try
			{
				switch (parameter3.StorageType)
				{
				case StorageType.ElementId:
				{
					ElementId elementId = parameter3.AsElementId();
					if (elementId != ElementId.InvalidElementId)
					{
						parameter2.Set(elementId);
					}
					break;
				}
				case StorageType.Integer:
					parameter2.Set(parameter3.AsInteger());
					break;
				case StorageType.String:
					parameter2.Set(parameter3.AsString());
					break;
				case StorageType.Double:
					parameter2.Set(parameter3.AsDouble());
					break;
				}
			}
			catch
			{
			}
		}
	}

	private static void BRsUJOFyhXA(Element element_0, Element element_1)
	{
		foreach (Parameter parameter3 in element_0.Parameters)
		{
			if (parameter3 == null || parameter3.Definition == null || parameter3.IsReadOnly || z8iUJ1FmbpK(parameter3))
			{
				continue;
			}
			Parameter parameter2 = element_1.LookupParameter(parameter3.Definition.Name);
			if (parameter2 == null || parameter2.IsReadOnly || z8iUJ1FmbpK(parameter2))
			{
				continue;
			}
			try
			{
				switch (parameter3.StorageType)
				{
				case StorageType.ElementId:
				{
					ElementId elementId = parameter3.AsElementId();
					if (elementId != ElementId.InvalidElementId)
					{
						parameter2.Set(elementId);
					}
					break;
				}
				case StorageType.Integer:
					parameter2.Set(parameter3.AsInteger());
					break;
				case StorageType.String:
					parameter2.Set(parameter3.AsString());
					break;
				case StorageType.Double:
					parameter2.Set(parameter3.AsDouble());
					break;
				}
			}
			catch
			{
			}
		}
	}

	private static void yfdUJqrLZxj(Element element_0, Element element_1)
	{
		try
		{
			PropertyInfo property = typeof(ViewSheet).GetProperty("SheetCollectionId");
			if (property != null)
			{
				ElementId elementId = property.GetValue(element_0) as ElementId;
				if (elementId != null && elementId != ElementId.InvalidElementId)
				{
					property.SetValue(element_1, elementId);
					return;
				}
			}
			if (!Enum.TryParse<BuiltInParameter>("SHEET_COLLECTION", out var result))
			{
				return;
			}
			Parameter parameter = element_0.get_Parameter(result);
			if (parameter != null && parameter.HasValue)
			{
				Parameter parameter2 = element_1.get_Parameter(result);
				if (parameter2 != null && !parameter2.IsReadOnly)
				{
					parameter2.Set(parameter.AsElementId());
				}
			}
		}
		catch
		{
		}
	}

	private static string idoUJgO0WiN(Document document_0, string string_0, HashSet<string> hashSet_0)
	{
		string cllZzcTeMRi = string_0;
		int num = 1;
		while (hashSet_0.Contains(cllZzcTeMRi) || new FilteredElementCollector(document_0).OfClass(typeof(ViewSheet)).Cast<ViewSheet>().Any((ViewSheet vs) => string.Equals(vs.SheetNumber, cllZzcTeMRi, StringComparison.OrdinalIgnoreCase)))
		{
			cllZzcTeMRi = $"{string_0}-{num}";
			num++;
			if (num > 1000)
			{
				cllZzcTeMRi = string_0 + "-" + Guid.NewGuid().ToString("N").Substring(0, 4)
					.ToUpperInvariant();
				break;
			}
		}
		hashSet_0.Add(cllZzcTeMRi);
		return cllZzcTeMRi;
	}

	private static string oJvUJamSthq(ViewSheet viewSheet_0, string string_0, string string_1, HashSet<string> hashSet_0)
	{
		string text = string_1;
		int num = 1;
		while (num <= 15)
		{
			try
			{
				viewSheet_0.SheetNumber = text;
				hashSet_0.Add(text);
				return text;
			}
			catch (Exception ex)
			{
				Log($"Gan SheetNumber '{text}' bi tu choi: {ex.Message}. Thu lai...");
				text = $"{string_0}-{num}";
				num++;
			}
		}
		string text2 = string_0 + "-" + Guid.NewGuid().ToString("N").Substring(0, 4)
			.ToUpperInvariant();
		try
		{
			viewSheet_0.SheetNumber = text2;
			hashSet_0.Add(text2);
			return text2;
		}
		catch
		{
			return viewSheet_0.SheetNumber;
		}
	}

	private static void uQLUJKAETV7(Document document_0, ViewSheet viewSheet_0, object object_1, ViewDuplicateOption viewDuplicateOption_0, HashSet<string> hashSet_0, string string_0)
	{
		foreach (ElementId allViewport in viewSheet_0.GetAllViewports())
		{
			try
			{
				ViewDuplicateOption viewDuplicateOption;
				if (document_0.GetElement(allViewport) is Viewport viewport && document_0.GetElement(viewport.ViewId) is View { ViewType: not ViewType.Legend } view)
				{
					viewDuplicateOption = viewDuplicateOption_0;
					if (view.CanViewBeDuplicated(viewDuplicateOption))
					{
						goto IL_0057;
					}
					if (viewDuplicateOption == ViewDuplicateOption.AsDependent && view.CanViewBeDuplicated(ViewDuplicateOption.WithDetailing))
					{
						viewDuplicateOption = ViewDuplicateOption.WithDetailing;
						goto IL_0057;
					}
					if (view.CanViewBeDuplicated(ViewDuplicateOption.Duplicate))
					{
						viewDuplicateOption = ViewDuplicateOption.Duplicate;
						goto IL_0057;
					}
					Log($"View '{view.Name}' (Type: {view.ViewType}) khong the duplicate.");
				}
				continue;
				IL_0057:
				ElementId elementId = view.Duplicate(viewDuplicateOption);
				if (elementId == null || elementId == ElementId.InvalidElementId)
				{
					Log("Duplicate view '" + view.Name + "' that bai (tra ve InvalidElementId).");
				}
				else
				{
					if (!(document_0.GetElement(elementId) is View view2))
					{
						continue;
					}
					string text = ceqUJkDnk1O(view.Name + string_0, hashSet_0);
					if (string.IsNullOrEmpty(text))
					{
						hashSet_0.Add(view2.Name);
					}
					else
					{
						try
						{
							view2.Name = text;
							hashSet_0.Add(text);
						}
						catch (Exception ex)
						{
							Log($"Khong the doi ten view duplicate '{view2.Name}' thanh '{text}': {ex.Message}");
							hashSet_0.Add(view2.Name);
						}
					}
					if (Viewport.CanAddViewToSheet(document_0, ((Element)object_1).Id, view2.Id))
					{
						XYZ boxCenter = viewport.GetBoxCenter();
						Viewport viewport2 = Viewport.Create(document_0, ((Element)object_1).Id, view2.Id, boxCenter);
						try
						{
							ElementId typeId = viewport.GetTypeId();
							if (typeId != ElementId.InvalidElementId && typeId != viewport2.GetTypeId())
							{
								viewport2.ChangeTypeId(typeId);
							}
						}
						catch
						{
						}
						try
						{
							if (viewport2.Rotation != viewport.Rotation)
							{
								viewport2.Rotation = viewport.Rotation;
							}
						}
						catch
						{
						}
						try
						{
							viewport2.LabelOffset = viewport.LabelOffset;
						}
						catch
						{
						}
						try
						{
							viewport2.LabelLineLength = viewport.LabelLineLength;
						}
						catch
						{
						}
					}
					else
					{
						Log($"Khong the dat view '{view2.Name}' len sheet '{((ViewSheet)object_1).SheetNumber}'.");
					}
					continue;
				}
			}
			catch (Exception ex2)
			{
				Log($"Loi khi sao chep Viewport {allViewport}: {ex2.Message}");
			}
		}
	}

	private static void Eu2UJEvsjbX(Document document_0, ViewSheet viewSheet_0, object object_1, bool bool_0, HashSet<string> hashSet_0, string string_0)
	{
		foreach (ElementId allViewport in viewSheet_0.GetAllViewports())
		{
			try
			{
				if (!(document_0.GetElement(allViewport) is Viewport viewport) || !(document_0.GetElement(viewport.ViewId) is View { ViewType: ViewType.Legend, Id: var id } view))
				{
					continue;
				}
				if (bool_0)
				{
					ViewDuplicateOption duplicateOption = ViewDuplicateOption.WithDetailing;
					if (!view.CanViewBeDuplicated(ViewDuplicateOption.WithDetailing))
					{
						duplicateOption = ViewDuplicateOption.Duplicate;
					}
					if (view.CanViewBeDuplicated(duplicateOption))
					{
						ElementId elementId = view.Duplicate(duplicateOption);
						if (elementId != null && elementId != ElementId.InvalidElementId && document_0.GetElement(elementId) is View view2)
						{
							string text = ceqUJkDnk1O(view.Name + string_0, hashSet_0);
							if (string.IsNullOrEmpty(text))
							{
								hashSet_0.Add(view2.Name);
							}
							else
							{
								try
								{
									view2.Name = text;
									hashSet_0.Add(text);
								}
								catch (Exception ex)
								{
									Log("Khong the doi ten legend duplicate: " + ex.Message);
									hashSet_0.Add(view2.Name);
								}
							}
							id = view2.Id;
						}
					}
				}
				if (Viewport.CanAddViewToSheet(document_0, ((Element)object_1).Id, id))
				{
					XYZ boxCenter = viewport.GetBoxCenter();
					Viewport viewport2 = Viewport.Create(document_0, ((Element)object_1).Id, id, boxCenter);
					try
					{
						ElementId typeId = viewport.GetTypeId();
						if (typeId != ElementId.InvalidElementId && typeId != viewport2.GetTypeId())
						{
							viewport2.ChangeTypeId(typeId);
						}
					}
					catch
					{
					}
					try
					{
						if (viewport2.Rotation != viewport.Rotation)
						{
							viewport2.Rotation = viewport.Rotation;
						}
					}
					catch
					{
					}
					try
					{
						viewport2.LabelOffset = viewport.LabelOffset;
					}
					catch
					{
					}
					try
					{
						viewport2.LabelLineLength = viewport.LabelLineLength;
					}
					catch
					{
					}
				}
				else
				{
					Log($"Khong the dat legend '{view.Name}' len sheet '{((ViewSheet)object_1).SheetNumber}'.");
				}
			}
			catch (Exception ex2)
			{
				Log($"Loi khi sao chep Legend Viewport {allViewport}: {ex2.Message}");
			}
		}
	}

	private static void bC0UJ4HP3J3(Document document_0, Element element_0, Element element_1, bool bool_0, HashSet<string> hashSet_0, string string_0)
	{
		foreach (ScheduleSheetInstance item in (from ssi in new FilteredElementCollector(document_0, element_0.Id).OfClass(typeof(ScheduleSheetInstance)).OfType<ScheduleSheetInstance>()
			where !ssi.IsTitleblockRevisionSchedule
			select ssi).ToList())
		{
			try
			{
				if (!(document_0.GetElement(item.ScheduleId) is ViewSchedule { Id: var id } viewSchedule))
				{
					continue;
				}
				if (bool_0 && viewSchedule.CanViewBeDuplicated(ViewDuplicateOption.Duplicate))
				{
					ElementId elementId = viewSchedule.Duplicate(ViewDuplicateOption.Duplicate);
					if (elementId != null && elementId != ElementId.InvalidElementId && document_0.GetElement(elementId) is ViewSchedule viewSchedule2)
					{
						string text = ceqUJkDnk1O(viewSchedule.Name + string_0, hashSet_0);
						if (string.IsNullOrEmpty(text))
						{
							hashSet_0.Add(viewSchedule2.Name);
						}
						else
						{
							try
							{
								viewSchedule2.Name = text;
								hashSet_0.Add(text);
							}
							catch (Exception ex)
							{
								Log("Khong the doi ten schedule duplicate: " + ex.Message);
								hashSet_0.Add(viewSchedule2.Name);
							}
						}
						id = viewSchedule2.Id;
					}
				}
				ScheduleSheetInstance scheduleSheetInstance = ScheduleSheetInstance.Create(document_0, element_1.Id, id, item.Point);
				try
				{
					scheduleSheetInstance.Rotation = item.Rotation;
				}
				catch
				{
				}
			}
			catch (Exception ex2)
			{
				Log("Loi khi sao chep ScheduleInstance: " + ex2.Message);
			}
		}
	}

	private static void pLsUJo86mqD(Document document_0, object object_1, View view_0)
	{
		try
		{
			List<Element> list = new FilteredElementCollector(document_0, ((Element)object_1).Id).WhereElementIsNotElementType().ToList();
			List<ElementId> list2 = new List<ElementId>();
			foreach (Element item in list)
			{
				if (item != null && (item.Category == null || item.Category.Id.bqynAg4Pog4() != -2000280) && !(item is Viewport) && !(item is ScheduleSheetInstance) && (item is TextNote || item is CurveElement || item is FilledRegion || item is Dimension || item is FamilyInstance || item is RevisionCloud || item is IndependentTag))
				{
					list2.Add(item.Id);
				}
			}
			if (list2.Count > 0)
			{
				CopyPasteOptions copyPasteOptions = new CopyPasteOptions();
				copyPasteOptions.SetDuplicateTypeNamesHandler(new SheetCopyUseDestinationTypesHandler());
				ElementTransformUtils.CopyElements((View)object_1, list2, view_0, Transform.Identity, copyPasteOptions);
			}
		}
		catch (Exception ex)
		{
			Log("CopyAnnotations error: " + ex.Message);
		}
	}

	private static string? ceqUJkDnk1O(string string_0, HashSet<string> hashSet_0)
	{
		string text = string_0;
		int num = 1;
		while (!hashSet_0.Add(text))
		{
			text = $"{string_0} ({num++})";
			if (num > 1000)
			{
				return null;
			}
		}
		return text;
	}

	private static void tMxUJAksroT()
	{
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(LogPath));
			File.WriteAllText(LogPath, string.Empty);
		}
		catch
		{
		}
	}

	private static void Log(string message)
	{
		try
		{
			string contents = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}";
			File.AppendAllText(LogPath, contents);
		}
		catch
		{
		}
	}

	static SheetCopyCommand()
	{
		LogPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "SheetCopy.log");
	}

	internal static bool S1vUoFwJLF6p0QumkVZe()
	{
		return JU6Nd7wJUCGBZJapF3IR == null;
	}
}
