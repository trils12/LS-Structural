using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.ViewSheet.Sheet.ExportSheetsToCad;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "ExportSheetsToCad", Text = "Xuất Sheets ra AutoCAD", Tooltip = "Gộp nhiều sheet bản vẽ và xuất thành 1 file AutoCAD (DWG)", Panel = "Tiện Ích", Order = 20)]
[Transaction(TransactionMode.Manual)]
public class ExportSheetsToCadCommand : IExternalCommand
{
	private static object z2qWNewJnHlaDpjulg6I;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			if (activeUIDocument == null)
			{
				string_0 = Strings.Common_Msg_NoDocOpen;
				return Result.Cancelled;
			}
			ExportSheetsToCadWindow exportSheetsToCadWindow = new ExportSheetsToCadWindow(activeUIDocument.Document);
			exportSheetsToCadWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
			exportSheetsToCadWindow.ShowDialog();
			return Result.Succeeded;
		}
		return Result.Cancelled;
	}

	internal static bool tr54oowJsphVKDof4Upi()
	{
		return z2qWNewJnHlaDpjulg6I == null;
	}
}
