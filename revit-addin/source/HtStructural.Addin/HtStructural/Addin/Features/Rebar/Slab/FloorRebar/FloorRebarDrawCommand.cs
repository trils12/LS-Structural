using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Slab.FloorRebar;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "Vẽ Thép\nTheo Mặt", Text = "Vẽ Thép\nTheo Mặt", Tooltip = "Vẽ thép thủ công bằng 4 điểm cho sàn ngang, vách đứng và sàn nghiêng.")]
public class FloorRebarDrawCommand : IExternalCommand
{
	private static object wIkpqtQiSl94MRBaX0KC;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
		FloorRebarWindow floorRebarWindow = new FloorRebarWindow();
		FloorRebarViewModel dataContext = new FloorRebarViewModel(activeUIDocument, floorRebarWindow);
		floorRebarWindow.DataContext = dataContext;
		WindowOwnerHelper.SetRevitOwner(floorRebarWindow, externalCommandData_0.Application);
		floorRebarWindow.Show();
		return Result.Succeeded;
	}

	internal static bool zIpLeIQiWGOr22OL3Tcb()
	{
		return wIkpqtQiSl94MRBaX0KC == null;
	}
}
