using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AutoOrthogonalMembers.UI;

[Transaction(TransactionMode.Manual)]
public class AutoOrthogonalMembersCommand : IExternalCommand
{
	private static object kIsPYN676MwrlLU5KJuU;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		Document NsyBa8qBOVT = application.ActiveUIDocument.Document;
		try
		{
			ICollection<ElementId> elementIds = application.ActiveUIDocument.Selection.GetElementIds();
			List<AnalyticalMember> list = new List<AnalyticalMember>();
			if (elementIds.Count > 0)
			{
				list = elementIds.Select((ElementId id) => NsyBa8qBOVT.GetElement(id)).OfType<AnalyticalMember>().ToList();
			}
			if (list.Count == 0)
			{
				try
				{
					list = (from r in application.ActiveUIDocument.Selection.PickObjects(ObjectType.Element, new AnalyticalMemberSelectionFilter(), "Quét chọn các Dầm/Cột (Analytical Member) để căn vuông góc")
						select NsyBa8qBOVT.GetElement(r)).OfType<AnalyticalMember>().ToList();
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					return Result.Cancelled;
				}
			}
			if (list.Count == 0)
			{
				return Result.Cancelled;
			}
			AutoOrthogonalViewModel autoOrthogonalViewModel2 = new AutoOrthogonalViewModel(list, NsyBa8qBOVT);
			if (new AutoOrthogonalWindow(autoOrthogonalViewModel2).ShowDialog() != true)
			{
				return Result.Cancelled;
			}
			List<OrthogonalMemberItem> list2 = autoOrthogonalViewModel2.Members.Where((OrthogonalMemberItem m) => m.IsSelected).ToList();
			if (list2.Count != 0)
			{
				int num = 0;
				using (Transaction transaction = new Transaction(NsyBa8qBOVT, "Căn Vuông Góc Analytical Members"))
				{
					transaction.Start();
					foreach (OrthogonalMemberItem item in list2)
					{
						if (item.Member.GetCurve() is Line line)
						{
							XYZ endPoint = line.GetEndPoint(0);
							XYZ endPoint2 = line.GetEndPoint(1);
							double length = line.Length;
							XYZ xYZ = item.ClosestAxis;
							if (!(line.Direction.DotProduct(xYZ) >= 0.0))
							{
								xYZ = -xYZ;
							}
							XYZ endpoint = endPoint;
							XYZ endpoint2 = endPoint2;
							if (autoOrthogonalViewModel2.SelectedPivotIndex == 0)
							{
								endpoint2 = endPoint + xYZ * length;
							}
							else if (autoOrthogonalViewModel2.SelectedPivotIndex == 1)
							{
								endpoint = endPoint2 - xYZ * length;
							}
							else if (autoOrthogonalViewModel2.SelectedPivotIndex == 2)
							{
								XYZ xYZ2 = (endPoint + endPoint2) / 2.0;
								endpoint = xYZ2 - xYZ * (length / 2.0);
								endpoint2 = xYZ2 + xYZ * (length / 2.0);
							}
							item.Member.SetCurve(Line.CreateBound(endpoint, endpoint2));
							num++;
						}
					}
					transaction.Commit();
				}
				TaskDialog.Show("Thành công", $"Đã nắn thẳng thành công {num} cấu kiện.");
				return Result.Succeeded;
			}
			TaskDialog.Show("Thông báo", "Không có cấu kiện nào được chọn để nắn thẳng.");
			return Result.Cancelled;
		}
		catch (Exception ex2)
		{
			TaskDialog.Show("Lỗi", "Đã xảy ra lỗi: " + ex2.Message);
			return Result.Failed;
		}
	}

	internal static bool z4pZwt67rgExiC8CuM3t()
	{
		return kIsPYN676MwrlLU5KJuU == null;
	}
}
