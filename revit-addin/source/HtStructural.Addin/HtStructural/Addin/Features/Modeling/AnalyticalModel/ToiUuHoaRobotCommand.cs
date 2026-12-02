using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.ToiUuHoaRobot;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
public class ToiUuHoaRobotCommand : IExternalCommand
{
	private static ToiUuHoaRobotWindow NtXxpDDxp4X;

	internal static object Jyf7C76PRXPXM9U16106;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			WindowOwnerHelper.A2KnpjAn2gy();
			if (NtXxpDDxp4X == null || !NtXxpDDxp4X.IsVisible)
			{
				NtXxpDDxp4X = new ToiUuHoaRobotWindow(new ToiUuHoaRobotViewModel());
				new WindowInteropHelper(NtXxpDDxp4X).Owner = Process.GetCurrentProcess().MainWindowHandle;
				NtXxpDDxp4X.Show();
				return Result.Succeeded;
			}
			NtXxpDDxp4X.Activate();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.ToString();
			return Result.Failed;
		}
	}

	internal static bool O3jx796PJBS2j8HxWqfh()
	{
		return Jyf7C76PRXPXM9U16106 == null;
	}
}
