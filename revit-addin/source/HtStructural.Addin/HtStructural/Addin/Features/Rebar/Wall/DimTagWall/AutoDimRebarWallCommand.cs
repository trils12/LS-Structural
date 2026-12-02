using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Wall.DimTagWall;

[Transaction(TransactionMode.Manual)]
public class AutoDimRebarWallCommand : IExternalCommand
{
	private static object nS20NpwFP45qOmiWh4wg;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			if (activeUIDocument == null)
			{
				string_0 = "Khong co tai lieu nao dang mo.";
				return Result.Cancelled;
			}
			if (LicenseGuard.tOJnY6IkaNh())
			{
				AutoDimRebarWallWindow autoDimRebarWallWindow = new AutoDimRebarWallWindow(new AutoDimRebarWallViewModel(activeUIDocument));
				new WindowInteropHelper(autoDimRebarWallWindow).Owner = Process.GetCurrentProcess().MainWindowHandle;
				autoDimRebarWallWindow.Show();
				return Result.Succeeded;
			}
			return Result.Cancelled;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool eKOKvMwFRBPsuI9SOl1V()
	{
		return nS20NpwFP45qOmiWh4wg == null;
	}
}
