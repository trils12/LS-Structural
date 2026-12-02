using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "CmdPalette", Text = "Command\nPalette", Tooltip = "Mở bảng lệnh Dockable Pane")]
public class CommandPaletteCommand : IExternalCommand
{
	internal static object iDhMEwwuZDQXOFEvpYqR;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		DockablePaneId commandPalettePaneId = ExternalApp.CommandPalettePaneId;
		DockablePane dockablePane = externalCommandData_0.Application.GetDockablePane(commandPalettePaneId);
		if (dockablePane != null)
		{
			if (dockablePane.IsShown())
			{
				dockablePane.Hide();
			}
			else
			{
				dockablePane.Show();
			}
		}
		return Result.Succeeded;
	}

	internal static bool R6Kok8wuP0ypshfGxW6y()
	{
		return iDhMEwwuZDQXOFEvpYqR == null;
	}
}
