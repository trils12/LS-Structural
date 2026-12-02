using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
public class DeleteDuplicateAnalyticalCommand : IExternalCommand
{
	internal static object A1hEVx67cR458aKLJiM9;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		Document document = externalCommandData_0.Application.ActiveUIDocument.Document;
		try
		{
			int num = 0;
			int num2 = 0;
			List<ElementId> list = new List<ElementId>();
			List<AnalyticalMember> list2 = new FilteredElementCollector(document).OfClass(typeof(AnalyticalMember)).Cast<AnalyticalMember>().ToList();
			List<AnalyticalMember> list3 = new List<AnalyticalMember>();
			foreach (AnalyticalMember item in list2)
			{
				if (!(item.GetCurve() is Line line))
				{
					continue;
				}
				XYZ endPoint = line.GetEndPoint(0);
				XYZ endPoint2 = line.GetEndPoint(1);
				bool flag = false;
				foreach (AnalyticalMember item2 in list3)
				{
					if (item2.StructuralRole == item.StructuralRole && item2.GetCurve() is Line line2)
					{
						XYZ endPoint3 = line2.GetEndPoint(0);
						XYZ endPoint4 = line2.GetEndPoint(1);
						if ((endPoint.IsAlmostEqualTo(endPoint3) && endPoint2.IsAlmostEqualTo(endPoint4)) || (endPoint.IsAlmostEqualTo(endPoint4) && endPoint2.IsAlmostEqualTo(endPoint3)))
						{
							flag = true;
							break;
						}
					}
				}
				if (flag)
				{
					list.Add(item.Id);
					num++;
				}
				else
				{
					list3.Add(item);
				}
			}
			List<AnalyticalPanel> list4 = new FilteredElementCollector(document).OfClass(typeof(AnalyticalPanel)).Cast<AnalyticalPanel>().ToList();
			List<AnalyticalPanel> list5 = new List<AnalyticalPanel>();
			foreach (AnalyticalPanel item3 in list4)
			{
				CurveLoop outerContour = item3.GetOuterContour();
				if (outerContour == null)
				{
					continue;
				}
				List<XYZ> list6 = new List<XYZ>();
				foreach (Curve item4 in outerContour)
				{
					list6.Add(item4.GetEndPoint(0));
				}
				bool flag2 = false;
				foreach (AnalyticalPanel item5 in list5)
				{
					if (item5.StructuralRole != item3.StructuralRole)
					{
						continue;
					}
					CurveLoop outerContour2 = item5.GetOuterContour();
					if (outerContour2 == null)
					{
						continue;
					}
					List<XYZ> list7 = new List<XYZ>();
					foreach (Curve item6 in outerContour2)
					{
						list7.Add(item6.GetEndPoint(0));
					}
					if (list6.Count != list7.Count)
					{
						continue;
					}
					bool flag3 = true;
					foreach (XYZ Cl4Ba6FaaM7 in list6)
					{
						if (!list7.Any((XYZ u) => u.IsAlmostEqualTo(Cl4Ba6FaaM7)))
						{
							flag3 = false;
							break;
						}
					}
					if (flag3)
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					list5.Add(item3);
					continue;
				}
				list.Add(item3.Id);
				num2++;
			}
			if (list.Count > 0)
			{
				using Transaction transaction = new Transaction(document, "Xóa Analytical Models trùng lặp");
				transaction.Start();
				document.Delete(list);
				transaction.Commit();
			}
			TaskDialog.Show("Hoàn tất", $"Đã xóa {num} Analytical Members và {num2} Analytical Panels trùng lặp.");
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool bm00eC67THbPkudRw1LV()
	{
		return A1hEVx67cR458aKLJiM9 == null;
	}
}
