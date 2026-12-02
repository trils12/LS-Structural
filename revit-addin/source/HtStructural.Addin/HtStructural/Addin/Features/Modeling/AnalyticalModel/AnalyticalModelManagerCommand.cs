using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalModelManager;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "AnalyticalModelManager", Text = "Quản lý Mô hình", Tooltip = "Quan ly, khao sat va chan doan loi mo hinh so do tinh giong nhu ETABS", Panel = "Analytical Model", Order = 25)]
[Transaction(TransactionMode.Manual)]
public class AnalyticalModelManagerCommand : IExternalCommand
{
	internal static object SOAp3LwDBnZg40oXbVUh;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				UIDocument uIDocument = externalCommandData_0?.Application?.ActiveUIDocument;
				if (uIDocument != null)
				{
					AnalyticalModelManagerWindow analyticalModelManagerWindow2 = new AnalyticalModelManagerWindow(uIDocument);
					analyticalModelManagerWindow2.WindowStartupLocation = WindowStartupLocation.CenterScreen;
					new WindowInteropHelper(analyticalModelManagerWindow2).Owner = Process.GetCurrentProcess().MainWindowHandle;
					analyticalModelManagerWindow2.Show();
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

	internal static bool aHr7vGwDGFR1QGbT7quj()
	{
		return SOAp3LwDBnZg40oXbVUh == null;
	}
}
