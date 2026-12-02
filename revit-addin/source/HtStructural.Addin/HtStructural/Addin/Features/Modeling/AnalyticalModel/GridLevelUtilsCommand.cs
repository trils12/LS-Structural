#define TRACE
using System;
using System.Diagnostics;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Annotation.GridLevel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "GridLevelUtils", Text = "Grid/Level\nUtils", Tooltip = "Các công cụ tiện ích cho Lưới (Grid) và Cao độ (Level): Bật tắt đầu lưới, chuyển đổi 2D/3D, đồng bộ theo đường tham chiếu", Panel = "Đánh Số", Order = 3)]
[Transaction(TransactionMode.Manual)]
public class GridLevelUtilsCommand : IExternalCommand
{
	internal static object G57hXewGGcdfxD65eRno;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				UIApplication uIApplication = externalCommandData_0?.Application;
				UIDocument uIDocument = uIApplication?.ActiveUIDocument;
				if (uIDocument == null)
				{
					TaskDialog.Show("Lỗi", "Không có tài liệu nào đang mở.");
					return Result.Cancelled;
				}
				GridLevelUtilsWindow gridLevelUtilsWindow = new GridLevelUtilsWindow(uIDocument)
				{
					WindowStartupLocation = WindowStartupLocation.CenterScreen
				};
				WindowOwnerHelper.SetRevitOwner(gridLevelUtilsWindow, uIApplication);
				gridLevelUtilsWindow.ShowDialog();
				return Result.Succeeded;
			}
			catch (Exception ex)
			{
				Trace.WriteLine("[GridLevelUtilsCommand] Error: " + ex.Message + "\n" + ex.StackTrace);
				string_0 = ex.Message;
				TaskDialog.Show("Lỗi", "Đã xảy ra lỗi: " + ex.Message);
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	internal static bool aawGtPwGhep7WOB7Aqo6()
	{
		return G57hXewGGcdfxD65eRno == null;
	}
}
