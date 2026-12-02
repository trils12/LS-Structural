using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Rebar.Column.McdCot;

[Transaction(TransactionMode.Manual)]
public class AutoDimRebarMcdColumnCommand : IExternalCommand
{
	private static object DXBsaCwkXruwtygNEKAM;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			AutoDimRebarMcdColumnWindow autoDimRebarMcdColumnWindow2 = new AutoDimRebarMcdColumnWindow(new AutoDimRebarMcdColumnViewModel(externalCommandData_0.Application.ActiveUIDocument));
			new WindowInteropHelper(autoDimRebarMcdColumnWindow2).Owner = Process.GetCurrentProcess().MainWindowHandle;
			autoDimRebarMcdColumnWindow2.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool LUx0vBwk0VVtjZnyyaBr()
	{
		return DXBsaCwkXruwtygNEKAM == null;
	}
}
