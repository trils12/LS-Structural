using System;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.ViewSheet.View.CreatePlanViewsFromLevel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "CreatePlanViewsFromLevel", Text = "Tạo Plan View", Tooltip = "Tạo hàng loạt Plan Views theo Level với cấu hình mẫu.", Panel = "Detail", Order = 20)]
[Transaction(TransactionMode.Manual)]
public class CreatePlanViewsFromLevelCommand : IExternalCommand
{
	private static object TctyNewJv48WoOyo9Bwv;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				if (externalCommandData_0.Application.ActiveUIDocument == null)
				{
					string_0 = "No active document.";
					return Result.Cancelled;
				}
				CreatePlanViewsFromLevelWindow createPlanViewsFromLevelWindow = new CreatePlanViewsFromLevelWindow(externalCommandData_0.Application);
				createPlanViewsFromLevelWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
				createPlanViewsFromLevelWindow.Show();
				return Result.Succeeded;
			}
			catch (Exception ex)
			{
				string_0 = ex.Message;
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	internal static bool O3Sfr6wJBZbnesZWDrHU()
	{
		return TctyNewJv48WoOyo9Bwv == null;
	}
}
