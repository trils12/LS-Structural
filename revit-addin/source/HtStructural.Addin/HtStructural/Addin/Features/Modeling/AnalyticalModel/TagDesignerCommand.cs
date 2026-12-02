using System;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Management.TagDesigner;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "TagDesignerCommand", Text = "Thiết Kế Tag", Tooltip = "Trình thiết kế Family Tag cấu kiện trực quan (Visual Tag Designer)", Panel = "Tag & Văn Bản", Order = 20)]
public class TagDesignerCommand : IExternalCommand
{
	internal static object gRnZDMw3t05gcR3s0t9J;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			if (activeUIDocument == null || activeUIDocument.Document == null)
			{
				string_0 = "No active document.";
				return Result.Cancelled;
			}
			TagDesignerWindow tagDesignerWindow = new TagDesignerWindow(externalCommandData_0.Application);
			tagDesignerWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
			tagDesignerWindow.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool HrGRDiw3zk65ZmWb2Lwg()
	{
		return gRnZDMw3t05gcR3s0t9J == null;
	}
}
