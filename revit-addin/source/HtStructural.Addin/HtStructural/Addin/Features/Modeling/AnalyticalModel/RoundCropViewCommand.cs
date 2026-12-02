using System;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.ViewSheet.View.RoundCropView;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "RoundCropViewCommand", Text = "Làm tròn Crop View", Tooltip = "Hiệu chỉnh đường bao CropView với góc bo và tùy chỉnh đường nét.", Panel = "View", Order = 16)]
public class RoundCropViewCommand : IExternalCommand
{
	private static object A6pui9wJI22BIeIKKZrL;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			UIApplication application = externalCommandData_0.Application;
			if (application.ActiveUIDocument == null)
			{
				string_0 = Strings.Common_Msg_NoDocOpen;
				return Result.Cancelled;
			}
			return (new RoundCropViewWindow(application)
			{
				WindowStartupLocation = WindowStartupLocation.CenterScreen
			}.ShowDialog() != true) ? Result.Cancelled : Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
			return Result.Failed;
		}
	}

	internal static bool jrbo7xwJyMkue6dvmb4J()
	{
		return A6pui9wJI22BIeIKKZrL == null;
	}
}
