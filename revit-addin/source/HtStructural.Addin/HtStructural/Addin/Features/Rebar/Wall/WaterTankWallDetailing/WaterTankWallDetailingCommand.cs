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
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Rebar.Wall.WaterTankWallDetailing;

using Parameter = Autodesk.Revit.DB.Parameter;
using Wall = Autodesk.Revit.DB.Wall;

[RibbonCommandAttribute(Name = "WaterTankWallDetailing", Text = "Thép Vách Bể Nước", Tooltip = "Bố trí thép vách bể nước & nách giao vát góc móng/vách", Panel = "Rebar", Order = 17)]
[Transaction(TransactionMode.Manual)]
public class WaterTankWallDetailingCommand : IExternalCommand
{
	internal static object nXYmedwYbFYiQm4EV4Uk;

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
			SelectionPromptBanner.Show("THÉP VÁCH BỂ NƯỚC", "Chọn các Vách & Bản Đáy Bể Nước", "Nhấn Finish trên thanh Option Bar để tiếp tục");
			IList<Reference> list;
			try
			{
				list = activeUIDocument.Selection.PickObjects(ObjectType.Element, new WaterTankSelectionFilter(), "Chọn các Vách & Bản Đáy Bể Nước (Nhấn Finish để hoàn tất)");
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				return Result.Cancelled;
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
			if (list != null && list.Any())
			{
				List<Wall> list2 = new List<Wall>();
				List<Element> list3 = new List<Element>();
				foreach (Reference item4 in list)
				{
					Element element = document.GetElement(item4);
					if (element is Wall item)
					{
						list2.Add(item);
					}
					else if (!(element is Floor item2))
					{
						if (element.Category != null && element.Category.Id.bqynAg4Pog4() == -2001300L)
						{
							list3.Add(element);
						}
					}
					else
					{
						list3.Add(item2);
					}
				}
				if (list2.Any())
				{
					WaterTankWallDetailModel waterTankWallDetailModel = new WaterTankWallDetailModel();
					List<WaterTankWallItem> list4 = new List<WaterTankWallItem>();
					foreach (Wall item5 in list2)
					{
						WaterTankWallItem item3 = cmaCuIfstpb(document, item5, list3);
						list4.Add(item3);
					}
					ihlCuy5KUPI(list4, list3);
					WaterTankConfigStorage.jhVCuvsi2aF(waterTankWallDetailModel);
					WaterTankWallDetailingViewModel dataContext = new WaterTankWallDetailingViewModel(document, waterTankWallDetailModel, list4, list3);
					WaterTankWallDetailingWindow waterTankWallDetailingWindow2 = new WaterTankWallDetailingWindow
					{
						DataContext = dataContext
					};
					WindowOwnerHelper.SetRevitOwner(waterTankWallDetailingWindow2, application);
					waterTankWallDetailingWindow2.ShowDialog();
					return Result.Succeeded;
				}
				TaskDialog.Show("Thông báo", "Vui lòng chọn ít nhất một bức vách bể nước!");
				return Result.Cancelled;
			}
			return Result.Cancelled;
		}
		catch (Exception ex2)
		{
			string_0 = ex2.Message;
			return Result.Failed;
		}
	}

	public static WaterTankWallItem cmaCuIfstpb(Document document_0, object object_1, List<Element> list_0)
	{
		WaterTankWallItem waterTankWallItem = new WaterTankWallItem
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
				goto IL_0027;
			}
		}
		else
		{
			obj = null;
		}
		obj = "W" + ((Element)object_1).Id.bqynAg4Pog4();
		goto IL_0027;
		IL_0027:
		waterTankWallItem.Mark = (string)obj;
		WaterTankWallItem waterTankWallItem2 = waterTankWallItem;
		if (((Wall)object_1).WallType != null)
		{
			waterTankWallItem2.Thickness = ((Wall)object_1).WallType.Width.swCnd3aqcXu();
		}
		if (((Element)object_1).Location is LocationCurve locationCurve)
		{
			waterTankWallItem2.Length = locationCurve.Curve.Length.swCnd3aqcXu();
			waterTankWallItem2.StartPoint = locationCurve.Curve.GetEndPoint(0);
			waterTankWallItem2.EndPoint = locationCurve.Curve.GetEndPoint(1);
			XYZ source = (waterTankWallItem2.EndPoint - waterTankWallItem2.StartPoint).Normalize();
			waterTankWallItem2.Normal = XYZ.BasisZ.CrossProduct(source).Normalize();
		}
		waterTankWallItem2.BaseZ = XmuCu1mg1AW(document_0, (Element)object_1);
		waterTankWallItem2.TopZ = LxACu7ASAUH(document_0, (Element)object_1);
		waterTankWallItem2.Height = Math.Abs(waterTankWallItem2.TopZ - waterTankWallItem2.BaseZ).swCnd3aqcXu();
		if (list_0 != null && list_0.Any())
		{
			Element element = null;
			double num = double.MaxValue;
			foreach (Element item in list_0)
			{
				BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					double num2 = Math.Abs(boundingBoxXYZ.Max.Z - waterTankWallItem2.BaseZ);
					if (num2 < num && num2 < 3.0)
					{
						num = num2;
						element = item;
					}
				}
			}
			if (element != null)
			{
				waterTankWallItem2.BottomSlabIntersection.SlabElement = element;
				BoundingBoxXYZ boundingBoxXYZ2 = element.get_BoundingBox((View)null);
				if (boundingBoxXYZ2 != null)
				{
					waterTankWallItem2.BottomSlabIntersection.SlabThickness = (boundingBoxXYZ2.Max.Z - boundingBoxXYZ2.Min.Z).swCnd3aqcXu();
				}
			}
		}
		return waterTankWallItem2;
	}

	private static void ihlCuy5KUPI(List<WaterTankWallItem> list_0, List<Element> list_1)
	{
		double num = 1.0;
		for (int i = 0; i < list_0.Count; i++)
		{
			WaterTankWallItem waterTankWallItem = list_0[i];
			if (waterTankWallItem.StartPoint == null || waterTankWallItem.EndPoint == null)
			{
				continue;
			}
			XYZ xYZ = new XYZ(waterTankWallItem.StartPoint.X, waterTankWallItem.StartPoint.Y, 0.0);
			XYZ xYZ2 = new XYZ(waterTankWallItem.EndPoint.X, waterTankWallItem.EndPoint.Y, 0.0);
			XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
			for (int j = i + 1; j < list_0.Count; j++)
			{
				WaterTankWallItem waterTankWallItem2 = list_0[j];
				if (waterTankWallItem2.StartPoint == null || waterTankWallItem2.EndPoint == null)
				{
					continue;
				}
				XYZ xYZ4 = new XYZ(waterTankWallItem2.StartPoint.X, waterTankWallItem2.StartPoint.Y, 0.0);
				XYZ xYZ5 = new XYZ(waterTankWallItem2.EndPoint.X, waterTankWallItem2.EndPoint.Y, 0.0);
				XYZ source = (xYZ5 - xYZ4).Normalize();
				if (Math.Abs(xYZ3.DotProduct(source)) > 0.98)
				{
					continue;
				}
				bool flag = false;
				bool flag2 = false;
				XYZ intersectionPoint = null;
				if (xYZ.DistanceTo(xYZ4) >= num)
				{
					if (xYZ.DistanceTo(xYZ5) >= num)
					{
						if (xYZ2.DistanceTo(xYZ4) >= num)
						{
							if (!(xYZ2.DistanceTo(xYZ5) >= num))
							{
								flag = true;
								intersectionPoint = (xYZ2 + xYZ5) / 2.0;
							}
						}
						else
						{
							flag = true;
							intersectionPoint = (xYZ2 + xYZ4) / 2.0;
						}
					}
					else
					{
						flag = true;
						intersectionPoint = (xYZ + xYZ5) / 2.0;
					}
				}
				else
				{
					flag = true;
					intersectionPoint = (xYZ + xYZ4) / 2.0;
				}
				if (!flag)
				{
					double num2 = ltnCuuKqEEW(xYZ4, xYZ, xYZ2, out var xyz_);
					double num3 = ltnCuuKqEEW(xYZ5, xYZ, xYZ2, out var xyz_2);
					double num4 = ltnCuuKqEEW(xYZ, xYZ4, xYZ5, out var xyz_3);
					double num5 = ltnCuuKqEEW(xYZ2, xYZ4, xYZ5, out var xyz_4);
					if (num2 >= num)
					{
						if (num3 >= num)
						{
							if (num4 >= num)
							{
								if (num5 < num)
								{
									flag2 = true;
									intersectionPoint = xyz_4;
								}
							}
							else
							{
								flag2 = true;
								intersectionPoint = xyz_3;
							}
						}
						else
						{
							flag2 = true;
							intersectionPoint = xyz_2;
						}
					}
					else
					{
						flag2 = true;
						intersectionPoint = xyz_;
					}
				}
				if (flag | flag2)
				{
					WaterTankCornerType cornerType = (flag ? WaterTankCornerType.VG1_CornerL : WaterTankCornerType.VG2_Tee);
					WaterTankIntersectionNode item = new WaterTankIntersectionNode
					{
						NodeId = waterTankWallItem.Mark + "-" + waterTankWallItem2.Mark,
						CornerType = cornerType,
						IntersectionPoint = intersectionPoint,
						Wall1 = waterTankWallItem,
						Wall2 = waterTankWallItem2,
						IsEnabled = true,
						HasCorner1 = true,
						HasCorner2 = true,
						HasCorner3 = true,
						HasCorner4 = true
					};
					waterTankWallItem.CornerNodes.Add(item);
					waterTankWallItem2.CornerNodes.Add(item);
				}
			}
		}
		if (list_0.Count <= 0)
		{
			return;
		}
		XYZ xYZ6 = new XYZ(list_0.Average((WaterTankWallItem w) => (w.StartPoint.X + w.EndPoint.X) * 0.5), list_0.Average((WaterTankWallItem w) => (w.StartPoint.Y + w.EndPoint.Y) * 0.5), 0.0);
		foreach (WaterTankWallItem item2 in list_0)
		{
			if (item2.StartPoint != null && item2.EndPoint != null)
			{
				XYZ xYZ7 = new XYZ(item2.StartPoint.X, item2.StartPoint.Y, 0.0);
				XYZ xYZ8 = new XYZ(item2.EndPoint.X, item2.EndPoint.Y, 0.0);
				XYZ source2 = (xYZ8 - xYZ7).Normalize();
				XYZ xYZ9 = XYZ.BasisZ.CrossProduct(source2).Normalize();
				XYZ xYZ10 = (xYZ7 + xYZ8) * 0.5;
				XYZ source3 = xYZ6 - xYZ10;
				XYZ xYZ11 = ((xYZ9.DotProduct(source3) < 0.0) ? (-xYZ9) : xYZ9);
				XYZ xYZ12 = -xYZ11;
				double num6 = ((item2.Thickness <= 0.0) ? 250.0 : item2.Thickness).UkxndTOb2wG() * 0.5 + 1.2;
				_ = xYZ10 + xYZ11 * num6;
				XYZ xyz_5 = xYZ10 + xYZ12 * num6;
				item2.HasHaunchSide1 = true;
				bool hasHaunchSide = YahCuS1DMfs(xYZ10 + xYZ12 * 0.1, xYZ12, list_0, item2);
				bool hasHaunchSide2 = B18Cu5gClWQ(xyz_5, list_1);
				if (list_1 == null || !list_1.Any())
				{
					item2.HasHaunchSide2 = hasHaunchSide;
				}
				else
				{
					item2.HasHaunchSide2 = hasHaunchSide2;
				}
			}
		}
	}

	private static bool YahCuS1DMfs(XYZ xyz_0, XYZ xyz_1, List<WaterTankWallItem> list_0, object object_1)
	{
		double num = 500.0;
		XYZ xyz_2 = xyz_0 + xyz_1 * num;
		foreach (WaterTankWallItem item in list_0)
		{
			if (item != object_1 && item.StartPoint != null && item.EndPoint != null)
			{
				XYZ xyz_3 = new XYZ(item.StartPoint.X, item.StartPoint.Y, 0.0);
				XYZ xyz_4 = new XYZ(item.EndPoint.X, item.EndPoint.Y, 0.0);
				if (zBsCuWkQ7xy(xyz_0, xyz_2, xyz_3, xyz_4))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool zBsCuWkQ7xy(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3)
	{
		double num = qe7Cu8QI4rU(xyz_1 - xyz_0, xyz_2 - xyz_0);
		double num2 = qe7Cu8QI4rU(xyz_1 - xyz_0, xyz_3 - xyz_0);
		double num3 = qe7Cu8QI4rU(xyz_3 - xyz_2, xyz_0 - xyz_2);
		double num4 = qe7Cu8QI4rU(xyz_3 - xyz_2, xyz_1 - xyz_2);
		if (((num <= 0.0001 || num2 >= -0.0001) && (num >= -0.0001 || !(num2 > 0.0001))) || ((num3 <= 0.0001 || !(num4 < -0.0001)) && (!(num3 < -0.0001) || !(num4 > 0.0001))))
		{
			return false;
		}
		return true;
	}

	private static double qe7Cu8QI4rU(XYZ xyz_0, XYZ xyz_1)
	{
		return xyz_0.X * xyz_1.Y - xyz_0.Y * xyz_1.X;
	}

	private static bool B18Cu5gClWQ(XYZ xyz_0, List<Element> list_0)
	{
		if (list_0 == null || !list_0.Any())
		{
			return false;
		}
		foreach (Element item in list_0)
		{
			BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null && xyz_0.X >= boundingBoxXYZ.Min.X - 0.1 && xyz_0.X <= boundingBoxXYZ.Max.X + 0.1 && xyz_0.Y >= boundingBoxXYZ.Min.Y - 0.1 && !(xyz_0.Y > boundingBoxXYZ.Max.Y + 0.1))
			{
				return true;
			}
		}
		return false;
	}

	private static double ltnCuuKqEEW(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, out XYZ xyz_3)
	{
		XYZ xYZ = xyz_2 - xyz_1;
		double num = xYZ.DotProduct(xYZ);
		if (num >= 1E-06)
		{
			double val = (xyz_0 - xyz_1).DotProduct(xYZ) / num;
			val = Math.Max(0.0, Math.Min(1.0, val));
			xyz_3 = xyz_1 + val * xYZ;
			return xyz_0.DistanceTo(xyz_3);
		}
		xyz_3 = xyz_1;
		return xyz_0.DistanceTo(xyz_1);
	}

	private static double XmuCu1mg1AW(Document document_0, Element element_0)
	{
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.WALL_BASE_CONSTRAINT);
		Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.WALL_BASE_OFFSET);
		double num = 0.0;
		if (parameter != null && parameter.AsElementId() != ElementId.InvalidElementId && document_0.GetElement(parameter.AsElementId()) is Level level)
		{
			num = level.Elevation;
		}
		if (parameter2 != null)
		{
			num += parameter2.AsDouble();
		}
		return num;
	}

	private static double LxACu7ASAUH(Document document_0, Element element_0)
	{
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM);
		if (parameter == null || !(parameter.AsDouble() > 0.0))
		{
			Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.WALL_HEIGHT_TYPE);
			Parameter parameter3 = element_0.get_Parameter(BuiltInParameter.WALL_TOP_OFFSET);
			double num = XmuCu1mg1AW(document_0, element_0);
			if (parameter2 != null && parameter2.AsElementId() != ElementId.InvalidElementId && document_0.GetElement(parameter2.AsElementId()) is Level level)
			{
				num = level.Elevation;
			}
			if (parameter3 != null)
			{
				num += parameter3.AsDouble();
			}
			return num;
		}
		return XmuCu1mg1AW(document_0, element_0) + parameter.AsDouble();
	}

	internal static bool F25vrRwYv7DVYGLMNgpW()
	{
		return nXYmedwYbFYiQm4EV4Uk == null;
	}
}
