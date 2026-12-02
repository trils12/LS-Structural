using System;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Windows;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.ViewSheet.View.FloorFilterLegend;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "FloorFilterLegend", Text = "Legend lọc sàn", Tooltip = "Tạo filter mặt sàn và bảng legend với hatch minh họa.", Panel = "View", Order = 43)]
public class FloorFilterLegendCommand : IExternalCommand
{
	private static object LWalIIwJhL1vGubmRTX4;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				if (externalCommandData_0.Application.ActiveUIDocument != null)
				{
					FloorFilterLegendHandler floorFilterLegendHandler = new FloorFilterLegendHandler();
					ExternalEvent externalEvent_ = ExternalEvent.Create(floorFilterLegendHandler);
					FloorFilterLegendWindow floorFilterLegendWindow2 = new FloorFilterLegendWindow(externalCommandData_0.Application, externalEvent_, floorFilterLegendHandler);
					floorFilterLegendWindow2.WindowStartupLocation = WindowStartupLocation.CenterScreen;
					new WindowInteropHelper(floorFilterLegendWindow2).Owner = ComponentManager.ApplicationWindow;
					floorFilterLegendWindow2.Show();
					return Result.Succeeded;
				}
				string_0 = "No active document.";
				return Result.Cancelled;
			}
			catch (Exception ex)
			{
				string_0 = ex.Message;
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	internal static bool KqK7ZbwJwvi6g68tamZv()
	{
		return LWalIIwJhL1vGubmRTX4 == null;
	}
}
