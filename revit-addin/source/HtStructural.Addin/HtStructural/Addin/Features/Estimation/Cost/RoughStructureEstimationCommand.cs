#define TRACE
using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Estimation.Cost;

[RibbonCommandAttribute(Name = "RoughStructureEstimation", Text = "Dự Toán CP", Tooltip = "Lập dự toán chi phí khối lượng phần thô (Bê tông, Ván khuôn, Cốt thép)", Panel = "Dự Toán", Order = 6)]
[Regeneration(RegenerationOption.Manual)]
[Transaction(TransactionMode.Manual)]
public class RoughStructureEstimationCommand : IExternalCommand
{
	private static RoughStructureEstimationWindow? DFNUbmFo8UW;

	internal static object Ai9bX2wDDoMcm506uRSO;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			UIApplication uIApplication = externalCommandData_0?.Application;
			if (uIApplication == null)
			{
				string_0 = "Không thể truy cập Revit UI Application.";
				return Result.Cancelled;
			}
			if (DFNUbmFo8UW == null || !DFNUbmFo8UW.IsLoaded)
			{
				RoughStructureEstimationHandler wNhBGhc7saN45ZkMWJ7 = new RoughStructureEstimationHandler();
				ExternalEvent lpSZzrEYUfT = ExternalEvent.Create(wNhBGhc7saN45ZkMWJ7);
				DFNUbmFo8UW = new RoughStructureEstimationWindow(uIApplication, wNhBGhc7saN45ZkMWJ7, lpSZzrEYUfT);
				nint mainWindowHandle = Process.GetCurrentProcess().MainWindowHandle;
				new WindowInteropHelper(DFNUbmFo8UW).Owner = mainWindowHandle;
				DFNUbmFo8UW.Closed += (object? sender, EventArgs e) =>
				{
					DFNUbmFo8UW = null;
					lpSZzrEYUfT?.Dispose();
				};
				DFNUbmFo8UW.Show();
				return Result.Succeeded;
			}
			DFNUbmFo8UW.Activate();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			Trace.WriteLine("[RoughStructureEstimationCommand] Error: " + ex.Message + "\n" + ex.StackTrace);
			TaskDialog.Show("Lỗi", "Lỗi khi thực thi lệnh: " + ex.Message);
			return Result.Failed;
		}
	}

	internal static bool vM7Q1ywDbpmdFYEYParJ()
	{
		return Ai9bX2wDDoMcm506uRSO == null;
	}
}
