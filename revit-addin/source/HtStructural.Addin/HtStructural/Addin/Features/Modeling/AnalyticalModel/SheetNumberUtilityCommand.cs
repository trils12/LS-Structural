using System;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.ViewSheet.Sheet.SheetNumberUtility;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "SheetNumberUtility", Text = "Sheet Number Utility", Tooltip = "\ufffd?i s? hi?u v\ufffd t\ufffdn sheet h\ufffdng lo?t theo nh\ufffdm v?i xem tru?c tr?c quan.", Panel = "Tien Ich", Order = 32)]
[Transaction(TransactionMode.Manual)]
public class SheetNumberUtilityCommand : IExternalCommand
{
	private static object SZBFIgwJM7nS3SL9ShJn;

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
				SheetNumberUtilityWindow sheetNumberUtilityWindow2 = new SheetNumberUtilityWindow(externalCommandData_0.Application);
				sheetNumberUtilityWindow2.WindowStartupLocation = WindowStartupLocation.CenterScreen;
				sheetNumberUtilityWindow2.ShowDialog();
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

	internal static bool uRf5gewJ98NdcUZIQqbj()
	{
		return SZBFIgwJM7nS3SL9ShJn == null;
	}
}
