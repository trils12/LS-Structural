using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RobotQuickView;

[Transaction(TransactionMode.Manual)]
public class RobotQuickViewCommand : IExternalCommand
{
	private static RobotQuickViewWindow J6ojAEbgfkB;

	internal static object xdeu6s61X3dgeaDhCxG4;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (J6ojAEbgfkB == null || !J6ojAEbgfkB.IsVisible)
		{
			J6ojAEbgfkB = new RobotQuickViewWindow(new RobotQuickViewViewModel());
			new WindowInteropHelper(J6ojAEbgfkB).Owner = Process.GetCurrentProcess().MainWindowHandle;
			J6ojAEbgfkB.Show();
			return Result.Succeeded;
		}
		J6ojAEbgfkB.Activate();
		return Result.Succeeded;
	}

	internal static bool rwbyKF610uenAPBH170F()
	{
		return xdeu6s61X3dgeaDhCxG4 == null;
	}
}
