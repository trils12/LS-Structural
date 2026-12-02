using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThep;

[RibbonCommandAttribute(Name = "SteelBeamDesignCommand", Text = "Dầm Thép TCVN", Tooltip = "Kiểm toán dầm thép chữ I/H cấp 1 theo TCVN 5575:2024", Tab = "LSTool-Design", Panel = "Tính toán KCT", Order = 40)]
[Regeneration(RegenerationOption.Manual)]
[Transaction(TransactionMode.Manual)]
public sealed class SteelBeamDesignCommand : IExternalCommand
{
	private static SteelBeamDesignWindow AbkxAWhKbMS;

	internal static object TRCyTV6Z9hR4O7dH66rd;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			if (AbkxAWhKbMS == null || !AbkxAWhKbMS.IsVisible)
			{
				UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
				if (activeUIDocument?.Document == null)
				{
					string_0 = "Vui lòng mở một Project Revit trước khi chạy công cụ.";
					return Result.Failed;
				}
				AbkxAWhKbMS = new SteelBeamDesignWindow(new SteelBeamDesignViewModel(activeUIDocument));
				AbkxAWhKbMS.Closed += (object? sender, EventArgs e) =>
				{
					AbkxAWhKbMS = null;
				};
				new WindowInteropHelper(AbkxAWhKbMS).Owner = Process.GetCurrentProcess().MainWindowHandle;
				AbkxAWhKbMS.Show();
				return Result.Succeeded;
			}
			AbkxAWhKbMS.Activate();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.ToString();
			return Result.Failed;
		}
	}

	internal static bool cjouOA6Zx6DPPcvFfoaD()
	{
		return TRCyTV6Z9hR4O7dH66rd == null;
	}
}
