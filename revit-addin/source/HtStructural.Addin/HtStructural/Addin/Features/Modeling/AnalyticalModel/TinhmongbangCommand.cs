using System;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Windows;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongbang;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
public class TinhmongbangCommand : IExternalCommand
{
	private static TinhmongbangWindow p40xs6B6NWZ;

	private static object DW1qoN6LYOGZlkpoQWJg;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			CsiApiAssemblyResolver.Dq7MaVQPbYH();
			if (p40xs6B6NWZ == null)
			{
				p40xs6B6NWZ = new TinhmongbangWindow(new TinhmongbangViewModel(externalCommandData_0.Application.ActiveUIDocument));
				new WindowInteropHelper(p40xs6B6NWZ).Owner = ComponentManager.ApplicationWindow;
				p40xs6B6NWZ.Closed += (object? sender, EventArgs e) =>
				{
					p40xs6B6NWZ = null;
				};
				p40xs6B6NWZ.Show();
			}
			else
			{
				if (p40xs6B6NWZ.WindowState == WindowState.Minimized)
				{
					p40xs6B6NWZ.WindowState = WindowState.Normal;
				}
				p40xs6B6NWZ.Activate();
			}
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool RDvy326Ld90GVWrJ2esd()
	{
		return DW1qoN6LYOGZlkpoQWJg == null;
	}
}
