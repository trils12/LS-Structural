using System;
using System.Collections.Generic;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Numbering.PileNumber;

[RibbonCommandAttribute(Name = "Đánh Số\nCọc", Text = "Đánh Số Cọc", Tooltip = "Tự động đánh số thứ tự cọc theo nhóm đài móng và trình tự vị trí.")]
[Transaction(TransactionMode.Manual)]
public class PileNumberCommand : IExternalCommand
{
	private static object NrituMwvh0EkYt9Q0Wj6;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
		Document document = activeUIDocument.Document;
		try
		{
			IList<Reference> list = activeUIDocument.Selection.PickObjects(ObjectType.Element, new PileSelectionFilter(), "Quet chon cac dai mong / coc de danh so (Nhan ESC de huy)");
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
			if (list2.Count != 0)
			{
				PileNumberViewModel pileNumberViewModel = new PileNumberViewModel(document, list2);
				if (new PileNumberWindow(pileNumberViewModel).ShowDialog() == true)
				{
					new PileNumberService(document, list2, pileNumberViewModel).AY2Uwaq6ZIv(pileNumberViewModel.Previews);
					TaskDialog.Show("Hoan tat", $"Da danh so thanh cong {pileNumberViewModel.Previews.Count} coc.");
				}
				return Result.Succeeded;
			}
			return Result.Cancelled;
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			return Result.Cancelled;
		}
		catch (Exception ex2)
		{
			TaskDialog.Show("Loi", "Co loi xay ra: " + ex2.Message);
			return Result.Failed;
		}
	}

	internal static bool sA78PjwvwDpG1crY4pQL()
	{
		return NrituMwvh0EkYt9Q0Wj6 == null;
	}
}
