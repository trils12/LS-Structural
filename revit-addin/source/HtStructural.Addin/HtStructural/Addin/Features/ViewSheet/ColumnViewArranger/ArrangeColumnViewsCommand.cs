using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.ViewSheet.ColumnViewArranger;

[Transaction(TransactionMode.Manual)]
public class ArrangeColumnViewsCommand : IExternalCommand
{
	internal static object LZtoGCw6aqNTmrP5aytO;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		try
		{
			ArrangeColumnViewsHandler arrangeColumnViewsHandler2 = new ArrangeColumnViewsHandler();
			ExternalEvent externalEvent_ = ExternalEvent.Create(arrangeColumnViewsHandler2);
			ArrangeColumnViewsWindow arrangeColumnViewsWindow = (arrangeColumnViewsHandler2.Window = new ArrangeColumnViewsWindow(application, externalEvent_, arrangeColumnViewsHandler2));
			arrangeColumnViewsWindow.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool YgQBCKw6KB5Ow0F3O9YO()
	{
		return LZtoGCw6aqNTmrP5aytO == null;
	}
}
