using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.ViewSheet.View.SplitBeamView;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "SplitBeamViewCommand", Text = "Chia View Dầm/Cột", Tooltip = "Chia View Dầm hoặc Cột thành nhiều đoạn view con (Dependent).", Panel = "View", Order = 41)]
public class SplitBeamViewCommand : IExternalCommand
{
	private static object QJHGxVwJuH17Ki0Xi5tS;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
				Document document = activeUIDocument.Document;
				View view = document.ActiveView;
				if (view.ViewType == ViewType.DrawingSheet)
				{
					try
					{
						Reference reference = activeUIDocument.Selection.PickObject(ObjectType.Element, "Chọn Viewport chứa dầm cần chia");
						if (!(document.GetElement(reference) is Viewport viewport))
						{
							string_0 = "Đối tượng chọn không phải là Viewport.";
							return Result.Failed;
						}
						view = document.GetElement(viewport.ViewId) as View;
					}
					catch (Autodesk.Revit.Exceptions.OperationCanceledException)
					{
						return Result.Cancelled;
					}
				}
				if (view != null && (view.ViewType == ViewType.Section || view.ViewType == ViewType.Elevation || view.ViewType == ViewType.Detail))
				{
					new SplitBeamViewWindow(document, view).ShowDialog();
					return Result.Succeeded;
				}
				string_0 = "Vui lòng chạy tool trên View mặt cắt, View chi tiết dầm, hoặc chọn Viewport từ Sheet.";
				return Result.Failed;
			}
			catch (Exception ex2)
			{
				string_0 = ex2.Message;
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	internal static bool g4hfx8wJ1TwpQJ39yb9G()
	{
		return QJHGxVwJuH17Ki0Xi5tS == null;
	}
}
