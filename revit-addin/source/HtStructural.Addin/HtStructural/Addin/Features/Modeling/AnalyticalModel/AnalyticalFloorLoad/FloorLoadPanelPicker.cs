using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalFloorLoad;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class FloorLoadPanelPicker
{
	private static object s03C4T623gblrKD44Dnw;

	public static void BSSjNaJ7bxs(UIApplication uiapplication_0, AnalyticalFloorLoadViewModel analyticalFloorLoadViewModel_0)
	{
		UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
		Document document = activeUIDocument.Document;
		try
		{
			analyticalFloorLoadViewModel_0.TargetItems.Clear();
			string PthBjGPc9sc = null;
			IList<Reference> list = activeUIDocument.Selection.PickObjects(ObjectType.Element, new AnalyticalPanelSelectionFilter(), "Chọn sàn giải tích (Analytical Panel) để gán tải");
			List<AreaLoad> source = new FilteredElementCollector(document).OfClass(typeof(AreaLoad)).Cast<AreaLoad>().ToList();
			foreach (Reference item2 in list)
			{
				Element element = document.GetElement(item2);
				if (element == null)
				{
					continue;
				}
				AnalyticalPanel m5sBj6HcGRo = element as AnalyticalPanel;
				if (m5sBj6HcGRo == null)
				{
					continue;
				}
				string tenTang = "Tự do";
				double n8OBjQGQaPR = 0.0;
				Parameter parameter = m5sBj6HcGRo.LookupParameter("Lowest Associated Level");
				if (parameter == null)
				{
					parameter = m5sBj6HcGRo.LookupParameter("Reference Level");
				}
				if (parameter == null)
				{
					parameter = m5sBj6HcGRo.LookupParameter("Level");
				}
				if (parameter == null)
				{
					parameter = ((Element)m5sBj6HcGRo).get_Parameter(BuiltInParameter.RBS_START_LEVEL_PARAM);
				}
				if (parameter != null && parameter.AsElementId() != ElementId.InvalidElementId)
				{
					if (document.GetElement(parameter.AsElementId()) is Level level)
					{
						tenTang = level.Name;
						n8OBjQGQaPR = level.Elevation;
					}
				}
				else
				{
					CurveLoop outerContour = m5sBj6HcGRo.GetOuterContour();
					if (outerContour != null && outerContour.Any())
					{
						Curve curve = outerContour.First();
						n8OBjQGQaPR = curve.GetEndPoint(0).Z;
					}
					List<Level> source2 = (from Level l in new FilteredElementCollector(document).OfClass(typeof(Level))
						orderby Math.Abs(l.Elevation - n8OBjQGQaPR)
						select l).ToList();
					if (source2.Any())
					{
						Level level2 = source2.First();
						if (Math.Abs(level2.Elevation - n8OBjQGQaPR) < 1.0)
						{
							tenTang = level2.Name;
						}
					}
				}
				if (PthBjGPc9sc == null)
				{
					AreaLoad areaLoad = source.FirstOrDefault((AreaLoad al) => al.HostElementId == m5sBj6HcGRo.Id);
					if (areaLoad != null)
					{
						Parameter parameter2 = ((Element)areaLoad).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
						if (parameter2 != null && parameter2.HasValue)
						{
							string text = parameter2.AsString();
							if (!string.IsNullOrEmpty(text) && text.StartsWith("Group: "))
							{
								PthBjGPc9sc = text.Substring(7).Trim();
							}
						}
					}
				}
				double value = 0.0;
				Parameter parameter3 = ((Element)m5sBj6HcGRo).get_Parameter(BuiltInParameter.HOST_AREA_COMPUTED);
				if (parameter3 == null)
				{
					parameter3 = m5sBj6HcGRo.LookupParameter("Area");
				}
				if (parameter3 != null)
				{
					value = UnitUtils.ConvertFromInternalUnits(parameter3.AsDouble(), UnitTypeId.SquareMeters);
				}
				else
				{
					CurveLoop outerContour2 = m5sBj6HcGRo.GetOuterContour();
					if (outerContour2 != null)
					{
						Solid solid = GeometryCreationUtilities.CreateExtrusionGeometry(new List<CurveLoop> { outerContour2 }, XYZ.BasisZ, 0.1);
						if (solid != null)
						{
							value = UnitUtils.ConvertFromInternalUnits(solid.SurfaceArea / 2.0, UnitTypeId.SquareMeters);
						}
					}
				}
				FloorLoadTargetItem item = new FloorLoadTargetItem
				{
					PanelId = m5sBj6HcGRo.Id,
					TenTang = tenTang,
					CaoDo = Math.Round(UnitUtils.ConvertFromInternalUnits(n8OBjQGQaPR, UnitTypeId.Meters), 2),
					Area = Math.Round(value, 2),
					ThongTin = "Analytical Panel",
					TenGroup = (PthBjGPc9sc ?? ((analyticalFloorLoadViewModel_0.SelectedDeadConfig != null) ? analyticalFloorLoadViewModel_0.SelectedDeadConfig.TenCauTao : "")),
					DeadLoadInfo = analyticalFloorLoadViewModel_0.CurrentDeadLoadArea.ToString("F2") + " (TC)",
					LiveLoadInfo = analyticalFloorLoadViewModel_0.CurrentLiveLoadArea.ToString("F2") + " (TC)"
				};
				analyticalFloorLoadViewModel_0.TargetItems.Add(item);
			}
			if (!string.IsNullOrEmpty(PthBjGPc9sc) && analyticalFloorLoadViewModel_0.DeadConfigs != null)
			{
				DeadLoadConfig deadLoadConfig2 = analyticalFloorLoadViewModel_0.DeadConfigs.FirstOrDefault((DeadLoadConfig g) => g.TenCauTao == PthBjGPc9sc);
				if (deadLoadConfig2 != null)
				{
					analyticalFloorLoadViewModel_0.SelectedDeadConfig = deadLoadConfig2;
				}
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			TaskDialog.Show("Lỗi Pick Sàn", ex2.Message);
		}
	}

	public static void HXsjNKLkU1b(UIApplication uiapplication_0, AnalyticalFloorLoadViewModel analyticalFloorLoadViewModel_0)
	{
		Document document = uiapplication_0.ActiveUIDocument.Document;
		if (analyticalFloorLoadViewModel_0.SelectedDeadLoadCase == null || analyticalFloorLoadViewModel_0.SelectedLiveLoadCase == null)
		{
			TaskDialog.Show("Lỗi", "Vui lòng chọn đầy đủ Load Case cho Tĩnh Tải và Hoạt Tải!");
			return;
		}
		AreaLoadType symbol = new FilteredElementCollector(document).OfClass(typeof(AreaLoadType)).Cast<AreaLoadType>().FirstOrDefault();
		using TransactionGroup transactionGroup = new TransactionGroup(document, "Gán/Sửa Tải Trọng Sàn");
		transactionGroup.Start();
		int num = 0;
		string text = ((analyticalFloorLoadViewModel_0.SelectedDeadConfig == null) ? "Unknown" : analyticalFloorLoadViewModel_0.SelectedDeadConfig.TenCauTao);
		foreach (FloorLoadTargetItem targetItem in analyticalFloorLoadViewModel_0.TargetItems)
		{
			using Transaction transaction = new Transaction(document, "Sàn " + targetItem.TenTang);
			transaction.Start();
			try
			{
				AnalyticalPanel xq4BjXmRJrg = document.GetElement(targetItem.PanelId) as AnalyticalPanel;
				if (xq4BjXmRJrg != null)
				{
					List<ElementId> list = (from AreaLoad al in new FilteredElementCollector(document).OfClass(typeof(AreaLoad))
						where al.HostElementId == xq4BjXmRJrg.Id
						select al.Id).ToList();
					if (list.Any())
					{
						document.Delete(list);
					}
					if (!(analyticalFloorLoadViewModel_0.CurrentDeadLoadArea <= 0.0))
					{
						double z = UnitUtils.ConvertToInternalUnits(0.0 - analyticalFloorLoadViewModel_0.CurrentDeadLoadArea, UnitTypeId.KilonewtonsPerSquareMeter);
						XYZ forceVector = new XYZ(0.0, 0.0, z);
						AreaLoad areaLoad = AreaLoad.Create(document, xq4BjXmRJrg.Id, forceVector, symbol);
						Parameter parameter = ((Element)areaLoad).get_Parameter(BuiltInParameter.LOAD_CASE_ID);
						if (parameter != null && !parameter.IsReadOnly)
						{
							parameter.Set(analyticalFloorLoadViewModel_0.SelectedDeadLoadCase.Id);
						}
						Parameter parameter2 = ((Element)areaLoad).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
						if (parameter2 != null && !parameter2.IsReadOnly)
						{
							parameter2.Set("Group: " + text);
						}
					}
					if (!(analyticalFloorLoadViewModel_0.CurrentLiveLoadArea <= 0.0))
					{
						double z2 = UnitUtils.ConvertToInternalUnits(0.0 - analyticalFloorLoadViewModel_0.CurrentLiveLoadArea, UnitTypeId.KilonewtonsPerSquareMeter);
						XYZ forceVector2 = new XYZ(0.0, 0.0, z2);
						AreaLoad areaLoad2 = AreaLoad.Create(document, xq4BjXmRJrg.Id, forceVector2, symbol);
						Parameter parameter3 = ((Element)areaLoad2).get_Parameter(BuiltInParameter.LOAD_CASE_ID);
						if (parameter3 != null && !parameter3.IsReadOnly)
						{
							parameter3.Set(analyticalFloorLoadViewModel_0.SelectedLiveLoadCase.Id);
						}
						Parameter parameter4 = ((Element)areaLoad2).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
						if (parameter4 != null && !parameter4.IsReadOnly)
						{
							parameter4.Set("Group: " + text);
						}
					}
					transaction.Commit();
					num++;
				}
				else
				{
					transaction.RollBack();
				}
			}
			catch (Exception)
			{
				transaction.RollBack();
			}
		}
		transactionGroup.Assimilate();
		if (num > 0)
		{
			TaskDialog.Show("Thành công", $"Đã gán xong cấu hình tải trọng cho {num} tấm sàn giải tích!");
			analyticalFloorLoadViewModel_0.TargetItems.Clear();
		}
	}

	internal static bool aebcGh62ZcEJSIm6Ets4()
	{
		return s03C4T623gblrKD44Dnw == null;
	}
}
