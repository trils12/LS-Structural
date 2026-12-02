using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepI;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
[RibbonCommandAttribute(Name = "SteelITrussDesignCommand", Text = "Kéo Nén Chữ I", Tooltip = "Thiết kế cấu kiện thép chữ I chịu kéo, nén đúng tâm theo TCVN 5575:2024", Tab = "LSTool-Design", Panel = "Tính toán KCT", Order = 41)]
public sealed class SteelITrussDesignCommand : IExternalCommand
{
	private static SteelITrussDesignWindow g8SMamY586A;

	internal static object pQQFS3QKZNQS9ROEITdq;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			if (g8SMamY586A == null || !g8SMamY586A.IsVisible)
			{
				UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
				if (activeUIDocument?.Document == null)
				{
					string_0 = "Vui long mo mot Project Revit truoc khi chay cong cu.";
					return Result.Failed;
				}
				g8SMamY586A = new SteelITrussDesignWindow(new SteelITrussDesignViewModel(activeUIDocument));
				g8SMamY586A.Closed += (object? sender, EventArgs e) =>
				{
					g8SMamY586A = null;
				};
				new WindowInteropHelper(g8SMamY586A).Owner = Process.GetCurrentProcess().MainWindowHandle;
				g8SMamY586A.Show();
				return Result.Succeeded;
			}
			g8SMamY586A.Activate();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.ToString();
			return Result.Failed;
		}
	}

	internal static bool BCv0MEQKPwlpM0C9JTrW()
	{
		return pQQFS3QKZNQS9ROEITdq == null;
	}
}
