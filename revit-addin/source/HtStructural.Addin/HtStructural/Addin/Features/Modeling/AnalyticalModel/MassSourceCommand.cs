using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.MassSource;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
public class MassSourceCommand : IExternalCommand
{
	private static MassSourceWindow qJCxmzdxNSd;

	private static object UUsrwN6i8BuGlkuYhsZm;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			CsiApiAssemblyResolver.Dq7MaVQPbYH();
			if (qJCxmzdxNSd == null || !qJCxmzdxNSd.IsLoaded)
			{
				MassSourceViewModel dataContext = new MassSourceViewModel();
				qJCxmzdxNSd = new MassSourceWindow();
				qJCxmzdxNSd.DataContext = dataContext;
				new WindowInteropHelper(qJCxmzdxNSd).Owner = Process.GetCurrentProcess().MainWindowHandle;
				qJCxmzdxNSd.Show();
				return Result.Succeeded;
			}
			qJCxmzdxNSd.Activate();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool Fmlh4Y6i5Xfy9unR2p7R()
	{
		return UUsrwN6i8BuGlkuYhsZm == null;
	}
}
