using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Numbering.ElementNumbering;

[RibbonCommandAttribute(Name = "ElementNumbering", Text = "Đánh Số Cấu Kiện", Tooltip = "Thiết lập đánh số tự động cho các cấu kiện theo category và quy tắc sắp xếp", Panel = "Danh So", Order = 10)]
[Transaction(TransactionMode.Manual)]
public class ElementNumberingCommand : IExternalCommand
{
	private static ElementNumberingWindow? e2tUDE2ROZX;

	private static object BlJV8jwJAefAbhYj7605;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				UIApplication application = externalCommandData_0.Application;
				if (application.ActiveUIDocument == null)
				{
					string_0 = Strings.Common_Msg_NoDocOpen;
					return Result.Cancelled;
				}
				if (e2tUDE2ROZX == null || !e2tUDE2ROZX.IsLoaded)
				{
					ElementNumberingHandler elementNumberingHandler2 = new ElementNumberingHandler();
					ExternalEvent n2cZzDm2ZSu = ExternalEvent.Create(elementNumberingHandler2);
					e2tUDE2ROZX = new ElementNumberingWindow(application, elementNumberingHandler2, n2cZzDm2ZSu)
					{
						WindowStartupLocation = WindowStartupLocation.CenterScreen
					};
					nint mainWindowHandle = Process.GetCurrentProcess().MainWindowHandle;
					new WindowInteropHelper(e2tUDE2ROZX).Owner = mainWindowHandle;
					e2tUDE2ROZX.Closed += (object? sender, EventArgs e) =>
					{
						e2tUDE2ROZX = null;
						n2cZzDm2ZSu?.Dispose();
					};
					e2tUDE2ROZX.Show();
					return Result.Succeeded;
				}
				e2tUDE2ROZX.Activate();
				return Result.Succeeded;
			}
			catch (Exception ex)
			{
				string_0 = ex.Message;
				TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	internal static bool f31sEiwJFfNbD5ER4CfN()
	{
		return BlJV8jwJAefAbhYj7605 == null;
	}
}
