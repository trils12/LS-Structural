using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Setup.Management;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Wall.WallDetailing;

using Parameter = Autodesk.Revit.DB.Parameter;

using Wall = Autodesk.Revit.DB.Wall;

[RibbonCommandAttribute(Name = "WallDetailing", Text = "Vẽ Thép Vách", Tooltip = "Bố trí thép vách đơn nhiều tầng", Panel = "Rebar", Order = 15)]
[Transaction(TransactionMode.Manual)]
public class WallDetailingCommand : IExternalCommand
{
	private class frq6n3ZzLjwug62IxAmU : ISelectionFilter
	{
		private static object NfrS2sXFM37IpGHSDmgH;

		public bool AllowElement(Element element_0)
		{
			if (element_0.Category != null)
			{
				return element_0.Category.Id.bqynAg4Pog4() == -2000011;
			}
			return false;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool fUSng2XF9y5VPpUU2fQx()
		{
			return NfrS2sXFM37IpGHSDmgH == null;
		}
	}

	private class e2P2BiZzCn8uMKspTgPL : ISelectionFilter
	{
		internal static object RU0uGQXFmM7JRmMWcuOu;

		public bool AllowElement(Element element_0)
		{
			if (element_0.Category == null)
			{
				return false;
			}
			return element_0.Category.Id.bqynAg4Pog4() == -2001320;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool oN9u4mXFj0iyfNBjQxJR()
		{
			return RU0uGQXFmM7JRmMWcuOu == null;
		}
	}

	private static object xWrKmBwRQ1SYCuBQK1oT;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		UIDocument activeUIDocument = application.ActiveUIDocument;
		Document Gi4ZzlRS1iS = activeUIDocument.Document;
		try
		{
			if (LicenseGuard.BjWnYDo19to(bool_1: true, bool_2: false, out var string_1))
			{
				activeUIDocument.RefreshActiveView();
				List<Reference> list;
				try
				{
					list = activeUIDocument.Selection.PickObjects(ObjectType.Element, new frq6n3ZzLjwug62IxAmU(), "Quét chọn các Vách (cùng 1 trục) cần vẽ thép").ToList();
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					return Result.Cancelled;
				}
				if (list == null || list.Count == 0)
				{
					return Result.Cancelled;
				}
				List<Wall> list2 = new List<Wall>();
				foreach (Reference item3 in list)
				{
					if (Gi4ZzlRS1iS.GetElement(item3) is Wall item)
					{
						list2.Add(item);
					}
				}
				if (list2.Count == 0)
				{
					return Result.Failed;
				}
				List<Wall> list_ = list2.OrderBy((Wall w) => LecUJiGYGOZ(Gi4ZzlRS1iS, w)).ToList();
				List<FamilyInstance> list3 = new List<FamilyInstance>();
				try
				{
					foreach (Reference item4 in activeUIDocument.Selection.PickObjects(ObjectType.Element, new e2P2BiZzCn8uMKspTgPL(), "Chọn Dầm giao (Nhấn ESC để huỷ/tự động tìm)"))
					{
						if (Gi4ZzlRS1iS.GetElement(item4) is FamilyInstance item2)
						{
							list3.Add(item2);
						}
					}
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					list3 = PIsUJlZO0XE(Gi4ZzlRS1iS, list_);
				}
				if (list3.Count == 0)
				{
					list3 = PIsUJlZO0XE(Gi4ZzlRS1iS, list_);
				}
				WallDetailModel j79h1rnaTSM5YldQvA19_ = N2jUJM3jtSg(Gi4ZzlRS1iS, list_, list3);
				WallDetailingViewModel dataContext = new WallDetailingViewModel(Gi4ZzlRS1iS, j79h1rnaTSM5YldQvA19_);
				WallDetailingWindow wallDetailingWindow2 = new WallDetailingWindow
				{
					DataContext = dataContext
				};
				WindowOwnerHelper.SetRevitOwner(wallDetailingWindow2, application);
				wallDetailingWindow2.ShowDialog();
				return Result.Succeeded;
			}
			LicenseWarningWindow licenseWarningWindow = new LicenseWarningWindow(string_1);
			WindowOwnerHelper.SetRevitOwner(licenseWarningWindow, application);
			licenseWarningWindow.ShowDialog();
			if (licenseWarningWindow.OpenLicenseManagerRequested)
			{
				new LicenseManagerCommand().Execute(externalCommandData_0, ref string_0, elementSet_0);
			}
			return Result.Cancelled;
		}
		catch (Exception ex3)
		{
			string_0 = ex3.Message;
			return Result.Failed;
		}
	}

