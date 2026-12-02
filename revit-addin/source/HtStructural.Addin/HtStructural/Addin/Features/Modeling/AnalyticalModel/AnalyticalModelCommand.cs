using System;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Windows;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.CreateAnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "AnalyticalModel", Text = "Analytical Model", Tooltip = "Chuyen mo hinh vat ly sang so do tinh", Panel = "Analytical Model", Order = 10)]
public class AnalyticalModelCommand : IExternalCommand
{
	internal static object uxEHnewJzWVFkBNDjNqs;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			UIDocument uIDocument = externalCommandData_0?.Application?.ActiveUIDocument;
			if (uIDocument != null)
			{
				AnalyticalPreviewWindow analyticalPreviewWindow2 = new AnalyticalPreviewWindow(uIDocument);
				analyticalPreviewWindow2.WindowStartupLocation = WindowStartupLocation.CenterScreen;
				new WindowInteropHelper(analyticalPreviewWindow2).Owner = ComponentManager.ApplicationWindow;
				analyticalPreviewWindow2.Show();
				return Result.Succeeded;
			}
			string_0 = Strings.Common_Msg_NoDocOpen;
			return Result.Cancelled;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool rEq7jJwDV5ZOG2UMPVGO()
	{
		return uxEHnewJzWVFkBNDjNqs == null;
	}
}
