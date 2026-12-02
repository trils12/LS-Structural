using System;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.SucChiuTaiCoc;

[Transaction(TransactionMode.Manual)]
public class SucChiuTaiCocCommand : IExternalCommand
{
	private static SucChiuTaiCocWindow nTc9EuCbKDj;

	private static object zb8G2w6skIgBSI2NXODT;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			if (nTc9EuCbKDj != null)
			{
				if (nTc9EuCbKDj.WindowState == WindowState.Minimized)
				{
					nTc9EuCbKDj.WindowState = WindowState.Normal;
				}
				nTc9EuCbKDj.Activate();
			}
			else
			{
				nTc9EuCbKDj = new SucChiuTaiCocWindow(new SucChiuTaiCocViewModel());
				try
				{
					nint mainWindowHandle = externalCommandData_0.Application.MainWindowHandle;
					if (mainWindowHandle != IntPtr.Zero)
					{
						new WindowInteropHelper(nTc9EuCbKDj).Owner = mainWindowHandle;
					}
				}
				catch
				{
				}
				nTc9EuCbKDj.Show();
			}
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.ToString();
			return Result.Failed;
		}
	}

	public static void o5T9E5qdyHS()
	{
		nTc9EuCbKDj = null;
	}

	internal static bool sXI6ym6sArL0Cld4RT84()
	{
		return zb8G2w6skIgBSI2NXODT == null;
	}
}
