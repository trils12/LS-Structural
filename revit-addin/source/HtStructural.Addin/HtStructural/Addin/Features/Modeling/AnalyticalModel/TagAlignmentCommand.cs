using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Annotation.Tag.Alignment;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "TagAlignment", Text = "Tag Alignment", Tooltip = "Tạo tag và căn chỉnh vị trí tag cho cấu kiện.", Panel = "Tag", Order = 1)]
public class TagAlignmentCommand : IExternalCommand
{
	private static object xnukhjw3RLAQtdLDTkXE;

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
				TagAlignmentWindow tagAlignmentWindow2 = new TagAlignmentWindow(externalCommandData_0.Application);
				tagAlignmentWindow2.WindowStartupLocation = WindowStartupLocation.CenterScreen;
				new WindowInteropHelper(tagAlignmentWindow2).Owner = Process.GetCurrentProcess().MainWindowHandle;
				tagAlignmentWindow2.Show();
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

	internal static bool Hy56Eqw3JOv1wPyLfInw()
	{
		return xnukhjw3RLAQtdLDTkXE == null;
	}
}
