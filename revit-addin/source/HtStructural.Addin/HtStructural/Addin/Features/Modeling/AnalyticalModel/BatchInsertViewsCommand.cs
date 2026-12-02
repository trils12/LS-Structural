using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.ViewSheet.Sheet.BatchInsertViews;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "BatchInsertViews", Text = "Batch Insert", Tooltip = "Chen view mat bang hang loat vao Sheet, tu dong tang so hieu sheet va dong bo toa do tuyet doi.", Panel = "Tien Ich", Order = 95)]
public class BatchInsertViewsCommand : IExternalCommand
{
	private static object Ccsj6BwblqdXxHdjqoZY;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				UIApplication application = externalCommandData_0.Application;
				UIDocument activeUIDocument = application.ActiveUIDocument;
				if (activeUIDocument != null)
				{
					_ = activeUIDocument.Document;
					new BatchInsertViewsWindow(application).Show();
					return Result.Succeeded;
				}
				string_0 = "No active document.";
				return Result.Cancelled;
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				return Result.Cancelled;
			}
			catch (Exception ex2)
			{
				string_0 = ex2.Message;
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	internal static bool SJgfBQwbMMdt4UwcHps5()
	{
		return Ccsj6BwblqdXxHdjqoZY == null;
	}
}
