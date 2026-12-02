using System;
using System.Diagnostics;
using System.Windows.Forms.Integration;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongDon;

[RibbonCommandAttribute(Name = "McnMongDonDetail", Text = "Bản Vẽ Móng Đơn", Tooltip = "Triển khai Bản vẽ Móng Đơn (Mặt bằng & Mặt cắt 1-1, 2-2, A-A): Chọn móng trên mặt bằng, Bố trí thép 3D, Xuất Revit Sheet, Drafting View & AutoCAD", Panel = "Detail", Order = 45)]
[Transaction(TransactionMode.Manual)]
public class McnMongDonCommand : IExternalCommand
{
	internal static object o5x2eIQVw8kIFQiMMIW2;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			McnMongDonWindow mcnMongDonWindow2 = new McnMongDonWindow(new McnMongDonViewModel(externalCommandData_0.Application.ActiveUIDocument));
			new WindowInteropHelper(mcnMongDonWindow2).Owner = Process.GetCurrentProcess().MainWindowHandle;
			ElementHost.EnableModelessKeyboardInterop(mcnMongDonWindow2);
			mcnMongDonWindow2.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool hbO9mbQVQBKTMTqKUjI7()
	{
		return o5x2eIQVw8kIFQiMMIW2 == null;
	}
}
