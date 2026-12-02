using System;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.ViewSheet.View.MoveCropView;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

[RibbonCommandAttribute(Name = "MoveCropView", Text = "Di chuyển Crop View", Tooltip = "Di chuyển hoặc offset crop region cho các view trên sheet.", Panel = "View", Order = 42)]
[Transaction(TransactionMode.Manual)]
public class MoveCropViewCommand : IExternalCommand
{
	internal static object vRqosXwJ61x60Gubgh0Y;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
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
					MoveCropViewWindow moveCropViewWindow = new MoveCropViewWindow(externalCommandData_0.Application);
					moveCropViewWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
					moveCropViewWindow.ShowDialog();
					return Result.Succeeded;
				}
				TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseOpenSheet);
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

	internal static bool RJYM7RwJr51J4xmAIE29()
	{
		return vRqosXwJ61x60Gubgh0Y == null;
	}
}
