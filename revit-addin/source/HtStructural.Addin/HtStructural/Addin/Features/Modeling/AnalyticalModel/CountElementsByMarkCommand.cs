using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Rebar.Utility.CountByMark;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "CountElementsByMark", Text = "Đếm Cấu Kiện", Tooltip = "Đếm số cấu kiện cùng Mark và gán vào parameter", Panel = "Rebar", Order = 101)]
public class CountElementsByMarkCommand : IExternalCommand
{
	internal static object uogJTAwRVNMFl1bQC4vf;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
				if (activeUIDocument != null)
				{
					CountElementsByMarkWindow countElementsByMarkWindow2 = new CountElementsByMarkWindow(activeUIDocument)
					{
						WindowStartupLocation = WindowStartupLocation.CenterScreen
					};
					nint mainWindowHandle = Process.GetCurrentProcess().MainWindowHandle;
					if (mainWindowHandle != IntPtr.Zero)
					{
						new WindowInteropHelper(countElementsByMarkWindow2).Owner = mainWindowHandle;
					}
					countElementsByMarkWindow2.ShowDialog();
					return Result.Succeeded;
				}
				string_0 = Strings.Common_Msg_NoDocOpen;
				return Result.Cancelled;
			}
			catch (Exception ex)
			{
				string_0 = ex.Message;
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	internal static bool FCoRpQwRnCxdPZGppLX3()
	{
		return uogJTAwRVNMFl1bQC4vf == null;
	}
}
