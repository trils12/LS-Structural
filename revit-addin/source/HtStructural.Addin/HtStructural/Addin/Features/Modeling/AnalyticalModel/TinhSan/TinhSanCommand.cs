using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;

[Transaction(TransactionMode.Manual)]
public class TinhSanCommand : IExternalCommand
{
	private static object hmkgGWQt9RufOuqXYBEJ;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			CsiApiAssemblyResolver.Dq7MaVQPbYH();
			TinhSanWindow tinhSanWindow2 = new TinhSanWindow(new TinhSanViewModel(externalCommandData_0.Application.ActiveUIDocument.Document));
			new WindowInteropHelper(tinhSanWindow2).Owner = Process.GetCurrentProcess().MainWindowHandle;
			tinhSanWindow2.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool YT9wHpQtxs8lJR4fnY1O()
	{
		return hmkgGWQt9RufOuqXYBEJ == null;
	}
}
