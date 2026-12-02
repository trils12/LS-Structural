using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Setup.Management;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

using Parameter = Autodesk.Revit.DB.Parameter;

[RibbonCommandAttribute(Name = "ColumnDetailing", Text = "Vẽ Thép Cột", Tooltip = "Bố trí thép cột nhiều tầng", Panel = "Rebar", Order = 14)]
[Transaction(TransactionMode.Manual)]
public class ColumnDetailingCommand : IExternalCommand
{
	private class AOskcYZdGAuoQwgMvpe0 : ISelectionFilter
	{
		private static object zOKwoYXoi8VgJ8kf20g4;

		public bool AllowElement(Element element_0)
		{
			try
			{
				if (element_0 == null || element_0.Category == null || element_0.Category.Id == null)
				{
					return false;
				}
				long num = element_0.Category.Id.bqynAg4Pog4();
				return num == -2001330L || num == -2000100L;
			}
			catch
			{
				return false;
			}
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool mH1vc6Xoe9Iue2AIe5HU()
		{
			return zOKwoYXoi8VgJ8kf20g4 == null;
		}
	}

	private class wdacUKZdhkxtP27hP2IN : ISelectionFilter
	{
		private static object G1In6yXoML5JxTaZhRuX;

		public bool AllowElement(Element element_0)
		{
			try
			{
				if (element_0 == null || element_0.Category == null || element_0.Category.Id == null)
				{
					return false;
				}
				return element_0.Category.Id.bqynAg4Pog4() == -2001320L;
			}
			catch
			{
				return false;
			}
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool f2hSNMXo9w50CYR1wfSa()
		{
			return G1In6yXoML5JxTaZhRuX == null;
		}
	}

	internal static object tfeLunwPTxUN3GkqsG9i;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		Log("Bat dau thuc thi lenh Ve Thep Cot.");
		UIApplication application = externalCommandData_0.Application;
		UIDocument activeUIDocument = application.ActiveUIDocument;
		Document AVEZd67Batc = activeUIDocument.Document;
		try
		{
			Log("Dang kiem tra ban quyen...");
			if (!LicenseGuard.BjWnYDo19to(bool_1: true, bool_2: false, out var string_1))
			{
				Log("Kiem tra ban quyen that bai: " + string_1);
				LicenseWarningWindow licenseWarningWindow = new LicenseWarningWindow(string_1);
				WindowOwnerHelper.SetRevitOwner(licenseWarningWindow, application);
				licenseWarningWindow.ShowDialog();
				if (licenseWarningWindow.OpenLicenseManagerRequested)
				{
					new LicenseManagerCommand().Execute(externalCommandData_0, ref string_0, elementSet_0);
				}
				return Result.Cancelled;
			}
			activeUIDocument.RefreshActiveView();
			Log("Kiem tra ban quyen thanh cong.");
			List<Reference> list;
			try
			{
				Log("Kich hoat chon cot tren man hinh Revit.");
				SelectionPromptBanner.Show("BỐ TRÍ THÉP CỘT", "Quét chọn các cột (cùng một trục) cần vẽ thép...", "Nhấn Finish (góc trên bên trái Revit) để hoàn tất");
				list = activeUIDocument.Selection.PickObjects(ObjectType.Element, new AOskcYZdGAuoQwgMvpe0(), "Quét chọn các Cột (cùng 1 trục) cần vẽ thép").ToList();
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				Log("Nguoi dung huy chon cot (ESC).");
				return Result.Cancelled;
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
			if (list == null || list.Count == 0)
			{
				Log("Khong co cot nao duoc chon.");
				return Result.Cancelled;
			}
			Log($"Da chon {list.Count} tham chieu cot.");
			List<FamilyInstance> list2 = new List<FamilyInstance>();
			foreach (Reference item2 in list)
			{
				if (AVEZd67Batc.GetElement(item2) is FamilyInstance item)
				{
					list2.Add(item);
				}
			}
			if (list2.Count != 0)
			{
				Log("Dang sap xep cac cot theo cao do...");
				List<FamilyInstance> list3 = list2.OrderBy((FamilyInstance c) => DAGUPMMJhfD(AVEZd67Batc, c)).ToList();
				Log($"Da sap xep thanh chuoi gom {list3.Count} cot.");
				Log("Bat dau khoi tao ViewModel cho UI...");
				ColumnDetailingViewModel dataContext = new ColumnDetailingViewModel(activeUIDocument, list3.Cast<Element>().ToList());
				Log("Khoi tao ViewModel hoan tat. Bat dau tao cua so Window...");
				ColumnDetailingWindow columnDetailingWindow2 = new ColumnDetailingWindow
				{
					DataContext = dataContext
				};
				WindowOwnerHelper.SetRevitOwner(columnDetailingWindow2, application);
				Log("Hien thi cua so Window (Modeless).");
				columnDetailingWindow2.Show();
				return Result.Succeeded;
			}
			Log("Khong lay duoc doi tuong FamilyInstance tu cot da chon.");
			return Result.Failed;
		}
		catch (Exception ex2)
		{
			Log("Loi nghiem trong khi chay lenh: " + ex2.Message + "\n" + ex2.StackTrace);
			string_0 = ex2.Message;
			return Result.Failed;
		}
	}

