using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

[Transaction(TransactionMode.Manual)]
public class ThuyetMinhKetCauCommand : IExternalCommand
{
	private static object cZO9Wl6BfSRyml4XZu8X;

	[DllImport("user32.dll", EntryPoint = "GetForegroundWindow")]
	private static extern nint lITm2YKbAg4();

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			ThuyetMinhKetCauViewModel thuyetMinhKetCauViewModel2 = new ThuyetMinhKetCauViewModel();
			ThuyetMinhKetCauWindow NF3vKBx2hy1 = new ThuyetMinhKetCauWindow
			{
				DataContext = thuyetMinhKetCauViewModel2
			};
			WindowInteropHelper windowInteropHelper = new WindowInteropHelper(NF3vKBx2hy1);
			nint num = lITm2YKbAg4();
			if (num != IntPtr.Zero)
			{
				windowInteropHelper.Owner = num;
			}
			thuyetMinhKetCauViewModel2.CloseAction = () =>
			{
				NF3vKBx2hy1.Close();
			};
			thuyetMinhKetCauViewModel2.HideAction = () =>
			{
				NF3vKBx2hy1.Visibility = System.Windows.Visibility.Hidden;
			};
			thuyetMinhKetCauViewModel2.ShowAction = () =>
			{
				NF3vKBx2hy1.Visibility = System.Windows.Visibility.Visible;
			};
			NF3vKBx2hy1.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool Po6iJs6BInVNKJSUTkuF()
	{
		return cZO9Wl6BfSRyml4XZu8X == null;
	}
}
