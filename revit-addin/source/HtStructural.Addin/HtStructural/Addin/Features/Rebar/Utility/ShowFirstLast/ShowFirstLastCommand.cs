using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Utility.ShowFirstLast;

[Transaction(TransactionMode.Manual)]
public class ShowFirstLastCommand : IExternalCommand
{
	private static object BZX8oCQlqHMjpUehR1sK;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
				if (activeUIDocument == null)
				{
					string_0 = "Khong co tai lieu dang mo.";
					return Result.Cancelled;
				}
				ShowFirstLastWindow showFirstLastWindow = new ShowFirstLastWindow(activeUIDocument)
				{
					WindowStartupLocation = WindowStartupLocation.CenterScreen
				};
				nint mainWindowHandle = Process.GetCurrentProcess().MainWindowHandle;
				if (mainWindowHandle != IntPtr.Zero)
				{
					new WindowInteropHelper(showFirstLastWindow).Owner = mainWindowHandle;
				}
				showFirstLastWindow.ShowDialog();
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

	internal static bool H9K9pWQlgW9YK2txaZki()
	{
		return BZX8oCQlqHMjpUehR1sK == null;
	}
}
