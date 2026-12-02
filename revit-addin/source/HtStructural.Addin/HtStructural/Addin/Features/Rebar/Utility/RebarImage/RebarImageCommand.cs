using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarImage;

[Transaction(TransactionMode.Manual)]
public class RebarImageCommand : IExternalCommand
{
	private static RebarImageWindow c2deVDH5Mll;

	private static object NG4OKnQeveCZAQYrtwEu;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		if (c2deVDH5Mll == null || !c2deVDH5Mll.IsLoaded)
		{
			RebarImageEventHandler rebarImageEventHandler = new RebarImageEventHandler();
			ExternalEvent externalEvent_ = ExternalEvent.Create(rebarImageEventHandler);
			c2deVDH5Mll = new RebarImageWindow(new RebarImageViewModel(application, rebarImageEventHandler, externalEvent_));
			c2deVDH5Mll.Show();
			return Result.Succeeded;
		}
		c2deVDH5Mll.Activate();
		return Result.Succeeded;
	}

	internal static bool ut16fXQeBxkgKaVo37Ru()
	{
		return NG4OKnQeveCZAQYrtwEu == null;
	}
}
