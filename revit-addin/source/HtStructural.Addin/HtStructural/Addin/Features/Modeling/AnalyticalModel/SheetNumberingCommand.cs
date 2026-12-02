using System;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Numbering.SheetNumbering;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "SheetNumbering", Text = "Sheet List Numbering", Tooltip = "Renumber sheet schedule rows sequentially or per group, including linked models.", Panel = "Tien Ich", Order = 30)]
public class SheetNumberingCommand : IExternalCommand
{
	private static object YlAPRHwJdIjvfgdOCEr6;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			if (activeUIDocument != null)
			{
				if (!(activeUIDocument.ActiveView is ViewSchedule))
				{
					TaskDialog.Show("Notice", "Open a sheet schedule before running Sheet List Numbering.");
					return Result.Cancelled;
				}
				SheetNumberingWindow sheetNumberingWindow2 = new SheetNumberingWindow(externalCommandData_0.Application);
				sheetNumberingWindow2.WindowStartupLocation = WindowStartupLocation.CenterScreen;
				sheetNumberingWindow2.ShowDialog();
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

	internal static bool TJjhx6wJplYYHdPd17NG()
	{
		return YlAPRHwJdIjvfgdOCEr6 == null;
	}
}
