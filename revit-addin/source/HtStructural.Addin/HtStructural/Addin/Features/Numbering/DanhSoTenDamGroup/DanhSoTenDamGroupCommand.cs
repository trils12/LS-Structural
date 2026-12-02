using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Numbering.DanhSoTenDamGroup;

[Transaction(TransactionMode.Manual)]
public class DanhSoTenDamGroupCommand : IExternalCommand
{
	private static object EWr8pewB1E8GTLklUpJb;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
		Document lLjPsusSb6J = activeUIDocument.Document;
		try
		{
			ICollection<ElementId> elementIds = activeUIDocument.Selection.GetElementIds();
			List<FamilyInstance> list = new List<FamilyInstance>();
			if (elementIds.Count > 0)
			{
				list = (from x in elementIds.Select((ElementId id) => lLjPsusSb6J.GetElement(id)).OfType<FamilyInstance>()
					where x.Category != null && x.Category.Id.bqynAg4Pog4() == -2001320
					select x).ToList();
			}
			if (list.Count == 0)
			{
				try
				{
					IList<Reference> list2 = activeUIDocument.Selection.PickObjects(ObjectType.Element, new BeamSelectionFilter(), "Quét chọn dầm trên mặt bằng để đánh số");
					if (list2 != null && list2.Count > 0)
					{
						list = list2.Select((Reference r) => lLjPsusSb6J.GetElement(r)).OfType<FamilyInstance>().ToList();
					}
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					return Result.Cancelled;
				}
			}
			if (list.Count != 0)
			{
				DanhSoTenDamGroupViewModel RJmPsOYcBoa = new DanhSoTenDamGroupViewModel();
				RJmPsOYcBoa.StatusText = $"Đang chọn {list.Count} dầm";
				RJmPsOYcBoa.LlDUXQXqIq5(list);
				DanhSoTenDamGroupService hPUPs7wTBGb = new DanhSoTenDamGroupService(lLjPsusSb6J, list, RJmPsOYcBoa);
				RJmPsOYcBoa.UpdatePreviewAction = () =>
				{
					List<DamMarkPreviewItem> list3 = hPUPs7wTBGb.eK6UXncsNpq();
					RJmPsOYcBoa.PreviewBeams.Clear();
					foreach (DamMarkPreviewItem item in list3)
					{
						RJmPsOYcBoa.PreviewBeams.Add(item);
					}
				};
				RJmPsOYcBoa.UpdatePreviewAction();
				new DanhSoTenDamGroupWindow(RJmPsOYcBoa).ShowDialog();
				if (RJmPsOYcBoa.IsApplied)
				{
					hPUPs7wTBGb.jXcUXsDXe2h(RJmPsOYcBoa.PreviewBeams);
					TaskDialog.Show("Hoàn thành", $"Đã đánh số thành công {list.Count} dầm!");
				}
				return Result.Succeeded;
			}
			TaskDialog.Show("Thông báo", "Không tìm thấy cấu kiện dầm nào trong lựa chọn!");
			return Result.Cancelled;
		}
		catch (Exception ex2)
		{
			LogHelper.dJPnYzDI6v1("Loi xay ra trong lenh DanhSoTenDamGroupCommand", ex2);
			string_0 = ex2.Message;
			return Result.Failed;
		}
	}

	internal static bool p48GcfwB7WWETNflMhHu()
	{
		return EWr8pewB1E8GTLklUpJb == null;
	}
}
