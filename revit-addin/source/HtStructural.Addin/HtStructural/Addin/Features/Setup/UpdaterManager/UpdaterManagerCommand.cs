using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Setup.UpdaterManager;

[Transaction(TransactionMode.Manual)]
public class UpdaterManagerCommand : IExternalCommand
{
	private static object yAWLa0MNTXX;

	private static object gFeTkqw7GcTNW2cTVqHH;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			UIApplication application = externalCommandData_0.Application;
			Document document_ = application.ActiveUIDocument?.Document;
			new UpdaterManagerWindow(new UpdaterManagerViewModel(application, document_)).ShowDialog();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool A5hFHRw7htQjxCXJBoNH()
	{
		return gFeTkqw7GcTNW2cTVqHH == null;
	}
}
