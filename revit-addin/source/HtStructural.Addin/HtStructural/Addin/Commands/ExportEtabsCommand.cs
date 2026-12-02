using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;

namespace HtStructural.Addin.Commands;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "ExportEtabs", Text = "Xuất ETABS", Tooltip = "Xuat mo hinh so do tinh sang ETABS v22 qua API", Panel = "Analytical Model", Order = 20)]
public class ExportEtabsCommand : IExternalCommand
{
	private static object fNithmwDL9UVI1TqJW0T;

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
			ExportEtabsWindow uOOKMpjvjEK0hRKkhEU5 = new ExportEtabsWindow(uIDocument);
			uOOKMpjvjEK0hRKkhEU5.WindowStartupLocation = WindowStartupLocation.CenterScreen;
			new WindowInteropHelper(uOOKMpjvjEK0hRKkhEU5).Owner = Process.GetCurrentProcess().MainWindowHandle;
			uOOKMpjvjEK0hRKkhEU5.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool aX5DKNwDC2UhvJfLWNAY()
	{
		return fNithmwDL9UVI1TqJW0T == null;
	}
}
