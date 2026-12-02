using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportRobot;

namespace HtStructural.Addin.Commands;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "ExportRobot", Text = "Xuất Robot", Tooltip = "Xuat mo hinh so do tinh sang Autodesk Robot Structural Analysis qua API", Panel = "Analytical Model", Order = 21)]
public class ExportRobotCommand : IExternalCommand
{
	internal static object MicQgmwDeYVHtZF6Ck3r;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			UIDocument uIDocument = externalCommandData_0?.Application?.ActiveUIDocument;
			if (uIDocument == null)
			{
				string_0 = "Chưa mở tài liệu nào.";
				return Result.Cancelled;
			}
			ExportRobotWindow exportRobotWindow2 = new ExportRobotWindow(uIDocument);
			exportRobotWindow2.WindowStartupLocation = WindowStartupLocation.CenterScreen;
			new WindowInteropHelper(exportRobotWindow2).Owner = Process.GetCurrentProcess().MainWindowHandle;
			exportRobotWindow2.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool NqJBvswDl5kTxRpvpi61()
	{
		return MicQgmwDeYVHtZF6Ck3r == null;
	}
}
