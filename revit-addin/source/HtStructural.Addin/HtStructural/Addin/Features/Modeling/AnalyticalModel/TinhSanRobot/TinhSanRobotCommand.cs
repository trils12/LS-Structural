using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSanRobot;

[Transaction(TransactionMode.Manual)]
public class TinhSanRobotCommand : IExternalCommand
{
	internal static object UfMRTsQdf1Ssl7Sis1KO;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		RobotApplicationConnector robotApplicationConnector2 = new RobotApplicationConnector();
		if (robotApplicationConnector2.Connect())
		{
			new TinhSanRobotWindow(new TinhSanRobotViewModel(externalCommandData_0, robotApplicationConnector2)).Show();
			return Result.Succeeded;
		}
		TaskDialog.Show("Lỗi Kết Nối Robot", robotApplicationConnector2.LastError ?? "Không thể kết nối tới Robot Structural Analysis.\nVui lòng đảm bảo phần mềm đang mở một dự án.");
		return Result.Cancelled;
	}

	internal static bool xZ0VBEQdI8TVlDA44AZI()
	{
		return UfMRTsQdf1Ssl7Sis1KO == null;
	}
}