	private List<FamilyInstance> ukCUPlGf056(Document document_0, FamilyInstance familyInstance_0)
	{
		if (familyInstance_0.Location is LocationPoint { Point: var point })
		{
			FilteredElementCollector filteredElementCollector = new FilteredElementCollector(document_0).OfClass(typeof(FamilyInstance)).WhereElementIsNotElementType().OfCategory(BuiltInCategory.OST_StructuralColumns);
			List<FamilyInstance> list = new List<FamilyInstance>();
			foreach (Element item in filteredElementCollector)
			{
				if (item is FamilyInstance { Location: LocationPoint location } familyInstance && new XYZ(location.Point.X, location.Point.Y, 0.0).DistanceTo(new XYZ(point.X, point.Y, 0.0)) < 0.5)
				{
					list.Add(familyInstance);
				}
			}
			return list.OrderBy((FamilyInstance c) => DAGUPMMJhfD(document_0, c)).ToList();
		}
		return new List<FamilyInstance> { familyInstance_0 };
	}

	private double DAGUPMMJhfD(Document document_0, FamilyInstance familyInstance_0)
	{
		Parameter parameter = ((Element)familyInstance_0).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM);
		Parameter parameter2 = ((Element)familyInstance_0).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM);
		double num = 0.0;
		if (parameter != null)
		{
			ElementId elementId = parameter.AsElementId();
			if (elementId != null && elementId.bqynAg4Pog4() != ElementId.InvalidElementId.bqynAg4Pog4() && document_0.GetElement(elementId) is Level level)
			{
				num += level.Elevation;
			}
		}
		if (parameter2 != null)
		{
			num += parameter2.AsDouble();
		}
		return num;
	}

