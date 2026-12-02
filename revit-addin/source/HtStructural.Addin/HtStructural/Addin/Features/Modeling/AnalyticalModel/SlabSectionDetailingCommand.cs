using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Setup.Management;
using HtStructural.Addin.Features.Rebar.Slab.SectionDetailing;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "SlabSectionDetailing", Text = "Dim/Tag MC Sàn", Tooltip = "Tự động ghi kích thước và tag thép trên mặt cắt sàn", Panel = "Rebar", Order = 65)]
public class SlabSectionDetailingCommand : IExternalCommand
{
	private static object rh26CMwbChRofsyLuyIS;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		UIDocument activeUIDocument = application.ActiveUIDocument;
		View activeView = activeUIDocument.Document.ActiveView;
		try
		{
			LogHelper.Initialize("f:\\00_HtCode", "log.txt");
			LogHelper.Log("--- Starting Slab Section Detailing Command ---");
			if (activeView is ViewSection || activeView is ViewPlan)
			{
				if (!LicenseGuard.BjWnYDo19to(bool_1: true, bool_2: false, out var string_1))
				{
					LicenseWarningWindow licenseWarningWindow = new LicenseWarningWindow(string_1);
					WindowOwnerHelper.SetRevitOwner(licenseWarningWindow, application);
					licenseWarningWindow.ShowDialog();
					if (licenseWarningWindow.OpenLicenseManagerRequested)
					{
						new LicenseManagerCommand().Execute(externalCommandData_0, ref string_0, elementSet_0);
					}
					return Result.Cancelled;
				}
				activeUIDocument.RefreshActiveView();
				SlabSectionDetailingViewModel slabSectionDetailingViewModel = new SlabSectionDetailingViewModel(activeUIDocument, activeView);
				SlabSectionDetailingWindow MXHZzOSwS1C = new SlabSectionDetailingWindow();
				MXHZzOSwS1C.DataContext = slabSectionDetailingViewModel;
				slabSectionDetailingViewModel.zjKiKnZbPVT = () =>
				{
					MXHZzOSwS1C.Close();
				};
				WindowOwnerHelper.SetRevitOwner(MXHZzOSwS1C, application);
				MXHZzOSwS1C.ShowDialog();
				return Result.Succeeded;
			}
			TaskDialog.Show("Thông báo", "Vui lòng chạy lệnh từ Mặt bằng kết cấu hoặc Mặt cắt!");
			return Result.Cancelled;
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("COMMAND: Fatal exception: " + ex.Message);
			TaskDialog.Show("Lỗi Hệ Thống", ex.ToString());
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool gkl2LQwbiVccfHgiXTOc()
	{
		return rh26CMwbChRofsyLuyIS == null;
	}
}
