using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Management.Downgrade;

[Transaction(TransactionMode.Manual)]
public class RevitDowngradeCommand : IExternalCommand
{
	private static RevitDowngradeWindow ySJLNDFrVHG;

	private static object G6JhGswIUYeiQWeDNb2V;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		if (ySJLNDFrVHG == null || !ySJLNDFrVHG.IsLoaded)
		{
			RevitDowngradeHandler revitDowngradeHandler2 = new RevitDowngradeHandler();
			ExternalEvent externalEvent_ = ExternalEvent.Create(revitDowngradeHandler2);
			ySJLNDFrVHG = new RevitDowngradeWindow(new RevitDowngradeViewModel(application, revitDowngradeHandler2, externalEvent_));
			ySJLNDFrVHG.Show();
			return Result.Succeeded;
		}
		ySJLNDFrVHG.Activate();
		return Result.Succeeded;
	}

	internal static bool RHC3ySwILkAUYjYNp2FI()
	{
		return G6JhGswIUYeiQWeDNb2V == null;
	}
}
