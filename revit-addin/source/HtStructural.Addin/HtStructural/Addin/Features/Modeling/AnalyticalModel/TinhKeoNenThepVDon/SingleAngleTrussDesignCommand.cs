using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepVDon;

[Regeneration(RegenerationOption.Manual)]
[RibbonCommandAttribute(Name = "SingleAngleTrussDesignCommand", Text = "Kéo Nén V Đơn", Tooltip = "Thiết kế cấu kiện thép V đơn chịu kéo, nén đúng tâm theo TCVN 5575:2024", Tab = "LSTool-Design", Panel = "Tính toán KCT", Order = 40)]
[Transaction(TransactionMode.Manual)]
public sealed class SingleAngleTrussDesignCommand : IExternalCommand
{
	private static SingleAngleTrussDesignWindow a8HM4A0FDLM;

	internal static object KTgI3qQEjHchOpVcYVdf;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			if (a8HM4A0FDLM == null || !a8HM4A0FDLM.IsVisible)
			{
				UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
				if (activeUIDocument?.Document != null)
				{
					a8HM4A0FDLM = new SingleAngleTrussDesignWindow(new SingleAngleTrussDesignViewModel(activeUIDocument));
					a8HM4A0FDLM.Closed += (object? sender, EventArgs e) =>
					{
						a8HM4A0FDLM = null;
					};
					new WindowInteropHelper(a8HM4A0FDLM).Owner = Process.GetCurrentProcess().MainWindowHandle;
					a8HM4A0FDLM.Show();
					return Result.Succeeded;
				}
				string_0 = "Vui long mo mot Project Revit truoc khi chay cong cu.";
				return Result.Failed;
			}
			a8HM4A0FDLM.Activate();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.ToString();
			return Result.Failed;
		}
	}

	internal static bool Pgg1NtQENNZB8SwNpkRV()
	{
		return KTgI3qQEjHchOpVcYVdf == null;
	}
}
