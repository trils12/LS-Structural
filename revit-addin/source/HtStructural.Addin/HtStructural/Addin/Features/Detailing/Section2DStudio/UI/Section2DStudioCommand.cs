using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Detailing.Section2DStudio.Models;

namespace HtStructural.Addin.Features.Detailing.Section2DStudio.UI;

[Transaction(TransactionMode.Manual)]
public class Section2DStudioCommand : IExternalCommand
{
	private static Section2DStudioWindow bKcC3wpfneW;

	internal static object LpfotIwEGuidrOGvqfdm;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			UIDocument uIDocument = externalCommandData_0.Application?.ActiveUIDocument;
			if (uIDocument == null || uIDocument.Document == null)
			{
				return Result.Cancelled;
			}
			if (bKcC3wpfneW == null || !bKcC3wpfneW.IsLoaded)
			{
				Section2DStudioWindow section2DStudioWindow = new Section2DStudioWindow(new Section2DStudioViewModel(uIDocument));
				new WindowInteropHelper(section2DStudioWindow).Owner = Process.GetCurrentProcess().MainWindowHandle;
				section2DStudioWindow.Closed += (object? sender, EventArgs e) =>
				{
					bKcC3wpfneW = null;
				};
				bKcC3wpfneW = section2DStudioWindow;
				section2DStudioWindow.Show();
				return Result.Succeeded;
			}
			if (bKcC3wpfneW.WindowState == WindowState.Minimized)
			{
				bKcC3wpfneW.WindowState = WindowState.Normal;
			}
			bKcC3wpfneW.Activate();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool DI9mH4wEhb14GmJXJTCp()
	{
		return LpfotIwEGuidrOGvqfdm == null;
	}
}
