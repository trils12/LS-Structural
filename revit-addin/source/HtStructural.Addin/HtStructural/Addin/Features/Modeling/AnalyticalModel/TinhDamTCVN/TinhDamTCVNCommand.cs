using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

[Transaction(TransactionMode.Manual)]
public class TinhDamTCVNCommand : IExternalCommand
{
	private static TinhDamTCVNWindow o7ijWuOZlXL;

	private static object eDFUti65dCdnbq0EVKcN;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			CsiApiAssemblyResolver.Dq7MaVQPbYH();
			if (o7ijWuOZlXL != null && o7ijWuOZlXL.IsVisible)
			{
				o7ijWuOZlXL.Activate();
				return Result.Succeeded;
			}
			o7ijWuOZlXL = new TinhDamTCVNWindow(new TinhDamTCVNViewModel(externalCommandData_0.Application.ActiveUIDocument));
			new WindowInteropHelper(o7ijWuOZlXL).Owner = Process.GetCurrentProcess().MainWindowHandle;
			o7ijWuOZlXL.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool b6m8PB65pYBkSkVTGVjc()
	{
		return eDFUti65dCdnbq0EVKcN == null;
	}
}
