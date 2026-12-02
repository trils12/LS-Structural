using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.Beam.FromCad;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "AlignStructuralElements", Text = "Căn chỉnh Dầm/Cột", Tooltip = "Căn chỉnh dầm/cột theo lưới hoặc reference plane")]
[Transaction(TransactionMode.Manual)]
public class AlignStructuralElementsCommand : IExternalCommand
{
	internal static object vESqAbwDjCf5TZjACwyd;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		new AlignStructuralElementsWindow(externalCommandData_0.Application).ShowDialog();
		return Result.Succeeded;
	}

	internal static bool ukLanjwDNypEyGXVOMP6()
	{
		return vESqAbwDjCf5TZjACwyd == null;
	}
}
