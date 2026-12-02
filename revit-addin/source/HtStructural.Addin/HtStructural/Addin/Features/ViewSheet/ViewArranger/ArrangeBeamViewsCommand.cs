using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.ViewSheet.ViewArranger;

[Transaction(TransactionMode.Manual)]
public class ArrangeBeamViewsCommand : IExternalCommand
{
	internal static object R7boPMwr1oaPtiV7Htna;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		try
		{
			ArrangeBeamViewsHandler arrangeBeamViewsHandler = new ArrangeBeamViewsHandler();
			ExternalEvent externalEvent_ = ExternalEvent.Create(arrangeBeamViewsHandler);
			ArrangeBeamViewsWindow arrangeBeamViewsWindow = (arrangeBeamViewsHandler.Window = new ArrangeBeamViewsWindow(application, externalEvent_, arrangeBeamViewsHandler));
			arrangeBeamViewsWindow.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool FCEv7Mwr7m7EO2EuQ8IV()
	{
		return R7boPMwr1oaPtiV7Htna == null;
	}
}
