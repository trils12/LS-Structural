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

namespace HtStructural.Addin.Features.Modeling.Foundation.ModelBeTongLot;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
public class ModelBeTongLotCommand : IExternalCommand
{
	private static object YVJZAVQNP9lV2ld8LbhO;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
		Document qCoJCtmPcX0 = activeUIDocument.Document;
		try
		{
			ModelBeTongLotViewModel snSIU8eXobse7DZ0I6s7 = new ModelBeTongLotViewModel(qCoJCtmPcX0, new List<LeanConcreteFootprint>());
			while (true)
			{
				new ModelBeTongLotWindow(snSIU8eXobse7DZ0I6s7).ShowDialog();
				if (!(snSIU8eXobse7DZ0I6s7.ActionRequest == "PickObjects"))
				{
					break;
				}
				snSIU8eXobse7DZ0I6s7.ActionRequest = "";
				try
				{
					SelectionPromptBanner.Show("CHỌN CẤU KIỆN BÊ TÔNG LÓT", "Quét chọn Móng và Dầm để tạo Bê tông lót", "Nhấn ESC hoặc Finish để hoàn tất");
					List<Element> list_ = (from id in (from r in activeUIDocument.Selection.PickObjects(ObjectType.Element, new LeanConcreteHostSelectionFilter(), "Quét chọn Móng và Dầm để tạo Bê tông lót")
							select r.ElementId).ToList()
						select qCoJCtmPcX0.GetElement(id) into e
						where e != null && LTMeXTQcvSa(e)
						select e).ToList();
					snSIU8eXobse7DZ0I6s7.K6JeXYeplfV(list_);
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
				}
				finally
				{
					SelectionPromptBanner.kgo9bEPQU1();
				}
			}
			if (snSIU8eXobse7DZ0I6s7.ActionRequest == "Apply")
			{
				return Result.Succeeded;
			}
			return Result.Cancelled;
		}
		catch (Exception ex2)
		{
			LogHelper.dJPnYzDI6v1("ModelBeTongLotCommand", ex2);
			string_0 = ex2.Message;
			return Result.Failed;
		}
	}

	public static bool LTMeXTQcvSa(Element element_0)
	{
		if (element_0.Category != null)
		{
			int num = element_0.Category.Id.bqynAg4Pog4();
			if (num == -2001300 || num == -2001320)
			{
				return true;
			}
			return num == -2000032;
		}
		return false;
	}

	internal static bool RIPx5NQNRDtuAS9HDYsA()
	{
		return YVJZAVQNP9lV2ld8LbhO == null;
	}
}
