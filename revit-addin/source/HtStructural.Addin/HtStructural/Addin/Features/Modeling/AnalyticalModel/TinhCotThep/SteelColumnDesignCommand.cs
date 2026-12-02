using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotThep;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
[RibbonCommandAttribute(Name = "SteelColumnDesignCommand", Text = "Cột Thép I/H", Tooltip = "Kiểm toán cột thép chữ I/H tiết diện đều hoặc vát theo TCVN 5575:2024", Tab = "LSTool-Design", Panel = "Tính toán KCT", Order = 35)]
public sealed class SteelColumnDesignCommand : IExternalCommand
{
	private static SteelColumnDesignWindow iICxjFavSpO;

	internal static object EJ27E66ipNxQo034DWlN;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			if (iICxjFavSpO == null || !iICxjFavSpO.IsVisible)
			{
				UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
				if (activeUIDocument?.Document == null)
				{
					string_0 = "Vui lòng mở một Project Revit trước khi chạy công cụ.";
					return Result.Failed;
				}
				iICxjFavSpO = new SteelColumnDesignWindow(new SteelColumnDesignViewModel(activeUIDocument));
				iICxjFavSpO.Closed += (object? sender, EventArgs e) =>
				{
					iICxjFavSpO = null;
				};
				new WindowInteropHelper(iICxjFavSpO).Owner = Process.GetCurrentProcess().MainWindowHandle;
				iICxjFavSpO.Show();
				return Result.Succeeded;
			}
			iICxjFavSpO.Activate();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.ToString();
			return Result.Failed;
		}
	}

	internal static bool gSifXw6itjm4kgmKfVdU()
	{
		return EJ27E66ipNxQo034DWlN == null;
	}
}
