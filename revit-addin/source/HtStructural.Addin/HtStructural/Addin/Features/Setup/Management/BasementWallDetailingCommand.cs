using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Wall.BasementWallDetailing;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Setup.Management;

using Parameter = Autodesk.Revit.DB.Parameter;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "BasementWallDetailing", Text = "Thép Vách Hầm", Tooltip = "Bố trí thép vách hầm / vách chắn đất", Panel = "Rebar", Order = 16)]
public class BasementWallDetailingCommand : IExternalCommand
{
	internal static object kPv3tPwRRQNXjSiu80Ph;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		UIDocument activeUIDocument = application.ActiveUIDocument;
		Document document = activeUIDocument.Document;
		try
		{
			if (!LicenseGuard.BjWnYDo19to(bool_1: true, bool_2: false, out var string_1))
			{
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
			SelectionPromptBanner.Show("THÉP VÁCH HẦM", "Chọn các Vách Hầm cần vẽ thép", "Nhấn Finish trên thanh Option Bar để tiếp tục");
			IList<Reference> list;
			try
			{
				list = activeUIDocument.Selection.PickObjects(ObjectType.Element, new BasementWallSelectionFilter(), "Chọn các Vách Hầm cần vẽ thép (Nhấn Finish để hoàn tất)");
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				return Result.Cancelled;
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
			BasementWallDetailModel basementWallDetailModel = new BasementWallDetailModel();
			foreach (Reference item2 in list)
			{
				if (document.GetElement(item2) is Wall object_)
				{
					BasementWallItem item = CuxURdqbP0N(document, object_);
					basementWallDetailModel.SelectedWalls.Add(item);
				}
			}
			if (basementWallDetailModel.SelectedWalls.Any())
			{
				basementWallDetailModel.CurrentWall = basementWallDetailModel.SelectedWalls.First();
				BasementWallDetailingViewModel dataContext = new BasementWallDetailingViewModel(document, basementWallDetailModel);
				BasementWallDetailingWindow basementWallDetailingWindow = new BasementWallDetailingWindow
				{
					DataContext = dataContext
				};
				WindowOwnerHelper.SetRevitOwner(basementWallDetailingWindow, application);
				basementWallDetailingWindow.ShowDialog();
				return Result.Succeeded;
			}
			return Result.Cancelled;
		}
		catch (Exception ex2)
		{
			string_0 = ex2.Message;
			return Result.Failed;
		}
	}

	public static BasementWallItem CuxURdqbP0N(Document document_0, object object_1)
	{
		BasementWallItem basementWallItem = new BasementWallItem
		{
			WallElement = (Element)object_1
		};
		Parameter parameter = ((Element)object_1).get_Parameter(BuiltInParameter.DOOR_NUMBER);
		object obj;
		if (parameter != null)
		{
			obj = parameter.AsString();
			if (obj != null)
			{
				goto IL_002e;
			}
		}
		else
		{
			obj = null;
		}
		obj = "BW1";
		goto IL_002e;
		IL_002e:
		basementWallItem.Mark = (string)obj;
		BasementWallItem basementWallItem2 = basementWallItem;
		try
		{
			WallElevationGeometryExtractor wallElevationGeometryExtractor2 = new WallElevationGeometryExtractor();
			basementWallItem2.ElevationGeometry = wallElevationGeometryExtractor2.z3ZCSGHMUKU((Wall)object_1);
		}
		catch
		{
		}
		WallType wallType = ((Wall)object_1).WallType;
		if (wallType != null)
		{
			basementWallItem2.Thickness = wallType.Width.swCnd3aqcXu();
		}
		if (((Element)object_1).Location is LocationCurve locationCurve)
		{
			basementWallItem2.Length = locationCurve.Curve.Length.swCnd3aqcXu();
		}
		double num = tCrURzi3yfB(document_0, (Element)object_1);
		double num2 = i23URtIHyYC(document_0, (Element)object_1);
		basementWallItem2.Height = (num - num2).swCnd3aqcXu();
		FXUURp0Nx3N(document_0, object_1, basementWallItem2);
		return basementWallItem2;
	}

	private static void FXUURp0Nx3N(Document document_0, object object_1, BasementWallItem basementWallItem_0)
	{
		if (!(((Element)object_1).Location is LocationCurve { Curve: var curve }))
		{
			return;
		}
		XYZ endPoint = curve.GetEndPoint(0);
		XYZ endPoint2 = curve.GetEndPoint(1);
		XYZ source = (endPoint2 - endPoint).Normalize();
		XYZ.BasisZ.CrossProduct(source).Normalize();
		double length = curve.Length;
		BoundingBoxXYZ boundingBoxXYZ = ((Element)object_1).get_BoundingBox((View)null);
		if (boundingBoxXYZ == null)
		{
			return;
		}
		BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(boundingBoxXYZ.Min - new XYZ(2.0, 2.0, 5.0), boundingBoxXYZ.Max + new XYZ(2.0, 2.0, 5.0)));
		ElementMulticategoryFilter filter2 = new ElementMulticategoryFilter(new List<BuiltInCategory>
		{
			BuiltInCategory.OST_StructuralColumns,
			BuiltInCategory.OST_Columns
		});
		IList<Element> list = new FilteredElementCollector(document_0).WherePasses(filter2).WhereElementIsNotElementType().WherePasses(filter)
			.ToElements();
		basementWallItem_0.IntersectingColumns.Clear();
		XYZ xYZ = new XYZ(endPoint2.X - endPoint.X, endPoint2.Y - endPoint.Y, 0.0).Normalize();
		XYZ xYZ2 = new XYZ(endPoint.X, endPoint.Y, 0.0);
		double width = ((Wall)object_1).Width;
		foreach (Element item2 in list)
		{
			BoundingBoxXYZ boundingBoxXYZ2 = item2.get_BoundingBox((View)null);
			if (boundingBoxXYZ2 == null || Math.Abs((((item2.Location is LocationPoint locationPoint) ? locationPoint.Point : ((boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) / 2.0)) - xYZ2).DotProduct(new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0))) > width / 2.0 + 3.0)
			{
				continue;
			}
			List<XYZ> list2 = new List<XYZ>
			{
				new XYZ(boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Min.Y, 0.0),
				new XYZ(boundingBoxXYZ2.Max.X, boundingBoxXYZ2.Min.Y, 0.0),
				new XYZ(boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Max.Y, 0.0),
				new XYZ(boundingBoxXYZ2.Max.X, boundingBoxXYZ2.Max.Y, 0.0)
			};
			double num = double.MaxValue;
			double num2 = double.MinValue;
			foreach (XYZ item3 in list2)
			{
				double num3 = (item3 - xYZ2).DotProduct(xYZ);
				if (!(num3 >= num))
				{
					num = num3;
				}
				if (num3 > num2)
				{
					num2 = num3;
				}
			}
			double num4 = Math.Max(0.0, num);
			double num5 = Math.Min(length, num2);
			if (num5 > num4 + 0.05)
			{
				ColumnIntersection item = new ColumnIntersection
				{
					ColumnElement = item2,
					PositionAlongWall = ((num4 + num5) / 2.0).swCnd3aqcXu(),
					ColumnWidth = (num5 - num4).swCnd3aqcXu()
				};
				basementWallItem_0.IntersectingColumns.Add(item);
			}
		}
		List<ColumnIntersection> list3 = basementWallItem_0.IntersectingColumns.OrderBy((ColumnIntersection c) => c.PositionAlongWall).ToList();
		basementWallItem_0.IntersectingColumns.Clear();
		foreach (ColumnIntersection item4 in list3)
		{
			basementWallItem_0.IntersectingColumns.Add(item4);
		}
	}

	private static double i23URtIHyYC(Document document_0, Element element_0)
	{
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.WALL_BASE_CONSTRAINT);
		Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.WALL_BASE_OFFSET);
		double num = 0.0;
		if (parameter != null && parameter.AsElementId() != ElementId.InvalidElementId && document_0.GetElement(parameter.AsElementId()) is Level level)
		{
			num += level.Elevation;
		}
		if (parameter2 != null)
		{
			num += parameter2.AsDouble();
		}
		return num;
	}

	private static double tCrURzi3yfB(Document document_0, Element element_0)
	{
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.WALL_HEIGHT_TYPE);
		Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.WALL_TOP_OFFSET);
		Parameter parameter3 = element_0.get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM);
		double num = i23URtIHyYC(document_0, element_0);
		if (parameter == null || !(parameter.AsElementId() != ElementId.InvalidElementId))
		{
			if (parameter3 != null)
			{
				num = i23URtIHyYC(document_0, element_0) + parameter3.AsDouble();
			}
		}
		else
		{
			if (document_0.GetElement(parameter.AsElementId()) is Level level)
			{
				num = level.Elevation;
			}
			if (parameter2 != null)
			{
				num += parameter2.AsDouble();
			}
		}
		return num;
	}

	internal static bool FhPFXAwRJeFh6XlOcCTL()
	{
		return kPv3tPwRRQNXjSiu80Ph == null;
	}
}
