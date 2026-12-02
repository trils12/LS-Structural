using System;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Estimation.Excel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "ElementToExcel", Text = "Element To Excel Excel", Tooltip = "Export parameter data to Excel or import updates back into Revit.", Panel = "Tien Ich", Order = 40)]
public class ElementToExcelCommand : IExternalCommand
{
	internal static object umiKYvw3QsjFEnXExV1y;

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
				ElementToExcelWindow elementToExcelWindow = new ElementToExcelWindow(externalCommandData_0.Application);
				elementToExcelWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
				new WindowInteropHelper(elementToExcelWindow).Owner = externalCommandData_0.Application.MainWindowHandle;
				elementToExcelWindow.Show();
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

	internal static bool sm6nNCw36UEJaDdijFJd()
	{
		return umiKYvw3QsjFEnXExV1y == null;
	}
}
