using System;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Management.Family;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "FamilyManager", Text = "Quản lý Family", Tooltip = "Quản lý families sử dụng trong dự án", Panel = "Family", Order = 10)]
public class FamilyManagerCommand : IExternalCommand
{
	internal static object RG4vVIw3Y1nct0u1E5tI;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
				if (activeUIDocument == null || activeUIDocument.Document == null)
				{
					string_0 = "No active document.";
					return Result.Cancelled;
				}
				FamilyManagerWindow familyManagerWindow = new FamilyManagerWindow(externalCommandData_0.Application);
				familyManagerWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
				familyManagerWindow.ShowDialog();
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

	internal static bool PVXx0Ow3dPKd4HOWXcu3()
	{
		return RG4vVIw3Y1nct0u1E5tI == null;
	}
}
