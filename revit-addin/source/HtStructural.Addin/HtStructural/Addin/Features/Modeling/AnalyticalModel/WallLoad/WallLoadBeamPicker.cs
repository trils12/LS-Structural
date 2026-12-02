using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.WallLoad;

using Parameter = Autodesk.Revit.DB.Parameter;

internal static class WallLoadBeamPicker
{
	internal static object ne45xDQYoOECIkPLCmWo;

	public static void g109ROiAN3k(UIApplication uiapplication_0, AnalyticalWallLoadViewModel analyticalWallLoadViewModel_0)
	{
		Document document = uiapplication_0.ActiveUIDocument.Document;
		UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
		try
		{
			analyticalWallLoadViewModel_0.TargetItems.Clear();
			SelectionPromptBanner.Show("GÁN TẢI TƯỜNG - CHỌN DẦM", "Click chọn các Dầm hoặc Cột cần gán tải trọng tường trên Viewport", "Nhấn ESC để hoàn tất");
			foreach (Reference item in activeUIDocument.Selection.PickObjects(ObjectType.Element, new AnalyticalOrFramingSelectionFilter(), "Chon dam de tinh tai tuong"))
			{
				Element element = document.GetElement(item);
				if (element == null)
				{
					continue;
				}
				FamilyInstance familyInstance = element as FamilyInstance;
				AnalyticalMember analyticalMember = element as AnalyticalMember;
				if (analyticalMember != null)
				{
					ElementId associatedElementId = AnalyticalToPhysicalAssociationManager.GetAnalyticalToPhysicalAssociationManager(document).GetAssociatedElementId(analyticalMember.Id);
					if (associatedElementId != ElementId.InvalidElementId)
					{
						familyInstance = document.GetElement(associatedElementId) as FamilyInstance;
					}
				}
				if (familyInstance == null && analyticalMember == null)
				{
					continue;
				}
				Level level = null;
				if (familyInstance == null)
				{
					if (analyticalMember != null)
					{
						Parameter parameter = analyticalMember.LookupParameter("Lowest Associated Level");
						if (parameter != null && parameter.StorageType == StorageType.ElementId)
						{
							level = document.GetElement(parameter.AsElementId()) as Level;
						}
						if (level == null)
						{
							Parameter parameter2 = ((Element)analyticalMember).get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM) ?? analyticalMember.LookupParameter("Reference Level");
							if (parameter2 != null && parameter2.AsElementId() != ElementId.InvalidElementId)
							{
								level = document.GetElement(parameter2.AsElementId()) as Level;
							}
						}
						foreach (Parameter parameter6 in analyticalMember.Parameters)
						{
							if (!(parameter6.Definition.Name == "Section Type") || parameter6.StorageType != StorageType.ElementId)
							{
								continue;
							}
							ElementId elementId = parameter6.AsElementId();
							if (elementId != ElementId.InvalidElementId && document.GetElement(elementId) is FamilySymbol familySymbol)
							{
								Parameter parameter4 = familySymbol.LookupParameter("h") ?? ((Element)familySymbol).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT);
								if (parameter4 != null)
								{
									UnitUtils.ConvertFromInternalUnits(parameter4.AsDouble(), UnitTypeId.Millimeters);
								}
							}
							break;
						}
					}
				}
				else
				{
					level = document.GetElement(familyInstance.LevelId) as Level;
					Parameter parameter5 = familyInstance.Symbol.LookupParameter("h");
					if (parameter5 == null)
					{
						parameter5 = familyInstance.Symbol.LookupParameter("H");
					}
					if (parameter5 == null)
					{
						parameter5 = ((Element)familyInstance.Symbol).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT);
					}
					if (parameter5 != null && parameter5.StorageType == StorageType.Double)
					{
						UnitUtils.ConvertFromInternalUnits(parameter5.AsDouble(), UnitTypeId.Millimeters);
					}
				}
				string text = "Tu do";
				double value = 0.0;
				if (level != null)
				{
					text = level.Name;
					value = level.Elevation;
				}
				else if (analyticalWallLoadViewModel_0.LevelItems != null)
				{
					WallLoadAltWallLoadLevelItem wallLoadAltWallLoadLevelItem2 = analyticalWallLoadViewModel_0.LevelItems.FirstOrDefault((WallLoadAltWallLoadLevelItem l) => l.IsChecked);
					if (wallLoadAltWallLoadLevelItem2 != null)
					{
						text = wallLoadAltWallLoadLevelItem2.LevelName;
						value = UnitUtils.ConvertToInternalUnits(wallLoadAltWallLoadLevelItem2.Elevation, UnitTypeId.Meters);
					}
				}
				bool flag = analyticalWallLoadViewModel_0.LevelItems != null && analyticalWallLoadViewModel_0.LevelItems.Any((WallLoadAltWallLoadLevelItem l) => l.IsChecked);
				double manualBeamHeight = analyticalWallLoadViewModel_0.ManualBeamHeight;
				double num;
				if (!flag)
				{
					num = analyticalWallLoadViewModel_0.ManualWallHeight;
				}
				else
				{
					num = analyticalWallLoadViewModel_0.PIj9JUQ4aoq(text) - manualBeamHeight;
					if (num < 0.0)
					{
						num = 0.0;
					}
				}
				WallLoadTargetBeamItem wallLoadTargetBeamItem = new WallLoadTargetBeamItem
				{
					BeamId = element.Id,
					TenTang = text,
					CaoDo = Math.Round(UnitUtils.ConvertFromInternalUnits(value, UnitTypeId.Meters), 2),
					ChieuCaoTang = (flag ? Math.Round(analyticalWallLoadViewModel_0.PIj9JUQ4aoq(text) / 1000.0, 2) : 0.0),
					ChieuCaoDam = Math.Round(manualBeamHeight, 0),
					ChieuCaoTuong = Math.Round(num, 0)
				};
				ElementId elementId2 = ElementId.InvalidElementId;
				if (element is AnalyticalMember)
				{
					elementId2 = element.Id;
				}
				else if (element is FamilyInstance familyInstance2)
				{
					elementId2 = AnalyticalToPhysicalAssociationManager.GetAnalyticalToPhysicalAssociationManager(document).GetAssociatedElementId(familyInstance2.Id);
				}
				if (elementId2 != ElementId.InvalidElementId)
				{
					Element element2 = document.GetElement(elementId2);
					if (element2 != null)
					{
						ElementClassFilter filter = new ElementClassFilter(typeof(LineLoad));
						IList<ElementId> dependentElements = element2.GetDependentElements(filter);
						if (dependentElements != null && dependentElements.Count > 0 && document.GetElement(dependentElements[0]) is LineLoad lineLoad)
						{
							double value2 = Math.Abs(UnitUtils.ConvertFromInternalUnits(lineLoad.ForceVector1.Z, UnitTypeId.KilonewtonsPerMeter));
							wallLoadTargetBeamItem.TieuChuanLoad = Math.Round(value2, 2);
							wallLoadTargetBeamItem.ExistingLineLoadId = lineLoad.Id;
						}
					}
				}
				analyticalWallLoadViewModel_0.TargetItems.Add(wallLoadTargetBeamItem);
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			TaskDialog.Show("Lỗi Pick Dầm", ex2.Message);
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
		}
	}

	public static void bmc9RqAkwHy(UIApplication uiapplication_0, AnalyticalWallLoadViewModel analyticalWallLoadViewModel_0)
	{
		Document document = uiapplication_0.ActiveUIDocument.Document;
		if (analyticalWallLoadViewModel_0.SelectedRevitLoadCase != null)
		{
			ElementId id = analyticalWallLoadViewModel_0.SelectedRevitLoadCase.Id;
			LineLoadType lineLoadType = new FilteredElementCollector(document).OfClass(typeof(LineLoadType)).Cast<LineLoadType>().FirstOrDefault();
			if (lineLoadType == null)
			{
				lineLoadType = new FilteredElementCollector(document).WhereElementIsElementType().OfCategory(BuiltInCategory.OST_LineLoads).Cast<LineLoadType>()
					.FirstOrDefault();
			}
			if (lineLoadType == null)
			{
				LineLoad lineLoad = new FilteredElementCollector(document).OfClass(typeof(LineLoad)).Cast<LineLoad>().FirstOrDefault();
				if (lineLoad != null)
				{
					lineLoadType = document.GetElement(lineLoad.GetTypeId()) as LineLoadType;
				}
			}
			if (lineLoadType == null)
			{
				foreach (Element item in new FilteredElementCollector(document).WhereElementIsElementType().ToList())
				{
					if (!item.GetType().Name.Contains("LineLoad"))
					{
						Category category = item.Category;
						if (category == null || category.BuiltInCategory != BuiltInCategory.OST_LineLoads)
						{
							continue;
						}
					}
					lineLoadType = item as LineLoadType;
					if (lineLoadType != null)
					{
						break;
					}
				}
			}
			if (lineLoadType != null)
			{
				using (TransactionGroup transactionGroup = new TransactionGroup(document, "Gán tải tường"))
				{
					transactionGroup.Start();
					foreach (WallLoadTargetBeamItem FmnDN3RFWAU in analyticalWallLoadViewModel_0.TargetItems)
					{
						using Transaction transaction = new Transaction(document, "Tường " + FmnDN3RFWAU.TenTang);
						transaction.Start();
						FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
						failureHandlingOptions.SetFailuresPreprocessor(new SuppressWarningsPreprocessor());
						transaction.SetFailureHandlingOptions(failureHandlingOptions);
						if (FmnDN3RFWAU.ExistingLineLoadId != null && FmnDN3RFWAU.ExistingLineLoadId != ElementId.InvalidElementId)
						{
							try
							{
								document.Delete(FmnDN3RFWAU.ExistingLineLoadId);
							}
							catch
							{
							}
						}
						double num = FmnDN3RFWAU.TieuChuanLoad;
						if (!(num > 0.0))
						{
							WallLoadAltWallLoadLevelItem wallLoadAltWallLoadLevelItem2 = analyticalWallLoadViewModel_0.LevelItems?.FirstOrDefault((WallLoadAltWallLoadLevelItem l) => l.IsChecked && l.LevelName == FmnDN3RFWAU.TenTang);
							if (wallLoadAltWallLoadLevelItem2 == null)
							{
								wallLoadAltWallLoadLevelItem2 = analyticalWallLoadViewModel_0.LevelItems?.FirstOrDefault((WallLoadAltWallLoadLevelItem l) => l.IsChecked);
							}
							num = wallLoadAltWallLoadLevelItem2?.CalculatedLoad ?? (analyticalWallLoadViewModel_0.CurrentAreaLoad * (FmnDN3RFWAU.ChieuCaoTuong / 1000.0));
						}
						double z = UnitUtils.ConvertToInternalUnits(0.0 - num, UnitTypeId.KilonewtonsPerMeter);
						XYZ forceVector = new XYZ(0.0, 0.0, z);
						XYZ zero = XYZ.Zero;
						ElementId elementId = ElementId.InvalidElementId;
						Element element = document.GetElement(FmnDN3RFWAU.BeamId);
						if (element is AnalyticalMember)
						{
							elementId = element.Id;
						}
						else if (element is FamilyInstance familyInstance)
						{
							elementId = AnalyticalToPhysicalAssociationManager.GetAnalyticalToPhysicalAssociationManager(document).GetAssociatedElementId(familyInstance.Id);
						}
						if (elementId != ElementId.InvalidElementId)
						{
							Parameter parameter = ((Element)LineLoad.Create(document, elementId, forceVector, zero, lineLoadType)).get_Parameter(BuiltInParameter.LOAD_CASE_ID);
							if (parameter != null && !parameter.IsReadOnly)
							{
								parameter.Set(id);
							}
						}
						transaction.Commit();
					}
					transactionGroup.Assimilate();
				}
				int num2 = Enumerable.Count(analyticalWallLoadViewModel_0.TargetItems, (WallLoadTargetBeamItem i) => i.ExistingLineLoadId != null && i.ExistingLineLoadId != ElementId.InvalidElementId);
				int value = analyticalWallLoadViewModel_0.TargetItems.Count - num2;
				TaskDialog.Show("Thành công", $"Hoàn thành: {value} tải mới + {num2} tải cập nhật!");
				analyticalWallLoadViewModel_0.TargetItems.Clear();
			}
			else
			{
				TaskDialog.Show("Lỗi", "Không tìm thấy LineLoadType trong dự án. Vui lòng tạo ít nhất 1 LineLoad trong Revit trước!");
			}
		}
		else
		{
			TaskDialog.Show("Lỗi", "Vui lòng chọn loại tải trọng (Revit) để gán!");
		}
	}

	internal static bool vWB92fQYkwGqarRyArHF()
	{
		return ne45xDQYoOECIkPLCmWo == null;
	}
}
