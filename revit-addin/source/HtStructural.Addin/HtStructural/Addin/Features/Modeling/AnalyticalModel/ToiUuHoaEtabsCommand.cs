using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.ToiUuHoaEtabs;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
public class ToiUuHoaEtabsCommand : IExternalCommand
{
	private static ToiUuHoaEtabsWindow F5mxzJkbPtu;

	internal static object JWyEIy6PX67PXRODABKk;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			WindowOwnerHelper.A2KnpjAn2gy();
			CsiApiAssemblyResolver.Dq7MaVQPbYH();
			if (F5mxzJkbPtu == null || !F5mxzJkbPtu.IsVisible)
			{
				F5mxzJkbPtu = new ToiUuHoaEtabsWindow(new ToiUuHoaEtabsViewModel());
				new WindowInteropHelper(F5mxzJkbPtu).Owner = Process.GetCurrentProcess().MainWindowHandle;
				F5mxzJkbPtu.Show();
				return Result.Succeeded;
			}
			F5mxzJkbPtu.Activate();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.ToString();
			return Result.Failed;
		}
	}

	internal static bool Sk9ECb6P0PRQIhbit01x()
	{
		return JWyEIy6PX67PXRODABKk == null;
	}
}
