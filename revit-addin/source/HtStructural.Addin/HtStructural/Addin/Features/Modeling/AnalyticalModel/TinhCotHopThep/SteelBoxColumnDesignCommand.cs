using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotHopThep;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
[RibbonCommandAttribute(Name = "SteelBoxColumnDesignCommand", Text = "Cột Thép Hộp", Tooltip = "Kiểm toán cột thép hộp kín theo TCVN 5575:2024", Tab = "LSTool-Design", Panel = "Tính toán KCT", Order = 36)]
public sealed class SteelBoxColumnDesignCommand : IExternalCommand
{
	private static SteelBoxColumnDesignWindow Rie9eBDgEBu;

	internal static object j3UcQoQAEGfl88akjPcx;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			if (Rie9eBDgEBu != null && Rie9eBDgEBu.IsVisible)
			{
				Rie9eBDgEBu.Activate();
				return Result.Succeeded;
			}
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			if (activeUIDocument?.Document == null)
			{
				string_0 = "Vui lòng mở một Project Revit trước khi chạy công cụ.";
				return Result.Failed;
			}
			Rie9eBDgEBu = new SteelBoxColumnDesignWindow(new SteelBoxColumnDesignViewModel(activeUIDocument));
			Rie9eBDgEBu.Closed += (object? sender, EventArgs e) =>
			{
				Rie9eBDgEBu = null;
			};
			new WindowInteropHelper(Rie9eBDgEBu).Owner = Process.GetCurrentProcess().MainWindowHandle;
			Rie9eBDgEBu.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.ToString();
			return Result.Failed;
		}
	}

	internal static bool e7O8RvQA429BH2Iu4ISl()
	{
		return j3UcQoQAEGfl88akjPcx == null;
	}
}
