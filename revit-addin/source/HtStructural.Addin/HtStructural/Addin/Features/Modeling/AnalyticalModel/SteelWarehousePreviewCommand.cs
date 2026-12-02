#define TRACE
using System;
using System.Diagnostics;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "SteelWarehousePreviewCommand", Text = "Nhà Xưởng\nThép", Tooltip = "Không gian mô hình kết cấu thép nhà xưởng kiểu Tekla (3D Khung + Liên kết + Bản vẽ 2D + Đồng bộ Revit).", Panel = "Steel", Tab = "LSTool-3D", Order = 40)]
[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
public sealed class SteelWarehousePreviewCommand : IExternalCommand
{
	private static object EYVvctQaQ2tkYDTemT9L;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			return new HtSteelWorkspaceCommand().Execute(externalCommandData_0, ref string_0, elementSet_0);
		}
		catch (Exception ex)
		{
			Trace.WriteLine($"[SteelWarehouse] Preview redirect error: {ex}");
			string_0 = ex.Message;
			TaskDialog.Show("Nhà xưởng thép", "Không thể mở workspace HT Steel: " + ex.Message);
			return Result.Failed;
		}
	}

	internal static bool rOCG6XQa64EimS1dP8dF()
	{
		return EYVvctQaQ2tkYDTemT9L == null;
	}
}
