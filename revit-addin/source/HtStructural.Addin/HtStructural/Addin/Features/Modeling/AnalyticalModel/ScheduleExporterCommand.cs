using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Estimation.Excel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "ScheduleExporter", Text = "Xuất TK ra Excel", Tooltip = "Xuất các bảng thống kê Revit sang Excel với các tùy chọn định dạng.", Panel = "Tiện Ích", Order = 50)]
public class ScheduleExporterCommand : IExternalCommand
{
	internal static object lE6ekRw3XsXlt0WGaQmx;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				if (externalCommandData_0.Application.ActiveUIDocument != null)
				{
					new ScheduleExporterWindow(externalCommandData_0.Application).ShowDialog();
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

	internal static bool WPill9w301ZL93ldAiE0()
	{
		return lE6ekRw3XsXlt0WGaQmx == null;
	}
}
