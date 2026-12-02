using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Selection.SelectStructure;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "SelectStructure", Text = "Select Structure", Tooltip = "Quet va chon cac doi tuong ket cau theo loai duoc chon.", Panel = "Select", Order = 10)]
public class SelectStructureCommand : IExternalCommand
{
	private static object V2ycduwR7MhDLchRilB9;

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
				SelectStructureWindow selectStructureWindow = new SelectStructureWindow(activeUIDocument)
				{
					WindowStartupLocation = WindowStartupLocation.CenterScreen
				};
				nint mainWindowHandle = Process.GetCurrentProcess().MainWindowHandle;
				if (mainWindowHandle != IntPtr.Zero)
				{
					new WindowInteropHelper(selectStructureWindow).Owner = mainWindowHandle;
				}
				selectStructureWindow.ShowDialog();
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

	internal static bool sMhWjPwROXv9cuNNW8wT()
	{
		return V2ycduwR7MhDLchRilB9 == null;
	}
}
