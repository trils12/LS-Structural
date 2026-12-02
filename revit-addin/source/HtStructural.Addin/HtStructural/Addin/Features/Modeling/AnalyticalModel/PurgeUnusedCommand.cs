using System;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Parameter.PurgeUnused;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "PurgeUnused", Text = "Xoá đối tượng rác", Tooltip = "Xoá các đối tượng không được sử dụng trong dự án Revit", Panel = "Parameter", Order = 90)]
public class PurgeUnusedCommand : IExternalCommand
{
	internal static object v9ZfURwZuD35S32S8xF3;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			if (activeUIDocument != null && activeUIDocument.Document != null)
			{
				PurgeUnusedWindow purgeUnusedWindow = new PurgeUnusedWindow(externalCommandData_0.Application);
				purgeUnusedWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
				purgeUnusedWindow.ShowDialog();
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

	internal static bool itgJ8YwZ1k3sf84hw7fK()
	{
		return v9ZfURwZuD35S32S8xF3 == null;
	}
}