	private List<FamilyInstance> nGgUP9LrUYE(Document document_0, List<FamilyInstance> list_0)
	{
		List<FamilyInstance> list = new List<FamilyInstance>();
		foreach (FamilyInstance item in list_0)
		{
			FilteredElementCollector filteredElementCollector = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFraming).OfClass(typeof(FamilyInstance));
			ElementIntersectsElementFilter filter = new ElementIntersectsElementFilter(item);
			foreach (FamilyInstance b in filteredElementCollector.WherePasses(filter).Cast<FamilyInstance>())
			{
				if (b.Id.bqynAg4Pog4() != item.Id.bqynAg4Pog4() && !list.Any((FamilyInstance existing) => existing.Id.bqynAg4Pog4() == b.Id.bqynAg4Pog4()))
				{
					list.Add(b);
				}
			}
		}
		return list;
	}

	private ColumnGroupModel W4TUPxVoUJY(Document document_0, List<FamilyInstance> list_0, List<FamilyInstance> list_1)
	{
		ColumnGroupModel columnGroupModel2 = new ColumnGroupModel();
		Parameter parameter = ((Element)list_0[0]).get_Parameter(BuiltInParameter.DOOR_NUMBER);
		object obj;
		if (parameter != null)
		{
			obj = parameter.AsString();
			if (obj != null)
			{
				goto IL_002c;
			}
		}
		else
		{
			obj = null;
		}
		obj = "C1";
		goto IL_002c;
		IL_002c:
		columnGroupModel2.HostMark = (string)obj;
		ColumnGroupModel columnGroupModel3 = columnGroupModel2;
		for (int num = 0; num < list_0.Count; num++)
		{
			FamilyInstance familyInstance = list_0[num];
			ColumnStoryModel columnStoryModel = new ColumnStoryModel
			{
				Index = num,
				ColumnElement = familyInstance
			};
			object obj2;
			if (!(familyInstance.LevelId != null) || familyInstance.LevelId.bqynAg4Pog4() == ElementId.InvalidElementId.bqynAg4Pog4())
			{
				obj2 = $"L{num + 1}";
			}
			else
			{
				Element element = document_0.GetElement(familyInstance.LevelId);
				if (element != null)
				{
					obj2 = element.Name;
					if (obj2 != null)
					{
						goto IL_0284;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = $"L{num + 1}";
			}
			goto IL_0284;
			IL_0284:
			columnStoryModel.LevelName = (string)obj2;
			ColumnStoryModel columnStoryModel2 = columnStoryModel;
			if (document_0.GetElement(familyInstance.GetTypeId()) is ElementType elementType)
			{
				double double_ = elementType.LookupParameter("b")?.AsDouble() ?? elementType.LookupParameter("Width")?.AsDouble() ?? 1.0;
				double double_2 = elementType.LookupParameter("h")?.AsDouble() ?? elementType.LookupParameter("Depth")?.AsDouble() ?? 1.0;
				columnStoryModel2.SectionB = double_.swCnd3aqcXu();
				columnStoryModel2.SectionH = double_2.swCnd3aqcXu();
			}
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance).get_BoundingBox((View)null);
			double num2 = 0.0;
			double num3 = Bw0UPmq2Dui(document_0, familyInstance);
			double num4 = DAGUPMMJhfD(document_0, familyInstance);
			if (boundingBoxXYZ != null)
			{
				if (Math.Abs(num3) >= 0.001 || !(Math.Abs(num4) < 0.001))
				{
					columnStoryModel2.Height = (num3 - num4).swCnd3aqcXu();
					num2 = num3;
				}
				else
				{
					columnStoryModel2.Height = (boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z).swCnd3aqcXu();
					num2 = boundingBoxXYZ.Max.Z;
				}
			}
			if (!(familyInstance.Location is LocationPoint locationPoint))
			{
				columnStoryModel2.BasePoint = new XYZ(0.0, 0.0, num4);
			}
			else
			{
				columnStoryModel2.BasePoint = new XYZ(locationPoint.Point.X, locationPoint.Point.Y, num4);
			}
			double num5 = 0.0;
			foreach (FamilyInstance item in list_1)
			{
				BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item).get_BoundingBox((View)null);
				if (boundingBoxXYZ2 == null)
				{
					continue;
				}
				double z = boundingBoxXYZ2.Max.Z;
				double z2 = boundingBoxXYZ2.Min.Z;
				if (Math.Abs(z - num2) < 1.0)
				{
					double num6 = (z - z2).swCnd3aqcXu();
					if (num6 > num5)
					{
						num5 = num6;
					}
				}
			}
			columnStoryModel2.BeamDepthTop = num5;
			columnStoryModel2.BeamDepthBottom = 0.0;
			Log($"  Tang {num + 1}: Level={columnStoryModel2.LevelName}, H={columnStoryModel2.Height:F1}mm, BxH={columnStoryModel2.SectionB:F0}x{columnStoryModel2.SectionH:F0}mm, BeamDepth={columnStoryModel2.BeamDepthTop:F0}mm");
			columnGroupModel3.Stories.Add(columnStoryModel2);
		}
		return columnGroupModel3;
	}

	private double Bw0UPmq2Dui(Document document_0, FamilyInstance familyInstance_0)
	{
		Parameter parameter = ((Element)familyInstance_0).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_PARAM);
		Parameter parameter2 = ((Element)familyInstance_0).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_OFFSET_PARAM);
		double num = 0.0;
		if (parameter != null)
		{
			ElementId elementId = parameter.AsElementId();
			if (elementId != null && elementId.bqynAg4Pog4() != ElementId.InvalidElementId.bqynAg4Pog4() && document_0.GetElement(elementId) is Level level)
			{
				num += level.Elevation;
			}
		}
		if (parameter2 != null)
		{
			num += parameter2.AsDouble();
		}
		return num;
	}

	private static void Log(string msg)
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.AppendAllText(Path.Combine(text, "HtStructural_Log.txt"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + ": [Command] " + msg + "\n");
		}
		catch
		{
		}
	}

	internal static bool jfVPQhwP3WBMRyjJ747S()
	{
		return tfeLunwPTxUN3GkqsG9i == null;
	}
}
