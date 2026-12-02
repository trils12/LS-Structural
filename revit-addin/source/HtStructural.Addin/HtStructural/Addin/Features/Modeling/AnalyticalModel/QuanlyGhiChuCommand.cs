using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Management.QuanlyGhiChu;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "QuanlyGhiChuCommand", Text = "Ghi chú\nTeam", Tooltip = "Chụp vùng màn hình, ghi chú phối hợp và xuất HTML", Panel = "Tag & Văn Bản", Order = 5)]
[Transaction(TransactionMode.Manual)]
public sealed class QuanlyGhiChuCommand : IExternalCommand
{
	private static object WZC9q5wyLL2iepOVVpti;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		WindowOwnerHelper.XIAnpcgOwgV(new QuanlyGhiChuWindow(externalCommandData_0.Application)
		{
			WindowStartupLocation = WindowStartupLocation.CenterScreen
		}, externalCommandData_0.Application);
		return Result.Succeeded;
	}

	internal static bool Dkin9PwyCRiLXldFkPlG()
	{
		return WZC9q5wyLL2iepOVVpti == null;
	}
}
