#define TRACE
using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Estimation.VanKhuOn;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
[RibbonCommandAttribute(Name = "Formwork", Text = "Ván Khuôn", Tooltip = "Tính toán khối lượng và dựng mô hình ván khuôn 3D", Panel = "Du Toan", Order = 6)]
public class FormworkCommand : IExternalCommand
{
	private static FormworkWindow wRDUTMSVPrk;

	private static object OmnDHVw3fcw3dl7e8IkI;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				UIApplication uIApplication = externalCommandData_0?.Application;
				if (uIApplication == null)
				{
					string_0 = "Khong the truy cap UIApplication.";
					return Result.Cancelled;
				}
				if (wRDUTMSVPrk == null || !wRDUTMSVPrk.IsLoaded)
				{
					FormworkHandler formworkHandler = new FormworkHandler();
					ExternalEvent externalEvent_ = ExternalEvent.Create(formworkHandler);
					wRDUTMSVPrk = new FormworkWindow(uIApplication, formworkHandler, externalEvent_);
					nint mainWindowHandle = Process.GetCurrentProcess().MainWindowHandle;
					new WindowInteropHelper(wRDUTMSVPrk).Owner = mainWindowHandle;
					wRDUTMSVPrk.Closed += (object? sender, EventArgs e) =>
					{
						wRDUTMSVPrk = null;
					};
					wRDUTMSVPrk.Show();
					return Result.Succeeded;
				}
				wRDUTMSVPrk.Activate();
				return Result.Succeeded;
			}
			catch (Exception ex)
			{
				string_0 = ex.Message;
				Trace.WriteLine("[FormworkCommand] Error: " + ex.Message + "\n" + ex.StackTrace);
				TaskDialog.Show("Loi", "Co loi xay ra khi khoi chay tinh nang: " + ex.Message);
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	internal static bool NH1jmuw3Ippu97RKSoCv()
	{
		return OmnDHVw3fcw3dl7e8IkI == null;
	}
}
