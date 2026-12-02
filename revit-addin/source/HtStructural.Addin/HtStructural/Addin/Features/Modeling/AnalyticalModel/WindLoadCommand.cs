using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhGio;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
public class WindLoadCommand : IExternalCommand
{
	private static WindLoadWindow fInNPlmFoOw;

	internal static object yfD6rk6E0DX6W4RbIy30;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			CsiApiAssemblyResolver.Dq7MaVQPbYH();
			if (fInNPlmFoOw == null || !fInNPlmFoOw.IsLoaded)
			{
				WindLoadViewModel dataContext = new WindLoadViewModel();
				fInNPlmFoOw = new WindLoadWindow();
				fInNPlmFoOw.DataContext = dataContext;
				new WindowInteropHelper(fInNPlmFoOw).Owner = Process.GetCurrentProcess().MainWindowHandle;
				fInNPlmFoOw.Show();
				return Result.Succeeded;
			}
			fInNPlmFoOw.Activate();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool iadVME6E2DnHaZo9jZOE()
	{
		return yfD6rk6E0DX6W4RbIy30 == null;
	}
}
