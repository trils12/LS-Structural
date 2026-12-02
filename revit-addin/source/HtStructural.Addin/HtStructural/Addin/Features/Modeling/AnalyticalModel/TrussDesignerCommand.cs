using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.Truss.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "TrussDesignerCommand", Text = "Dàn Thép", Tooltip = "Thiết kế & dựng mô hình Dàn Thép / Kèo Thép TCVN", Panel = "Steel", Order = 30)]
[Regeneration(RegenerationOption.Manual)]
[Transaction(TransactionMode.Manual)]
public class TrussDesignerCommand : IExternalCommand
{
	internal static object CSVhofQhE8qLFPBjAnKM;

	static TrussDesignerCommand()
	{
		CsiAssemblyLoader.Initialize();
	}

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		CsiAssemblyLoader.Initialize();
		return mj8lDMe4XRW(externalCommandData_0, ref string_0, elementSet_0);
	}

	private Result mj8lDMe4XRW(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			UIApplication application = externalCommandData_0.Application;
			UIDocument activeUIDocument = application.ActiveUIDocument;
			if (activeUIDocument == null || activeUIDocument.Document == null)
			{
				string_0 = "Vui lòng mở một dự án Revit trước khi chạy công cụ.";
				return Result.Failed;
			}
			new TrussDesignerWindow(application).Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool rg6dTQQh4NrR23Ged2xW()
	{
		return CSVhofQhE8qLFPBjAnKM == null;
	}
}
