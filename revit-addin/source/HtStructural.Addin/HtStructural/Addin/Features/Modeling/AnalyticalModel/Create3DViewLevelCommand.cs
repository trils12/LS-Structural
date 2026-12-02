using System;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.ViewSheet.View.Create3DViewLevel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "Create3DViewLevel", Text = "Tạo 3D theo Level", Tooltip = "Tạo hàng loạt view 3D theo Level và tùy chọn đặt lên Sheet.", Panel = "Detail", Order = 10)]
[Transaction(TransactionMode.Manual)]
public class Create3DViewLevelCommand : IExternalCommand
{
	internal static object QIpXljwJJYC7ygOQvDAS;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				if (externalCommandData_0.Application.ActiveUIDocument != null)
				{
					Create3DViewLevelWindow create3DViewLevelWindow2 = new Create3DViewLevelWindow(externalCommandData_0.Application);
					create3DViewLevelWindow2.WindowStartupLocation = WindowStartupLocation.CenterScreen;
					create3DViewLevelWindow2.ShowDialog();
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

	internal static bool AUuPITwJD7Zrnl6htni6()
	{
		return QIpXljwJJYC7ygOQvDAS == null;
	}
}
