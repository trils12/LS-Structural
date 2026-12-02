using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "StairFamilyDesignerCommand", Text = "Thiết kế Cầu thang", Tooltip = "Thiết kế mặt bằng, cấu tạo 3D và tạo Generic Model Family cầu thang", Tab = "LSTool-3D", Panel = "Tạo Mới", Order = 45)]
[Transaction(TransactionMode.Manual)]
public class StairFamilyDesignerCommand : IExternalCommand
{
	internal static object kYJ62drHS9ax4HIfXqSL;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		CsiAssemblyLoader.Initialize();
		if (externalCommandData_0.Application.ActiveUIDocument == null)
		{
			string_0 = "Hay mo Project Revit truoc khi chay tool.";
			return Result.Failed;
		}
		new StairFamilyDesignerWindow(externalCommandData_0.Application).Show();
		return Result.Succeeded;
	}

	internal static bool B0BRPrrHWWjftmUUh18d()
	{
		return kYJ62drHS9ax4HIfXqSL == null;
	}
}
