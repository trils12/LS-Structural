using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongCoc;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "McnMongCocDetail", Text = "MCN Móng Cọc", Tooltip = "Tự động ghi chú mặt cắt ngang móng cọc: DIM, Cao độ, Tag thép, Nét ngắt, 2D Cọc", Panel = "Detail", Order = 45)]
public class McnMongCocCommand : IExternalCommand
{
	private static object IJK56CQnfLFpOreKmW2u;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			McnMongCocWindow mcnMongCocWindow2 = new McnMongCocWindow(new McnMongCocViewModel(externalCommandData_0.Application.ActiveUIDocument));
			new WindowInteropHelper(mcnMongCocWindow2).Owner = Process.GetCurrentProcess().MainWindowHandle;
			mcnMongCocWindow2.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool N9fx01QnI60V7DelqZZf()
	{
		return IJK56CQnfLFpOreKmW2u == null;
	}
}
