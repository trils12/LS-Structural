using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.ViewSheet.ScheduleSplitter;

[RibbonCommandAttribute(Name = "SplitSchedule", Text = "Split\nSchedule", Tooltip = "Tự động chia bảng thống kê và bố trí vào các bản vẽ theo vùng chọn.", Panel = "Bản Vẽ", Order = 100)]
[Transaction(TransactionMode.Manual)]
public class SplitScheduleCommand : IExternalCommand
{
	private static SplitScheduleWindow GNuLeHc0isG;

	private static object tb4MFKw0d8Xe7Tlnhwl9;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		if (application.ActiveUIDocument != null)
		{
			if (int.Parse(application.Application.VersionNumber) < 2024)
			{
				TaskDialog.Show("Not Supported", "Tính năng này sử dụng Schedule API mới chỉ có trên Revit 2024 trở lên.");
				return Result.Failed;
			}
			try
			{
				if (GNuLeHc0isG == null || !GNuLeHc0isG.IsLoaded)
				{
					SplitScheduleHandler splitScheduleHandler = new SplitScheduleHandler();
					ExternalEvent externalEvent_ = ExternalEvent.Create(splitScheduleHandler);
					GNuLeHc0isG = new SplitScheduleWindow(application, externalEvent_, splitScheduleHandler);
					splitScheduleHandler.Window = GNuLeHc0isG;
					new WindowInteropHelper(GNuLeHc0isG).Owner = Process.GetCurrentProcess().MainWindowHandle;
					GNuLeHc0isG.Show();
					return Result.Succeeded;
				}
				GNuLeHc0isG.Focus();
				return Result.Succeeded;
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				return Result.Cancelled;
			}
			catch (Exception ex2)
			{
				TaskDialog.Show("Error", "Lỗi khi chạy Split Schedule:\n" + ex2.Message);
				return Result.Failed;
			}
		}
		string_0 = "No active document.";
		return Result.Cancelled;
	}

	internal static bool rOBLvYw0pZJc3Sk5UDSP()
	{
		return tb4MFKw0d8Xe7Tlnhwl9 == null;
	}
}
