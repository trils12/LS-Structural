using System;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Numbering.DetailNumber;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "DetailNumber", Text = "Detail Number", Tooltip = "Manage and renumber viewport detail numbers on sheet views.", Panel = "Tien Ich", Order = 20)]
public class DetailNumberCommand : IExternalCommand
{
	private static object U0m5ilwJ4ndSAh664pIf;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			if (activeUIDocument == null)
			{
				string_0 = "No active document.";
				return Result.Cancelled;
			}
			if (activeUIDocument.ActiveView is ViewSheet)
			{
				DetailNumberWindow sGppJoAxmanvlFoJxw7 = new DetailNumberWindow(activeUIDocument);
				sGppJoAxmanvlFoJxw7.WindowStartupLocation = WindowStartupLocation.CenterScreen;
				sGppJoAxmanvlFoJxw7.ShowDialog();
				return Result.Succeeded;
			}
			TaskDialog.Show("Notice", "Open a sheet view before running this tool.");
			return Result.Cancelled;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool ADi9j4wJoD9lHaZh7snm()
	{
		return U0m5ilwJ4ndSAh664pIf == null;
	}
}
