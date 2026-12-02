using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepC;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
[RibbonCommandAttribute(Name = "SteelChannelBeamDesignCommand", Text = "Dầm Thép C", Tooltip = "Kiểm toán dầm thép hình chữ C theo TCVN 5575:2024", Tab = "LSTool-Design", Panel = "Tính toán KCT", Order = 43)]
public sealed class SteelChannelBeamDesignCommand : IExternalCommand
{
	private static SteelChannelBeamDesignWindow LCFx1FGYLF6;

	internal static object t01eEq6cP0wWd9dbwDO7;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			if (LCFx1FGYLF6 != null && LCFx1FGYLF6.IsVisible)
			{
				LCFx1FGYLF6.Activate();
				return Result.Succeeded;
			}
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			if (activeUIDocument?.Document == null)
			{
				string_0 = "Vui lòng mở một Project Revit trước khi chạy công cụ.";
				return Result.Failed;
			}
			LCFx1FGYLF6 = new SteelChannelBeamDesignWindow(new SteelChannelBeamDesignViewModel(activeUIDocument));
			LCFx1FGYLF6.Closed += (object? sender, EventArgs e) =>
			{
				LCFx1FGYLF6 = null;
			};
			new WindowInteropHelper(LCFx1FGYLF6).Owner = Process.GetCurrentProcess().MainWindowHandle;
			LCFx1FGYLF6.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.ToString();
			return Result.Failed;
		}
	}

	internal static bool NiIhd76cRCiw0392xy6h()
	{
		return t01eEq6cP0wWd9dbwDO7 == null;
	}
}
