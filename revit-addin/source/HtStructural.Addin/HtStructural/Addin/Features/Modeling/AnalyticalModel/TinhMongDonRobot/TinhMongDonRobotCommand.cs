using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot;

[Transaction(TransactionMode.Manual)]
public class TinhMongDonRobotCommand : IExternalCommand
{
	internal static object PVFgrqQtqYkmEfPp4MJp;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		Document document = application.ActiveUIDocument.Document;
		TinhMongDonRobotRevitMongDonHandler tinhMongDonRobotRevitMongDonHandler2 = new TinhMongDonRobotRevitMongDonHandler();
		ExternalEvent externalEvent_ = ExternalEvent.Create(tinhMongDonRobotRevitMongDonHandler2);
		TinhMongDonRobotWindow tinhMongDonRobotWindow = new TinhMongDonRobotWindow(new TinhMongDonRobotViewModel(document, tinhMongDonRobotRevitMongDonHandler2, externalEvent_));
		WindowOwnerHelper.SetRevitOwner(tinhMongDonRobotWindow, application);
		tinhMongDonRobotWindow.Show();
		return Result.Succeeded;
	}

	internal static bool wuMXA7QtgobmjvmfIp75()
	{
		return PVFgrqQtqYkmEfPp4MJp == null;
	}
}
