using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotThepOngTron;

[Regeneration(RegenerationOption.Manual)]
[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "SteelPipeColumnDesignCommand", Text = "Cột Thép Ống", Tooltip = "Kiểm toán cột thép ống tròn Cấp 2 theo TCVN 5575:2024", Tab = "LSTool-Design", Panel = "Tính toán KCT", Order = 37)]
public sealed class SteelPipeColumnDesignCommand : IExternalCommand
{
	private static SteelPipeColumnDesignWindow jqn9UYB0eS8;

	internal static object fCkJErQkFmxLO5Rxuw5t;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			if (jqn9UYB0eS8 != null && jqn9UYB0eS8.IsVisible)
			{
				jqn9UYB0eS8.Activate();
				return Result.Succeeded;
			}
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			if (activeUIDocument?.Document != null)
			{
				jqn9UYB0eS8 = new SteelPipeColumnDesignWindow(new SteelPipeColumnDesignViewModel(activeUIDocument));
				jqn9UYB0eS8.Closed += (object? sender, EventArgs e) =>
				{
					jqn9UYB0eS8 = null;
				};
				new WindowInteropHelper(jqn9UYB0eS8).Owner = Process.GetCurrentProcess().MainWindowHandle;
				jqn9UYB0eS8.Show();
				return Result.Succeeded;
			}
			string_0 = "Vui lòng mở một Project Revit trước khi chạy công cụ.";
			return Result.Failed;
		}
		catch (Exception ex)
		{
			string_0 = ex.ToString();
			return Result.Failed;
		}
	}

	internal static bool dNGSmMQkYfE8r88Oj88v()
	{
		return fCkJErQkFmxLO5Rxuw5t == null;
	}
}
