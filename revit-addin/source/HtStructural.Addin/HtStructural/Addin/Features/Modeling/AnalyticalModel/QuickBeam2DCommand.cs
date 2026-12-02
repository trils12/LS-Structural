using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.QuickBeam2D;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
public class QuickBeam2DCommand : IExternalCommand
{
	internal static object F117os6uytbw3BrQeyUk;

	[DllImport("user32.dll", EntryPoint = "GetForegroundWindow")]
	private static extern nint TWwj4FF0fP3();

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			QuickBeam2DHandler quickBeam2DHandler2 = new QuickBeam2DHandler();
			ExternalEvent externalEvent_ = ExternalEvent.Create(quickBeam2DHandler2);
			QuickBeam2DViewModel quickBeam2DViewModel2 = new QuickBeam2DViewModel(activeUIDocument, quickBeam2DHandler2, externalEvent_);
			QuickBeam2DWindow DJGBg1ri7x5 = new QuickBeam2DWindow
			{
				DataContext = quickBeam2DViewModel2
			};
			WindowInteropHelper windowInteropHelper = new WindowInteropHelper(DJGBg1ri7x5);
			nint num = TWwj4FF0fP3();
			if (num != IntPtr.Zero)
			{
				windowInteropHelper.Owner = num;
			}
			quickBeam2DViewModel2.HideAction = () =>
			{
				DJGBg1ri7x5.Visibility = System.Windows.Visibility.Hidden;
			};
			quickBeam2DViewModel2.ShowAction = () =>
			{
				DJGBg1ri7x5.Visibility = System.Windows.Visibility.Visible;
			};
			quickBeam2DViewModel2.CloseAction = () =>
			{
				DJGBg1ri7x5.Close();
			};
			DJGBg1ri7x5.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool bw0cms6uSb69AlEW00lt()
	{
		return F117os6uytbw3BrQeyUk == null;
	}
}
