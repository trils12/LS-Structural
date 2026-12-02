using System;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.ViewSheet.View.ViewCopy;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "ViewCopy", Text = "Sao chép View", Tooltip = "Sao chép nhiều view cùng lúc với các tùy chọn duplicate.", Panel = "View", Order = 40)]
public class ViewCopyCommand : IExternalCommand
{
	internal static object pFkxwawJOR65G5PJaTs0;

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
				ViewCopyWindow viewCopyWindow2 = new ViewCopyWindow(externalCommandData_0.Application);
				viewCopyWindow2.WindowStartupLocation = WindowStartupLocation.CenterScreen;
				viewCopyWindow2.ShowDialog();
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

	internal static bool bCmNn4wJqF9WQqmgtKZl()
	{
		return pFkxwawJOR65G5PJaTs0 == null;
	}
}
