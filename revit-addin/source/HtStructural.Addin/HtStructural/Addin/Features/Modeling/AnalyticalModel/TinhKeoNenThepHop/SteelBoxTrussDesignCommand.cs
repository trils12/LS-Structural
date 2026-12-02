using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepHop;

[RibbonCommandAttribute(Name = "SteelBoxTrussDesignCommand", Text = "Kéo Nén Hộp", Tooltip = "Thiết kế cấu kiện thép hộp chịu kéo, nén đúng tâm theo TCVN 5575:2024", Tab = "LSTool-Design", Panel = "Tính toán KCT", Order = 38)]
[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
public sealed class SteelBoxTrussDesignCommand : IExternalCommand
{
	private static SteelBoxTrussDesignWindow rHt9nPm362R;

	private static object PcUvL0QozFOhgv7ZS0vw;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			if (rHt9nPm362R != null && rHt9nPm362R.IsVisible)
			{
				rHt9nPm362R.Activate();
				return Result.Succeeded;
			}
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			if (activeUIDocument?.Document == null)
			{
				string_0 = "Vui long mo mot Project Revit truoc khi chay cong cu.";
				return Result.Failed;
			}
			rHt9nPm362R = new SteelBoxTrussDesignWindow(new SteelBoxTrussDesignViewModel(activeUIDocument));
			rHt9nPm362R.Closed += (object? sender, EventArgs e) =>
			{
				rHt9nPm362R = null;
			};
			new WindowInteropHelper(rHt9nPm362R).Owner = Process.GetCurrentProcess().MainWindowHandle;
			rHt9nPm362R.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.ToString();
			return Result.Failed;
		}
	}

	internal static bool YKwaJYQkV2ipc2hUu7mx()
	{
		return PcUvL0QozFOhgv7ZS0vw == null;
	}
}
