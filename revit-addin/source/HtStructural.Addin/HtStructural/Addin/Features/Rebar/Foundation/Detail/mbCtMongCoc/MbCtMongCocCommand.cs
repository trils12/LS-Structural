using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.mbCtMongCoc;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "MbCtMongCocDetail", Text = "MBCT Móng Cọc", Tooltip = "Tự động ghi chú mặt bằng chi tiết móng cọc: DIM, Tag thép, Bending Detail, 2D Cọc", Order = 46)]
public class MbCtMongCocCommand : IExternalCommand
{
	internal static object UKevkDQHFkZOmtdrRsAy;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			MbCtMongCocWindow mbCtMongCocWindow = new MbCtMongCocWindow(new MbCtMongCocViewModel(externalCommandData_0.Application.ActiveUIDocument));
			new WindowInteropHelper(mbCtMongCocWindow).Owner = Process.GetCurrentProcess().MainWindowHandle;
			mbCtMongCocWindow.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool zDc6r8QHYFtUOa6Srdpg()
	{
		return UKevkDQHFkZOmtdrRsAy == null;
	}
}
