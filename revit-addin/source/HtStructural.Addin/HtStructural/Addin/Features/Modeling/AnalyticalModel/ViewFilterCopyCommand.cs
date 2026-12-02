using System;
using System.Windows;
using HtStructural.Addin.Features.ViewSheet.View.ViewFilter;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "ViewFilterCopy", Text = "Sao chép bộ lọc View", Tooltip = "Sao chép bộ lọc giữa các view hoặc view template với xem trước.", Panel = "View", Order = 41)]
[Transaction(TransactionMode.Manual)]
public class ViewFilterCopyCommand : IExternalCommand
{
	internal static object gnNt2bwJak2EJmLNMgvv;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				if (externalCommandData_0.Application.ActiveUIDocument != null)
				{
					ViewFilterWindow viewFilterWindow = new ViewFilterWindow(externalCommandData_0.Application);
					viewFilterWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
					viewFilterWindow.ShowDialog();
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

	internal static bool hKETQ1wJKmm0dG0xUM5W()
	{
		return gnNt2bwJak2EJmLNMgvv == null;
	}
}
