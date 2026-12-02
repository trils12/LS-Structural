using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
public class TinhMongDonCommand : IExternalCommand
{
	private static object rVPsnh6VZIWRUfpU6StS;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		Document document = application.ActiveUIDocument.Document;
		RevitMongDonHandler revitMongDonHandler = new RevitMongDonHandler();
		ExternalEvent externalEvent_ = ExternalEvent.Create(revitMongDonHandler);
		TinhMongDonWindow eFrtXv95TH4l0KKIlfa7 = new TinhMongDonWindow(new TinhMongDonViewModel(document, revitMongDonHandler, externalEvent_));
		WindowOwnerHelper.SetRevitOwner(eFrtXv95TH4l0KKIlfa7, application);
		eFrtXv95TH4l0KKIlfa7.Show();
		return Result.Succeeded;
	}

	internal static bool eFbUiA6VPmiwHH678uw4()
	{
		return rVPsnh6VZIWRUfpU6StS == null;
	}
}
