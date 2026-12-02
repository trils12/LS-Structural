using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Annotation.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "TextLineSync", Text = "Đồng bộ Text & Line", Tooltip = "Đồng bộ kiểu Text và Line Style giữa các view Drafting/Legend.", Panel = "Tiện Ích", Order = 60)]
[Transaction(TransactionMode.Manual)]
public class TextLineSyncCommand : IExternalCommand
{
	private static object bBMBE8w3Gx6ZrXcjxJM5;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			if (externalCommandData_0.Application.ActiveUIDocument != null)
			{
				new TextLineSyncWindow(externalCommandData_0.Application).ShowDialog();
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

	internal static bool oUvAQjw3hHWbkk4ObhL7()
	{
		return bBMBE8w3Gx6ZrXcjxJM5 == null;
	}
}
