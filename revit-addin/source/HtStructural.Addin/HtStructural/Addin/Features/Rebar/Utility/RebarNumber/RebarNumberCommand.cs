using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarNumber;

[Transaction(TransactionMode.Manual)]
public class RebarNumberCommand : IExternalCommand
{
	private static RebarNumberWindow tXUeLCnuf9i;

	private static object tNcnU6QMCssrHK9LBPWv;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		if (tXUeLCnuf9i == null || !tXUeLCnuf9i.IsLoaded)
		{
			RebarNumberEventHandler rebarNumberEventHandler = new RebarNumberEventHandler();
			ExternalEvent externalEvent_ = ExternalEvent.Create(rebarNumberEventHandler);
			tXUeLCnuf9i = new RebarNumberWindow(new RebarNumberViewModel(application, rebarNumberEventHandler, externalEvent_));
			tXUeLCnuf9i.Show();
			return Result.Succeeded;
		}
		tXUeLCnuf9i.Activate();
		return Result.Succeeded;
	}

	internal static bool sVRf5xQMivd160ECBfVw()
	{
		return tNcnU6QMCssrHK9LBPWv == null;
	}
}
