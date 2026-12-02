using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepCap2;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
[RibbonCommandAttribute(Name = "SteelBeamClass2DesignCommand", Text = "Dầm Thép Cấp 2", Tooltip = "Kiểm toán dầm thép chữ I/H cấp 2 (giai đoạn đàn dẻo) theo TCVN 5575:2024", Tab = "LSTool-Design", Panel = "Tính toán KCT", Order = 41)]
public sealed class SteelBeamClass2DesignCommand : IExternalCommand
{
	private static SteelBeamClass2DesignWindow hGFxEqEgds6;

	private static object EynTcR63mKOhvhjPhc2q;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			if (hGFxEqEgds6 != null && hGFxEqEgds6.IsVisible)
			{
				hGFxEqEgds6.Activate();
				return Result.Succeeded;
			}
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			if (activeUIDocument?.Document == null)
			{
				string_0 = "Vui lòng mở một Project Revit trước khi chạy công cụ.";
				return Result.Failed;
			}
			hGFxEqEgds6 = new SteelBeamClass2DesignWindow(new SteelBeamClass2DesignViewModel(activeUIDocument));
			hGFxEqEgds6.Closed += (object? sender, EventArgs e) =>
			{
				hGFxEqEgds6 = null;
			};
			new WindowInteropHelper(hGFxEqEgds6).Owner = Process.GetCurrentProcess().MainWindowHandle;
			hGFxEqEgds6.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.ToString();
			return Result.Failed;
		}
	}

	internal static bool KvTN5t63jL4aWe0G3kjd()
	{
		return EynTcR63mKOhvhjPhc2q == null;
	}
}
