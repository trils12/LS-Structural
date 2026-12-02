using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamRobotTCVN;

[Transaction(TransactionMode.Manual)]
public class TinhDamRobotTCVNCommand : IExternalCommand
{
	private static TinhDamRobotTCVNWindow HwBmsRiWHlM;

	internal static object s6VWqM6PkCB9wE5wEUlm;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			if (HwBmsRiWHlM == null || !HwBmsRiWHlM.IsVisible)
			{
				HwBmsRiWHlM = new TinhDamRobotTCVNWindow(new TinhDamRobotTCVNViewModel(externalCommandData_0.Application.ActiveUIDocument));
				new WindowInteropHelper(HwBmsRiWHlM).Owner = Process.GetCurrentProcess().MainWindowHandle;
				HwBmsRiWHlM.Show();
				return Result.Succeeded;
			}
			HwBmsRiWHlM.Activate();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool QVI7Kp6PATTu4hHx3Jqb()
	{
		return s6VWqM6PkCB9wE5wEUlm == null;
	}
}
