using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarVolume;

[Transaction(TransactionMode.Manual)]
public class RebarVolumeCommand : IExternalCommand
{
	internal static object tT6nTLQlFgQOIArmntfp;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		RebarVolumeViewModel yDHEmpeUE3madoCmDXeq_ = new RebarVolumeViewModel();
		if (new RebarVolumeWindow(yDHEmpeUE3madoCmDXeq_).ShowDialog() == true)
		{
			new RebarVolumeCalculator(externalCommandData_0.Application.ActiveUIDocument.Document, yDHEmpeUE3madoCmDXeq_).BrXeUgh6eDo();
		}
		return Result.Succeeded;
	}

	internal static bool trLd3AQlYZZhOU5ALZoL()
	{
		return tT6nTLQlFgQOIArmntfp == null;
	}
}
