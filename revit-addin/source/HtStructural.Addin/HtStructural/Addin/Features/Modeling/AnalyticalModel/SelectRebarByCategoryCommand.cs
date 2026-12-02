using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Rebar.Utility.SelectByCategory;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "SelectRebarByCategory", Text = "Chọn Thép", Tooltip = "Chọn thép thuộc category Host: Cột, Vách, Dầm, Sàn, Móng, Generic Model", Panel = "Rebar", Order = 103)]
public class SelectRebarByCategoryCommand : IExternalCommand
{
	private static object ii3RwRwRlbdN2LI6CN9O;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
				if (activeUIDocument == null)
				{
					string_0 = Strings.Common_Msg_NoDocOpen;
					return Result.Cancelled;
				}
				SelectRebarByCategoryWindow selectRebarByCategoryWindow = new SelectRebarByCategoryWindow(activeUIDocument)
				{
					WindowStartupLocation = WindowStartupLocation.CenterScreen
				};
				nint mainWindowHandle = Process.GetCurrentProcess().MainWindowHandle;
				if (mainWindowHandle != IntPtr.Zero)
				{
					new WindowInteropHelper(selectRebarByCategoryWindow).Owner = mainWindowHandle;
				}
				selectRebarByCategoryWindow.Show();
				return Result.Succeeded;
			}
			catch (Exception ex)
			{
				string_0 = ex.Message;
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	internal static bool GmQc0wwRMStMOtTxGIhY()
	{
		return ii3RwRwRlbdN2LI6CN9O == null;
	}
}
