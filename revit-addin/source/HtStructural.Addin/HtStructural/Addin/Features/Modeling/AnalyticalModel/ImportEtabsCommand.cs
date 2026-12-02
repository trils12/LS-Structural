using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.ExportModelEtabs;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "ImportEtabs", Text = "Nhập ETABS", Tooltip = "Nhap mo hinh tu ETABS dang chay vao Revit (Grid, Level, Cot, Dam, Vach, San)", Panel = "Analytical Model", Order = 21)]
public class ImportEtabsCommand : IExternalCommand
{
	internal static object bSF5OawDsJaZv7TQ5D8A;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			CsiApiAssemblyResolver.Dq7MaVQPbYH();
			UIDocument uIDocument = externalCommandData_0?.Application?.ActiveUIDocument;
			if (uIDocument == null)
			{
				string_0 = "No active document.";
				return Result.Cancelled;
			}
			ImportEtabsWindow importEtabsWindow = new ImportEtabsWindow(uIDocument);
			importEtabsWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
			new WindowInteropHelper(importEtabsWindow).Owner = Process.GetCurrentProcess().MainWindowHandle;
			importEtabsWindow.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool CxxjpUwDHCRUKi6kZkB3()
	{
		return bSF5OawDsJaZv7TQ5D8A == null;
	}
}
