using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.UI;

[Transaction(TransactionMode.Manual)]
public class AlignAnalyticalPanelsCommand : IExternalCommand
{
	internal static object n7YFYf61tLrFr799tGBP;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		Document PyQBaZGRQYM = application.ActiveUIDocument.Document;
		ICollection<ElementId> elementIds = application.ActiveUIDocument.Selection.GetElementIds();
		if (elementIds.Count == 0)
		{
			TaskDialog.Show("Lỗi", "Vui lòng chọn ít nhất một Analytical Panel (Sàn/Vách) trước khi chạy lệnh.");
			return Result.Cancelled;
		}
		List<AnalyticalPanel> list = elementIds.Select((ElementId id) => PyQBaZGRQYM.GetElement(id)).OfType<AnalyticalPanel>().ToList();
		if (list.Count != 0)
		{
			ToleranceInputDialog toleranceInputDialog2 = new ToleranceInputDialog("Align Analytical Panels", "Điều chỉnh biên Analytical Panel (Sàn/Vách) đang chọn để bắt điểm (snap) vào Analytical Member (Dầm/Cột) gần nhất.", 500.0);
			if (toleranceInputDialog2.ShowDialog() != true)
			{
				return Result.Cancelled;
			}
			double num = UnitUtils.ConvertToInternalUnits(toleranceInputDialog2.ToleranceMm, UnitTypeId.Millimeters);
			try
			{
				List<AnalyticalMember> list2 = new FilteredElementCollector(PyQBaZGRQYM).OfClass(typeof(AnalyticalMember)).Cast<AnalyticalMember>().ToList();
				List<Line> list3 = new List<Line>();
				foreach (AnalyticalMember item2 in list2)
				{
					if (item2.GetCurve() is Line item)
					{
						list3.Add(item);
					}
				}
				int num2 = 0;
				using (Transaction transaction = new Transaction(PyQBaZGRQYM, "Align Analytical Panels"))
				{
					transaction.Start();
					foreach (AnalyticalPanel item3 in list)
					{
						CurveLoop outerContour = item3.GetOuterContour();
						if (outerContour == null)
						{
							continue;
						}
						List<XYZ> list4 = new List<XYZ>();
						foreach (Curve item4 in outerContour)
						{
							XYZ endPoint = item4.GetEndPoint(0);
							XYZ xYZ = endPoint;
							double num3 = num;
							foreach (Line item5 in list3)
							{
								for (int num4 = 0; num4 < 2; num4++)
								{
									XYZ endPoint2 = item5.GetEndPoint(num4);
									double num5 = endPoint.DistanceTo(endPoint2);
									if (!(num5 >= num3))
									{
										num3 = num5;
										xYZ = endPoint2;
									}
								}
							}
							if (xYZ.IsAlmostEqualTo(endPoint))
							{
								foreach (Line item6 in list3)
								{
									IntersectionResult intersectionResult = item6.Project(endPoint);
									if (intersectionResult != null)
									{
										double distance = intersectionResult.Distance;
										if (distance < num3)
										{
											num3 = distance;
											xYZ = intersectionResult.XYZPoint;
										}
									}
								}
							}
							list4.Add(xYZ);
						}
						List<XYZ> list5 = new List<XYZ>();
						foreach (XYZ item7 in list4)
						{
							if (list5.Count == 0 || !list5.Last().IsAlmostEqualTo(item7))
							{
								list5.Add(item7);
							}
						}
						if (list5.Count > 1 && list5.First().IsAlmostEqualTo(list5.Last()))
						{
							list5.RemoveAt(list5.Count - 1);
						}
						if (list5.Count >= 3)
						{
							List<Curve> list6 = new List<Curve>();
							for (int num6 = 0; num6 < list5.Count; num6++)
							{
								XYZ endpoint = list5[num6];
								XYZ endpoint2 = list5[(num6 + 1) % list5.Count];
								list6.Add(Line.CreateBound(endpoint, endpoint2));
							}
							CurveLoop outerContour2 = CurveLoop.Create(list6);
							item3.SetOuterContour(outerContour2);
							num2++;
						}
					}
					transaction.Commit();
				}
				TaskDialog.Show("Hoàn tất", $"Đã align thành công {num2} Analytical Panels vào các Analytical Members lân cận.");
				return Result.Succeeded;
			}
			catch (Exception ex)
			{
				string_0 = ex.Message;
				return Result.Failed;
			}
		}
		TaskDialog.Show("Lỗi", "Không tìm thấy Analytical Panel nào trong danh sách được chọn.");
		return Result.Cancelled;
	}

	internal static bool ScY9Mw61zjXLl1hOatY9()
	{
		return n7YFYf61tLrFr799tGBP == null;
	}
}
