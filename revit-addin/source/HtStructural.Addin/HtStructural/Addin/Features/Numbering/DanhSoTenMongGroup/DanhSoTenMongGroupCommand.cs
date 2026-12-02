using System;
using System.Collections.Generic;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Numbering.DanhSoTenMongGroup;

[RibbonCommandAttribute(Name = "Danh Số\nTên Móng", Text = "Đánh Số Tên Móng", Tooltip = "Tự động đánh số tên và gom nhóm đài móng/sàn móng.")]
[Transaction(TransactionMode.Manual)]
public class DanhSoTenMongGroupCommand : IExternalCommand
{
	internal static object HPJImWwvAxeM65pLw2mb;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
		Document document = activeUIDocument.Document;
		try
		{
			IList<Reference> list = activeUIDocument.Selection.PickObjects(ObjectType.Element, new MongGroupSelectionFilter(), "Quét chọn các đài móng / sàn móng để đánh số (Nhấn ESC để huỷ)");
			if (list.Count == 0)
			{
				return Result.Cancelled;
			}
			List<Element> list2 = new List<Element>();
			foreach (Reference item in list)
			{
				Element element = document.GetElement(item);
				if (element != null)
				{
					list2.Add(element);
				}
			}
			if (list2.Count == 0)
			{
				return Result.Cancelled;
			}
			DanhSoTenMongGroupViewModel danhSoTenMongGroupViewModel = new DanhSoTenMongGroupViewModel(document, list2);
			if (new DanhSoTenMongGroupWindow(danhSoTenMongGroupViewModel).ShowDialog() == true)
			{
				new DanhSoTenMongGroupService(document, list2, danhSoTenMongGroupViewModel).mDlUwd3S5eB(danhSoTenMongGroupViewModel.Previews);
			}
			return Result.Succeeded;
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			return Result.Cancelled;
		}
		catch (Exception ex2)
		{
			TaskDialog.Show("Lỗi", "Có lỗi xảy ra: " + ex2.Message);
			return Result.Failed;
		}
	}

	internal static bool v4NG4hwvFBsqAlWkigao()
	{
		return HPJImWwvAxeM65pLw2mb == null;
	}
}
