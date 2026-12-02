using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.ViewSheet.FoundationViewArranger;

[Transaction(TransactionMode.Manual)]
public class ArrangeFoundationViewsCommand : IExternalCommand
{
	internal static object X8qD5KwQSyTIyCUgUR5K;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		try
		{
			ArrangeFoundationViewsHandler arrangeFoundationViewsHandler2 = new ArrangeFoundationViewsHandler();
			ExternalEvent externalEvent_ = ExternalEvent.Create(arrangeFoundationViewsHandler2);
			ArrangeFoundationViewsWindow arrangeFoundationViewsWindow2 = (arrangeFoundationViewsHandler2.Window = new ArrangeFoundationViewsWindow(application, externalEvent_, arrangeFoundationViewsHandler2));
			arrangeFoundationViewsWindow2.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool uldmYDwQWPgMs1bh9RsV()
	{
		return X8qD5KwQSyTIyCUgUR5K == null;
	}
}
