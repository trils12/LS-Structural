using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.Beam.LanhTo;

[Transaction(TransactionMode.Manual)]
public class LanhToCommand : IExternalCommand
{
	internal static object fVDdM1Q6fbYK8tGOpqs4;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			LanhToHandler lanhToHandler = new LanhToHandler();
			ExternalEvent externalEvent_ = ExternalEvent.Create(lanhToHandler);
			LanhToViewModel m5bMfxlrmUpcYBpMOeu5_ = (lanhToHandler.ViewModel = new LanhToViewModel(activeUIDocument, externalEvent_, lanhToHandler));
			LanhToWindow lanhToWindow = new LanhToWindow(m5bMfxlrmUpcYBpMOeu5_);
			new WindowInteropHelper(lanhToWindow).Owner = Process.GetCurrentProcess().MainWindowHandle;
			lanhToWindow.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool a23s7IQ6IGgllA2gpqFb()
	{
		return fVDdM1Q6fbYK8tGOpqs4 == null;
	}
}
