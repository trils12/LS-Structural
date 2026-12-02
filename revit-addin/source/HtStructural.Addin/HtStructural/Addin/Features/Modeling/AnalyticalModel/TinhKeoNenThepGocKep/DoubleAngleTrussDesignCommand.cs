using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepGocKep;

[Regeneration(RegenerationOption.Manual)]
[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "DoubleAngleTrussDesignCommand", Text = "Kéo Nén Góc Kép", Tooltip = "Thiết kế cấu kiện thép góc kép (2L ghép chữ T) chịu kéo, nén đúng tâm theo TCVN 5575:2024", Tab = "LSTool-Design", Panel = "Tính toán KCT", Order = 41)]
public sealed class DoubleAngleTrussDesignCommand : IExternalCommand
{
	private static DoubleAngleTrussDesignWindow V5GMF3s39L9;

	private static object yoGyQdQ4lEj5Nj8WlBG6;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			if (V5GMF3s39L9 != null && V5GMF3s39L9.IsVisible)
			{
				V5GMF3s39L9.Activate();
				return Result.Succeeded;
			}
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			if (activeUIDocument?.Document != null)
			{
				V5GMF3s39L9 = new DoubleAngleTrussDesignWindow(new DoubleAngleTrussDesignViewModel(activeUIDocument));
				V5GMF3s39L9.Closed += (object? sender, EventArgs e) =>
				{
					V5GMF3s39L9 = null;
				};
				new WindowInteropHelper(V5GMF3s39L9).Owner = Process.GetCurrentProcess().MainWindowHandle;
				V5GMF3s39L9.Show();
				return Result.Succeeded;
			}
			string_0 = "Vui long mo mot Project Revit truoc khi chay cong cu.";
			return Result.Failed;
		}
		catch (Exception ex)
		{
			string_0 = ex.ToString();
			return Result.Failed;
		}
	}

	internal static bool QZJYZuQ4MnBZTV1qRFRB()
	{
		return yoGyQdQ4lEj5Nj8WlBG6 == null;
	}
}
