using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalCauThang;

[Transaction(TransactionMode.Manual)]
public class AnalyticalCauThangCommand : IExternalCommand
{
	internal static object h4mWaY62SxOy2nWDm4ED;

	[DllImport("user32.dll", EntryPoint = "GetForegroundWindow")]
	private static extern nint hTCjTONtfRd();

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			AnalyticalCauThangViewModel analyticalCauThangViewModel = new AnalyticalCauThangViewModel(externalCommandData_0.Application.ActiveUIDocument);
			AnalyticalCauThangWindow EuFBNVuqW75 = new AnalyticalCauThangWindow
			{
				DataContext = analyticalCauThangViewModel
			};
			WindowInteropHelper windowInteropHelper = new WindowInteropHelper(EuFBNVuqW75);
			nint num = hTCjTONtfRd();
			if (num != IntPtr.Zero)
			{
				windowInteropHelper.Owner = num;
			}
			analyticalCauThangViewModel.HideAction = () =>
			{
				EuFBNVuqW75.Visibility = System.Windows.Visibility.Hidden;
			};
			analyticalCauThangViewModel.ShowAction = () =>
			{
				EuFBNVuqW75.Visibility = System.Windows.Visibility.Visible;
			};
			analyticalCauThangViewModel.CloseAction = () =>
			{
				EuFBNVuqW75.Close();
			};
			EuFBNVuqW75.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool bWKZq562WMyQiSb7A8vZ()
	{
		return h4mWaY62SxOy2nWDm4ED == null;
	}
}