	private double LecUJiGYGOZ(Document document_0, Wall wall_0)
	{
		Parameter parameter = ((Element)wall_0).get_Parameter(BuiltInParameter.WALL_BASE_CONSTRAINT);
		Parameter parameter2 = ((Element)wall_0).get_Parameter(BuiltInParameter.WALL_BASE_OFFSET);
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

	private double AFUUJek2EDB(Document document_0, Wall wall_0)
	{
		Parameter parameter = ((Element)wall_0).get_Parameter(BuiltInParameter.WALL_HEIGHT_TYPE);
		Parameter parameter2 = ((Element)wall_0).get_Parameter(BuiltInParameter.WALL_TOP_OFFSET);
		Parameter parameter3 = ((Element)wall_0).get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM);
		double num = LecUJiGYGOZ(document_0, wall_0);
		if (parameter != null && parameter.AsElementId() != ElementId.InvalidElementId)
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
		else if (parameter3 != null)
		{
			num = LecUJiGYGOZ(document_0, wall_0) + parameter3.AsDouble();
		}
		return num;
	}

	private List<FamilyInstance> PIsUJlZO0XE(Document document_0, List<Wall> list_0)
	{
		List<FamilyInstance> list = new List<FamilyInstance>();
		FilteredElementCollector filteredElementCollector = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFraming).OfClass(typeof(FamilyInstance));
		foreach (Wall item in list_0)
		{
			ElementIntersectsElementFilter filter = new ElementIntersectsElementFilter(item);
			foreach (FamilyInstance b in filteredElementCollector.WherePasses(filter).Cast<FamilyInstance>())
			{
				if (b.Id != item.Id && !list.Any((FamilyInstance existing) => existing.Id == b.Id))
				{
					list.Add(b);
				}
			}
		}
		return list;
	}

	private WallDetailModel N2jUJM3jtSg(Document document_0, List<Wall> list_0, List<FamilyInstance> list_1)
	{
		WallDetailModel j79h1rnaTSM5YldQvA20 = new WallDetailModel();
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
		obj = "W1";
		goto IL_002c;
		IL_002c:
		j79h1rnaTSM5YldQvA20.HostMark = (string)obj;
		WallDetailModel j79h1rnaTSM5YldQvA21 = j79h1rnaTSM5YldQvA20;
		for (int num = 0; num < list_0.Count; num++)
		{
			Wall wall = list_0[num];
			WallStory wallStory2 = new WallStory
			{
				Index = num,
				WallElement = wall
			};
			Element element = document_0.GetElement(wall.LevelId);
			object obj2;
			if (element != null)
			{
				obj2 = element.Name;
				if (obj2 != null)
				{
					goto IL_0072;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = $"L{num + 1}";
			goto IL_0072;
			IL_0072:
			wallStory2.LevelName = (string)obj2;
			WallStory wallStory3 = wallStory2;
			WallType wallType = wall.WallType;
			if (wallType != null)
			{
				wallStory3.SectionB = wallType.Width.swCnd3aqcXu();
			}
			LocationCurve locationCurve = wall.Location as LocationCurve;
			if (locationCurve != null)
			{
				wallStory3.SectionH = locationCurve.Curve.Length.swCnd3aqcXu();
			}
			double num2 = AFUUJek2EDB(document_0, wall);
			double num3 = LecUJiGYGOZ(document_0, wall);
			wallStory3.Height = (num2 - num3).swCnd3aqcXu();
			if (locationCurve == null)
			{
				wallStory3.BasePoint = new XYZ(0.0, 0.0, num3);
			}
			else
			{
				XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
				wallStory3.BasePoint = new XYZ(endPoint.X, endPoint.Y, num3);
			}
			double num4 = 0.0;
			double num5 = num2;
			foreach (FamilyInstance item in list_1)
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox((View)null);
				if (boundingBoxXYZ == null)
				{
					continue;
				}
				double z = boundingBoxXYZ.Max.Z;
				double z2 = boundingBoxXYZ.Min.Z;
				if (Math.Abs(z - num5) < 1.0)
				{
					double num6 = (z - z2).swCnd3aqcXu();
					if (num6 > num4)
					{
						num4 = num6;
					}
				}
			}
			wallStory3.BeamDepthTop = ((num4 <= 0.0) ? 200.0 : num4);
			wallStory3.BeamDepthBottom = 0.0;
			j79h1rnaTSM5YldQvA21.Stories.Add(wallStory3);
		}
		return j79h1rnaTSM5YldQvA21;
	}

	internal static bool LO8WJkwR602psQ9cRGBj()
	{
		return xWrKmBwRQ1SYCuBQK1oT == null;
	}
}
