using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Detailing.QuickRebarSchedule;

[Transaction(TransactionMode.Manual)]
public class QuickRebarScheduleCommand : IExternalCommand
{
	internal static object gTrO3ywKDwtPUnWqfggL;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		QuickRebarScheduleHandler quickRebarScheduleHandler = new QuickRebarScheduleHandler();
		ExternalEvent externalEvent_ = ExternalEvent.Create(quickRebarScheduleHandler);
		QuickRebarScheduleWindow quickRebarScheduleWindow = (quickRebarScheduleHandler.Window = new QuickRebarScheduleWindow(externalCommandData_0.Application, quickRebarScheduleHandler, externalEvent_));
		quickRebarScheduleWindow.Show();
		return Result.Succeeded;
	}

	internal static bool VmIKTMwKbyyi2ogZAxbJ()
	{
		return gTrO3ywKDwtPUnWqfggL == null;
	}
}
