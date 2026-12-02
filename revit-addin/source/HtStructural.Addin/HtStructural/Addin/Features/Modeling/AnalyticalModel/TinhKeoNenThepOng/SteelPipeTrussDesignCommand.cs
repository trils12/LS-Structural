using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepOng;

[RibbonCommandAttribute(Name = "SteelPipeTrussDesignCommand", Text = "Kéo Nén Ống", Tooltip = "Thiết kế cấu kiện thép ống tròn chịu kéo, nén đúng tâm theo TCVN 5575:2024", Tab = "LSTool-Design", Panel = "Tính toán KCT", Order = 39)]
[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
public sealed class SteelPipeTrussDesignCommand : IExternalCommand
{
	private static SteelPipeTrussDesignWindow V7EMpED9ol0;

	private static object rw26xpQoUjE3vLMG6nBr;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			if (V7EMpED9ol0 != null && V7EMpED9ol0.IsVisible)
			{
				V7EMpED9ol0.Activate();
				return Result.Succeeded;
			}
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			if (activeUIDocument?.Document != null)
			{
				V7EMpED9ol0 = new SteelPipeTrussDesignWindow(new SteelPipeTrussDesignViewModel(activeUIDocument));
				V7EMpED9ol0.Closed += (object? sender, EventArgs e) =>
				{
					V7EMpED9ol0 = null;
				};
				new WindowInteropHelper(V7EMpED9ol0).Owner = Process.GetCurrentProcess().MainWindowHandle;
				V7EMpED9ol0.Show();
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

	internal static bool CL1OtRQoLxewH6oXwlLa()
	{
		return rw26xpQoUjE3vLMG6nBr == null;
	}
}
